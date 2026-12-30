namespace SmartSociety.Models;

public enum PayStatus
{
    Pending,
    Paid
}

public enum PayMethod
{
    Cash,
    Upi,
    Card,
    NetBanking
}

public enum ComplaintStatus
{
    Open,
    InProgress,
    Resolved,
    Rejected
}

public enum Priority
{
    Low,
    Medium,
    High
}

public enum NoticeType
{
    General,
    Event,
    Maintenance,
    Emergency
}

public enum VisitorStatus
{
    Pending,
    Approved,
    Rejected
}