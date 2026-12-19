// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatWhisperContainerController : UIChatBaseContainerController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 20008
{

	// Fields
	private UIChatWhisperContainerView m_View; // 0xB0
	private UIModelFriends m_FriendsModel; // 0xB8
	private UIModelChat m_Chat; // 0xC0
	private List<ChatWhisperNameData> m_CacheList; // 0xC8
	private FriendAccountInfo curWhisperTo; // 0xD0
	private ulong m_LastRefreshTime; // 0xD8
	private bool m_HasSearch; // 0xE0
	private bool m_InputNodeShow; // 0xE1
	private const float NAMELIST_CLIP_OFFSET_Y = 90;
	private bool m_IsRefreshingRecentWhisperNameList; // 0xE2
	private bool m_IsRefreshingFriendNameList; // 0xE3

	// Methods

	// RVA: 0x2EAC240 Offset: 0x2EAC240 VA: 0x2EAC240
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EAC2EC Offset: 0x2EAC2EC VA: 0x2EAC2EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EACB5C Offset: 0x2EACB5C VA: 0x2EACB5C
	private void OnFriendBtnClick() { }

	// RVA: 0x2EACC04 Offset: 0x2EACC04 VA: 0x2EACC04 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2EACC68 Offset: 0x2EACC68 VA: 0x2EACC68
	public void GoToWhisperChannel(ulong id, bool forceToFriendTab) { }

	// RVA: 0x2EACEA8 Offset: 0x2EACEA8 VA: 0x2EACEA8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2EAD0F4 Offset: 0x2EAD0F4 VA: 0x2EAD0F4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2EAD194 Offset: 0x2EAD194 VA: 0x2EAD194
	private void OnSentGiftClick() { }

	// RVA: 0x2EAD874 Offset: 0x2EAD874 VA: 0x2EAD874
	private void OnProfileClick() { }

	// RVA: 0x2EADA80 Offset: 0x2EADA80 VA: 0x2EADA80
	private void OnSearchInputGetFocus() { }

	// RVA: 0x2EADB38 Offset: 0x2EADB38 VA: 0x2EADB38
	private void OnSearchClick() { }

	// RVA: 0x2EADDF0 Offset: 0x2EADDF0 VA: 0x2EADDF0
	private void ResetInput() { }

	// RVA: 0x2EAE1AC Offset: 0x2EAE1AC VA: 0x2EAE1AC
	private void OnRefreshClick() { }

	// RVA: 0x2EAE454 Offset: 0x2EAE454 VA: 0x2EAE454
	private void OnRecentTabClick(UIToggleButton button) { }

	// RVA: 0x2EAE5D8 Offset: 0x2EAE5D8 VA: 0x2EAE5D8
	private void RefreshRecentWhisperNameList() { }

	// RVA: 0x2EAEE70 Offset: 0x2EAEE70 VA: 0x2EAEE70
	private void OnFriendTabClick(UIToggleButton button) { }

	// RVA: 0x2EADF00 Offset: 0x2EADF00 VA: 0x2EADF00
	private void RefreshFriendNameList() { }

	// RVA: 0x2EAEFF4 Offset: 0x2EAEFF4 VA: 0x2EAEFF4 Slot: 56
	public override GameObject GetContentNode() { }

	// RVA: 0x2EAF05C Offset: 0x2EAF05C VA: 0x2EAF05C Slot: 57
	public override GameObject GetEmptyNode() { }

	// RVA: 0x2EAF0C4 Offset: 0x2EAF0C4 VA: 0x2EAF0C4 Slot: 58
	public override UIScrollView GetMessageList() { }

	// RVA: 0x2EAF12C Offset: 0x2EAF12C VA: 0x2EAF12C Slot: 59
	public override UITable2 GetMessageListTable2() { }

	// RVA: 0x2EAF194 Offset: 0x2EAF194 VA: 0x2EAF194 Slot: 61
	public override void RefreshContentNode() { }

	// RVA: 0x2EAF580 Offset: 0x2EAF580 VA: 0x2EAF580 Slot: 60
	public override void InitWidget(Transform parent) { }

	// RVA: 0x2EAF910 Offset: 0x2EAF910 VA: 0x2EAF910 Slot: 62
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2EAF9DC Offset: 0x2EAF9DC VA: 0x2EAF9DC Slot: 63
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2EAFA68 Offset: 0x2EAFA68 VA: 0x2EAFA68 Slot: 64
	private UIEasyListItemController GCommon.IEasyList.OpenItemController(Transform parent) { }

	// RVA: 0x2EAFB48 Offset: 0x2EAFB48 VA: 0x2EAFB48 Slot: 65
	private void GCommon.IEasyList.CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2EAFBB8 Offset: 0x2EAFBB8 VA: 0x2EAFBB8
	private void OnItemSelect(FriendAccountInfo ctx) { }

	// RVA: 0x2EAFF9C Offset: 0x2EAFF9C VA: 0x2EAFF9C
	private void OnDeleteClick(FriendAccountInfo ctx) { }

	// RVA: 0x2EAE81C Offset: 0x2EAE81C VA: 0x2EAE81C
	private int ConstructCacheList(EWhipserContainerShowTab tab) { }

	// RVA: 0x2EB0094 Offset: 0x2EB0094 VA: 0x2EB0094
	private void OnBaseProfileUpdate() { }

	// RVA: 0x2EB0140 Offset: 0x2EB0140 VA: 0x2EB0140
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2EB01D4 Offset: 0x2EB01D4 VA: 0x2EB01D4
	private bool <InitWidget>b__33_0(FriendAccountInfo x) { }

	[CompilerGenerated]
	// RVA: 0x2EB0260 Offset: 0x2EB0260 VA: 0x2EB0260
	private int <ConstructCacheList>b__40_0(FriendAccountInfo x, FriendAccountInfo y) { }

	// RVA: 0x2EB0330 Offset: 0x2EB0330 VA: 0x2EB0330
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EB0338 Offset: 0x2EB0338 VA: 0x2EB0338
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2EB0340 Offset: 0x2EB0340 VA: 0x2EB0340
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2EB0348 Offset: 0x2EB0348 VA: 0x2EB0348
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2EB0350 Offset: 0x2EB0350 VA: 0x2EB0350
	public void <>iFixBaseProxy_InitWidget(Transform P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 20006
{

	// Fields
	public string name; // 0x10

	// Methods

	// RVA: 0x2EADDE8 Offset: 0x2EADDE8 VA: 0x2EADDE8
	public void .ctor() { }

	// RVA: 0x2EB0358 Offset: 0x2EB0358 VA: 0x2EB0358
	internal bool <OnSearchClick>b__0(ChatWhisperNameData a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 20007
{

	// Fields
	public List<ChatChannelInfo> list; // 0x10
	public int i; // 0x18
	public Predicate<FriendAccountInfo> <>9__1; // 0x20

	// Methods

	// RVA: 0x2EB008C Offset: 0x2EB008C VA: 0x2EB008C
	public void .ctor() { }

	// RVA: 0x2EB038C Offset: 0x2EB038C VA: 0x2EB038C
	internal bool <ConstructCacheList>b__1(FriendAccountInfo x) { }
}
