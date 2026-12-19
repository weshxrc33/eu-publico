// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class WebViewSettingDataManager : SingletonModule<WebViewSettingDataManager> // TypeDefIndex: 27515
{

	// Fields
	private static readonly char[] DOMAIN_LIST_SEPARATORS; // 0x0
	private List<WebViewSettingDesc> m_WebViewSettingDataList; // 0x18
	private List<WebExternalBrowserLimit> m_WebViewExternalBrowserDataList; // 0x20
	private WebViewRegionalSettingsDesc m_WebViewRegionalSettings; // 0x28
	private List<string> _DomainBlacklist_WebView; // 0x30
	private List<string> _DomainWhitelist_GarenaToken; // 0x38
	private List<string> _DomainWhitelist_Clipboard; // 0x40
	private List<string> _DomainWhitelist_Download; // 0x48

	// Properties
	public List<WebViewSettingDesc> WebViewSettingDataList { get; }
	public List<WebExternalBrowserLimit> WebViewExternalBrowserDataList { get; }
	public WebViewRegionalSettingsDesc WebViewRegionalSettings { get; }
	public List<string> DomainBlacklist_WebView { get; }
	public List<string> DomainWhitelist_GarenaToken { get; }
	public List<string> DomainWhitelist_Download { get; }

	// Methods

	// RVA: 0x4E39AF8 Offset: 0x4E39AF8 VA: 0x4E39AF8
	public static string GetDomain(string url) { }

	// RVA: 0x4E39D0C Offset: 0x4E39D0C VA: 0x4E39D0C
	public static bool IsSystemCalendarUseAllowed(string url, string permission) { }

	// RVA: 0x4E39D74 Offset: 0x4E39D74 VA: 0x4E39D74
	public bool IsClipboardUseAllowed(string url, out string domain, out string matchedDomain) { }

	// RVA: 0x4E3A290 Offset: 0x4E3A290 VA: 0x4E3A290
	public static bool IsSystemCalendarPermission(string permission) { }

	// RVA: 0x4E3A3AC Offset: 0x4E3A3AC VA: 0x4E3A3AC
	private static bool DomainMatches(string domain, string allowedDomain) { }

	// RVA: 0x4E39E80 Offset: 0x4E39E80 VA: 0x4E39E80
	public string MatchDomainWithList(string domain, IEnumerable<string> list) { }

	// RVA: -1 Offset: -1
	public string MatchDomainWithList<T>(string domain, IEnumerable<T> list, Func<T, string> getter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F89B0 Offset: 0x79F89B0 VA: 0x79F89B0
	|-WebViewSettingDataManager.MatchDomainWithList<object>
	|
	|-RVA: 0x79F8A94 Offset: 0x79F8A94 VA: 0x79F8A94
	|-WebViewSettingDataManager.MatchDomainWithList<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x4E3A4C0 Offset: 0x4E3A4C0 VA: 0x4E3A4C0
	public List<WebViewSettingDesc> get_WebViewSettingDataList() { }

	// RVA: 0x4E3A518 Offset: 0x4E3A518 VA: 0x4E3A518
	public List<WebExternalBrowserLimit> get_WebViewExternalBrowserDataList() { }

	// RVA: 0x4E3A570 Offset: 0x4E3A570 VA: 0x4E3A570
	public WebViewRegionalSettingsDesc get_WebViewRegionalSettings() { }

	// RVA: 0x4E3A5C8 Offset: 0x4E3A5C8 VA: 0x4E3A5C8
	public List<string> get_DomainBlacklist_WebView() { }

	// RVA: 0x4E3A620 Offset: 0x4E3A620 VA: 0x4E3A620
	public List<string> get_DomainWhitelist_GarenaToken() { }

	// RVA: 0x4E3A678 Offset: 0x4E3A678 VA: 0x4E3A678
	public List<string> get_DomainWhitelist_Download() { }

	// RVA: 0x4E3A6D8 Offset: 0x4E3A6D8 VA: 0x4E3A6D8
	public void ProcessRegionalSettings(WebViewRegionalSettingsDesc regionalSettings) { }

	// RVA: 0x4E3A740 Offset: 0x4E3A740 VA: 0x4E3A740
	public void ProcessDomainListing(List<WebLimitDesc> domainListing) { }

	// RVA: 0x4E3AC44 Offset: 0x4E3AC44 VA: 0x4E3AC44 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4E3ACA0 Offset: 0x4E3ACA0 VA: 0x4E3ACA0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4E3AE58 Offset: 0x4E3AE58 VA: 0x4E3AE58
	public void ProcessSettingData(CSWebViewSettingDescRes res) { }

	// RVA: 0x4E3AF2C Offset: 0x4E3AF2C VA: 0x4E3AF2C
	public void ProcessExternalBrowserData(List<WebExternalBrowserLimit> data) { }

	// RVA: 0x4E3AF94 Offset: 0x4E3AF94 VA: 0x4E3AF94
	public void .ctor() { }

	// RVA: 0x4E3B150 Offset: 0x4E3B150 VA: 0x4E3B150
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class UrlLimitType // TypeDefIndex: 27514
{

	// Fields
	public const uint WHITELIST_GARENA_TOKEN = 1;
	public const uint BLACKLIST_WEBVIEW = 2;
	public const uint WHITELIST_CLIPBOARD = 3;
	public const uint WHITELIST_DOWNLOAD = 4;
}
