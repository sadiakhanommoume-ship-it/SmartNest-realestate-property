using Microsoft.Extensions.DependencyInjection;
using SmartNest.Facade.Interfaces;
using SmartNest.Facade.Services;

namespace SmartNest.Facade;

public static class DependencyInjection
{
    public static IServiceCollection AddFacades(this IServiceCollection services)
    {
        services.AddScoped<IAuthFacade, AuthFacade>();
        services.AddScoped<IPropertyFacade, PropertyFacade>();
        services.AddScoped<ILookupFacade, LookupFacade>();
        services.AddScoped<IAgentFacade, AgentFacade>();
        services.AddScoped<IAdminFacade, AdminFacade>();
        services.AddScoped<IMasterDataFacade, MasterDataFacade>();

        // User side
        services.AddScoped<IPropertyDetailFacade, PropertyDetailFacade>();
        services.AddScoped<IFavoriteFacade, FavoriteFacade>();
        services.AddScoped<IInquiryFacade, InquiryFacade>();
        services.AddScoped<INotificationFacade, NotificationFacade>();
        services.AddScoped<IReportFacade, ReportFacade>();
        services.AddScoped<IVisitFacade, VisitFacade>();
        services.AddScoped<IHistoryFacade, HistoryFacade>();
        services.AddScoped<IProfileFacade, ProfileFacade>();
        // later: IReviewFacade, ISavedSearchFacade, IPaymentFacade, IAiFacade ...
        return services;
    }
}
