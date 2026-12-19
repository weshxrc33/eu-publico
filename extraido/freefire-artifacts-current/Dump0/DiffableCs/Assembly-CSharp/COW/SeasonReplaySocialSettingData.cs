// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SeasonReplaySocialSettingData : CSVBaseData // TypeDefIndex: 11873
{

	// Fields
	public uint SocialId; // 0x10
	public uint GroupId; // 0x14
	public uint OrderId; // 0x18
	public uint NewOrderId; // 0x1C
	public uint NewGroupId; // 0x20
	public string BRDataDesc; // 0x28
	public string BRTitle; // 0x30
	public string BRDesc; // 0x38
	public string NewBRDesc; // 0x40
	public string CSDataDesc; // 0x48
	public string CSTitle; // 0x50
	public string CSDesc; // 0x58
	public string NewCSDesc; // 0x60

	// Methods

	// RVA: 0x501206C Offset: 0x501206C VA: 0x501206C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50120C8 Offset: 0x50120C8 VA: 0x50120C8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50124C4 Offset: 0x50124C4 VA: 0x50124C4
	public void .ctor() { }

	// RVA: 0x501254C Offset: 0x501254C VA: 0x501254C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5012598 Offset: 0x5012598 VA: 0x5012598
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
