using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Npgsql;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Geçersiz giriş, bulunamayan kayıt, engellenen işlem ve veritabanı hatasını farklı HTTP durumlarıyla döndürür.
public class ApiExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var status = context.Exception switch
        {
            ValidationException => StatusCodes.Status400BadRequest,
            KeyNotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            // Kontrolden hemen sonra bağlı kayıt eklenirse veritabanı ilişkisi işlemi durdurur.
            PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation } => StatusCodes.Status409Conflict,
            NpgsqlException => StatusCodes.Status503ServiceUnavailable,
            _ => 0
        };
        // Tanınmayan hataları burada değiştirmeyiz; ASP.NET Core kendi hata akışını işletir.
        if (status == 0) return;
        context.Result = new ObjectResult(new ProblemDetails
        {
            Status = status,
            Title = status switch { 400 => "Giriş geçersiz.", 404 => "Kayıt bulunamadı.", 409 => "İşlem yapılamadı.", _ => "Veritabanı işlemi tamamlanamadı." },
            Detail = context.Exception switch
            {
                PostgresException when status == 409 => "Bu kayıt başka kayıtlarda kullanılıyor. Listeyi yenileyip tekrar deneyin.",
                NpgsqlException => "Backend veritabanı bağlantısını ve şemasını kontrol edin.",
                _ => context.Exception.Message
            }
        }) { StatusCode = status };
        context.ExceptionHandled = true;
    }
}
