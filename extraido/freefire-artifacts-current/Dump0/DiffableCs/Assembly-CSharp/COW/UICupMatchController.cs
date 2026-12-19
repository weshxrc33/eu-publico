// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 16340
{

	// Fields
	private UICupMatchView m_View; // 0x128
	private UIModelCupMatch m_ModelCupMatch; // 0x130
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0x138
	private UIModelLobbyEventBubble m_UIModelLobbyEventBubble; // 0x140
	private CupOpenInfoDesc m_CupOpenInfo; // 0x148
	private CupSettingDesc m_CupSettingInfo; // 0x150
	private CupCDNSettingDesc m_CupCDNSetting; // 0x158
	private MapOpeningInfo m_MapInfo; // 0x160
	private uint m_CupMatchType; // 0x168
	private uint m_BtnBGGrey; // 0x16C
	private uint m_CupMatchID; // 0x170
	private int m_CupMatchKey; // 0x174
	private bool m_NeedUpdateTeamInfo; // 0x178
	private bool m_AccomplisedPage; // 0x179
	private Color m_StartBtnColor; // 0x17C
	private UINavigationData m_LastNavigationData; // 0x190
	private UIModelCupMatch.CupMatchOpenState m_CupMatchState; // 0x198
	private List<Transform> m_RewardContainerList; // 0x1A0
	private bool m_IsTeamMode; // 0x1A8
	private bool m_FromJoinBtn; // 0x1A9
	private bool m_TeamTabClickLogged; // 0x1AA
	private UICupMatchController.EPage m_CurSelectPage; // 0x1AC
	private UIStandardDrawerTabController m_DrawerTabCtrl; // 0x1B0
	private UICupMatchTeamProfileSelfController m_TeamProfileSelfCtrl; // 0x1B8
	private UICupMatchCoursePageController m_CoursePageCtrl; // 0x1C0
	private UICupMatchAccomplishedController m_AccomplishedCtrl; // 0x1C8
	private Dictionary<int, UIToggleButton> m_StateBtnDict; // 0x1D0
	private string[] m_DayInWeekStrDict; // 0x1D8
	private const float VFX_BLINK_DURATION = 2.15;
	private const string ACCOMPLISHED_KEY = "T_31_ZZ_ACCOMPLISHED_BTN";
	private const string COURSE_KEY = "T_31_ZZ_COURSE_BTN";
	private const string MAIN_TAB_NAME = "T_24_T_CS_INDEX1";
	private const string TEAM_TAB_NAME = "T_24_T_CS_INDEX2";
	private const string COURSE_TAB_NAME = "T_27_XC_CUP_INDEX_SCHEDULE";
	private List<StandardTabItemViewData> m_MainTabDataList; // 0x1E0

	// Methods

	// RVA: 0x1D45EB8 Offset: 0x1D45EB8 VA: 0x1D45EB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D45F5C Offset: 0x1D45F5C VA: 0x1D45F5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D46CFC Offset: 0x1D46CFC VA: 0x1D46CFC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D46F78 Offset: 0x1D46F78 VA: 0x1D46F78 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1D475EC Offset: 0x1D475EC VA: 0x1D475EC
	private void SetTierInfo() { }

	// RVA: 0x1D481C0 Offset: 0x1D481C0 VA: 0x1D481C0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1D466B0 Offset: 0x1D466B0 VA: 0x1D466B0
	private void InitRewardContainer() { }

	// RVA: 0x1D4693C Offset: 0x1D4693C VA: 0x1D4693C
	private void InitLookUpDict() { }

	// RVA: 0x1D47A68 Offset: 0x1D47A68 VA: 0x1D47A68
	private void CreateTabs() { }

	// RVA: 0x1D48514 Offset: 0x1D48514 VA: 0x1D48514
	private void CreateTeamPage() { }

	// RVA: 0x1D48684 Offset: 0x1D48684 VA: 0x1D48684
	private void CreateCoursePage() { }

	// RVA: 0x1D48808 Offset: 0x1D48808 VA: 0x1D48808
	private void CreateAccomplishedPage() { }

	// RVA: 0x1D474B8 Offset: 0x1D474B8 VA: 0x1D474B8
	private void RefreshView() { }

	// RVA: 0x1D48974 Offset: 0x1D48974 VA: 0x1D48974
	private void RefreshMainPageInfo() { }

	// RVA: 0x1D48270 Offset: 0x1D48270 VA: 0x1D48270
	private void UpdateTabRedPoint() { }

	// RVA: 0x1D472DC Offset: 0x1D472DC VA: 0x1D472DC
	protected void SetCDNBG() { }

	// RVA: 0x1D48DE8 Offset: 0x1D48DE8 VA: 0x1D48DE8
	private void RefreshSeasonInfo() { }

	// RVA: 0x1D49128 Offset: 0x1D49128 VA: 0x1D49128 Slot: 79
	protected virtual void RefreshCupIcon() { }

	// RVA: 0x1D477B0 Offset: 0x1D477B0 VA: 0x1D477B0
	private void SetStartMatchBtnState() { }

	// RVA: 0x1D478A0 Offset: 0x1D478A0 VA: 0x1D478A0
	private void SetMainPageTeamBtnState() { }

	// RVA: 0x1D492B4 Offset: 0x1D492B4 VA: 0x1D492B4
	private string CheckCanStartMatch() { }

	// RVA: 0x1D48EF8 Offset: 0x1D48EF8 VA: 0x1D48EF8
	private void RefreshNoticeBtn() { }

	// RVA: 0x1D49590 Offset: 0x1D49590 VA: 0x1D49590
	private bool IsShowNotice() { }

	// RVA: 0x1D495F4 Offset: 0x1D495F4 VA: 0x1D495F4 Slot: 80
	protected virtual void AutoShowNotice() { }

	// RVA: 0x1D49718 Offset: 0x1D49718 VA: 0x1D49718
	private void ShowNoticeWnd() { }

	// RVA: 0x1D480CC Offset: 0x1D480CC VA: 0x1D480CC
	private bool IsNoticShow() { }

	// RVA: 0x1D49EF8 Offset: 0x1D49EF8 VA: 0x1D49EF8
	private void SetCDNUrlList(List<string> cdnList, string url) { }

	// RVA: 0x1D48FC0 Offset: 0x1D48FC0 VA: 0x1D48FC0
	private void RefreshTicket() { }

	// RVA: 0x1D483D0 Offset: 0x1D483D0 VA: 0x1D483D0
	private void RefreshCourseRedPoint() { }

	// RVA: 0x1D482D4 Offset: 0x1D482D4 VA: 0x1D482D4
	private void RefreshTeamRedPoint() { }

	// RVA: 0x1D4A024 Offset: 0x1D4A024 VA: 0x1D4A024
	public void RefreshFirstReward() { }

	// RVA: 0x1D4A42C Offset: 0x1D4A42C VA: 0x1D4A42C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1D4A4B0 Offset: 0x1D4A4B0 VA: 0x1D4A4B0 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1D4A550 Offset: 0x1D4A550 VA: 0x1D4A550
	private void OnStartMatchBtnClick() { }

	// RVA: 0x1D4A924 Offset: 0x1D4A924 VA: 0x1D4A924
	private void OnShowAllRewardBtnClick() { }

	// RVA: 0x1D4ABF8 Offset: 0x1D4ABF8 VA: 0x1D4ABF8
	private void OnBtnAccomplishedClick() { }

	// RVA: 0x1D4AA1C Offset: 0x1D4AA1C VA: 0x1D4AA1C
	private void ShowAllReward() { }

	// RVA: 0x1D4AF64 Offset: 0x1D4AF64 VA: 0x1D4AF64
	private void OnSeasonTipsBtnClick() { }

	// RVA: 0x1D4B588 Offset: 0x1D4B588 VA: 0x1D4B588
	private void OnNoticyBtnClick() { }

	// RVA: 0x1D4B698 Offset: 0x1D4B698 VA: 0x1D4B698
	private void OnMapModeSelecteSuccess(MapModeData ctx) { }

	// RVA: 0x1D4B79C Offset: 0x1D4B79C VA: 0x1D4B79C
	public void OnBtnMainPageClick() { }

	// RVA: 0x1D4BA74 Offset: 0x1D4BA74 VA: 0x1D4BA74
	public void OnBtnTeamPageClick() { }

	// RVA: 0x1D4BEB0 Offset: 0x1D4BEB0 VA: 0x1D4BEB0
	public void OnBtnCourseClick() { }

	// RVA: 0x1D4BFD4 Offset: 0x1D4BFD4 VA: 0x1D4BFD4
	private void ShowCupMatchRecruitWnd() { }

	// RVA: 0x1D4C138 Offset: 0x1D4C138 VA: 0x1D4C138
	private void OnTicketClick(UiTopBarToken1ClickContext param) { }

	// RVA: 0x1D4C2CC Offset: 0x1D4C2CC VA: 0x1D4C2CC
	public void GotoTeamPage() { }

	// RVA: 0x1D4C3C0 Offset: 0x1D4C3C0 VA: 0x1D4C3C0
	public void GotoPage(UICupMatchController.EPage page) { }

	// RVA: 0x1D4B994 Offset: 0x1D4B994 VA: 0x1D4B994
	private void ShowMainPage() { }

	// RVA: 0x1D4BD9C Offset: 0x1D4BD9C VA: 0x1D4BD9C
	private void ShowTeamPage() { }

	// RVA: 0x1D4AC68 Offset: 0x1D4AC68 VA: 0x1D4AC68
	private void ShowCoursePage() { }

	// RVA: 0x1D4ADEC Offset: 0x1D4ADEC VA: 0x1D4ADEC
	private void ShowAccomplisedPage() { }

	// RVA: 0x1D4C518 Offset: 0x1D4C518 VA: 0x1D4C518
	private void OnBtnRecuitClick() { }

	// RVA: 0x1D4C6D0 Offset: 0x1D4C6D0 VA: 0x1D4C6D0 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D4C9A4 Offset: 0x1D4C9A4 VA: 0x1D4C9A4 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D4CA2C Offset: 0x1D4CA2C VA: 0x1D4CA2C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1D4CAF8 Offset: 0x1D4CAF8 VA: 0x1D4CAF8
	private string <RefreshMainPageInfo>b__49_0(uint item) { }

	[CompilerGenerated]
	// RVA: 0x1D4CB30 Offset: 0x1D4CB30 VA: 0x1D4CB30
	private bool <SetCDNBG>b__51_0(AdvertDesc ad) { }

	[CompilerGenerated]
	// RVA: 0x1D4CB54 Offset: 0x1D4CB54 VA: 0x1D4CB54
	private void <OnStartMatchBtnClick>b__69_0() { }

	[CompilerGenerated]
	// RVA: 0x1D4CB80 Offset: 0x1D4CB80 VA: 0x1D4CB80
	private void <OnStartMatchBtnClick>b__69_1() { }

	// RVA: 0x1D4CBAC Offset: 0x1D4CBAC VA: 0x1D4CBAC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D4CBB4 Offset: 0x1D4CBB4 VA: 0x1D4CBB4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1D4CBBC Offset: 0x1D4CBBC VA: 0x1D4CBBC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1D4CBC4 Offset: 0x1D4CBC4 VA: 0x1D4CBC4
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1D4CBCC Offset: 0x1D4CBCC VA: 0x1D4CBCC
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1D4CBD4 Offset: 0x1D4CBD4 VA: 0x1D4CBD4
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPage // TypeDefIndex: 16338
{

	// Fields
	public int value__; // 0x0
	public const UICupMatchController.EPage None = -1;
	public const UICupMatchController.EPage Main = 0;
	public const UICupMatchController.EPage Team = 1;
	public const UICupMatchController.EPage Course = 2;
	public const UICupMatchController.EPage Accomplished = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16339
{

	// Fields
	public static readonly UICupMatchController.<>c <>9; // 0x0
	public static Converter<uint, string> <>9__73_0; // 0x8

	// Methods

	// RVA: 0x1D4CBDC Offset: 0x1D4CBDC VA: 0x1D4CBDC
	private static void .cctor() { }

	// RVA: 0x1D4CC40 Offset: 0x1D4CC40 VA: 0x1D4CC40
	public void .ctor() { }

	// RVA: 0x1D4CC48 Offset: 0x1D4CC48 VA: 0x1D4CC48
	internal string <OnSeasonTipsBtnClick>b__73_0(uint day) { }
}
