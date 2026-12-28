namespace StudioManagement.Models;

// Üyenin belirli bir aya ait aidat tutarını, ödeme durumunu ve ödendiği günü temsil eder.
// PaidOn haftalık tahsilat raporu içindir; ödenmemiş kayıtta boştur.
public record MembershipDue(
    int MemberId,
    string Period,
    decimal Amount,
    bool IsPaid,
    DateOnly? PaidOn = null);
