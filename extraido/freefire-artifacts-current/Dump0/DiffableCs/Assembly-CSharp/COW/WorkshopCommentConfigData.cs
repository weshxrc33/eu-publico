// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopCommentConfigData : CSVBaseData, IEventContext // TypeDefIndex: 12076
{

	// Fields
	public uint ID; // 0x10
	public uint Type; // 0x14
	public string Key; // 0x18
	public uint Group; // 0x20
	public uint Rank; // 0x24
	public uint[] IncludeTag; // 0x28

	// Methods

	// RVA: 0x51A8F48 Offset: 0x51A8F48 VA: 0x51A8F48 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51A8FA4 Offset: 0x51A8FA4 VA: 0x51A8FA4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x51A91B8 Offset: 0x51A91B8 VA: 0x51A91B8
	public void .ctor() { }

	// RVA: 0x51A9240 Offset: 0x51A9240 VA: 0x51A9240
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51A928C Offset: 0x51A928C VA: 0x51A928C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
