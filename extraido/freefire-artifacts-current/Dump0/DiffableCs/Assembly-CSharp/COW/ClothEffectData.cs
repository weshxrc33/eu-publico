// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothEffectData : CSVBaseData, IGetId // TypeDefIndex: 11269
{

	// Fields
	public uint quality; // 0x10
	public uint effectMyCloth; // 0x14
	public uint effectTeammateCloth; // 0x18
	public uint effectEnemyCloth; // 0x1C

	// Methods

	// RVA: 0x43F3B80 Offset: 0x43F3B80 VA: 0x43F3B80 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43F3BDC Offset: 0x43F3BDC VA: 0x43F3BDC Slot: 14
	public uint GetId() { }

	// RVA: 0x43F3C34 Offset: 0x43F3C34 VA: 0x43F3C34 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43F3DC4 Offset: 0x43F3DC4 VA: 0x43F3DC4
	public void .ctor() { }

	// RVA: 0x43F3E4C Offset: 0x43F3E4C VA: 0x43F3E4C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43F3E98 Offset: 0x43F3E98 VA: 0x43F3E98
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
