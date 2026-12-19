// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopCreateNewManager : SingletonModule<WorkshopCreateNewManager> // TypeDefIndex: 12087
{

	// Fields
	private List<WorkshopCreateNewConfigData> m_ModeList; // 0x18
	private List<WorkshopCreateNewConfigData> m_MapList; // 0x20
	private List<string> m_NewModeList; // 0x28
	private List<string> m_NewMapList; // 0x30
	private uint m_DefaultMode; // 0x38
	private uint m_DefaultMap; // 0x3C
	private bool m_CustomTemplateActivated; // 0x40

	// Methods

	// RVA: 0x51AAA40 Offset: 0x51AAA40 VA: 0x51AAA40 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x51AB3DC Offset: 0x51AB3DC VA: 0x51AB3DC
	public List<WorkshopCreateNewConfigData> GetModeList() { }

	// RVA: 0x51AB434 Offset: 0x51AB434 VA: 0x51AB434
	public List<WorkshopCreateNewConfigData> GetMapList() { }

	// RVA: 0x51AB48C Offset: 0x51AB48C VA: 0x51AB48C
	public uint GetDataTemplateID(uint id) { }

	// RVA: 0x51AB5B8 Offset: 0x51AB5B8 VA: 0x51AB5B8
	public WorkshopCreateNewConfigData GetDataByTemplateID(int id) { }

	// RVA: 0x51AB6D8 Offset: 0x51AB6D8 VA: 0x51AB6D8
	public WorkshopCreateNewConfigData GetDataByMapID(int id) { }

	// RVA: 0x51AB7F8 Offset: 0x51AB7F8 VA: 0x51AB7F8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x51AB8CC Offset: 0x51AB8CC VA: 0x51AB8CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 12084
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x51AB5B0 Offset: 0x51AB5B0 VA: 0x51AB5B0
	public void .ctor() { }

	// RVA: 0x51ABA10 Offset: 0x51ABA10 VA: 0x51ABA10
	internal bool <GetDataTemplateID>b__0(WorkshopCreateNewConfigData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 12085
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x51AB6D0 Offset: 0x51AB6D0 VA: 0x51AB6D0
	public void .ctor() { }

	// RVA: 0x51ABA34 Offset: 0x51ABA34 VA: 0x51ABA34
	internal bool <GetDataByTemplateID>b__0(WorkshopCreateNewConfigData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 12086
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x51AB7F0 Offset: 0x51AB7F0 VA: 0x51AB7F0
	public void .ctor() { }

	// RVA: 0x51ABA58 Offset: 0x51ABA58 VA: 0x51ABA58
	internal bool <GetDataByMapID>b__0(WorkshopCreateNewConfigData x) { }
}
