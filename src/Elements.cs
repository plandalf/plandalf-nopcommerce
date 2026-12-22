using System.Net;
using System.Text.RegularExpressions;

namespace Nop.Plugin.Widgets.Plandalf;

public class Element
{
    public string Kind { get; set; } = "Buy";
    public string Slug { get; set; }
    public string Label { get; set; } = "Buy now";
    public string Mode { get; set; }
    public string Frame { get; set; } = "modal";
    public string Layout { get; set; } = "inline";
    public string Size { get; set; }
    public string Timer { get; set; }
    public string Zone { get; set; } = "Home";
    public int? Target { get; set; }

    public bool Matches(string zone, int? id) =>
        Zone == zone && (Target == null || Target > 0 && Target == id);

    public bool Valid => Kind is "Buy" or "Checkout" or "Timer" &&
        !string.IsNullOrWhiteSpace(Slug) &&
        (Zone is "Home" or "All" ? Target == null :
            Zone is "Product" or "Category" or "Topic" && Target is null or > 0);

    public string Render(string fallback)
    {
        if (!Valid)
            return "";
        static string Attr(string key, string value) => string.IsNullOrWhiteSpace(value)
            ? "" : $" data-plandalf-{key}=\"{WebUtility.HtmlEncode(value.Trim())}\"";
        var mode = Attr("mode", Mode is "live" or "test" ? Mode : fallback == "test" ? "test" : "live");
        if (Kind == "Checkout")
            return $"<div{Attr("mount", Slug)}{mode}></div>";
        if (Kind == "Timer")
            return $"<div{Attr("promo", Slug)}{Attr("frame", Layout is "bar" or "banner" ? Layout : "inline")}></div>";
        var frame = Frame is "slideout" or "bottom" or "fullscreen" ? Frame : "modal";
        var text = string.IsNullOrWhiteSpace(Label) ? "Buy now" : Label;
        return $"<button type=\"button\" class=\"button-1 plandalf-buy\"{Attr("present", Slug)}{mode}{Attr("frame", frame)}{Attr("size", Size)}{Attr("apply-promo", Timer)}>{WebUtility.HtmlEncode(text)}</button>";
    }
}

public class Options
{
    public string Host { get; set; } = "admin.plandalf.dev";
    public string Mode { get; set; } = "live";
    public bool Sitewide { get; set; }
    public List<Element> Elements { get; set; } = new();

    public bool ValidHost => Host is { Length: <= 253 } &&
        Regex.IsMatch(Host, @"\A(?:[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\.)+plandalf\.dev\z");

    public string Script(bool used) => ValidHost && (used || Sitewide)
        ? $"<script async src=\"https://{Host}/js/plandalf-sdk.js\"></script>" : "";
}
