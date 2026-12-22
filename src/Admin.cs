using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Services.Configuration;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Widgets.Plandalf;

[Area(AreaNames.ADMIN)]
[AuthorizeAdmin]
[AutoValidateAntiforgeryToken]
public class WidgetsPlandalfController(ISettingService settings, IStoreContext stores) : BasePluginController
{
    [HttpGet]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Configure()
    {
        var store = await stores.GetActiveStoreScopeConfigurationAsync();
        ViewBag.Scope = store;
        return View("~/Plugins/Widgets.Plandalf/Views/Configure.cshtml", await PlandalfSettings.ReadAsync(settings, store));
    }

    [HttpPost]
    [CheckPermission(StandardPermission.Configuration.MANAGE_WIDGETS)]
    public async Task<IActionResult> Configure(int scope, string command, string host, string mode,
        bool sitewide, [Bind(Prefix = "item")] Element item, int? index)
    {
        var store = await stores.GetActiveStoreScopeConfigurationAsync();
        var config = await PlandalfSettings.ReadAsync(settings, store);
        if (command == "add" && item.Zone is "Home" or "All")
        {
            // A previously selected ID can still be posted by a CSS-hidden field.
            item.Target = null;
            ModelState.Remove("item.Target");
        }
        if (!ModelState.IsValid || scope != store)
            ModelState.AddModelError("", "Check the selected store and numeric fields.");
        else if (command == "inherit" && store > 0)
        {
            await settings.DeleteSettingAsync(new PlandalfSettings(), s => s.Document, store);
            return RedirectToAction(nameof(Configure));
        }
        else if (command == "settings")
        {
            config.Host = host?.Trim().ToLowerInvariant();
            config.Mode = mode;
            config.Sitewide = sitewide;
            if (!config.ValidHost)
                ModelState.AddModelError("host", "Use a subdomain of plandalf.dev without a protocol, port or path.");
            if (mode is not ("test" or "live"))
                ModelState.AddModelError("", "Choose Live or Test.");
        }
        else if (command == "add" && item.Valid)
            config.Elements.Add(item);
        else if (command == "remove" && index >= 0 && index < config.Elements.Count)
            config.Elements.RemoveAt(index.Value);
        else
            ModelState.AddModelError("", "Enter a slug. Use a positive ID only for a product, category or topic page.");

        if (!ModelState.IsValid)
        {
            ViewBag.Scope = store;
            ViewBag.Draft = command == "add" ? item : null;
            return View("~/Plugins/Widgets.Plandalf/Views/Configure.cshtml", config);
        }
        await settings.SaveSettingAsync(new PlandalfSettings { Document = JsonSerializer.Serialize(config) }, store);
        return RedirectToAction(nameof(Configure));
    }
}
