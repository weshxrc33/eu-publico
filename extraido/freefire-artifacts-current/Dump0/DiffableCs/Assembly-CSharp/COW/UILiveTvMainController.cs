// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILiveTvMainController : UINavigationController // TypeDefIndex: 22511
{

	// Fields
	private UILiveTvView m_View; // 0x128
	private WebView m_WebViewTournament; // 0x130
	private WebView m_WebViewLiveTV; // 0x138
	private WebView m_WebViewBooyahTv; // 0x140
	private WebView.Rect m_WebViewRect; // 0x148
	private UIModelLiveTv m_ModelLiveTv; // 0x150

	// Properties
	public bool IsTournamentWebViewOpen { get; }
	public bool IsTournamentWebViewVisible { get; }
	private WebView TournamentWebView { get; }
	private WebView LiveTvWebView { get; }
	private WebView BooyahTvWebView { get; }

	// Methods

	// RVA: 0x3B334B4 Offset: 0x3B334B4 VA: 0x3B334B4
	public bool get_IsTournamentWebViewOpen() { }

	// RVA: 0x3B33540 Offset: 0x3B33540 VA: 0x3B33540
	public bool get_IsTournamentWebViewVisible() { }

	// RVA: 0x3B33604 Offset: 0x3B33604 VA: 0x3B33604
	public void RestoreTournamentWebViewVisibility() { }

	// RVA: 0x3B336BC Offset: 0x3B336BC VA: 0x3B336BC
	private WebView get_TournamentWebView() { }

	// RVA: 0x3B33784 Offset: 0x3B33784 VA: 0x3B33784
	private WebView get_LiveTvWebView() { }

	// RVA: 0x3B3384C Offset: 0x3B3384C VA: 0x3B3384C
	private WebView get_BooyahTvWebView() { }

	// RVA: 0x3B33914 Offset: 0x3B33914 VA: 0x3B33914
	private static void HideIfCreated(WebView webView) { }

	// RVA: 0x3B33988 Offset: 0x3B33988 VA: 0x3B33988
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B33A34 Offset: 0x3B33A34 VA: 0x3B33A34 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x3B33A90 Offset: 0x3B33A90 VA: 0x3B33A90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B3468C Offset: 0x3B3468C VA: 0x3B3468C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3B34718 Offset: 0x3B34718 VA: 0x3B34718 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x3B347F8 Offset: 0x3B347F8 VA: 0x3B347F8 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3B3539C Offset: 0x3B3539C VA: 0x3B3539C Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3B355BC Offset: 0x3B355BC VA: 0x3B355BC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3B3565C Offset: 0x3B3565C VA: 0x3B3565C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B34CA8 Offset: 0x3B34CA8 VA: 0x3B34CA8
	private void OnTournamentClick() { }

	// RVA: 0x3B35174 Offset: 0x3B35174 VA: 0x3B35174
	private void OnBooyahTVBtnClick() { }

	// RVA: 0x3B34F4C Offset: 0x3B34F4C VA: 0x3B34F4C
	private void OnLiveBtnClick() { }

	// RVA: 0x3B34494 Offset: 0x3B34494 VA: 0x3B34494
	private WebView.Rect WebViewRect() { }

	// RVA: 0x3B35768 Offset: 0x3B35768 VA: 0x3B35768
	private void RefreshWebView() { }

	// RVA: 0x3B357E0 Offset: 0x3B357E0 VA: 0x3B357E0 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x3B3550C Offset: 0x3B3550C VA: 0x3B3550C
	private WebView CurrentWebView() { }

	// RVA: 0x3B358F0 Offset: 0x3B358F0 VA: 0x3B358F0
	public void .ctor() { }

	// RVA: 0x3B35978 Offset: 0x3B35978 VA: 0x3B35978
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x3B35980 Offset: 0x3B35980 VA: 0x3B35980
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B35988 Offset: 0x3B35988 VA: 0x3B35988
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3B35990 Offset: 0x3B35990 VA: 0x3B35990
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x3B35998 Offset: 0x3B35998 VA: 0x3B35998
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3B359A0 Offset: 0x3B359A0 VA: 0x3B359A0
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3B359A8 Offset: 0x3B359A8 VA: 0x3B359A8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3B359B0 Offset: 0x3B359B0 VA: 0x3B359B0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3B359B8 Offset: 0x3B359B8 VA: 0x3B359B8
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}
