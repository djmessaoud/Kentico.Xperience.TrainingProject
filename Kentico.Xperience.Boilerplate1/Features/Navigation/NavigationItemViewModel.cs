using System.Linq;
using CMS.Websites;
using Kickstart;
using Microsoft.IdentityModel.Tokens;

namespace Kentico.Xperience.Boilerplate1.Features.Navigation;

public class NavigationItemViewModel
{
    public string Title { get; set; }
    public string Url { get; set; }

    public static NavigationItemViewModel GetViewModel(NavigationItem item)
    {
        if (item?.NavigationItemTarget?.IsNullOrEmpty() ?? true)
            return null;
        var targetUrl = item.NavigationItemTarget.FirstOrDefault().GetUrl();
        return new NavigationItemViewModel()
        {
            Title = item.NavigationItem1,
            Url = targetUrl.RelativePath,
        };
    }
}