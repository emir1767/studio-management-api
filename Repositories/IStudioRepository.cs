using StudioManagement.Models;

namespace StudioManagement.Repositories;

// Veri okumak veya yazmak için hangi metotların kullanılacağını tanımlar.
// Servis aynı metotları çağırır; verinin bellekten mi veritabanından mı geldiğini bilmez.
public interface IStudioRepository
{
    // Salon, eğitmen ve ders türü
    IReadOnlyList<Room> GetRooms();
    Room AddRoom(string name);
    void UpdateRoom(Room room);
    void DeleteRoom(int id);
    IReadOnlyList<Trainer> GetTrainers();
    Trainer? GetTrainer(int id);
    Trainer AddTrainer(string name, decimal hourlyFee);
    void UpdateTrainer(Trainer trainer);
    void DeleteTrainer(int id);
    IReadOnlyList<LessonType> GetLessonTypes();
    LessonType AddLessonType(string name);
    void UpdateLessonType(LessonType lessonType);
    void DeleteLessonType(int id);

    // Ders programı
    IReadOnlyList<Session> GetSessions(DateOnly? date = null, int? roomId = null);
    Session? GetSession(int id);
    Session AddSession(Session session);
    void UpdateSession(Session session);
    void DeleteSession(int id);

    // Üye ve aylık aidat tutarı
    IReadOnlyList<Member> GetMembers();
    Member? GetMember(int id);
    Member AddMember(string name);
    void UpdateMemberName(int id, string name);
    void UpdateMonthlyFee(int id, decimal amount);
    void UpdateMemberStatus(int id, bool isActive);
    // Üyeyi ders kayıtları ve ödenmemiş dönemleriyle birlikte siler.
    void DeleteMember(int id);

    // Üye ders kayıtları
    IReadOnlyList<Enrollment> GetEnrollments(int memberId);
    int CountEnrollments(int lessonTypeId);
    void ReplaceEnrollments(int memberId, IReadOnlyList<int> lessonTypeIds);
    // Yalnızca seçilen üye–ders kaydını kaldırır; üye, ders türü ve diğer kayıtlar kalır.
    void DeleteEnrollment(int memberId, int lessonTypeId);

    // Aylık ödeme kayıtları
    MembershipDue? GetDue(int memberId, string period);
    bool HasPaidDue(int memberId);
    void SaveDue(MembershipDue due);
    void DeleteDue(int memberId, string period);

    // Rapor: tek sorguyla bir dönem aralığındaki ve bir tarih aralığında ödenen kayıtlar.
    IReadOnlyList<MembershipDue> GetDues(string fromPeriod, string toPeriod);
    IReadOnlyList<MembershipDue> GetDuesPaidBetween(DateOnly from, DateOnly to);
}
