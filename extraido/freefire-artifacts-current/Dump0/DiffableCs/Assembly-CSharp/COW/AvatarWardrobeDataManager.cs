// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarWardrobeDataManager : SingletonModule<AvatarWardrobeDataManager> // TypeDefIndex: 14632
{

	// Fields
	private const int CapacityClothData = 7000;
	private IntervalTreeDic<AvatarWardrobeData> m_dictIdToWardrobeDataTree; // 0x18
	private Dictionary<uint, AvatarWardrobeData> m_dictIdToWardrobeData; // 0x20
	private List<ClothesExt_Effect> m_ClothesExtEffect; // 0x28
	private List<ClothesExt> m_ClothesExt; // 0x30
	private Dictionary<uint, LegendClothData> m_dictIdToLegendClothData; // 0x38
	private Dictionary<uint, LegendClothPrivilegeData> m_dicIdToLegendClothPrivilegeData; // 0x40
	private Dictionary<uint, ClothesHairUpData> m_dictIdToHairUpData; // 0x48
	private Dictionary<uint, ClothEffectData> m_dictIdToClothEffectData; // 0x50
	private Dictionary<uint, MaterialRefData> m_dictIdToMaterialRefData; // 0x58
	private Dictionary<uint, MaterialDataList> m_dictIdToBackpackMaterialRefData; // 0x60
	private Dictionary<uint, List<AvatarWardrobeData>> m_dictWardrobeSets; // 0x68
	private Dictionary<uint, ClothesUpData> m_dictIdToClothUpData; // 0x70
	private Dictionary<uint, EpicClothesTextData> m_dictIdToEpicClothesData; // 0x78
	private Dictionary<int, AvatarHDRecipeData> m_dictHDRecipeData; // 0x80
	private Dictionary<uint, ClothesPrivilegeData> m_dictClothesPrivilegeData; // 0x88
	private Dictionary<uint, ClothesLinkSetID> m_dictIdToClothesLinkSetID; // 0x90
	private Dictionary<int, List<AvatarRecipeMappingData>> m_dictResipeMappingTargetData; // 0x98
	private Dictionary<int, List<AvatarRecipeMappingData>> m_dictResipeMappingConditionData; // 0xA0
	private List<ResourceID> m_resourceIDList; // 0xA8
	private CSVAsyncDataMap<uint, ClothesTriggerData> m_DictClothIdToSkeletonEffectData; // 0xB0
	public const uint EPICDEFAULTCLOTHID = 203000619;
	public const uint EPICHACKDEFAULTCLOTHID = 203001180;
	private const uint EPICMAXLEVELCLOTHID = 203000621;

	// Methods

	// RVA: 0x166D6E4 Offset: 0x166D6E4 VA: 0x166D6E4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x166D930 Offset: 0x166D930 VA: 0x166D930
	private void PreLoadCSVText() { }

	// RVA: 0x166E228 Offset: 0x166E228 VA: 0x166E228
	public void MultiThreadLoad(object o) { }

	// RVA: 0x166FBDC Offset: 0x166FBDC VA: 0x166FBDC
	public void MultiThreadInit() { }

	// RVA: 0x166FC34 Offset: 0x166FC34 VA: 0x166FC34 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x166E42C Offset: 0x166E42C VA: 0x166E42C
	private void LoadCSVData() { }

	// RVA: 0x16701BC Offset: 0x16701BC VA: 0x16701BC
	public bool HairIsLevelUpClothes(uint id) { }

	// RVA: 0x1670280 Offset: 0x1670280 VA: 0x1670280
	public uint FindHairByLevel(uint id, int level) { }

	// RVA: 0x166FE68 Offset: 0x166FE68 VA: 0x166FE68
	private void AddRecipeMapping(int key, AvatarRecipeMappingData wData, ref Dictionary<int, List<AvatarRecipeMappingData>> map) { }

	// RVA: 0x166FC88 Offset: 0x166FC88 VA: 0x166FC88
	public IEnumerable<AvatarWardrobeData> FindAllAvatarWardrobeData() { }

	// RVA: 0x16703D8 Offset: 0x16703D8 VA: 0x16703D8
	public Dictionary<uint, LegendClothData> GetLegendData() { }

	// RVA: 0x1670430 Offset: 0x1670430 VA: 0x1670430
	public List<uint> GetSameSeriesIds(AvatarWardrobeData cloth, uint seriesId) { }

	[IDTag(1)]
	// RVA: 0x1670E28 Offset: 0x1670E28 VA: 0x1670E28
	public bool IsSeriesClothItem(uint clothId) { }

	[IDTag(0)]
	// RVA: 0x1670E98 Offset: 0x1670E98 VA: 0x1670E98
	public bool IsSeriesClothItem(AvatarWardrobeData data) { }

	[IDTag(1)]
	// RVA: 0x1671088 Offset: 0x1671088 VA: 0x1671088
	public uint GetSeriesId(uint clothId) { }

	[IDTag(0)]
	// RVA: 0x1671108 Offset: 0x1671108 VA: 0x1671108
	public uint GetSeriesId(AvatarWardrobeData data) { }

	[IDTag(1)]
	// RVA: 0x1671300 Offset: 0x1671300 VA: 0x1671300
	public ESeriesClothType GetSeriesType(uint clothId) { }

	[IDTag(0)]
	// RVA: 0x1670850 Offset: 0x1670850 VA: 0x1670850
	public ESeriesClothType GetSeriesType(AvatarWardrobeData data) { }

	// RVA: 0x1671380 Offset: 0x1671380 VA: 0x1671380
	public uint GetSeriesClothBaseLevelItemId(uint clothId) { }

	// RVA: 0x16717F0 Offset: 0x16717F0 VA: 0x16717F0
	public uint GetLegendClothIdByClothId(uint clothId) { }

	[IDTag(1)]
	// RVA: 0x16718E0 Offset: 0x16718E0 VA: 0x16718E0
	public bool IsClothItemLegend(uint clothId) { }

	[IDTag(0)]
	// RVA: 0x1670F78 Offset: 0x1670F78 VA: 0x1670F78
	public bool IsClothItemLegend(AvatarWardrobeData data) { }

	// RVA: 0x1671960 Offset: 0x1671960 VA: 0x1671960
	public bool IsSetLegend(uint setId) { }

	// RVA: 0x1671A10 Offset: 0x1671A10 VA: 0x1671A10
	public uint GetLegendLevelByClothId(uint clothId) { }

	// RVA: 0x1671280 Offset: 0x1671280 VA: 0x1671280
	public uint GetLegendTypeByClothId(uint clothId) { }

	// RVA: 0x1671A90 Offset: 0x1671A90 VA: 0x1671A90
	public uint GetLegendLevelBySet(uint setId) { }

	// RVA: 0x1671B70 Offset: 0x1671B70 VA: 0x1671B70
	public uint GetLegendTypeBySet(uint setId) { }

	// RVA: 0x1671C50 Offset: 0x1671C50 VA: 0x1671C50
	public bool HaveOwnedLegendClothByLegendId(uint legendId) { }

	// RVA: 0x1671CD8 Offset: 0x1671CD8 VA: 0x1671CD8
	public LegendClothData GetLegendClothLockLevel(uint legendId, out int unlockLevelMax) { }

	// RVA: 0x16720D4 Offset: 0x16720D4 VA: 0x16720D4
	public ResourceID GetLegendClothColorIconByLegendIdAndLevel(uint legendId, uint level) { }

	// RVA: 0x16721C8 Offset: 0x16721C8 VA: 0x16721C8
	public LegendClothData GetLegendClothDataByLegendIdAndLevel(uint legendId, uint level) { }

	// RVA: 0x1670940 Offset: 0x1670940 VA: 0x1670940
	public List<LegendClothData> GetSortedLegendClothDataByLegendId(uint legendId) { }

	// RVA: 0x16722E4 Offset: 0x16722E4 VA: 0x16722E4
	public uint GetLegendClothIdByBundleId(uint bundleId) { }

	// RVA: 0x16724DC Offset: 0x16724DC VA: 0x16724DC
	public LegendClothPrivilegeData GetLegendClothPrivilegeDataById(uint id) { }

	// RVA: 0x16725A0 Offset: 0x16725A0 VA: 0x16725A0
	public ClothesExt_Effect GetClothesExtEffectByIndex(ushort index) { }

	// RVA: 0x16726B0 Offset: 0x16726B0 VA: 0x16726B0
	public ClothesExt GetClothesExtByIndex(ushort index) { }

	[IDTag(0)]
	// RVA: 0x1671618 Offset: 0x1671618 VA: 0x1671618
	public List<AvatarWardrobeData> GetLegendAvatarWardrobeData(uint legendId, uint level = 1) { }

	[IDTag(1)]
	// RVA: 0x16727C0 Offset: 0x16727C0 VA: 0x16727C0
	public AvatarWardrobeData GetLegendAvatarWardrobeData(uint legendId, uint level, UIModelAvatarBase.EWardrobeType wardrobeType) { }

	// RVA: 0x166FD34 Offset: 0x166FD34 VA: 0x166FD34
	public AvatarWardrobeData FindAvatarWardrobeDataById(uint InId) { }

	// RVA: 0x1672978 Offset: 0x1672978 VA: 0x1672978
	public List<AvatarRecipeMappingData> FindRecipeMappingForTarget(int recipe) { }

	// RVA: 0x1672A34 Offset: 0x1672A34 VA: 0x1672A34
	public ClothEffectData FindClothEffectDataByQuality(uint quality) { }

	// RVA: 0x1672AF8 Offset: 0x1672AF8 VA: 0x1672AF8
	public ResourceID FindMatRefIDByClothID(uint clothID, bool female = false, bool inGame = false) { }

	[IDTag(0)]
	// RVA: 0x1672C88 Offset: 0x1672C88 VA: 0x1672C88
	public ResourceID FindMatRefIDByBackpackID(uint clothID, int level, bool female = false) { }

	[IDTag(1)]
	// RVA: 0x1672E14 Offset: 0x1672E14 VA: 0x1672E14
	public List<ResourceID> FindMatRefIDByBackpackID(uint back_pack_id) { }

	// RVA: 0x16730D0 Offset: 0x16730D0 VA: 0x16730D0
	public bool ShowClothEffect(AvatarWardrobeDataManager.EPlayerIdentity pId, bool isFrontEndGame = false) { }

	// RVA: 0x1670CEC Offset: 0x1670CEC VA: 0x1670CEC
	public List<AvatarWardrobeData> GetWardrobeSet(uint setID) { }

	// RVA: 0x16732AC Offset: 0x16732AC VA: 0x16732AC
	public bool HasAnimationInCloth(AvatarWardrobeData wData) { }

	// RVA: -1 Offset: -1
	private V FincData<K, V>(Dictionary<K, V> dic, K k) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D4458 Offset: 0x78D4458 VA: 0x78D4458
	|-AvatarWardrobeDataManager.FincData<uint, object>
	|
	|-RVA: 0x78D44D4 Offset: 0x78D44D4 VA: 0x78D44D4
	|-AvatarWardrobeDataManager.FincData<__Il2CppFullySharedGenericType, object>
	*/

	// RVA: 0x16734A8 Offset: 0x16734A8 VA: 0x16734A8
	public ClothesUpData FindFirstClothesUpDataByClothesID(uint clothesID) { }

	// RVA: 0x1673510 Offset: 0x1673510 VA: 0x1673510
	public ClothesUpData FindClothesUpDataByClothesAndIndex(uint clothesID, uint index) { }

	// RVA: 0x167372C Offset: 0x167372C VA: 0x167372C
	public ClothesUpData FindEpicClothesUpDataByLevel(uint clothesID, int targetLevel) { }

	// RVA: 0x16737DC Offset: 0x16737DC VA: 0x16737DC
	public EpicClothesTextData FindEpicClothesTextData(uint id) { }

	// RVA: 0x167387C Offset: 0x167387C VA: 0x167387C
	public bool IsEpicClothes(uint id) { }

	// RVA: 0x167391C Offset: 0x167391C VA: 0x167391C
	public int GetHDRecipe(int defaultRecipe) { }

	// RVA: 0x16739E4 Offset: 0x16739E4 VA: 0x16739E4
	public ClothesPrivilegeData FindClothesPrivilegeByID(uint privilegeId) { }

	[IDTag(1)]
	// RVA: 0x1673A84 Offset: 0x1673A84 VA: 0x1673A84
	public int GetLobbyRecipe(uint dataID, uint avatarId, bool isFemale) { }

	[IDTag(0)]
	// RVA: 0x1673B18 Offset: 0x1673B18 VA: 0x1673B18
	public int GetLobbyRecipe(AvatarWardrobeData wData, uint avatarId, bool isFemale) { }

	// RVA: 0x1673EDC Offset: 0x1673EDC VA: 0x1673EDC
	public bool CheckHasTeamIdById(uint Id) { }

	// RVA: 0x1673F58 Offset: 0x1673F58 VA: 0x1673F58
	public uint GetTeamIdById(uint Id) { }

	// RVA: 0x1673FCC Offset: 0x1673FCC VA: 0x1673FCC
	public ClothesTriggerData FindSkeletonEffectDataById(uint id) { }

	// RVA: 0x1674090 Offset: 0x1674090 VA: 0x1674090
	public bool CheckClothesBySetID(uint setID, AvatarWardrobeData wData) { }

	// RVA: 0x16741CC Offset: 0x16741CC VA: 0x16741CC
	public uint[] GetLinkSetIdListByClothesID(uint clothesID) { }

	// RVA: 0x16742AC Offset: 0x16742AC VA: 0x16742AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPlayerIdentity // TypeDefIndex: 14630
{

	// Fields
	public int value__; // 0x0
	public const AvatarWardrobeDataManager.EPlayerIdentity LocalPlayer = 0;
	public const AvatarWardrobeDataManager.EPlayerIdentity Teammate = 1;
	public const AvatarWardrobeDataManager.EPlayerIdentity Enemy = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14631
{

	// Fields
	public static readonly AvatarWardrobeDataManager.<>c <>9; // 0x0
	public static Comparison<LegendClothData> <>9__52_0; // 0x8

	// Methods

	// RVA: 0x16747B0 Offset: 0x16747B0 VA: 0x16747B0
	private static void .cctor() { }

	// RVA: 0x1674814 Offset: 0x1674814 VA: 0x1674814
	public void .ctor() { }

	// RVA: 0x167481C Offset: 0x167481C VA: 0x167481C
	internal int <GetSortedLegendClothDataByLegendId>b__52_0(LegendClothData a, LegendClothData b) { }
}
