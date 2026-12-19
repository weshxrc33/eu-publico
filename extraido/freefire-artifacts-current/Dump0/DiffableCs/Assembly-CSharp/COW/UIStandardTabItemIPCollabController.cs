// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardTabItemIPCollabController : UIStandardTabItemRemakeController, IUIModelDataChangeObserver // TypeDefIndex: 17223
{

	// Fields
	private UIModelIPCollab m_ModelIPCollab; // 0x178
	private UIModelInventory m_ModelInventory; // 0x180
	private static Color32 selectNumberLabelColor; // 0x0
	private static Color32 selectNumberLabelColorLow; // 0x4
	private static Color32 unselectNumberLabelColor; // 0x8
	private static Color32 unselectNumberLabelColorLow; // 0xC

	// Methods

	// RVA: 0x214A798 Offset: 0x214A798 VA: 0x214A798
	public static ResourceID GetResourceID() { }

	// RVA: 0x214A84C Offset: 0x214A84C VA: 0x214A84C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x214A974 Offset: 0x214A974 VA: 0x214A974 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x214A9D8 Offset: 0x214A9D8 VA: 0x214A9D8 Slot: 65
	protected override UIStandardSubTabItemController CreateSubTabItem(Transform container, bool isLastSubTab) { }

	// RVA: 0x214AAF4 Offset: 0x214AAF4 VA: 0x214AAF4 Slot: 64
	public override void CheckTagState() { }

	// RVA: 0x214B388 Offset: 0x214B388 VA: 0x214B388 Slot: 67
	public override void CheckTipButton() { }

	// RVA: 0x214AE4C Offset: 0x214AE4C VA: 0x214AE4C
	private void RefreshNumberLabel(uint iPCollabID) { }

	// RVA: 0x214B63C Offset: 0x214B63C VA: 0x214B63C
	public void SetSelectNumberLabel(string number) { }

	// RVA: 0x214B45C Offset: 0x214B45C VA: 0x214B45C
	private void RefreshRedPoint(uint IPCollabID) { }

	// RVA: 0x214B7A8 Offset: 0x214B7A8 VA: 0x214B7A8 Slot: 75
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x214B9EC Offset: 0x214B9EC VA: 0x214B9EC Slot: 76
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x214BA78 Offset: 0x214BA78 VA: 0x214BA78
	public void .ctor() { }

	// RVA: 0x214BB00 Offset: 0x214BB00 VA: 0x214BB00
	private static void .cctor() { }

	// RVA: 0x214BB88 Offset: 0x214BB88 VA: 0x214BB88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x214BB90 Offset: 0x214BB90 VA: 0x214BB90
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x214BB98 Offset: 0x214BB98 VA: 0x214BB98
	public UIStandardSubTabItemController <>iFixBaseProxy_CreateSubTabItem(Transform P0, bool P1) { }

	// RVA: 0x214BBA0 Offset: 0x214BBA0 VA: 0x214BBA0
	public void <>iFixBaseProxy_CheckTagState() { }

	// RVA: 0x214BBA8 Offset: 0x214BBA8 VA: 0x214BBA8
	public void <>iFixBaseProxy_CheckTipButton() { }
}
