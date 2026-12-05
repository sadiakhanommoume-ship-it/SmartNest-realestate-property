using SmartNest.Entities.Dtos;

namespace SmartNest.Web.UI.Models;

public class AgentDashboardViewModel
{
    public AgentDashboardDto Stats { get; set; } = new();
    public List<AgentPropertyItemDto> Properties { get; set; } = new();
}
