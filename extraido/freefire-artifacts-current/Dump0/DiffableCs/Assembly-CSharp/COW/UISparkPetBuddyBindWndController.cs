// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISparkPetBuddyBindWndController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19174
{

	// Fields
	private UISparkPetBuddyBindWndView m_View; // 0xF0
	private UIModelFriends m_ModelFriends; // 0xF8
	private UIModelSparkPet m_ModelSparkPet; // 0x100
	private UIModelRelationShip m_ModelRelationShip; // 0x108
	private List<FriendAccountInfo> m_Friends; // 0x110
	private HashSet<ulong> m_RandomSelectAccountIds; // 0x118
	private FriendAccountInfo m_SelectedFriendInfo; // 0x120
	private bool m_IsRandomMode; // 0x128

	// Properties
	internal bool IsRandomMode { get; }
	internal FriendAccountInfo SelectedFriendInfo { get; }
	internal ulong SelectedAccountId { get; }

	// Methods

	// RVA: 0x2A8299C Offset: 0x2A8299C VA: 0x2A8299C
	internal bool get_IsRandomMode() { }

	// RVA: 0x2A82B4C Offset: 0x2A82B4C VA: 0x2A82B4C
	internal FriendAccountInfo get_SelectedFriendInfo() { }

	// RVA: 0x2A82AC4 Offset: 0x2A82AC4 VA: 0x2A82AC4
	internal ulong get_SelectedAccountId() { }

	// RVA: 0x2A82BAC Offset: 0x2A82BAC VA: 0x2A82BAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A82C60 Offset: 0x2A82C60 VA: 0x2A82C60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A83538 Offset: 0x2A83538 VA: 0x2A83538 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2A83648 Offset: 0x2A83648 VA: 0x2A83648 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2A839A0 Offset: 0x2A839A0 VA: 0x2A839A0
	private void CloseUnderlyingSparkPetProfile() { }

	// RVA: 0x2A836BC Offset: 0x2A836BC VA: 0x2A836BC
	private void RequestSetCollabDisplayModeFromUI() { }

	// RVA: 0x2A83AD4 Offset: 0x2A83AD4 VA: 0x2A83AD4
	private bool HasCollabDisplayModeUIChanged(EFriend.SparkCollabDisplayMode targetMode, ulong selectedAccountId) { }

	// RVA: 0x2A83BAC Offset: 0x2A83BAC VA: 0x2A83BAC
	private void RefreshIntimacyLimitDesc() { }

	// RVA: 0x2A83D5C Offset: 0x2A83D5C VA: 0x2A83D5C
	private void RefreshEmptyNodeLabel() { }

	// RVA: 0x2A83228 Offset: 0x2A83228 VA: 0x2A83228
	private void RefreshTipsLabel() { }

	// RVA: 0x2A83EF0 Offset: 0x2A83EF0 VA: 0x2A83EF0 Slot: 58
	public override string CustomTitle() { }

	// RVA: 0x2A83F78 Offset: 0x2A83F78 VA: 0x2A83F78
	private void RefreshSparkCollabCandidateList() { }

	// RVA: 0x2A8488C Offset: 0x2A8488C VA: 0x2A8488C
	private int CompareSparkCollabCandidate(FriendAccountInfo left, FriendAccountInfo right) { }

	// RVA: 0x2A849B0 Offset: 0x2A849B0 VA: 0x2A849B0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2A84A9C Offset: 0x2A84A9C VA: 0x2A84A9C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2A84DF0 Offset: 0x2A84DF0 VA: 0x2A84DF0
	private void RefreshVisibleBindItemUnbindCDState() { }

	// RVA: 0x2A84E4C Offset: 0x2A84E4C VA: 0x2A84E4C
	private void OnMultiRandomButtonChanged() { }

	// RVA: 0x2A83420 Offset: 0x2A83420 VA: 0x2A83420
	private void ApplyCollabDisplayModeFromSparkInfo() { }

	// RVA: 0x2A84EAC Offset: 0x2A84EAC VA: 0x2A84EAC
	private void SyncRandomModeFromButton() { }

	// RVA: 0x2A84748 Offset: 0x2A84748 VA: 0x2A84748
	private void EnsureDefaultSelectionForManualMode() { }

	// RVA: 0x2A829FC Offset: 0x2A829FC VA: 0x2A829FC
	internal bool ShouldShowRandomSelectIcon(ulong accountId) { }

	// RVA: 0x2A84428 Offset: 0x2A84428 VA: 0x2A84428
	private void RebuildRandomSelectAccountIds() { }

	// RVA: 0x2A8527C Offset: 0x2A8527C VA: 0x2A8527C
	private ulong GetIntimateBuddyAccountIdInCandidateList() { }

	// RVA: 0x2A85390 Offset: 0x2A85390 VA: 0x2A85390
	private static int CompareFriendIntimacyDesc(FriendAccountInfo left, FriendAccountInfo right) { }

	// RVA: 0x2A85174 Offset: 0x2A85174 VA: 0x2A85174
	private FriendAccountInfo FindFriendInList(ulong accountId) { }

	// RVA: 0x2A85008 Offset: 0x2A85008 VA: 0x2A85008
	private void RefreshMultiRandomVisual() { }

	// RVA: 0x2A8544C Offset: 0x2A8544C VA: 0x2A8544C
	internal void OnBindItemClick(UISparkPetBuddyBindItemController itemController) { }

	// RVA: 0x2A85640 Offset: 0x2A85640 VA: 0x2A85640
	internal bool IsFriendSelected(FriendAccountInfo friendInfo) { }

	// RVA: 0x2A84C3C Offset: 0x2A84C3C VA: 0x2A84C3C
	private void RefreshVisibleItemsModeAndSelection() { }

	// RVA: 0x2A8574C Offset: 0x2A8574C VA: 0x2A8574C
	private void OnTipsBtnClick() { }

	// RVA: 0x2A857D4 Offset: 0x2A857D4 VA: 0x2A857D4
	private void OnTipCloseMaskClick() { }

	// RVA: 0x2A8310C Offset: 0x2A8310C VA: 0x2A8310C
	private void SetTipVisible(bool visible) { }

	// RVA: 0x2A85838 Offset: 0x2A85838 VA: 0x2A85838
	private void ResizeTipCloseMask() { }

	// RVA: 0x2A846D8 Offset: 0x2A846D8 VA: 0x2A846D8
	private void ClearSelectedItem() { }

	// RVA: 0x2A85B28 Offset: 0x2A85B28 VA: 0x2A85B28 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2A85C74 Offset: 0x2A85C74 VA: 0x2A85C74 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2A85CE4 Offset: 0x2A85CE4 VA: 0x2A85CE4
	public void .ctor() { }

	// RVA: 0x2A85DC4 Offset: 0x2A85DC4 VA: 0x2A85DC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A85DCC Offset: 0x2A85DCC VA: 0x2A85DCC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2A85DD4 Offset: 0x2A85DD4 VA: 0x2A85DD4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2A85DDC Offset: 0x2A85DDC VA: 0x2A85DDC
	public string <>iFixBaseProxy_CustomTitle() { }
}
