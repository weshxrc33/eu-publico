// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINIP26SYSRewardPreviewWndController : UIPopupWindowController // TypeDefIndex: 15136
{

	// Fields
	private UINIP26SYSRewardPreviewWndView m_View; // 0xF0
	private List<UIStandardItemMiniController> m_ItemCtrls; // 0xF8
	private string m_DescTips; // 0x100
	private bool m_Claimed; // 0x108
	private List<BaseItemInfo> m_Rewards; // 0x110
	private bool m_DelaySetting; // 0x118

	// Methods

	// RVA: 0x1894140 Offset: 0x1894140 VA: 0x1894140
	public static ResourceID GetResourceID() { }

	// RVA: 0x18941EC Offset: 0x18941EC VA: 0x18941EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x189482C Offset: 0x189482C VA: 0x189482C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x18943EC Offset: 0x18943EC VA: 0x18943EC
	public void SetRewardInfo(List<BaseItemInfo> rewards, bool claimed = false, string desc = "") { }

	// RVA: 0x1894A08 Offset: 0x1894A08 VA: 0x1894A08
	public void .ctor() { }

	// RVA: 0x1894AC8 Offset: 0x1894AC8 VA: 0x1894AC8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1894AD0 Offset: 0x1894AD0 VA: 0x1894AD0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
