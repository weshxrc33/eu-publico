// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LoadoutTagData : CSVBaseData, IGetId // TypeDefIndex: 11646
{

	// Fields
	public uint iID; // 0x10
	public string tagDesc; // 0x18
	public string baseColorCode; // 0x20

	// Methods

	// RVA: 0x4CB48E8 Offset: 0x4CB48E8 VA: 0x4CB48E8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CB4944 Offset: 0x4CB4944 VA: 0x4CB4944 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CB499C Offset: 0x4CB499C VA: 0x4CB499C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4CB4B24 Offset: 0x4CB4B24 VA: 0x4CB4B24
	public void .ctor() { }

	// RVA: 0x4CB4BAC Offset: 0x4CB4BAC VA: 0x4CB4BAC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CB4BF8 Offset: 0x4CB4BF8 VA: 0x4CB4BF8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
