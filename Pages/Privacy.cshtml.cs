using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NToastNotify;

namespace NToastNotifyExample.Pages;

public class PrivacyModel(ILogger<PrivacyModel> logger, IToastNotification toastNotification) : PageModel
{
    public void OnGet()
    {
        toastNotification.AddInfoToastMessage("Hello from NToastNotify!");
    }
}