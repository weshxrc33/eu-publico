// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCResourceCSV : UGCResource // TypeDefIndex: 33337
{

	// Fields
	private static readonly Dictionary<string, List<List<object>>> s_CsvDataCache; // 0x0
	private List<List<object>> m_CSVData; // 0x50

	// Properties
	public List<List<object>> CSVData { get; }

	// Methods

	// RVA: 0x590E188 Offset: 0x590E188 VA: 0x590E188
	public List<List<object>> get_CSVData() { }

	// RVA: 0x590E1E8 Offset: 0x590E1E8 VA: 0x590E1E8
	public static void ClearCache() { }

	// RVA: 0x590E29C Offset: 0x590E29C VA: 0x590E29C Slot: 6
	public override bool LoadFromData(byte[] data) { }

	// RVA: 0x590F27C Offset: 0x590F27C VA: 0x590F27C
	public static List<List<object>> GetCSVData(string ffResNameOrUUID) { }

	// RVA: 0x590F48C Offset: 0x590F48C VA: 0x590F48C
	public void .ctor() { }

	// RVA: 0x590F49C Offset: 0x590F49C VA: 0x590F49C
	private static void .cctor() { }

	// RVA: 0x590F530 Offset: 0x590F530 VA: 0x590F530
	public bool <>iFixBaseProxy_LoadFromData(byte[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 33336
{

	// Fields
	public List<List<object>> data; // 0x10
	public string ffResNameOrUUID; // 0x18

	// Methods

	// RVA: 0x590F484 Offset: 0x590F484 VA: 0x590F484
	public void .ctor() { }

	// RVA: 0x590F594 Offset: 0x590F594 VA: 0x590F594
	internal void <GetCSVData>b__0(bool succ, UGCResourceCSV resObj) { }
}
