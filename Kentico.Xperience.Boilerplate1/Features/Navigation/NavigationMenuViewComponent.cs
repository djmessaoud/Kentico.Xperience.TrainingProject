using System.Linq;
using System.Threading.Tasks;
using Kentico.Content.Web.Mvc;
using Kickstart;
using Microsoft.AspNetCore.Mvc;

namespace Kentico.Xperience.Boilerplate1.Features.Navigation;

public class NavigationMenuViewComponent : ViewComponent
{
    private readonly IContentRetriever _contentRetriever;
    
    public NavigationMenuViewComponent(IContentRetriever contentRetriever)
        => _contentRetriever = contentRetriever;
    
    public async Task<IViewComponentResult> InvokeAsync(string navigationMenuCodeName)
    {
        var menu = await RetrieveMenu(navigationMenuCodeName);
        if (menu == null)
        {
            return View("~/Features/Navigation/NavigationMenuViewComponent.cshtml", new NavigationMenuViewModel());
        }
        var model = NavigationMenuViewModel.GetViewModel(menu);
        return View("~/Features/Navigation/NavigationMenuViewComponent.cshtml", model);
    }
    
    private async Task<NavigationMenu> RetrieveMenu(string navigationMenuCodeName)
    {
        var parameters = new RetrieveContentParameters()
        {
            LinkedItemsMaxLevel = 2
        };
        var menus = await _contentRetriever.RetrieveContent<NavigationMenu>(parameters,
            query => query.Where(x =>
                x.WhereEquals(nameof(NavigationMenu.NavigationMenuCodeName), navigationMenuCodeName)),
            RetrievalCacheSettings.CacheDisabled);

        return menus.FirstOrDefault();
    }
}