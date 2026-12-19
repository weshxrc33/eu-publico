// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PinData : CSVBaseData, IGetId // TypeDefIndex: 11362
{

	// Fields
	public uint iID; // 0x10
	public uint sortId; // 0x14
	public EPinSourceType sourceType; // 0x18

	// Methods

	// RVA: 0x4637774 Offset: 0x4637774 VA: 0x4637774 Slot: 14
	public uint GetId() { }

	// RVA: 0x46377CC Offset: 0x46377CC VA: 0x46377CC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4637828 Offset: 0x4637828 VA: 0x4637828 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x463797C Offset: 0x463797C VA: 0x463797C
	public void .ctor() { }

	// RVA: 0x4637A04 Offset: 0x4637A04 VA: 0x4637A04
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4637A50 Offset: 0x4637A50 VA: 0x4637A50
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
