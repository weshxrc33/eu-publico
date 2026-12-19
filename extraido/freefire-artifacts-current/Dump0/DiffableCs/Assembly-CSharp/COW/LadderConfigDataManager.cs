// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LadderConfigDataManager : SingletonModule<LadderConfigDataManager> // TypeDefIndex: 24892
{

	// Fields
	private Dictionary<int, LadderLevelData> m_LadderLevelDataDict; // 0x18
	private List<RankCardData> m_RankingCardList; // 0x20
	private List<RankBRStarScoreData> m_RankBRStarScoreList; // 0x28
	private CSVAsyncDataMap<uint, RankingSeasonInfoData> m_RankingSeasonInfo; // 0x30
	private List<CSRankingCardData> m_CsRankingCardDataList; // 0x38
	private CSVAsyncDataMap<uint, HeroicMarkData> m_HeroicMarkMap; // 0x40
	private Dictionary<int, PeakRankData> m_BRPeakRankMap; // 0x48
	private Dictionary<int, PeakRankData> m_CSPeakRankMap; // 0x50
	private CSVAsyncDataMap<uint, HippoCrisisRankData> m_HCRankDataDict; // 0x58
	private CSVAsyncDataPairKeyMap<uint, uint, CSPeakTournamentData> m_CSPeakTournamentDataMap; // 0x60
	public string DefaultRegion; // 0x68
	public bool IsCSRankAnimationOpen; // 0x70

	// Methods

	// RVA: 0x4545B60 Offset: 0x4545B60 VA: 0x4545B60 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4546A28 Offset: 0x4546A28 VA: 0x4546A28
	public void InitConfigAfterLogin() { }

	// RVA: 0x4546BB4 Offset: 0x4546BB4 VA: 0x4546BB4
	public void CleanupDataOnLogOut() { }

	// RVA: 0x4546C5C Offset: 0x4546C5C VA: 0x4546C5C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4546DD0 Offset: 0x4546DD0 VA: 0x4546DD0
	public List<LadderLevelData> GetBRLadderLevelDatasBySeasonId(uint seasonId) { }

	// RVA: 0x45472C4 Offset: 0x45472C4 VA: 0x45472C4
	public List<LadderLevelData> GetCSLadderLevelDatasBySeasonId(uint seasonId) { }

	// RVA: 0x45477B8 Offset: 0x45477B8 VA: 0x45477B8
	public List<LadderLevelData> GetHCLadderLevelDatasBySeasonId(uint seasonId) { }

	// RVA: 0x4547C28 Offset: 0x4547C28 VA: 0x4547C28
	public List<LadderLevelData> GetPeriodicLadderLevelDatasBySeasonId(uint gameMode, uint seasonId) { }

	// RVA: 0x454814C Offset: 0x454814C VA: 0x454814C
	public string GetBRLevelDataIconNameByRank(int rank) { }

	// RVA: 0x45482A0 Offset: 0x45482A0 VA: 0x45482A0
	public string GetCSLevelDataIconNameByRank(int rank) { }

	// RVA: 0x4548508 Offset: 0x4548508 VA: 0x4548508
	public string GetRankNameByRank(int rank) { }

	// RVA: 0x4548608 Offset: 0x4548608 VA: 0x4548608
	public bool GetRankAnimationSwitchByRank(int rank) { }

	// RVA: 0x45486F8 Offset: 0x45486F8 VA: 0x45486F8
	public bool GetCSRankAnimationSwitchByRank(uint rank) { }

	// RVA: 0x4548790 Offset: 0x4548790 VA: 0x4548790
	public uint GetIconResourceIDByRank(int rank) { }

	// RVA: 0x45488D8 Offset: 0x45488D8 VA: 0x45488D8
	public LadderLevelData GetLevelDataByRank(int rank, bool isNeedMapping = false) { }

	// RVA: 0x45489F8 Offset: 0x45489F8 VA: 0x45489F8
	public List<BaseItemInfo> DeepCopy(List<BaseItemInfo> achieveAwardItemList) { }

	// RVA: 0x4548C94 Offset: 0x4548C94 VA: 0x4548C94
	public RankCardData GetRankCardDataByID(uint id) { }

	// RVA: 0x4548DE0 Offset: 0x4548DE0 VA: 0x4548DE0
	public List<RankCardData> GetRankTimesRpConfigDataList() { }

	// RVA: 0x4548F64 Offset: 0x4548F64 VA: 0x4548F64
	public List<RankCardData> GetRankNoDeductCardConfigDataList() { }

	// RVA: 0x45490E0 Offset: 0x45490E0 VA: 0x45490E0
	public List<RankCardData> GetRankDoubleBonusNewCardConfigDataList() { }

	// RVA: 0x454925C Offset: 0x454925C VA: 0x454925C
	public List<CSRankingCardData> GetCSRankDoubleBonusNewCardConfigDataList() { }

	// RVA: 0x45493D8 Offset: 0x45493D8 VA: 0x45493D8
	public List<CSRankingCardData> GetCsRankNodeductCardConfigDataList() { }

	// RVA: 0x4549438 Offset: 0x4549438 VA: 0x4549438
	public CSRankingCardData GetCSRankingCardById(uint itemID) { }

	// RVA: 0x4549558 Offset: 0x4549558 VA: 0x4549558
	public RankCardData GetRankingCardById(uint itemID) { }

	// RVA: 0x4549680 Offset: 0x4549680 VA: 0x4549680
	public bool IsCSRankLevelMeetRequirement(uint itemID) { }

	// RVA: 0x4549828 Offset: 0x4549828 VA: 0x4549828
	public bool IsRankCardLevelMeetRequirement(uint itemID) { }

	// RVA: 0x45499F8 Offset: 0x45499F8 VA: 0x45499F8
	public PeakRankData GetPeakRankData(JAOINJHFCPM rankType = 2, int rankMasterLevel = 0) { }

	// RVA: 0x4549C68 Offset: 0x4549C68 VA: 0x4549C68
	public ERankCardType GetRankCardTypeById(int id) { }

	// RVA: 0x4549E48 Offset: 0x4549E48 VA: 0x4549E48
	public bool DoesRankBRHasStar(int rank) { }

	// RVA: 0x4549EC4 Offset: 0x4549EC4 VA: 0x4549EC4
	public ResourceID GetRankBRStarColorSprite(int rank, int rankPoint) { }

	// RVA: 0x4549FC0 Offset: 0x4549FC0 VA: 0x4549FC0
	private RankBRStarScoreData GetRankBRStarScoreData(int rank, int rankingPoint) { }

	// RVA: 0x454A240 Offset: 0x454A240 VA: 0x454A240
	public uint GetRankBRStar(int rank, int rankingPoint) { }

	// RVA: 0x454A2F0 Offset: 0x454A2F0 VA: 0x454A2F0
	public void GetRankBRStarBound(int rank, int rankingPoint, out int lowerBound, out int upperBound) { }

	// RVA: 0x45483CC Offset: 0x45483CC VA: 0x45483CC
	public CSRankData GetCSRankDataByRank(int rankLevel, bool isNeedMapping = false) { }

	// RVA: 0x454A3D4 Offset: 0x454A3D4 VA: 0x454A3D4
	public PeriodicRankData GetPeriodicRankDataByRank(int rankLevel, uint seasonId = 0, uint gameMode = 0) { }

	// RVA: 0x454A700 Offset: 0x454A700 VA: 0x454A700
	public void ProcessBRRankCardRankMapping() { }

	// RVA: 0x454A8F8 Offset: 0x454A8F8 VA: 0x454A8F8
	public void ProcessCSRankCardRankMapping() { }

	// RVA: 0x454AB30 Offset: 0x454AB30 VA: 0x454AB30
	public string GetRankCardDesc(CSSharedItemData itemData, bool isBR) { }

	// RVA: 0x454B144 Offset: 0x454B144 VA: 0x454B144
	public int GetPeriodicRankStarCount(int rankLevel, int rankPoint) { }

	// RVA: 0x454B230 Offset: 0x454B230 VA: 0x454B230
	public int GetCSRankStarCount(int rankLevel, int rankPoint) { }

	// RVA: 0x454B314 Offset: 0x454B314 VA: 0x454B314
	public RankingSeasonInfoData GetRankingSeasonInfo(int index) { }

	// RVA: 0x454B3D0 Offset: 0x454B3D0 VA: 0x454B3D0
	public CSRankingSeasonInfoData GetCSRankingSeasonInfo(int index) { }

	// RVA: 0x454B4B0 Offset: 0x454B4B0 VA: 0x454B4B0
	public int GetStarNumByRankAndRankPoint(int rank, int rankpoint) { }

	// RVA: 0x454B53C Offset: 0x454B53C VA: 0x454B53C
	public ResourceID GetFullScreenAnimationResIdByRank(int rank, JAOINJHFCPM matchMode) { }

	// RVA: 0x454B6CC Offset: 0x454B6CC VA: 0x454B6CC
	public string GetFullScreenAnimationClipNameByRank(int rank, JAOINJHFCPM matchMode, bool needCrossModeClip = false) { }

	// RVA: 0x454B844 Offset: 0x454B844 VA: 0x454B844
	public HippoCrisisRankData GetHippoCrisisRankDataByRank(int rankLevel) { }

	// RVA: 0x454B908 Offset: 0x454B908 VA: 0x454B908
	public HeroicMarkData GetHeroicMarkData(EHeroicMarkType markType, uint val) { }

	// RVA: 0x454B9FC Offset: 0x454B9FC VA: 0x454B9FC
	public void SetHeroicMarkNumberLabelState(HeroicMarkData data, EHeroicMarkRankType rankType, ref UILabel number) { }

	// RVA: 0x454BDFC Offset: 0x454BDFC VA: 0x454BDFC
	public GameObject SetHeroicEffect(ResourceID resID, Transform trans, int depth) { }

	// RVA: 0x454C180 Offset: 0x454C180 VA: 0x454C180
	public CSPeakTournamentData GetCSPeakTournamentDataByPoints(uint points) { }

	// RVA: 0x454C3F4 Offset: 0x454C3F4 VA: 0x454C3F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RankEffectInGroup // TypeDefIndex: 24885
{

	// Fields
	public int value__; // 0x0
	public const LadderConfigDataManager.RankEffectInGroup Hide = 0;
	public const LadderConfigDataManager.RankEffectInGroup Low = 1;
	public const LadderConfigDataManager.RankEffectInGroup High = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24886
{

	// Fields
	public static readonly LadderConfigDataManager.<>c <>9; // 0x0
	public static Func<CSPeakTournamentData, Pair<uint, uint>> <>9__11_0; // 0x8
	public static Comparison<LadderLevelData> <>9__15_0; // 0x10
	public static Comparison<LadderLevelData> <>9__16_0; // 0x18
	public static Comparison<LadderLevelData> <>9__17_0; // 0x20
	public static Comparison<LadderLevelData> <>9__18_0; // 0x28
	public static Predicate<RankCardData> <>9__29_0; // 0x30
	public static Predicate<RankCardData> <>9__30_0; // 0x38
	public static Predicate<RankCardData> <>9__31_0; // 0x40
	public static Predicate<CSRankingCardData> <>9__32_0; // 0x48

	// Methods

	// RVA: 0x454C624 Offset: 0x454C624 VA: 0x454C624
	private static void .cctor() { }

	// RVA: 0x454C688 Offset: 0x454C688 VA: 0x454C688
	public void .ctor() { }

	// RVA: 0x454C690 Offset: 0x454C690 VA: 0x454C690
	internal Pair<uint, uint> <OnInit>b__11_0(CSPeakTournamentData data) { }

	// RVA: 0x454C700 Offset: 0x454C700 VA: 0x454C700
	internal int <GetBRLadderLevelDatasBySeasonId>b__15_0(LadderLevelData a, LadderLevelData b) { }

	// RVA: 0x454C72C Offset: 0x454C72C VA: 0x454C72C
	internal int <GetCSLadderLevelDatasBySeasonId>b__16_0(LadderLevelData a, LadderLevelData b) { }

	// RVA: 0x454C758 Offset: 0x454C758 VA: 0x454C758
	internal int <GetHCLadderLevelDatasBySeasonId>b__17_0(LadderLevelData a, LadderLevelData b) { }

	// RVA: 0x454C784 Offset: 0x454C784 VA: 0x454C784
	internal int <GetPeriodicLadderLevelDatasBySeasonId>b__18_0(LadderLevelData a, LadderLevelData b) { }

	// RVA: 0x454C7B0 Offset: 0x454C7B0 VA: 0x454C7B0
	internal bool <GetRankTimesRpConfigDataList>b__29_0(RankCardData t) { }

	// RVA: 0x454C7D0 Offset: 0x454C7D0 VA: 0x454C7D0
	internal bool <GetRankNoDeductCardConfigDataList>b__30_0(RankCardData t) { }

	// RVA: 0x454C7F0 Offset: 0x454C7F0 VA: 0x454C7F0
	internal bool <GetRankDoubleBonusNewCardConfigDataList>b__31_0(RankCardData t) { }

	// RVA: 0x454C810 Offset: 0x454C810 VA: 0x454C810
	internal bool <GetCSRankDoubleBonusNewCardConfigDataList>b__32_0(CSRankingCardData t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 24887
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x4548DD8 Offset: 0x4548DD8 VA: 0x4548DD8
	public void .ctor() { }

	// RVA: 0x454C830 Offset: 0x454C830 VA: 0x454C830
	internal bool <GetRankCardDataByID>b__0(RankCardData t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 24888
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x4549550 Offset: 0x4549550 VA: 0x4549550
	public void .ctor() { }

	// RVA: 0x454C854 Offset: 0x454C854 VA: 0x454C854
	internal bool <GetCSRankingCardById>b__0(CSRankingCardData t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 24889
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x4549678 Offset: 0x4549678 VA: 0x4549678
	public void .ctor() { }

	// RVA: 0x454C878 Offset: 0x454C878 VA: 0x454C878
	internal bool <GetRankingCardById>b__0(RankCardData t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 24890
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x4549820 Offset: 0x4549820 VA: 0x4549820
	public void .ctor() { }

	// RVA: 0x454C89C Offset: 0x454C89C VA: 0x454C89C
	internal bool <IsCSRankLevelMeetRequirement>b__0(CSRankingCardData t) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 24891
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x45499F0 Offset: 0x45499F0 VA: 0x45499F0
	public void .ctor() { }

	// RVA: 0x454C8C0 Offset: 0x454C8C0 VA: 0x454C8C0
	internal bool <IsRankCardLevelMeetRequirement>b__0(RankCardData t) { }
}
