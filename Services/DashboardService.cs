using StudioManagement.DTOs;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Kartlardaki sayıları sabit yazmak yerine o anki kayıtlardan hesaplar.
public class DashboardService(IStudioRepository repository)
{
    public DashboardSummaryDto GetSummary()
    {
        var rooms = repository.GetRooms().Count;
        // Pasife alınan üyeler geçmiş için saklanır, sayıya katılmaz.
        var members = repository.GetMembers().Count(x => x.IsActive);
        var trainers = repository.GetTrainers().Count;
        return new DashboardSummaryDto(
            rooms,
            members,
            trainers);
    }
}
