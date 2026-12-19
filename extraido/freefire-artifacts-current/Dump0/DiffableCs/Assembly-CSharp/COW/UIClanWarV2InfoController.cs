// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarV2InfoController : UIBaseController // TypeDefIndex: 20127
{

	// Fields
	private const string FAST_MSG_TEAMLEADER_CHOOSE_CLANWAR_KEY = "T_42_ZZ_CHANGEMODE";
	private const uint COLOR_GRAY = 285178997;
	private const uint COLOR_WHITE = 521483861;
	private const int REWARD_INFO_POS_FIX = -11;
	private const string TITLE_LABEL_BG_COUNTRY = "UI_ClanWars_TitleLabelBg_01";
	private const string TITLE_LABEL_BG_PROVINCE = "UI_ClanWars_TitleLabelBg_02";
	private const string TITLE_LABEL_BG_CITY = "UI_ClanWars_TitleLabelBg_03";
	private const string ON_LIST_ANIM = "UIFX_UIClanWarV2Info_On";
	private const string NOT_ON_LIST_ANIM = "UIFX_UIClanWarV2Info_NotOn";
	private string[] m_DayInWeekStrDict; // 0xB0
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xB8
	private UIModelClanWarV2 m_ModelWar; // 0xC0
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0xC8
	private UIClanWarV2InfoView m_View; // 0xD0
	private UIClanWarV2ProgressController m_ProgressCtrl; // 0xD8
	private UIClanWarV2LeaderBoardMiniController m_LeaderBoardMiniCtrl; // 0xE0
	private ClanWarV2Stage m_Stage; // 0xE8
	private UICountDownController m_CountDownCtrl; // 0xF0
	private UICountDownController m_CountDownSettlingCtrl; // 0xF8
	private UIClanWarV2CdnTipsController m_CdnTipsCtrl; // 0x100
	private UIStandardItemMiniController m_ItemCtrl; // 0x108
	private UIStandardCarouselController m_CarouselController; // 0x110
	private Vector3 m_RewardInfoPosition_Normal; // 0x118
	private Vector3 m_RewardInfoPosition_Fix; // 0x124
	private uint m_NotifyID; // 0x130
	private ELeaderBoardTitleRegionType m_SelectedRegion; // 0x134
	private GameObject m_OnTheList_FX_Country; // 0x138
	private GameObject m_OnTheList_FX_Province; // 0x140
	private GameObject m_OnTheList_FX_City; // 0x148
	private Color m_WhiteColor; // 0x150
	private Color m_GrayColor; // 0x160
	private uint m_OpeningTurnNum; // 0x170
	private List<UILabel> m_OpeningTimeLabelList; // 0x178
	private int m_OpeningTimeBgHeight; // 0x180
	private bool m_EnableClanWar; // 0x184
	private bool m_IsMatchFull; // 0x185
	private const int ITEMWIDTH = 120;
	private const int ITEMHEIGHT = 150;
	private const int GRIDDOTWIDTH = 25;
	private const int GRIDDOTHEIGHT = 6;
	private const int DOTWIDTH = 22;
	private const int DOTHEIGHT = 6;
	private const string LOBBY_BANNER_DOT_ENABLE_SPRITE_NAME = "FF_UI_Lobby_BannerTab01";
	private const string LOBBY_BANNER_DOT_DISABLE_SPRITE_NAME = "FF_UI_Lobby_BannerTab02";

	// Methods

	// RVA: 0x2F4CB70 Offset: 0x2F4CB70 VA: 0x2F4CB70
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F4CC1C Offset: 0x2F4CC1C VA: 0x2F4CC1C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2F4CDB4 Offset: 0x2F4CDB4 VA: 0x2F4CDB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F4D634 Offset: 0x2F4D634 VA: 0x2F4D634
	public void RefreshView() { }

	// RVA: 0x2F4E444 Offset: 0x2F4E444 VA: 0x2F4E444
	private void RefreshRoundStage() { }

	// RVA: 0x2F4D954 Offset: 0x2F4D954 VA: 0x2F4D954
	private void RefreshTrans() { }

	// RVA: 0x2F4DA18 Offset: 0x2F4DA18 VA: 0x2F4DA18
	private void RefreshSeasonPre() { }

	// RVA: 0x2F50168 Offset: 0x2F50168 VA: 0x2F50168
	private void RefreshContentModeString(EClan.GuildWarSeasonType type) { }

	// RVA: 0x2F4FE78 Offset: 0x2F4FE78 VA: 0x2F4FE78
	private string GetOpeningTimeLabel(long startTime, long endTime, string key) { }

	// RVA: 0x2F4F5C4 Offset: 0x2F4F5C4 VA: 0x2F4F5C4
	private void RefreshSettled() { }

	// RVA: 0x2F50430 Offset: 0x2F50430 VA: 0x2F50430
	private string GetTitleLabelBgName() { }

	// RVA: 0x2F4DC04 Offset: 0x2F4DC04 VA: 0x2F4DC04
	private void RefreshWarmUp() { }

	// RVA: 0x2F4DCF0 Offset: 0x2F4DCF0 VA: 0x2F4DCF0
	private void RefreshOpening() { }

	// RVA: 0x2F5096C Offset: 0x2F5096C VA: 0x2F5096C
	public void RefreshCSGameButtonState() { }

	// RVA: 0x2F4E358 Offset: 0x2F4E358 VA: 0x2F4E358
	private void RefreshIntermission() { }

	// RVA: 0x2F50A20 Offset: 0x2F50A20 VA: 0x2F50A20
	private void RefreshIntermissionLabel() { }

	// RVA: 0x2F4E01C Offset: 0x2F4E01C VA: 0x2F4E01C
	private void RefreshSettling() { }

	// RVA: 0x2F50754 Offset: 0x2F50754 VA: 0x2F50754
	private void RefreshProgressCtrl() { }

	// RVA: 0x2F4FC38 Offset: 0x2F4FC38 VA: 0x2F4FC38
	private void RefreshLeaderBoardMini() { }

	// RVA: 0x2F4ED98 Offset: 0x2F4ED98 VA: 0x2F4ED98
	private void RefreshAwardBanner() { }

	// RVA: 0x2F50E74 Offset: 0x2F50E74 VA: 0x2F50E74
	public void RefreshViewBySelectedRegion(uint boardID = 0, ELeaderBoardTitleRegionType type = 0) { }

	// RVA: 0x2F4E8A4 Offset: 0x2F4E8A4 VA: 0x2F4E8A4
	private void RefreshWaitingLabel() { }

	// RVA: 0x2F50F70 Offset: 0x2F50F70 VA: 0x2F50F70
	private void OnCdnTipBtnClick() { }

	// RVA: 0x2F51628 Offset: 0x2F51628 VA: 0x2F51628
	private void OnJoinBtnClick() { }

	// RVA: 0x2F51BE8 Offset: 0x2F51BE8 VA: 0x2F51BE8
	private void SendLobbyClanWarMsg() { }

	// RVA: 0x2F51D94 Offset: 0x2F51D94 VA: 0x2F51D94
	private void OnRewardRuleBtnClick() { }

	// RVA: 0x2F51EC0 Offset: 0x2F51EC0 VA: 0x2F51EC0
	private void OnOpeningTimeRuleBtnClick() { }

	// RVA: 0x2F51944 Offset: 0x2F51944 VA: 0x2F51944
	private void ChooseClanWarMode() { }

	// RVA: 0x2F51FEC Offset: 0x2F51FEC VA: 0x2F51FEC
	private void OnEquipBtnClick() { }

	// RVA: 0x2F5222C Offset: 0x2F5222C VA: 0x2F5222C
	private void OnRewardCDNBtnClick() { }

	// RVA: 0x2F52344 Offset: 0x2F52344 VA: 0x2F52344
	public void OpenMatchResultWnd() { }

	// RVA: 0x2F50548 Offset: 0x2F50548 VA: 0x2F50548
	private void ShowSettleFX() { }

	// RVA: 0x2F526E4 Offset: 0x2F526E4 VA: 0x2F526E4
	private void LoadResource(ref GameObject go, ResourceID res, Transform parent) { }

	// RVA: 0x2F4CCA4 Offset: 0x2F4CCA4 VA: 0x2F4CCA4
	private void UnloadResource(ref GameObject go) { }

	// RVA: 0x2F52904 Offset: 0x2F52904 VA: 0x2F52904
	public void .ctor() { }

	// RVA: 0x2F52B64 Offset: 0x2F52B64 VA: 0x2F52B64
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2F52B6C Offset: 0x2F52B6C VA: 0x2F52B6C
	public void <>iFixBaseProxy_OnUIInit() { }
}
