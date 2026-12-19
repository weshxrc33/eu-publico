// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisOverviewPopupWndController : UIPopupWindowController // TypeDefIndex: 17137
{

	// Fields
	private UIGachaIchisOverviewPopupWndView m_View; // 0xF0
	private UIModelIchis m_ModelIchis; // 0xF8
	private List<UIGachaIchisOverviewItemController> m_ItemCtrls; // 0x100
	private bool m_IsRewardVisible; // 0x108
	private uint m_ChestId; // 0x10C
	private uint m_ChestSubId; // 0x110

	// Methods

	// RVA: 0x20DE984 Offset: 0x20DE984 VA: 0x20DE984
	public static ResourceID GetResourceID() { }

	// RVA: 0x20DEA38 Offset: 0x20DEA38 VA: 0x20DEA38 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20DED28 Offset: 0x20DED28 VA: 0x20DED28 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20DEDD8 Offset: 0x20DEDD8 VA: 0x20DEDD8
	public void SetChestIds(uint chestId, uint chestSubId) { }

	// RVA: 0x20DEE58 Offset: 0x20DEE58 VA: 0x20DEE58
	private void OnClose() { }

	// RVA: 0x20DEEBC Offset: 0x20DEEBC VA: 0x20DEEBC
	private void OnToggleRewardBtnClick() { }

	// RVA: 0x20DF05C Offset: 0x20DF05C VA: 0x20DF05C
	public void RefreshUI() { }

	// RVA: 0x20DF328 Offset: 0x20DF328 VA: 0x20DF328
	private void RefreshPoolNumLabel() { }

	// RVA: 0x20DF4C8 Offset: 0x20DF4C8 VA: 0x20DF4C8
	private List<IchisOverviewTierData> BuildTierData() { }

	// RVA: 0x20DF950 Offset: 0x20DF950 VA: 0x20DF950
	private void ClearItems() { }

	// RVA: 0x20DFA64 Offset: 0x20DFA64 VA: 0x20DFA64
	public void .ctor() { }

	// RVA: 0x20DFAF0 Offset: 0x20DFAF0 VA: 0x20DFAF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20DFAF8 Offset: 0x20DFAF8 VA: 0x20DFAF8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
