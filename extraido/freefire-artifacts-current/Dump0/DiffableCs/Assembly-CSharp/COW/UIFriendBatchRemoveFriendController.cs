// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIFriendBatchRemoveFriendController : UIPopupWindowController, IEasyList // TypeDefIndex: 20478
{

	// Fields
	private UIModelFriends m_ModelFriends; // 0xF0
	private UIFriendBatchRemoveFriendView m_View; // 0xF8
	private HashSet<ulong> m_SelectedSet; // 0x100
	private List<FriendAccountInfo> m_UnActiveFriendsList; // 0x108

	// Properties
	public bool IsAllSelected { get; }

	// Methods

	// RVA: 0x30B8890 Offset: 0x30B8890 VA: 0x30B8890
	public bool get_IsAllSelected() { }

	// RVA: 0x30B8938 Offset: 0x30B8938 VA: 0x30B8938
	public static ResourceID GetResourceID() { }

	// RVA: 0x30B89E4 Offset: 0x30B89E4 VA: 0x30B89E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30B8FF0 Offset: 0x30B8FF0 VA: 0x30B8FF0
	private void RefreshView() { }

	// RVA: 0x30B90CC Offset: 0x30B90CC VA: 0x30B90CC
	private void RefreshSelectView() { }

	// RVA: 0x30B9324 Offset: 0x30B9324 VA: 0x30B9324
	private void OnDeleteBtnClick() { }

	// RVA: 0x30B979C Offset: 0x30B979C VA: 0x30B979C
	private void OnSecondConfirmOkCilck() { }

	// RVA: 0x30B9924 Offset: 0x30B9924 VA: 0x30B9924
	private void OnAllSelectBtnClick() { }

	// RVA: 0x30B9DAC Offset: 0x30B9DAC VA: 0x30B9DAC
	public void OnItemBtnClick(ulong account_id) { }

	// RVA: 0x30B9EC4 Offset: 0x30B9EC4 VA: 0x30B9EC4
	public bool IsSelectedByAccountId(ulong account_id) { }

	// RVA: 0x30B9F6C Offset: 0x30B9F6C VA: 0x30B9F6C Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x30BA050 Offset: 0x30BA050 VA: 0x30BA050 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x30BA1CC Offset: 0x30BA1CC VA: 0x30BA1CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x30BA2AC Offset: 0x30BA2AC VA: 0x30BA2AC
	private bool <OnSecondConfirmOkCilck>b__11_0(FriendAccountInfo item) { }

	// RVA: 0x30BA314 Offset: 0x30BA314 VA: 0x30BA314
	public void <>iFixBaseProxy_OnUIInit() { }
}
