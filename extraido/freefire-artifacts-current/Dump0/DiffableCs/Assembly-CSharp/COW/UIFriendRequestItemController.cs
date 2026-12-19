// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIFriendRequestItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 20502
{

	// Fields
	private UIFriendRequestItemView m_View; // 0xC8
	private FriendAccountInfo m_Data; // 0xD0
	private UIDragScrollView m_DragComponent; // 0xD8
	private BoxCollider m_ItemCollider; // 0xE0
	private EFriendTabType tabType; // 0xE8
	private UIBaseProfileInfoController m_BaseProfile; // 0xF0

	// Properties
	public UIDragScrollView DragComponent { get; }
	public Vector2 ItemViewSize { get; }

	// Methods

	// RVA: 0x30D8BA8 Offset: 0x30D8BA8 VA: 0x30D8BA8
	public UIDragScrollView get_DragComponent() { }

	// RVA: 0x30D8CC0 Offset: 0x30D8CC0 VA: 0x30D8CC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x30D8D6C Offset: 0x30D8D6C VA: 0x30D8D6C
	public Vector2 get_ItemViewSize() { }

	// RVA: 0x30D8F38 Offset: 0x30D8F38 VA: 0x30D8F38 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30D9408 Offset: 0x30D9408 VA: 0x30D9408 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x30D9478 Offset: 0x30D9478 VA: 0x30D9478 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30D953C Offset: 0x30D953C VA: 0x30D953C Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x30D9758 Offset: 0x30D9758 VA: 0x30D9758
	public void SetData(FriendAccountInfo accountInfo) { }

	// RVA: 0x30D9C58 Offset: 0x30D9C58 VA: 0x30D9C58
	private void OnRefuseBtnClick() { }

	// RVA: 0x30D9DA4 Offset: 0x30D9DA4 VA: 0x30D9DA4
	private void OnBlockBtnClick() { }

	// RVA: 0x30DA1B0 Offset: 0x30DA1B0 VA: 0x30DA1B0
	private void OnAgreeBtnClick() { }

	// RVA: 0x30DA424 Offset: 0x30DA424 VA: 0x30DA424
	private void OnExtraInfoButtonClick() { }

	// RVA: 0x30DA4A4 Offset: 0x30DA4A4 VA: 0x30DA4A4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x30DA58C Offset: 0x30DA58C VA: 0x30DA58C Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x30DA73C Offset: 0x30DA73C VA: 0x30DA73C Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x30DA7F8 Offset: 0x30DA7F8 VA: 0x30DA7F8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x30DA800 Offset: 0x30DA800 VA: 0x30DA800
	private void <OnBlockBtnClick>b__17_0() { }

	// RVA: 0x30DA91C Offset: 0x30DA91C VA: 0x30DA91C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30DA924 Offset: 0x30DA924 VA: 0x30DA924
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x30DA92C Offset: 0x30DA92C VA: 0x30DA92C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x30DA934 Offset: 0x30DA934 VA: 0x30DA934
	public void <>iFixBaseProxy_OnItemBtnClick() { }
}
