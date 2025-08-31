namespace Logger.Infrastructure.Services.Interfaces;

public interface ISeqService {
    Task<bool> IsHealthyAsync();
    Task<bool> SendLogAsync(object logData);
}