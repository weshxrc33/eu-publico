// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileWishListController : UIPreviewBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23165
{

	// Fields
	private UIProfileWishListView m_View; // 0xC8
	private UIPopMenuSmallControler m_PopMenu; // 0xD0
	private List<PopMenuData> m_FilterData; // 0xD8
	private WishListSortFiltersType m_CurrentSortType; // 0xE0
	private UIModelWishList m_modelWishList; // 0xE8
	private UIModelFriends m_modelFriend; // 0xF0
	private UIModelClan m_ModelClan; // 0xF8
	private UIModelGift m_modelGift; // 0x100
	private UIModelUser m_modelUser; // 0x108
	private UIModelInventory m_modelInventory; // 0x110
	private List<UIProfileWishListItemController> m_ChildItemCtrls; // 0x118
	private List<WishListItem> m_WishList; // 0x120
	private FriendInfo m_TargetFriendInfo; // 0x128
	public Nullable<bool> m_IsCanSendGift; // 0x130
	private int m_CurSelectIdx; // 0x134
	private uint m_CurItemId; // 0x138
	private ulong TargetAccoundId; // 0x140
	private const string LocalChooseSortTypeKeyLocal = "WishListSortTypeLocal";
	private const string LocalChooseSortTypeKeyOther = "WishListSortTypeOther";
	private List<uint> TmpListToRequestChannel; // 0x148
	private ItemChannelInfo m_TargetItemChannelInfo; // 0x150
	private bool WishListItemReady; // 0x158
	private bool FriendListReady; // 0x159
	private bool ClanMemberListReady; // 0x15A
	private bool GiftStoreDataReady; // 0x15B
	private bool OwnedGiftListReady; // 0x15C
	private bool ItemChannelDataReady; // 0x15D

	// Properties
	private WishListSortFiltersType LocalChooseSortType { get; set; }

	// Methods

	// RVA: 0x3E6129C Offset: 0x3E6129C VA: 0x3E6129C
	private WishListSortFiltersType get_LocalChooseSortType() { }

	// RVA: 0x3E613F8 Offset: 0x3E613F8 VA: 0x3E613F8
	private void set_LocalChooseSortType(WishListSortFiltersType value) { }

	// RVA: 0x3E6155C Offset: 0x3E6155C VA: 0x3E6155C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E61D58 Offset: 0x3E61D58 VA: 0x3E61D58 Slot: 28
	protected override void OnUIOpen() { }

	[IteratorStateMachine]
	// RVA: 0x3E61DD4 Offset: 0x3E61DD4 VA: 0x3E61DD4
	private IEnumerator DelayRefreshPreviewBorder() { }

	// RVA: 0x3E61EB0 Offset: 0x3E61EB0 VA: 0x3E61EB0
	public void InitData(ulong targeAccountId) { }

	// RVA: 0x3E62124 Offset: 0x3E62124 VA: 0x3E62124
	public bool IsPreviewHiding() { }

	// RVA: 0x3E62190 Offset: 0x3E62190 VA: 0x3E62190
	private void InitSendGiftData() { }

	// RVA: 0x3E6261C Offset: 0x3E6261C VA: 0x3E6261C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E626C8 Offset: 0x3E626C8 VA: 0x3E626C8
	public void RefreshView(bool reRequestChannel = false) { }

	// RVA: 0x3E62078 Offset: 0x3E62078 VA: 0x3E62078
	private bool IsLocalUser() { }

	// RVA: 0x3E62D8C Offset: 0x3E62D8C VA: 0x3E62D8C
	private void SortWishListItems(List<WishListItem> list, WishListSortFiltersType sortType) { }

	// RVA: 0x3E6301C Offset: 0x3E6301C VA: 0x3E6301C
	private void InitPopMenu() { }

	// RVA: 0x3E63290 Offset: 0x3E63290 VA: 0x3E63290
	private void RefreshPopMenuData() { }

	// RVA: 0x3E6363C Offset: 0x3E6363C VA: 0x3E6363C
	private void RefreshViewBySort(int sortType) { }

	// RVA: 0x3E6385C Offset: 0x3E6385C VA: 0x3E6385C
	private void SetPopMenuData() { }

	// RVA: 0x3E638E0 Offset: 0x3E638E0 VA: 0x3E638E0 Slot: 90
	private UIEasyListItemController GCommon.IEasyList.OpenItemController(Transform parent) { }

	// RVA: 0x3E63A80 Offset: 0x3E63A80 VA: 0x3E63A80 Slot: 91
	private void GCommon.IEasyList.CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3E63B6C Offset: 0x3E63B6C VA: 0x3E63B6C
	public void OnItemClick(WishListItem wishListItem, int index) { }

	// RVA: 0x3E64398 Offset: 0x3E64398 VA: 0x3E64398 Slot: 71
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3E64400 Offset: 0x3E64400 VA: 0x3E64400 Slot: 72
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x3E64460 Offset: 0x3E64460 VA: 0x3E64460
	private void OnSendGiftBtnClick() { }

	// RVA: 0x3E6479C Offset: 0x3E6479C VA: 0x3E6479C
	private void OnGoPosBtnClick() { }

	// RVA: 0x3E64994 Offset: 0x3E64994 VA: 0x3E64994
	private void OnWishListRankGoToBtnClick() { }

	// RVA: 0x3E61C94 Offset: 0x3E61C94 VA: 0x3E61C94
	private void RefreshWishListRankGoToBtn() { }

	// RVA: 0x3E64B20 Offset: 0x3E64B20 VA: 0x3E64B20
	private void OnSkipAnimMaskBtnClick() { }

	// RVA: 0x3E64CA4 Offset: 0x3E64CA4 VA: 0x3E64CA4
	private void OnAvatarPlayChangeClothAnim() { }

	// RVA: 0x3E64D40 Offset: 0x3E64D40 VA: 0x3E64D40
	private void OnAvatarFinishChangeClothAnim() { }

	// RVA: 0x3E6244C Offset: 0x3E6244C VA: 0x3E6244C
	private void OnOwnedGiftListReady() { }

	// RVA: 0x3E62B0C Offset: 0x3E62B0C VA: 0x3E62B0C
	public void RequestItemChannelInfo() { }

	// RVA: 0x3E64E5C Offset: 0x3E64E5C VA: 0x3E64E5C Slot: 92
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E63CD8 Offset: 0x3E63CD8 VA: 0x3E63CD8
	private void RefreshGiftView() { }

	// RVA: 0x3E63F14 Offset: 0x3E63F14 VA: 0x3E63F14
	private void RefreshGopos() { }

	// RVA: 0x3E653D0 Offset: 0x3E653D0 VA: 0x3E653D0
	public bool IsLocalPlayer() { }

	// RVA: 0x3E6547C Offset: 0x3E6547C VA: 0x3E6547C Slot: 93
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E655C8 Offset: 0x3E655C8 VA: 0x3E655C8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E65638 Offset: 0x3E65638 VA: 0x3E65638
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x3E657C0 Offset: 0x3E657C0 VA: 0x3E657C0
	private void <>n__0(UIWidget previewBorder) { }

	[CompilerGenerated]
	// RVA: 0x3E657C8 Offset: 0x3E657C8 VA: 0x3E657C8
	private int <SortWishListItems>b__32_0(WishListItem a, WishListItem b) { }

	[CompilerGenerated]
	// RVA: 0x3E65A54 Offset: 0x3E65A54 VA: 0x3E65A54
	private void <RefreshPopMenuData>b__34_0(object obj) { }

	[CompilerGenerated]
	// RVA: 0x3E65AD8 Offset: 0x3E65AD8 VA: 0x3E65AD8
	private void <RefreshGopos>b__60_0() { }

	// RVA: 0x3E65ADC Offset: 0x3E65ADC VA: 0x3E65ADC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E65AE4 Offset: 0x3E65AE4 VA: 0x3E65AE4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3E65AEC Offset: 0x3E65AEC VA: 0x3E65AEC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23163
{

	// Fields
	public static readonly UIProfileWishListController.<>c <>9; // 0x0
	public static Comparison<WishListItem> <>9__32_1; // 0x8
	public static Comparison<WishListItem> <>9__32_2; // 0x10

	// Methods

	// RVA: 0x3E65AF4 Offset: 0x3E65AF4 VA: 0x3E65AF4
	private static void .cctor() { }

	// RVA: 0x3E65B58 Offset: 0x3E65B58 VA: 0x3E65B58
	public void .ctor() { }

	// RVA: 0x3E65B60 Offset: 0x3E65B60 VA: 0x3E65B60
	internal int <SortWishListItems>b__32_1(WishListItem a, WishListItem b) { }

	// RVA: 0x3E65B88 Offset: 0x3E65B88 VA: 0x3E65B88
	internal int <SortWishListItems>b__32_2(WishListItem a, WishListItem b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRefreshPreviewBorder>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23164
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIProfileWishListController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3E61E84 Offset: 0x3E61E84 VA: 0x3E61E84
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3E65C78 Offset: 0x3E65C78 VA: 0x3E65C78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3E65C7C Offset: 0x3E65C7C VA: 0x3E65C7C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3E65D0C Offset: 0x3E65D0C VA: 0x3E65D0C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3E65D14 Offset: 0x3E65D14 VA: 0x3E65D14 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3E65D54 Offset: 0x3E65D54 VA: 0x3E65D54 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
