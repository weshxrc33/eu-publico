// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class GamePassFacade // TypeDefIndex: 24876
{

	// Properties
	public static bool IsGamePassBooyahPass { get; }
	public static ulong CurEventEndTime { get; }
	public static ulong DailyResetTime { get; }
	public static Dictionary<uint, uint> DailyProcessInfoDict { get; }
	public static List<EPDailyProcessRewardDesc> DailyProcessDescList { get; }
	public static EPProcess_Status DailyProcessStatus { get; set; }
	public static List<MatchResultTaskInfo> CurFinishChallengeInfoList { get; set; }
	public static List<MatchResultTaskInfo> CurGoingChallengeInfoList { get; set; }
	public static bool NeedGetEPInfoFromEPChallenge { get; set; }
	public static Dictionary<uint, ChallengeStatus> ChallengeStatus { get; }
	public static uint HasFininshedDailyProcessNum { get; set; }

	// Methods

	// RVA: 0x453CF38 Offset: 0x453CF38 VA: 0x453CF38
	private static void GetWeeklyDescByWeekID(uint weekId, ref List<EPWeeklyQuestInfo> weeklyDesc) { }

	// RVA: 0x453D108 Offset: 0x453D108 VA: 0x453D108
	public static bool get_IsGamePassBooyahPass() { }

	// RVA: 0x453D1B4 Offset: 0x453D1B4 VA: 0x453D1B4
	public static uint GetCurGamePassEventID() { }

	// RVA: 0x453D258 Offset: 0x453D258 VA: 0x453D258
	public static bool IsFreePass() { }

	// RVA: 0x453D304 Offset: 0x453D304 VA: 0x453D304
	public static uint BadgeGrade() { }

	// RVA: 0x453D3A8 Offset: 0x453D3A8 VA: 0x453D3A8
	public static List<EPChallengeInfo> GetChallengeInfoListByType(ChallengeType type) { }

	// RVA: 0x453D53C Offset: 0x453D53C VA: 0x453D53C
	public static ulong get_CurEventEndTime() { }

	// RVA: 0x453D5E8 Offset: 0x453D5E8 VA: 0x453D5E8
	public static ulong get_DailyResetTime() { }

	// RVA: 0x453D694 Offset: 0x453D694 VA: 0x453D694
	public static Dictionary<uint, uint> get_DailyProcessInfoDict() { }

	// RVA: 0x453D738 Offset: 0x453D738 VA: 0x453D738
	public static List<EPDailyProcessRewardDesc> get_DailyProcessDescList() { }

	// RVA: 0x453D7DC Offset: 0x453D7DC VA: 0x453D7DC
	public static EPProcess_Status get_DailyProcessStatus() { }

	// RVA: 0x453D880 Offset: 0x453D880 VA: 0x453D880
	public static void set_DailyProcessStatus(EPProcess_Status value) { }

	// RVA: 0x453D938 Offset: 0x453D938 VA: 0x453D938
	public static void ClaimChallengeReward(List<uint> challengeIDs, ChallengeType challengeType, uint challengeGroup, uint nodeID = 0) { }

	// RVA: 0x453DAA4 Offset: 0x453DAA4 VA: 0x453DAA4
	public static List<MatchResultTaskInfo> get_CurFinishChallengeInfoList() { }

	// RVA: 0x453DB48 Offset: 0x453DB48 VA: 0x453DB48
	public static void set_CurFinishChallengeInfoList(List<MatchResultTaskInfo> value) { }

	// RVA: 0x453DC00 Offset: 0x453DC00 VA: 0x453DC00
	public static List<MatchResultTaskInfo> get_CurGoingChallengeInfoList() { }

	// RVA: 0x453DCA4 Offset: 0x453DCA4 VA: 0x453DCA4
	public static void set_CurGoingChallengeInfoList(List<MatchResultTaskInfo> value) { }

	// RVA: 0x453DD5C Offset: 0x453DD5C VA: 0x453DD5C
	public static bool get_NeedGetEPInfoFromEPChallenge() { }

	// RVA: 0x453DE08 Offset: 0x453DE08 VA: 0x453DE08
	public static void set_NeedGetEPInfoFromEPChallenge(bool value) { }

	// RVA: 0x453DEB8 Offset: 0x453DEB8 VA: 0x453DEB8
	public static void GetCurChallengeChangeInfo(EPChallengesUpdateNtf updateInfo) { }

	// RVA: 0x453FF9C Offset: 0x453FF9C VA: 0x453FF9C
	public static List<EPWeeklyQuestInfo> GetAllWeekWeeklyQuestInfo() { }

	// RVA: 0x453FAD8 Offset: 0x453FAD8 VA: 0x453FAD8
	private static void SetDailyChestGoingAndFinishedList(bool hasFinishBRDailyTaskThisMatch, bool hasFinishCSDailyTaskThisMatch) { }

	// RVA: 0x454065C Offset: 0x454065C VA: 0x454065C
	public static bool IsShowMatchResultChallengeWnd() { }

	// RVA: 0x4540724 Offset: 0x4540724 VA: 0x4540724
	public static void ClearCurChallengeInfo() { }

	// RVA: 0x4540800 Offset: 0x4540800 VA: 0x4540800
	public static void RequestClaimChallengeRewardInMatchResult(List<uint> challengeIDs) { }

	// RVA: 0x45408B0 Offset: 0x45408B0 VA: 0x45408B0
	public static Dictionary<uint, ChallengeStatus> get_ChallengeStatus() { }

	// RVA: 0x4540304 Offset: 0x4540304 VA: 0x4540304
	public static int UpdateRelatedRedDot() { }

	// RVA: 0x4540468 Offset: 0x4540468 VA: 0x4540468
	public static uint get_HasFininshedDailyProcessNum() { }

	// RVA: 0x454050C Offset: 0x454050C VA: 0x454050C
	public static void set_HasFininshedDailyProcessNum(uint value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GamePassType // TypeDefIndex: 24873
{

	// Fields
	public int value__; // 0x0
	public const GamePassFacade.GamePassType ElitePass = 0;
	public const GamePassFacade.GamePassType BooyahPass = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 24874
{

	// Fields
	public EPChallengesUpdateInfo item; // 0x10

	// Methods

	// RVA: 0x453F96C Offset: 0x453F96C VA: 0x453F96C
	public void .ctor() { }

	// RVA: 0x454098C Offset: 0x454098C VA: 0x454098C
	internal bool <GetCurChallengeChangeInfo>b__0(EPChallengeInfo d) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_1 // TypeDefIndex: 24875
{

	// Fields
	public EPChallengesUpdateInfo item; // 0x10

	// Methods

	// RVA: 0x45402FC Offset: 0x45402FC VA: 0x45402FC
	public void .ctor() { }

	// RVA: 0x45409C4 Offset: 0x45409C4 VA: 0x45409C4
	internal bool <GetCurChallengeChangeInfo>b__1(EPWeeklyQuestInfo d) { }
}
