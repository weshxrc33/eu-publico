// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 16137
{

	// Fields
	private UIChampionshipView m_View; // 0x128
	protected UIModelChampionship m_ModelChampionship; // 0x130
	protected ChampionshipInfo m_ChampionshipInfo; // 0x138
	protected ChampionshipOpenInfoDesc m_ChampionshipOpenInfo; // 0x140
	protected ChampionshipSettingDesc m_ChampionshipSettingInfo; // 0x148
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0x150
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0x158
	protected uint m_ChampionshipType; // 0x160
	private MapOpeningInfo m_MapInfo; // 0x168
	private uint m_BtnBGGrey; // 0x170
	protected uint m_ChampionshipID; // 0x174
	private bool m_NeedUpdateCSInfo; // 0x178
	private Color m_StartBtnColor; // 0x17C
	private UINavigationData m_LastNavigationData; // 0x190
	private UIModelChampionship.ChampionshipOpenState m_ChampionshipState; // 0x198
	private List<Transform> m_RewardContainerList; // 0x1A0
	private List<Transform> m_NewRewardContainerList; // 0x1A8
	private List<Transform> m_RewardParentContainerList; // 0x1B0
	private List<Transform> m_ChampionshipRewardContainerList; // 0x1B8
	private int m_LastRankPos; // 0x1C0
	private bool m_NeedPlayRewardAnim; // 0x1C4
	private bool m_TransitionAnimFinish; // 0x1C5
	private UIChampionshipController.LeaderBoardEasyList m_LeaderBoardEasyList; // 0x1C8
	private UIChampionshipLeaderBoardItem m_LeaderBoardSelfItem; // 0x1D0
	private UIStandardDrawerTabController m_DrawerTabCtrl; // 0x1D8
	private bool m_FromJoinBtn; // 0x1E0
	private bool m_TeamTabClickLogged; // 0x1E1
	private string m_MatchStateClockTips; // 0x1E8
	private UIChampionshipController.EPage m_CurSelectPage; // 0x1F0
	private UIChampionshipTeamProfileSelfController m_TeamProfileSelfCtrl; // 0x1F8
	private UICountDownController m_MatchOpenCountDownCtrl; // 0x200
	private Dictionary<int, UIToggleButton> m_StateBtnDict; // 0x208
	private string[] m_DayInWeekStrDict; // 0x210
	private const float VFX_BLINK_DURATION = 2.15;
	private bool m_IsMatchEnd; // 0x218
	private bool m_IsTeamMode; // 0x219

	// Methods

	// RVA: 0x1C513C8 Offset: 0x1C513C8 VA: 0x1C513C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C5146C Offset: 0x1C5146C VA: 0x1C5146C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C52A04 Offset: 0x1C52A04 VA: 0x1C52A04 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C52C68 Offset: 0x1C52C68 VA: 0x1C52C68 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1C542F0 Offset: 0x1C542F0 VA: 0x1C542F0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1C51DB8 Offset: 0x1C51DB8 VA: 0x1C51DB8
	private void InitRewardContainer() { }

	// RVA: 0x1C52644 Offset: 0x1C52644 VA: 0x1C52644
	private void InitLookUpDict() { }

	// RVA: 0x1C538BC Offset: 0x1C538BC VA: 0x1C538BC
	private void CreateTabs() { }

	// RVA: 0x1C5369C Offset: 0x1C5369C VA: 0x1C5369C
	private void CreateTeamPage() { }

	// RVA: 0x1C543FC Offset: 0x1C543FC VA: 0x1C543FC
	public UIChampionshipTeamProfileSelfController GetTeamCtrl() { }

	// RVA: 0x1C530EC Offset: 0x1C530EC VA: 0x1C530EC
	private void RefreshView() { }

	// RVA: 0x1C54EEC Offset: 0x1C54EEC VA: 0x1C54EEC
	private void RefreshMatchStateInfo() { }

	// RVA: 0x1C54454 Offset: 0x1C54454 VA: 0x1C54454
	private void RefreshMainPageInfo() { }

	// RVA: 0x1C5439C Offset: 0x1C5439C VA: 0x1C5439C
	private void UpdateTabRedPoint() { }

	// RVA: 0x1C53008 Offset: 0x1C53008 VA: 0x1C53008
	protected void SetCDNBG() { }

	// RVA: 0x1C55438 Offset: 0x1C55438 VA: 0x1C55438
	private void RequestLeaderBoardFriend(bool force) { }

	// RVA: 0x1C55494 Offset: 0x1C55494 VA: 0x1C55494
	private void RequestLeaderBoardRegion(bool force) { }

	// RVA: 0x1C555D8 Offset: 0x1C555D8 VA: 0x1C555D8
	private void RefreshLeardBoard() { }

	// RVA: 0x1C558D0 Offset: 0x1C558D0 VA: 0x1C558D0
	private void RefreshSelfLeardBoard() { }

	// RVA: 0x1C559A0 Offset: 0x1C559A0 VA: 0x1C559A0
	private void RefreshGameResult() { }

	// RVA: 0x1C54C44 Offset: 0x1C54C44 VA: 0x1C54C44
	private void RefreshSeasonInfo() { }

	// RVA: 0x1C55FA0 Offset: 0x1C55FA0 VA: 0x1C55FA0 Slot: 79
	protected virtual void RefreshCupIcon() { }

	// RVA: 0x1C561FC Offset: 0x1C561FC VA: 0x1C561FC
	private void RefreshRankReward() { }

	// RVA: 0x1C55398 Offset: 0x1C55398 VA: 0x1C55398
	private void SetRankReward(int rank, List<Transform> rewardContainerList, bool itemActive = true, List<Transform> parentContainerList) { }

	// RVA: 0x1C5646C Offset: 0x1C5646C VA: 0x1C5646C
	private bool CheckRankRangUp(int rankBefore, int rankNow) { }

	// RVA: 0x1C56530 Offset: 0x1C56530 VA: 0x1C56530
	private void RefreshPosReward(int rank, List<Transform> rewardContainerList, bool itemActive = true, List<Transform> parentContainerList) { }

	// RVA: 0x1C532DC Offset: 0x1C532DC VA: 0x1C532DC
	private void SetStartMatchBtnState() { }

	// RVA: 0x1C533CC Offset: 0x1C533CC VA: 0x1C533CC
	private void SetMainPageTeamBtnState() { }

	// RVA: 0x1C569C0 Offset: 0x1C569C0 VA: 0x1C569C0
	private string CheckCanStartMatch() { }

	// RVA: 0x1C54E1C Offset: 0x1C54E1C VA: 0x1C54E1C
	private void RefreshNoticeBtn() { }

	// RVA: 0x1C56D64 Offset: 0x1C56D64 VA: 0x1C56D64
	private bool ShowNotice() { }

	// RVA: 0x1C56DC8 Offset: 0x1C56DC8 VA: 0x1C56DC8 Slot: 80
	protected virtual void AutoShowNotice() { }

	// RVA: 0x1C56F18 Offset: 0x1C56F18 VA: 0x1C56F18
	private void ShowNoticeWnd() { }

	// RVA: 0x1C57714 Offset: 0x1C57714 VA: 0x1C57714
	private void SetCDNUrlList(List<string> cdnList, string url) { }

	// RVA: 0x1C54F74 Offset: 0x1C54F74 VA: 0x1C54F74
	private void RefreshChampionReward() { }

	// RVA: 0x1C57840 Offset: 0x1C57840 VA: 0x1C57840
	private void OnStartMatchBtnClick() { }

	// RVA: 0x1C57C88 Offset: 0x1C57C88 VA: 0x1C57C88
	private void OnShowAllRewardBtnClick() { }

	// RVA: 0x1C57E70 Offset: 0x1C57E70 VA: 0x1C57E70
	private void OnSeasonTipsBtnClick() { }

	// RVA: 0x1C58494 Offset: 0x1C58494 VA: 0x1C58494
	private void OnNoticyBtnClick() { }

	// RVA: 0x1C584EC Offset: 0x1C584EC VA: 0x1C584EC
	private void OnMapModeSelecteSuccess(MapModeData ctx) { }

	// RVA: 0x1C585F0 Offset: 0x1C585F0 VA: 0x1C585F0
	private void AnimationEventHandler(string data) { }

	// RVA: 0x1C58758 Offset: 0x1C58758 VA: 0x1C58758
	public void OnBtnMainPageClick() { }

	// RVA: 0x1C588C8 Offset: 0x1C588C8 VA: 0x1C588C8
	public void OnBtnTeamPageClick() { }

	// RVA: 0x1C58BCC Offset: 0x1C58BCC VA: 0x1C58BCC
	public void OnBtnLadderPageClick() { }

	// RVA: 0x1C58D88 Offset: 0x1C58D88 VA: 0x1C58D88
	public void OnBtnMainPageSignUpClick() { }

	// RVA: 0x1C58DF4 Offset: 0x1C58DF4 VA: 0x1C58DF4
	private void ShowChampionshipRecruitWnd() { }

	// RVA: 0x1C58F58 Offset: 0x1C58F58 VA: 0x1C58F58
	private void GotoTeamPage() { }

	// RVA: 0x1C58FD4 Offset: 0x1C58FD4 VA: 0x1C58FD4
	private void GotoLadderPage() { }

	// RVA: 0x1C58804 Offset: 0x1C58804 VA: 0x1C58804
	private void ShowMainPage() { }

	// RVA: 0x1C58AEC Offset: 0x1C58AEC VA: 0x1C58AEC
	private void ShowTeamPage() { }

	// RVA: 0x1C58C94 Offset: 0x1C58C94 VA: 0x1C58C94
	private void ShowLadderPage() { }

	// RVA: 0x1C59050 Offset: 0x1C59050 VA: 0x1C59050
	private void OnBtnRecuitClick() { }

	// RVA: 0x1C591A8 Offset: 0x1C591A8 VA: 0x1C591A8 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C593DC Offset: 0x1C593DC VA: 0x1C593DC Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C59494 Offset: 0x1C59494 VA: 0x1C59494
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1C595D4 Offset: 0x1C595D4 VA: 0x1C595D4
	private void <OnUIInit>b__40_0(UIToggleButton e) { }

	[CompilerGenerated]
	// RVA: 0x1C595F8 Offset: 0x1C595F8 VA: 0x1C595F8
	private void <CreateTeamPage>b__47_0() { }

	[CompilerGenerated]
	// RVA: 0x1C59624 Offset: 0x1C59624 VA: 0x1C59624
	private string <RefreshMainPageInfo>b__51_0(uint item) { }

	[CompilerGenerated]
	// RVA: 0x1C596F4 Offset: 0x1C596F4 VA: 0x1C596F4
	private void <OnStartMatchBtnClick>b__74_0() { }

	[CompilerGenerated]
	// RVA: 0x1C59720 Offset: 0x1C59720 VA: 0x1C59720
	private void <OnStartMatchBtnClick>b__74_1() { }

	[CompilerGenerated]
	// RVA: 0x1C5974C Offset: 0x1C5974C VA: 0x1C5974C
	private void <OnStartMatchBtnClick>b__74_2() { }

	// RVA: 0x1C59778 Offset: 0x1C59778 VA: 0x1C59778
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C59780 Offset: 0x1C59780 VA: 0x1C59780
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1C59788 Offset: 0x1C59788 VA: 0x1C59788
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1C59790 Offset: 0x1C59790 VA: 0x1C59790
	public void <>iFixBaseProxy_OnNavigationClosed() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPage // TypeDefIndex: 16133
{

	// Fields
	public int value__; // 0x0
	public const UIChampionshipController.EPage Main = 0;
	public const UIChampionshipController.EPage Team = 1;
	public const UIChampionshipController.EPage Ladder = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETeamSubPage // TypeDefIndex: 16134
{

	// Fields
	public int value__; // 0x0
	public const UIChampionshipController.ETeamSubPage Info = 0;
	public const UIChampionshipController.ETeamSubPage Reward = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LeaderBoardEasyList : IEasyList // TypeDefIndex: 16135
{

	// Fields
	private UIChampionshipController championshipController; // 0x10
	public uint championshipType; // 0x18

	// Methods

	// RVA: 0x1C59798 Offset: 0x1C59798 VA: 0x1C59798
	public void .ctor(UIChampionshipController championshipController) { }

	// RVA: 0x1C597CC Offset: 0x1C597CC VA: 0x1C597CC Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1C59834 Offset: 0x1C59834 VA: 0x1C59834 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16136
{

	// Fields
	public static readonly UIChampionshipController.<>c <>9; // 0x0
	public static Converter<uint, string> <>9__76_0; // 0x8

	// Methods

	// RVA: 0x1C59924 Offset: 0x1C59924 VA: 0x1C59924
	private static void .cctor() { }

	// RVA: 0x1C59988 Offset: 0x1C59988 VA: 0x1C59988
	public void .ctor() { }

	// RVA: 0x1C59990 Offset: 0x1C59990 VA: 0x1C59990
	internal string <OnSeasonTipsBtnClick>b__76_0(uint day) { }
}
