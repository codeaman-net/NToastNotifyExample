using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NToastNotify;

namespace NToastNotifyExample.Pages;

public class IndexModel(ILogger<IndexModel> logger, IToastNotification toastNotification) : PageModel
{
    public void OnGet()
    {
        toastNotification.AddSuccessToastMessage("Hello from NToastNotify!");
    }
}