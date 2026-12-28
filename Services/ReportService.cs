using System.ComponentModel.DataAnnotations;
using System.Globalization;
using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Aidat raporunu gerçek kayıtlardan hesaplar. Tahsil edilen ve bekleyen tutar ayrı toplanır.
// Performans: üye başına istek yerine aralıktaki bütün kayıtlar tek sorguyla okunur.
public class ReportService(IStudioRepository repository, StudioClock clock)
{
    public DueReportDto GetDueReport(int months, int weeks, string? toPeriod)
    {
        if (months is < 1 or > 12) throw new ValidationException("Ay sayısı 1 ile 12 arasında olmalıdır.");
        if (weeks is < 1 or > 12) throw new ValidationException("Hafta sayısı 1 ile 12 arasında olmalıdır.");
        var to = toPeriod ?? clock.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        MembershipFeeService.ValidatePeriod(to);
        var lastMonth = DateOnly.ParseExact(to + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var periods = Enumerable.Range(0, months)
            .Select(i => lastMonth.AddMonths(i - months + 1).ToString("yyyy-MM", CultureInfo.InvariantCulture)).ToArray();

        var members = repository.GetMembers();
        var names = members.ToDictionary(x => x.Id, x => x.Name);
        var activeIds = members.Where(x => x.IsActive).Select(x => x.Id).ToArray();
        var dues = repository.GetDues(periods[0], periods[^1]);

        var monthRows = periods.Select(period =>
        {
            var inPeriod = dues.Where(x => x.Period == period).ToArray();
            var paid = inPeriod.Where(x => x.IsPaid).ToArray();
            var pending = inPeriod.Where(x => !x.IsPaid).ToArray();
            // Kaydı olmayan dönem bir tutar değildir; yalnızca sayısı gösterilir.
            var recorded = inPeriod.Select(x => x.MemberId).ToHashSet();
            return new MonthlyDueTotalDto(period, paid.Sum(x => x.Amount), paid.Length,
                pending.Sum(x => x.Amount), pending.Length, activeIds.Count(id => !recorded.Contains(id)));
        }).ToArray();

        var totals = new DueTotalsDto(
            monthRows.Sum(x => x.Collected), monthRows.Sum(x => x.CollectedCount),
            monthRows.Sum(x => x.Pending), monthRows.Sum(x => x.PendingCount),
            monthRows.Sum(x => x.UnrecordedCount));

        // Haftalar pazartesi başlar; son hafta bugünün haftasıdır.
        var today = clock.Today;
        var thisWeek = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var firstWeek = thisWeek.AddDays(-7 * (weeks - 1));
        var paidInWeeks = repository.GetDuesPaidBetween(firstWeek, thisWeek.AddDays(6));
        var weekRows = Enumerable.Range(0, weeks).Select(i =>
        {
            var start = firstWeek.AddDays(7 * i);
            var inWeek = paidInWeeks.Where(x => x.PaidOn >= start && x.PaidOn <= start.AddDays(6)).ToArray();
            return new WeeklyCollectionDto(start, start.AddDays(6), inWeek.Sum(x => x.Amount), inWeek.Length);
        }).ToArray();

        var items = dues.OrderBy(x => x.Period).ThenBy(x => x.MemberId)
            .Select(x => new DueReportItemDto(x.MemberId, names.GetValueOrDefault(x.MemberId, "Silinmiş üye"),
                x.Period, x.Amount, x.IsPaid, x.PaidOn)).ToArray();

        return new DueReportDto(periods[0], periods[^1], totals, monthRows, weekRows, items, "TRY");
    }
}
