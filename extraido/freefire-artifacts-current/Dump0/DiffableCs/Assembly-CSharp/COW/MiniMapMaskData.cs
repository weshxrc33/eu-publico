// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MiniMapMaskData : CSVBaseData, IGetId // TypeDefIndex: 11670
{

	// Fields
	public uint MapID; // 0x10
	public string IDDef; // 0x18
	public uint IsSpecifiMap; // 0x20

	// Methods

	// RVA: 0x4CBC378 Offset: 0x4CBC378 VA: 0x4CBC378 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CBC3D4 Offset: 0x4CBC3D4 VA: 0x4CBC3D4 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CBC42C Offset: 0x4CBC42C VA: 0x4CBC42C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4CBC58C Offset: 0x4CBC58C VA: 0x4CBC58C
	public void .ctor() { }

	// RVA: 0x4CBC614 Offset: 0x4CBC614 VA: 0x4CBC614
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CBC660 Offset: 0x4CBC660 VA: 0x4CBC660
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
