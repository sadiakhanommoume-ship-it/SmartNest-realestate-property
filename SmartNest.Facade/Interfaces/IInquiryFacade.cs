using SmartNest.Entities.Dtos;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

public interface IInquiryFacade
{
    Task<ServiceResult<bool>> SendAsync(string userId, SendInquiryDto dto);
    Task<List<InquiryItemDto>> GetMineAsync(string userId);          // a User's own inquiries + replies
    Task<List<InquiryItemDto>> GetReceivedAsync(string agentId);     // inquiries on an Agent's properties
    Task<List<InquiryItemDto>> GetAllAsync();                        // Admin: read-only overview of every inquiry
    Task<ServiceResult<bool>> ReplyAsync(string agentId, int inquiryId, string message);
}
