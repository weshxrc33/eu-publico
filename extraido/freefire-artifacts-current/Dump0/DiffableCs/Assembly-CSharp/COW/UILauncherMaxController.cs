// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILauncherMaxController : UIPopupSpecialWindowController // TypeDefIndex: 22443
{

	// Fields
	private UILauncherMaxView m_View; // 0xF0
	private string m_MaxStore; // 0xF8
	private string m_MaxWebsite; // 0x100
	private string m_MaxVideo; // 0x108
	protected Action m_OnClose; // 0x110
	private const string BG_CDN_URL = "https://freefiremobile-a.akamaihd.net/common/OB23/version/Patch_Max_Bg_<FF_LANGUAGE>.png";

	// Methods

	// RVA: 0x3ACFB14 Offset: 0x3ACFB14 VA: 0x3ACFB14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ACFEA4 Offset: 0x3ACFEA4 VA: 0x3ACFEA4
	private void OnGotoVideoBtnClick() { }

	// RVA: 0x3AD032C Offset: 0x3AD032C VA: 0x3AD032C
	private void OnCloseBtnClick() { }

	// RVA: 0x3AD03C4 Offset: 0x3AD03C4 VA: 0x3AD03C4
	public void SetOnClose(Action onclose) { }

	// RVA: 0x3AD0434 Offset: 0x3AD0434 VA: 0x3AD0434
	public void SetInfo(string max_store, string max_web, string max_video) { }

	// RVA: 0x3AD0640 Offset: 0x3AD0640 VA: 0x3AD0640
	private void OnGotoWebsiteBtnClick() { }

	// RVA: 0x3AD06F4 Offset: 0x3AD06F4 VA: 0x3AD06F4
	private void OnNormalUpdateBtnClick() { }

	// RVA: 0x3AD079C Offset: 0x3AD079C VA: 0x3AD079C
	private void OnMaxDownloadBtnClick() { }

	// RVA: 0x3ACFF10 Offset: 0x3ACFF10 VA: 0x3ACFF10
	private UILauncherWebViewLiteController CreateVideoWebView() { }

	// RVA: 0x3AD0850 Offset: 0x3AD0850 VA: 0x3AD0850
	public void .ctor() { }

	// RVA: 0x3AD0858 Offset: 0x3AD0858 VA: 0x3AD0858
	public void <>iFixBaseProxy_OnUIInit() { }
}
