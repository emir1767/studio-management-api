namespace StudioManagement.Models;

// Üyenin kimliğini, adını, varsayılan aylık aidatını ve üyeliğin sürüp sürmediğini taşır.
public record Member(
    int Id,
    string Name,
    decimal MonthlyFee,
    bool IsActive = true);
