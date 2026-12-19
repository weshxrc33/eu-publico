// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIClanMemberItemController : UIClanBaseItemController, IUIModelDataChangeObserver // TypeDefIndex: 20070
{

	// Fields
	private UIClanMemberItemView m_View; // 0x148
	private UIModelClan m_ModelClan; // 0x150
	private UIModelUser m_ModelUser; // 0x158
	private UIModelFriends m_ModelFriends; // 0x160
	private ClanMember m_ClanMember; // 0x168
	private bool m_IsExpanded; // 0x170
	private int m_Index; // 0x174
	private int m_BGWidth; // 0x178

	// Methods

	// RVA: 0x2EF4D54 Offset: 0x2EF4D54 VA: 0x2EF4D54
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EF4E00 Offset: 0x2EF4E00 VA: 0x2EF4E00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EF539C Offset: 0x2EF539C VA: 0x2EF539C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2EF5B1C Offset: 0x2EF5B1C VA: 0x2EF5B1C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2EF5BD0 Offset: 0x2EF5BD0 VA: 0x2EF5BD0 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2EF5C84 Offset: 0x2EF5C84 VA: 0x2EF5C84 Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x2EF5D8C Offset: 0x2EF5D8C VA: 0x2EF5D8C
	private void OnAddFriendClick() { }

	// RVA: 0x2EF5FB0 Offset: 0x2EF5FB0 VA: 0x2EF5FB0
	private void OnBtnManageClick() { }

	// RVA: 0x2EF6020 Offset: 0x2EF6020 VA: 0x2EF6020
	private void OnHackerWarningSignClick() { }

	// RVA: 0x2EF54D4 Offset: 0x2EF54D4 VA: 0x2EF54D4
	private void SetExpandState() { }

	// RVA: 0x2EF570C Offset: 0x2EF570C VA: 0x2EF570C
	private void RefreshData() { }

	// RVA: 0x2EF6424 Offset: 0x2EF6424 VA: 0x2EF6424
	private void RefreshHackerWarningSign() { }

	// RVA: 0x2EF6170 Offset: 0x2EF6170 VA: 0x2EF6170
	private void RefreshPrivilegeTag() { }

	// RVA: 0x2EF6564 Offset: 0x2EF6564 VA: 0x2EF6564
	public void SetBGInfo(int bgWidth) { }

	// RVA: 0x2EF65CC Offset: 0x2EF65CC VA: 0x2EF65CC Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EF668C Offset: 0x2EF668C VA: 0x2EF668C Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2EF6718 Offset: 0x2EF6718 VA: 0x2EF6718
	public void .ctor() { }

	// RVA: 0x2EF6720 Offset: 0x2EF6720 VA: 0x2EF6720
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EF6728 Offset: 0x2EF6728 VA: 0x2EF6728
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x2EF6730 Offset: 0x2EF6730 VA: 0x2EF6730
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2EF6738 Offset: 0x2EF6738 VA: 0x2EF6738
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x2EF6740 Offset: 0x2EF6740 VA: 0x2EF6740
	public void <>iFixBaseProxy_OnItemBtnClick() { }
}
