using VideoStreamingApp.Application.DTOs.Requests;

namespace VideoStreamingApp.Application.Services.Interfaces
{
    public interface IParentalControlService
    {
        void SetParentalControl(ParentalControlRequest request);
        bool IsParentalControlEnabled(string userId);
    }
}
