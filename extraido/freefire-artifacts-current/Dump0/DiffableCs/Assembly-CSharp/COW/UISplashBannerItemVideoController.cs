// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISplashBannerItemVideoController : UIWebViewWindowBaseController // TypeDefIndex: 23510
{

	// Fields
	private UISplashBannerItemVideoView m_View; // 0x128
	private SplashBannerInfo m_SplashBannerInfo; // 0x130
	public Action<bool> m_UICloseCallBack; // 0x138
	private bool m_WillGotoNavigation; // 0x140
	public ulong m_StartShowTime; // 0x148

	// Methods

	// RVA: 0x3FF4BEC Offset: 0x3FF4BEC VA: 0x3FF4BEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FF4C98 Offset: 0x3FF4C98 VA: 0x3FF4C98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FF5044 Offset: 0x3FF5044 VA: 0x3FF5044
	public void SetData(SplashBannerInfo info) { }

	// RVA: 0x3FF5110 Offset: 0x3FF5110 VA: 0x3FF5110
	public void OnTweenFinish() { }

	// RVA: 0x3FF51E4 Offset: 0x3FF51E4 VA: 0x3FF51E4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3FF5378 Offset: 0x3FF5378 VA: 0x3FF5378 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3FF53DC Offset: 0x3FF53DC VA: 0x3FF53DC Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3FF543C Offset: 0x3FF543C VA: 0x3FF543C
	private void OnGotoNavigation() { }

	// RVA: 0x3FF55F0 Offset: 0x3FF55F0 VA: 0x3FF55F0
	public void .ctor() { }

	// RVA: 0x3FF55F8 Offset: 0x3FF55F8 VA: 0x3FF55F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FF5600 Offset: 0x3FF5600 VA: 0x3FF5600
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3FF5608 Offset: 0x3FF5608 VA: 0x3FF5608
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3FF5610 Offset: 0x3FF5610 VA: 0x3FF5610
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
