// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelNIP26SYS : UIBaseModel, IBigEventModel, IUIModelDataChangeObserver // TypeDefIndex: 15218
{

	// Fields
	private UINIP26SYSStarPickSimulator.StarPickMeteor m_StarPickBestCache; // 0x20
	private bool m_StarPickHistoryIsNew; // 0x28
	public const int CDNTypeWarmupTitle = 64001;
	public const int CDNTypeWarmupBigPrize = 64002;
	public const int CDNTypeMainTitle = 64003;
	public const int CDNTypeMissionTitle = 64004;
	public const int CDNIconLogo = 64005;
	public const int CDNTypeGameplayTitle = 64006;
	public const int CDNTypePeakDayBigPrize = 64007;
	public const int CDNTypeStarResultTitle = 64008;
	public const string CHECK_DAY_LABEL = "T_54_ZP_NINTH_SYS_PEAKDAY_DAY";
	public const uint GMAEMODE_BR = 1;
	public const uint GMAEMODE_CS = 15;
	public const uint GMAEMODE_LW = 43;
	public const int NORMAL_PROGRESS_COUNT = 5;
	public const int NORMAL_PROGRESS_SUB_COUNT = 1;
	public const int NORMAL_PROGRESS_VALUE = 1;
	public const int MAX_PROGRESS_COUNT = 5;
	public const uint PropID_NIP26SYSRed = 2;
	public const uint PropID_NIP26SYSSetting = 4;
	public const uint PropID_NIP26SYSInfo = 16;
	public const uint PropID_NIP26SYSToken = 32;
	public const uint PropID_NIP26SYSProgress = 64;
	public const uint PropID_NIP26SYSProgressAward = 128;
	public const uint PropID_NIP26SYSPortrait = 256;
	public const float PROGRESS_ANIMATION_INTERVAL = 0.5;
	public const uint STAR_PICK_GUIDE_FLAG = 2;
	public const int SHARE_RANK_SCORE_S = 80;
	public const int SHARE_RANK_SCORE_SS = 200;
	public const int SHARE_RANK_SCORE_SSS = 400;
	public const int STAR_PICK_WHITE_FIXED = 10;
	public const int STAR_PICK_GOLD_FIXED = 50;
	public const int STAR_PICK_RED_MULTIPLIER_ADD_PER_HIT = 100;
	public const int STAR_PICK_LIGHTHOUSE_FIXED = 10;
	public const int LUCKY_SURPASS_PARAM_DEFAULT = 2000;
	public const uint RED_SPEED_BOOST_DURATION_DEFAULT = 800;
	public const uint RED_SPEED_BOOST_PERCENT_DEFAULT = 150;
	public const int STAR_BOARD_WIDTH = 1322;
	public const int STAR_BOARD_HEIGHT = 800;
	public const float STAR_BOARD_TOP_BOUNCE_EXTENT = 80;
	public const int STAR_ITEM_SIZE = 20;
	public const int STAR_BOARD_STAR_COUNT_DEFAULT = 100;
	public const int STAR_BOARD_STAR_COUNT_MIN = 1;
	public const int STAR_BOARD_STAR_COUNT_MAX = 100;
	public const int STAR_BOARD_SPAWN_INSET = 28;
	public const int STAR_BOARD_MIN_STAR_GAP = 4;
	public const int STAR_BOARD_PREVIEW_THICKNESS = 4;
	public const float STAR_BOARD_METEOR_SPEED = 1000;
	public const float STAR_BOARD_METEOR_RADIUS = 7;
	public const float STAR_BOARD_METEOR_ART_FORWARD_DEG = -90;
	public const float STAR_BOARD_RESTITUTION = 1.05;
	public const float STAR_BOARD_WHITE_RESTITUTION = 0.8;
	public const float STAR_BOARD_GOLD_RESTITUTION = 0.9;
	public const float STAR_BOARD_RED_RESTITUTION = 1.1;
	public const float STAR_BOARD_GRAVITY = 800;
	public const float STAR_BOARD_BOUNCE_ANGLE = 10;
	public const float STAR_BOARD_BOUNCE_NORMAL_BIAS = 0.15;
	public const float STAR_BOARD_BOUNCE_RANDOM = 10;
	public const float STAR_BOARD_BOUNCE_TANGENT_KEEP = 0.95;
	public const float STAR_BOARD_BOUNCE_MIN_OUT_DOT = 0.15;
	public const float STAR_BOARD_TOP_ESCAPE_NORMAL_Y = 0.97;
	public const float STAR_BOARD_TOP_ESCAPE_MIN_SPEED_X = 140;
	public const float STAR_BOARD_GUIDE_SNAP_JITTER = 0.8;
	public const int STAR_BOARD_SWEEP_MAX_ITER = 4;
	public const float STAR_BOARD_SAME_STAR_HIT_COOLDOWN = 0.2;
	public const int STAR_BOARD_GUARANTEE_HITS = 4;
	public const float STAR_BOARD_GUARANTEE_NUDGE = 10;
	public const float STAR_BOARD_MAX_TIME = 120;
	public const int STAR_PICK_PER_MAX_SCORE = 2000;
	public const int STAR_BOARD_MAX_COLLISION_COUNT = 20;
	public const float STAR_BOARD_MIN_SPEED = 40;
	public const uint STAR_BOARD_SUMMON_CD_MS = 500;
	public const int STAR_BOARD_MAX_METEOR_COUNT = 10;
	public const float STAR_BOARD_PREDICT_MAX_TIME = 20;
	public const float STAR_BOARD_FIXED_DT = 0.0166667;
	public const float STAR_BOARD_PLAYBACK_SPEED = 1;
	public const int STAR_BOARD_PLAYBACK_MAX_STEPS = 48;
	public const float STAR_BOARD_HIT_EFFECT_TIME = 0.8;
	public const float STAR_BOARD_BOTTOM_FX_OFFSET_Y = 0;
	public const float STAR_BOARD_CITY_LIGHT_DURATION = 2;
	public const float STAR_BOARD_CITY_LIGHT_INTERVAL = 2;
	public const float STAR_BOARD_SCORE_FLY_ARC_RATIO = 0.4;
	public const float STAR_BOARD_SCORE_BOOM_DURATION = 1;
	public const int STAR_SHOT_ICON_MAX = 5;
	public const float STAR_SHOT_SLIDE_TIME = 0.2;
	public const int STAR_PICK_SUMMON_COUNT_MAX = 99;
	public const int STAR_PICK_RED_BUFF_PERCENT = 100;
	public const int STAR_PICK_SCORE_RULE_AUTO_SHOW_COUNT = 3;
	public const float STAR_PICK_SCORE_RULE_AUTO_HIDE_TIME = 3;
	public const float STAR_PICK_GUIDE_IDLE_TIME = 3;
	public const float STAR_PICK_HUD_SWITCH_TIME = 0.7;
	public const float STAR_PICK_PROGRESS_FLY_LEAD = 1;
	public const float STAR_PICK_EXIT_AFTER_SCORE_FLY = 0.3;
	public const float STAR_PICK_EXIT_BGM_TRANSITION_TIME = 2.8;
	public const float STAR_BOARD_AUTO_LAUNCH_START_DELAY = 0.1;
	public const float STAR_BOARD_AUTO_LAUNCH_INTERVAL = 0.35;
	public const float STAR_BOARD_AUTO_PLAYBACK_SPEED = 2;
	public const float STAR_BOARD_SOUND_MIN_INTERVAL = 0.08;
	public const int STAR_BOARD_SOUND_MAX_CONCURRENT = 12;
	public const int STAR_BOARD_SOUND_RESERVED_COUNT = 2;
	public const float STAR_BOARD_AUTO_AIM_HALF_WIDTH_RATIO = 0.35;
	public const float STAR_BOARD_AUTO_AIM_Y_RATIO = -0.15;
	public const int STAR_BOARD_FLIGHT_TRAIL_MAX_POINTS = 40;
	public const float STAR_BOARD_FLIGHT_TRAIL_MIN_DIST = 4;
	public const string STAR_BOARD_METEOR_ITEM_NAME = "UINIP26SYSMeteorItem";
	public const string STAR_BOARD_PREVIEW_ITEM_NAME = "UINIP26SYSPreviewItem";
	public const int STARPICK_NORMAL_POSE_ID = 1;
	public const int STARPICK_LUCKY_POSE_ID = 1;
	public const int STARPICK_MULTIPLIER_PERCENT_SCALE = 100;
	public const int PORTRAIT_TEX_WIDTH = 644;
	public const int PORTRAIT_TEX_HEIGHT = 1024;
	public const string PORTRAIT_MODEL_LAYER = "Layer_LobbyAvatar_3";
	public const float PORTRAIT_CAMERA_SHOT_WAIT_TIMEOUT = 10;
	public const float MAIN_FIRSTIN_VIDEO_TIMEOUT_PADDING = 1;
	public const float MAIN_FIRSTIN_VIDEO_STANDARD_RATIO = 1.777;
	public const string GUIDEBUTTON_SPRITENAME = "NIP26_SYS_Wnd_Btn_01";
	public const string NORMALBUTTON_SPRITENAME = "NIP26_SYS_Wnd_Btn_02";
	public const string REWARD_PERVIEW_DESC = "T_53_WYH_ECLIPSE_AWARD_TIPS";
	public const string CYCLE_REWARD_PERVIEW_DESC = "T_53_WYH_ECLIPSE_CYCLEAWARD_TIPS";
	public const string NIP26SYS_BRDROPNUM = "T_46_LXW_GLOOWORLDSYS_BRDROPNUM";
	public const string NIP26SYS_CSDROPNUM = "T_46_LXW_GLOOWORLDSYS_CSDROPNUM";
	public const string NIP26SYS_LWDROPNUM = "T_46_LXW_GLOOWORLDSYS_LWDROPNUM";
	public const string MISSION_TOKEN_REMAIN_LOC = "T_56_LXW_NIP26_SYS_MISSION_TOKEN";
	public const string MISSION_TOKEN_REMAIN_LOC_1 = "T_56_LXW_NIP26_SYS_ENTRANCE_MISSION_TOKEN";
	public const string RULE_HELP_TITLE = "T_56_LXW_NIP26_SYS_HELP_TITLE";
	public const string RULE_HELP_DESC = "T_56_LXW_NIP26_SYS_HELP_DESC";
	public const string ACTIVITY_ALREADY_RECEIVED = "BR_FFWS_ACTIVITY_ALREADY_RECEIVED";
	public const string ACTIVITY_END_TIPS = "T_23_HYL_LCDP_END";
	public const string MISSION_TASK_NOT_YET = "T_23_HYL_LCDP_TASKNOTYET";
	public const string EVENTBANNER_END = "T_23_Q_EVENTBANNER_END";
	public const string PEAKDAY_DORDER = "T_52_WYH_BE_PEAKDAY_DORDER";
	public const string PEAKDAY_TORDER = "T_52_WYH_BE_PEAKDAY_TORDER";
	public const string PEAKDAY_RULE = "T_52_ZP_TREA25_SYS_PEAKDAY_RULE";
	public const string PEAKDAY_OVER = "T_38_TT_TRENDAGENTB_PEAKDAY_OVER";
	public const string PEAKDAY_LOGIN_DAYS = "T_56_LXW_NIP26_SYS_PEAKDAY_LOGINDAYS";
	public const string SIGNIN_EXPIRED = "T_12_A_CLAN_SIGNIN_EXPIRED";
	public const string MAIN_FIRSTIN_ANIM = "UIFX_NIP26_SYS_UINIP26SYSMain_First_In";
	public const string MAIN_IN_ANIM = "UIFX_NIP26_SYS_UINIP26SYSMain_Normal_In";
	public const string MAIN_DAILY_FIRSTIN_ANIM = "UIFX_NIP26_SYS_UINIP26SYSMain_First_In";
	public const string MAIN_OUT_ANIM = "UIFX_NIP26_SYS_UINIP26SYSMain_Out";
	public const string UIFX_NIP26_SYS_Jiesuan_In = "UIFX_NIP26_SYS_UINIP26SYSMain_jiesuan_in";
	public const string UIFX_NIP26_SYS_Jiesuan_Out = "UIFX_NIP26_SYS_UINIP26SYSMain_jiesuan_out";
	public const string UIFX_NIP26_SYS_Jiesuan_Out02 = "UIFX_NIP26_SYS_UINIP26SYSMain_jiesuan_Out02";
	public const string SCORE_RULE_PANEL_IN_ANIM = "UIFX_NIP26_SYS_UINIP26SYSMain_ScoreRulePanel_In";
	public const string SCORE_RULE_PANEL_OUT_ANIM = "UIFX_NIP26_SYS_UINIP26SYSMain_ScoreRulePanel_Out";
	public const string STAR_GUIDE_ANIM = "UIFX_NIP26_SYS_UINIP26SYSMain_StarContainer_Guide";
	public const string SHOT_CONTENT_TIPS_IN_ANIM = "UIFX_NIP26_SYS_UINIP26SYSMain_Tips_In";
	public const string SHOT_CONTENT_TIPS_OUT_ANIM = "UIFX_NIP26_SYS_UINIP26SYSMain_Tips_Out";
	public const string MISSION_IN_ANIM = "UIFX_NIP26_SYS_UINIP26SYSMissionPopupWnd_01";
	public const string TOKEN_CONSUME_ENOUGH_FORMAT = "{0}/{1}";
	public const string TOKEN_CONSUME_BTN_FORMAT1 = "T_56_LXW_NIP26_SYS_MAIN_SUMMON";
	public const string TOKEN_FIRST_FREE_BTN_LABEL = "T_56_LXW_NIP26_SYS_MAIN_FIRST_FREE";
	public const string TOKEN_FIRST_FREE_TIPS_LABEL = "T_54_ZP_NINTH_SYS_MAINTOKENFREE";
	public const string STARPICK_EXIT_TITLE = "T_56_LXW_NIP26_SYS_GAME_EXIT_TITLE";
	public const string STARPICK_EXIT_SETTLE_INFO = "T_56_LXW_NIP26_SYS_GAME_EXIT01";
	public const string STARPICK_EXIT_SETTLE_CONFIRM = "TXT_MESSAGEBOX_CONFIRM";
	public const string STARPICK_EXIT_LEAVE_INFO = "T_56_LXW_NIP26_SYS_GAME_EXIT02";
	public const string STARPICK_EXIT_LEAVE_CONFIRM = "T_54_ZP_NINTH_SYS_LEAVE";
	public const string STARPICK_SCORE_FORMAT = "T_56_LXW_NIP26_SYS_RESULT_SCORE";
	public const string STARPICK_ROUND_INDEX_FORMAT = "T_42_ZZ_GUILDWAR_ROUNDINFO";
	public const string STARPICK_HIT_COUNT_FORMAT = "T_56_LXW_NIP26_SYS_GAME_MULTI";
	public const string STARPICK_RESULT_HIT_COUNT_FORMAT = "T_56_LXW_NIP26_SYS_RESULT_HITS";
	public const string STARPICK_MAIN_REMAINING_POINTS = "T_56_ZP_WL26_SYS_MAIN_REMAINING_POINTS";
	public const string STARPICK_HIT_COUNT_FORMAT_PERCENT = "T_49_ZP_PONY_SYS_EXPLORE_PROGRESS";
	public const string STARPICK_SCORE_PLUS_FORMAT = "T_56_LXW_NIP26_SYS_GAME_SCORE";
	public const string STARPICK_LUCKY_SURPASS = "T_56_LXW_NIP26_SYS_RESULT_SURPASS";
	public const string COMPLEMENT_TITLE = "T_56_LXW_NIP26_SYS_COMPLEMENT_TITLE";
	public const string COMPLEMENT_HELP = "T_56_LXW_NIP26_SYS_COMPLEMENT_HELP";
	public const string COMPLEMENT_TIPS = "T_56_LXW_NIP26_SYS_COMPLEMENT_TIPS";
	public const string COMPLEMENT_LIMIT = "T_56_LXW_NIP26_SYS_COMPLEMENT_LIMIT";
	private static readonly int[] s_PortraitPoseIds; // 0x0
	private readonly Dictionary<int, Texture2D> m_PortraitTextures; // 0x30
	private readonly Dictionary<int, string> m_PortraitStateValues; // 0x38
	private uint m_PortraitCaptureVersion; // 0x40
	private bool m_PortraitCapturing; // 0x44
	private UIModelNIP26SYS.IProgress[] m_ProgressData; // 0x48
	private uint[] m_ClaimedProgress; // 0x50
	[CompilerGenerated]
	private uint <CurrentProgress>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <CurrentProgressIndex>k__BackingField; // 0x5C
	[CompilerGenerated]
	private uint <NormalMaxProgress>k__BackingField; // 0x60
	private UIModelNIP26SYS.StarStageDefinition[] m_StarStages; // 0x68
	private static UIModelNIP26SYS.StarKindDesc[] s_StarKinds; // 0x8
	private static int s_LighthouseScore; // 0x10
	private static int s_ShareRankS; // 0x14
	private static int s_ShareRankSS; // 0x18
	private static int s_ShareRankSSS; // 0x1C
	private static int s_LuckySurpassParam; // 0x20
	private static float s_EdgeRestitution; // 0x24
	private static uint s_RedSpeedBoostDuration; // 0x28
	private static uint s_RedSpeedBoostPercent; // 0x2C
	private static int s_PerMaxScore; // 0x30
	private static uint s_MaxShowTime; // 0x34
	private static int s_MaxCollisionCount; // 0x38
	private static float s_MinSpeed; // 0x3C
	private static uint s_SummonCdMs; // 0x40
	private static int s_MaxMeteorCount; // 0x44
	private bool m_RedDotFetched; // 0x70
	private uint m_SettingFetched; // 0x74
	private bool m_InfoFetched; // 0x78
	private bool m_ProgressRedDot; // 0x79
	[CompilerGenerated]
	private uint <TokenId>k__BackingField; // 0x7C
	[CompilerGenerated]
	private uint <TokenConsume>k__BackingField; // 0x80
	[CompilerGenerated]
	private uint <FreeCount>k__BackingField; // 0x84
	private CSGetNIP26SysInfoRes m_CacheInfoRes; // 0x88
	private bool m_IsConsuming; // 0x90
	private bool m_IsLimited; // 0x91
	private bool m_StarPickRunning; // 0x92

	// Properties
	public UINIP26SYSStarPickSimulator.StarPickMeteor StarPickBestCache { get; }
	public bool HasStarPickBestCache { get; }
	public int StarPickBestRank { get; }
	public bool HasUnseenStarPickBestRecord { get; }
	public uint[] ClaimedProgress { get; }
	public uint CurrentProgress { get; set; }
	public int CurrentProgressIndex { get; set; }
	public uint NormalMaxProgress { get; set; }
	public bool HaveData { get; }
	public uint TokenId { get; set; }
	public uint TokenConsume { get; set; }
	public uint FreeCount { get; set; }
	public bool IsStarPickRunning { get; }

	// Methods

	// RVA: 0x18CEBD4 Offset: 0x18CEBD4 VA: 0x18CEBD4 Slot: 15
	public UIABigEventLobbyEnterWndControler GetBigEventLobbyEnterWnd() { }

	// RVA: 0x18CEC2C Offset: 0x18CEC2C VA: 0x18CEC2C Slot: 16
	public UIBigEventLobbyIconWndController GetBigEventLobbyIconWnd() { }

	// RVA: 0x18CED98 Offset: 0x18CED98 VA: 0x18CED98
	public bool IsLobbyEntranceTipsNeedShow(uint useType) { }

	// RVA: 0x18CEDF4 Offset: 0x18CEDF4 VA: 0x18CEDF4 Slot: 19
	public bool OptionalResNeedDownload() { }

	// RVA: 0x18CEEFC Offset: 0x18CEEFC VA: 0x18CEEFC Slot: 22
	public bool CanGotoWhenBigEventClosed() { }

	// RVA: 0x18CEF54 Offset: 0x18CEF54 VA: 0x18CEF54 Slot: 23
	public bool CanIngoreDownloadRes(UIModelBigEvent.EBigEventEntranceID entranceId) { }

	// RVA: 0x18CEFB8 Offset: 0x18CEFB8 VA: 0x18CEFB8 Slot: 21
	public void GotoBigEvent(string from, UIModelBigEvent.EBigEventEntranceID entranceId, ELimitedEvent.EventState activityState, string param, ulong subType3, object extra) { }

	// RVA: 0x18CF3E4 Offset: 0x18CF3E4 VA: 0x18CF3E4 Slot: 17
	public Type GetLobbyEntranceType() { }

	// RVA: 0x18CF4A4 Offset: 0x18CF4A4 VA: 0x18CF4A4 Slot: 14
	public void OnProcessEventOpenInfo() { }

	// RVA: 0x18CF4F8 Offset: 0x18CF4F8 VA: 0x18CF4F8
	public bool CheckProcessGiftIcon() { }

	// RVA: 0x18CF604 Offset: 0x18CF604 VA: 0x18CF604
	public bool CheckProcessRedPointTip() { }

	// RVA: 0x18CF660 Offset: 0x18CF660 VA: 0x18CF660
	public bool MissionRedDot(EActivity.SubType subType) { }

	// RVA: 0x18CF7EC Offset: 0x18CF7EC VA: 0x18CF7EC Slot: 24
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x18CF9F4 Offset: 0x18CF9F4 VA: 0x18CF9F4 Slot: 25
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x18CF8B0 Offset: 0x18CF8B0 VA: 0x18CF8B0
	private void OnBigEventTokenChangedCallback() { }

	// RVA: 0x18D01BC Offset: 0x18D01BC VA: 0x18D01BC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x18D0214 Offset: 0x18D0214 VA: 0x18D0214 Slot: 13
	public override void ClearCache() { }

	// RVA: 0x18D081C Offset: 0x18D081C VA: 0x18D081C Slot: 10
	public override void SceneChange(object[] data) { }

	// RVA: 0x18D0890 Offset: 0x18D0890 VA: 0x18D0890 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x18D0A18 Offset: 0x18D0A18 VA: 0x18D0A18
	public void RegsitNotification(UIModelBigEvent uimodelBigEvent) { }

	// RVA: 0x18D0968 Offset: 0x18D0968 VA: 0x18D0968
	private void UnregsitNotification() { }

	// RVA: 0x18D0A90 Offset: 0x18D0A90 VA: 0x18D0A90
	public bool IsNeedMainFirstInAnim() { }

	// RVA: 0x18D0D38 Offset: 0x18D0D38 VA: 0x18D0D38
	public void SaveMainFirstInAnim() { }

	// RVA: 0x18D0FE0 Offset: 0x18D0FE0 VA: 0x18D0FE0
	public bool IsNeedMainDailyFirstInAnim() { }

	// RVA: 0x18D1284 Offset: 0x18D1284 VA: 0x18D1284
	public void SaveMainDailyFirstInAnim() { }

	// RVA: 0x18D1524 Offset: 0x18D1524 VA: 0x18D1524 Slot: 18
	public bool IgnoreCheckOptionalDownload() { }

	// RVA: 0x18D157C Offset: 0x18D157C VA: 0x18D157C Slot: 20
	public bool CheckOpenedActivityView() { }

	// RVA: 0x18CBD7C Offset: 0x18CBD7C VA: 0x18CBD7C
	public bool CheckBigEventInProgress(bool showTips = true) { }

	// RVA: 0x18D15DC Offset: 0x18D15DC VA: 0x18D15DC
	private bool LoginOnSpecialTimeConditionCalculate(EActivity.PreConditionType condition_type, uint condition_value, ulong value) { }

	// RVA: 0x18D1694 Offset: 0x18D1694 VA: 0x18D1694
	public bool IsInLoginOnSpecialTime(ClientActivityDesc activityDesc) { }

	// RVA: 0x18D1854 Offset: 0x18D1854 VA: 0x18D1854
	public EActivity.State GetActivityState(ClientActivityDesc activityDesc) { }

	// RVA: 0x18D195C Offset: 0x18D195C VA: 0x18D195C
	public uint GetRemainObtainableMissionTokenCount() { }

	// RVA: 0x18D19DC Offset: 0x18D19DC VA: 0x18D19DC
	public void GetMissionTokenProgress(out uint totalCount, out uint finishedCount) { }

	// RVA: 0x18D1E74 Offset: 0x18D1E74 VA: 0x18D1E74
	private static void AppendModeTokenProgress(UIModelBigEvent modelBigEvent, uint tokenId, uint gameMode, ref uint totalCount, ref uint finishedCount) { }

	// RVA: 0x18CB460 Offset: 0x18CB460 VA: 0x18CB460
	public UINIP26SYSStarPickSimulator.StarPickMeteor get_StarPickBestCache() { }

	// RVA: 0x18CB400 Offset: 0x18CB400 VA: 0x18CB400
	public bool get_HasStarPickBestCache() { }

	// RVA: 0x18CB4B8 Offset: 0x18CB4B8 VA: 0x18CB4B8
	public int get_StarPickBestRank() { }

	// RVA: 0x18D1F40 Offset: 0x18D1F40 VA: 0x18D1F40
	public bool get_HasUnseenStarPickBestRecord() { }

	// RVA: 0x18D1FBC Offset: 0x18D1FBC VA: 0x18D1FBC
	public void RecordLocalStarPickBest(UINIP26SYSStarPickSimulator.StarPickRound round) { }

	// RVA: 0x18D2310 Offset: 0x18D2310 VA: 0x18D2310
	private static UINIP26SYSStarPickSimulator.StarPickMeteor PickLocalBestMeteor(UINIP26SYSStarPickSimulator.StarPickRound round) { }

	// RVA: 0x18D24E0 Offset: 0x18D24E0 VA: 0x18D24E0
	public void ApplyStarPickHistoryRecord(UIModelNIP26SYS.StarPickHistoryRecord record) { }

	// RVA: 0x18D2864 Offset: 0x18D2864 VA: 0x18D2864
	private static NIP26SysMaxScoreInfo BuildStarPickMaxScoreInfo(UINIP26SYSStarPickSimulator.StarPickRound round) { }

	// RVA: 0x18D2AAC Offset: 0x18D2AAC VA: 0x18D2AAC
	private void ApplyServerStarPickBest(NIP26SysMaxScoreInfo info) { }

	// RVA: 0x18D2D14 Offset: 0x18D2D14 VA: 0x18D2D14
	private static bool IsSameStarPickBest(UINIP26SYSStarPickSimulator.StarPickMeteor cache, NIP26SysMaxScoreInfo info) { }

	// RVA: 0x18D2F44 Offset: 0x18D2F44 VA: 0x18D2F44
	public void AckStarPickBestRecordPrompt() { }

	// RVA: 0x18D2428 Offset: 0x18D2428 VA: 0x18D2428
	public void ClearStarPickNewRecordPrompt() { }

	// RVA: 0x18D2804 Offset: 0x18D2804 VA: 0x18D2804
	private static int ToHistoryInt(uint value) { }

	// RVA: 0x18D2488 Offset: 0x18D2488 VA: 0x18D2488
	private static uint ToHistoryUint(int value) { }

	// RVA: 0x18D2FBC Offset: 0x18D2FBC VA: 0x18D2FBC
	public void SetTextLabel(UILabel label, string text) { }

	// RVA: 0x18CCC84 Offset: 0x18CCC84 VA: 0x18CCC84
	public bool LoadImageFromUrl(UINetworkTexture uINetworkTexture, int cdnId, Action onSuccuss) { }

	// RVA: 0x18CD0FC Offset: 0x18CD0FC VA: 0x18CD0FC
	public Texture2D GetPortraitTexture(int poseId) { }

	[IDTag(1)]
	// RVA: 0x18D30AC Offset: 0x18D30AC VA: 0x18D30AC
	public void TryAutoPortraitCapture() { }

	[IDTag(0)]
	// RVA: 0x18CCE60 Offset: 0x18CCE60 VA: 0x18CCE60
	public void TryAutoPortraitCapture(int preferredPoseId) { }

	// RVA: 0x18D05E4 Offset: 0x18D05E4 VA: 0x18D05E4
	public void ClearPortraitCache() { }

	// RVA: 0x18D3110 Offset: 0x18D3110 VA: 0x18D3110
	private int ResolvePendingPortraitPose(int preferredPoseId, uint avatarId, List<uint> cloths) { }

	// RVA: 0x18D35C0 Offset: 0x18D35C0 VA: 0x18D35C0
	private void OnPortraitCaptured(uint captureVersion, ulong captureAccountId, int poseId, uint avatarId, List<uint> cloths, Texture2D texture) { }

	// RVA: 0x18D3428 Offset: 0x18D3428 VA: 0x18D3428
	private bool IsPortraitCaptured(int poseId, uint avatarId, List<uint> cloths) { }

	// RVA: 0x18D3AB0 Offset: 0x18D3AB0 VA: 0x18D3AB0
	private static string BuildPortraitStateValue(uint avatarId, List<uint> cloths) { }

	// RVA: 0x18D32B4 Offset: 0x18D32B4 VA: 0x18D32B4
	private bool CheckClothsDownloading(List<uint> cloths) { }

	// RVA: 0x18D3930 Offset: 0x18D3930 VA: 0x18D3930
	private void SetPortraitTexture(int poseId, Texture2D texture) { }

	// RVA: 0x18D3C60 Offset: 0x18D3C60 VA: 0x18D3C60
	public uint[] get_ClaimedProgress() { }

	[CompilerGenerated]
	// RVA: 0x18D3CB8 Offset: 0x18D3CB8 VA: 0x18D3CB8
	public uint get_CurrentProgress() { }

	[CompilerGenerated]
	// RVA: 0x18D3CC0 Offset: 0x18D3CC0 VA: 0x18D3CC0
	private void set_CurrentProgress(uint value) { }

	[CompilerGenerated]
	// RVA: 0x18D3CC8 Offset: 0x18D3CC8 VA: 0x18D3CC8
	public int get_CurrentProgressIndex() { }

	[CompilerGenerated]
	// RVA: 0x18D3CD0 Offset: 0x18D3CD0 VA: 0x18D3CD0
	private void set_CurrentProgressIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x18D3CD8 Offset: 0x18D3CD8 VA: 0x18D3CD8
	public uint get_NormalMaxProgress() { }

	[CompilerGenerated]
	// RVA: 0x18D3CE0 Offset: 0x18D3CE0 VA: 0x18D3CE0
	private void set_NormalMaxProgress(uint value) { }

	// RVA: 0x18D3CE8 Offset: 0x18D3CE8 VA: 0x18D3CE8
	public void CreateProgressData(List<BigEventProgressAwardDesc> progress_awards, BigEventProgressCycleAwardDesc cycle_award) { }

	// RVA: 0x18D0350 Offset: 0x18D0350 VA: 0x18D0350
	public void ClearProgressData() { }

	// RVA: 0x18D42FC Offset: 0x18D42FC VA: 0x18D42FC
	private void ProcessInfoProgressData(uint current_progress, uint[] claimed_progress) { }

	// RVA: 0x18D43DC Offset: 0x18D43DC VA: 0x18D43DC
	private void UpdateProgressData(uint current_progress) { }

	// RVA: 0x18D444C Offset: 0x18D444C VA: 0x18D444C
	private void UpdateProgressAwardData(uint[] claimed_progress) { }

	// RVA: 0x18CFA78 Offset: 0x18CFA78 VA: 0x18CFA78
	private void UpdateCurrentProgressData(uint current_progress) { }

	// RVA: 0x18CFFB4 Offset: 0x18CFFB4 VA: 0x18CFFB4
	private void UpdateCheckStatusData(uint defaultPropID = 0) { }

	// RVA: 0x18D44C0 Offset: 0x18D44C0 VA: 0x18D44C0
	private bool IsProgressCheckPoint(int progressIndex) { }

	// RVA: 0x18D4520 Offset: 0x18D4520 VA: 0x18D4520
	private bool IsClaimableProgress(UIModelNIP26SYS.IProgress progressData) { }

	// RVA: 0x18D4624 Offset: 0x18D4624 VA: 0x18D4624
	private void UpdateRedDotAndNotify(bool hasClaimableProgress, uint defaultPropID = 0) { }

	// RVA: 0x18D46F8 Offset: 0x18D46F8 VA: 0x18D46F8
	public UIModelNIP26SYS.IProgress GetProgress(int index) { }

	// RVA: 0x18D4780 Offset: 0x18D4780 VA: 0x18D4780
	public bool IsMaxProgress() { }

	// RVA: 0x18D47E0 Offset: 0x18D47E0 VA: 0x18D47E0
	public bool IsMaxProgressValue() { }

	// RVA: 0x18D4858 Offset: 0x18D4858 VA: 0x18D4858
	public bool CheckProgressUnLock(int index) { }

	// RVA: 0x18D490C Offset: 0x18D490C VA: 0x18D490C
	public int GetProgressUnLockIndex() { }

	// RVA: 0x18D4970 Offset: 0x18D4970 VA: 0x18D4970
	public void RequestNIP26SYSSetting(bool showLoading = true) { }

	// RVA: 0x18D4BCC Offset: 0x18D4BCC VA: 0x18D4BCC
	public void RequestNIP26SYSInfo(bool isForce = false, bool showLoading = true) { }

	// RVA: 0x18D4E28 Offset: 0x18D4E28 VA: 0x18D4E28
	private static bool IsMainSettingValid(CSGetNIP26SysSettingRes res) { }

	// RVA: 0x18D557C Offset: 0x18D557C VA: 0x18D557C
	private void NotifyMainDataLoadFailed(string reason) { }

	// RVA: 0x18D55D8 Offset: 0x18D55D8 VA: 0x18D55D8
	public void RequestRedDotInfo() { }

	// RVA: 0x18D5818 Offset: 0x18D5818 VA: 0x18D5818
	public void RequestConsume(uint consume_num, uint score, UINIP26SYSStarPickSimulator.StarPickRound round, Action onSuccess) { }

	// RVA: 0x18D5AA8 Offset: 0x18D5AA8 VA: 0x18D5AA8
	public void RequestClaimProgressReward(uint progress_id) { }

	// RVA: 0x18D5C90 Offset: 0x18D5C90 VA: 0x18D5C90
	private void ApplySettingResponse(CSGetNIP26SysSettingRes settingRes) { }

	// RVA: 0x18D6314 Offset: 0x18D6314 VA: 0x18D6314
	private void ApplyInfoResponse(CSGetNIP26SysInfoRes infoRes) { }

	// RVA: 0x18D626C Offset: 0x18D626C VA: 0x18D626C
	private void ProcessInfoData(CSGetNIP26SysInfoRes infoRes) { }

	// RVA: 0x18CF5A0 Offset: 0x18CF5A0 VA: 0x18CF5A0
	public bool HasSignInRedDot() { }

	// RVA: 0x18D645C Offset: 0x18D645C VA: 0x18D645C
	public bool ShouldAutoPopupSignInToday() { }

	// RVA: 0x18D6718 Offset: 0x18D6718 VA: 0x18D6718
	public void MarkSignInPopupShownToday() { }

	// RVA: 0x18D67DC Offset: 0x18D67DC VA: 0x18D67DC
	public bool RequestPeakDayAllClaim() { }

	// RVA: 0x18D63AC Offset: 0x18D63AC VA: 0x18D63AC
	private UIModelBigEvent.EPeakDayState GetPeakDayClaimState() { }

	// RVA: 0x18D6568 Offset: 0x18D6568 VA: 0x18D6568
	private string GetSignInPopupPrefKey() { }

	// RVA: 0x18D6BD4 Offset: 0x18D6BD4 VA: 0x18D6BD4
	public UIModelNIP26SYS.StarStageDefinition[] GetStarStages() { }

	// RVA: 0x18D6C84 Offset: 0x18D6C84 VA: 0x18D6C84
	public int GetStarStageIndex(int progressNode) { }

	// RVA: 0x18D6140 Offset: 0x18D6140 VA: 0x18D6140
	public bool ApplyOfficialStarSetting(List<NIP26SysStarDesc> stars) { }

	// RVA: 0x18D4FD8 Offset: 0x18D4FD8 VA: 0x18D4FD8
	private static bool TryMapStarSetting(IList<NIP26SysStarDesc> stars, out UIModelNIP26SYS.StarStageDefinition[] stages) { }

	// RVA: 0x18D6D38 Offset: 0x18D6D38 VA: 0x18D6D38
	private static bool TryParseStarContent(string content, out UIModelNIP26SYS.StarLayoutPoint[] points) { }

	// RVA: 0x18C7348 Offset: 0x18C7348 VA: 0x18C7348
	public static UIModelNIP26SYS.StarKindDesc GetStarKind(UINIP26SYSStarBoardSim.EStarKind kind) { }

	// RVA: 0x18CDC10 Offset: 0x18CDC10 VA: 0x18CDC10
	public static UIModelNIP26SYS.StarKindDesc GetStarKindByHit(UINIP26SYSStarPickSimulator.EHitKind hitKind) { }

	// RVA: 0x18D0500 Offset: 0x18D0500 VA: 0x18D0500
	public static void ResetStarKinds() { }

	// RVA: 0x18CDE04 Offset: 0x18CDE04 VA: 0x18CDE04
	public static int GetLighthouseScore() { }

	// RVA: 0x18C72B4 Offset: 0x18C72B4 VA: 0x18C72B4
	public static float GetEdgeRestitution() { }

	// RVA: 0x18C74D4 Offset: 0x18C74D4 VA: 0x18C74D4
	public static float GetRedSpeedBoostPercent() { }

	// RVA: 0x18C75AC Offset: 0x18C75AC VA: 0x18C75AC
	public static uint GetRedSpeedBoostDuration() { }

	// RVA: 0x18CE05C Offset: 0x18CE05C VA: 0x18CE05C
	public static int GetPerMaxScore() { }

	// RVA: 0x18D72D4 Offset: 0x18D72D4 VA: 0x18D72D4
	public static float GetMaxShowTime() { }

	// RVA: 0x18D73B0 Offset: 0x18D73B0 VA: 0x18D73B0
	public static int GetMaxCollisionCount() { }

	// RVA: 0x18D7444 Offset: 0x18D7444 VA: 0x18D7444
	public static float GetMinSpeed() { }

	// RVA: 0x18D74D8 Offset: 0x18D74D8 VA: 0x18D74D8
	public static uint GetSummonCdMs() { }

	// RVA: 0x18D756C Offset: 0x18D756C VA: 0x18D756C
	public static int GetMaxMeteorCount() { }

	// RVA: 0x18D5DB8 Offset: 0x18D5DB8 VA: 0x18D5DB8
	public bool TryApplyPlaySetting(NIP26SysSettingDesc setting) { }

	// RVA: 0x18D7600 Offset: 0x18D7600 VA: 0x18D7600
	private static void ApplyStarScore(UIModelNIP26SYS.StarKindDesc[] kinds, UINIP26SYSStarBoardSim.EStarKind kind, uint fixedScore, uint restitutionPercent, uint multiplierAddPercent) { }

	// RVA: 0x18D7270 Offset: 0x18D7270 VA: 0x18D7270
	private static float PercentToUnit(uint percent) { }

	// RVA: 0x18C9E1C Offset: 0x18C9E1C VA: 0x18C9E1C
	public static string LocOrNumber(string locKey, int value, string fallbackFormat) { }

	// RVA: 0x18CE7DC Offset: 0x18CE7DC VA: 0x18CE7DC
	public static int ResolveShareRankGrade(int highestStarScore) { }

	// RVA: 0x18CC67C Offset: 0x18CC67C VA: 0x18CC67C
	public static double ResolveLuckySurpassPercent(int highestStarScore) { }

	// RVA: 0x18D7A1C Offset: 0x18D7A1C VA: 0x18D7A1C
	private static string GetStarPickScoreRulePlayCountKey() { }

	// RVA: 0x18D7C7C Offset: 0x18D7C7C VA: 0x18D7C7C
	private int GetStarPickScoreRulePlayCount() { }

	// RVA: 0x18D7D70 Offset: 0x18D7D70 VA: 0x18D7D70
	public bool ShouldAutoShowStarPickScoreRule() { }

	// RVA: 0x18D7DD4 Offset: 0x18D7DD4 VA: 0x18D7DD4
	public void IncreaseStarPickScoreRulePlayCount() { }

	// RVA: 0x18D6F24 Offset: 0x18D6F24 VA: 0x18D6F24
	private static void EnsureStarKinds() { }

	// RVA: 0x18D77B0 Offset: 0x18D77B0 VA: 0x18D77B0
	private static bool IsStarKindSettingValid(UIModelNIP26SYS.StarKindDesc[] kinds) { }

	// RVA: 0x18D7014 Offset: 0x18D7014 VA: 0x18D7014
	private static UIModelNIP26SYS.StarKindDesc[] CreateDefaultStarKinds() { }

	// RVA: 0x18D7EF8 Offset: 0x18D7EF8 VA: 0x18D7EF8
	public bool get_HaveData() { }

	[CompilerGenerated]
	// RVA: 0x18D7F74 Offset: 0x18D7F74 VA: 0x18D7F74
	public uint get_TokenId() { }

	[CompilerGenerated]
	// RVA: 0x18D7F7C Offset: 0x18D7F7C VA: 0x18D7F7C
	private void set_TokenId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x18D7F84 Offset: 0x18D7F84 VA: 0x18D7F84
	public uint get_TokenConsume() { }

	[CompilerGenerated]
	// RVA: 0x18D7F8C Offset: 0x18D7F8C VA: 0x18D7F8C
	private void set_TokenConsume(uint value) { }

	[CompilerGenerated]
	// RVA: 0x18D7F94 Offset: 0x18D7F94 VA: 0x18D7F94
	public uint get_FreeCount() { }

	[CompilerGenerated]
	// RVA: 0x18D7F9C Offset: 0x18D7F9C VA: 0x18D7F9C
	private void set_FreeCount(uint value) { }

	// RVA: 0x18D04A4 Offset: 0x18D04A4 VA: 0x18D04A4
	public void ClearNIP26SYSDataCache() { }

	// RVA: 0x18D7FA4 Offset: 0x18D7FA4 VA: 0x18D7FA4
	public uint GetCurrentTokenCount() { }

	// RVA: 0x18D8054 Offset: 0x18D8054 VA: 0x18D8054
	public uint GetTokenConsume() { }

	// RVA: 0x18D80AC Offset: 0x18D80AC VA: 0x18D80AC
	public bool HasFreeStarPick() { }

	// RVA: 0x18D810C Offset: 0x18D810C VA: 0x18D810C
	public bool CanStartStarPick() { }

	// RVA: 0x18D8170 Offset: 0x18D8170 VA: 0x18D8170
	public uint GetStarPickSummonCount() { }

	// RVA: 0x18D827C Offset: 0x18D827C VA: 0x18D827C
	public bool IsTokenConsuming() { }

	// RVA: 0x18D82D4 Offset: 0x18D82D4 VA: 0x18D82D4
	public void SetTokenConsuming(bool isConsuming, bool isLimited) { }

	// RVA: 0x18D834C Offset: 0x18D834C VA: 0x18D834C
	public bool IsTokenLimited() { }

	// RVA: 0x18D83A4 Offset: 0x18D83A4 VA: 0x18D83A4
	public void ResetTokenConsumingState() { }

	// RVA: 0x18D8400 Offset: 0x18D8400 VA: 0x18D8400
	public bool get_IsStarPickRunning() { }

	// RVA: 0x18D8458 Offset: 0x18D8458 VA: 0x18D8458
	public void SetStarPickRunning(bool running) { }

	// RVA: 0x18D84C0 Offset: 0x18D84C0 VA: 0x18D84C0
	public uint GetStarPickConsumeNum(int usedSummons) { }

	// RVA: 0x18D854C Offset: 0x18D854C VA: 0x18D854C
	private int GetNIP26SYSGuideValue() { }

	// RVA: 0x18D87F4 Offset: 0x18D87F4 VA: 0x18D87F4
	public bool IsNIP26SYSGuideValue(uint status) { }

	// RVA: 0x18D8860 Offset: 0x18D8860 VA: 0x18D8860
	public void SetNIP26SYSGuideValue(uint status) { }

	// RVA: 0x18D8B2C Offset: 0x18D8B2C VA: 0x18D8B2C
	public void .ctor() { }

	// RVA: 0x18D8C0C Offset: 0x18D8C0C VA: 0x18D8C0C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x18D8CF0 Offset: 0x18D8CF0 VA: 0x18D8CF0
	private void <RequestNIP26SYSSetting>b__279_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x18D8ED0 Offset: 0x18D8ED0 VA: 0x18D8ED0
	private void <RequestNIP26SYSInfo>b__280_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x18D9068 Offset: 0x18D9068 VA: 0x18D9068
	private void <RequestRedDotInfo>b__283_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x18D9150 Offset: 0x18D9150 VA: 0x18D9150
	private void <RequestClaimProgressReward>b__285_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x18D79A4 Offset: 0x18D79A4 VA: 0x18D79A4
	internal static double <ResolveLuckySurpassPercent>g__Clamp01|337_0(double value) { }

	// RVA: 0x18D92D8 Offset: 0x18D92D8 VA: 0x18D92D8
	public void <>iFixBaseProxy_ClearCache() { }

	// RVA: 0x18D92E0 Offset: 0x18D92E0 VA: 0x18D92E0
	public void <>iFixBaseProxy_SceneChange(object[] P0) { }

	// RVA: 0x18D92E8 Offset: 0x18D92E8 VA: 0x18D92E8
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StarPickHistoryRecord // TypeDefIndex: 15201
{

	// Fields
	public uint Index; // 0x10
	public uint WhiteHitCount; // 0x14
	public uint GoldHitCount; // 0x18
	public uint RedHitCount; // 0x1C
	public uint RedMultiplier; // 0x20
	public uint TotalScore; // 0x24
	public bool IsNew; // 0x28

	// Methods

	// RVA: 0x18D2480 Offset: 0x18D2480 VA: 0x18D2480
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ProgressStatus // TypeDefIndex: 15202
{

	// Fields
	public int value__; // 0x0
	public const UIModelNIP26SYS.ProgressStatus Lock = 0;
	public const UIModelNIP26SYS.ProgressStatus Explore = 1;
	public const UIModelNIP26SYS.ProgressStatus Claimable = 2;
	public const UIModelNIP26SYS.ProgressStatus Claimed = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IProgress // TypeDefIndex: 15203
{

	// Properties
	public abstract uint id { get; }
	public abstract UIModelNIP26SYS.ProgressStatus status { get; }
	public abstract uint progress { get; }
	public abstract uint MinProgress { get; }
	public abstract uint MaxProgress { get; }
	public abstract List<AwardDesc> awards { get; }

	// Methods

	//  Slot: 0
	public abstract uint get_id();

	//  Slot: 1
	public abstract UIModelNIP26SYS.ProgressStatus get_status();

	//  Slot: 2
	public abstract uint get_progress();

	//  Slot: 3
	public abstract uint get_MinProgress();

	//  Slot: 4
	public abstract uint get_MaxProgress();

	//  Slot: 5
	public abstract List<AwardDesc> get_awards();

	//  Slot: 6
	public abstract int UpdateStatus(uint val);

	//  Slot: 7
	public abstract int UpdateStatus(uint[] claimed_progress);

	//  Slot: 8
	public abstract void Clear();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ProgressData : UIModelNIP26SYS.IProgress // TypeDefIndex: 15204
{

	// Fields
	protected uint mId; // 0x10
	protected UIModelNIP26SYS.ProgressStatus mStatus; // 0x14
	[CompilerGenerated]
	private uint <progress>k__BackingField; // 0x18
	protected uint mMinProgress; // 0x1C
	protected uint mMaxProgress; // 0x20
	[CompilerGenerated]
	private List<AwardDesc> <awards>k__BackingField; // 0x28

	// Properties
	public virtual uint id { get; }
	public virtual UIModelNIP26SYS.ProgressStatus status { get; }
	public uint progress { get; set; }
	public virtual uint MinProgress { get; }
	public virtual uint MaxProgress { get; }
	public List<AwardDesc> awards { get; set; }

	// Methods

	// RVA: 0x18D92F0 Offset: 0x18D92F0 VA: 0x18D92F0 Slot: 13
	public virtual uint get_id() { }

	// RVA: 0x18D9348 Offset: 0x18D9348 VA: 0x18D9348 Slot: 14
	public virtual UIModelNIP26SYS.ProgressStatus get_status() { }

	[CompilerGenerated]
	// RVA: 0x18D93A0 Offset: 0x18D93A0 VA: 0x18D93A0 Slot: 6
	public uint get_progress() { }

	[CompilerGenerated]
	// RVA: 0x18D93A8 Offset: 0x18D93A8 VA: 0x18D93A8
	private void set_progress(uint value) { }

	// RVA: 0x18D93B0 Offset: 0x18D93B0 VA: 0x18D93B0 Slot: 15
	public virtual uint get_MinProgress() { }

	// RVA: 0x18D9408 Offset: 0x18D9408 VA: 0x18D9408 Slot: 16
	public virtual uint get_MaxProgress() { }

	[CompilerGenerated]
	// RVA: 0x18D9460 Offset: 0x18D9460 VA: 0x18D9460
	protected void set_awards(List<AwardDesc> value) { }

	[CompilerGenerated]
	// RVA: 0x18D9468 Offset: 0x18D9468 VA: 0x18D9468 Slot: 9
	public List<AwardDesc> get_awards() { }

	// RVA: 0x18D9470 Offset: 0x18D9470 VA: 0x18D9470
	public void .ctor(uint beforeProgress, uint currentProgress, List<AwardDesc> awards) { }

	[IDTag(0)]
	// RVA: 0x18D94C4 Offset: 0x18D94C4 VA: 0x18D94C4 Slot: 17
	public virtual int UpdateStatus(uint progress) { }

	[IDTag(1)]
	// RVA: 0x18D9520 Offset: 0x18D9520 VA: 0x18D9520 Slot: 18
	public virtual int UpdateStatus(uint[] claimed_progress) { }

	// RVA: 0x18D957C Offset: 0x18D957C VA: 0x18D957C Slot: 19
	public virtual void Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NormalProgressData : UIModelNIP26SYS.ProgressData // TypeDefIndex: 15205
{

	// Fields
	[CompilerGenerated]
	private uint <normalCdn>k__BackingField; // 0x30
	[CompilerGenerated]
	private uint <claimedCdn>k__BackingField; // 0x34

	// Properties
	public uint normalCdn { get; set; }
	public uint claimedCdn { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x18D95D0 Offset: 0x18D95D0 VA: 0x18D95D0
	public uint get_normalCdn() { }

	[CompilerGenerated]
	// RVA: 0x18D95D8 Offset: 0x18D95D8 VA: 0x18D95D8
	private void set_normalCdn(uint value) { }

	[CompilerGenerated]
	// RVA: 0x18D95E0 Offset: 0x18D95E0 VA: 0x18D95E0
	public uint get_claimedCdn() { }

	[CompilerGenerated]
	// RVA: 0x18D95E8 Offset: 0x18D95E8 VA: 0x18D95E8
	private void set_claimedCdn(uint value) { }

	// RVA: 0x18D4230 Offset: 0x18D4230 VA: 0x18D4230
	public void .ctor(uint beforeProgress, uint currentProgress, List<AwardDesc> awards, uint normalCdn, uint claimedCdn) { }

	[IDTag(0)]
	// RVA: 0x18D95F0 Offset: 0x18D95F0 VA: 0x18D95F0 Slot: 17
	public override int UpdateStatus(uint val) { }

	[IDTag(1)]
	// RVA: 0x18D96E4 Offset: 0x18D96E4 VA: 0x18D96E4 Slot: 18
	public override int UpdateStatus(uint[] claimed_progress) { }

	// RVA: 0x18D978C Offset: 0x18D978C VA: 0x18D978C Slot: 19
	public override void Clear() { }

	// RVA: 0x18D97E4 Offset: 0x18D97E4 VA: 0x18D97E4
	public int <>iFixBaseProxy_UpdateStatus(uint P0) { }

	// RVA: 0x18D9840 Offset: 0x18D9840 VA: 0x18D9840
	public int <>iFixBaseProxy_UpdateStatus(uint[] P0) { }

	// RVA: 0x18D989C Offset: 0x18D989C VA: 0x18D989C
	public void <>iFixBaseProxy_Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CycleProgressData : UIModelNIP26SYS.ProgressData // TypeDefIndex: 15206
{

	// Fields
	private uint mMaxCount; // 0x30
	private uint mClaimedCount; // 0x34
	private uint mClaimableCount; // 0x38

	// Properties
	public override uint id { get; }
	public uint claimableCount { get; }
	public override uint MaxProgress { get; }
	public override UIModelNIP26SYS.ProgressStatus status { get; }

	// Methods

	// RVA: 0x18D98F0 Offset: 0x18D98F0 VA: 0x18D98F0 Slot: 13
	public override uint get_id() { }

	// RVA: 0x18D996C Offset: 0x18D996C VA: 0x18D996C
	public uint get_claimableCount() { }

	// RVA: 0x18D99E4 Offset: 0x18D99E4 VA: 0x18D99E4 Slot: 16
	public override uint get_MaxProgress() { }

	// RVA: 0x18D9A58 Offset: 0x18D9A58 VA: 0x18D9A58 Slot: 14
	public override UIModelNIP26SYS.ProgressStatus get_status() { }

	// RVA: 0x18D4298 Offset: 0x18D4298 VA: 0x18D4298
	public void .ctor(uint beforeProgress, uint currentProgress, List<AwardDesc> awards, uint max_count) { }

	[IDTag(0)]
	// RVA: 0x18D9B18 Offset: 0x18D9B18 VA: 0x18D9B18 Slot: 17
	public override int UpdateStatus(uint val) { }

	// RVA: 0x18D9C20 Offset: 0x18D9C20 VA: 0x18D9C20
	public uint GetProgress(uint val) { }

	// RVA: 0x18D9D04 Offset: 0x18D9D04 VA: 0x18D9D04
	public uint GetClaimableCount(uint val) { }

	[IDTag(1)]
	// RVA: 0x18D9DE8 Offset: 0x18D9DE8 VA: 0x18D9DE8 Slot: 18
	public override int UpdateStatus(uint[] claimed_progress) { }

	// RVA: 0x18D9F64 Offset: 0x18D9F64 VA: 0x18D9F64 Slot: 19
	public override void Clear() { }

	// RVA: 0x18D9FE8 Offset: 0x18D9FE8 VA: 0x18D9FE8
	public uint <>iFixBaseProxy_get_id() { }

	// RVA: 0x18DA040 Offset: 0x18DA040 VA: 0x18DA040
	public uint <>iFixBaseProxy_get_MaxProgress() { }

	// RVA: 0x18DA098 Offset: 0x18DA098 VA: 0x18DA098
	public UIModelNIP26SYS.ProgressStatus <>iFixBaseProxy_get_status() { }

	// RVA: 0x18DA0F0 Offset: 0x18DA0F0 VA: 0x18DA0F0
	public int <>iFixBaseProxy_UpdateStatus(uint P0) { }

	// RVA: 0x18DA14C Offset: 0x18DA14C VA: 0x18DA14C
	public int <>iFixBaseProxy_UpdateStatus(uint[] P0) { }

	// RVA: 0x18DA1A8 Offset: 0x18DA1A8 VA: 0x18DA1A8
	public void <>iFixBaseProxy_Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class ProgressRewardBoxGo // TypeDefIndex: 15207
{

	// Fields
	protected GameObject gameObject; // 0x10
	protected UIModelNIP26SYS.IProgress m_ProgressData; // 0x18
	protected UIModelNIP26SYS.ProgressStatus m_Status; // 0x20
	protected UIModelNIP26SYS m_UIModelNIP26SYS; // 0x28
	protected UILabel m_ProgressLabel; // 0x30
	protected UIButton m_BoxBtn; // 0x38
	protected GameObject m_NormalBoxGo; // 0x40
	protected GameObject m_OpenBoxGo; // 0x48
	protected GameObject m_ClaimableGo; // 0x50
	protected GameObject m_NormalBoxAnimationGo; // 0x58
	protected UIModelNIP26SYS.INIP26SYSMain m_MainCtrl; // 0x60
	protected int m_Index; // 0x68

	// Methods

	// RVA: 0x18DA1FC Offset: 0x18DA1FC VA: 0x18DA1FC
	public void .ctor(UIBigEventPorgressRewardBoxView view, UIModelNIP26SYS.INIP26SYSMain ctrl) { }

	// RVA: 0x18DA380 Offset: 0x18DA380 VA: 0x18DA380 Slot: 4
	public virtual void Destroy() { }

	// RVA: 0x18DA3D4 Offset: 0x18DA3D4 VA: 0x18DA3D4 Slot: 5
	public virtual bool Init(int index, UIModelNIP26SYS.IProgress data) { }

	//  Slot: 6
	public abstract void Refersh();

	// RVA: 0x18DA588 Offset: 0x18DA588 VA: 0x18DA588 Slot: 7
	protected virtual void RefershView() { }

	// RVA: 0x18DA904 Offset: 0x18DA904 VA: 0x18DA904
	protected void OnClickBoxBtn() { }

	//  Slot: 8
	protected abstract void RewardPreview();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NormalRewardBoxGo : UIModelNIP26SYS.ProgressRewardBoxGo // TypeDefIndex: 15209
{

	// Fields
	private GameObject m_NormalBoxIcon; // 0x70
	private UINetworkTexture m_NormalBoxTexture; // 0x78
	private GameObject m_OpenlBoxIcon; // 0x80
	private UINetworkTexture m_OpenlBoxTexture; // 0x88

	// Methods

	// RVA: 0x18DAB7C Offset: 0x18DAB7C VA: 0x18DAB7C
	public void .ctor(UIBigEventNormalProgressRewardBoxView view, UIModelNIP26SYS.INIP26SYSMain ctrl) { }

	// RVA: 0x18DABE4 Offset: 0x18DABE4 VA: 0x18DABE4 Slot: 5
	public override bool Init(int index, UIModelNIP26SYS.IProgress data) { }

	// RVA: 0x18DB074 Offset: 0x18DB074 VA: 0x18DB074 Slot: 6
	public override void Refersh() { }

	// RVA: 0x18DB338 Offset: 0x18DB338 VA: 0x18DB338 Slot: 8
	protected override void RewardPreview() { }

	[CompilerGenerated]
	// RVA: 0x18DBCBC Offset: 0x18DBCBC VA: 0x18DBCBC
	private void <Init>b__5_0() { }

	// RVA: 0x18DBCCC Offset: 0x18DBCCC VA: 0x18DBCCC
	public bool <>iFixBaseProxy_Init(int P0, UIModelNIP26SYS.IProgress P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15208
{

	// Fields
	public static readonly UIModelNIP26SYS.NormalRewardBoxGo.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__7_0; // 0x8

	// Methods

	// RVA: 0x18DBCD0 Offset: 0x18DBCD0 VA: 0x18DBCD0
	private static void .cctor() { }

	// RVA: 0x18DBD34 Offset: 0x18DBD34 VA: 0x18DBD34
	public void .ctor() { }

	// RVA: 0x18DBD3C Offset: 0x18DBD3C VA: 0x18DBD3C
	internal BaseItemInfo <RewardPreview>b__7_0(AwardDesc temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CycleRewardBoxGo : UIModelNIP26SYS.ProgressRewardBoxGo // TypeDefIndex: 15211
{

	// Fields
	private UILabel m_CycleBoxRedCountLabel; // 0x70
	private GameObject m_ClaimableUIFX; // 0x78

	// Methods

	// RVA: 0x18DBDC4 Offset: 0x18DBDC4 VA: 0x18DBDC4
	public void .ctor(UIBigEventCycleProgressRewardBoxView view, GameObject claimableUIFX, UIModelNIP26SYS.INIP26SYSMain ctrl) { }

	// RVA: 0x18DBE2C Offset: 0x18DBE2C VA: 0x18DBE2C Slot: 5
	public override bool Init(int index, UIModelNIP26SYS.IProgress data) { }

	// RVA: 0x18DC0C8 Offset: 0x18DC0C8 VA: 0x18DC0C8 Slot: 7
	protected override void RefershView() { }

	// RVA: 0x18DC1AC Offset: 0x18DC1AC VA: 0x18DC1AC Slot: 6
	public override void Refersh() { }

	// RVA: 0x18DC450 Offset: 0x18DC450 VA: 0x18DC450 Slot: 8
	protected override void RewardPreview() { }

	// RVA: 0x18DD0D0 Offset: 0x18DD0D0 VA: 0x18DD0D0
	public bool <>iFixBaseProxy_Init(int P0, UIModelNIP26SYS.IProgress P1) { }

	// RVA: 0x18DD0D4 Offset: 0x18DD0D4 VA: 0x18DD0D4
	public void <>iFixBaseProxy_RefershView() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15210
{

	// Fields
	public static readonly UIModelNIP26SYS.CycleRewardBoxGo.<>c <>9; // 0x0
	public static Converter<TreasureBoxShowData, BaseItemInfo> <>9__6_0; // 0x8
	public static Converter<AwardDesc, BaseItemInfo> <>9__6_1; // 0x10

	// Methods

	// RVA: 0x18DD0D8 Offset: 0x18DD0D8 VA: 0x18DD0D8
	private static void .cctor() { }

	// RVA: 0x18DD13C Offset: 0x18DD13C VA: 0x18DD13C
	public void .ctor() { }

	// RVA: 0x18DD144 Offset: 0x18DD144 VA: 0x18DD144
	internal BaseItemInfo <RewardPreview>b__6_0(TreasureBoxShowData temp) { }

	// RVA: 0x18DD1CC Offset: 0x18DD1CC VA: 0x18DD1CC
	internal BaseItemInfo <RewardPreview>b__6_1(AwardDesc temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StarStageDefinition // TypeDefIndex: 15212
{

	// Fields
	public int progressNode; // 0x10
	public Vector3 boardPosition; // 0x14
	public int width; // 0x20
	public int height; // 0x24
	public UIModelNIP26SYS.StarLayoutPoint[] stars; // 0x28

	// Methods

	// RVA: 0x18D6F10 Offset: 0x18D6F10 VA: 0x18D6F10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StarLayoutPoint // TypeDefIndex: 15213
{

	// Fields
	public float x; // 0x10
	public float y; // 0x14
	public int k; // 0x18

	// Methods

	// RVA: 0x18DD254 Offset: 0x18DD254 VA: 0x18DD254
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StarKindDesc // TypeDefIndex: 15214
{

	// Fields
	public UINIP26SYSStarBoardSim.EStarKind Kind; // 0x10
	public UINIP26SYSStarPickSimulator.EHitKind HitKind; // 0x14
	public ResourceID ResourceID; // 0x18
	public int FixedScore; // 0x1C
	public int MultiplierAddPerHit; // 0x20
	public float Restitution; // 0x24

	// Methods

	// RVA: 0x18CDD78 Offset: 0x18CDD78 VA: 0x18CDD78
	public int ComputeMultiplier(int hitCount) { }

	// RVA: 0x18D7EF0 Offset: 0x18D7EF0 VA: 0x18D7EF0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface INIP26SYSMain // TypeDefIndex: 15215
{

	// Properties
	public abstract bool IsVaild { get; }

	// Methods

	//  Slot: 0
	public abstract bool get_IsVaild();

	//  Slot: 1
	public abstract void PlayShowSkipPromptAnim(bool isShow = true);

	//  Slot: 2
	public abstract void RefershProgressInfoView();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass232_0 // TypeDefIndex: 15216
{

	// Fields
	public UIModelNIP26SYS <>4__this; // 0x10
	public uint captureVersion; // 0x18
	public ulong captureAccountId; // 0x20
	public int poseId; // 0x28
	public uint avatarId; // 0x2C
	public List<uint> cloths; // 0x30

	// Methods

	// RVA: 0x18D3108 Offset: 0x18D3108 VA: 0x18D3108
	public void .ctor() { }

	// RVA: 0x18DD25C Offset: 0x18DD25C VA: 0x18DD25C
	internal void <TryAutoPortraitCapture>b__0(Texture2D texture) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass284_0 // TypeDefIndex: 15217
{

	// Fields
	public UIModelNIP26SYS <>4__this; // 0x10
	public Action onSuccess; // 0x18

	// Methods

	// RVA: 0x18D5AA0 Offset: 0x18D5AA0 VA: 0x18D5AA0
	public void .ctor() { }

	// RVA: 0x18DD28C Offset: 0x18DD28C VA: 0x18DD28C
	internal void <RequestConsume>b__0(HttpErrorCode errorCode, object res) { }
}
