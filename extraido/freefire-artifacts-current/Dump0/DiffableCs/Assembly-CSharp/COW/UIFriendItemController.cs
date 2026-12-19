// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFriendItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 20491
{

	// Fields
	private UIFriendItemView m_View; // 0xC8
	private FriendAccountInfo m_Data; // 0xD0
	private FriendAccountInfoData m_InfoData; // 0xD8
	private UIDragScrollView m_DragComponent; // 0xE0
	private BoxCollider m_ItemCollider; // 0xE8
	private EFriendTabType tabType; // 0xF0
	private UIBaseProfileInfoController m_BaseProfile; // 0xF8
	private string m_GiftCondition; // 0x100
	private uint m_friend_tag; // 0x108
	private bool m_HasPlayedAnim; // 0x10C
	private string m_FullSignature; // 0x110

	// Properties
	public UIDragScrollView DragComponent { get; }
	public Vector2 ItemViewSize { get; }

	// Methods

	// RVA: 0x30C7114 Offset: 0x30C7114 VA: 0x30C7114
	public UIDragScrollView get_DragComponent() { }

	// RVA: 0x30C722C Offset: 0x30C722C VA: 0x30C722C
	public static ResourceID GetResourceID() { }

	// RVA: 0x30C72D8 Offset: 0x30C72D8 VA: 0x30C72D8
	public Vector2 get_ItemViewSize() { }

	// RVA: 0x30C74A4 Offset: 0x30C74A4 VA: 0x30C74A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30C7CFC Offset: 0x30C7CFC VA: 0x30C7CFC
	private void OnFriendCountLimitReject(ulong friendId) { }

	// RVA: 0x30C378C Offset: 0x30C378C VA: 0x30C378C
	public void SetWidth(int width) { }

	// RVA: 0x30C7DA4 Offset: 0x30C7DA4 VA: 0x30C7DA4
	private void OnSendGiftBtnClick() { }

	// RVA: 0x30C820C Offset: 0x30C820C VA: 0x30C820C
	private void OnNewVersionBtnClick() { }

	// RVA: 0x30C82CC Offset: 0x30C82CC VA: 0x30C82CC
	private void OnEnable() { }

	// RVA: 0x30C841C Offset: 0x30C841C VA: 0x30C841C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x30C848C Offset: 0x30C848C VA: 0x30C848C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30C855C Offset: 0x30C855C VA: 0x30C855C Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x30C8D30 Offset: 0x30C8D30 VA: 0x30C8D30
	public void SetData(FriendAccountInfo accountInfo) { }

	// RVA: 0x30CAD1C Offset: 0x30CAD1C VA: 0x30CAD1C
	private void OnFriendIntimacyClick() { }

	// RVA: 0x30CAA50 Offset: 0x30CAA50 VA: 0x30CAA50
	private void RefreshFriendSignature() { }

	// RVA: 0x30CAF2C Offset: 0x30CAF2C VA: 0x30CAF2C
	private bool ShouldShowFriendSignature(string signature) { }

	// RVA: 0x30CB0A8 Offset: 0x30CB0A8 VA: 0x30CB0A8
	private void OnFriendSignatureClick() { }

	// RVA: 0x30CB24C Offset: 0x30CB24C VA: 0x30CB24C
	private void OnChatBtnClick() { }

	// RVA: 0x30CB48C Offset: 0x30CB48C VA: 0x30CB48C
	private void OnAddBtnClick() { }

	// RVA: 0x30CB9AC Offset: 0x30CB9AC VA: 0x30CB9AC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x30CBCE4 Offset: 0x30CBCE4 VA: 0x30CBCE4 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x30CBD64 Offset: 0x30CBD64 VA: 0x30CBD64 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x30C5DD4 Offset: 0x30C5DD4 VA: 0x30C5DD4
	public void SetClanIconCarousel(bool isShowClanIcon) { }

	// RVA: 0x30CBDF0 Offset: 0x30CBDF0 VA: 0x30CBDF0
	private void OnCommonFriendsButtonClick() { }

	// RVA: 0x30CBE70 Offset: 0x30CBE70 VA: 0x30CBE70
	public void .ctor() { }

	// RVA: 0x30CBEE4 Offset: 0x30CBEE4 VA: 0x30CBEE4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30CBEEC Offset: 0x30CBEEC VA: 0x30CBEEC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x30CBEF4 Offset: 0x30CBEF4 VA: 0x30CBEF4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x30CBEFC Offset: 0x30CBEFC VA: 0x30CBEFC
	public void <>iFixBaseProxy_OnItemBtnClick() { }
}
