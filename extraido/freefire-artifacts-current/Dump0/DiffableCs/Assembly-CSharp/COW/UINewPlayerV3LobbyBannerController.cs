// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewPlayerV3LobbyBannerController : UIBaseController // TypeDefIndex: 18113
{

	// Fields
	private UIStandardItemMiniController m_StandardItemMiniCtrl; // 0xB0
	private UINewPlayerV3LobbyBannerView m_View; // 0xB8
	private UINewPlayerV3LobbyBannerController.EState m_State; // 0xC0
	private Vector3 m_DefaultLabelLocPos; // 0xC4
	private Vector3 m_DefaultRewardConLocPos; // 0xD0
	private const int HideKellyLabelX = 26;
	private const int HideKellyRewardContX = -91;

	// Methods

	// RVA: 0x2640EF0 Offset: 0x2640EF0 VA: 0x2640EF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2640F9C Offset: 0x2640F9C VA: 0x2640F9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2641200 Offset: 0x2641200 VA: 0x2641200 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2641264 Offset: 0x2641264 VA: 0x2641264 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x26412C8 Offset: 0x26412C8 VA: 0x26412C8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x264132C Offset: 0x264132C VA: 0x264132C
	public void SetViewData(AwardDesc itemInfo, bool showKelly) { }

	// RVA: 0x2641658 Offset: 0x2641658 VA: 0x2641658
	private void SetState(UINewPlayerV3LobbyBannerController.EState state) { }

	// RVA: 0x2641834 Offset: 0x2641834 VA: 0x2641834
	public void .ctor() { }

	// RVA: 0x26418BC Offset: 0x26418BC VA: 0x26418BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26418C4 Offset: 0x26418C4 VA: 0x26418C4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x26418CC Offset: 0x26418CC VA: 0x26418CC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x26418D4 Offset: 0x26418D4 VA: 0x26418D4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EState // TypeDefIndex: 18112
{

	// Fields
	public int value__; // 0x0
	public const UINewPlayerV3LobbyBannerController.EState ShowKelly = 0;
	public const UINewPlayerV3LobbyBannerController.EState HideKelly = 1;
}
