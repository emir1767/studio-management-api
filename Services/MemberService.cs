using System.ComponentModel.DataAnnotations;
using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Üye profillerini yönetir; adı doğrular, ödeme geçmişi olan üyenin silinmesini engeller.
public class MemberService(IStudioRepository repository)
{
    // Repository'den gelen üye kayıtlarını, ekrana gereken alanları taşıyan DTO'lara çevirir.
    public IReadOnlyList<MemberDto> GetMembers() => repository.GetMembers().Select(ToDto).ToArray();
    public MemberDto GetById(int id) => ToDto(GetRequiredMember(id));
    public MemberDto Create(MemberRequest request) => ToDto(repository.AddMember(InputRules.Name(request.Name, "Üye adı")));

    public MemberDto Update(int id, MemberRequest request)
    {
        GetRequiredMember(id);
        repository.UpdateMemberName(id, InputRules.Name(request.Name, "Üye adı"));
        return GetById(id);
    }

    public MemberDto UpdateStatus(int id, MemberStatusRequest request)
    {
        GetRequiredMember(id);
        if (request.IsActive is null) throw new ValidationException("isActive alanı zorunludur.");
        repository.UpdateMemberStatus(id, request.IsActive.Value);
        return GetById(id);
    }

    public void Delete(int id)
    {
        var member = GetRequiredMember(id);
        // Tahsil edilen aidat geçmişi korunur; bu üye silinmek yerine pasife alınır.
        if (repository.HasPaidDue(id))
            throw new ConflictException($"{member.Name} silinemez: ödenmiş aidat kaydı var. Geçmişi korumak için üyeyi pasife alın.");
        repository.DeleteMember(id);
    }

    internal Member GetRequiredMember(int id) => repository.GetMember(id) ?? throw new KeyNotFoundException("Üye bulunamadı.");
    private static MemberDto ToDto(Member member) => new(member.Id, member.Name, member.IsActive);
}
