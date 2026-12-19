// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TailorConfigDataManager : SingletonModule<TailorConfigDataManager> // TypeDefIndex: 25068
{

	// Fields
	private CSVAsyncDataMap<uint, TailorTriggerEffectData> m_DictEffectItemIdToTriggerEffectData; // 0x18
	private CSVAsyncDataMap<uint, TailorEffectData> m_DictEffectItemIdToEffectData; // 0x20
	private Dictionary<uint, uint> m_DictClothIdToEffectItemID; // 0x28
	private CSVAsyncDataMap<uint, TailorHaloData> m_DictEffectItemIdToHaloData; // 0x30
	private Dictionary<uint, uint> m_DictClothIdToHaloEffectItemID; // 0x38
	private CSVAsyncDataMap<uint, TailorSpotlightData> m_DictEffectItemIdToSpotLightData; // 0x40
	private Dictionary<uint, uint> m_DictClothIdToSpotLightItemID; // 0x48
	private CSVAsyncDataMap<uint, TailorPreviewData> m_DictTailorIDToTailorPreviewData; // 0x50
	private Dictionary<uint, uint> m_DictTailorClothBasicItemIDToRecommendItemID; // 0x58
	private List<TailorPreviewData> m_TailorPreviewDatas; // 0x60
	private List<TailorUnlockData> m_TailorUnlockDatas; // 0x68
	private HashSet<uint> m_TailorClothList; // 0x70
	private Dictionary<uint, uint> m_EffectItemIDTotailorIDDic; // 0x78
	private Dictionary<uint, TailorSeriesData> m_TailorSeriesData; // 0x80
	private Dictionary<uint, bool> m_DictTailorClothBasicItemIDToBasicShowOn; // 0x88

	// Methods

	// RVA: 0x45935EC Offset: 0x45935EC VA: 0x45935EC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4593824 Offset: 0x4593824 VA: 0x4593824 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x45939AC Offset: 0x45939AC VA: 0x45939AC
	public void LoadWithRegion() { }

	// RVA: 0x45944A4 Offset: 0x45944A4 VA: 0x45944A4
	public Dictionary<uint, TailorSeriesData> GetTailorSeriesData() { }

	// RVA: 0x45944FC Offset: 0x45944FC VA: 0x45944FC
	public bool IsTailorCloth(uint clothID) { }

	// RVA: 0x459459C Offset: 0x459459C VA: 0x459459C
	public List<uint> GetClothsByTailorId(uint id, byte wardobeType) { }

	// RVA: 0x45946B4 Offset: 0x45946B4 VA: 0x45946B4
	public uint GetTailorIdBySetId(uint setId) { }

	// RVA: 0x4594868 Offset: 0x4594868 VA: 0x4594868
	public uint GetTailorIdByClothId(uint clothId) { }

	// RVA: 0x4594A1C Offset: 0x4594A1C VA: 0x4594A1C
	public bool IsTailorItemByTwoId(uint tailorId, uint clothId) { }

	// RVA: 0x4594B94 Offset: 0x4594B94 VA: 0x4594B94
	public uint GetTailorIDByEffectItemID(uint effecItemID) { }

	// RVA: 0x4594C50 Offset: 0x4594C50 VA: 0x4594C50
	public TailorPreviewData GetTailorPreviewDataByEffectItemID(uint effectItemID) { }

	// RVA: 0x4594D7C Offset: 0x4594D7C VA: 0x4594D7C
	public uint GetEffectItemIDByClothID(uint clothID) { }

	// RVA: 0x4595188 Offset: 0x4595188 VA: 0x4595188
	public uint GetHaloEffectItemIDByClothID(uint clothID) { }

	// RVA: 0x4595594 Offset: 0x4595594 VA: 0x4595594
	public uint GetSpotLightEffectItemIDByClothID(uint clothID) { }

	// RVA: 0x45959A0 Offset: 0x45959A0 VA: 0x45959A0
	public TailorTriggerEffectData GetTailorTriggerEffectDataByItemID(uint itemID) { }

	// RVA: 0x4595A5C Offset: 0x4595A5C VA: 0x4595A5C
	public HashSet<uint> GetPermenentEffectClothListByEffectItemIDs(uint itemID) { }

	// RVA: 0x4595B74 Offset: 0x4595B74 VA: 0x4595B74
	public TailorSpotlightData GetSpotlightEffectDataByEffectID(uint effectID) { }

	// RVA: 0x4595C38 Offset: 0x4595C38 VA: 0x4595C38
	public bool IsBasicTailorCloth(uint itemID) { }

	// RVA: 0x4595F20 Offset: 0x4595F20 VA: 0x4595F20
	public uint GetRecommendTailorClothItemID(uint itemID) { }

	// RVA: 0x4595FE4 Offset: 0x4595FE4 VA: 0x4595FE4
	public bool IsRecommendTailorClothItemID(uint itemID) { }

	// RVA: 0x4596094 Offset: 0x4596094 VA: 0x4596094
	public uint GetBasicBundleidByRecommendid(uint itemID) { }

	// RVA: 0x459625C Offset: 0x459625C VA: 0x459625C
	public bool IsBasicShowOn(uint basicItemID) { }

	// RVA: 0x4596320 Offset: 0x4596320 VA: 0x4596320
	private void InitDictTailorClothBasicItemIDToBasicShowOn() { }

	// RVA: 0x4595CE0 Offset: 0x4595CE0 VA: 0x4595CE0
	private void InitDictTailorClothBasicItemIDToRecommendItemID() { }

	// RVA: 0x45965A4 Offset: 0x45965A4 VA: 0x45965A4
	public uint GetTailorIDByItemID(uint itemID) { }

	// RVA: 0x4594CC0 Offset: 0x4594CC0 VA: 0x4594CC0
	public TailorPreviewData GetTailorPreviewDataByTailorID(uint tailorID) { }

	// RVA: 0x4596C50 Offset: 0x4596C50 VA: 0x4596C50
	public bool IsOwnedBasicBundle(uint clothID) { }

	// RVA: 0x459716C Offset: 0x459716C VA: 0x459716C
	public List<AvatarWardrobeData> GetBasicTailorAvatarWardrobeDataByTailorID(uint TailorId) { }

	// RVA: 0x45972D0 Offset: 0x45972D0 VA: 0x45972D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 25067
{

	// Fields
	public uint itemID; // 0x10

	// Methods

	// RVA: 0x4596C08 Offset: 0x4596C08 VA: 0x4596C08
	public void .ctor() { }

	// RVA: 0x459746C Offset: 0x459746C VA: 0x459746C
	internal bool <GetTailorIDByItemID>b__0(TailorPreviewData x) { }

	// RVA: 0x4597490 Offset: 0x4597490 VA: 0x4597490
	internal bool <GetTailorIDByItemID>b__1(TailorPreviewData x) { }
}
