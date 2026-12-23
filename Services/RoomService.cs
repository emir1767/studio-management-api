using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Salonları listeler, ekler, düzenler ve kullanılmayan salonu siler.
public class RoomService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetRooms() => repository.GetRooms().Select(ToDto).ToArray();

    public LookupDto Create(NameRequest request) => ToDto(repository.AddRoom(ValidateName(0, request)));

    public LookupDto Update(int id, NameRequest request)
    {
        var room = GetRequiredRoom(id) with { Name = ValidateName(id, request) };
        repository.UpdateRoom(room);
        return ToDto(room);
    }

    public void Delete(int id)
    {
        var room = GetRequiredRoom(id);
        var sessions = repository.GetSessions(roomId: id).Count;
        if (sessions > 0)
            throw new ConflictException($"{room.Name} silinemez: programda bu salonda {sessions} ders var. Önce dersleri başka salona taşıyın veya silin.");
        repository.DeleteRoom(id);
    }

    private string ValidateName(int id, NameRequest request)
    {
        var name = InputRules.Name(request.Name, "Salon adı");
        InputRules.UniqueName(name, id, repository.GetRooms().Select(x => (x.Id, x.Name)));
        return name;
    }

    private Room GetRequiredRoom(int id) => repository.GetRooms().SingleOrDefault(x => x.Id == id)
        ?? throw new KeyNotFoundException("Salon bulunamadı.");
    private static LookupDto ToDto(Room room) => new(room.Id, room.Name);
}
