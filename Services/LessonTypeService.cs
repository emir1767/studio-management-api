using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Ders türlerini listeler, ekler, düzenler ve kullanılmayan ders türünü siler.
public class LessonTypeService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetLessonTypes() => repository.GetLessonTypes().Select(ToDto).ToArray();

    public LookupDto Create(NameRequest request) => ToDto(repository.AddLessonType(ValidateName(0, request)));

    public LookupDto Update(int id, NameRequest request)
    {
        var lessonType = GetRequiredLessonType(id) with { Name = ValidateName(id, request) };
        repository.UpdateLessonType(lessonType);
        return ToDto(lessonType);
    }

    public void Delete(int id)
    {
        var lessonType = GetRequiredLessonType(id);
        // Ders türü hem programda hem üyelerin ders kayıtlarında kullanılır.
        var sessions = repository.GetSessions().Count(x => x.LessonTypeId == id);
        var members = repository.CountEnrollments(id);
        if (sessions > 0 || members > 0)
            throw new ConflictException($"{lessonType.Name} silinemez: programda {sessions} ders ve {members} üye kaydı var. Önce bu kayıtları değiştirin veya kaldırın.");
        repository.DeleteLessonType(id);
    }

    private string ValidateName(int id, NameRequest request)
    {
        var name = InputRules.Name(request.Name, "Ders türü adı");
        InputRules.UniqueName(name, id, repository.GetLessonTypes().Select(x => (x.Id, x.Name)));
        return name;
    }

    private LessonType GetRequiredLessonType(int id) => repository.GetLessonTypes().SingleOrDefault(x => x.Id == id)
        ?? throw new KeyNotFoundException("Ders türü bulunamadı.");
    private static LookupDto ToDto(LessonType lessonType) => new(lessonType.Id, lessonType.Name);
}
