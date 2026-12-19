// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQuickMessageSettingController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 23208
{

	// Fields
	[CompilerGenerated]
	private UIQuickMessageSettingView <m_View>k__BackingField; // 0x128
	private UIModelQuickMessage m_QuickMsgModel; // 0x130
	private List<uint> m_IdListCache; // 0x138
	private Action m_PlayVoiceEndDelegate; // 0x140
	private List<CSVBaseData> m_MsgPanelDatas; // 0x148
	private List<UIQuickMessageItem3Controller> m_Item3Ctrls; // 0x150
	private GameObject m_MiddleArrowVfx; // 0x158
	private readonly uint m_DefaultMsgId; // 0x160
	private UINewDownloadInfoController m_DownloadCtrl; // 0x168
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0x170
	private EQuickChatCategory m_CurCategory; // 0x178
	private EQuickChatMainTab m_CurMainTab; // 0x17C
	private uint m_CustomizationMsgId; // 0x180
	private bool m_ForceRefreshCustomization; // 0x184
	private bool m_ForceRefreshBasic; // 0x185
	private bool m_CurIsListPanel; // 0x186
	private bool m_FirstInit; // 0x187
	private Vector2 m_MsgSplitlineSize; // 0x188
	private Vector2 m_MsgItemSize; // 0x190
	private List<uint> m_CustomizationGroupIds; // 0x198
	private List<uint> m_BasicGroupIds; // 0x1A0
	private HashSet<uint> m_NeedSetRedTipsItemSet; // 0x1A8
	[CompilerGenerated]
	private uint <CurSelectBasicGroupId>k__BackingField; // 0x1B0
	[CompilerGenerated]
	private uint <CurSelectCustomizationGroupId>k__BackingField; // 0x1B4
	[CompilerGenerated]
	private bool <IsStartPlayVoice>k__BackingField; // 0x1B8
	[CompilerGenerated]
	private Nullable<uint> <CurPlayingMsgId>k__BackingField; // 0x1BC
	[CompilerGenerated]
	private bool <CurPlayingIsFromLeft>k__BackingField; // 0x1C4
	private int m_CurPlayingTicked; // 0x1C8
	private uint m_CurPlayingVoiceDelayCall; // 0x1CC
	public HashSet<uint> EquippedIds; // 0x1D0
	[CompilerGenerated]
	private bool <IsChangeMsgPanelInThisFrame>k__BackingField; // 0x1D8
	[CompilerGenerated]
	private Nullable<UIModelQuickMessage.ChangeMsgOp> <ChangeMsgOp>k__BackingField; // 0x1DC
	[CompilerGenerated]
	private bool <IsDraging>k__BackingField; // 0x1E4
	[CompilerGenerated]
	private Nullable<uint> <DragMsgId>k__BackingField; // 0x1E8
	[CompilerGenerated]
	private Nullable<uint> <DragMsgItemType>k__BackingField; // 0x1F0
	[CompilerGenerated]
	private Nullable<int> <DragStartIdx>k__BackingField; // 0x1F8
	[CompilerGenerated]
	private Nullable<int> <DragOverIdx>k__BackingField; // 0x200
	[CompilerGenerated]
	private Nullable<int> <PreDragOverIdxInList>k__BackingField; // 0x208
	[CompilerGenerated]
	private Nullable<int> <DragOverIdxInList>k__BackingField; // 0x210
	public const int InValidContainerIdx = -1;
	public const int ListTopContainerIdx = -2;
	public const int ListBottomContainerIdx = -3;
	private const float DragScrollDelta = 20;
	public bool IsInClicking; // 0x218
	[CompilerGenerated]
	private Nullable<uint> <ClickStartMsgId>k__BackingField; // 0x21C
	[CompilerGenerated]
	private Nullable<uint> <ClickEndMsgId>k__BackingField; // 0x224
	[CompilerGenerated]
	private Nullable<uint> <ClickStartMsgItemType>k__BackingField; // 0x22C
	private Nullable<int> ClickStartMsgIdx; // 0x234
	public string NaviFrom; // 0x240
	private Action m_AfterClose; // 0x248
	private Coroutine m_AutoScrollCo; // 0x250
	private bool m_IsInGuiding; // 0x258
	private UICommonGuideController m_GuideCtrl; // 0x260
	private UITutorialIndicatorHandController m_Guide1Anim; // 0x268

	// Properties
	public UIQuickMessageSettingView m_View { get; set; }
	private static string OpenFromSetting { get; }
	private static string OpenFromLoadout { get; }
	private static string AlreadyShowResDownloadPop { get; }
	private static string QuickMessageGuide { get; }
	public uint CurSelectBasicGroupId { get; set; }
	public uint CurSelectCustomizationGroupId { get; set; }
	public bool IsStartPlayVoice { get; set; }
	public Nullable<uint> CurPlayingMsgId { get; set; }
	public bool CurPlayingIsFromLeft { get; set; }
	public bool IsChangeMsgPanelInThisFrame { get; set; }
	public Nullable<UIModelQuickMessage.ChangeMsgOp> ChangeMsgOp { get; set; }
	public bool IsDraging { get; set; }
	public Nullable<uint> DragMsgId { get; set; }
	public Nullable<uint> DragMsgItemType { get; set; }
	public Nullable<int> DragStartIdx { get; set; }
	public Nullable<int> DragOverIdx { get; set; }
	public Nullable<int> PreDragOverIdxInList { get; set; }
	public Nullable<int> DragOverIdxInList { get; set; }
	public Nullable<uint> ClickStartMsgId { get; set; }
	public Nullable<uint> ClickEndMsgId { get; set; }
	public Nullable<uint> ClickStartMsgItemType { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3E89654 Offset: 0x3E89654 VA: 0x3E89654
	public UIQuickMessageSettingView get_m_View() { }

	[CompilerGenerated]
	// RVA: 0x3E8965C Offset: 0x3E8965C VA: 0x3E8965C
	private void set_m_View(UIQuickMessageSettingView value) { }

	// RVA: 0x3E89668 Offset: 0x3E89668 VA: 0x3E89668
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E89714 Offset: 0x3E89714 VA: 0x3E89714
	private static string get_OpenFromSetting() { }

	// RVA: 0x3E89800 Offset: 0x3E89800 VA: 0x3E89800
	private static string get_OpenFromLoadout() { }

	// RVA: 0x3E898EC Offset: 0x3E898EC VA: 0x3E898EC
	private static string get_AlreadyShowResDownloadPop() { }

	// RVA: 0x3E89A3C Offset: 0x3E89A3C VA: 0x3E89A3C
	private static string get_QuickMessageGuide() { }

	[CompilerGenerated]
	// RVA: 0x3E89B28 Offset: 0x3E89B28 VA: 0x3E89B28
	public uint get_CurSelectBasicGroupId() { }

	[CompilerGenerated]
	// RVA: 0x3E89B30 Offset: 0x3E89B30 VA: 0x3E89B30
	private void set_CurSelectBasicGroupId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x3E89B38 Offset: 0x3E89B38 VA: 0x3E89B38
	public uint get_CurSelectCustomizationGroupId() { }

	[CompilerGenerated]
	// RVA: 0x3E89B40 Offset: 0x3E89B40 VA: 0x3E89B40
	private void set_CurSelectCustomizationGroupId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x3E89B48 Offset: 0x3E89B48 VA: 0x3E89B48
	public bool get_IsStartPlayVoice() { }

	[CompilerGenerated]
	// RVA: 0x3E89B50 Offset: 0x3E89B50 VA: 0x3E89B50
	private void set_IsStartPlayVoice(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3E89B58 Offset: 0x3E89B58 VA: 0x3E89B58
	public Nullable<uint> get_CurPlayingMsgId() { }

	[CompilerGenerated]
	// RVA: 0x3E89B64 Offset: 0x3E89B64 VA: 0x3E89B64
	private void set_CurPlayingMsgId(Nullable<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x3E89B70 Offset: 0x3E89B70 VA: 0x3E89B70
	public bool get_CurPlayingIsFromLeft() { }

	[CompilerGenerated]
	// RVA: 0x3E89B78 Offset: 0x3E89B78 VA: 0x3E89B78
	private void set_CurPlayingIsFromLeft(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3E89B80 Offset: 0x3E89B80 VA: 0x3E89B80
	public bool get_IsChangeMsgPanelInThisFrame() { }

	[CompilerGenerated]
	// RVA: 0x3E89B88 Offset: 0x3E89B88 VA: 0x3E89B88
	private void set_IsChangeMsgPanelInThisFrame(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3E89B90 Offset: 0x3E89B90 VA: 0x3E89B90
	public Nullable<UIModelQuickMessage.ChangeMsgOp> get_ChangeMsgOp() { }

	[CompilerGenerated]
	// RVA: 0x3E89B9C Offset: 0x3E89B9C VA: 0x3E89B9C
	private void set_ChangeMsgOp(Nullable<UIModelQuickMessage.ChangeMsgOp> value) { }

	[CompilerGenerated]
	// RVA: 0x3E89BA8 Offset: 0x3E89BA8 VA: 0x3E89BA8
	public bool get_IsDraging() { }

	[CompilerGenerated]
	// RVA: 0x3E89BB0 Offset: 0x3E89BB0 VA: 0x3E89BB0
	private void set_IsDraging(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3E89BB8 Offset: 0x3E89BB8 VA: 0x3E89BB8
	public Nullable<uint> get_DragMsgId() { }

	[CompilerGenerated]
	// RVA: 0x3E89BC0 Offset: 0x3E89BC0 VA: 0x3E89BC0
	private void set_DragMsgId(Nullable<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x3E89BC8 Offset: 0x3E89BC8 VA: 0x3E89BC8
	public Nullable<uint> get_DragMsgItemType() { }

	[CompilerGenerated]
	// RVA: 0x3E89BD0 Offset: 0x3E89BD0 VA: 0x3E89BD0
	private void set_DragMsgItemType(Nullable<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x3E89BD8 Offset: 0x3E89BD8 VA: 0x3E89BD8
	public Nullable<int> get_DragStartIdx() { }

	[CompilerGenerated]
	// RVA: 0x3E89BE0 Offset: 0x3E89BE0 VA: 0x3E89BE0
	private void set_DragStartIdx(Nullable<int> value) { }

	[CompilerGenerated]
	// RVA: 0x3E89BE8 Offset: 0x3E89BE8 VA: 0x3E89BE8
	public Nullable<int> get_DragOverIdx() { }

	[CompilerGenerated]
	// RVA: 0x3E89BF0 Offset: 0x3E89BF0 VA: 0x3E89BF0
	private void set_DragOverIdx(Nullable<int> value) { }

	[CompilerGenerated]
	// RVA: 0x3E89BF8 Offset: 0x3E89BF8 VA: 0x3E89BF8
	public Nullable<int> get_PreDragOverIdxInList() { }

	[CompilerGenerated]
	// RVA: 0x3E89C00 Offset: 0x3E89C00 VA: 0x3E89C00
	private void set_PreDragOverIdxInList(Nullable<int> value) { }

	[CompilerGenerated]
	// RVA: 0x3E89C08 Offset: 0x3E89C08 VA: 0x3E89C08
	public Nullable<int> get_DragOverIdxInList() { }

	[CompilerGenerated]
	// RVA: 0x3E89C10 Offset: 0x3E89C10 VA: 0x3E89C10
	private void set_DragOverIdxInList(Nullable<int> value) { }

	[CompilerGenerated]
	// RVA: 0x3E89C18 Offset: 0x3E89C18 VA: 0x3E89C18
	public Nullable<uint> get_ClickStartMsgId() { }

	[CompilerGenerated]
	// RVA: 0x3E89C24 Offset: 0x3E89C24 VA: 0x3E89C24
	private void set_ClickStartMsgId(Nullable<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x3E89C30 Offset: 0x3E89C30 VA: 0x3E89C30
	public Nullable<uint> get_ClickEndMsgId() { }

	[CompilerGenerated]
	// RVA: 0x3E89C3C Offset: 0x3E89C3C VA: 0x3E89C3C
	private void set_ClickEndMsgId(Nullable<uint> value) { }

	[CompilerGenerated]
	// RVA: 0x3E89C48 Offset: 0x3E89C48 VA: 0x3E89C48
	public Nullable<uint> get_ClickStartMsgItemType() { }

	[CompilerGenerated]
	// RVA: 0x3E89C54 Offset: 0x3E89C54 VA: 0x3E89C54
	private void set_ClickStartMsgItemType(Nullable<uint> value) { }

	// RVA: 0x3E89C60 Offset: 0x3E89C60 VA: 0x3E89C60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E8A4C8 Offset: 0x3E8A4C8 VA: 0x3E8A4C8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3E8AC50 Offset: 0x3E8AC50 VA: 0x3E8AC50
	private void InitMsgTemplate() { }

	// RVA: 0x3E8AE2C Offset: 0x3E8AE2C VA: 0x3E8AE2C
	private void InitQuickMessageItem3Ctrl() { }

	// RVA: 0x3E8A780 Offset: 0x3E8A780 VA: 0x3E8A780
	private void InitAnchor() { }

	// RVA: 0x3E8B4B4 Offset: 0x3E8B4B4 VA: 0x3E8B4B4
	public static bool CheckNeedSave(Action afterClose) { }

	// RVA: 0x3E8B974 Offset: 0x3E8B974 VA: 0x3E8B974 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3E8BBA8 Offset: 0x3E8BBA8 VA: 0x3E8BBA8
	private void OnNavigationShowedNext() { }

	// RVA: 0x3E8C638 Offset: 0x3E8C638 VA: 0x3E8C638 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3E8C748 Offset: 0x3E8C748 VA: 0x3E8C748 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3E8CC84 Offset: 0x3E8CC84 VA: 0x3E8CC84 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x3E8CED0 Offset: 0x3E8CED0 VA: 0x3E8CED0 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x3E8B6A4 Offset: 0x3E8B6A4 VA: 0x3E8B6A4
	private void PopConfirmSaveWnd() { }

	// RVA: 0x3E8CF44 Offset: 0x3E8CF44 VA: 0x3E8CF44 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E8D4F4 Offset: 0x3E8D4F4 VA: 0x3E8D4F4 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E8D5B0 Offset: 0x3E8D5B0 VA: 0x3E8D5B0
	private void OnCategoryChange(EQuickChatCategory category) { }

	// RVA: 0x3E8D8A4 Offset: 0x3E8D8A4 VA: 0x3E8D8A4
	private void OnMainTabChange(EQuickChatMainTab mainTab) { }

	// RVA: 0x3E8D94C Offset: 0x3E8D94C VA: 0x3E8D94C
	private void OnMsgPanelChange() { }

	// RVA: 0x3E8D9F4 Offset: 0x3E8D9F4 VA: 0x3E8D9F4
	private void OnVocalChange() { }

	// RVA: 0x3E8DDD8 Offset: 0x3E8DDD8 VA: 0x3E8DDD8
	private void OnSaveBtnClick() { }

	// RVA: 0x3E8DE68 Offset: 0x3E8DE68 VA: 0x3E8DE68
	private void SecondConfirmSave(bool save) { }

	// RVA: 0x3E8A374 Offset: 0x3E8A374 VA: 0x3E8A374
	private void SetDataHasChange(bool hasChange) { }

	// RVA: 0x3E8B63C Offset: 0x3E8B63C VA: 0x3E8B63C
	private bool GetDataHasChange() { }

	// RVA: 0x3E8DCBC Offset: 0x3E8DCBC VA: 0x3E8DCBC
	private void ShowVocalIcon(bool forceSample = false) { }

	// RVA: 0x3E8DF68 Offset: 0x3E8DF68 VA: 0x3E8DF68
	private void ShowVocalTips() { }

	// RVA: 0x3E8C460 Offset: 0x3E8C460 VA: 0x3E8C460
	private void ShowMsgList() { }

	// RVA: 0x3E8BD18 Offset: 0x3E8BD18 VA: 0x3E8BD18
	private void ShowMsgPanel(bool refreshEasyList = false) { }

	// RVA: 0x3E8019C Offset: 0x3E8019C VA: 0x3E8019C
	public void OnItemClick(uint msgId, uint itemType, Nullable<int> msgIdx) { }

	// RVA: 0x3E8FBE4 Offset: 0x3E8FBE4 VA: 0x3E8FBE4
	private void OnItemClickStart(uint msgId, uint itemType, Nullable<int> msgIdx) { }

	// RVA: 0x3E8D668 Offset: 0x3E8D668 VA: 0x3E8D668
	private void OnItemClickEnd(Nullable<uint> msgId, Nullable<uint> itemType, Nullable<int> msgIdx, bool refreshUI = false) { }

	// RVA: 0x3E8F880 Offset: 0x3E8F880 VA: 0x3E8F880
	private bool PlayVoice(uint msgId, bool isFromLeft) { }

	// RVA: 0x3E8FF58 Offset: 0x3E8FF58 VA: 0x3E8FF58
	private void PlayVoiceEnd() { }

	// RVA: 0x3E7DC74 Offset: 0x3E7DC74 VA: 0x3E7DC74
	public void OnMsgDragStart(uint msgId, uint msgFromWhere) { }

	// RVA: 0x3E7CE10 Offset: 0x3E7CE10 VA: 0x3E7CE10
	public void OnMsgDragHover(int containerIdx) { }

	// RVA: 0x3E90270 Offset: 0x3E90270 VA: 0x3E90270
	private void TryVibrate(int lastContainerIdx) { }

	// RVA: 0x3E7DBBC Offset: 0x3E7DBBC VA: 0x3E7DBBC
	public void OnMsgDragMove(Vector3 pos) { }

	// RVA: 0x3E7E26C Offset: 0x3E7E26C VA: 0x3E7E26C
	public void OnMsgDragRelease() { }

	// RVA: 0x3E90040 Offset: 0x3E90040 VA: 0x3E90040
	private void ShowDragItem(bool isValid) { }

	// RVA: 0x3E8A404 Offset: 0x3E8A404 VA: 0x3E8A404
	private void HideDragItem() { }

	// RVA: 0x3E90374 Offset: 0x3E90374 VA: 0x3E90374
	private void TryStartAutoScroll(int containerIdx) { }

	[IteratorStateMachine]
	// RVA: 0x3E90924 Offset: 0x3E90924 VA: 0x3E90924
	private IEnumerator AutoScrollCo(int value) { }

	// RVA: 0x3E9044C Offset: 0x3E9044C VA: 0x3E9044C
	private void ListMsgHover(int containerIdx) { }

	// RVA: 0x3E8FD20 Offset: 0x3E8FD20 VA: 0x3E8FD20
	private void ShowMiddleArrowVfxByMsgType(uint msgItemType) { }

	// RVA: 0x3E8FE9C Offset: 0x3E8FE9C VA: 0x3E8FE9C
	private void HideMiddleArrowVfx() { }

	// RVA: 0x3E909F0 Offset: 0x3E909F0 VA: 0x3E909F0
	public static void InitRedTips() { }

	// RVA: 0x3E90AF8 Offset: 0x3E90AF8 VA: 0x3E90AF8
	public static void RemoveLoadoutRedTips() { }

	// RVA: 0x3E90BD0 Offset: 0x3E90BD0 VA: 0x3E90BD0
	public static void RemoveSettingRedTips() { }

	// RVA: 0x3E90CA8 Offset: 0x3E90CA8 VA: 0x3E90CA8
	private void TryShowGuide1() { }

	// RVA: 0x3E90130 Offset: 0x3E90130 VA: 0x3E90130
	private void TryCloseGuide1() { }

	// RVA: 0x3E90638 Offset: 0x3E90638 VA: 0x3E90638
	private void TryShowGuide2() { }

	// RVA: 0x3E90F00 Offset: 0x3E90F00 VA: 0x3E90F00
	private void SetGuideFLagFalse() { }

	// RVA: 0x3E90F60 Offset: 0x3E90F60 VA: 0x3E90F60
	private void TryShowDownloadPopWnd() { }

	// RVA: 0x3E91074 Offset: 0x3E91074 VA: 0x3E91074
	private void DownloadSecondConfirmWnd() { }

	// RVA: 0x3E8D1BC Offset: 0x3E8D1BC VA: 0x3E8D1BC
	private void RefreshDownloadStatus() { }

	// RVA: 0x3E914AC Offset: 0x3E914AC VA: 0x3E914AC
	private List<ResourceID> GetNeedDownloadRes() { }

	// RVA: 0x3E916CC Offset: 0x3E916CC VA: 0x3E916CC
	private void DownloadRes() { }

	// RVA: 0x3E8E098 Offset: 0x3E8E098 VA: 0x3E8E098
	private void RefreshBasicMsgUI() { }

	// RVA: 0x3E91788 Offset: 0x3E91788 VA: 0x3E91788
	private string GetBasicMsgTabName(uint tab) { }

	// RVA: 0x3E918B4 Offset: 0x3E918B4 VA: 0x3E918B4
	public void ScrollToBasicItemByGroupId(uint groupId) { }

	// RVA: 0x3E91CBC Offset: 0x3E91CBC VA: 0x3E91CBC
	private void RefreshMsgBasicTabEasyListView(int index) { }

	// RVA: 0x3E8E82C Offset: 0x3E8E82C VA: 0x3E8E82C
	private void RefreshMsgCustomizationUI() { }

	// RVA: 0x3E8F17C Offset: 0x3E8F17C VA: 0x3E8F17C
	private void ScrollToCustomizationItemByMsgId() { }

	// RVA: 0x3E920EC Offset: 0x3E920EC VA: 0x3E920EC
	public void ScrollToCustomizationItemByGroupId(uint groupId) { }

	// RVA: 0x3E91EF4 Offset: 0x3E91EF4 VA: 0x3E91EF4
	private void RefreshMsgCustomizationTabEasyListView(int index) { }

	// RVA: 0x3E9232C Offset: 0x3E9232C VA: 0x3E9232C
	private int SortIngameQuickChatItemData(IngameQuickChatItemData a, IngameQuickChatItemData b) { }

	// RVA: 0x3E91AB8 Offset: 0x3E91AB8 VA: 0x3E91AB8
	private void ScrollTo(Vector3 pos, UIScrollView scrollView) { }

	// RVA: 0x3E8F494 Offset: 0x3E8F494 VA: 0x3E8F494
	private void OnItemClickOrDragRefreshTabView(uint msgId, uint itemType) { }

	// RVA: 0x3E8F6D8 Offset: 0x3E8F6D8 VA: 0x3E8F6D8
	private void OnItemClickOrDragSetRedTips(uint msgId, uint itemType) { }

	// RVA: 0x3E92528 Offset: 0x3E92528 VA: 0x3E92528
	public void AddNeedSetRedTipsItem(uint msgId) { }

	// RVA: 0x3E92444 Offset: 0x3E92444 VA: 0x3E92444
	private void RemoveNeedSetRedTipsItem(uint msgId) { }

	// RVA: 0x3E8C7B4 Offset: 0x3E8C7B4 VA: 0x3E8C7B4
	private void SetNeedSetRedTipsItems() { }

	[IteratorStateMachine]
	// RVA: 0x3E8BC64 Offset: 0x3E8BC64 VA: 0x3E8BC64
	private IEnumerator FirstCreateUI() { }

	// RVA: 0x3E8D13C Offset: 0x3E8D13C VA: 0x3E8D13C
	private void ForceRefrshMsgForExpireItemWhenSave() { }

	// RVA: 0x3E9260C Offset: 0x3E9260C VA: 0x3E9260C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3E9282C Offset: 0x3E9282C VA: 0x3E9282C
	private void <OnUIInit>b__114_0() { }

	[CompilerGenerated]
	// RVA: 0x3E92838 Offset: 0x3E92838 VA: 0x3E92838
	private void <OnUIInit>b__114_1() { }

	[CompilerGenerated]
	// RVA: 0x3E92840 Offset: 0x3E92840 VA: 0x3E92840
	private void <OnUIInit>b__114_2() { }

	[CompilerGenerated]
	// RVA: 0x3E92848 Offset: 0x3E92848 VA: 0x3E92848
	private void <OnUIInit>b__114_3() { }

	[CompilerGenerated]
	// RVA: 0x3E92850 Offset: 0x3E92850 VA: 0x3E92850
	private void <OnUIInit>b__114_4() { }

	[CompilerGenerated]
	// RVA: 0x3E92858 Offset: 0x3E92858 VA: 0x3E92858
	private void <OnUIInit>b__114_5() { }

	[CompilerGenerated]
	// RVA: 0x3E92860 Offset: 0x3E92860 VA: 0x3E92860
	private void <OnUIInit>b__114_6() { }

	[CompilerGenerated]
	// RVA: 0x3E928F8 Offset: 0x3E928F8 VA: 0x3E928F8
	private bool <OnUIInit>b__114_7() { }

	[CompilerGenerated]
	// RVA: 0x3E92908 Offset: 0x3E92908 VA: 0x3E92908
	private UITable2.IUITable2Item <InitMsgTemplate>b__116_0() { }

	[CompilerGenerated]
	// RVA: 0x3E929BC Offset: 0x3E929BC VA: 0x3E929BC
	private UITable2.IUITable2Item <InitMsgTemplate>b__116_1() { }

	[CompilerGenerated]
	// RVA: 0x3E92A88 Offset: 0x3E92A88 VA: 0x3E92A88
	private UITable2.IUITable2Item <InitMsgTemplate>b__116_2() { }

	[CompilerGenerated]
	// RVA: 0x3E92B3C Offset: 0x3E92B3C VA: 0x3E92B3C
	private UITable2.IUITable2Item <InitMsgTemplate>b__116_3() { }

	[CompilerGenerated]
	// RVA: 0x3E92C08 Offset: 0x3E92C08 VA: 0x3E92C08
	private void <PopConfirmSaveWnd>b__127_0() { }

	[CompilerGenerated]
	// RVA: 0x3E92C10 Offset: 0x3E92C10 VA: 0x3E92C10
	private void <PopConfirmSaveWnd>b__127_1() { }

	// RVA: 0x3E92C18 Offset: 0x3E92C18 VA: 0x3E92C18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E92C20 Offset: 0x3E92C20 VA: 0x3E92C20
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3E92C28 Offset: 0x3E92C28 VA: 0x3E92C28
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3E92C30 Offset: 0x3E92C30 VA: 0x3E92C30
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3E92C38 Offset: 0x3E92C38 VA: 0x3E92C38
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3E92C40 Offset: 0x3E92C40 VA: 0x3E92C40
	public void <>iFixBaseProxy_OnHelpButtonClick() { }

	// RVA: 0x3E92C48 Offset: 0x3E92C48 VA: 0x3E92C48
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class QuickMessageItem2List : IEasyList // TypeDefIndex: 23201
{

	// Fields
	private UIQuickMessageSettingController m_Owner; // 0x10

	// Methods

	// RVA: 0x3E92C50 Offset: 0x3E92C50 VA: 0x3E92C50
	public void .ctor(UIQuickMessageSettingController owner) { }

	// RVA: 0x3E92C84 Offset: 0x3E92C84 VA: 0x3E92C84 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3E92DE8 Offset: 0x3E92DE8 VA: 0x3E92DE8 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class QuickMessageTabItem : IEasyList // TypeDefIndex: 23202
{

	// Fields
	private UIQuickMessageSettingController m_Owner; // 0x10
	private EQuickChatMainTab m_MainTab; // 0x18

	// Methods

	// RVA: 0x3E92E58 Offset: 0x3E92E58 VA: 0x3E92E58
	public void .ctor(UIQuickMessageSettingController owner, EQuickChatMainTab mainTab) { }

	// RVA: 0x3E92EA0 Offset: 0x3E92EA0 VA: 0x3E92EA0 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3E930B8 Offset: 0x3E930B8 VA: 0x3E930B8 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass180_0 // TypeDefIndex: 23203
{

	// Fields
	public uint groupId; // 0x10

	// Methods

	// RVA: 0x3E93128 Offset: 0x3E93128 VA: 0x3E93128
	public void .ctor() { }

	// RVA: 0x3E93130 Offset: 0x3E93130 VA: 0x3E93130
	internal bool <ScrollToCustomizationItemByMsgId>b__0(uint g) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass184_0 // TypeDefIndex: 23204
{

	// Fields
	public UIScrollView scrollView; // 0x10

	// Methods

	// RVA: 0x3E93140 Offset: 0x3E93140 VA: 0x3E93140
	public void .ctor() { }

	// RVA: 0x3E93148 Offset: 0x3E93148 VA: 0x3E93148
	internal void <ScrollTo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass185_0 // TypeDefIndex: 23205
{

	// Fields
	public IngameQuickChatItemData customizationData; // 0x10
	public IngameQuickChatData basicData; // 0x18

	// Methods

	// RVA: 0x3E93164 Offset: 0x3E93164 VA: 0x3E93164
	public void .ctor() { }

	// RVA: 0x3E9316C Offset: 0x3E9316C VA: 0x3E9316C
	internal bool <OnItemClickOrDragRefreshTabView>b__0(uint g) { }

	// RVA: 0x3E93190 Offset: 0x3E93190 VA: 0x3E93190
	internal bool <OnItemClickOrDragRefreshTabView>b__1(uint g) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoScrollCo>d__156 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23206
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIQuickMessageSettingController <>4__this; // 0x20
	public int value; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3E931B4 Offset: 0x3E931B4 VA: 0x3E931B4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3E931E0 Offset: 0x3E931E0 VA: 0x3E931E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3E931E4 Offset: 0x3E931E4 VA: 0x3E931E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3E933E4 Offset: 0x3E933E4 VA: 0x3E933E4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3E933EC Offset: 0x3E933EC VA: 0x3E933EC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3E9342C Offset: 0x3E9342C VA: 0x3E9342C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <FirstCreateUI>d__190 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23207
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIQuickMessageSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3E93434 Offset: 0x3E93434 VA: 0x3E93434
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3E93460 Offset: 0x3E93460 VA: 0x3E93460 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3E93464 Offset: 0x3E93464 VA: 0x3E93464 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3E93604 Offset: 0x3E93604 VA: 0x3E93604 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3E9360C Offset: 0x3E9360C VA: 0x3E9360C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3E9364C Offset: 0x3E9364C VA: 0x3E9364C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
