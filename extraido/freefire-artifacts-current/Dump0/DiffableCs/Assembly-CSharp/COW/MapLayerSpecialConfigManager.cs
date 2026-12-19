// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MapLayerSpecialConfigManager : SingletonModule<MapLayerSpecialConfigManager> // TypeDefIndex: 11679
{

	// Fields
	private CSVAsyncDataMap<uint, MapLayerSpecialConfig> m_Data; // 0x18
	private Dictionary<uint, Dictionary<string, string>> m_MapNamePosOverrideData; // 0x20
	private Dictionary<Pair<uint, CGNABIPCLIJ>, Dictionary<string, string>> m_ActivityMapNamePosOverrideData; // 0x28
	private CSVAsyncDataPairKeyMap<uint, string, ActivityBuildMapConfig> m_ActivityBuildData; // 0x30

	// Methods

	// RVA: 0x4DD7334 Offset: 0x4DD7334 VA: 0x4DD7334 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4DD73EC Offset: 0x4DD73EC VA: 0x4DD73EC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4DD7798 Offset: 0x4DD7798 VA: 0x4DD7798
	public MapLayerSpecialConfig GetConfigByMapIDAndLayerID(uint mapID, uint layerID) { }

	[IDTag(1)]
	// RVA: 0x4DD7888 Offset: 0x4DD7888 VA: 0x4DD7888
	public Dictionary<string, string> GetMapNamePosOverrideData(uint mapID, uint layerID) { }

	[IDTag(0)]
	// RVA: 0x4DD7948 Offset: 0x4DD7948 VA: 0x4DD7948
	public Dictionary<string, string> GetMapNamePosOverrideData(uint mapID, uint layerID, CGNABIPCLIJ activityType) { }

	// RVA: 0x4DD7C7C Offset: 0x4DD7C7C VA: 0x4DD7C7C
	private Dictionary<string, string> GetLayerMapNamePosOverrideData(uint mapID, uint layerID) { }

	// RVA: 0x4DD7EEC Offset: 0x4DD7EEC VA: 0x4DD7EEC
	private static Dictionary<string, string> ParseMapNamePosOverrideData(string record) { }

	// RVA: 0x4DD7DD4 Offset: 0x4DD7DD4 VA: 0x4DD7DD4
	public ActivityBuildMapConfig GetActivityBuildConfig(uint mapID, CGNABIPCLIJ activityType) { }

	// RVA: 0x4DD8134 Offset: 0x4DD8134 VA: 0x4DD8134
	public static CGNABIPCLIJ ParseActivityType(string activityType) { }

	// RVA: 0x4DD8224 Offset: 0x4DD8224 VA: 0x4DD8224
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11678
{

	// Fields
	public static readonly MapLayerSpecialConfigManager.<>c <>9; // 0x0
	public static Func<MapLayerSpecialConfig, uint> <>9__5_0; // 0x8
	public static Func<ActivityBuildMapConfig, Pair<uint, string>> <>9__5_1; // 0x10

	// Methods

	// RVA: 0x4DD827C Offset: 0x4DD827C VA: 0x4DD827C
	private static void .cctor() { }

	// RVA: 0x4DD82E0 Offset: 0x4DD82E0 VA: 0x4DD82E0
	public void .ctor() { }

	// RVA: 0x4DD82E8 Offset: 0x4DD82E8 VA: 0x4DD82E8
	internal uint <OnInit>b__5_0(MapLayerSpecialConfig record) { }

	// RVA: 0x4DD8308 Offset: 0x4DD8308 VA: 0x4DD8308
	internal Pair<uint, string> <OnInit>b__5_1(ActivityBuildMapConfig record) { }
}
