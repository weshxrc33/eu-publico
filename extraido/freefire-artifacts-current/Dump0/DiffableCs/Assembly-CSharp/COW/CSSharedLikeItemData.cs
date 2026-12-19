// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSSharedLikeItemData : CSVBaseData, IGetId // TypeDefIndex: 11414
{

	// Fields
	public uint id; // 0x10
	public string name; // 0x18
	public string desc; // 0x20
	public ResourceID iconRes; // 0x28
	public ResourceID bigIconRes; // 0x2C
	public byte rare; // 0x30

	// Properties
	public string Name { get; }
	public string Description { get; }

	// Methods

	// RVA: 0x475FF3C Offset: 0x475FF3C VA: 0x475FF3C
	public string get_Name() { }

	// RVA: 0x475FFCC Offset: 0x475FFCC VA: 0x475FFCC
	public string get_Description() { }

	// RVA: 0x476005C Offset: 0x476005C VA: 0x476005C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x47600B8 Offset: 0x47600B8 VA: 0x47600B8 Slot: 14
	public uint GetId() { }

	// RVA: 0x4760110 Offset: 0x4760110 VA: 0x4760110 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x476039C Offset: 0x476039C VA: 0x476039C
	public void .ctor() { }

	// RVA: 0x4760424 Offset: 0x4760424 VA: 0x4760424
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4760470 Offset: 0x4760470 VA: 0x4760470
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
