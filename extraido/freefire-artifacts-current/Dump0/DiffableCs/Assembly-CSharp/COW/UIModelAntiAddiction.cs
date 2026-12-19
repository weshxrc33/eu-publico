// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelAntiAddiction : UIBaseModel // TypeDefIndex: 25324
{

	// Fields
	public const uint PropID_BR_AgeAuthInfoUpdated = 2;
	public const uint PropID_BR_GuardianInfoUpdated = 4;
	public const uint PropID_BR_ApplyBindingGuardianListUpdated = 8;
	public const uint PropID_BR_ApplyBindingGuardianResult = 16;
	public const uint PropID_BR_AcceptBindingGuardianResult = 32;
	public const uint PropID_BR_RefuseBindingGuardianResult = 64;
	public const uint PropID_BR_ApplyUnBindingGuardianResult = 128;
	public const uint PropID_BR_CancelApplyUnBindingGuardianResult = 256;
	public const uint PropID_BR_ChildUnbindNtf = 512;
	public const uint PropID_BR_GuardianUnbindNtf = 1024;
	public const uint PropID_BR_GuardianAcceptApplyNtf = 2048;
	public const uint PropID_BR_GuardianRefuseApplyNtf = 4096;
	public const uint PropID_BR_ParentalControlNtf = 8192;
	public const uint PropID_BR_ParentalControlTimeLimitNtf = 16384;
	public const uint PropID_BR_ParentalControlTextChatNtf = 32768;
	public const uint PropID_BR_ParentalControlVoiceChatNtf = 65536;
	public const uint PropID_BR_OtherAccountAgeAuthInfoUpdated = 131072;
	public const uint PropID_BR_HistorySecondsUpdated = 262144;
	public const uint PropID_BR_FriendAntiAddictionInfoUpdated = 524288;
	public const uint PropID_BR_ChildApplyBindNtf = 1048576;
	public const uint PropID_BR_GuardianBindInfoUpdated = 2097152;
	public const uint PropID_BR_CancelApplyBindingGuardianResult = 4194304;
	public const uint PropID_BR_ChildCancelApplyBindNtf = 8388608;
	public const uint PropID_BR_ClearAccountAgeAuthInfoResult = 16777216;
	public const uint PropID_TR_MsdkGuardianStateUpdated = 33554432;
	public const string DEBUG_BR_KEY = "DebugBR";
	private bool m_CanAutoTaskAddictWndPopup; // 0x1C
	private bool m_IsAntiAddictActivated; // 0x1D
	private bool m_UGCOfflineTimeSwitch; // 0x1E
	private bool m_IsChooseAgeActivated; // 0x1F
	private bool m_IsChooseAgeVerifyActivated; // 0x20
	private bool m_IsBan; // 0x21
	private string m_AntiAddictBanCDN; // 0x28
	private string m_AntiAddictWarnCDN; // 0x30
	private uint m_UnbanTime; // 0x38
	private bool m_IsCanSkip; // 0x3C
	private string m_AddicticMessage; // 0x40
	private string m_AddicticBanMessage; // 0x48
	private EAntiAddiction.TotalTimeBanMode m_AddicticBanMode; // 0x50
	private List<PhoneNumControlDesc> m_PhoneNumberDescs; // 0x58
	private bool m_LobbyTimeSiwtch; // 0x60
	private bool m_IsBeKickedWndShowing; // 0x61
	private bool m_IsTimeLimitKickOutRequesting; // 0x62
	private readonly string TODAY_SEND_VERIFICATION_TIMES; // 0x68
	private uint m_DailyResetHour; // 0x70
	private int m_TodaySendVerificationTimes; // 0x74
	private uint m_SendCodeTimesDayLimit; // 0x78
	private uint m_SendLogDelaycall; // 0x7C
	private const string DEFAULT_ADULT_AGE = "17";
	private string m_AdultAge; // 0x80
	private bool m_Age18LogoSwitchDataLoaded; // 0x88
	private Dictionary<string, AntiAddiction18LogoSwitchData> m_Age18LogoSwitchIPRegionData; // 0x90
	private Dictionary<string, AntiAddiction18LogoSwitchData> m_Age18LogoSwitchLockRegionData; // 0x98
	private bool m_IsEuNonTRScope; // 0xA0
	private string m_BindPhoneStr; // 0xA8
	private ulong m_NextCheckPhoneTime; // 0xB0
	private ulong m_CheckPhoneCD; // 0xB8
	private List<DailyRechargeLimitDesc> m_DailyRechargeLimitDesc; // 0xC0
	private uint m_TopUpLimit; // 0xC8
	private AntiAddictionCommonConfigDesc m_AntiAddictionCommonConfigDesc; // 0xD0
	private List<AntiAddictionAgeConfigDesc> m_AntiAddictionAgeConfigDescs; // 0xD8
	private List<AntiAddictionConfigDesc> m_AntiAddictionConfigDescs; // 0xE0
	private EAntiAddiction.AntiAddictionType m_AntiAddictionType; // 0xE8
	private EAntiAddiction.PlayTimeResetType m_PlayTimeResetType; // 0xEC
	private List<uint> m_CachedAgeIndexList; // 0xF0
	private const string TR_IP_COUNTRY = "TR";
	private const string TR_POLICY_REGION = "TR";
	private AntiAddictionAgeAuthInfo m_AgeAuthInfo; // 0xF8
	private bool m_TRSettingAgeAuthSyncPending; // 0x100
	private uint m_TRSettingAgeAuthSyncRequestVersion; // 0x104
	private BindingGuardianInfo m_GuardianInfo; // 0x108
	private ProtoAccountApplyBindInfo m_GuardianApplyBindInfo; // 0x110
	private ProtoAccountApplyUnbindInfo m_GuardianApplyUnbindInfo; // 0x118
	private List<BindingGuardianInfo> m_ApplyBindingGuardianList; // 0x120
	private List<ulong> m_GuardianBoundChildrenIds; // 0x128
	private bool m_HasRequestedGuardianBindInfo; // 0x130
	private bool m_ApplyUnbindGuardianInFlight; // 0x131
	private HashSet<ulong> m_NewMinorRequestsFromTcp; // 0x138
	private WaitingResponseHandler m_BindingGuardianWaitingResponse; // 0x140
	private const string BINDING_GUARDIAN_WAITING_KEY = "BindingGuardianRequest_{0}";
	private Dictionary<ulong, AntiAddictionAgeAuthInfo> m_OtherAccountAgeAuthInfoCache; // 0x148
	private Dictionary<ulong, AccountGuardianSettingInfo> m_OtherAccountGuardianSettingCache; // 0x150
	private HashSet<ulong> m_OtherAccountAntiAddictionQueried; // 0x158
	private ulong m_LastQueriedFriendId; // 0x160
	private AccountGuardianSettingInfo m_GuardianSettingInfo; // 0x168
	private uint m_HistorySeconds; // 0x170
	private long m_HistorySecondsFetchTimestamp; // 0x178
	private long m_InGameStartTimestamp; // 0x180
	private long m_InGameAccumulatedSinceLastFetch; // 0x188
	private const int FETCH_ANTI_ADDICTION_INFO_CD = 600;
	private long m_LastFetchAntiAddictionInfoTime; // 0x190
	private WaitingResponseHandler m_GetAntiAddictionInfoWaitingResponse; // 0x198
	private Dictionary<ulong, UIModelAntiAddiction.PlayerBRInfo> m_PlayerBRInfoCache; // 0x1A0
	private const int RESET_HOUR = 4;
	private const int BACKEND_RESET_SYNC_SECONDS = 10;
	private bool m_MsdkHasBoundGuardian; // 0x1A8
	private Nullable<uint> m_MsdkGuardianBindRequestContextVersion; // 0x1AC
	private const string KEY_BR_ANTI_ADDICTION_OFFLINE_BAN_UNBAN_TIME = "AntiAddiction_BR_OfflineBan_UnbanTime";
	private uint m_OfflineModePlayTimeSeconds; // 0x1B4
	private long m_OfflineModeSaveTimestamp; // 0x1B8
	private EAntiAddiction.PlayTimeResetType m_OfflineModeSavedResetType; // 0x1C0
	private const string KEY_OFFLINE_PLAY_TIME = "AntiAddiction_OfflineMode_PlayTime";
	private const string KEY_OFFLINE_LAST_TIMESTAMP = "AntiAddiction_OfflineMode_LastTimestamp";
	private const string KEY_OFFLINE_RESET_TYPE = "AntiAddiction_OfflineMode_ResetType";

	// Properties
	public bool CanAutoTaskAddictWndPopup { get; set; }
	public string AdultAge { get; set; }
	public bool IsAntiAddictActivated { get; set; }
	public bool IsChooseAgeVerifyActivated { get; set; }
	public bool IsChooseAgeActivated { get; set; }
	public bool IsBan { get; set; }
	public string AntiAddictBanCDN { get; set; }
	public string AntiAddictWarnCDN { get; set; }
	public uint UnbanTime { get; set; }
	public bool IsCanSkip { get; set; }
	public string AddicticMessage { get; set; }
	public string AddicticBanMessage { get; set; }
	public EAntiAddiction.TotalTimeBanMode AddicticBanMode { get; set; }
	public bool LobbyTimeSwitch { get; set; }
	public bool IsBeKickedWndShowing { get; set; }
	public int TodaySendCodeTimes { get; set; }
	public uint SendCodeTimesDayLimit { get; set; }
	public ulong NextBindPhoneSendVerifyCodeTime { get; set; }
	public string BindPhoneStr { get; set; }
	public ulong NextCheckPhoneTime { get; set; }
	public ulong CheckPhoneCD { get; set; }
	public uint TopUpLimit { get; }
	public ulong LastQueriedFriendId { get; }
	public uint HistorySeconds { get; }

	// Methods

	// RVA: 0x463BFD8 Offset: 0x463BFD8 VA: 0x463BFD8
	public bool get_CanAutoTaskAddictWndPopup() { }

	// RVA: 0x463C030 Offset: 0x463C030 VA: 0x463C030
	public void set_CanAutoTaskAddictWndPopup(bool value) { }

	// RVA: 0x463C090 Offset: 0x463C090 VA: 0x463C090
	public string get_AdultAge() { }

	// RVA: 0x463C0F0 Offset: 0x463C0F0 VA: 0x463C0F0
	public void set_AdultAge(string value) { }

	// RVA: 0x463C160 Offset: 0x463C160 VA: 0x463C160
	public bool get_IsAntiAddictActivated() { }

	// RVA: 0x463C1B8 Offset: 0x463C1B8 VA: 0x463C1B8
	public void set_IsAntiAddictActivated(bool value) { }

	// RVA: 0x463C220 Offset: 0x463C220 VA: 0x463C220
	public bool IsUGCOfflineTimeEnabled() { }

	// RVA: 0x463C280 Offset: 0x463C280 VA: 0x463C280
	public bool get_IsChooseAgeVerifyActivated() { }

	// RVA: 0x463C3B8 Offset: 0x463C3B8 VA: 0x463C3B8
	public void set_IsChooseAgeVerifyActivated(bool value) { }

	// RVA: 0x463C308 Offset: 0x463C308 VA: 0x463C308
	public bool get_IsChooseAgeActivated() { }

	// RVA: 0x463C420 Offset: 0x463C420 VA: 0x463C420
	public void set_IsChooseAgeActivated(bool value) { }

	// RVA: 0x463C488 Offset: 0x463C488 VA: 0x463C488
	public bool get_IsBan() { }

	// RVA: 0x463C4E0 Offset: 0x463C4E0 VA: 0x463C4E0
	public void set_IsBan(bool value) { }

	// RVA: 0x463C540 Offset: 0x463C540 VA: 0x463C540
	public string get_AntiAddictBanCDN() { }

	// RVA: 0x463C5A0 Offset: 0x463C5A0 VA: 0x463C5A0
	public void set_AntiAddictBanCDN(string value) { }

	// RVA: 0x463C610 Offset: 0x463C610 VA: 0x463C610
	public string get_AntiAddictWarnCDN() { }

	// RVA: 0x463C670 Offset: 0x463C670 VA: 0x463C670
	public void set_AntiAddictWarnCDN(string value) { }

	// RVA: 0x463C6E0 Offset: 0x463C6E0 VA: 0x463C6E0
	public uint get_UnbanTime() { }

	// RVA: 0x463C738 Offset: 0x463C738 VA: 0x463C738
	public void set_UnbanTime(uint value) { }

	// RVA: 0x463C798 Offset: 0x463C798 VA: 0x463C798
	public bool get_IsCanSkip() { }

	// RVA: 0x463C7F8 Offset: 0x463C7F8 VA: 0x463C7F8
	public void set_IsCanSkip(bool value) { }

	// RVA: 0x463C860 Offset: 0x463C860 VA: 0x463C860
	public string get_AddicticMessage() { }

	// RVA: 0x463C8B8 Offset: 0x463C8B8 VA: 0x463C8B8
	public void set_AddicticMessage(string value) { }

	// RVA: 0x463C920 Offset: 0x463C920 VA: 0x463C920
	public string get_AddicticBanMessage() { }

	// RVA: 0x463C978 Offset: 0x463C978 VA: 0x463C978
	public void set_AddicticBanMessage(string value) { }

	// RVA: 0x463C9E0 Offset: 0x463C9E0 VA: 0x463C9E0
	public EAntiAddiction.TotalTimeBanMode get_AddicticBanMode() { }

	// RVA: 0x463CA38 Offset: 0x463CA38 VA: 0x463CA38
	public void set_AddicticBanMode(EAntiAddiction.TotalTimeBanMode value) { }

	// RVA: 0x463CA98 Offset: 0x463CA98 VA: 0x463CA98
	public bool get_LobbyTimeSwitch() { }

	// RVA: 0x463CAF8 Offset: 0x463CAF8 VA: 0x463CAF8
	public void set_LobbyTimeSwitch(bool value) { }

	// RVA: 0x463CB60 Offset: 0x463CB60 VA: 0x463CB60
	public bool get_IsBeKickedWndShowing() { }

	// RVA: 0x463CBB8 Offset: 0x463CBB8 VA: 0x463CBB8
	public void set_IsBeKickedWndShowing(bool value) { }

	// RVA: 0x463CC18 Offset: 0x463CC18 VA: 0x463CC18
	public int get_TodaySendCodeTimes() { }

	// RVA: 0x463CC78 Offset: 0x463CC78 VA: 0x463CC78
	public void set_TodaySendCodeTimes(int value) { }

	// RVA: 0x463CCE0 Offset: 0x463CCE0 VA: 0x463CCE0
	public uint get_SendCodeTimesDayLimit() { }

	// RVA: 0x463CD40 Offset: 0x463CD40 VA: 0x463CD40
	public void set_SendCodeTimesDayLimit(uint value) { }

	// RVA: 0x463CDA8 Offset: 0x463CDA8 VA: 0x463CDA8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x463CE08 Offset: 0x463CE08 VA: 0x463CE08
	public bool TryGetLoginAge18Logo(string ipRegion, out string cdnUrl) { }

	// RVA: 0x463D188 Offset: 0x463D188 VA: 0x463D188
	public bool TryGetLoginAge18LogoByLockRegion(string lockRegion, out string cdnUrl) { }

	// RVA: 0x463D398 Offset: 0x463D398 VA: 0x463D398
	public bool TryGetUGCOfflineLobbyAge18Logo(string lockRegion, out string cdnUrl) { }

	// RVA: 0x463D4AC Offset: 0x463D4AC VA: 0x463D4AC
	public bool TryGetUGCOfflineInGameAge18Logo(string lockRegion, out string cdnUrl) { }

	// RVA: 0x463D5B8 Offset: 0x463D5B8 VA: 0x463D5B8
	public bool TryGetLobbyAge18Logo(string lockRegion, out string cdnUrl) { }

	// RVA: 0x463D6CC Offset: 0x463D6CC VA: 0x463D6CC
	public bool TryGetInGameAge18Logo(string lockRegion, out string cdnUrl) { }

	// RVA: 0x463D7D8 Offset: 0x463D7D8 VA: 0x463D7D8
	public bool TryGetEndMatchAge18Logo(string lockRegion, out string cdnUrl) { }

	// RVA: 0x463CF1C Offset: 0x463CF1C VA: 0x463CF1C
	private bool TryGetAge18LogoSwitchByIPRegion(string ipRegion, out AntiAddiction18LogoSwitchData data) { }

	// RVA: 0x463D29C Offset: 0x463D29C VA: 0x463D29C
	private bool TryGetAge18LogoSwitchByLockRegion(string lockRegion, out AntiAddiction18LogoSwitchData data) { }

	// RVA: 0x463D020 Offset: 0x463D020 VA: 0x463D020
	private bool TryGetAge18LogoSwitchResult(bool switchOn, string cdnConfig, bool requireCDN, out string cdnUrl) { }

	// RVA: 0x463D8EC Offset: 0x463D8EC VA: 0x463D8EC
	private void LoadAge18LogoSwitchData() { }

	// RVA: 0x463DCA4 Offset: 0x463DCA4 VA: 0x463DCA4
	public void UpdateAntiAddictByDesc(CSAntiAddictionSwitchDescRes res) { }

	// RVA: 0x463F758 Offset: 0x463F758 VA: 0x463F758
	public bool IsEuNonTRScope() { }

	// RVA: 0x463E4D0 Offset: 0x463E4D0 VA: 0x463E4D0
	private bool TryEnterEuNonTRCommunicationScope(CSAntiAddictionSwitchDescRes res) { }

	// RVA: 0x463EBC8 Offset: 0x463EBC8 VA: 0x463EBC8
	private void ParseFFISpecificFields(AntiAddictionSwitchDesc switchDesc, CSAntiAddictionSwitchDescRes res) { }

	// RVA: 0x463E8A8 Offset: 0x463E8A8 VA: 0x463E8A8
	private void ParseParentalControlFields(CSAntiAddictionSwitchDescRes res) { }

	// RVA: 0x463F818 Offset: 0x463F818 VA: 0x463F818
	private void CacheAgeIndexList() { }

	// RVA: 0x463E134 Offset: 0x463E134 VA: 0x463E134
	private void DebugFFI() { }

	// RVA: 0x463F9A4 Offset: 0x463F9A4 VA: 0x463F9A4
	public ulong get_NextBindPhoneSendVerifyCodeTime() { }

	// RVA: 0x463FA94 Offset: 0x463FA94 VA: 0x463FA94
	public void set_NextBindPhoneSendVerifyCodeTime(ulong value) { }

	// RVA: 0x463FB84 Offset: 0x463FB84 VA: 0x463FB84
	public string get_BindPhoneStr() { }

	// RVA: 0x463FBE4 Offset: 0x463FBE4 VA: 0x463FBE4
	public void set_BindPhoneStr(string value) { }

	// RVA: 0x463FC4C Offset: 0x463FC4C VA: 0x463FC4C
	public ulong get_NextCheckPhoneTime() { }

	// RVA: 0x463FCAC Offset: 0x463FCAC VA: 0x463FCAC
	public void set_NextCheckPhoneTime(ulong value) { }

	// RVA: 0x463F7B0 Offset: 0x463F7B0 VA: 0x463F7B0
	public void set_CheckPhoneCD(ulong value) { }

	// RVA: 0x463FD0C Offset: 0x463FD0C VA: 0x463FD0C
	public ulong get_CheckPhoneCD() { }

	// RVA: 0x463FD64 Offset: 0x463FD64 VA: 0x463FD64
	public void SetAntiAddictionAgeState(EAntiAddiction.AgeState age, Action onFinish, bool isFirst = false) { }

	// RVA: 0x464006C Offset: 0x464006C VA: 0x464006C
	public void UpdateAntiAddictionSmsOtpCoolDown() { }

	// RVA: 0x4640248 Offset: 0x4640248 VA: 0x4640248
	public List<PhoneNumControlDesc> GetPhoneNumDescs() { }

	// RVA: 0x46402A8 Offset: 0x46402A8 VA: 0x46402A8
	public uint get_TopUpLimit() { }

	// RVA: 0x463F078 Offset: 0x463F078 VA: 0x463F078
	public void ProcessTopUpLimit() { }

	// RVA: 0x4640340 Offset: 0x4640340 VA: 0x4640340
	private void ClearTopUpLimit() { }

	// RVA: 0x46404C0 Offset: 0x46404C0 VA: 0x46404C0
	public string GenerateRemindContent(string hintString, uint playTime) { }

	// RVA: 0x464067C Offset: 0x464067C VA: 0x464067C
	public string GenerateBanRemindContent(string hintString, uint playTime, uint unBanTime) { }

	// RVA: 0x4640A60 Offset: 0x4640A60 VA: 0x4640A60 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4641078 Offset: 0x4641078 VA: 0x4641078
	public void SetMobileNumberBindInfo(SDKOTP.MobileNumberBindInfo info) { }

	// RVA: 0x46411C8 Offset: 0x46411C8 VA: 0x46411C8
	public void LoadTodaySendCodeTimes() { }

	// RVA: 0x4641618 Offset: 0x4641618 VA: 0x4641618
	public void SetTodaySendCodeTimes() { }

	// RVA: 0x46417C0 Offset: 0x46417C0 VA: 0x46417C0
	public bool IsSendCodeLimit() { }

	// RVA: 0x4641870 Offset: 0x4641870 VA: 0x4641870
	public bool CheckTodaySendCodeTimesReachLimit() { }

	// RVA: 0x4641968 Offset: 0x4641968 VA: 0x4641968
	public uint TodayRemainSendCodeTimes() { }

	// RVA: 0x4641444 Offset: 0x4641444 VA: 0x4641444
	public int GetNextHourTimeStamp() { }

	// RVA: 0x463E7E8 Offset: 0x463E7E8 VA: 0x463E7E8
	public bool IsBRAntiAddiction() { }

	// RVA: 0x463E848 Offset: 0x463E848 VA: 0x463E848
	public bool IsTRAntiAddiction() { }

	// RVA: 0x4641A64 Offset: 0x4641A64 VA: 0x4641A64
	public bool IsTRCommunicationScope() { }

	// RVA: 0x4641B60 Offset: 0x4641B60 VA: 0x4641B60
	public string GetPolicyRegion() { }

	// RVA: 0x4641C48 Offset: 0x4641C48 VA: 0x4641C48
	public bool IsPersistentRestrictionAfterHit() { }

	// RVA: 0x4641D10 Offset: 0x4641D10 VA: 0x4641D10
	public string GetMsdkIpRegion() { }

	// RVA: 0x4641DE0 Offset: 0x4641DE0 VA: 0x4641DE0
	public string GetMsdkVerificationRegion() { }

	// RVA: 0x4641E94 Offset: 0x4641E94 VA: 0x4641E94
	public void DebugSetAntiAddictionType(EAntiAddiction.AntiAddictionType type) { }

	// RVA: 0x46421C8 Offset: 0x46421C8 VA: 0x46421C8
	public void DebugSetPersistentRestrictionAfterHit(bool enabled) { }

	// RVA: 0x46423F8 Offset: 0x46423F8 VA: 0x46423F8
	public void DebugSetEuNonTRScope(bool euNonTR, uint ageIndex) { }

	// RVA: 0x463EB68 Offset: 0x463EB68 VA: 0x463EB68
	public bool IsFFIAntiAddiction() { }

	// RVA: 0x463E474 Offset: 0x463E474 VA: 0x463E474
	private void DebugBR() { }

	// RVA: 0x4642724 Offset: 0x4642724 VA: 0x4642724
	public bool IsBRBeforeLogin() { }

	// RVA: 0x46428F8 Offset: 0x46428F8 VA: 0x46428F8
	public bool IsTRBeforeLogin() { }

	// RVA: 0x4642AFC Offset: 0x4642AFC VA: 0x4642AFC
	public uint GetLogMaxAdultsLimit() { }

	// RVA: 0x463EAF0 Offset: 0x463EAF0 VA: 0x463EAF0
	public uint GetLogIntervalSeconds() { }

	// RVA: 0x4642B6C Offset: 0x4642B6C VA: 0x4642B6C
	public bool IsAgeResetAllowed() { }

	// RVA: 0x4642BD0 Offset: 0x4642BD0 VA: 0x4642BD0
	public bool IsAgeResetSwitchEnabled() { }

	// RVA: 0x4642C3C Offset: 0x4642C3C VA: 0x4642C3C
	public bool CanResetAgeByConfig() { }

	// RVA: 0x4642DB0 Offset: 0x4642DB0 VA: 0x4642DB0
	public string GetAgeResetCooldownErrorText() { }

	// RVA: 0x46433C0 Offset: 0x46433C0 VA: 0x46433C0
	public void UpdateAgeAuthInfo(AntiAddictionAgeAuthInfo ageAuthInfo) { }

	// RVA: 0x46437DC Offset: 0x46437DC VA: 0x46437DC
	private void CancelMinorReportLogIfAdult() { }

	// RVA: 0x4643A30 Offset: 0x4643A30 VA: 0x4643A30
	public bool CheckAntiAddictionNeedLoginAgeVerify(ref bool forceShow) { }

	// RVA: 0x4643EC8 Offset: 0x4643EC8 VA: 0x4643EC8
	public bool IsNewAgeVerifyFlowEnabled() { }

	// RVA: 0x4643F90 Offset: 0x4643F90 VA: 0x4643F90
	public bool IsPlatformAgeVerifySupported() { }

	// RVA: 0x4644010 Offset: 0x4644010 VA: 0x4644010
	public bool IsPlatformAgeVerifyPriority() { }

	// RVA: 0x4644074 Offset: 0x4644074 VA: 0x4644074
	public uint GetPlatformVerifyFailStrategy() { }

	// RVA: 0x46440E4 Offset: 0x46440E4 VA: 0x46440E4
	public bool IsAgeVerifyRetryEnabled() { }

	// RVA: 0x4644168 Offset: 0x4644168 VA: 0x4644168
	public uint GetMaxAgeVerifyRetryCount() { }

	// RVA: 0x46441D8 Offset: 0x46441D8 VA: 0x46441D8
	public EAntiAddiction.AgeState GetAgeState() { }

	// RVA: 0x4644424 Offset: 0x4644424 VA: 0x4644424
	public EAntiAddiction.AgeState GetAgeStateWithTreatAs() { }

	// RVA: 0x464457C Offset: 0x464457C VA: 0x464457C
	public bool HasCompletedAgeAuth() { }

	// RVA: 0x4644680 Offset: 0x4644680 VA: 0x4644680
	public EAntiAddiction.AuthState GetAuthState() { }

	// RVA: 0x46446F0 Offset: 0x46446F0 VA: 0x46446F0
	public string GetAgeType() { }

	// RVA: 0x4644790 Offset: 0x4644790 VA: 0x4644790
	public AntiAddictionAgeAuthInfo GetAgeAuthInfo() { }

	// RVA: 0x46447E8 Offset: 0x46447E8 VA: 0x46447E8
	public bool CanSyncAgeInSetting() { }

	// RVA: 0x4643100 Offset: 0x4643100 VA: 0x4643100
	public ulong GetNextSyncAgeTime() { }

	// RVA: 0x464304C Offset: 0x464304C VA: 0x464304C
	public bool IsSyncAgeInCooldown() { }

	// RVA: 0x4644C08 Offset: 0x4644C08 VA: 0x4644C08
	public bool CanReAuthInSetting() { }

	// RVA: 0x464325C Offset: 0x464325C VA: 0x464325C
	public ulong GetNextReAuthTime() { }

	// RVA: 0x4645034 Offset: 0x4645034 VA: 0x4645034
	public bool IsReAuthInCooldown() { }

	// RVA: 0x46450E8 Offset: 0x46450E8 VA: 0x46450E8
	public void RequestAntiAddictionVerifyAge(bool playerRefresh, bool isBeforeLogin, bool isOnlyGetVerificationInfo = false, bool reauth = false, bool showAgeUpdatedTips = true) { }

	// RVA: 0x46458A8 Offset: 0x46458A8 VA: 0x46458A8
	public void RequestFriendAntiAddictionInfo(ulong friendId) { }

	// RVA: 0x464531C Offset: 0x464531C VA: 0x464531C
	public void RequestUpdateAgeAuthInfo(bool playerRefresh, bool isBeforeLogin, bool needWait = false, bool isOnlyGetVerificationInfo = false, bool reauth = false, bool showAgeUpdatedTips = true) { }

	// RVA: 0x46442F0 Offset: 0x46442F0 VA: 0x46442F0
	private EAntiAddiction.AgeState AgeTypeToAgeState(string ageType) { }

	// RVA: 0x4645D08 Offset: 0x4645D08 VA: 0x4645D08
	public AntiAddictionAgeConfigDesc GetConfigByAgeType(string ageType) { }

	// RVA: 0x4645E2C Offset: 0x4645E2C VA: 0x4645E2C
	private void CacheOtherAccountAgeAuthInfo(ulong accountId, AntiAddictionAgeAuthInfo info) { }

	// RVA: 0x464608C Offset: 0x464608C VA: 0x464608C
	private void CacheOtherAccountGuardianSetting(ulong accountId, AccountGuardianSettingInfo setting) { }

	// RVA: 0x4646154 Offset: 0x4646154 VA: 0x4646154
	public AccountGuardianSettingInfo GetCachedOtherAccountGuardianSetting(ulong accountId) { }

	// RVA: 0x464623C Offset: 0x464623C VA: 0x464623C
	public ulong get_LastQueriedFriendId() { }

	// RVA: 0x464629C Offset: 0x464629C VA: 0x464629C
	public AntiAddictionAgeAuthInfo GetCachedOtherAccountAgeAuthInfo(ulong accountId) { }

	// RVA: 0x464637C Offset: 0x464637C VA: 0x464637C
	public bool HasQueriedOtherAccountAntiAddictionInfo(ulong accountId) { }

	// RVA: 0x464643C Offset: 0x464643C VA: 0x464643C
	public void InvalidateEmptyOtherAccountAntiAddictionQueryResult(ulong accountId) { }

	// RVA: 0x4646580 Offset: 0x4646580 VA: 0x4646580
	public bool CanBeGuardianByAgeType(string ageType) { }

	// RVA: 0x46466C8 Offset: 0x46466C8 VA: 0x46466C8
	public void RequestGetAntiAddictionInfoWhenTimeReset() { }

	// RVA: 0x4646C08 Offset: 0x4646C08 VA: 0x4646C08
	public void RequestAccountGuardianInfo() { }

	// RVA: 0x4646ECC Offset: 0x4646ECC VA: 0x4646ECC
	public void RequestApplyBindingGuardian(ulong guardianAccountId, BindingGuardianInfo guardianInfo) { }

	// RVA: 0x46472D0 Offset: 0x46472D0 VA: 0x46472D0
	public void RequestCancelApplyBindGuardian() { }

	// RVA: 0x46476A4 Offset: 0x46476A4 VA: 0x46476A4
	public void RequestClearAccountAgeAuthInfo() { }

	// RVA: 0x4647998 Offset: 0x4647998 VA: 0x4647998
	public void RequestApplyUnBindGuardian(bool realUnbind) { }

	// RVA: 0x4647FB0 Offset: 0x4647FB0 VA: 0x4647FB0
	public void CancelRequestApplyUnBindGuardian() { }

	// RVA: 0x46483B8 Offset: 0x46483B8 VA: 0x46483B8
	public void RequestApplyBindingGuardianList() { }

	// RVA: 0x4648628 Offset: 0x4648628 VA: 0x4648628
	public void RequestGuardianGetBindInfo() { }

	// RVA: 0x4648A0C Offset: 0x4648A0C VA: 0x4648A0C
	public void RequestAcceptBindingGuardian(ulong minorAccountId) { }

	// RVA: 0x4648E80 Offset: 0x4648E80 VA: 0x4648E80
	public void RequestRefuseBindingGuardian(ulong minorAccountId) { }

	// RVA: 0x46492F4 Offset: 0x46492F4 VA: 0x46492F4
	public BindingGuardianInfo GetGuardianInfo() { }

	// RVA: 0x4649354 Offset: 0x4649354 VA: 0x4649354
	public ProtoAccountApplyBindInfo GetGuardianApplyBindInfo() { }

	// RVA: 0x46493B4 Offset: 0x46493B4 VA: 0x46493B4
	public ProtoAccountApplyUnbindInfo GetGuardianApplyUnbindInfo() { }

	// RVA: 0x4649414 Offset: 0x4649414 VA: 0x4649414
	public uint GetUnbindCoolDownTime() { }

	// RVA: 0x464948C Offset: 0x464948C VA: 0x464948C
	public uint GetUnbindCoolDownTimeMinutes() { }

	// RVA: 0x464950C Offset: 0x464950C VA: 0x464950C
	public ulong GetUnbindCoolDownRemainingTime() { }

	// RVA: 0x4649640 Offset: 0x4649640 VA: 0x4649640
	public uint GetTwiceBindCoolDownTime() { }

	// RVA: 0x46496B8 Offset: 0x46496B8 VA: 0x46496B8
	public bool IsInTwiceBindCoolDown() { }

	// RVA: 0x4649724 Offset: 0x4649724 VA: 0x4649724
	public ulong GetTwiceBindCoolDownRemainingTime() { }

	// RVA: 0x4649864 Offset: 0x4649864 VA: 0x4649864
	public uint GetApplyBindAutoRefuseTime() { }

	// RVA: 0x46498DC Offset: 0x46498DC VA: 0x46498DC
	public string GetWebLink() { }

	// RVA: 0x4649988 Offset: 0x4649988 VA: 0x4649988
	public bool IsApplyBindExpired() { }

	// RVA: 0x4649AB4 Offset: 0x4649AB4 VA: 0x4649AB4
	public bool ClearExpiredApplyBindInfo() { }

	// RVA: 0x4647F30 Offset: 0x4647F30 VA: 0x4647F30
	public bool CheckHasGuardian() { }

	// RVA: 0x4649D38 Offset: 0x4649D38 VA: 0x4649D38
	public bool IsApplyingGuardian() { }

	// RVA: 0x4649DC8 Offset: 0x4649DC8 VA: 0x4649DC8
	public bool GetCanBeGuardian() { }

	// RVA: 0x46439D8 Offset: 0x46439D8 VA: 0x46439D8
	public bool IsAdult() { }

	// RVA: 0x4649F90 Offset: 0x4649F90 VA: 0x4649F90
	public bool IsMinor() { }

	// RVA: 0x4649FF0 Offset: 0x4649FF0 VA: 0x4649FF0
	public bool ShouldShowBRUnverifiedPlayTimeLimitBlock() { }

	// RVA: 0x464A35C Offset: 0x464A35C VA: 0x464A35C
	public bool ShouldShowTRParentalControlBlock() { }

	// RVA: 0x464A4AC Offset: 0x464A4AC VA: 0x464A4AC
	public bool ShouldShowTRUnverifiedPlayTimeLimitBlock() { }

	// RVA: 0x464A5B8 Offset: 0x464A5B8 VA: 0x464A5B8
	public bool CanBindGuardian() { }

	// RVA: 0x464A72C Offset: 0x464A72C VA: 0x464A72C
	public bool ShouldShowPlayTimeTag() { }

	// RVA: 0x464A800 Offset: 0x464A800 VA: 0x464A800
	public List<BindingGuardianInfo> GetPendingBindingGuardianList() { }

	// RVA: 0x464A860 Offset: 0x464A860 VA: 0x464A860
	public int GetGuardianBoundChildrenCount() { }

	// RVA: 0x464A8E8 Offset: 0x464A8E8 VA: 0x464A8E8
	public uint get_HistorySeconds() { }

	// RVA: 0x464A948 Offset: 0x464A948 VA: 0x464A948
	public void UpdateHistorySeconds(uint historySeconds) { }

	// RVA: 0x464AB50 Offset: 0x464AB50 VA: 0x464AB50
	private void SyncHistoryToAntiAddicCache(uint historySeconds, long historyUpdateTs) { }

	// RVA: 0x464AC28 Offset: 0x464AC28 VA: 0x464AC28
	private void SyncTRAgeAuthInfoToCache() { }

	// RVA: 0x464AE08 Offset: 0x464AE08 VA: 0x464AE08
	public int GetCurrentPlayedTimeMinutes() { }

	// RVA: 0x464AF8C Offset: 0x464AF8C VA: 0x464AF8C
	public void NotifyEnterLobby() { }

	// RVA: 0x464B258 Offset: 0x464B258 VA: 0x464B258
	public void NotifyLeaveLobby() { }

	// RVA: 0x464B5E4 Offset: 0x464B5E4 VA: 0x464B5E4
	private bool IsGameModeExcludedFromPlayTimeTracking() { }

	// RVA: 0x464B690 Offset: 0x464B690 VA: 0x464B690
	public int GetRemainingPlayTimeMinutes() { }

	// RVA: 0x464B828 Offset: 0x464B828 VA: 0x464B828
	public int GetTotalPlayTimeLimitMinutes() { }

	// RVA: 0x464B8A8 Offset: 0x464B8A8 VA: 0x464B8A8
	public void UpdateGuardianSettingInfo(AccountGuardianSettingInfo settingInfo) { }

	// RVA: 0x464B9A0 Offset: 0x464B9A0 VA: 0x464B9A0
	public bool IsTimeLimitSettingInit() { }

	// RVA: 0x464BA14 Offset: 0x464BA14 VA: 0x464BA14
	public bool IsTimeLimitUnlimited() { }

	// RVA: 0x464B730 Offset: 0x464B730 VA: 0x464B730
	public long GetPlayableTimeLimitSeconds() { }

	// RVA: 0x464A1BC Offset: 0x464A1BC VA: 0x464A1BC
	public long GetDefaultPlayableTimeLimitSeconds() { }

	// RVA: 0x464BAF8 Offset: 0x464BAF8 VA: 0x464BAF8
	public AntiAddictionConfigDesc GetCurrentAgeStateConfig() { }

	// RVA: 0x464BC28 Offset: 0x464BC28 VA: 0x464BC28
	public AntiAddictionConfigDesc GetAgeStateConfigByAgeType(string ageType) { }

	// RVA: 0x464BDD8 Offset: 0x464BDD8 VA: 0x464BDD8
	public AntiAddictionConfigDesc GetAgeStateConfig(EAntiAddiction.AgeState ageState) { }

	// RVA: 0x464BF00 Offset: 0x464BF00 VA: 0x464BF00
	public int GetRemainingPlayTimeFromHint(ulong playTime) { }

	// RVA: 0x464BF80 Offset: 0x464BF80 VA: 0x464BF80
	private bool IsUnverifiedPlayer(AntiAddictionAgeAuthInfo info) { }

	// RVA: 0x464A0FC Offset: 0x464A0FC VA: 0x464A0FC
	public bool IsSelfUnverified() { }

	// RVA: 0x464C00C Offset: 0x464C00C VA: 0x464C00C
	public bool isSelfVerifing() { }

	// RVA: 0x464C08C Offset: 0x464C08C VA: 0x464C08C
	private bool IsUnverifiedCommsEnabled() { }

	// RVA: 0x464C0F0 Offset: 0x464C0F0 VA: 0x464C0F0
	private string GetAgeTypeByAgeIndex(uint ageIndex) { }

	// RVA: 0x464C1E8 Offset: 0x464C1E8 VA: 0x464C1E8
	public bool IsAdultByAgeType(string ageType) { }

	// RVA: 0x464BC98 Offset: 0x464BC98 VA: 0x464BC98
	private EAntiAddiction.AgeState GetAgeStateFromAgeType(string ageType) { }

	// RVA: 0x464C24C Offset: 0x464C24C VA: 0x464C24C
	private bool CanMinorChatWithAdults(AccountGuardianTextChatSetting textSetting, AccountGuardianVoiceChatSetting voiceSetting, bool isVoiceChat, string minorAgeType, ulong targetAccountId = 0) { }

	// RVA: 0x464C6A4 Offset: 0x464C6A4 VA: 0x464C6A4
	private bool CanMinorChatWithMinors(AccountGuardianTextChatSetting textSetting, AccountGuardianVoiceChatSetting voiceSetting, bool isVoiceChat, string minorAgeType, ulong targetAccountId, string targetMinorAgeType, out bool isTargetInUidWhitelist) { }

	// RVA: 0x464C5A4 Offset: 0x464C5A4 VA: 0x464C5A4
	private bool IsAgeStateAdult(EAntiAddiction.AgeState ageState) { }

	// RVA: 0x464C91C Offset: 0x464C91C VA: 0x464C91C
	private bool IsAgeGroupInSwitchList(uint[] switchList, uint ageGroupIndex) { }

	// RVA: 0x464C4F0 Offset: 0x464C4F0 VA: 0x464C4F0
	private bool IsAnyAdultAgeGroupInList(uint[] switchList) { }

	[IDTag(1)]
	// RVA: 0x4645F1C Offset: 0x4645F1C VA: 0x4645F1C
	private static bool IsMissingAgeAuthRecord(AntiAddictionAgeAuthInfo info) { }

	[IDTag(2)]
	// RVA: 0x464C9D0 Offset: 0x464C9D0 VA: 0x464C9D0
	private static bool IsMissingAgeAuthRecord(AntiAddictionAgeAuthInfo info) { }

	// RVA: 0x4645FD4 Offset: 0x4645FD4 VA: 0x4645FD4
	private static bool IsMissingFriendAgeAuthRecord(AntiAddictionAgeAuthInfo info) { }

	[IDTag(0)]
	// RVA: 0x464CA80 Offset: 0x464CA80 VA: 0x464CA80
	private static bool IsMissingAgeAuthRecord(JIGDCKPCMFL info) { }

	// RVA: 0x464CB10 Offset: 0x464CB10 VA: 0x464CB10
	private EAntiAddiction.AgeState GetTRAgeState(AntiAddictionAgeAuthInfo info) { }

	// RVA: 0x464CCA4 Offset: 0x464CCA4 VA: 0x464CCA4
	private EAntiAddiction.AgeState GetSelfTRAgeState() { }

	// RVA: 0x464CD7C Offset: 0x464CD7C VA: 0x464CD7C
	private ulong GetSelfAccountId() { }

	// RVA: 0x464CC34 Offset: 0x464CC34 VA: 0x464CC34
	private EAntiAddiction.AgeState GetTRVerifyingAgeState() { }

	// RVA: 0x46426B4 Offset: 0x46426B4 VA: 0x46426B4
	public EAntiAddiction.AgeState GetEuNonTRAgeState() { }

	[IDTag(0)]
	// RVA: 0x464CE44 Offset: 0x464CE44 VA: 0x464CE44
	public string GetEffectiveAgeType(AntiAddictionAgeAuthInfo info) { }

	[IDTag(1)]
	// RVA: 0x464CFEC Offset: 0x464CFEC VA: 0x464CFEC
	public string GetEffectiveAgeType(AntiAddictionAgeAuthInfo info) { }

	// RVA: 0x464D07C Offset: 0x464D07C VA: 0x464D07C
	public string GetSelfEffectiveAgeType() { }

	// RVA: 0x464CED4 Offset: 0x464CED4 VA: 0x464CED4
	private string ResolveMissingAgeType(bool infoMissing) { }

	// RVA: 0x464D15C Offset: 0x464D15C VA: 0x464D15C
	private GuardianChatSetting GetGuardianChatSetting(AccountGuardianTextChatSetting textSetting, AccountGuardianVoiceChatSetting voiceSetting, bool isVoiceChat, out bool settingInit) { }

	// RVA: 0x464D238 Offset: 0x464D238 VA: 0x464D238
	private bool TryGetTRSwitchList(EAntiAddiction.AgeState ageState, bool isVoiceChat, out uint[] switchList) { }

	// RVA: 0x464D318 Offset: 0x464D318 VA: 0x464D318
	private bool IsTRCommunicationAllowedBy(EAntiAddiction.AgeState ownerAgeState, AccountGuardianTextChatSetting textSetting, AccountGuardianVoiceChatSetting voiceSetting, bool isVoiceChat, EAntiAddiction.AgeState otherAgeState, ulong otherAccountId, out bool isOtherInUidWhitelist) { }

	// RVA: 0x464D580 Offset: 0x464D580 VA: 0x464D580
	private bool CanChatWithTR(AntiAddictionAgeAuthInfo targetInfo, AccountGuardianTextChatSetting targetTextSetting, AccountGuardianVoiceChatSetting targetVoiceSetting, bool isVoiceChat, ulong targetAccountId, ref ChatRestrictionReason restrictionReason) { }

	// RVA: 0x464D73C Offset: 0x464D73C VA: 0x464D73C
	private bool CanChatInPublicChannelTR() { }

	[IDTag(1)]
	// RVA: 0x464DA10 Offset: 0x464DA10 VA: 0x464DA10
	public bool CanTextChatWith(AntiAddictionAgeAuthInfo targetInfo, AccountGuardianTextChatSetting targetTextSetting, ref ChatRestrictionReason restrictionReason) { }

	[IDTag(0)]
	// RVA: 0x464DAA8 Offset: 0x464DAA8 VA: 0x464DAA8
	public bool CanTextChatWith(AntiAddictionAgeAuthInfo targetInfo, AccountGuardianTextChatSetting targetTextSetting, ulong targetAccountId, ref ChatRestrictionReason restrictionReason) { }

	[IDTag(1)]
	// RVA: 0x464DFA8 Offset: 0x464DFA8 VA: 0x464DFA8
	public bool CanTextChatWithTcp(AntiAddictionAgeAuthInfo targetInfo, GuardianTextChatSetting targetTextSetting, ref ChatRestrictionReason restrictionReason) { }

	[IDTag(0)]
	// RVA: 0x464E048 Offset: 0x464E048 VA: 0x464E048
	public bool CanTextChatWithTcp(AntiAddictionAgeAuthInfo targetInfo, GuardianTextChatSetting targetTextSetting, ulong targetAccountId, ref ChatRestrictionReason restrictionReason) { }

	// RVA: 0x464E298 Offset: 0x464E298 VA: 0x464E298
	public bool CanChatInPublicChannel() { }

	// RVA: 0x464D8C0 Offset: 0x464D8C0 VA: 0x464D8C0
	private bool IsAllAgeGroupsInWhitelist(uint[] whitelist) { }

	// RVA: 0x464E4FC Offset: 0x464E4FC VA: 0x464E4FC
	public bool CanTextChatWithInMatch(ulong targetAccountId) { }

	[IDTag(2)]
	// RVA: 0x464E858 Offset: 0x464E858 VA: 0x464E858
	public bool CanVoiceChatWith(AntiAddictionAgeAuthInfo targetInfo, AccountGuardianVoiceChatSetting targetVoiceSetting, ref ChatRestrictionReason restrictionReason) { }

	[IDTag(0)]
	// RVA: 0x464E8F0 Offset: 0x464E8F0 VA: 0x464E8F0
	public bool CanVoiceChatWith(AntiAddictionAgeAuthInfo targetInfo, AccountGuardianVoiceChatSetting targetVoiceSetting, ulong targetAccountId, ref ChatRestrictionReason restrictionReason) { }

	[IDTag(1)]
	// RVA: 0x464EE00 Offset: 0x464EE00 VA: 0x464EE00
	public bool CanVoiceChatWithTcp(AntiAddictionAgeAuthInfo targetInfo, GuardianVoiceChatSetting targetVoiceSetting, ref ChatRestrictionReason restrictionReason) { }

	[IDTag(0)]
	// RVA: 0x464EEA0 Offset: 0x464EEA0 VA: 0x464EEA0
	public bool CanVoiceChatWithTcp(AntiAddictionAgeAuthInfo targetInfo, GuardianVoiceChatSetting targetVoiceSetting, ulong targetAccountId, ref ChatRestrictionReason restrictionReason) { }

	[IDTag(3)]
	// RVA: 0x464F0F0 Offset: 0x464F0F0 VA: 0x464F0F0
	public bool CanVoiceChatWith(JIGDCKPCMFL targetInfo, GFKLEBHDMNP targetVoiceSetting, ref ChatRestrictionReason restrictionReason) { }

	[IDTag(1)]
	// RVA: 0x464F190 Offset: 0x464F190 VA: 0x464F190
	public bool CanVoiceChatWith(JIGDCKPCMFL targetInfo, GFKLEBHDMNP targetVoiceSetting, ulong targetAccountId, ref ChatRestrictionReason restrictionReason) { }

	// RVA: 0x464F4A4 Offset: 0x464F4A4 VA: 0x464F4A4
	public void CheckAndApplyVoiceRestrictionInMatch(ulong playerUserId, JIGDCKPCMFL authInfo, GFKLEBHDMNP voiceChatSetting, MBPKCJJNBOL textChatSetting, string nickname) { }

	[IDTag(1)]
	// RVA: 0x464FC74 Offset: 0x464FC74 VA: 0x464FC74
	public AntiAddictionAgeAuthInfo PickAuthInfo(AntiAddictionAgeAuthInfo brAuthInfo, AntiAddictionAgeAuthInfo trAuthInfo) { }

	// RVA: 0x464FD14 Offset: 0x464FD14 VA: 0x464FD14
	public bool HasRestrictedRoomTextChatPlayer(List<RoomPlayerInfo> players, ref ChatRestrictionReason restrictionReason, ref string restrictedNickname) { }

	[IDTag(0)]
	// RVA: 0x464FE8C Offset: 0x464FE8C VA: 0x464FE8C
	public JIGDCKPCMFL PickAuthInfo(JIGDCKPCMFL brAuthInfo, JIGDCKPCMFL trAuthInfo) { }

	// RVA: 0x464FF88 Offset: 0x464FF88 VA: 0x464FF88
	public GuardianTextChatSetting PickTextChatSetting(GuardianTextChatSetting brSetting, GuardianTextChatSetting trSetting) { }

	// RVA: 0x4650010 Offset: 0x4650010 VA: 0x4650010
	public void UpdatePlayerInfoCache(ulong accountId, AntiAddictionAgeAuthInfo authInfo, GuardianVoiceChatSetting voiceSetting, GuardianTextChatSetting textSetting, string nickname) { }

	// RVA: 0x464F82C Offset: 0x464F82C VA: 0x464F82C
	public void UpdatePlayerInfoCacheFromMessage(ulong accountId, JIGDCKPCMFL authInfo, GFKLEBHDMNP voiceSetting, MBPKCJJNBOL textSetting, string nickname) { }

	[IDTag(1)]
	// RVA: 0x46502CC Offset: 0x46502CC VA: 0x46502CC
	public bool GetPlayerInfoFromCache(ulong accountId, out AntiAddictionAgeAuthInfo authInfo, out GuardianVoiceChatSetting voiceSetting) { }

	// RVA: 0x4650488 Offset: 0x4650488 VA: 0x4650488
	private bool IsCachedPlayerInfoUsable(AntiAddictionAgeAuthInfo authInfo) { }

	[IDTag(0)]
	// RVA: 0x464E69C Offset: 0x464E69C VA: 0x464E69C
	public bool GetPlayerInfoFromCache(ulong accountId, out AntiAddictionAgeAuthInfo authInfo, out GuardianTextChatSetting textSetting) { }

	[IDTag(2)]
	// RVA: 0x46504FC Offset: 0x46504FC VA: 0x46504FC
	public bool GetPlayerInfoFromCache(ulong accountId, out AntiAddictionAgeAuthInfo authInfo, out GuardianVoiceChatSetting voiceSetting, out string nickname) { }

	// RVA: 0x46506FC Offset: 0x46506FC VA: 0x46506FC
	public static AntiAddictionGuardianSetting ConvertToTcpGuardianSetting(AccountGuardianSettingInfo setting) { }

	// RVA: 0x4650958 Offset: 0x4650958 VA: 0x4650958
	public static GuardianChatSetting ConvertToTcpChatSetting(GuardianChatSetting setting) { }

	// RVA: 0x4650A44 Offset: 0x4650A44 VA: 0x4650A44
	public static AntiAddictionAgeAuthInfo ConvertToTcpAuthInfo(AntiAddictionAgeAuthInfo authInfo) { }

	// RVA: 0x4650B14 Offset: 0x4650B14 VA: 0x4650B14
	public AntiAddictionAgeAuthInfo GetSelfTcpAuthInfo() { }

	// RVA: 0x4650BF8 Offset: 0x4650BF8 VA: 0x4650BF8
	public GuardianTextChatSetting GetSelfTcpTextChatSetting() { }

	// RVA: 0x4650D64 Offset: 0x4650D64 VA: 0x4650D64
	public void OnTcpChildUnbindNtf(AntiAddictionUnbindNtf ntf) { }

	// RVA: 0x4651060 Offset: 0x4651060 VA: 0x4651060
	public void OnTcpGuardianUnbindNtf(AntiAddictionUnbindNtf ntf) { }

	// RVA: 0x46517DC Offset: 0x46517DC VA: 0x46517DC
	public void OnTcpGuardianAcceptApplyNtf(AntiAddictionApplyBindResNtf ntf) { }

	// RVA: 0x4651AC8 Offset: 0x4651AC8 VA: 0x4651AC8
	public void OnTcpGuardianRefuseApplyNtf(AntiAddictionApplyBindResNtf ntf) { }

	// RVA: 0x4651D2C Offset: 0x4651D2C VA: 0x4651D2C
	public void OnTcpChildApplyBindNtf(AntiAddictionApplyBindNtf ntf) { }

	// RVA: 0x4651FF0 Offset: 0x4651FF0 VA: 0x4651FF0
	public void OnTcpChildCancelApplyBindNtf(AntiAddictionApplyBindNtf ntf) { }

	// RVA: 0x4652520 Offset: 0x4652520 VA: 0x4652520
	public void OnTcpParentalControlNtf(AntiAddictionGuardianSetting tcpSetting) { }

	// RVA: 0x465158C Offset: 0x465158C VA: 0x465158C
	private void UpdateAntiAddictionHistoryAndResendTcp() { }

	// RVA: 0x4652DA8 Offset: 0x4652DA8 VA: 0x4652DA8
	public void OnTcpUnbindResetNtf(AntiAddictionUnbindResetNtf ntf) { }

	// RVA: 0x46516CC Offset: 0x46516CC VA: 0x46516CC
	private void RefreshTRVoiceRestrictions() { }

	// RVA: 0x465283C Offset: 0x465283C VA: 0x465283C
	private void UpdateGuardianSettingFromTcp(AntiAddictionGuardianSetting tcpSetting) { }

	// RVA: 0x4653244 Offset: 0x4653244 VA: 0x4653244
	private int GetResetHour() { }

	[IDTag(1)]
	// RVA: 0x46532B4 Offset: 0x46532B4 VA: 0x46532B4
	public bool HasPassedResetTime(ulong lastTimestamp) { }

	[IDTag(0)]
	// RVA: 0x4646B30 Offset: 0x4646B30 VA: 0x4646B30
	public bool HasPassedResetTime(ulong lastTimestamp, ulong currentTimestamp) { }

	// RVA: 0x4653370 Offset: 0x4653370 VA: 0x4653370
	private bool HasPassedDailyReset(ulong lastTimestamp, ulong currentTimestamp) { }

	// RVA: 0x46535A4 Offset: 0x46535A4 VA: 0x46535A4
	private bool HasPassedWeeklyReset(ulong lastTimestamp, ulong currentTimestamp) { }

	// RVA: 0x46537C4 Offset: 0x46537C4 VA: 0x46537C4
	private DateTime GetNextWeeklyResetTime(DateTime time) { }

	// RVA: 0x46536B4 Offset: 0x46536B4 VA: 0x46536B4
	private bool HasPassedMonthlyReset(ulong lastTimestamp, ulong currentTimestamp) { }

	// RVA: 0x4653A94 Offset: 0x4653A94 VA: 0x4653A94
	private DateTime GetNextMonthlyResetTime(DateTime time) { }

	// RVA: 0x4653C28 Offset: 0x4653C28 VA: 0x4653C28
	public EAntiAddiction.AuthState ConvertVerificationStatusToAuthState(VerificationStatus status, bool skipped) { }

	// RVA: 0x4653DB8 Offset: 0x4653DB8 VA: 0x4653DB8
	public void UpdateAgeAuthInfoFromMsdkVerification(VerificationStatus verificationStatus, string ageGroup, bool skipped, bool isManual, bool isBeforeLogin = false, bool playerRefresh = false, bool isOK = true, bool isOnlyGetVerificationInfo = false, bool reauth = false) { }

	// RVA: 0x4654728 Offset: 0x4654728 VA: 0x4654728
	public bool HasMsdkBoundGuardian() { }

	// RVA: 0x464A674 Offset: 0x464A674 VA: 0x464A674
	public bool NeedBindMsdkGuardianEmail() { }

	// RVA: 0x46513DC Offset: 0x46513DC VA: 0x46513DC
	public void UpdateMsdkGuardianBoundState(bool hasBoundGuardian) { }

	// RVA: 0x4654780 Offset: 0x4654780 VA: 0x4654780
	public bool TryBindTRGuardianEmail() { }

	// RVA: 0x4654B38 Offset: 0x4654B38 VA: 0x4654B38
	public void CheckMsdkPolicyRegion(string policyRegion) { }

	// RVA: 0x4654D10 Offset: 0x4654D10 VA: 0x4654D10
	public void SaveAntiAddictionBanForOffline(ulong unbanTime) { }

	// RVA: 0x4654EE0 Offset: 0x4654EE0 VA: 0x4654EE0
	public bool IsAntiAddictionBannedForOffline() { }

	// RVA: 0x4655014 Offset: 0x4655014 VA: 0x4655014
	public void ClearAntiAddictionBanForOffline() { }

	// RVA: 0x46550D8 Offset: 0x46550D8 VA: 0x46550D8
	public bool CheckAndShowAntiAddictionBanPopupForOffline() { }

	// RVA: 0x4655414 Offset: 0x4655414 VA: 0x4655414
	public void KickOutForTimeLimit(string ffiBanMessage) { }

	// RVA: 0x46557CC Offset: 0x46557CC VA: 0x46557CC
	private void ShowTimeLimitKickPopup(bool isFFI, string title, string info, Action onConfirm) { }

	// RVA: 0x4655C84 Offset: 0x4655C84 VA: 0x4655C84
	public void LoadOfflineModePlayTime() { }

	// RVA: 0x465616C Offset: 0x465616C VA: 0x465616C
	private bool HasPassedResetTimeWithType(ulong lastTimestamp, EAntiAddiction.PlayTimeResetType resetType) { }

	// RVA: 0x4656290 Offset: 0x4656290 VA: 0x4656290
	public void AutoSaveOfflineModePlayTime(uint currentGameTimeSeconds) { }

	// RVA: 0x4656570 Offset: 0x4656570 VA: 0x4656570
	public void RequestReportOfflineUGCPlayTime() { }

	// RVA: 0x4656E20 Offset: 0x4656E20 VA: 0x4656E20
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4657384 Offset: 0x4657384 VA: 0x4657384
	private void <RequestAccountGuardianInfo>b__240_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4657488 Offset: 0x4657488 VA: 0x4657488
	private void <RequestCancelApplyBindGuardian>b__242_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x465757C Offset: 0x465757C VA: 0x465757C
	private void <RequestClearAccountAgeAuthInfo>b__243_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4657868 Offset: 0x4657868 VA: 0x4657868
	private void <CancelRequestApplyUnBindGuardian>b__245_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4657994 Offset: 0x4657994 VA: 0x4657994
	private void <RequestApplyBindingGuardianList>b__246_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4657A78 Offset: 0x4657A78 VA: 0x4657A78
	private void <RequestGuardianGetBindInfo>b__247_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4657C9C Offset: 0x4657C9C VA: 0x4657C9C
	private void <RequestReportOfflineUGCPlayTime>b__410_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4657DCC Offset: 0x4657DCC VA: 0x4657DCC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PlayerBRInfo // TypeDefIndex: 25311
{

	// Fields
	public AntiAddictionAgeAuthInfo authInfo; // 0x10
	public GuardianVoiceChatSetting voiceSetting; // 0x18
	public GuardianTextChatSetting textSetting; // 0x20
	public string nickname; // 0x28

	// Methods

	// RVA: 0x465D94C Offset: 0x465D94C VA: 0x465D94C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25312
{

	// Fields
	public static readonly UIModelAntiAddiction.<>c <>9; // 0x0
	public static Action <>9__117_0; // 0x8

	// Methods

	// RVA: 0x465D954 Offset: 0x465D954 VA: 0x465D954
	private static void .cctor() { }

	// RVA: 0x465D9B8 Offset: 0x465D9B8 VA: 0x465D9B8
	public void .ctor() { }

	// RVA: 0x465D9C0 Offset: 0x465D9C0 VA: 0x465D9C0
	internal void <UpdateAntiAddictByDesc>b__117_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass140_0 // TypeDefIndex: 25313
{

	// Fields
	public EAntiAddiction.AgeState age; // 0x10
	public Action onFinish; // 0x18
	public bool isFirst; // 0x20

	// Methods

	// RVA: 0x465DA40 Offset: 0x465DA40 VA: 0x465DA40
	public void .ctor() { }

	// RVA: 0x465DA48 Offset: 0x465DA48 VA: 0x465DA48
	internal void <SetAntiAddictionAgeState>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass212_0 // TypeDefIndex: 25314
{

	// Fields
	public ulong friendId; // 0x10
	public UIModelAntiAddiction <>4__this; // 0x18

	// Methods

	// RVA: 0x465DB9C Offset: 0x465DB9C VA: 0x465DB9C
	public void .ctor() { }

	// RVA: 0x465DBA4 Offset: 0x465DBA4 VA: 0x465DBA4
	internal void <RequestFriendAntiAddictionInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass213_0 // TypeDefIndex: 25315
{

	// Fields
	public bool trackTRSettingSync; // 0x10
	public uint trSettingSyncRequestVersion; // 0x14
	public UIModelAntiAddiction <>4__this; // 0x18
	public bool isOnlyGetVerificationInfo; // 0x20
	public bool isBeforeLogin; // 0x21
	public bool needWait; // 0x22
	public bool showAgeUpdatedTips; // 0x23

	// Methods

	// RVA: 0x465DE78 Offset: 0x465DE78 VA: 0x465DE78
	public void .ctor() { }

	// RVA: 0x465DE80 Offset: 0x465DE80 VA: 0x465DE80
	internal void <RequestUpdateAgeAuthInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass239_0 // TypeDefIndex: 25316
{

	// Fields
	public UIModelAntiAddiction <>4__this; // 0x10
	public string requestId; // 0x18

	// Methods

	// RVA: 0x465E240 Offset: 0x465E240 VA: 0x465E240
	public void .ctor() { }

	// RVA: 0x465E248 Offset: 0x465E248 VA: 0x465E248
	internal void <RequestGetAntiAddictionInfoWhenTimeReset>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass241_0 // TypeDefIndex: 25317
{

	// Fields
	public UIModelAntiAddiction <>4__this; // 0x10
	public BindingGuardianInfo guardianInfo; // 0x18

	// Methods

	// RVA: 0x465E464 Offset: 0x465E464 VA: 0x465E464
	public void .ctor() { }

	// RVA: 0x465E46C Offset: 0x465E46C VA: 0x465E46C
	internal void <RequestApplyBindingGuardian>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass244_0 // TypeDefIndex: 25318
{

	// Fields
	public UIModelAntiAddiction <>4__this; // 0x10
	public bool realUnbind; // 0x18
	public bool isTR; // 0x19

	// Methods

	// RVA: 0x465E5F8 Offset: 0x465E5F8 VA: 0x465E5F8
	public void .ctor() { }

	// RVA: 0x465E600 Offset: 0x465E600 VA: 0x465E600
	internal void <RequestApplyUnBindGuardian>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass248_0 // TypeDefIndex: 25319
{

	// Fields
	public UIModelAntiAddiction <>4__this; // 0x10
	public string waitingKey; // 0x18
	public ulong minorAccountId; // 0x20
	public Predicate<BindingGuardianInfo> <>9__1; // 0x28

	// Methods

	// RVA: 0x465E79C Offset: 0x465E79C VA: 0x465E79C
	public void .ctor() { }

	// RVA: 0x465E7A4 Offset: 0x465E7A4 VA: 0x465E7A4
	internal void <RequestAcceptBindingGuardian>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x465EB44 Offset: 0x465EB44 VA: 0x465EB44
	internal bool <RequestAcceptBindingGuardian>b__1(BindingGuardianInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass249_0 // TypeDefIndex: 25320
{

	// Fields
	public UIModelAntiAddiction <>4__this; // 0x10
	public string waitingKey; // 0x18
	public ulong minorAccountId; // 0x20
	public Predicate<BindingGuardianInfo> <>9__1; // 0x28

	// Methods

	// RVA: 0x465EB68 Offset: 0x465EB68 VA: 0x465EB68
	public void .ctor() { }

	// RVA: 0x465EB70 Offset: 0x465EB70 VA: 0x465EB70
	internal void <RequestRefuseBindingGuardian>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x465ECE8 Offset: 0x465ECE8 VA: 0x465ECE8
	internal bool <RequestRefuseBindingGuardian>b__1(BindingGuardianInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass369_0 // TypeDefIndex: 25321
{

	// Fields
	public AntiAddictionApplyBindNtf ntf; // 0x10

	// Methods

	// RVA: 0x465ED0C Offset: 0x465ED0C VA: 0x465ED0C
	public void .ctor() { }

	// RVA: 0x465ED14 Offset: 0x465ED14 VA: 0x465ED14
	internal bool <OnTcpChildCancelApplyBindNtf>b__0(BindingGuardianInfo info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass392_0 // TypeDefIndex: 25322
{

	// Fields
	public UIModelAntiAddiction <>4__this; // 0x10
	public uint settingVerificationInfoRequestContextVersion; // 0x18
	public UIModelLogin loginModel; // 0x20

	// Methods

	// RVA: 0x465ED44 Offset: 0x465ED44 VA: 0x465ED44
	public void .ctor() { }

	// RVA: 0x465ED4C Offset: 0x465ED4C VA: 0x465ED4C
	internal void <TryBindTRGuardianEmail>b__0(MSDKResult result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass399_0 // TypeDefIndex: 25323
{

	// Fields
	public UIModelAntiAddiction <>4__this; // 0x10
	public bool isFFI; // 0x18
	public string title; // 0x20
	public string info; // 0x28
	public string ffiBanMessage; // 0x30
	public Action <>9__2; // 0x38

	// Methods

	// RVA: 0x465F04C Offset: 0x465F04C VA: 0x465F04C
	public void .ctor() { }

	// RVA: 0x465F054 Offset: 0x465F054 VA: 0x465F054
	internal void <KickOutForTimeLimit>b__0() { }

	// RVA: 0x465F080 Offset: 0x465F080 VA: 0x465F080
	internal void <KickOutForTimeLimit>b__1() { }

	// RVA: 0x465F158 Offset: 0x465F158 VA: 0x465F158
	internal void <KickOutForTimeLimit>b__2() { }
}
