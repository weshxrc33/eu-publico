// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILeaderBoardTitleProfileItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 22476
{

	// Fields
	private UILeaderBoardTitleProfileItemView m_View; // 0xB0
	private UILeaderBoardTitleCommonController m_LeaderBoardTitleCommonController; // 0xB8
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0xC0
	private UILeaderBoardTitleProfileController m_ParentCtrl; // 0xC8
	private int m_Index; // 0xD0
	private uint m_TitleID; // 0xD4
	private ELeaderBoardTitleType m_TitleType; // 0xD8

	// Properties
	private UILeaderBoardTitleProfileController ParentCtrl { get; }

	// Methods

	// RVA: 0x3B16F78 Offset: 0x3B16F78 VA: 0x3B16F78
	private UILeaderBoardTitleProfileController get_ParentCtrl() { }

	// RVA: 0x3B17104 Offset: 0x3B17104 VA: 0x3B17104 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3B17160 Offset: 0x3B17160 VA: 0x3B17160
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B1720C Offset: 0x3B1720C VA: 0x3B1720C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B17548 Offset: 0x3B17548 VA: 0x3B17548
	public void SetViewData(object data, int data_index) { }

	// RVA: 0x3B16214 Offset: 0x3B16214 VA: 0x3B16214
	public void RefreshTitleEquip(bool isShow) { }

	// RVA: 0x3B17C40 Offset: 0x3B17C40 VA: 0x3B17C40
	private void OnSelectButtonClick() { }

	// RVA: 0x3B15810 Offset: 0x3B15810 VA: 0x3B15810
	public void OnItemBtnSelect() { }

	// RVA: 0x3B157A4 Offset: 0x3B157A4 VA: 0x3B157A4
	public void OnItemBtnUnSelect() { }

	// RVA: 0x3B17D28 Offset: 0x3B17D28 VA: 0x3B17D28 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3B17BAC Offset: 0x3B17BAC VA: 0x3B17BAC
	private void SetTransformPosX(int offestX, Transform transform) { }

	// RVA: 0x3B17D8C Offset: 0x3B17D8C VA: 0x3B17D8C Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3B17E20 Offset: 0x3B17E20 VA: 0x3B17E20 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3B17EB8 Offset: 0x3B17EB8 VA: 0x3B17EB8 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x3B17FB0 Offset: 0x3B17FB0 VA: 0x3B17FB0
	public void .ctor() { }

	// RVA: 0x3B18038 Offset: 0x3B18038 VA: 0x3B18038
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3B180B4 Offset: 0x3B180B4 VA: 0x3B180B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B180BC Offset: 0x3B180BC VA: 0x3B180BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
