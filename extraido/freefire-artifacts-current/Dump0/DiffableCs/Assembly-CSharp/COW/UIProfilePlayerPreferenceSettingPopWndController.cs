// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfilePlayerPreferenceSettingPopWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23148
{

	// Fields
	private ulong m_accoutid; // 0xF0
	private UIProfilePlayerPreferenceSettingPopWndView m_View; // 0xF8
	private UIModelProfile m_ModelProfile; // 0x100
	private ulong m_MyAccountID; // 0x108
	private bool m_IsLocalPlayer; // 0x110
	private UIProfilePlayerPreferenceSettingPopWndController.EToggle m_MainToggle; // 0x114
	private UIProfilePlayerPreferenceSettingPopWndController.ESubToggle m_SubToggle; // 0x118
	private POAALEBDLMC m_UserData; // 0x120
	private SocialBasicInfo m_SocailBasicInfo; // 0x128
	private BadgeInfo m_BadgeInfo; // 0x130
	private const int TOGGLE_GROUP_ID = 117;
	private LocLang m_SelectedLan; // 0x138
	private List<PopMenuData> m_LanDataList; // 0x140
	private List<PopMenuData> m_SexDataList; // 0x148
	private List<PopMenuData> m_DefaultShowDataList; // 0x150
	private List<PopMenuData> m_OnLineTimeDataList; // 0x158
	private List<PopMenuData> m_ActiveTimeDataList; // 0x160
	private List<PopMenuData> m_ModePreferDataList; // 0x168
	private List<PopMenuData> m_PrivilegeBadgeDataList; // 0x170
	private List<string> m_SexList; // 0x178
	private List<string> m_DefaultShowList; // 0x180
	private List<string> m_OnLineTimeList; // 0x188
	private List<string> m_ActiveTimeList; // 0x190
	private List<string> m_ModePreferList; // 0x198
	private List<PrivilegeIconConfig> m_PrivilegeBadgeList; // 0x1A0
	private uint m_SelectedSexIndex; // 0x1A8
	private uint m_SelectedDefaultShowIndex; // 0x1AC
	private uint m_SelectedOnLineTimeIndex; // 0x1B0
	private uint m_SelectedActiveTimeIndex; // 0x1B4
	private uint m_SelectedModePreferIndex; // 0x1B8
	private uint m_SelectedPrivilegeBadgeIndex; // 0x1BC
	private bool m_PrivilegeBadgeSelectionDirty; // 0x1C0
	private uint m_CurrentWeaponPowerBrTitleID; // 0x1C4
	private uint m_CurrentWeaponPowerCsTitleID; // 0x1C8
	private uint m_CurrentRankBrTitleID; // 0x1CC
	private uint m_CurrentRankCsTitleID; // 0x1D0
	private uint m_CurrentPeakCsTitleID; // 0x1D4
	private uint m_CurrentClanTitleID; // 0x1D8
	private bool m_IsLeaderBoardTitleDirty; // 0x1DC
	private UIPopMenuSmallControler m_SexPop; // 0x1E0
	private UIPopMenuSmallControler m_DefaultShowPop; // 0x1E8
	private UIPopMenuSmallControler m_OnLineTimePop; // 0x1F0
	private UIPopMenuSmallControler m_ActiveTimePop; // 0x1F8
	private UIPopMenuSmallControler m_ModePreferPop; // 0x200
	private UIPopMenuSmallControler m_PrivilegeBadgePop; // 0x208
	private UIPopWndStandardDrawerTabRemakeController m_UIPrepareInfoTabController; // 0x210
	private readonly float GREY_ALPHA; // 0x218
	private UISelectLanguageController m_UISelectLanguageController; // 0x220
	private UICommonGuideController m_GuideCtrl; // 0x228
	private ulong mytime; // 0x230
	private const uint Claimed_COLOR = 535887750;
	private const uint Lock_COLOR = 285181567;
	private PlayerSocialTagsDataManager m_SocialTagsInstance; // 0x238
	private UILoadingPlayerInfoController m_LoadingPlayerInfoCtrl; // 0x240
	private UITitleShowController m_TitleShowCtrl; // 0x248
	private UIMVPInfoBoardShowController m_MVPInfoBoardCtrl; // 0x250
	private UIMVPIngameSignShowController m_MVPIngameSignCtrl; // 0x258
	private List<UIProfileSettingPregameInfoDataItemController> m_ListPregameInfoDataCtrl; // 0x260
	private List<UIProfileSettingPregameInfoSubDataItemController> m_ListPregameInfoSubDataCtrl; // 0x268
	private UILeaderBoardTitleProfileController m_LeaderBoardTitleProfileCtrl; // 0x270
	private UIProfileHistoryHighestTitleController m_HistoryHighestTitleController; // 0x278
	private UIModelLadderMatch m_ModelLadderMatch; // 0x280
	private UIModelRole m_ModelRole; // 0x288
	private UIModelGroup m_ModelGroup; // 0x290
	private UIModelCustomRoom m_ModelRoom; // 0x298
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0x2A0
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0x2A8

	// Properties
	public uint CurrentWeaponPowerBrTitleID { set; }
	public uint CurrentWeaponPowerCsTitleID { set; }
	public uint CurrentRankBrTitleID { set; }
	public uint CurrentRankCsTitleID { set; }
	public uint CurrentPeakCsTitleID { set; }
	public uint CurrentClanTitleID { set; }
	public bool IsLeaderBoardTitleDirty { get; set; }

	// Methods

	// RVA: 0x3E475F4 Offset: 0x3E475F4 VA: 0x3E475F4
	public void set_CurrentWeaponPowerBrTitleID(uint value) { }

	// RVA: 0x3E4765C Offset: 0x3E4765C VA: 0x3E4765C
	public void set_CurrentWeaponPowerCsTitleID(uint value) { }

	// RVA: 0x3E476C4 Offset: 0x3E476C4 VA: 0x3E476C4
	public void set_CurrentRankBrTitleID(uint value) { }

	// RVA: 0x3E4772C Offset: 0x3E4772C VA: 0x3E4772C
	public void set_CurrentRankCsTitleID(uint value) { }

	// RVA: 0x3E47794 Offset: 0x3E47794 VA: 0x3E47794
	public void set_CurrentPeakCsTitleID(uint value) { }

	// RVA: 0x3E477FC Offset: 0x3E477FC VA: 0x3E477FC
	public void set_CurrentClanTitleID(uint value) { }

	// RVA: 0x3E47864 Offset: 0x3E47864 VA: 0x3E47864
	public bool get_IsLeaderBoardTitleDirty() { }

	// RVA: 0x3E478C4 Offset: 0x3E478C4 VA: 0x3E478C4
	public void set_IsLeaderBoardTitleDirty(bool value) { }

	// RVA: 0x3E4792C Offset: 0x3E4792C VA: 0x3E4792C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E479D8 Offset: 0x3E479D8 VA: 0x3E479D8 Slot: 56
	public override string Rule() { }

	// RVA: 0x3E47A84 Offset: 0x3E47A84 VA: 0x3E47A84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E47E70 Offset: 0x3E47E70 VA: 0x3E47E70
	private void PostOnUIInit() { }

	// RVA: 0x3E4859C Offset: 0x3E4859C VA: 0x3E4859C
	private void SetFrameTitle() { }

	// RVA: 0x3E4868C Offset: 0x3E4868C VA: 0x3E4868C
	private void CreateTab() { }

	// RVA: 0x3E4AD9C Offset: 0x3E4AD9C VA: 0x3E4AD9C
	private void RefreshLoadingPlayerInfo(ELoadingBattleType loadingBattleType, List<uint> listLoadingPregameInfo, BattleStatsInfo statsInfo) { }

	// RVA: 0x3E4AF9C Offset: 0x3E4AF9C VA: 0x3E4AF9C
	private void RefreshTitleKey(int count, int pregameDataTypeListCount) { }

	// RVA: 0x3E490BC Offset: 0x3E490BC VA: 0x3E490BC
	private void PreparePregamePlayerInfo() { }

	// RVA: 0x3E4B188 Offset: 0x3E4B188 VA: 0x3E4B188
	private void CreatePregameInfoPreviewController() { }

	// RVA: 0x3E4B5B8 Offset: 0x3E4B5B8 VA: 0x3E4B5B8
	private void OnCsPrepareInfoClick() { }

	// RVA: 0x3E4C148 Offset: 0x3E4C148 VA: 0x3E4C148
	private void OnCSPeakPrepareInfoClick() { }

	// RVA: 0x3E4C220 Offset: 0x3E4C220 VA: 0x3E4C220
	private void RefreshCSPeakPrepareInfoPanel() { }

	// RVA: 0x3E4CE74 Offset: 0x3E4CE74 VA: 0x3E4CE74
	private void OnBRPrepareInfoClick() { }

	// RVA: 0x3E4CF7C Offset: 0x3E4CF7C VA: 0x3E4CF7C
	private void RefreshBRPrepareInfoPanel() { }

	// RVA: 0x3E4BBE4 Offset: 0x3E4BBE4 VA: 0x3E4BBE4
	private void RefreshPregameInfoDataItems(ELoadingBattleType loadingBattleType, List<uint> listData, BattleStatsInfo statsInfo) { }

	// RVA: 0x3E4C648 Offset: 0x3E4C648 VA: 0x3E4C648
	private void RefreshCSPeakPregameInfoDataItems(Dictionary<uint, List<uint>> pregameDataTypeDict, BattleStatsInfo statsInfo) { }

	// RVA: 0x3E4D954 Offset: 0x3E4D954 VA: 0x3E4D954
	public void InitCloseUI() { }

	// RVA: 0x3E4DAB0 Offset: 0x3E4DAB0 VA: 0x3E4DAB0
	private void OnMyClose() { }

	// RVA: 0x3E49748 Offset: 0x3E49748 VA: 0x3E49748
	private void InitTagString() { }

	// RVA: 0x3E4DBC0 Offset: 0x3E4DBC0 VA: 0x3E4DBC0
	private void InitPrivilegeBadgeChoices() { }

	// RVA: 0x3E496E4 Offset: 0x3E496E4 VA: 0x3E496E4
	private void InitDefaultTagString() { }

	// RVA: 0x3E4A39C Offset: 0x3E4A39C VA: 0x3E4A39C
	private void InitPopMenu() { }

	// RVA: 0x3E4E1A0 Offset: 0x3E4E1A0 VA: 0x3E4E1A0
	private void InitPrivilegeBadgePop() { }

	// RVA: 0x3E4A13C Offset: 0x3E4A13C VA: 0x3E4A13C
	private void InitSelectedState() { }

	// RVA: 0x3E4AD48 Offset: 0x3E4AD48 VA: 0x3E4AD48
	private void TryShowGuide() { }

	// RVA: 0x3E4E780 Offset: 0x3E4E780 VA: 0x3E4E780
	private void OnMainGuideClose() { }

	// RVA: 0x3E48F4C Offset: 0x3E48F4C VA: 0x3E48F4C
	private void SetGoRightPanelShow(UIProfilePlayerPreferenceSettingPopWndController.EToggle eToggle) { }

	// RVA: 0x3E4E7DC Offset: 0x3E4E7DC VA: 0x3E4E7DC
	private void OnClickBasicSetting() { }

	// RVA: 0x3E4E838 Offset: 0x3E4E838 VA: 0x3E4E838
	private void OnClickToggleBtnPregameInfo() { }

	// RVA: 0x3E4ED1C Offset: 0x3E4ED1C VA: 0x3E4ED1C
	private void OnClickToggleLeaderBoardTitle() { }

	// RVA: 0x3E4EE80 Offset: 0x3E4EE80 VA: 0x3E4EE80
	public void OnLederBoardTitleClick() { }

	// RVA: 0x3E4F1C4 Offset: 0x3E4F1C4 VA: 0x3E4F1C4
	public void OnHistoryHighestTitleClick() { }

	// RVA: 0x3E4F45C Offset: 0x3E4F45C VA: 0x3E4F45C
	public void OnTitleShowClick() { }

	// RVA: 0x3E4F654 Offset: 0x3E4F654 VA: 0x3E4F654
	public void OnMVPIngameSignClick() { }

	// RVA: 0x3E4F804 Offset: 0x3E4F804 VA: 0x3E4F804
	public void OnMVPInfoBoardClick() { }

	// RVA: 0x3E4F9B4 Offset: 0x3E4F9B4 VA: 0x3E4F9B4
	private bool CheckCanSend() { }

	// RVA: 0x3E4FBF4 Offset: 0x3E4FBF4 VA: 0x3E4FBF4
	private ESocial.ModePrefer GetPreferBySelect() { }

	// RVA: 0x3E4FC54 Offset: 0x3E4FC54 VA: 0x3E4FC54
	private ESocial.Gender GetGenderBySelect() { }

	// RVA: 0x3E4FCB4 Offset: 0x3E4FCB4 VA: 0x3E4FCB4
	private ESocial.TimeActive GetActiveBySelect() { }

	// RVA: 0x3E4FD14 Offset: 0x3E4FD14 VA: 0x3E4FD14
	private ESocial.TimeOnline GetTimeBySelect() { }

	// RVA: 0x3E4FD74 Offset: 0x3E4FD74 VA: 0x3E4FD74
	private ESocial.RankShow GetShowBySelect() { }

	// RVA: 0x3E4FDD4 Offset: 0x3E4FDD4 VA: 0x3E4FDD4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3E50CC8 Offset: 0x3E50CC8 VA: 0x3E50CC8
	private void CheckAddEquipBadge() { }

	// RVA: 0x3E505E8 Offset: 0x3E505E8 VA: 0x3E505E8
	private bool CheckLoadingPlayerInfoChoiceHasChanged(out List<uint> changedBattleType) { }

	// RVA: 0x3E5125C Offset: 0x3E5125C VA: 0x3E5125C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3E51358 Offset: 0x3E51358 VA: 0x3E51358
	private void OnBtnRenameClick() { }

	// RVA: 0x3E51490 Offset: 0x3E51490 VA: 0x3E51490
	private void OnSelectLanguageClick() { }

	// RVA: 0x3E5169C Offset: 0x3E5169C VA: 0x3E5169C
	private void InitLanguageList() { }

	// RVA: 0x3E51A44 Offset: 0x3E51A44 VA: 0x3E51A44
	private void GenerateSexList() { }

	// RVA: 0x3E51D34 Offset: 0x3E51D34 VA: 0x3E51D34
	private void GenerateDefaultShowList() { }

	// RVA: 0x3E52058 Offset: 0x3E52058 VA: 0x3E52058
	private void GenerateOnLineTimeList() { }

	// RVA: 0x3E52348 Offset: 0x3E52348 VA: 0x3E52348
	private void GenerateActiveTimeList() { }

	// RVA: 0x3E52638 Offset: 0x3E52638 VA: 0x3E52638
	private void GenerateModePreferList() { }

	// RVA: 0x3E52928 Offset: 0x3E52928 VA: 0x3E52928
	private void GenerateBadgeList() { }

	// RVA: 0x3E52D90 Offset: 0x3E52D90 VA: 0x3E52D90
	public void AutoShowBadgeList() { }

	// RVA: 0x3E52E0C Offset: 0x3E52E0C VA: 0x3E52E0C
	private void OnLocLanSelect(object obj) { }

	// RVA: 0x3E52F4C Offset: 0x3E52F4C VA: 0x3E52F4C
	private void OnSexSelect(object obj) { }

	// RVA: 0x3E530B0 Offset: 0x3E530B0 VA: 0x3E530B0
	private void OnDefaultShowSelect(object obj) { }

	// RVA: 0x3E53214 Offset: 0x3E53214 VA: 0x3E53214
	private void OnOnLineTimeSelect(object obj) { }

	// RVA: 0x3E53378 Offset: 0x3E53378 VA: 0x3E53378
	private void OnActiveTimeSelect(object obj) { }

	// RVA: 0x3E534DC Offset: 0x3E534DC VA: 0x3E534DC
	private void OnModePreferSelect(object obj) { }

	// RVA: 0x3E53640 Offset: 0x3E53640 VA: 0x3E53640
	private void OnPrivilegeBadgeSelect(object obj) { }

	// RVA: 0x3E53A78 Offset: 0x3E53A78 VA: 0x3E53A78
	private static bool SamePrivilegeBadge(PrivilegeIconConfig first, PrivilegeIconConfig second) { }

	// RVA: 0x3E50ED8 Offset: 0x3E50ED8 VA: 0x3E50ED8
	private void RefreshPrivilegeBadgeChoices(bool updateView = true) { }

	// RVA: 0x3E53B2C Offset: 0x3E53B2C VA: 0x3E53B2C
	private void UpdateData() { }

	// RVA: 0x3E53E44 Offset: 0x3E53E44 VA: 0x3E53E44
	public void RefreshAccoutId(ulong accid) { }

	// RVA: 0x3E53EB8 Offset: 0x3E53EB8 VA: 0x3E53EB8
	public void RefreshLoadingTitleBG(uint titleId) { }

	// RVA: 0x3E53FAC Offset: 0x3E53FAC VA: 0x3E53FAC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E543A4 Offset: 0x3E543A4 VA: 0x3E543A4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E54520 Offset: 0x3E54520 VA: 0x3E54520
	public void GotoPrepareInfoTab(object expara, bool goSubTab = false) { }

	// RVA: 0x3E54618 Offset: 0x3E54618 VA: 0x3E54618
	public void .ctor() { }

	// RVA: 0x3E548A8 Offset: 0x3E548A8 VA: 0x3E548A8
	public string <>iFixBaseProxy_Rule() { }

	// RVA: 0x3E548F4 Offset: 0x3E548F4 VA: 0x3E548F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E548FC Offset: 0x3E548FC VA: 0x3E548FC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3E54904 Offset: 0x3E54904 VA: 0x3E54904
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EToggle // TypeDefIndex: 23143
{

	// Fields
	public int value__; // 0x0
	public const UIProfilePlayerPreferenceSettingPopWndController.EToggle BasicSetting = 0;
	public const UIProfilePlayerPreferenceSettingPopWndController.EToggle PregameInfo = 1;
	public const UIProfilePlayerPreferenceSettingPopWndController.EToggle LeaderBoardTitle = 2;
	public const UIProfilePlayerPreferenceSettingPopWndController.EToggle TitleShow = 3;
	public const UIProfilePlayerPreferenceSettingPopWndController.EToggle MVPIngameSign = 4;
	public const UIProfilePlayerPreferenceSettingPopWndController.EToggle MVPInfoBoard = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESubToggle // TypeDefIndex: 23144
{

	// Fields
	public int value__; // 0x0
	public const UIProfilePlayerPreferenceSettingPopWndController.ESubToggle TitleShowCurrentWeek = 0;
	public const UIProfilePlayerPreferenceSettingPopWndController.ESubToggle TitleShowHighest = 1;
	public const UIProfilePlayerPreferenceSettingPopWndController.ESubToggle PregameInfoBR = 2;
	public const UIProfilePlayerPreferenceSettingPopWndController.ESubToggle PregameInfoCS = 3;
	public const UIProfilePlayerPreferenceSettingPopWndController.ESubToggle PregameInfoCSPeak = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23145
{

	// Fields
	public static readonly UIProfilePlayerPreferenceSettingPopWndController.<>c <>9; // 0x0
	public static Func<PrivilegeIconConfig, uint> <>9__102_0; // 0x8

	// Methods

	// RVA: 0x3E5490C Offset: 0x3E5490C VA: 0x3E5490C
	private static void .cctor() { }

	// RVA: 0x3E54970 Offset: 0x3E54970 VA: 0x3E54970
	public void .ctor() { }

	// RVA: 0x3E54978 Offset: 0x3E54978 VA: 0x3E54978
	internal uint <InitPrivilegeBadgeChoices>b__102_0(PrivilegeIconConfig item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass146_0 // TypeDefIndex: 23146
{

	// Fields
	public PrivilegeIconConfig selected; // 0x10

	// Methods

	// RVA: 0x3E53A70 Offset: 0x3E53A70 VA: 0x3E53A70
	public void .ctor() { }

	// RVA: 0x3E54994 Offset: 0x3E54994 VA: 0x3E54994
	internal bool <OnPrivilegeBadgeSelect>b__0(PrivilegeIconConfig item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_0 // TypeDefIndex: 23147
{

	// Fields
	public PrivilegeIconConfig draft; // 0x10
	public UIProfilePlayerPreferenceSettingPopWndController <>4__this; // 0x18

	// Methods

	// RVA: 0x3E53B24 Offset: 0x3E53B24 VA: 0x3E53B24
	public void .ctor() { }

	// RVA: 0x3E54A40 Offset: 0x3E54A40 VA: 0x3E54A40
	internal bool <RefreshPrivilegeBadgeChoices>b__0(PrivilegeIconConfig item) { }

	// RVA: 0x3E54AEC Offset: 0x3E54AEC VA: 0x3E54AEC
	internal bool <RefreshPrivilegeBadgeChoices>b__1(PrivilegeIconConfig item) { }
}
