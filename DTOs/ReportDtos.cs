namespace StudioManagement.DTOs;

// Aidat raporu: toplamlar API'de gerçek kayıtlardan hesaplanır, arayüz yalnızca gösterir.
public record DueReportDto(
    string FromPeriod,
    string ToPeriod,
    DueTotalsDto Totals,
    IReadOnlyList<MonthlyDueTotalDto> Months,
    IReadOnlyList<WeeklyCollectionDto> Weeks,
    IReadOnlyList<DueReportItemDto> Dues,
    string Currency);

// Tahsil edilen ve bekleyen tutarlar ayrı tutulur; kaydı olmayan dönem tutara katılmaz.
public record DueTotalsDto(
    decimal Collected,
    int CollectedCount,
    decimal Pending,
    int PendingCount,
    int UnrecordedCount);

public record MonthlyDueTotalDto(
    string Period,
    decimal Collected,
    int CollectedCount,
    decimal Pending,
    int PendingCount,
    int UnrecordedCount);

// Haftalık tahsilat, aidatın ait olduğu aya göre değil ödemenin yapıldığı güne göre toplanır.
public record WeeklyCollectionDto(
    DateOnly WeekStart,
    DateOnly WeekEnd,
    decimal Collected,
    int CollectedCount);

public record DueReportItemDto(
    int MemberId,
    string MemberName,
    string Period,
    decimal Amount,
    bool IsPaid,
    DateOnly? PaidOn);
