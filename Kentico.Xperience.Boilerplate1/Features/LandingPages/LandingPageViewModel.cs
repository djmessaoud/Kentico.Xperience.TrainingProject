using System.Linq;
using Kickstart;

namespace Kentico.Xperience.Boilerplate1.Features.LandingPages;

public class LandingPageViewModel
{
    public string Message { get; set; } = string.Empty;

    public static LandingPageViewModel GetViewModel(LandingPage landingPage)
    {
        return new LandingPageViewModel()
        {
            Message = landingPage?.LandingPageSlogan.FirstOrDefault()?.SloganText ?? string.Empty,
        };
    }
}