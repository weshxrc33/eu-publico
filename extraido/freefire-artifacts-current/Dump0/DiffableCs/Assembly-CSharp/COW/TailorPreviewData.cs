// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TailorPreviewData : CSVBaseData, IGetId // TypeDefIndex: 25065
{

	// Fields
	public uint TailorID; // 0x10
	public uint BasicItemID; // 0x14
	public uint RecommandItemID; // 0x18
	public bool BasicShowOn; // 0x1C

	// Methods

	// RVA: 0x4592CD8 Offset: 0x4592CD8 VA: 0x4592CD8 Slot: 14
	public uint GetId() { }

	// RVA: 0x4592D38 Offset: 0x4592D38 VA: 0x4592D38 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4592D98 Offset: 0x4592D98 VA: 0x4592D98 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4592DFC Offset: 0x4592DFC VA: 0x4592DFC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4592F94 Offset: 0x4592F94 VA: 0x4592F94
	public void .ctor() { }

	// RVA: 0x459301C Offset: 0x459301C VA: 0x459301C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4593024 Offset: 0x4593024 VA: 0x4593024
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4593070 Offset: 0x4593070 VA: 0x4593070
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
