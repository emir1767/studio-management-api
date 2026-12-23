using StudioManagement.DTOs;
using StudioManagement.Models;
using StudioManagement.Repositories;

namespace StudioManagement.Services;

// Eğitmenleri listeler, ekler, düzenler, siler ve saatlik ücretlerini yönetir.
public class TrainerService(IStudioRepository repository)
{
    public IReadOnlyList<LookupDto> GetTrainers() => repository.GetTrainers().Select(ToDto).ToArray();

    public LookupDto Create(TrainerRequest request) => ToDto(repository.AddTrainer(
        InputRules.Name(request.Name, "Eğitmen adı"), InputRules.Money(request.HourlyFee, "Saatlik ücret")));

    public LookupDto Update(int id, TrainerRequest request)
    {
        var trainer = GetRequiredTrainer(id) with
        {
            Name = InputRules.Name(request.Name, "Eğitmen adı"),
            HourlyFee = InputRules.Money(request.HourlyFee, "Saatlik ücret")
        };
        repository.UpdateTrainer(trainer);
        return ToDto(trainer);
    }

    public void Delete(int id)
    {
        var trainer = GetRequiredTrainer(id);
        var sessions = repository.GetSessions().Count(x => x.TrainerId == id);
        if (sessions > 0)
            throw new ConflictException($"{trainer.Name} silinemez: programda bu eğitmenin {sessions} dersi var. Önce dersleri başka eğitmene verin veya silin.");
        repository.DeleteTrainer(id);
    }

    public TrainerFeeDto GetTrainerFee(int id)
    {
        var trainer = GetRequiredTrainer(id);
        return new TrainerFeeDto(trainer.Id, trainer.HourlyFee, "TRY");
    }

    public TrainerFeeDto UpdateTrainerFee(int id, TrainerFeeRequest request)
    {
        var trainer = GetRequiredTrainer(id);
        var amount = InputRules.Money(request.HourlyFee, "Saatlik ücret");
        repository.UpdateTrainer(trainer with { HourlyFee = amount });
        return GetTrainerFee(id);
    }

    private Trainer GetRequiredTrainer(int id) => repository.GetTrainer(id) ?? throw new KeyNotFoundException("Eğitmen bulunamadı.");
    private static LookupDto ToDto(Trainer trainer) => new(trainer.Id, trainer.Name);
}
