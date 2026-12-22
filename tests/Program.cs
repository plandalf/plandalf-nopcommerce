using Nop.Plugin.Widgets.Plandalf;

var count = 0;
void Check(bool pass)
{
    if (!pass)
        throw new Exception($"Check {count + 1} failed");
    count++;
}

var options = new Options();
Check(options.Script(false) == "");
Check(options.Script(true) == "<script async src=\"https://admin.plandalf.dev/js/plandalf-sdk.js\"></script>");
options.Sitewide = true;
Check(options.Script(false) == options.Script(true));
foreach (var bad in new[] { null, "", "plandalf.dev", ".plandalf.dev", "x..plandalf.dev",
    "-x.plandalf.dev", "x-.plandalf.dev", "x.plandalf.dev:443", "x.plandalf.dev/", "x.plandalf.dev.evil",
    "https://shop.plandalf.dev", "a@b.plandalf.dev", "x.plandalf.dev\n", new string('a', 64) + ".plandalf.dev" })
{
    options.Host = bad;
    Check(!options.ValidHost && options.Script(true) == "");
}
options.Host = "a.shop-1.plandalf.dev";
Check(options.ValidHost);
var e = new Element();
Check(e.Render("test") == "");
e.Slug = "lesson";
Check(e.Render("test") == "<button type=\"button\" class=\"button-1 plandalf-buy\" data-plandalf-present=\"lesson\" data-plandalf-mode=\"test\" data-plandalf-frame=\"modal\">Buy now</button>");
e.Label = "<b>&";
e.Size = e.Timer = e.Slug = "\" onclick=\"";
Check(!e.Render("live").Contains("onclick=\"") && e.Render("live").Contains("&lt;b&gt;&amp;"));
foreach (var frame in new[] { "modal", "slideout", "bottom", "fullscreen" })
{
    e.Frame = frame;
    Check(e.Render("test").Contains($"frame=\"{frame}\""));
}
e.Frame = "unsafe";
Check(e.Render("bad").Contains("mode=\"live\" data-plandalf-frame=\"modal\""));
e.Slug = "lesson";
e.Kind = "Checkout";
e.Mode = "test";
Check(e.Render("live") == "<div data-plandalf-mount=\"lesson\" data-plandalf-mode=\"test\"></div>");
e.Kind = "Timer";
foreach (var layout in new[] { "bar", "banner", "inline" })
{
    e.Layout = layout;
    Check(e.Render("live") == $"<div data-plandalf-promo=\"lesson\" data-plandalf-frame=\"{layout}\"></div>");
}
e.Target = 1;
Check(!e.Valid);
foreach (var zone in new[] { "Product", "Category", "Topic" })
{
    e.Zone = zone;
    Check(e.Valid && e.Matches(zone, 1) && !e.Matches(zone, 2) && !e.Matches(zone, null) && !e.Matches("Home", 1));
}
e.Zone = "All";
e.Target = null;
Check(e.Valid && e.Matches("All", null));
Console.WriteLine($"{count} checks passed");
