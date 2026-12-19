// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class ElitePassDataManager : SingletonModule<ElitePassDataManager>, IUIModelDataChangeObserver // TypeDefIndex: 24853
{

	// Fields
	public const int EPDebrisExchangeRate = 10000;
	public Dictionary<byte, List<EPChallengeInfo>> ChallengeList; // 0x18
	public Dictionary<byte, List<EPChallengeInfo>> SpecialChallengeList; // 0x20
	public Dictionary<uint, ChallengeStatus> ChallengeStatusChache; // 0x28
	public Dictionary<byte, List<uint>> newUnlockedSpecialChallengeIds; // 0x30
	public List<EPDailyQuestInfo> EPDailyQuestLst; // 0x38
	public Dictionary<uint, List<EPWeeklyQuestInfo>> EPWeeklyQuestDic; // 0x40
	public Dictionary<int, int> EPWeeklyQuestTipsCntDic; // 0x48
	private Dictionary<uint, uint> EPDailyTaskFinishCntCache; // 0x50
	private UIModelInventory m_ModelInventory; // 0x58
	private UIModelCollection m_ModelCollection; // 0x60
	private UIModelBooyahPass m_ModelBooyahPass; // 0x68
	private uint LastClaimedRewardID; // 0x70
	public string SHOW_NEWEP_GUIDE; // 0x78
	public const string NEW_EP_CHALLENGE_TAB_REDDOT = "NEW_EP_CHALLENGE_TAB_REDDOT";
	private Dictionary<uint, List<EPWeeklyRewardInfo>> EPWeeklyRewardDic; // 0x80
	private Dictionary<uint, bool> EPWeeklyTablockDic; // 0x88
	private List<ResourceID> m_resourceIDList; // 0x90
	private string HAS_AUTO_SHOW_SUBSCRIBEWINDOW; // 0x98
	private uint m_CacheRewardCnt; // 0xA0
	public Dictionary<uint, uint> EPDailyTaskLastGameFinishCntCache; // 0xA8

	// Methods

	// RVA: 0x452E124 Offset: 0x452E124 VA: 0x452E124 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x452E268 Offset: 0x452E268 VA: 0x452E268
	private void LoadCSVData() { }

	// RVA: 0x452E2C4 Offset: 0x452E2C4 VA: 0x452E2C4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x452E320 Offset: 0x452E320 VA: 0x452E320 Slot: 12
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x452F15C Offset: 0x452F15C VA: 0x452F15C
	public void UpdateEPWeeklyQuestStatus() { }

	// RVA: 0x452FF44 Offset: 0x452FF44 VA: 0x452FF44
	public void UpdateEpWeekTaskLock() { }

	// RVA: 0x45301D4 Offset: 0x45301D4 VA: 0x45301D4
	private int EPChallengeSortFunc(EPWeeklyQuestInfo x, EPWeeklyQuestInfo y) { }

	// RVA: 0x452F9C8 Offset: 0x452F9C8 VA: 0x452F9C8
	private void UpdateEpWeeklyFromPool() { }

	// RVA: 0x45302F8 Offset: 0x45302F8 VA: 0x45302F8
	private void RefreshAwardDataByOriginalChallengeID(EPWeeklyQuestInfo info, uint challengeID) { }

	// RVA: 0x45304B0 Offset: 0x45304B0 VA: 0x45304B0
	private uint GetWeekByChallengeID(uint challengeID) { }

	// RVA: 0x453062C Offset: 0x453062C VA: 0x453062C
	public void ReplaceEPWeeklyQuestDicFromPool(uint week, uint newChallengeID, uint curChallengeID) { }

	// RVA: 0x4530A7C Offset: 0x4530A7C VA: 0x4530A7C
	public void UpdateEPWeeklyQuestlockStatus() { }

	// RVA: 0x4530DC0 Offset: 0x4530DC0 VA: 0x4530DC0
	public bool HasWeekChallengeAward(int week) { }

	// RVA: 0x452F874 Offset: 0x452F874 VA: 0x452F874
	public EPWeeklyQuestInfo CreateWeeklyQuestInfo(EPWeeklyQuestData data) { }

	// RVA: 0x4530FA8 Offset: 0x4530FA8 VA: 0x4530FA8 Slot: 13
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4531064 Offset: 0x4531064 VA: 0x4531064
	public bool HasChallengeToAwardByType(ChallengeType type) { }

	// RVA: 0x45310D4 Offset: 0x45310D4 VA: 0x45310D4
	private bool CheckAwardForChallengeList(List<EPChallengeInfo> infoList) { }

	// RVA: 0x452ED58 Offset: 0x452ED58 VA: 0x452ED58
	public bool HasNewTipsChallenge() { }

	// RVA: 0x452EFAC Offset: 0x452EFAC VA: 0x452EFAC
	public bool HasNewUnlockedTipsChallenge() { }

	// RVA: 0x45311F4 Offset: 0x45311F4 VA: 0x45311F4
	public bool HasNewUnlockedTipsChallengeForType(ChallengeType cType) { }

	// RVA: 0x4531300 Offset: 0x4531300 VA: 0x4531300
	public void GetEPWeekTabLockState(ref bool w1, ref bool w2, ref bool w3, ref bool w4) { }

	// RVA: 0x4531434 Offset: 0x4531434 VA: 0x4531434
	private uint GetEPWeekTabGuideId(uint weekId) { }

	// RVA: 0x45314A0 Offset: 0x45314A0 VA: 0x45314A0
	public EEPTaskTab GetShouldShowGuideEPWeekTab() { }

	// RVA: 0x4531824 Offset: 0x4531824 VA: 0x4531824
	public void SetEPWeekTabGuide(int weekId) { }

	// RVA: 0x4531AE0 Offset: 0x4531AE0 VA: 0x4531AE0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 24849
{

	// Fields
	public uint expIncrement; // 0x10

	// Methods

	// RVA: 0x452ED50 Offset: 0x452ED50 VA: 0x452ED50
	public void .ctor() { }

	// RVA: 0x4531E88 Offset: 0x4531E88 VA: 0x4531E88
	internal void <OnDataChanged>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 24850
{

	// Fields
	public uint challengeID; // 0x10

	// Methods

	// RVA: 0x453061C Offset: 0x453061C VA: 0x453061C
	public void .ctor() { }

	// RVA: 0x4531F34 Offset: 0x4531F34 VA: 0x4531F34
	internal bool <RefreshAwardDataByOriginalChallengeID>b__0(ChallengeDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 24851
{

	// Fields
	public uint challengeID; // 0x10

	// Methods

	// RVA: 0x4530624 Offset: 0x4530624 VA: 0x4530624
	public void .ctor() { }

	// RVA: 0x4531F58 Offset: 0x4531F58 VA: 0x4531F58
	internal bool <GetWeekByChallengeID>b__0(ChallengeDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 24852
{

	// Fields
	public uint newChallengeID; // 0x10
	public uint curChallengeID; // 0x14

	// Methods

	// RVA: 0x4530A74 Offset: 0x4530A74 VA: 0x4530A74
	public void .ctor() { }

	// RVA: 0x4531F7C Offset: 0x4531F7C VA: 0x4531F7C
	internal bool <ReplaceEPWeeklyQuestDicFromPool>b__0(ChallengeDesc x) { }

	// RVA: 0x4531FA0 Offset: 0x4531FA0 VA: 0x4531FA0
	internal bool <ReplaceEPWeeklyQuestDicFromPool>b__1(ChallengeDesc x) { }

	// RVA: 0x4531FC4 Offset: 0x4531FC4 VA: 0x4531FC4
	internal bool <ReplaceEPWeeklyQuestDicFromPool>b__2(EPWeeklyQuestInfo x) { }
}
