# Plandalf Checkouts and Deadline timers

Place Buy buttons, inline Checkouts and Deadline timers in storefront widget zones. The widget leaves the store cart and native checkout alone.

You need a Plandalf account and an existing Checkout or Deadline timer. [Checkouts](https://plandalf.com/pricing) are Free for your first $2k in sales.

## Install

1. Download `Widgets.Plandalf-1.0.0.zip` from the [latest GitHub release](https://github.com/plandalf/plandalf-nopcommerce/releases/latest). Use nopCommerce 4.90 or 4.80. The 4.80 build has only been compile tested.
2. In Configuration > Local plugins, choose Upload plugin or theme and upload the ZIP intact. Select Restart application to apply changes. Find Plandalf Checkouts and Deadline timers in the list, select Install, then restart the application again.
3. Choose Configure. Installation activates the widget. Choose all stores or a store. Saving for one store copies both settings and elements into a separate configuration. Reset to all stores discards that copy.

The setup guide with screenshots is at [plandalf.com/docs/websites/nopcommerce](https://plandalf.com/docs/websites/nopcommerce).

## Place an element

Set the host and default mode first. Use Test while checking your page. The default is Live. Use admin.plandalf.dev for Checkouts or your shop's own subdomain of plandalf.dev. Deadline timers require the shop host. Omit the protocol, port and path.

Select an element and paste its slug. For a Buy button, enter button text and choose a frame. Size and a Deadline timer slug are optional. An inline Checkout appears in the page. For a Deadline timer, choose Inline, Bar or Banner.

Choose the top of the home page, a product, category or topic page, or the start of content on every page. For a specific product, category or topic, select its page type, expand More options and enter its numeric ID. Leave the ID empty for all pages of that type. Select Add element. Check the page signed out. To change an element, remove it and add its replacement. On a simple product page the button appears after the cart controls, before the wishlist in the product action row. Themes can override `.plandalf-buy`. Custom themes must render the selected zone and the body end widget zone.

## Test before you sell

Test needs your site's address in Plandalf under **Settings → Advanced → Test domains**, and a Stripe test account. Without both, buyers get a live checkout even when the mode is Test. Look for the yellow **Test mode** strip before you pay with a test card. See [Test mode](https://plandalf.com/docs/get-started/test-mode).

## Network and removal

On pages with an element, the visitor's browser loads one asynchronous script from `https://<host>/js/plandalf-sdk.js`. Load on every page also requests it on other storefront pages and is off by default. The widget stores no account credentials and makes no server requests to Plandalf. For sites with a content security policy see [the required sources](https://plandalf.com/docs/help/troubleshooting#csp).

Uninstall through Local plugins before removing the files. This deletes widget settings and elements for all stores.

## Development

Use .NET SDK 10. Set NopDir to the absolute path of an extracted 4.90 web distribution containing the Nop assemblies. The default is .sandbox/4.90.8. Set Nop480Dir to the 4.80 web directory for packaging (default .sandbox/4.80.9). Run `./test.sh` and then `./package.sh` with zip installed.

MIT licence. See LICENSE.
