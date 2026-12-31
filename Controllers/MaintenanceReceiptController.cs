using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSociety.Data;
using SmartSociety.Models;
using SmartSociety.Services;

namespace SmartSociety.Controllers;

[Authorize(Roles = Roles.Resident)]
public class MaintenanceReceiptController(
    AppDb db, AccessService access) : Controller
{
    // Download Maintenance Receipt
    [HttpGet]
    [ResponseCache(NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Download(int id)
    {
        // Get logged-in resident's flats
        var flats = access.MyFlats(User)
                          .Select(f => f.Id);

        // Get paid maintenance bill
        var bill = await db.Maintenances
            .AsNoTracking()
            .Include(m => m.Flat)
            .Include(m => m.PaidBy)
            .SingleOrDefaultAsync(m =>
                m.Id == id &&
                m.Status == PayStatus.Paid &&
                flats.Contains(m.FlatId));

        if (bill is null)
        {
            return NotFound();
        }

        // Generate and download PDF
        return File(
            CreatePdf(bill),
            "application/pdf",
            $"Maintenance-{bill.Id}.pdf"
        );
    }


    // Generate PDF Receipt
    internal static byte[] CreatePdf(Maintenance bill)
    {
        var culture = CultureInfo.GetCultureInfo("en-IN");

        var content = new StringBuilder();

        const string ink = "0.09 0.18 0.23";
        const string green = "0.04 0.33 0.28";


        // Add text to PDF
        void Text(
            int x,
            int y,
            int size,
            string value,
            bool bold = false,
            string color = ink)
        {
            var safe = new string(value
                .Select(c => c >= ' ' && c <= '~' ? c : '?')
                .ToArray())
                .Replace(@"\", @"\\")
                .Replace("(", @"\(")
                .Replace(")", @"\)");

            string font = bold ? "F2" : "F1";

            content.Append(
                $"{color} rg BT /{font} {size} Tf " +
                $"{x} {y} Td ({safe}) Tj ET\n"
            );
        }


        // PDF Header
        content.Append($"{green} rg 0 716 595 126 re f\n");

        Text(44, 797, 12,
            "SMART SOCIETY", true, "1 1 1");

        Text(44, 750, 26,
            "Maintenance receipt", true, "1 1 1");

        Text(44, 674, 12,
            $"Receipt #MS-{bill.Id:D6}", true);

        Text(427, 674, 12,
            "PAID / DEMO", true, green);


        // Payment Amount
        content.Append(
            "0.91 0.97 0.95 rg 44 551 507 93 re f\n"
        );

        Text(62, 613, 11,
            "AMOUNT PAID", true, green);

        Text(62, 574, 26,
            "INR " + bill.PaidAmount.ToString("N2", culture),
            true, green);


        // Create receipt rows
        void Row(int y, string label, string value)
        {
            Text(44, y, 12, label, true);

            Text(215, y, 12, value);

            content.Append(
                $"0.86 0.90 0.91 rg 44 {y - 15} 507 1 re f\n"
            );
        }


        // Payment Details
        Row(506, "Flat", bill.Flat.Label);

        Row(461, "Billing month", bill.Period);

        Row(416, "Bill amount",
            "INR " + bill.Amount.ToString("N2", culture));

        Row(371, "Payment method",
            bill.Method?.ToString() ?? "Unavailable");

        Row(326, "Payment time (IST)",
            bill.PaidAt.Ist());


        // Payer Details
        Text(44, 281, 12, "Paid by", true);

        var name = bill.PaidBy?.FullName ?? "Unavailable";

        for (int i = 0; i < name.Length && i < 60; i += 28)
        {
            Text(
                215,
                281 - (i / 28) * 17,
                12,
                name.Substring(i, Math.Min(28, name.Length - i))
            );
        }


        // Footer
        Text(44, 144, 13,
            "Simulated payment", true, green);

        Text(44, 119, 11,
            "No money was transferred. This demo receipt is not proof of a real payment.");


        // PDF Document Structure
        string stream = content.ToString();

        string[] objects =
        {
            "<< /Type /Catalog /Pages 2 0 R >>",

            "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",

            "<< /Type /Page /Parent 2 0 R " +
            "/MediaBox [0 0 595 842] " +
            "/Resources << /Font << /F1 4 0 R " +
            "/F2 5 0 R >> >> /Contents 6 0 R >>",

            "<< /Type /Font /Subtype /Type1 " +
            "/BaseFont /Helvetica >>",

            "<< /Type /Font /Subtype /Type1 " +
            "/BaseFont /Helvetica-Bold >>",

            $"<< /Length {stream.Length} >>\n" +
            $"stream\n{stream}endstream"
        };


        var pdf = new StringBuilder("%PDF-1.4\n");

        var offsets = new List<int>();

        foreach (var obj in objects)
        {
            offsets.Add(pdf.Length);

            pdf.Append(
                $"{offsets.Count} 0 obj\n{obj}\nendobj\n"
            );
        }

        int start = pdf.Length;

        pdf.Append(
            $"xref\n0 {objects.Length + 1}\n" +
            "0000000000 65535 f \n"
        );

        foreach (var offset in offsets)
        {
            pdf.Append($"{offset:D10} 00000 n \n");
        }

        pdf.Append(
            $"trailer\n<< /Size {objects.Length + 1} " +
            $"/Root 1 0 R >>\nstartxref\n{start}\n%%EOF\n"
        );

        return Encoding.ASCII.GetBytes(pdf.ToString());
    }
}