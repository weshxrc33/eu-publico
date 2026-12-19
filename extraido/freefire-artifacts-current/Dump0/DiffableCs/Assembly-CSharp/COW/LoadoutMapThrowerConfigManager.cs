// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LoadoutMapThrowerConfigManager : SingletonModule<LoadoutMapThrowerConfigManager> // TypeDefIndex: 11640
{

	// Fields
	private CSVAsyncDataMap<uint, LoadoutMapThrower> m_DictIdToConfig; // 0x18
	private List<LoadoutMapThrower> m_CanUseConfig; // 0x20
	private string m_CurMapConfigKey; // 0x28
	private Dictionary<int, List<LoadoutMapThrowerConfigManager.LoadoutMapThrowerConfigItem>> m_InGameMapThrowerPointDict; // 0x30
	private float m_OuterRadius; // 0x38
	public Vector3 MapThrowerPosition; // 0x3C

	// Properties
	public float OuterRadius { get; set; }

	// Methods

	// RVA: 0x4CB066C Offset: 0x4CB066C VA: 0x4CB066C
	public float get_OuterRadius() { }

	// RVA: 0x4CB06C4 Offset: 0x4CB06C4 VA: 0x4CB06C4
	public void set_OuterRadius(float value) { }

	// RVA: 0x4CB0730 Offset: 0x4CB0730 VA: 0x4CB0730 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4CB08B8 Offset: 0x4CB08B8 VA: 0x4CB08B8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4CB09B8 Offset: 0x4CB09B8 VA: 0x4CB09B8
	public List<LoadoutMapThrower> GetCurCanUseMapThrowerItems() { }

	// RVA: 0x4CB0F10 Offset: 0x4CB0F10 VA: 0x4CB0F10
	public LoadoutMapThrower GetMapThrowerConfigByIndex(uint index) { }

	// RVA: 0x4CB0FE0 Offset: 0x4CB0FE0 VA: 0x4CB0FE0
	public LoadoutMapThrower GetMapThrowerConfigByType(uint subType) { }

	// RVA: 0x4CB1224 Offset: 0x4CB1224 VA: 0x4CB1224
	public List<Vector3> GetMapThrowerPoint(int zoneIndex, int teamIndex) { }

	// RVA: 0x4CB17AC Offset: 0x4CB17AC VA: 0x4CB17AC
	private void InitInGameMapThrowerPointConfig(string mapName, string layerName) { }

	// RVA: 0x4CB2AE0 Offset: 0x4CB2AE0 VA: 0x4CB2AE0
	private Vector3 JsonData2Vector3(JsonData position) { }

	// RVA: 0x4CB2F98 Offset: 0x4CB2F98 VA: 0x4CB2F98
	public static bool CheckMapThrowerValid() { }

	// RVA: 0x4CB30E8 Offset: 0x4CB30E8 VA: 0x4CB30E8
	public static bool IsMapLoadout(uint subType) { }

	// RVA: 0x4CB3148 Offset: 0x4CB3148 VA: 0x4CB3148
	public static void RecordQuickUseMapThrowerItemId(uint itemId) { }

	// RVA: 0x4CB3208 Offset: 0x4CB3208 VA: 0x4CB3208
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LoadoutMapThrowerConfigItem // TypeDefIndex: 11638
{

	// Fields
	public int TeamIndex; // 0x10
	public List<Vector3> Position; // 0x18

	// Methods

	// RVA: 0x4CB2AD8 Offset: 0x4CB2AD8 VA: 0x4CB2AD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11639
{

	// Fields
	public static readonly LoadoutMapThrowerConfigManager.<>c <>9; // 0x0
	public static Comparison<LoadoutMapThrower> <>9__12_0; // 0x8

	// Methods

	// RVA: 0x4CB32C0 Offset: 0x4CB32C0 VA: 0x4CB32C0
	private static void .cctor() { }

	// RVA: 0x4CB3324 Offset: 0x4CB3324 VA: 0x4CB3324
	public void .ctor() { }

	// RVA: 0x4CB332C Offset: 0x4CB332C VA: 0x4CB332C
	internal int <GetCurCanUseMapThrowerItems>b__12_0(LoadoutMapThrower a, LoadoutMapThrower b) { }
}
