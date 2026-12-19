// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelWL26SYS : UIBaseModel, IBigEventModel // TypeDefIndex: 15639
{

	// Fields
	public const uint PropID_Setting = 2;
	public const uint PropID_Info = 4;
	public const uint PropID_Red = 8;
	public const uint PropID_Progress = 16;
	public const uint PropID_ProgressReward = 32;
	public const uint PropID_Board = 64;
	public const uint PropID_GoldenDice = 128;
	public const uint PropID_EmptyGrid = 256;
	public const uint PropID_FriendInfo = 512;
	public const uint PropID_SendGoldenDiceSuccess = 1024;
	private readonly WaitingResponseHandler m_WaitingResponse; // 0x20
	private bool m_SettingFetched; // 0x28
	private bool m_InfoFetched; // 0x29
	private bool m_MainRequestHttpError; // 0x2A
	private bool m_RedDotFetched; // 0x2B
	public const ELimitedEvent.EventID EVENT_ID = 65;
	public const EActivity.SubType ACTIVITY_SUB_TYPE = 1098;
	public const int CDNTypeMainTitle = 65001;
	public const int CDNTypeMissionTitle = 65002;
	public const int CDNIconLogo = 65003;
	public const int CDNTypeGameplayTitle = 65004;
	public const int CDNTypePeakDayBigPrize = 65005;
	public const int CDNTypePeakDayBigPrize4Item = 65006;
	public const int CDNTypePeakDayIcon = 65007;
	public const int CDNTypeLogoBeforeNewYear = 65008;
	public const int CDNTypeLogoAfterNewYear = 65009;
	public const int CDNTypeShareTitle = 65010;
	public const string MAIN_FIRSTIN_ANIM = "UIFX_WL26_SYS_Main_FirstIn";
	public const string MAIN_DAILY_FIRSTIN_ANIM = "UIFX_WL26_SYS_Main_DailyFirstIn";
	public const string MAIN_IN_ANIM = "UIFX_WL26_SYS_Main_In";
	public const string MAIN_OUT_ANIM = "UIFX_WL26_SYS_Main_Out";
	public const string GUIDEBUTTON_SPRITENAME = "FF_UI_WL26_SYS_Btn_smallConfirm";
	public const string NORMALBUTTON_SPRITENAME = "FF_UI_WL26_SYS_Btn_smallOK";
	public const string RULE_HELP_DESC = "T_56_ZP_WL26_SYS_HELP_DESC";
	public const string MISSION_TOKEN_REMAIN_LOC = "T_56_ZP_WL26_SYS_MISSION_TOKEN";
	public const string PEAK_DAY_TITLE_LABEL = "T_56_ZP_WL26_SYS_PEAKDAY_TITLE";
	public const string PEAK_DAY_DESC_LABEL = "T_56_ZP_WL26_SYS_PEAKDAY_DESC";
	public const string PEAK_DAY_CHECK_DAY_LABEL = "T_56_ZP_WL26_SYS_PEAKDAY_DAY";
	public const string MAIN_PROGRESS_VAL_LABEL = "T_56_ZP_WL26_SYS_MAIN_PROGRESS_NUM";
	public const string ROLL_DICE_POINTS_LABEL = "T_56_ZP_WL26_SYS_MAIN_POINTS";
	public const string ROLL_DICE_MULTIPLE_LABEL = "T_56_ZP_WL26_SYS_MAIN_MULTIPLE_POINTS";
	public const string ROLL_DICE_ROUND_LABEL = "T_56_ZP_WL26_SYS_MAIN_ROUND";
	public const string ROLL_DICE_REMAINING_LABEL = "T_56_ZP_WL26_SYS_MAIN_REMAINING_POINTS";
	public const string ADD_PROGRESS_VAL_LABEL = "T_56_ZP_WL26_SYS_MAIN_CIRCLE";
	[CompilerGenerated]
	private uint <TokenId>k__BackingField; // 0x2C
	[CompilerGenerated]
	private uint <TokenConsume>k__BackingField; // 0x30
	[CompilerGenerated]
	private uint <GoldenDicePerLap>k__BackingField; // 0x34
	[CompilerGenerated]
	private long <NewYearTimestamp>k__BackingField; // 0x38
	private uint m_AllInLimitNum; // 0x40
	public List<WL26SysBoardDesc> m_BoardDescList; // 0x48
	public List<WL26SysEventDesc> m_EventDescList; // 0x50
	private CSGetWL26SysInfoRes m_CachedInfoResponse; // 0x58
	private bool m_TcpNtfHttp; // 0x60
	private List<List<WL26SysGoldenDiceNtf.WL26SysBoardDice>> m_CachedBoardDiceTcpNtfList; // 0x68
	[CompilerGenerated]
	private bool <GoldenDiceRedDot>k__BackingField; // 0x70
	[CompilerGenerated]
	private bool <FreeRollRedDot>k__BackingField; // 0x71
	[CompilerGenerated]
	private uint <CurrentBoardId>k__BackingField; // 0x74
	private uint[] m_ClaimedRewardBoardIds; // 0x78
	private List<WL26SysBoardDice> m_BoardDiceList; // 0x80
	private List<WL26SysReceivedDice> m_ReceivedDiceList; // 0x88
	private List<WL26SysGiftRecord> m_GiftRecordList; // 0x90
	[CompilerGenerated]
	private uint <FreeRollNum>k__BackingField; // 0x98
	[CompilerGenerated]
	private uint <GoldenDice>k__BackingField; // 0x9C
	private int m_IsAllInIndex; // 0xA0
	private int m_IsGoldenDicePromptIndex; // 0xA4
	private int m_IsEmptyGridPromptIndex; // 0xA8
	private ulong m_FriendInfoQueryTime; // 0xB0
	private List<WL26SysFriendInfo> m_FriendInfoList; // 0xB8
	public const int QUALITY_LOW = 0;
	public const int QUALITY_MIDDLE = 1;
	public const int QUALITY_HIGH = 2;
	public const int NORMAL_PROGRESS_COUNT = 5;
	public const int MAX_PROGRESS_COUNT = 6;
	public const string REWARD_PERVIEW_DESC = "T_56_ZP_WL26_SYS_PREVIEW_DES01";
	public const string CYCLE_REWARD_PERVIEW_DESC = "T_56_ZP_WL26_SYS_PREVIEW_DES02";
	public const string BUNDLE_REWARDPREVIEW_DESC = "T_56_ZP_WL26_SYS_PREVIEW_DES03";
	public const string OPTIONALBUNDLE_REWARDPREVIEW_DESC = "T_56_ZP_WL26_SYS_PREVIEW_DES03";
	public const string TREASUREBOX_REWARDPREVIEW_DESC = "T_56_ZP_WL26_SYS_PREVIEW_DES03";
	private UIModelWL26SYS.IProgress[] m_ProgressData; // 0xC0
	[CompilerGenerated]
	private uint <CurrentProgress>k__BackingField; // 0xC8
	[CompilerGenerated]
	private uint <NormalMaxProgress>k__BackingField; // 0xCC
	[CompilerGenerated]
	private bool <ProgressRedDot>k__BackingField; // 0xD0

	// Properties
	public bool HaveData { get; }
	public uint TokenId { get; set; }
	public uint TokenConsume { get; set; }
	public uint GoldenDicePerLap { get; set; }
	public long NewYearTimestamp { get; set; }
	public bool IsAfterNewYear { get; }
	public bool GoldenDiceRedDot { get; set; }
	public bool FreeRollRedDot { get; set; }
	public uint CurrentBoardId { get; set; }
	public uint FreeRollNum { get; set; }
	public uint GoldenDice { get; set; }
	public bool IsFirstFreeRoll { get; }
	public bool IsAllIn { get; set; }
	public bool IsGoldenDicePrompt { get; set; }
	public bool IsEmptyGridPrompt { get; set; }
	public List<WL26SysFriendInfo> FriendInfoList { get; }
	public uint CurrentProgress { get; set; }
	public uint NormalMaxProgress { get; set; }
	public bool ProgressRedDot { get; set; }

	// Methods

	// RVA: 0x1A28024 Offset: 0x1A28024 VA: 0x1A28024
	public bool get_HaveData() { }

	// RVA: 0x1A280A0 Offset: 0x1A280A0 VA: 0x1A280A0
	public static ELimitedEvent.EventID GetEventId() { }

	// RVA: 0x1A280E4 Offset: 0x1A280E4 VA: 0x1A280E4
	public static EActivity.SubType GetSubType() { }

	// RVA: 0x1A28128 Offset: 0x1A28128 VA: 0x1A28128 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x1A28180 Offset: 0x1A28180 VA: 0x1A28180 Slot: 15
	public UIABigEventLobbyEnterWndControler GetBigEventLobbyEnterWnd() { }

	// RVA: 0x1A281D8 Offset: 0x1A281D8 VA: 0x1A281D8 Slot: 16
	public UIBigEventLobbyIconWndController GetBigEventLobbyIconWnd() { }

	// RVA: 0x1A28334 Offset: 0x1A28334 VA: 0x1A28334 Slot: 17
	public Type GetLobbyEntranceType() { }

	// RVA: 0x1A283F4 Offset: 0x1A283F4 VA: 0x1A283F4 Slot: 18
	public bool IgnoreCheckOptionalDownload() { }

	// RVA: 0x1A2844C Offset: 0x1A2844C VA: 0x1A2844C Slot: 19
	public bool OptionalResNeedDownload() { }

	// RVA: 0x1A284EC Offset: 0x1A284EC VA: 0x1A284EC Slot: 20
	public bool CheckOpenedActivityView() { }

	// RVA: 0x1A28540 Offset: 0x1A28540 VA: 0x1A28540 Slot: 22
	public bool CanGotoWhenBigEventClosed() { }

	// RVA: 0x1A28598 Offset: 0x1A28598 VA: 0x1A28598 Slot: 23
	public bool CanIngoreDownloadRes(UIModelBigEvent.EBigEventEntranceID entranceId) { }

	// RVA: 0x1A285F4 Offset: 0x1A285F4 VA: 0x1A285F4 Slot: 21
	public void GotoBigEvent(string from, UIModelBigEvent.EBigEventEntranceID entranceId, ELimitedEvent.EventState activityState, string param, ulong subType3, object extra) { }

	// RVA: 0x1A289C4 Offset: 0x1A289C4 VA: 0x1A289C4 Slot: 14
	public void OnProcessEventOpenInfo() { }

	// RVA: 0x1A28A18 Offset: 0x1A28A18 VA: 0x1A28A18
	public bool CheckGiftIcon() { }

	// RVA: 0x1A28A70 Offset: 0x1A28A70 VA: 0x1A28A70
	public bool CheckRedPoint() { }

	// RVA: 0x1A28AD0 Offset: 0x1A28AD0 VA: 0x1A28AD0 Slot: 4
	public override void Init() { }

	// RVA: 0x1A28B2C Offset: 0x1A28B2C VA: 0x1A28B2C Slot: 13
	public override void ClearCache() { }

	// RVA: 0x1A28D00 Offset: 0x1A28D00 VA: 0x1A28D00 Slot: 10
	public override void SceneChange(object[] data) { }

	// RVA: 0x1A28D70 Offset: 0x1A28D70 VA: 0x1A28D70 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x1A28DF4 Offset: 0x1A28DF4 VA: 0x1A28DF4
	public void OnTcpWL26SysNtf(WL26SysGoldenDiceNtf wl26SysNtf) { }

	// RVA: 0x1A29268 Offset: 0x1A29268 VA: 0x1A29268
	private bool IsVaildTcpNtf(List<WL26SysGoldenDiceNtf.WL26SysBoardDice> boardDiceList) { }

	// RVA: 0x1A2944C Offset: 0x1A2944C VA: 0x1A2944C
	private bool IsVaildBoardDice(WL26SysGoldenDiceNtf.WL26SysBoardDice dice) { }

	// RVA: 0x1A29640 Offset: 0x1A29640 VA: 0x1A29640
	public void RequestSetting() { }

	// RVA: 0x1A29900 Offset: 0x1A29900 VA: 0x1A29900
	public void RequestInfo() { }

	// RVA: 0x1A258FC Offset: 0x1A258FC VA: 0x1A258FC
	public void RequestClaimProgressReward(uint progress) { }

	// RVA: 0x1A29BE0 Offset: 0x1A29BE0 VA: 0x1A29BE0
	public void RequestRedDot() { }

	// RVA: 0x1A29E9C Offset: 0x1A29E9C VA: 0x1A29E9C
	public bool RequestConsumeToken() { }

	// RVA: 0x1A2A5EC Offset: 0x1A2A5EC VA: 0x1A2A5EC
	public void RequestFriendInfo(ulong[] friendAccountIds, bool isForce = false) { }

	// RVA: 0x1A2AB18 Offset: 0x1A2AB18 VA: 0x1A2AB18
	public void RequestSendGoldenDice(ulong friendId, uint count) { }

	[IDTag(1)]
	// RVA: 0x1A25724 Offset: 0x1A25724 VA: 0x1A25724
	public void LogClick(string postfix, UIModelBigEvent.EBigEventEntranceID entranceId) { }

	[IDTag(0)]
	// RVA: 0x1A2AE10 Offset: 0x1A2AE10 VA: 0x1A2AE10
	public void LogClick(string postfix, UIModelBigEvent.EBigEventEntranceID entranceId, string[] details) { }

	[CompilerGenerated]
	// RVA: 0x1A2B030 Offset: 0x1A2B030 VA: 0x1A2B030
	public uint get_TokenId() { }

	[CompilerGenerated]
	// RVA: 0x1A2B038 Offset: 0x1A2B038 VA: 0x1A2B038
	private void set_TokenId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1A2B040 Offset: 0x1A2B040 VA: 0x1A2B040
	public uint get_TokenConsume() { }

	[CompilerGenerated]
	// RVA: 0x1A2B048 Offset: 0x1A2B048 VA: 0x1A2B048
	private void set_TokenConsume(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1A2B050 Offset: 0x1A2B050 VA: 0x1A2B050
	public uint get_GoldenDicePerLap() { }

	[CompilerGenerated]
	// RVA: 0x1A2B058 Offset: 0x1A2B058 VA: 0x1A2B058
	private void set_GoldenDicePerLap(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1A2B060 Offset: 0x1A2B060 VA: 0x1A2B060
	public long get_NewYearTimestamp() { }

	[CompilerGenerated]
	// RVA: 0x1A2B068 Offset: 0x1A2B068 VA: 0x1A2B068
	private void set_NewYearTimestamp(long value) { }

	// RVA: 0x1A2B070 Offset: 0x1A2B070 VA: 0x1A2B070
	public bool get_IsAfterNewYear() { }

	[CompilerGenerated]
	// RVA: 0x1A2B12C Offset: 0x1A2B12C VA: 0x1A2B12C
	public bool get_GoldenDiceRedDot() { }

	[CompilerGenerated]
	// RVA: 0x1A2B134 Offset: 0x1A2B134 VA: 0x1A2B134
	private void set_GoldenDiceRedDot(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1A2B13C Offset: 0x1A2B13C VA: 0x1A2B13C
	public bool get_FreeRollRedDot() { }

	[CompilerGenerated]
	// RVA: 0x1A2B144 Offset: 0x1A2B144 VA: 0x1A2B144
	private void set_FreeRollRedDot(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1A2B14C Offset: 0x1A2B14C VA: 0x1A2B14C
	public uint get_CurrentBoardId() { }

	[CompilerGenerated]
	// RVA: 0x1A2B154 Offset: 0x1A2B154 VA: 0x1A2B154
	private void set_CurrentBoardId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1A2B15C Offset: 0x1A2B15C VA: 0x1A2B15C
	public uint get_FreeRollNum() { }

	[CompilerGenerated]
	// RVA: 0x1A2B164 Offset: 0x1A2B164 VA: 0x1A2B164
	private void set_FreeRollNum(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1A2B16C Offset: 0x1A2B16C VA: 0x1A2B16C
	public uint get_GoldenDice() { }

	[CompilerGenerated]
	// RVA: 0x1A2B174 Offset: 0x1A2B174 VA: 0x1A2B174
	private void set_GoldenDice(uint value) { }

	// RVA: 0x1A2A218 Offset: 0x1A2A218 VA: 0x1A2A218
	public bool get_IsFirstFreeRoll() { }

	// RVA: 0x1A2A390 Offset: 0x1A2A390 VA: 0x1A2A390
	public uint GetAllInRollNum(uint tokenCount) { }

	// RVA: 0x1A2A41C Offset: 0x1A2A41C VA: 0x1A2A41C
	public bool get_IsAllIn() { }

	// RVA: 0x1A2B17C Offset: 0x1A2B17C VA: 0x1A2B17C
	public void set_IsAllIn(bool value) { }

	// RVA: 0x1A2B344 Offset: 0x1A2B344 VA: 0x1A2B344
	public bool get_IsGoldenDicePrompt() { }

	// RVA: 0x1A2B534 Offset: 0x1A2B534 VA: 0x1A2B534
	public void set_IsGoldenDicePrompt(bool value) { }

	// RVA: 0x1A2B6F8 Offset: 0x1A2B6F8 VA: 0x1A2B6F8
	public bool get_IsEmptyGridPrompt() { }

	// RVA: 0x1A2B8E8 Offset: 0x1A2B8E8 VA: 0x1A2B8E8
	public void set_IsEmptyGridPrompt(bool value) { }

	// RVA: 0x1A2BAAC Offset: 0x1A2BAAC VA: 0x1A2BAAC
	public List<WL26SysFriendInfo> get_FriendInfoList() { }

	// RVA: 0x1A2A968 Offset: 0x1A2A968 VA: 0x1A2A968
	private bool IsSameAccountIds(ulong[] friendAccountIds, List<WL26SysFriendInfo> friendInfos) { }

	// RVA: 0x1A2BB04 Offset: 0x1A2BB04 VA: 0x1A2BB04
	private bool ApplyFriendInfo(ulong friendAccountId, uint sentCount) { }

	// RVA: 0x1A2BC2C Offset: 0x1A2BC2C VA: 0x1A2BC2C
	public UIModelWL26SYS.WL26SYSBoardMap GetCurrentBoardSnapshot() { }

	// RVA: 0x1A2C590 Offset: 0x1A2C590 VA: 0x1A2C590
	public bool ResetCurrentBoardSnapshot(UIModelWL26SYS.WL26SYSBoardMap map) { }

	// RVA: 0x1A2C8A8 Offset: 0x1A2C8A8 VA: 0x1A2C8A8
	private void ApplySetting(CSGetWL26SysSettingRes settingRes) { }

	// RVA: 0x1A2CF94 Offset: 0x1A2CF94 VA: 0x1A2CF94
	private void ApplyInfo(CSGetWL26SysInfoRes infoRes) { }

	// RVA: 0x1A2D954 Offset: 0x1A2D954 VA: 0x1A2D954
	private void ApplyGoldenDice(uint goldenDice) { }

	// RVA: 0x1A2D818 Offset: 0x1A2D818 VA: 0x1A2D818
	private bool CalcFreeRollRedDot() { }

	// RVA: 0x1A2D8C8 Offset: 0x1A2D8C8 VA: 0x1A2D8C8
	private bool CalcGoldenDiceRedDot() { }

	// RVA: 0x1A2DAB0 Offset: 0x1A2DAB0 VA: 0x1A2DAB0
	public bool CheckBigEventInProgressWithTips() { }

	// RVA: 0x1A2DBB4 Offset: 0x1A2DBB4 VA: 0x1A2DBB4
	public bool CheckBigEventInProgress() { }

	// RVA: 0x1A2DCB8 Offset: 0x1A2DCB8 VA: 0x1A2DCB8
	public int GetQuality() { }

	// RVA: 0x1A2DDBC Offset: 0x1A2DDBC VA: 0x1A2DDBC
	public bool RequestPeakDayAllClaim() { }

	[CompilerGenerated]
	// RVA: 0x1A2E21C Offset: 0x1A2E21C VA: 0x1A2E21C
	public uint get_CurrentProgress() { }

	[CompilerGenerated]
	// RVA: 0x1A2E224 Offset: 0x1A2E224 VA: 0x1A2E224
	private void set_CurrentProgress(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1A2E22C Offset: 0x1A2E22C VA: 0x1A2E22C
	public uint get_NormalMaxProgress() { }

	[CompilerGenerated]
	// RVA: 0x1A2E234 Offset: 0x1A2E234 VA: 0x1A2E234
	private void set_NormalMaxProgress(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1A2E23C Offset: 0x1A2E23C VA: 0x1A2E23C
	public bool get_ProgressRedDot() { }

	[CompilerGenerated]
	// RVA: 0x1A2E244 Offset: 0x1A2E244 VA: 0x1A2E244
	private void set_ProgressRedDot(bool value) { }

	// RVA: 0x1A25694 Offset: 0x1A25694 VA: 0x1A25694
	public UIModelWL26SYS.IProgress GetProgress(int index) { }

	// RVA: 0x1A2A2E0 Offset: 0x1A2A2E0 VA: 0x1A2A2E0
	public uint GetCurrentTokenCount() { }

	// RVA: 0x1A2E24C Offset: 0x1A2E24C VA: 0x1A2E24C
	public float GetProgressBarValue01(uint val) { }

	// RVA: 0x1A2C9E0 Offset: 0x1A2C9E0 VA: 0x1A2C9E0
	private void ApplyProgressSetting(List<BigEventProgressAwardDesc> progressAwards, BigEventProgressCycleAwardDesc cycleAward) { }

	// RVA: 0x1A2E92C Offset: 0x1A2E92C VA: 0x1A2E92C
	private List<AwardDesc> BuildAwardList(List<AwardDesc> awards) { }

	// RVA: 0x1A2D5F8 Offset: 0x1A2D5F8 VA: 0x1A2D5F8
	private void ApplyProgressInfo(uint currentProgress, uint[] claimedProgress) { }

	// RVA: 0x1A2EE00 Offset: 0x1A2EE00 VA: 0x1A2EE00
	private void ApplyClaimedProgress(uint[] claimedProgress) { }

	// RVA: 0x1A2EAF0 Offset: 0x1A2EAF0 VA: 0x1A2EAF0
	private void SetProgress(uint currentProgress) { }

	// RVA: 0x1A2EC44 Offset: 0x1A2EC44 VA: 0x1A2EC44
	private void SetProgressStatus(uint[] claimedProgress) { }

	// RVA: 0x1A2EE64 Offset: 0x1A2EE64 VA: 0x1A2EE64
	private void ClearProgress() { }

	// RVA: 0x1A2D67C Offset: 0x1A2D67C VA: 0x1A2D67C
	private bool CalcProgressRedDot() { }

	// RVA: 0x1A28C94 Offset: 0x1A28C94 VA: 0x1A28C94
	private void ClearMainProgress() { }

	// RVA: 0x1A2EF98 Offset: 0x1A2EF98 VA: 0x1A2EF98
	public void .ctor() { }

	// RVA: 0x1A2F020 Offset: 0x1A2F020 VA: 0x1A2F020
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x1A2F028 Offset: 0x1A2F028 VA: 0x1A2F028
	public void <>iFixBaseProxy_ClearCache() { }

	// RVA: 0x1A2F030 Offset: 0x1A2F030 VA: 0x1A2F030
	public void <>iFixBaseProxy_SceneChange(object[] P0) { }

	// RVA: 0x1A2F038 Offset: 0x1A2F038 VA: 0x1A2F038
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IWL26SYSAnimation // TypeDefIndex: 15613
{

	// Properties
	public abstract bool IsPlaying { get; }
	public abstract bool IsFastMoving { get; }

	// Methods

	//  Slot: 0
	public abstract bool get_IsPlaying();

	//  Slot: 1
	public abstract bool get_IsFastMoving();

	//  Slot: 2
	public abstract bool PlayFlyCallbackEffect4Progress(ResourceID resId, Vector3 from, float delay, float duration, float destroyDelay, bool isCallback, uint val);

	//  Slot: 3
	public abstract void PlayFlyLinearEffect(ResourceID resId, Vector3 from, Vector3 to, float delay, float duration, float destroyDelay);

	//  Slot: 4
	public abstract void PlayFlyBezierEffect(ResourceID resId, Vector3 from, Vector3 to, float delay, float height, float duration, float destroyDelay);

	//  Slot: 5
	public abstract void PlayUIFXEffect(ResourceID resId, float delay, float duration, Transform parent);

	//  Slot: 6
	public abstract void PlayUIFXEffect(ResourceID resId, float delay, float duration, Transform parent, Vector3 localPosition);

	//  Slot: 7
	public abstract IWL26SYSPromptObject GetPromptObject(EWL26SYSPromptType type);

	//  Slot: 8
	public abstract T OpenChildController<T>(Transform parent, Vector3 localPosition);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-UIModelWL26SYS.IWL26SYSAnimation.OpenChildController<object>
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IWL26SYSContext : UIModelWL26SYS.IWL26SYSAnimation // TypeDefIndex: 15614
{

	// Methods

	//  Slot: 0
	public abstract void PlayBoardFlow(IWL26SYSBoardFlowData flow);

	//  Slot: 1
	public abstract void CompleteBoardFlow(IWL26SYSBoardFlowData flow, EWL26SYSBoardFlowFinishReason reason);

	//  Slot: 2
	public abstract float PlayFriendGirdEffect(Vector3 position, uint freeRollNum, uint goldenDice);

	//  Slot: 3
	public abstract float PlayCompletedLapPrompt(uint completedLap);

	//  Slot: 4
	public abstract float PlaySnowOwlAppearEffect(Vector3 position, EWL26SYSChessmanMovementDirection direction, out float catchDelay);

	//  Slot: 5
	public abstract float PlayAuroraEffect(string animationName, float duration);

	//  Slot: 6
	public abstract void ShowChessman(Vector3 position, EWL26SYSChessmanMovementDirection direction);

	//  Slot: 7
	public abstract void HideChessman();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IWL26SYSBoardGridUnity // TypeDefIndex: 15615
{

	// Properties
	public abstract EWL26SYSChessmanMovementDirection Direction { get; }
	public abstract Vector3 Position { get; }

	// Methods

	//  Slot: 0
	public abstract EWL26SYSChessmanMovementDirection get_Direction();

	//  Slot: 1
	public abstract Vector3 get_Position();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IWL26SYSBoardGridForceRefreshObject // TypeDefIndex: 15616
{

	// Methods

	//  Slot: 0
	public abstract void ForceRefresh();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class WL26SYSBoardMap // TypeDefIndex: 15617
{

	// Fields
	private List<IWL26SYSBoardGridData> m_GridDataList; // 0x10
	[CompilerGenerated]
	private uint <CurrentBoardId>k__BackingField; // 0x18
	[CompilerGenerated]
	private int <CurrentIndex>k__BackingField; // 0x1C
	[CompilerGenerated]
	private uint <TotalCompletedLap>k__BackingField; // 0x20
	private ExchangeChangeData m_Rewards; // 0x28

	// Properties
	public uint CurrentBoardId { get; set; }
	public int CurrentIndex { get; set; }
	public uint TotalCompletedLap { get; set; }
	public int Count { get; }
	public bool HasRewards { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1A2F040 Offset: 0x1A2F040 VA: 0x1A2F040
	public uint get_CurrentBoardId() { }

	[CompilerGenerated]
	// RVA: 0x1A2F048 Offset: 0x1A2F048 VA: 0x1A2F048
	private void set_CurrentBoardId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1A2F050 Offset: 0x1A2F050 VA: 0x1A2F050
	public int get_CurrentIndex() { }

	[CompilerGenerated]
	// RVA: 0x1A2F058 Offset: 0x1A2F058 VA: 0x1A2F058
	private void set_CurrentIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x1A2F060 Offset: 0x1A2F060 VA: 0x1A2F060
	public uint get_TotalCompletedLap() { }

	[CompilerGenerated]
	// RVA: 0x1A2F068 Offset: 0x1A2F068 VA: 0x1A2F068
	private void set_TotalCompletedLap(uint value) { }

	// RVA: 0x1A2F070 Offset: 0x1A2F070 VA: 0x1A2F070
	public int get_Count() { }

	// RVA: 0x1A2F100 Offset: 0x1A2F100 VA: 0x1A2F100
	public bool get_HasRewards() { }

	// RVA: 0x1A2F160 Offset: 0x1A2F160 VA: 0x1A2F160
	public ExchangeChangeData PopRewards() { }

	// RVA: 0x1A2F1CC Offset: 0x1A2F1CC VA: 0x1A2F1CC
	public void SetRewards(ExchangeChangeData rewards) { }

	// RVA: 0x1A2BD08 Offset: 0x1A2BD08 VA: 0x1A2BD08
	public void .ctor(uint currentBoardId, List<WL26SysBoardDesc> boardDescList, uint completedLap) { }

	// RVA: 0x1A2F4D8 Offset: 0x1A2F4D8 VA: 0x1A2F4D8
	public IWL26SYSBoardGridData GetStartPointData() { }

	[IDTag(1)]
	// RVA: 0x1A2F708 Offset: 0x1A2F708 VA: 0x1A2F708
	public IWL26SYSBoardGridData GetGridData(uint boardId) { }

	[IDTag(0)]
	// RVA: 0x1A2F96C Offset: 0x1A2F96C VA: 0x1A2F96C
	public IWL26SYSBoardGridData GetGridData(int index) { }

	// RVA: 0x1A2F234 Offset: 0x1A2F234 VA: 0x1A2F234
	private IWL26SYSBoardGridData CreateGridData(int index, WL26SysBoardDesc desc, ref int startIndex, ref int emptyIndex, ref int eventIndex, ref int friendIndex, ref int rewardIndex) { }

	// RVA: 0x1A2C0A4 Offset: 0x1A2C0A4 VA: 0x1A2C0A4
	public void SetBoardDiceList(List<WL26SysBoardDice> boardDiceList) { }

	// RVA: 0x1A2C384 Offset: 0x1A2C384 VA: 0x1A2C384
	public void SetRewardBoardIds(uint[] rewardBoardIds) { }

	// RVA: 0x1A2FA3C Offset: 0x1A2FA3C VA: 0x1A2FA3C
	public bool AreAllRewardGridsCollapsed() { }

	// RVA: 0x1A2FC58 Offset: 0x1A2FC58 VA: 0x1A2FC58
	private void CollapseRemainingRewardGrids(WL26SYSBoardMovemenResult result) { }

	// RVA: 0x1A2C61C Offset: 0x1A2C61C VA: 0x1A2C61C
	public void Reset(ELimitedEvent.WL26SysTileType gridType) { }

	// RVA: 0x1A2FF1C Offset: 0x1A2FF1C VA: 0x1A2FF1C
	public bool RollDice(WL26SYSBoardMovemenResult pre_result, WL26SysRollResult server_result, uint normalMaxProgress, out WL26SYSBoardMovemenResult cur_result) { }

	// RVA: 0x1A30478 Offset: 0x1A30478 VA: 0x1A30478
	private int GetNextIndex(int index) { }

	// RVA: 0x1A30518 Offset: 0x1A30518 VA: 0x1A30518
	private static bool IsCollapsedReward(IWL26SYSBoardGridData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimpleGo // TypeDefIndex: 15618
{

	// Fields
	[CompilerGenerated]
	private GameObject <gameObject>k__BackingField; // 0x10
	[CompilerGenerated]
	private Transform <transform>k__BackingField; // 0x18
	protected bool isAsync; // 0x20
	protected uint asyncResultTicket; // 0x24
	[CompilerGenerated]
	private bool <isReady>k__BackingField; // 0x28
	protected Transform parent; // 0x30
	protected bool isLocal; // 0x38
	protected Vector3 m_Position; // 0x3C
	protected ResourceID res_id; // 0x48
	protected float m_Delay; // 0x4C
	protected uint m_DelayLoadKey; // 0x50
	protected bool m_Active; // 0x54
	protected Action<GameObject> m_OnLoadCompleteCallback; // 0x58

	// Properties
	public GameObject gameObject { get; set; }
	public Transform transform { get; set; }
	public bool isReady { get; set; }
	protected bool isDelaying { get; }
	public bool Null { get; }
	public virtual Vector3 Position { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1A3063C Offset: 0x1A3063C VA: 0x1A3063C
	protected void set_gameObject(GameObject value) { }

	[CompilerGenerated]
	// RVA: 0x1A30644 Offset: 0x1A30644 VA: 0x1A30644
	public GameObject get_gameObject() { }

	[CompilerGenerated]
	// RVA: 0x1A3064C Offset: 0x1A3064C VA: 0x1A3064C
	protected void set_transform(Transform value) { }

	[CompilerGenerated]
	// RVA: 0x1A30654 Offset: 0x1A30654 VA: 0x1A30654
	public Transform get_transform() { }

	[CompilerGenerated]
	// RVA: 0x1A3065C Offset: 0x1A3065C VA: 0x1A3065C
	protected void set_isReady(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1A30664 Offset: 0x1A30664 VA: 0x1A30664
	public bool get_isReady() { }

	// RVA: 0x1A3066C Offset: 0x1A3066C VA: 0x1A3066C
	protected bool get_isDelaying() { }

	// RVA: 0x1A306CC Offset: 0x1A306CC VA: 0x1A306CC
	public bool get_Null() { }

	// RVA: 0x1A3079C Offset: 0x1A3079C VA: 0x1A3079C Slot: 4
	public virtual Vector3 get_Position() { }

	// RVA: 0x1A307FC Offset: 0x1A307FC VA: 0x1A307FC
	public void .ctor(bool aSync) { }

	// RVA: 0x1A30834 Offset: 0x1A30834 VA: 0x1A30834
	protected void SetDelay(float time) { }

	[IDTag(0)]
	// RVA: 0x1A309D8 Offset: 0x1A309D8 VA: 0x1A309D8
	public void SetParent(Transform parent, Vector3 position, bool local) { }

	[IDTag(1)]
	// RVA: 0x1A30B84 Offset: 0x1A30B84 VA: 0x1A30B84
	public void SetParent(Transform parent) { }

	[IDTag(2)]
	// RVA: 0x1A30C30 Offset: 0x1A30C30 VA: 0x1A30C30
	public void SetParent(Transform parent, Vector3 position) { }

	// RVA: 0x1A30CD4 Offset: 0x1A30CD4 VA: 0x1A30CD4
	public void SetOnLoadCompleteCallback(Action<GameObject> callback) { }

	[IDTag(1)]
	// RVA: 0x1A30D3C Offset: 0x1A30D3C VA: 0x1A30D3C
	public void Load(ResourceID resId, Transform parent) { }

	[IDTag(2)]
	// RVA: 0x1A310E4 Offset: 0x1A310E4 VA: 0x1A310E4
	public void Load(ResourceID resId, Transform parent, Vector3 position) { }

	[IDTag(3)]
	// RVA: 0x1A311A4 Offset: 0x1A311A4 VA: 0x1A311A4
	public void Load(ResourceID resId, Transform parent, Vector3 position, bool local) { }

	[IDTag(0)]
	// RVA: 0x1A30E04 Offset: 0x1A30E04 VA: 0x1A30E04
	public void Load(ResourceID resId, float delay, Transform parent, Vector3 position, bool local) { }

	// RVA: 0x1A3126C Offset: 0x1A3126C VA: 0x1A3126C Slot: 5
	protected virtual void OnEffectGoLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x1A313D0 Offset: 0x1A313D0 VA: 0x1A313D0 Slot: 6
	protected virtual void OnOnEffectGoLoadedCompleteCallback(Object obj, Transform parent) { }

	// RVA: 0x1A317B8 Offset: 0x1A317B8 VA: 0x1A317B8 Slot: 7
	protected virtual void OnDelayLoadCallback() { }

	// RVA: 0x1A31A08 Offset: 0x1A31A08 VA: 0x1A31A08 Slot: 8
	public virtual void Destroy() { }

	// RVA: 0x1A31BA0 Offset: 0x1A31BA0 VA: 0x1A31BA0
	public void SetActive(bool active) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SpineGo : UIModelWL26SYS.SimpleGo // TypeDefIndex: 15619
{

	// Fields
	private Action m_Callback; // 0x60
	private SkeletonAnimation m_SkeletonAnimation; // 0x68
	private uint m_AnimKey; // 0x70

	// Properties
	public SkeletonAnimation Skeleton { get; }

	// Methods

	// RVA: 0x1A31CA4 Offset: 0x1A31CA4 VA: 0x1A31CA4
	public SkeletonAnimation get_Skeleton() { }

	// RVA: 0x1A31CFC Offset: 0x1A31CFC VA: 0x1A31CFC
	public void .ctor() { }

	// RVA: 0x1A31D30 Offset: 0x1A31D30 VA: 0x1A31D30 Slot: 6
	protected override void OnOnEffectGoLoadedCompleteCallback(Object obj, Transform parent) { }

	// RVA: 0x1A31F50 Offset: 0x1A31F50 VA: 0x1A31F50 Slot: 8
	public override void Destroy() { }

	// RVA: 0x1A3202C Offset: 0x1A3202C VA: 0x1A3202C
	public float ResetPlayAnimation(string name, bool loop = false) { }

	[IDTag(0)]
	// RVA: 0x1A32274 Offset: 0x1A32274 VA: 0x1A32274
	public float PlayAnimation(string name, bool loop = false) { }

	// RVA: 0x1A3241C Offset: 0x1A3241C VA: 0x1A3241C
	public void AddAnimation(string name) { }

	[IDTag(1)]
	// RVA: 0x1A32534 Offset: 0x1A32534 VA: 0x1A32534
	public void PlayAnimation(string name, Action callback, bool loop = false) { }

	[CompilerGenerated]
	// RVA: 0x1A32788 Offset: 0x1A32788 VA: 0x1A32788
	private void <PlayAnimation>b__11_0() { }

	// RVA: 0x1A327D0 Offset: 0x1A327D0 VA: 0x1A327D0
	public void <>iFixBaseProxy_OnOnEffectGoLoadedCompleteCallback(Object P0, Transform P1) { }

	// RVA: 0x1A327D4 Offset: 0x1A327D4 VA: 0x1A327D4
	public void <>iFixBaseProxy_Destroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EffectBaseGo : UIModelWL26SYS.SimpleGo // TypeDefIndex: 15620
{

	// Methods

	// RVA: 0x1A327D8 Offset: 0x1A327D8 VA: 0x1A327D8
	public void .ctor(bool aSync) { }

	// RVA: 0x1A32810 Offset: 0x1A32810 VA: 0x1A32810 Slot: 9
	public virtual bool Update(float deltaTime) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EffectGo : UIModelWL26SYS.EffectBaseGo // TypeDefIndex: 15621
{

	// Fields
	protected float m_Duration; // 0x60
	protected float m_Time; // 0x64

	// Methods

	// RVA: 0x1A32878 Offset: 0x1A32878 VA: 0x1A32878
	public void .ctor(bool aSync) { }

	[IDTag(1)]
	// RVA: 0x1A328B0 Offset: 0x1A328B0 VA: 0x1A328B0
	public void Play(ResourceID resId, float duration, Transform parent) { }

	[IDTag(4)]
	// RVA: 0x1A32AC0 Offset: 0x1A32AC0 VA: 0x1A32AC0
	public void Play(ResourceID resId, float duration, Transform parent, Vector3 position) { }

	[IDTag(5)]
	// RVA: 0x1A32B8C Offset: 0x1A32B8C VA: 0x1A32B8C
	public void Play(ResourceID resId, float duration, Transform parent, Vector3 position, bool local) { }

	[IDTag(2)]
	// RVA: 0x1A32C60 Offset: 0x1A32C60 VA: 0x1A32C60
	public void Play(ResourceID resId, float delay, float duration, Transform parent) { }

	[IDTag(3)]
	// RVA: 0x1A32D48 Offset: 0x1A32D48 VA: 0x1A32D48
	public void Play(ResourceID resId, float delay, float duration, Transform parent, Vector3 position) { }

	[IDTag(0)]
	// RVA: 0x1A32990 Offset: 0x1A32990 VA: 0x1A32990
	public void Play(ResourceID resId, float delay, float duration, Transform parent, Vector3 position, bool local) { }

	[IDTag(1)]
	// RVA: 0x1A32EA8 Offset: 0x1A32EA8 VA: 0x1A32EA8
	public void Reset() { }

	[IDTag(2)]
	// RVA: 0x1A32F44 Offset: 0x1A32F44 VA: 0x1A32F44
	public void Reset(float duration) { }

	[IDTag(0)]
	// RVA: 0x1A32E28 Offset: 0x1A32E28 VA: 0x1A32E28
	public void Reset(float delay, float duration) { }

	// RVA: 0x1A32FFC Offset: 0x1A32FFC VA: 0x1A32FFC Slot: 9
	public override bool Update(float deltaTime) { }

	// RVA: 0x1A330A8 Offset: 0x1A330A8 VA: 0x1A330A8
	public bool <>iFixBaseProxy_Update(float P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CallbackEffectGo : UIModelWL26SYS.EffectGo // TypeDefIndex: 15622
{

	// Fields
	private Action<UIModelWL26SYS.CallbackEffectGo> m_Callback; // 0x68
	private bool m_IsCallbackExecuted; // 0x70

	// Methods

	// RVA: 0x1A33110 Offset: 0x1A33110 VA: 0x1A33110
	public void .ctor(bool aSync) { }

	// RVA: 0x1A3314C Offset: 0x1A3314C VA: 0x1A3314C
	public void AddCallback(Action<UIModelWL26SYS.CallbackEffectGo> callback) { }

	// RVA: 0x1A331B4 Offset: 0x1A331B4 VA: 0x1A331B4
	public void Play(float duration) { }

	// RVA: 0x1A33224 Offset: 0x1A33224 VA: 0x1A33224 Slot: 8
	public override void Destroy() { }

	// RVA: 0x1A332B8 Offset: 0x1A332B8 VA: 0x1A332B8 Slot: 9
	public override bool Update(float deltaTime) { }

	// RVA: 0x1A333A4 Offset: 0x1A333A4 VA: 0x1A333A4
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x1A333A8 Offset: 0x1A333A8 VA: 0x1A333A8
	public bool <>iFixBaseProxy_Update(float P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FlyGo : UIModelWL26SYS.EffectBaseGo // TypeDefIndex: 15623
{

	// Fields
	protected float m_Duration; // 0x60
	protected float m_Time; // 0x64
	protected Vector3 m_StartPoint; // 0x68
	protected Vector3 m_EndPoint; // 0x74
	protected Vector3 m_MiddlePoint; // 0x80
	protected bool isLinear; // 0x8C
	protected float m_DelayDestroy; // 0x90
	protected bool isRotation; // 0x94

	// Methods

	// RVA: 0x1A33454 Offset: 0x1A33454 VA: 0x1A33454
	public void .ctor(bool aSync) { }

	// RVA: 0x1A3349C Offset: 0x1A3349C VA: 0x1A3349C
	public void PlayLinear(ResourceID resId, Vector3 start, Vector3 end, float delay, float duration, Transform parent, float destroy = 0) { }

	// RVA: 0x1A335D4 Offset: 0x1A335D4 VA: 0x1A335D4
	public void PlayBezier(ResourceID resId, Vector3 start, Vector3 end, Vector3 middle, float delay, float duration, Transform parent, float destroy = 0) { }

	// RVA: 0x1A33704 Offset: 0x1A33704 VA: 0x1A33704 Slot: 6
	protected override void OnOnEffectGoLoadedCompleteCallback(Object obj, Transform parent) { }

	// RVA: 0x1A33ADC Offset: 0x1A33ADC VA: 0x1A33ADC Slot: 9
	public override bool Update(float deltaTime) { }

	// RVA: 0x1A33C30 Offset: 0x1A33C30 VA: 0x1A33C30
	protected void LinearMotion() { }

	// RVA: 0x1A33CEC Offset: 0x1A33CEC VA: 0x1A33CEC
	protected void LinearBezier() { }

	// RVA: 0x1A33E18 Offset: 0x1A33E18 VA: 0x1A33E18
	public void <>iFixBaseProxy_OnOnEffectGoLoadedCompleteCallback(Object P0, Transform P1) { }

	// RVA: 0x1A33E1C Offset: 0x1A33E1C VA: 0x1A33E1C
	public bool <>iFixBaseProxy_Update(float P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CallbackFlyGo : UIModelWL26SYS.FlyGo // TypeDefIndex: 15624
{

	// Fields
	private Action<UIModelWL26SYS.CallbackFlyGo> m_Callback; // 0x98
	private bool m_IsCallbackExecuted; // 0xA0

	// Methods

	// RVA: 0x1A33E84 Offset: 0x1A33E84 VA: 0x1A33E84
	public void .ctor(bool aSync) { }

	// RVA: 0x1A33ED0 Offset: 0x1A33ED0 VA: 0x1A33ED0
	public void AddCallback(Action<UIModelWL26SYS.CallbackFlyGo> callback) { }

	// RVA: 0x1A33F38 Offset: 0x1A33F38 VA: 0x1A33F38 Slot: 9
	public override bool Update(float deltaTime) { }

	// RVA: 0x1A33FC0 Offset: 0x1A33FC0 VA: 0x1A33FC0 Slot: 8
	public override void Destroy() { }

	// RVA: 0x1A34054 Offset: 0x1A34054 VA: 0x1A34054
	public bool <>iFixBaseProxy_Update(float P0) { }

	// RVA: 0x1A34058 Offset: 0x1A34058 VA: 0x1A34058
	public void <>iFixBaseProxy_Destroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Status // TypeDefIndex: 15625
{

	// Fields
	public int value__; // 0x0
	public const UIModelWL26SYS.Status Lock = 0;
	public const UIModelWL26SYS.Status Explore = 1;
	public const UIModelWL26SYS.Status Claimable = 2;
	public const UIModelWL26SYS.Status Claimed = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IProgress // TypeDefIndex: 15626
{

	// Properties
	public abstract uint index { get; }
	public abstract uint id { get; }
	public abstract UIModelWL26SYS.Status status { get; }
	public abstract uint progress { get; }
	public abstract uint MinProgress { get; }
	public abstract uint MaxProgress { get; }
	public abstract int AwardCount { get; }

	// Methods

	//  Slot: 0
	public abstract uint get_index();

	//  Slot: 1
	public abstract uint get_id();

	//  Slot: 2
	public abstract UIModelWL26SYS.Status get_status();

	//  Slot: 3
	public abstract uint get_progress();

	//  Slot: 4
	public abstract uint get_MinProgress();

	//  Slot: 5
	public abstract uint get_MaxProgress();

	//  Slot: 6
	public abstract int get_AwardCount();

	//  Slot: 7
	public abstract AwardDesc GetAward(int index);

	//  Slot: 8
	public abstract List<AwardDesc> GetAwards();

	//  Slot: 9
	public abstract List<BaseItemInfo> GetBaseItemInfos();

	//  Slot: 10
	public abstract int SetProgress(uint val);

	//  Slot: 11
	public abstract bool SetStatus(uint[] claimedProgress);

	//  Slot: 12
	public abstract int GetProgressStatus(uint val);

	//  Slot: 13
	public abstract void Clear();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface INormalProgress : UIModelWL26SYS.IProgress // TypeDefIndex: 15627
{

	// Properties
	public abstract uint normalCdn { get; }
	public abstract uint claimedCdn { get; }

	// Methods

	//  Slot: 0
	public abstract uint get_normalCdn();

	//  Slot: 1
	public abstract uint get_claimedCdn();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface ICycleProgress : UIModelWL26SYS.IProgress // TypeDefIndex: 15628
{

	// Properties
	public abstract uint claimableCount { get; }
	public abstract bool isClaimed { get; }

	// Methods

	//  Slot: 0
	public abstract uint get_claimableCount();

	//  Slot: 1
	public abstract bool get_isClaimed();

	//  Slot: 2
	public abstract uint GetProgress(uint val);

	//  Slot: 3
	public abstract uint GetClaimableCount(uint val);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ProgressData : UIModelWL26SYS.IProgress // TypeDefIndex: 15629
{

	// Fields
	[CompilerGenerated]
	private uint <index>k__BackingField; // 0x10
	protected uint mId; // 0x14
	protected UIModelWL26SYS.Status mStatus; // 0x18
	[CompilerGenerated]
	private uint <progress>k__BackingField; // 0x1C
	protected uint mMinProgress; // 0x20
	protected uint mMaxProgress; // 0x24
	protected List<AwardDesc> m_Awards; // 0x28

	// Properties
	public uint index { get; set; }
	public virtual uint id { get; }
	public virtual UIModelWL26SYS.Status status { get; }
	public uint progress { get; set; }
	public virtual uint MinProgress { get; }
	public virtual uint MaxProgress { get; }
	public virtual int AwardCount { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1A3405C Offset: 0x1A3405C VA: 0x1A3405C Slot: 4
	public uint get_index() { }

	[CompilerGenerated]
	// RVA: 0x1A34064 Offset: 0x1A34064 VA: 0x1A34064
	private void set_index(uint value) { }

	// RVA: 0x1A3406C Offset: 0x1A3406C VA: 0x1A3406C Slot: 18
	public virtual uint get_id() { }

	// RVA: 0x1A340C4 Offset: 0x1A340C4 VA: 0x1A340C4 Slot: 19
	public virtual UIModelWL26SYS.Status get_status() { }

	[CompilerGenerated]
	// RVA: 0x1A3411C Offset: 0x1A3411C VA: 0x1A3411C Slot: 7
	public uint get_progress() { }

	[CompilerGenerated]
	// RVA: 0x1A34124 Offset: 0x1A34124 VA: 0x1A34124
	private void set_progress(uint value) { }

	// RVA: 0x1A3412C Offset: 0x1A3412C VA: 0x1A3412C Slot: 20
	public virtual uint get_MinProgress() { }

	// RVA: 0x1A34184 Offset: 0x1A34184 VA: 0x1A34184 Slot: 21
	public virtual uint get_MaxProgress() { }

	// RVA: 0x1A341DC Offset: 0x1A341DC VA: 0x1A341DC Slot: 22
	public virtual int get_AwardCount() { }

	// RVA: 0x1A3426C Offset: 0x1A3426C VA: 0x1A3426C
	public void .ctor(uint index, uint beforeProgress, uint currentProgress, List<AwardDesc> awards) { }

	// RVA: 0x1A342C8 Offset: 0x1A342C8 VA: 0x1A342C8 Slot: 23
	public virtual AwardDesc GetAward(int index) { }

	// RVA: 0x1A34398 Offset: 0x1A34398 VA: 0x1A34398 Slot: 24
	public virtual List<AwardDesc> GetAwards() { }

	// RVA: 0x1A343F0 Offset: 0x1A343F0 VA: 0x1A343F0 Slot: 25
	public virtual List<BaseItemInfo> GetBaseItemInfos() { }

	// RVA: 0x1A3465C Offset: 0x1A3465C VA: 0x1A3465C Slot: 26
	public virtual int SetProgress(uint val) { }

	// RVA: 0x1A34750 Offset: 0x1A34750 VA: 0x1A34750 Slot: 27
	public virtual bool SetStatus(uint[] claimedProgress) { }

	// RVA: 0x1A34808 Offset: 0x1A34808 VA: 0x1A34808 Slot: 28
	public virtual int GetProgressStatus(uint val) { }

	// RVA: 0x1A348BC Offset: 0x1A348BC VA: 0x1A348BC Slot: 29
	public virtual void Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NormalProgressData : UIModelWL26SYS.ProgressData, UIModelWL26SYS.INormalProgress, UIModelWL26SYS.IProgress // TypeDefIndex: 15630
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
	// RVA: 0x1A34914 Offset: 0x1A34914 VA: 0x1A34914 Slot: 30
	public uint get_normalCdn() { }

	[CompilerGenerated]
	// RVA: 0x1A3491C Offset: 0x1A3491C VA: 0x1A3491C
	private void set_normalCdn(uint value) { }

	[CompilerGenerated]
	// RVA: 0x1A34924 Offset: 0x1A34924 VA: 0x1A34924 Slot: 31
	public uint get_claimedCdn() { }

	[CompilerGenerated]
	// RVA: 0x1A3492C Offset: 0x1A3492C VA: 0x1A3492C
	private void set_claimedCdn(uint value) { }

	// RVA: 0x1A2EA14 Offset: 0x1A2EA14 VA: 0x1A2EA14
	public void .ctor(uint index, uint beforeProgress, uint currentProgress, List<AwardDesc> awards, uint normalCdn, uint claimedCdn) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CycleProgressData : UIModelWL26SYS.ProgressData, UIModelWL26SYS.ICycleProgress, UIModelWL26SYS.IProgress // TypeDefIndex: 15631
{

	// Fields
	private uint mMaxCount; // 0x30
	private uint mClaimedCount; // 0x34
	private uint mClaimableCount; // 0x38

	// Properties
	public override uint id { get; }
	public uint claimableCount { get; }
	public bool isClaimed { get; }
	public override uint MaxProgress { get; }
	public override UIModelWL26SYS.Status status { get; }

	// Methods

	// RVA: 0x1A34934 Offset: 0x1A34934 VA: 0x1A34934 Slot: 18
	public override uint get_id() { }

	// RVA: 0x1A349B0 Offset: 0x1A349B0 VA: 0x1A349B0 Slot: 30
	public uint get_claimableCount() { }

	// RVA: 0x1A34A28 Offset: 0x1A34A28 VA: 0x1A34A28 Slot: 31
	public bool get_isClaimed() { }

	// RVA: 0x1A34A88 Offset: 0x1A34A88 VA: 0x1A34A88 Slot: 21
	public override uint get_MaxProgress() { }

	// RVA: 0x1A34AFC Offset: 0x1A34AFC VA: 0x1A34AFC Slot: 19
	public override UIModelWL26SYS.Status get_status() { }

	// RVA: 0x1A2EA88 Offset: 0x1A2EA88 VA: 0x1A2EA88
	public void .ctor(uint index, uint beforeProgress, uint currentProgress, List<AwardDesc> awards, uint maxCount) { }

	// RVA: 0x1A34BBC Offset: 0x1A34BBC VA: 0x1A34BBC Slot: 26
	public override int SetProgress(uint val) { }

	// RVA: 0x1A34CAC Offset: 0x1A34CAC VA: 0x1A34CAC Slot: 32
	public uint GetProgress(uint val) { }

	// RVA: 0x1A34D98 Offset: 0x1A34D98 VA: 0x1A34D98 Slot: 33
	public uint GetClaimableCount(uint val) { }

	// RVA: 0x1A34E7C Offset: 0x1A34E7C VA: 0x1A34E7C Slot: 27
	public override bool SetStatus(uint[] claimedProgress) { }

	// RVA: 0x1A35010 Offset: 0x1A35010 VA: 0x1A35010 Slot: 29
	public override void Clear() { }

	// RVA: 0x1A350A8 Offset: 0x1A350A8 VA: 0x1A350A8
	public uint <>iFixBaseProxy_get_id() { }

	// RVA: 0x1A35100 Offset: 0x1A35100 VA: 0x1A35100
	public uint <>iFixBaseProxy_get_MaxProgress() { }

	// RVA: 0x1A35158 Offset: 0x1A35158 VA: 0x1A35158
	public UIModelWL26SYS.Status <>iFixBaseProxy_get_status() { }

	// RVA: 0x1A351B0 Offset: 0x1A351B0 VA: 0x1A351B0
	public int <>iFixBaseProxy_SetProgress(uint P0) { }

	// RVA: 0x1A351B4 Offset: 0x1A351B4 VA: 0x1A351B4
	public bool <>iFixBaseProxy_SetStatus(uint[] P0) { }

	// RVA: 0x1A3526C Offset: 0x1A3526C VA: 0x1A3526C
	public void <>iFixBaseProxy_Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 15632
{

	// Fields
	public UIModelWL26SYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x1A298F8 Offset: 0x1A298F8 VA: 0x1A298F8
	public void .ctor() { }

	// RVA: 0x1A352C4 Offset: 0x1A352C4 VA: 0x1A352C4
	internal void <RequestSetting>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 15633
{

	// Fields
	public UIModelWL26SYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x1A29BD0 Offset: 0x1A29BD0 VA: 0x1A29BD0
	public void .ctor() { }

	// RVA: 0x1A35390 Offset: 0x1A35390 VA: 0x1A35390
	internal void <RequestInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 15634
{

	// Fields
	public UIModelWL26SYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x1A29BD8 Offset: 0x1A29BD8 VA: 0x1A29BD8
	public void .ctor() { }

	// RVA: 0x1A3548C Offset: 0x1A3548C VA: 0x1A3548C
	internal void <RequestClaimProgressReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 15635
{

	// Fields
	public UIModelWL26SYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x1A29E94 Offset: 0x1A29E94 VA: 0x1A29E94
	public void .ctor() { }

	// RVA: 0x1A35688 Offset: 0x1A35688 VA: 0x1A35688
	internal void <RequestRedDot>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass43_0 // TypeDefIndex: 15636
{

	// Fields
	public UIModelWL26SYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x1A2A210 Offset: 0x1A2A210 VA: 0x1A2A210
	public void .ctor() { }

	// RVA: 0x1A357A8 Offset: 0x1A357A8 VA: 0x1A357A8
	internal void <RequestConsumeToken>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 15637
{

	// Fields
	public UIModelWL26SYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x1A2A960 Offset: 0x1A2A960 VA: 0x1A2A960
	public void .ctor() { }

	// RVA: 0x1A35A8C Offset: 0x1A35A8C VA: 0x1A35A8C
	internal void <RequestFriendInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_0 // TypeDefIndex: 15638
{

	// Fields
	public UIModelWL26SYS <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x1A2AE08 Offset: 0x1A2AE08 VA: 0x1A2AE08
	public void .ctor() { }

	// RVA: 0x1A35BAC Offset: 0x1A35BAC VA: 0x1A35BAC
	internal void <RequestSendGoldenDice>b__0(HttpErrorCode errorCode, object res) { }
}
