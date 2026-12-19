// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AIRegionalAllocationTableDataManager : SingletonModule<AIRegionalAllocationTableDataManager> // TypeDefIndex: 24673
{

	// Fields
	private CSVAsyncDataMap<uint, AIRegionalAllocationTableData> m_Dict; // 0x18
	private Dictionary<string, List<string>> m_DictRegionToData; // 0x20

	// Methods

	// RVA: 0x44A39B0 Offset: 0x44A39B0 VA: 0x44A39B0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44A3F08 Offset: 0x44A3F08 VA: 0x44A3F08 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44A3FBC Offset: 0x44A3FBC VA: 0x44A3FBC
	public List<string> GetLanguageByRegion(string region) { }

	// RVA: 0x44A40D8 Offset: 0x44A40D8 VA: 0x44A40D8 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x44A4138 Offset: 0x44A4138 VA: 0x44A4138
	public void .ctor() { }

	// RVA: 0x44A4234 Offset: 0x44A4234 VA: 0x44A4234
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24672
{

	// Fields
	public static readonly AIRegionalAllocationTableDataManager.<>c <>9; // 0x0
	public static Func<AIRegionalAllocationTableData, uint> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x44A4294 Offset: 0x44A4294 VA: 0x44A4294
	private static void .cctor() { }

	// RVA: 0x44A42F8 Offset: 0x44A42F8 VA: 0x44A42F8
	public void .ctor() { }

	// RVA: 0x44A4300 Offset: 0x44A4300 VA: 0x44A4300
	internal uint <OnInit>b__2_0(AIRegionalAllocationTableData value) { }
}
