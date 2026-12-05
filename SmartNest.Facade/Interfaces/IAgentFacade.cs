using SmartNest.Entities.Dtos;
using SmartNest.Framework.Helpers;

namespace SmartNest.Facade.Interfaces;

public interface IAgentFacade
{
    Task<ServiceResult<PropertyCreateResultDto>> CreatePropertyAsync(string agentId, PropertyCreateDto dto, List<ImageFileDto> images);
    Task<ServiceResult<List<AgentPropertyItemDto>>> GetMyPropertiesAsync(string agentId);
    Task<ServiceResult<AgentPropertyEditDto>> GetMyPropertyAsync(string agentId, int propertyId);   // Get By Id
    Task<ServiceResult<bool>> AddImagesAsync(string agentId, int propertyId, List<ImageFileDto> images);
    Task<ServiceResult<bool>> DeleteImageAsync(string agentId, int propertyId, int imageId);
    Task<ServiceResult<bool>> UpdatePropertyAsync(string agentId, int propertyId, PropertyCreateDto dto);
    Task<ServiceResult<bool>> DeletePropertyAsync(string agentId, int propertyId);
    Task<ServiceResult<AgentDashboardDto>> GetDashboardAsync(string agentId);

    // Listing fee (first property free, later ones paid)
    Task<ServiceResult<ListingFeeInfoDto>> GetListingFeeInfoAsync(string agentId);
    Task<ServiceResult<List<AgentPaymentDto>>> GetMyPaymentsAsync(string agentId);
    Task<ServiceResult<AgentPaymentDto>> GetPaymentAsync(string agentId, int paymentId);
    Task<ServiceResult<bool>> PayAsync(string agentId, int paymentId);
}
