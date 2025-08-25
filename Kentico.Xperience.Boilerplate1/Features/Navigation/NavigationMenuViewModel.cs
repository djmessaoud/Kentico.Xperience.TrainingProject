using System.Collections.Generic;
using System.Linq;
using Kickstart;
using Microsoft.IdentityModel.Tokens;

namespace Kentico.Xperience.Boilerplate1.Features.Navigation;

public class NavigationMenuViewModel
{
    public string Name { get; set; }
    public IEnumerable<NavigationItemViewModel> Items { get; set; }

    public static NavigationMenuViewModel GetViewModel(NavigationMenu menu)
    {
        if (menu?.NavigationMenuItems?.IsNullOrEmpty() ?? true)
            return null;
        var menuItems = menu.NavigationMenuItems.Select(NavigationItemViewModel.GetViewModel)
            .Where(x=> x!= null);
        return new NavigationMenuViewModel()
        {
            Name = menu.NavigationMenuDisplayName,
            Items = menuItems,
        };
    }
}