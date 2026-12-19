// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AirPlaceNameConfigManager : SingletonModule<AirPlaceNameConfigManager> // TypeDefIndex: 11232
{

	// Fields
	private List<EALAGKDDLND> m_AirPlaceNameConfigs; // 0x18
	private Dictionary<ResourceID, List<IACLGAEILIF>> m_PlaceNameDataCache; // 0x20

	// Methods

	// RVA: 0x43E20DC Offset: 0x43E20DC VA: 0x43E20DC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x43E2228 Offset: 0x43E2228 VA: 0x43E2228 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x43E2318 Offset: 0x43E2318 VA: 0x43E2318
	public EALAGKDDLND GetConfigByMapID(int mapID) { }

	// RVA: 0x43E244C Offset: 0x43E244C VA: 0x43E244C
	public void PreloadMapData(int mapID) { }

	// RVA: 0x43E2550 Offset: 0x43E2550 VA: 0x43E2550
	public List<IACLGAEILIF> GetPlaceNameDatas(ResourceID resID) { }

	// RVA: 0x43E26D0 Offset: 0x43E26D0 VA: 0x43E26D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 11231
{

	// Fields
	public int mapID; // 0x10

	// Methods

	// RVA: 0x43E2444 Offset: 0x43E2444 VA: 0x43E2444
	public void .ctor() { }

	// RVA: 0x43E2728 Offset: 0x43E2728 VA: 0x43E2728
	internal bool <GetConfigByMapID>b__0(EALAGKDDLND e) { }
}
