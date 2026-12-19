// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class ClanConfigDataManager : SingletonModule<ClanConfigDataManager> // TypeDefIndex: 24765
{

	// Fields
	private string[] m_FilterPool; // 0x18
	private List<MultiPopMenuListData> m_RankCondDatas; // 0x20
	private List<MultiPopMenuListData> m_LevelCondDatas; // 0x28
	private List<ClanAreaData> m_ClanAreaDatas; // 0x30
	private Dictionary<uint, ClanTagData> m_DictTagIdToTagData; // 0x38
	public static uint CASUAL_MAIN_TAG_ID; // 0x0
	public static uint HARDCORE_MAIN_TAG_ID; // 0x4

	// Methods

	// RVA: 0x44DB9B4 Offset: 0x44DB9B4 VA: 0x44DB9B4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44DBF9C Offset: 0x44DBF9C VA: 0x44DBF9C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44DC0C8 Offset: 0x44DC0C8 VA: 0x44DC0C8
	public ClanAreaData GetClanAreaData(uint areaId) { }

	// RVA: 0x44DC1F0 Offset: 0x44DC1F0 VA: 0x44DC1F0
	public bool IsOpenArea() { }

	// RVA: 0x44DC290 Offset: 0x44DC290 VA: 0x44DC290
	public string StringArrayToLabel(List<string> strs) { }

	// RVA: 0x44DC43C Offset: 0x44DC43C VA: 0x44DC43C
	public string GetTagStringLabelFromID(uint tagId) { }

	// RVA: 0x44DC4FC Offset: 0x44DC4FC VA: 0x44DC4FC
	public string GetTagStringKeyFromID(uint tagId) { }

	// RVA: 0x44DC618 Offset: 0x44DC618 VA: 0x44DC618
	public List<MultiPopMenuListData> GetTags() { }

	// RVA: 0x44DC9B4 Offset: 0x44DC9B4 VA: 0x44DC9B4
	public void ProcessClanPresetRanksRankMapping() { }

	// RVA: 0x44DCB2C Offset: 0x44DCB2C VA: 0x44DCB2C
	public void ProcessClanPresetCSRanksRankMapping() { }

	// RVA: 0x44DCCA4 Offset: 0x44DCCA4 VA: 0x44DCCA4
	public string GetRankCondStringFromID(uint rank, bool isBR = true) { }

	// RVA: 0x44DCDEC Offset: 0x44DCDEC VA: 0x44DCDEC
	public string GetLevelCondStringFromID(uint level) { }

	// RVA: 0x44DCEE0 Offset: 0x44DCEE0 VA: 0x44DCEE0
	public string GetAreaStringFromID(uint areaId) { }

	// RVA: 0x44DD064 Offset: 0x44DD064 VA: 0x44DD064
	public int GetPlayerMaxRequestsPerDay() { }

	// RVA: 0x44DD128 Offset: 0x44DD128 VA: 0x44DD128
	public bool GetPromotionCost(out int cost, out EInventory.CurrencyType tokenType) { }

	// RVA: 0x44DBCEC Offset: 0x44DBCEC VA: 0x44DBCEC
	private void ProcessTagData() { }

	// RVA: 0x44DD32C Offset: 0x44DD32C VA: 0x44DD32C
	public ClanTagData GetClanTagDataById(uint id) { }

	// RVA: 0x44DD3F0 Offset: 0x44DD3F0 VA: 0x44DD3F0
	public List<ClanTagData> GetClanTagDataList(List<uint> ClanTagIdList) { }

	// RVA: 0x44DD690 Offset: 0x44DD690 VA: 0x44DD690
	public List<ClanTagData> GetClanTagDataListByType(EClanTagType type) { }

	// RVA: 0x44DD9A4 Offset: 0x44DD9A4 VA: 0x44DD9A4
	public List<uint> GetClanTagIDListByType(EClanTagType type) { }

	// RVA: 0x44DDC74 Offset: 0x44DDC74 VA: 0x44DDC74
	public void .ctor() { }

	// RVA: 0x44DDE88 Offset: 0x44DDE88 VA: 0x44DDE88
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 24764
{

	// Fields
	public uint areaId; // 0x10

	// Methods

	// RVA: 0x44DC1E8 Offset: 0x44DC1E8 VA: 0x44DC1E8
	public void .ctor() { }

	// RVA: 0x44DDEDC Offset: 0x44DDEDC VA: 0x44DDEDC
	internal bool <GetClanAreaData>b__0(ClanAreaData e) { }
}
