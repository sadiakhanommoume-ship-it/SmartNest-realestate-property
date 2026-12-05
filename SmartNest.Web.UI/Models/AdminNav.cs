namespace SmartNest.Web.UI.Models;

// The Admin sidebar menu (same groups as the design). Each link points to a real page.
public class NavLink
{
    public string Label { get; set; } = string.Empty;
    public string Controller { get; set; } = string.Empty;
    public string Action { get; set; } = "Index";
    public Dictionary<string, string> Query { get; set; } = new();
    public bool IsLogout { get; set; }
    public bool ComingSoon { get; set; }
}

public class NavGroup
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public List<NavLink> Links { get; set; } = new();
}

public class NavSection
{
    public string Header { get; set; } = string.Empty;
    public List<NavGroup> Groups { get; set; } = new();
}

public static class AdminNav
{
    // query keys that decide which link is the "current" one on pages that share an action
    private static readonly string[] Keys = { "status", "role", "blocked" };

    public static bool IsActive(NavLink link, string controller, string action, Func<string, string> query)
    {
        if (link.IsLogout) return false;
        if (!string.Equals(link.Controller, controller, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(link.Action, action, StringComparison.OrdinalIgnoreCase))
            return false;

        foreach (var key in Keys)
        {
            link.Query.TryGetValue(key, out var wanted);
            if (!string.Equals(wanted ?? "", query(key) ?? "", StringComparison.OrdinalIgnoreCase)) return false;
        }
        return true;
    }

    public static readonly List<NavSection> Sections = new()
    {
        new NavSection
        {
            Header = "MAIN MENU",
            Groups =
            {
                new NavGroup { Name = "Dashboard", Icon = "fa-chart-pie", Links = { new NavLink { Label = "Overview", Controller = "Dashboard" } } },
                new NavGroup
                {
                    Name = "Property Management", Icon = "fa-building",
                    Links =
                    {
                        new NavLink { Label = "All Properties", Controller = "Properties" },
                        new NavLink { Label = "Pending Approvals", Controller = "Properties", Action = "Pending" },
                        new NavLink { Label = "Approved Properties", Controller = "Properties", Query = { ["status"] = "Approved" } },
                        new NavLink { Label = "Rejected Properties", Controller = "Properties", Query = { ["status"] = "Rejected" } },
                        new NavLink { Label = "Deleted Properties", Controller = "Properties", Action = "Deleted" }
                    }
                },
                new NavGroup
                {
                    Name = "User Management", Icon = "fa-users",
                    Links =
                    {
                        new NavLink { Label = "All Users", Controller = "Users" },
                        new NavLink { Label = "Buyers & Renters", Controller = "Users", Query = { ["role"] = "User" } },
                        new NavLink { Label = "Agents / Owners", Controller = "Users", Query = { ["role"] = "Agent" } },
                        new NavLink { Label = "Blocked Accounts", Controller = "Users", Query = { ["blocked"] = "true" } }
                    }
                }
            }
        },
        new NavSection
        {
            Header = "CONFIGURATION",
            Groups =
            {
                new NavGroup
                {
                    Name = "Location Management", Icon = "fa-location-dot",
                    Links =
                    {
                        new NavLink { Label = "Cities", Controller = "Cities" },
                        new NavLink { Label = "Areas", Controller = "Locations" }
                    }
                },
                                new NavGroup
                {
                    Name = "Property Configuration", Icon = "fa-sliders",
                    Links =
                    {
                        new NavLink { Label = "Property Types", Controller = "PropertyTypes" },
                        new NavLink { Label = "Amenities", Controller = "Amenities" }
                    }
                }
            }
        },
        new NavSection
        {
            Header = "MONITORING & REPORTS",
            Groups =
            {
                new NavGroup { Name = "Inquiry Management", Icon = "fa-envelope", Links = { new NavLink { Label = "All Inquiries", Controller = "Inquiries" } } },
                new NavGroup
                {
                    Name = "Moderation", Icon = "fa-shield-halved",
                    Links =
                    {
                        new NavLink { Label = "Reported Listings", Controller = "Reports" },
                        new NavLink { Label = "Audit Logs", Controller = "AuditLogs" }
                    }
                },
                new NavGroup
                {
                    Name = "AI Management", Icon = "fa-brain",
                    Links =
                    {
                        new NavLink { Label = "AI Usage Overview", Controller = "Pages", Action = "AiUsage", ComingSoon = true },
                        new NavLink { Label = "AI Request Logs", Controller = "Pages", Action = "AiLogs", ComingSoon = true }
                    }
                },
                new NavGroup
                {
                    Name = "Reports & Analytics", Icon = "fa-chart-column",
                    Links = { new NavLink { Label = "System Summary", Controller = "Pages", Action = "Summary" } }
                }
            }
        },
        new NavSection
        {
            Header = "ACCOUNT",
            Groups =
            {
                new NavGroup
                {
                    Name = "Account", Icon = "fa-user-gear",
                    Links =
                    {
                        new NavLink { Label = "My Profile", Controller = "Profile" },
                        new NavLink { Label = "Change Password", Controller = "Profile", Action = "ChangePassword" },
                        new NavLink { Label = "Logout", IsLogout = true }
                    }
                }
            }
        }
    };
}
