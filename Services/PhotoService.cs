namespace SmartSociety.Services;

public class PhotoService(IWebHostEnvironment env)
{
    const long Max = 2 * 1024 * 1024;
    // Outside wwwroot, so a photo can't be opened by guessing a URL.
    string Folder => Path.Combine(env.ContentRootPath, "App_Data", "VisitorPhotos");

    /// <summary>Returns the stored file name, or null if the file is not a JPG/PNG up to 2 MB.</summary>
    public async Task<string?> SaveAsync(IFormFile file)
    {
        if (file.Length is 0 or > Max) return null;
        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        var b = ms.ToArray();
        // Check the file's first bytes; the extension and content type can be faked.
        var ext = b is [0xFF, 0xD8, 0xFF, ..] ? ".jpg" : b is [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, ..] ? ".png" : null;
        if (ext is null) return null;
        Directory.CreateDirectory(Folder);
        var name = $"{Guid.NewGuid():N}{ext}";
        await File.WriteAllBytesAsync(Path.Combine(Folder, name), b);
        return name;
    }
    public string FullPath(string name) => Path.Combine(Folder, Path.GetFileName(name));
    public void Delete(string name) => File.Delete(FullPath(name));
}
