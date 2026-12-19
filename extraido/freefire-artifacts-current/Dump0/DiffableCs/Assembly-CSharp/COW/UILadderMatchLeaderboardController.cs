// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILadderMatchLeaderboardController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 17290
{

	// Fields
	private LadderMatchLeaderboardView m_View; // 0xB0
	private UIModelLeaderBoard m_ModelBoard; // 0xB8
	private UIModelCSLadderMatch m_ModelLadderCS; // 0xC0
	private UIModelPeriodicLadderMatch m_ModelLadderPeriodic; // 0xC8
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournament; // 0xD0
	private uint m_BRFriendBoardType; // 0xD8
	private uint m_BRRegionBoardType; // 0xDC
	private int m_SeasonID; // 0xE0
	private bool NeedResetListPos; // 0xE4
	private bool m_IsShrink; // 0xE5
	private JAOINJHFCPM m_LadderMatchType; // 0xE8
	private bool m_IsRegion; // 0xEC
	private ERankIconDisplayTypes m_CurRankIconDisplayType; // 0xF0
	private UILadderMatchLeaderboardItemController m_selfLeaderItem; // 0xF8
	private Vector4 m_BaseClipRegion; // 0x100
	private Vector3 m_MainWidgetOriginalPosition; // 0x110
	private Vector3 m_MainWidgetShrinkPosition; // 0x11C
	private bool m_FriendLeaderboardDataChange; // 0x128
	private bool m_RegionLeaderboardDataChange; // 0x129
	private LeaderBoardIDV2 m_HCRegionBoardIDV2; // 0x130
	private LeaderBoardIDV2 m_HCFriendBoardIDV2; // 0x138

	// Properties
	public JAOINJHFCPM LadderMatchType { get; }
	public bool IsShrink { get; set; }

	// Methods

	// RVA: 0x21A78E0 Offset: 0x21A78E0 VA: 0x21A78E0
	public JAOINJHFCPM get_LadderMatchType() { }

	// RVA: 0x21A7940 Offset: 0x21A7940 VA: 0x21A7940
	public bool get_IsShrink() { }

	// RVA: 0x21A79A0 Offset: 0x21A79A0 VA: 0x21A79A0
	public void set_IsShrink(bool value) { }

	// RVA: 0x21A7A08 Offset: 0x21A7A08 VA: 0x21A7A08
	public static ResourceID GetResourceID() { }

	// RVA: 0x21A7AB4 Offset: 0x21A7AB4 VA: 0x21A7AB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21A80A0 Offset: 0x21A80A0 VA: 0x21A80A0
	public void SetViewData(JAOINJHFCPM ladderMatchType) { }

	// RVA: 0x21A8620 Offset: 0x21A8620 VA: 0x21A8620
	private void OnFriendTabClick() { }

	// RVA: 0x21A8D98 Offset: 0x21A8D98 VA: 0x21A8D98
	private void RefreshToggleBtnStateFriendsAndAll(bool isFriend) { }

	// RVA: 0x21A8E60 Offset: 0x21A8E60 VA: 0x21A8E60
	private void OnGlobalTabClick() { }

	// RVA: 0x21A8750 Offset: 0x21A8750 VA: 0x21A8750
	private void RefreshFriendLeaderboardList() { }

	// RVA: 0x21A8F84 Offset: 0x21A8F84 VA: 0x21A8F84
	private void RefreshRegionLeaderboardList() { }

	// RVA: 0x21AA92C Offset: 0x21AA92C VA: 0x21AA92C
	public void InitTweenBoard() { }

	// RVA: 0x21AAA74 Offset: 0x21AAA74 VA: 0x21AAA74
	public void OnBtnHideClick() { }

	// RVA: 0x21AABB0 Offset: 0x21AABB0 VA: 0x21AABB0
	public void OnBtnCloseClick() { }

	// RVA: 0x21AAEAC Offset: 0x21AAEAC VA: 0x21AAEAC
	private void RefreshCurrentLeaderboardTabList() { }

	// RVA: 0x21A9564 Offset: 0x21A9564 VA: 0x21A9564
	private void RefreshSelfRank(List<LeaderBoardInfo> _list, bool showClosedUI = false, bool isFriend = false) { }

	// RVA: 0x21A9D88 Offset: 0x21A9D88 VA: 0x21A9D88
	private void RefreshSelfCSRank(bool isFriend = false, bool showClosedUI = false) { }

	// RVA: 0x21AA6D0 Offset: 0x21AA6D0 VA: 0x21AA6D0
	private void RefreshSelfCSPeakRank(bool isFriend = false, bool showClosedUI = false) { }

	// RVA: 0x21AA048 Offset: 0x21AA048 VA: 0x21AA048
	private void RefreshSelfPeriodicRank(bool isFriend = false) { }

	// RVA: 0x21AA238 Offset: 0x21AA238 VA: 0x21AA238
	private void RefreshSelfHCRank(List<LeaderBoardInfo> _list, bool showClosedUI = false, bool isFriend = false) { }

	// RVA: 0x21A99E0 Offset: 0x21A99E0 VA: 0x21A99E0
	private void RefreshItemList(List<LeaderBoardInfo> _list, bool isFriend = false) { }

	// RVA: 0x21AAF88 Offset: 0x21AAF88 VA: 0x21AAF88
	public bool GetIsRegionClick() { }

	// RVA: 0x21AAFE8 Offset: 0x21AAFE8 VA: 0x21AAFE8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21AB220 Offset: 0x21AB220 VA: 0x21AB220 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21AB370 Offset: 0x21AB370 VA: 0x21AB370 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x21AB450 Offset: 0x21AB450 VA: 0x21AB450 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x21AB4C0 Offset: 0x21AB4C0 VA: 0x21AB4C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x21AB558 Offset: 0x21AB558 VA: 0x21AB558
	private void <InitTweenBoard>b__34_0() { }

	// RVA: 0x21AB640 Offset: 0x21AB640 VA: 0x21AB640
	public void <>iFixBaseProxy_OnUIInit() { }
}
