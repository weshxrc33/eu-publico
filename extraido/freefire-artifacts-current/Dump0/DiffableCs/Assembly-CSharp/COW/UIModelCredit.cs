// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelCredit : UIBaseModel // TypeDefIndex: 25751
{

	// Fields
	public const uint PropID_GetCreditScoreChangeFinish = 1;
	public const uint PropID_ClaimCreditScoreWeeklyRewards = 2;
	public const uint PropID_CreditPunishMentUpdate = 8;
	public const uint PropID_CreditScoreUpdate = 16;
	public const uint PropID_CreditReportAndPenalty = 32;
	public const uint PropID_CreditScoreDescReady = 64;
	public const uint PropID_CreditPunishOtherInfoUpdate = 128;
	public const uint PropID_CustomRoomCreditVoiceState = 256;
	private CSGetCreditScoreDescRes m_CreditScoreDesc; // 0x20
	private CSGetCreditScoreInfoRes m_CreditScoreInfo; // 0x28
	private List<CreditReportInfo> m_CreditReportList; // 0x30
	private List<CreditPenaltyInfo> m_CreditPenzaltyList; // 0x38
	private List<CreditCompensationInfo> m_CreditCompensationList; // 0x40
	private List<CreditAutoReportDesc> m_CreditAutoReportList; // 0x48
	private Dictionary<uint, CreditPenaltyDesc> m_CreditPenaltyDescDict; // 0x50
	private Dictionary<uint, CreditPunishOtherInfo> m_CreditPunishOtherInfoDict; // 0x58
	private Dictionary<object, CreditPunishOtherInfo> m_GameModeBanMatchInfoDict; // 0x60
	private Dictionary<ulong, CreditBehaviorMuteData> m_CreditBehaviorMuteDataDict; // 0x68
	private Dictionary<uint, string> m_CreditPenaltyTypeToNameKeyDict; // 0x70
	private bool m_IsShowAfkWnd; // 0x78
	public bool IsFirstLogin; // 0x79
	public uint CurCreditScore; // 0x7C
	public int CreditDeltScore; // 0x80
	public long TimeStamp; // 0x88
	private string CreditPenaltyBanTeam; // 0x90
	private string CreditPenaltyBanTeamRank; // 0x98
	private string CreditPenaltyBanTeamRankReset; // 0xA0
	private string CreditPenaltyBanAccount; // 0xA8
	private string CreditReportReviewing; // 0xB0
	private string CreditReportDone; // 0xB8
	private string CreditReportFail; // 0xC0
	private string CreditReportFailSystemPriority; // 0xC8
	private string CreditReportTypeCheat; // 0xD0
	private string CreditReportTypeEnvironment; // 0xD8
	private string CreditReportTypeVoiceReport; // 0xE0
	private string CreditPenaltyBanAccountTeamRankAndReset; // 0xE8
	private string CreditPenaltyBanAccountTeam; // 0xF0
	private string CreditPenaltyBanGameVoice; // 0xF8
	private string ReportHistoryTimeStamp; // 0x100
	private string PenzaltyHistoryTimeStamp; // 0x108
	private string CompensationHistoryTimeStamp; // 0x110
	private const string ReadReportIdsKeyPrefix = "ReadReportFeedbackReportIds_";
	private const string ReadCompensationTsKeyPrefix = "ReadReportFeedbackCompTs_";
	private HashSet<ulong> m_ReadReportIds; // 0x118
	private HashSet<ulong> m_ReadCompensationTs; // 0x120
	private readonly Dictionary<ulong, UIModelCredit.CustomRoomCreditVoiceState> m_CustomRoomCreditVoiceStates; // 0x128
	private ulong m_CustomRoomCreditVoiceRoomId; // 0x130

	// Properties
	public bool IsShowAFKWnd { get; set; }

	// Methods

	// RVA: 0x47B1BA8 Offset: 0x47B1BA8 VA: 0x47B1BA8
	public bool get_IsShowAFKWnd() { }

	// RVA: 0x47B1C08 Offset: 0x47B1C08 VA: 0x47B1C08
	public void set_IsShowAFKWnd(bool value) { }

	// RVA: 0x47B1C70 Offset: 0x47B1C70 VA: 0x47B1C70 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x47B1CD0 Offset: 0x47B1CD0 VA: 0x47B1CD0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x47B1FB4 Offset: 0x47B1FB4 VA: 0x47B1FB4
	public CSGetCreditScoreDescRes GetCreditScoreDesc() { }

	// RVA: 0x47B200C Offset: 0x47B200C VA: 0x47B200C
	public CSGetCreditScoreInfoRes GetCreditScoreInfo() { }

	// RVA: 0x47B2064 Offset: 0x47B2064 VA: 0x47B2064
	public List<CreditReportInfo> GetCreditReportList() { }

	// RVA: 0x47B20BC Offset: 0x47B20BC VA: 0x47B20BC
	public List<CreditReportInfo> GetSecurityCenterReportList() { }

	// RVA: 0x47B2448 Offset: 0x47B2448 VA: 0x47B2448
	public List<CreditPenaltyInfo> GetCreditPenzaltyList() { }

	// RVA: 0x47B24A8 Offset: 0x47B24A8 VA: 0x47B24A8
	public List<CreditCompensationInfo> GetCreditCompensationList() { }

	// RVA: 0x47B2508 Offset: 0x47B2508 VA: 0x47B2508
	public bool GetCreditSwitch() { }

	// RVA: 0x47B2574 Offset: 0x47B2574 VA: 0x47B2574
	public CreditReduceDesc GetCreditReduceDescByRuleID(uint ruleID) { }

	// RVA: 0x47B276C Offset: 0x47B276C VA: 0x47B276C
	public string GetCreditReportState(ReportScheduleType StateType, uint reportType) { }

	// RVA: 0x47B2888 Offset: 0x47B2888 VA: 0x47B2888
	public string GetCreditReportType(uint reportType) { }

	// RVA: 0x47B2978 Offset: 0x47B2978 VA: 0x47B2978
	public string GetCreditPenaltyNameByPunishType(uint punish_type) { }

	// RVA: 0x47B2A7C Offset: 0x47B2A7C VA: 0x47B2A7C
	private void ProcessCreditPenaltyDesc(CSGetCreditScoreDescRes descRes) { }

	// RVA: 0x47B2D68 Offset: 0x47B2D68 VA: 0x47B2D68
	public bool IsNewReportHistory() { }

	// RVA: 0x47B2E84 Offset: 0x47B2E84 VA: 0x47B2E84
	public bool IsNewPenzaltyHistory() { }

	// RVA: 0x47B2F9C Offset: 0x47B2F9C VA: 0x47B2F9C
	public bool IsNewCompensationHistory() { }

	// RVA: 0x47B30B4 Offset: 0x47B30B4 VA: 0x47B30B4
	public void SetReportHistoryReportTimeStamp() { }

	// RVA: 0x47B31EC Offset: 0x47B31EC VA: 0x47B31EC
	public void SetPenzaltyHistoryUpdateTimeStamp() { }

	// RVA: 0x47B32E0 Offset: 0x47B32E0 VA: 0x47B32E0
	public void SetCompensationHistoryTimeStamp() { }

	// RVA: 0x47B33D4 Offset: 0x47B33D4 VA: 0x47B33D4
	public bool AntiHackNeedRedPoint() { }

	// RVA: 0x47B345C Offset: 0x47B345C VA: 0x47B345C
	public void ClearAllAntiHackRedPoints() { }

	// RVA: 0x47B358C Offset: 0x47B358C VA: 0x47B358C
	public void InjectReportFeedbackToGameAssist() { }

	// RVA: 0x47B4284 Offset: 0x47B4284 VA: 0x47B4284
	public void MarkReportFeedbackRead(bool markReport, bool markCompensation) { }

	// RVA: 0x47B3D84 Offset: 0x47B3D84 VA: 0x47B3D84
	private void EnsureReadReportIdsLoaded() { }

	// RVA: 0x47B3E14 Offset: 0x47B3E14 VA: 0x47B3E14
	private void EnsureReadCompensationTsLoaded() { }

	// RVA: 0x47B48C4 Offset: 0x47B48C4 VA: 0x47B48C4
	private HashSet<ulong> LoadReadIdSet(string key) { }

	// RVA: 0x47B46F0 Offset: 0x47B46F0 VA: 0x47B46F0
	private void SaveReadReportIds() { }

	// RVA: 0x47B4760 Offset: 0x47B4760 VA: 0x47B4760
	private void SaveReadCompensationTs() { }

	// RVA: 0x47B4BBC Offset: 0x47B4BBC VA: 0x47B4BBC
	private void SaveReadIdSet(string key, HashSet<ulong> set) { }

	// RVA: 0x47B3EE4 Offset: 0x47B3EE4 VA: 0x47B3EE4
	private void PruneReadReportIds(HashSet<ulong> currentIds) { }

	// RVA: 0x47B40B4 Offset: 0x47B40B4 VA: 0x47B40B4
	private void PruneReadCompensationTs(HashSet<ulong> currentTs) { }

	// RVA: 0x47B47D0 Offset: 0x47B47D0 VA: 0x47B47D0
	private string GetReadReportKey() { }

	// RVA: 0x47B4AC8 Offset: 0x47B4AC8 VA: 0x47B4AC8
	private string GetReadCompensationKey() { }

	// RVA: 0x47B4EC0 Offset: 0x47B4EC0 VA: 0x47B4EC0
	public void RequestGetCreditScoreDesc(LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47B50D4 Offset: 0x47B50D4 VA: 0x47B50D4
	public void RequestGetCreditScoreInfo(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47B52F8 Offset: 0x47B52F8 VA: 0x47B52F8
	public void RequestGetCreditScoreChangeInfo() { }

	// RVA: 0x47B54E4 Offset: 0x47B54E4 VA: 0x47B54E4
	public void RequestClaimCreditScoreWeeklyRewards() { }

	// RVA: 0x47B56D0 Offset: 0x47B56D0 VA: 0x47B56D0
	public ECreditScore.SummaryLevel GetCreditLevel() { }

	// RVA: 0x47B5800 Offset: 0x47B5800 VA: 0x47B5800
	public bool IsAccountReported(ulong id, ulong match_id) { }

	// RVA: 0x47B59AC Offset: 0x47B59AC VA: 0x47B59AC
	public void RequestGetCreditReportAndPenzalty(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47B5BAC Offset: 0x47B5BAC VA: 0x47B5BAC
	public void UpdateCredit(uint credit_score, int credit_score_delta, long change_time_stamp) { }

	// RVA: 0x47B5F1C Offset: 0x47B5F1C VA: 0x47B5F1C
	public void RefreshCustomRoomCreditVoice() { }

	// RVA: 0x47B67F0 Offset: 0x47B67F0 VA: 0x47B67F0
	private static bool IsCustomRoomCreditVoiceActive(UIModelCustomRoom room) { }

	// RVA: 0x47B6E84 Offset: 0x47B6E84 VA: 0x47B6E84
	internal bool TryGetCreditBehaviorSummaryLevel(ulong accountId, out ECreditScore.SummaryLevel level) { }

	// RVA: 0x47B6C9C Offset: 0x47B6C9C VA: 0x47B6C9C
	private void ApplyCustomRoomCreditVoice(ulong accountId, UIModelCredit.CustomRoomCreditVoiceState state) { }

	// RVA: 0x47B78DC Offset: 0x47B78DC VA: 0x47B78DC
	public bool IsCustomRoomCreditVoiceVolumeZero(ulong accountId) { }

	// RVA: 0x47B7A10 Offset: 0x47B7A10 VA: 0x47B7A10
	public bool TryHandleCustomRoomCreditVoiceClick(ulong accountId, out string tipsKey) { }

	// RVA: 0x47B6A5C Offset: 0x47B6A5C VA: 0x47B6A5C
	private void ReleaseCustomRoomCreditVoice(ulong accountId, UIModelCredit.CustomRoomCreditVoiceState state) { }

	// RVA: 0x47B68FC Offset: 0x47B68FC VA: 0x47B68FC
	public void ClearCustomRoomCreditVoice() { }

	// RVA: 0x47B1F18 Offset: 0x47B1F18 VA: 0x47B1F18
	public void ClearCreditBehaviorMuteDataDict() { }

	// RVA: 0x47B71C4 Offset: 0x47B71C4 VA: 0x47B71C4
	public void SetCreditBehaviorMuteData(ulong accountId) { }

	// RVA: 0x47B7C88 Offset: 0x47B7C88 VA: 0x47B7C88
	public void RemoveCreditBehaviorMuteData(ulong accountId) { }

	// RVA: 0x47B6BBC Offset: 0x47B6BBC VA: 0x47B6BBC
	public CreditBehaviorMuteData GetCreditBehaviorMuteData(ulong accountId) { }

	// RVA: 0x47B837C Offset: 0x47B837C VA: 0x47B837C
	private void ProcessCreditPunishOtherInfo(List<CreditPunishOtherInfo> creditPunishOtherInfo) { }

	// RVA: 0x47B86B4 Offset: 0x47B86B4 VA: 0x47B86B4
	public void OnPunishOthersNtf(PunishOthersNtf punishOthersNtf) { }

	// RVA: 0x47B88D4 Offset: 0x47B88D4 VA: 0x47B88D4
	public bool CheckIsBeSilenceAndGetEndTime(ref long punishUntil) { }

	// RVA: 0x47B89E0 Offset: 0x47B89E0 VA: 0x47B89E0
	public bool CheckIsBeVoiceDetectionAndGetEndTime(ref long punishUntil) { }

	// RVA: 0x47B8AE4 Offset: 0x47B8AE4 VA: 0x47B8AE4
	public bool CheckIsBeBanMatchModeAndGetEndTime(uint gameMode, ref long punishUntil, uint curMatchMode) { }

	// RVA: 0x47B8C34 Offset: 0x47B8C34 VA: 0x47B8C34
	public void SetSilenceEndTime(long punishUntil) { }

	// RVA: 0x47B8DA4 Offset: 0x47B8DA4 VA: 0x47B8DA4
	public void ProcessCreditAutoReportDesc(CSGetCreditScoreDescRes descRes) { }

	// RVA: 0x47B8F28 Offset: 0x47B8F28 VA: 0x47B8F28
	public List<CreditAutoReportDesc> GetCreditAutoReportDescList() { }

	// RVA: 0x47B8F88 Offset: 0x47B8F88 VA: 0x47B8F88
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x47B93A0 Offset: 0x47B93A0 VA: 0x47B93A0
	private void <RequestGetCreditScoreDesc>b__83_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47B94D0 Offset: 0x47B94D0 VA: 0x47B94D0
	private void <RequestGetCreditScoreInfo>b__84_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47B9634 Offset: 0x47B9634 VA: 0x47B9634
	private void <RequestGetCreditScoreChangeInfo>b__85_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47B9784 Offset: 0x47B9784 VA: 0x47B9784
	private void <RequestClaimCreditScoreWeeklyRewards>b__86_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x47B9908 Offset: 0x47B9908 VA: 0x47B9908
	private void <RequestGetCreditReportAndPenzalty>b__89_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x47B9A20 Offset: 0x47B9A20 VA: 0x47B9A20
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ECreditReportType // TypeDefIndex: 25744
{

	// Fields
	public int value__; // 0x0
	public const UIModelCredit.ECreditReportType None = 0;
	public const UIModelCredit.ECreditReportType CreditReportTypeCheat = 1;
	public const UIModelCredit.ECreditReportType CreditReportTypeEnvironment = 2;
	public const UIModelCredit.ECreditReportType CreditReportTypeVoiceReport = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class CustomRoomCreditVoiceState // TypeDefIndex: 25745
{

	// Fields
	public bool ProfileRequested; // 0x10
	public bool NeedsProfile; // 0x11
	public bool OwnsCreditData; // 0x12
	public bool MutedByCredit; // 0x13
	public bool VolumeZeroByCredit; // 0x14
	public uint PreviousVolume; // 0x18

	// Methods

	// RVA: 0x47B6BB4 Offset: 0x47B6BB4 VA: 0x47B6BB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25746
{

	// Fields
	public static readonly UIModelCredit.<>c <>9; // 0x0
	public static Comparison<CreditAutoReportDesc> <>9__112_0; // 0x8

	// Methods

	// RVA: 0x47B9A28 Offset: 0x47B9A28 VA: 0x47B9A28
	private static void .cctor() { }

	// RVA: 0x47B9A8C Offset: 0x47B9A8C VA: 0x47B9A8C
	public void .ctor() { }

	// RVA: 0x47B9A94 Offset: 0x47B9A94 VA: 0x47B9A94
	internal int <ProcessCreditAutoReportDesc>b__112_0(CreditAutoReportDesc a, CreditAutoReportDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass79_0 // TypeDefIndex: 25747
{

	// Fields
	public HashSet<ulong> currentIds; // 0x10

	// Methods

	// RVA: 0x47B4EB0 Offset: 0x47B4EB0 VA: 0x47B4EB0
	public void .ctor() { }

	// RVA: 0x47B9AC0 Offset: 0x47B9AC0 VA: 0x47B9AC0
	internal bool <PruneReadReportIds>b__0(ulong id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass80_0 // TypeDefIndex: 25748
{

	// Fields
	public HashSet<ulong> currentTs; // 0x10

	// Methods

	// RVA: 0x47B4EB8 Offset: 0x47B4EB8 VA: 0x47B4EB8
	public void .ctor() { }

	// RVA: 0x47B9B2C Offset: 0x47B9B2C VA: 0x47B9B2C
	internal bool <PruneReadCompensationTs>b__0(ulong ts) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 25749
{

	// Fields
	public UIModelCustomRoom room; // 0x10
	public UIModelCredit <>4__this; // 0x18

	// Methods

	// RVA: 0x47B67E8 Offset: 0x47B67E8 VA: 0x47B67E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_1 // TypeDefIndex: 25750
{

	// Fields
	public ulong accountId; // 0x10
	public UIModelCredit.CustomRoomCreditVoiceState state; // 0x18
	public ulong localAccountId; // 0x20
	public ulong roomId; // 0x28
	public UIModelCredit.<>c__DisplayClass94_0 CS$<>8__locals1; // 0x30

	// Methods

	// RVA: 0x47B6BAC Offset: 0x47B6BAC VA: 0x47B6BAC
	public void .ctor() { }

	// RVA: 0x47B9B98 Offset: 0x47B9B98 VA: 0x47B9B98
	internal void <RefreshCustomRoomCreditVoice>b__0(ulong _) { }
}
