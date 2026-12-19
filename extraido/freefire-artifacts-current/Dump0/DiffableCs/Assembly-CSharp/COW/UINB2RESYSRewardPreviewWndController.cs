// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSRewardPreviewWndController : UIPopupWindowController // TypeDefIndex: 15108
{

	// Fields
	private UINB2RESYSRewardPreviewWndView m_View; // 0xF0
	private List<UIStandardItemMiniController> m_ItemCtrls; // 0xF8
	private bool m_Claimed; // 0x100
	private List<BaseItemInfo> m_Rewards; // 0x108
	private bool m_DelaySetting; // 0x110

	// Methods

	// RVA: 0x186ACFC Offset: 0x186ACFC VA: 0x186ACFC
	public static ResourceID GetResourceID() { }

	// RVA: 0x186ADA8 Offset: 0x186ADA8 VA: 0x186ADA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x186B18C Offset: 0x186B18C VA: 0x186B18C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x186AFA4 Offset: 0x186AFA4 VA: 0x186AFA4
	public void SetRewardInfo(List<BaseItemInfo> rewards, bool claimed = false) { }

	// RVA: 0x186B6DC Offset: 0x186B6DC VA: 0x186B6DC Slot: 58
	public override string CustomTitle() { }

	// RVA: 0x186B368 Offset: 0x186B368 VA: 0x186B368
	private void ShowOnGrid(UIGrid grid) { }

	// RVA: 0x186B75C Offset: 0x186B75C VA: 0x186B75C
	public void .ctor() { }

	// RVA: 0x186B7E8 Offset: 0x186B7E8 VA: 0x186B7E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x186B7F0 Offset: 0x186B7F0 VA: 0x186B7F0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x186B7F8 Offset: 0x186B7F8 VA: 0x186B7F8
	public string <>iFixBaseProxy_CustomTitle() { }
}
