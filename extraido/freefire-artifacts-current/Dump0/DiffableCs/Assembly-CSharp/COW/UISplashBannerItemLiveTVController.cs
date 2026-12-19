// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISplashBannerItemLiveTVController : UIWebViewWindowBaseController // TypeDefIndex: 23507
{

	// Fields
	private UISplashBannerItemLiveTVView m_View; // 0x128
	private SplashBannerInfo m_SplashBannerInfo; // 0x130
	public Action<bool> m_UICloseCallBack; // 0x138
	private bool m_WillGotoNavigation; // 0x140
	public ulong m_StartShowTime; // 0x148

	// Methods

	// RVA: 0x3FF1EF0 Offset: 0x3FF1EF0 VA: 0x3FF1EF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FF1F9C Offset: 0x3FF1F9C VA: 0x3FF1F9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FF2568 Offset: 0x3FF2568 VA: 0x3FF2568
	public void SetData(SplashBannerInfo info) { }

	// RVA: 0x3FF2790 Offset: 0x3FF2790 VA: 0x3FF2790
	private void OnBtnCloseClick() { }

	// RVA: 0x3FF2AC8 Offset: 0x3FF2AC8 VA: 0x3FF2AC8
	private void OnScaleTweenFinish() { }

	// RVA: 0x3FF2B2C Offset: 0x3FF2B2C VA: 0x3FF2B2C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3FF2CC0 Offset: 0x3FF2CC0 VA: 0x3FF2CC0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3FF2D24 Offset: 0x3FF2D24 VA: 0x3FF2D24 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3FF2D84 Offset: 0x3FF2D84 VA: 0x3FF2D84
	private void OnGotoNavigation() { }

	// RVA: 0x3FF2F38 Offset: 0x3FF2F38 VA: 0x3FF2F38
	private void OnPlayFullScreen() { }

	// RVA: 0x3FF30AC Offset: 0x3FF30AC VA: 0x3FF30AC
	public void .ctor() { }

	// RVA: 0x3FF30B4 Offset: 0x3FF30B4 VA: 0x3FF30B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FF30BC Offset: 0x3FF30BC VA: 0x3FF30BC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3FF30C4 Offset: 0x3FF30C4 VA: 0x3FF30C4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3FF30CC Offset: 0x3FF30CC VA: 0x3FF30CC
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
