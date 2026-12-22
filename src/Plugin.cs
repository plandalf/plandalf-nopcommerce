using System.Text.Json;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Configuration;
using Nop.Core.Domain.Cms;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Plugins;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.UI;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Z = Nop.Web.Framework.Infrastructure.PublicWidgetZones;

namespace Nop.Plugin.Widgets.Plandalf;

public class PlandalfSettings : ISettings
{
    public string Document { get; set; } = "{}";

    public static async Task<Options> ReadAsync(ISettingService settings, int storeId)
    {
        var row = await settings.LoadSettingAsync<PlandalfSettings>(storeId);
        return JsonSerializer.Deserialize<Options>(row.Document) ?? new();
    }
}

public class PlandalfPlugin(IWebHelper web, ISettingService settings, WidgetSettings widgets)
    : BasePlugin, IWidgetPlugin
{
    private const string Name = "Widgets.Plandalf";
    internal static readonly Dictionary<string, string> Zones = new()
    {
        [Z.HomepageTop] = "Home",
        [Z.ProductDetailsInsideOverviewButtonsBefore] = "Product",
        [Z.CategoryDetailsTop] = "Category",
        [Z.CustomerTopicDetailsTop] = "Topic",
        [Z.ContentBefore] = "All"
    };

    public bool HideInWidgetList => false;
    public Task<IList<string>> GetWidgetZonesAsync() =>
        Task.FromResult<IList<string>>([.. Zones.Keys, Z.BodyEndHtmlTagBefore]);
    public Type GetWidgetViewComponent(string widgetZone) => typeof(PlandalfViewComponent);
    public override string GetConfigurationPageUrl() =>
        web.GetStoreLocation() + "Admin/WidgetsPlandalf/Configure";

    public override async Task InstallAsync()
    {
        if (!widgets.ActiveWidgetSystemNames.Contains(Name))
        {
            widgets.ActiveWidgetSystemNames.Add(Name);
            await settings.SaveSettingAsync(widgets);
        }
        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        widgets.ActiveWidgetSystemNames.Remove(Name);
        await settings.SaveSettingAsync(widgets);
        await settings.DeleteSettingAsync<PlandalfSettings>();
        await base.UninstallAsync();
    }
}

public class PlandalfViewComponent(ISettingService settings, IStoreContext stores, INopHtmlHelper page) : ViewComponent
{
    private static readonly object Used = new();
    private static readonly object Sent = new();

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData = null)
    {
        var config = await PlandalfSettings.ReadAsync(settings, (await stores.GetCurrentStoreAsync()).Id);
        var items = HttpContext.Items;
        if (!config.ValidHost)
            return Content("");
        if (widgetZone == Z.BodyEndHtmlTagBefore && items.TryAdd(Sent, true))
            return new HtmlContentViewComponentResult(new HtmlString(config.Script(items.ContainsKey(Used))));
        if (!PlandalfPlugin.Zones.TryGetValue(widgetZone, out var zone))
            return Content("");
        var id = (additionalData as BaseNopEntityModel)?.Id;
        var elements = config.Elements.Where(e => e.Matches(zone, id) && e.Valid).ToList();
        if (elements.Any(e => e.Kind == "Buy"))
            page.AddCssFileParts("~/Plugins/Widgets.Plandalf/buy.css");
        var html = string.Concat(elements.Select(e => e.Render(config.Mode)));
        if (html.Length > 0)
            items[Used] = true;
        return new HtmlContentViewComponentResult(new HtmlString(html));
    }
}
