namespace StudioManagement.Services;

// İstek doğru yazılmış olsa da mevcut kayıtlar işleme engelse kullanılır; 409 yanıtına çevrilir.
public class ConflictException(string message) : Exception(message);
