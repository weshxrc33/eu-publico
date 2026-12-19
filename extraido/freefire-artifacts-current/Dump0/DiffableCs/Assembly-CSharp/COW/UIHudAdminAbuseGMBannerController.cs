// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGMBannerController : UIBaseController // TypeDefIndex: 15783
{

	// Fields
	private const int IconLoadCount = 2;
	private UIHudAdminAbuseGMBannerView m_View; // 0xB0
	private UILabel m_GameMasterName; // 0xB8
	private Action m_OnIconsReady; // 0xC0
	private int m_PendingIconCount; // 0xC8

	// Methods

	// RVA: 0x1AD8384 Offset: 0x1AD8384 VA: 0x1AD8384
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AD8430 Offset: 0x1AD8430 VA: 0x1AD8430 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AD860C Offset: 0x1AD860C VA: 0x1AD860C
	public void SetViewData(AdminAbuseMatchResultData data, Action onIconsReady) { }

	// RVA: 0x1AD87A8 Offset: 0x1AD87A8 VA: 0x1AD87A8
	private void SetCDNImage(UINetworkTexture texture, string url) { }

	// RVA: 0x1AD8930 Offset: 0x1AD8930 VA: 0x1AD8930
	private void OnIconLoaded() { }

	// RVA: 0x1AD89D0 Offset: 0x1AD89D0 VA: 0x1AD89D0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1AD8A40 Offset: 0x1AD8A40 VA: 0x1AD8A40
	public void .ctor() { }

	// RVA: 0x1AD8AC8 Offset: 0x1AD8AC8 VA: 0x1AD8AC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AD8AD0 Offset: 0x1AD8AD0 VA: 0x1AD8AD0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
