// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DestructibleObjectConfigData : CSVBaseData, IGetId // TypeDefIndex: 11430
{

	// Fields
	public uint ID; // 0x10
	public uint HP; // 0x14
	public uint HalfDestroyHP; // 0x18
	public uint AlmostDestroyHP; // 0x1C
	public ResourceID HalfDestroyVFX; // 0x20
	public ResourceID AlmostDestroyVFX; // 0x24
	public ResourceID DestroyVFX; // 0x28
	public ResourceID HalfDestroyPrefabResID; // 0x2C
	public ResourceID AlmostDestroyPrefabResID; // 0x30
	public ResourceID NormalPrefabResID; // 0x34
	public ResourceID HalfDestroySound; // 0x38
	public ResourceID AlmostDestroySound; // 0x3C
	public ResourceID DestroySound; // 0x40

	// Methods

	// RVA: 0x487CB00 Offset: 0x487CB00 VA: 0x487CB00 Slot: 14
	public uint GetId() { }

	// RVA: 0x487CB58 Offset: 0x487CB58 VA: 0x487CB58 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x487CBB4 Offset: 0x487CBB4 VA: 0x487CBB4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x487CFCC Offset: 0x487CFCC VA: 0x487CFCC
	public void .ctor() { }

	// RVA: 0x487D09C Offset: 0x487D09C VA: 0x487D09C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x487D0E8 Offset: 0x487D0E8 VA: 0x487D0E8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
