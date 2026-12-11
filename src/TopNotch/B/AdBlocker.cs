using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.Web.WebView2.Core;
using W;

namespace B;

/// <summary>
/// Built-in ad and tracker blocking for the Web drawer (pinned sites, previews and pop-ups).
/// Third-party ad requests are refused before they leave the page, then common ad shells are
/// hidden so the blocked slot does not leave a blank hole.
/// </summary>
internal static class AdBlocker
{
	private static readonly object Marker = new object();

	private static readonly ConditionalWeakTable<CoreWebView2, object> Attached = new ConditionalWeakTable<CoreWebView2, object>();

	private static readonly HashSet<string> BlockedHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"doubleclick.net",
		"googlesyndication.com",
		"googleadservices.com",
		"googletagservices.com",
		"googletagmanager.com",
		"google-analytics.com",
		"adservice.google.com",
		"amazon-adsystem.com",
		"adnxs.com",
		"adsrvr.org",
		"criteo.com",
		"criteo.net",
		"taboola.com",
		"outbrain.com",
		"pubmatic.com",
		"rubiconproject.com",
		"openx.net",
		"casalemedia.com",
		"contextweb.com",
		"sharethrough.com",
		"teads.tv",
		"smartadserver.com",
		"adform.net",
		"flashtalking.com",
		"serving-sys.com",
		"moatads.com",
		"doubleverify.com",
		"adsafeprotected.com",
		"scorecardresearch.com",
		"quantserve.com",
		"zedo.com",
		"revcontent.com",
		"mgid.com",
		"propellerads.com",
		"popads.net",
		"adroll.com",
		"yieldmo.com",
		"3lift.com",
		"indexww.com",
		"sovrn.com",
		"lijit.com",
		"gumgum.com",
		"spotxchange.com",
		"playwire.com",
		"media.net",
		"adsterra.com",
		"exoclick.com",
		"exosrv.com",
		"juicyads.com",
		"trafficjunky.net",
		"hilltopads.net",
		"clickadu.com",
		"popcash.net",
		"onclickads.net"
	};

	private const string DocumentScript = """
		(function () {
			if (window.__topnotchAdBlock) return;
			window.__topnotchAdBlock = true;

			var selectors = [
				'ins.adsbygoogle',
				'[id^="google_ads_iframe"]',
				'iframe[src*="doubleclick.net"]',
				'iframe[src*="googlesyndication.com"]',
				'iframe[src*="amazon-adsystem.com"]',
				'iframe[src*="adnxs.com"]',
				'[data-ad-client]',
				'[data-ad-slot]',
				'[data-ad-unit]',
				'[aria-label="Advertisement" i]',
				'[aria-label="Ads" i]',
				'[class*="advertisement" i]',
				'[id*="advertisement" i]',
				'[class*="ad-banner" i]',
				'[class*="ad-container" i]',
				'[class*="ad-slot" i]',
				'[id*="ad-banner" i]',
				'[id*="ad-container" i]',
				'[id*="ad-slot" i]',
				'[class*="sponsored-content" i]',
				'[class*="sponsored-post" i]',
				'[class*="native-ad" i]',
				'[id*="taboola" i]',
				'[class*="taboola" i]',
				'[id*="outbrain" i]',
				'[class*="outbrain" i]',
				'.ytp-ad-overlay-slot',
				'.ytp-ad-image-overlay',
				'.ytp-ad-player-overlay-layout',
				'#player-ads',
				'#masthead-ad',
				'ytd-display-ad-renderer',
				'ytd-promoted-sparkles-web-renderer',
				'ytd-ad-slot-renderer',
				'ytd-in-feed-ad-layout-renderer',
				'ytd-promoted-video-renderer'
			];
			var combined = selectors.join(',');
			var styleId = 'topnotch-adblock-style';

			function addStyle() {
				if (!document.head || document.getElementById(styleId)) return;
				var style = document.createElement('style');
				style.id = styleId;
				style.textContent = combined + '{display:none !important}';
				document.head.appendChild(style);
			}

			function hide(root) {
				try {
					var scope = (root && root.querySelectorAll) ? root : document;
					var nodes = scope.querySelectorAll(combined);
					for (var i = 0; i < nodes.length; i++) {
						if (nodes[i].getAttribute('data-topnotch-ad') === '1') continue;
						nodes[i].setAttribute('data-topnotch-ad', '1');
						nodes[i].style.setProperty('display', 'none', 'important');
					}
				} catch (e) {}
			}

			var scheduled = null;
			var lastScan = 0;
			function schedule() {
				if (scheduled) return;
				var wait = Math.max(300, 1000 - (Date.now() - lastScan));
				scheduled = setTimeout(function () {
					scheduled = null;
					lastScan = Date.now();
					addStyle();
					hide(document);
				}, wait);
			}

			function start() {
				addStyle();
				hide(document);
				try {
					new MutationObserver(schedule).observe(document.documentElement, { childList: true, subtree: true });
				} catch (e) {}
			}

			if (document.documentElement) {
				start();
			} else {
				document.addEventListener('DOMContentLoaded', start, { once: true });
			}
			document.addEventListener('DOMContentLoaded', schedule, { once: true });
			window.addEventListener('load', schedule, { once: true });

			setInterval(function () {
				try {
					var skip = document.querySelector('.ytp-ad-skip-button, .ytp-skip-ad-button, .ytp-ad-skip-button-modern, .ytp-ad-skip-button-slot button');
					if (skip) skip.click();
					var ad = document.querySelector('.ad-showing video.html5-main-video, .ad-showing video');
					if (ad && isFinite(ad.duration) && ad.duration > 0) {
						ad.currentTime = Math.max(0, ad.duration - 0.1);
						if (ad.play) {
							var playing = ad.play();
							if (playing && playing.catch) playing.catch(function () {});
						}
					}
					var overlay = document.querySelector('.ytp-ad-player-overlay-layout, .ytp-ad-overlay-slot');
					if (overlay) overlay.style.setProperty('display', 'none', 'important');
				} catch (e) {}
			}, 500);
		})();
		""";

	internal static void Attach(CoreWebView2 webView)
	{
		if (webView == null || Attached.TryGetValue(webView, out _))
		{
			return;
		}
		Attached.Add(webView, Marker);
		try
		{
			webView.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
			webView.WebResourceRequested += OnWebResourceRequested;
			_ = webView.AddScriptToExecuteOnDocumentCreatedAsync(DocumentScript);
		}
		catch (Exception ex)
		{
			WA.o__dup100001("Ad blocker: " + ex.Message);
		}
	}

	private static void OnWebResourceRequested(object? sender, CoreWebView2WebResourceRequestedEventArgs e)
	{
		try
		{
			if (sender is not CoreWebView2 webView || !Uri.TryCreate(e.Request.Uri, UriKind.Absolute, out Uri uri))
			{
				return;
			}
			if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
			{
				return;
			}
			if (!ShouldBlock(uri))
			{
				return;
			}
			e.Response = webView.Environment.CreateWebResourceResponse(new MemoryStream(), 403, "Blocked", "Content-Type: text/plain");
		}
		catch
		{
			// One refused request must never take the page down.
		}
	}

	internal static bool ShouldBlock(Uri uri)
	{
		string host = uri.Host;
		string current = host;
		while (!string.IsNullOrEmpty(current))
		{
			if (BlockedHosts.Contains(current))
			{
				return true;
			}
			int dot = current.IndexOf('.');
			if (dot < 0)
			{
				break;
			}
			current = current.Substring(dot + 1);
		}

		string path = uri.AbsolutePath;
		if (IsHostOrSubdomain(host, "youtube.com") && (path.StartsWith("/api/stats/ads", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/pagead/", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/ptracking", StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		if (IsHostOrSubdomain(host, "google.com") && path.StartsWith("/pagead/", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private static bool IsHostOrSubdomain(string host, string domain)
	{
		if (host.Equals(domain, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase);
	}
}
