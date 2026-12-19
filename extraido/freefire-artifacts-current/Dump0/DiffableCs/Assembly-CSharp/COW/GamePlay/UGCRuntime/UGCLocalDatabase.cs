// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCLocalDatabase : IUGCLocalDatabase // TypeDefIndex: 38467
{

	// Fields
	private readonly UGCRuntime m_UGCRuntime; // 0x10
	private readonly string m_WorkshopCode; // 0x18
	private Dictionary<string, HCBIMANOOJO> m_NormalTables; // 0x20
	private HashSet<string> m_DirtyMap; // 0x28

	// Methods

	// RVA: 0x6FF1918 Offset: 0x6FF1918 VA: 0x6FF1918
	public void .ctor(UGCRuntime ugcRuntime, string workshopCode) { }

	// RVA: 0x6FF1A28 Offset: 0x6FF1A28 VA: 0x6FF1A28 Slot: 8
	public void Close() { }

	// RVA: 0x6FF1C34 Offset: 0x6FF1C34 VA: 0x6FF1C34 Slot: 4
	public HCBIMANOOJO.NMEHPNDEGMG GetNormalTableData(GetUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FF1F44 Offset: 0x6FF1F44 VA: 0x6FF1F44 Slot: 5
	public HCBIMANOOJO.NMEHPNDEGMG SetNormalTableData(SetUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FF2210 Offset: 0x6FF2210 VA: 0x6FF2210 Slot: 6
	public HCBIMANOOJO.NMEHPNDEGMG DeleteNormalTableData(DeleteUGCDatabaseNormalDataRequest req) { }

	// RVA: 0x6FF1A88 Offset: 0x6FF1A88 VA: 0x6FF1A88 Slot: 7
	public void Commit() { }

	// RVA: 0x6FF1D98 Offset: 0x6FF1D98 VA: 0x6FF1D98
	private HCBIMANOOJO GetNormalTable(string tableName, bool createIfMissing = false) { }

	// RVA: 0x6FF2630 Offset: 0x6FF2630 VA: 0x6FF2630
	private bool LoadLocalTable(string tableName) { }

	// RVA: 0x6FF2418 Offset: 0x6FF2418 VA: 0x6FF2418
	private bool SaveLocalTable(string tableName) { }

	// RVA: 0x6FF2854 Offset: 0x6FF2854 VA: 0x6FF2854
	private string GetLocalFilePath(string workshopCode, string tableName) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 38464
{

	// Fields
	public GetUGCDatabaseNormalDataRequest req; // 0x10

	// Methods

	// RVA: 0x6FF1D90 Offset: 0x6FF1D90 VA: 0x6FF1D90
	public void .ctor() { }

	// RVA: 0x6FF2B7C Offset: 0x6FF2B7C VA: 0x6FF2B7C
	internal bool <GetNormalTableData>b__0(HCBIMANOOJO.NMEHPNDEGMG x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 38465
{

	// Fields
	public SetUGCDatabaseNormalDataRequest req; // 0x10

	// Methods

	// RVA: 0x6FF2208 Offset: 0x6FF2208 VA: 0x6FF2208
	public void .ctor() { }

	// RVA: 0x6FF2BE0 Offset: 0x6FF2BE0 VA: 0x6FF2BE0
	internal bool <SetNormalTableData>b__0(HCBIMANOOJO.NMEHPNDEGMG x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 38466
{

	// Fields
	public DeleteUGCDatabaseNormalDataRequest req; // 0x10

	// Methods

	// RVA: 0x6FF2410 Offset: 0x6FF2410 VA: 0x6FF2410
	public void .ctor() { }

	// RVA: 0x6FF2C44 Offset: 0x6FF2C44 VA: 0x6FF2C44
	internal bool <DeleteNormalTableData>b__0(HCBIMANOOJO.NMEHPNDEGMG x) { }
}
