// Dll : Assembly-CSharp.dll
// Namespace: 
public class MallV2TabData : CSVBaseData, IGetId // TypeDefIndex: 21
{

	// Fields
	public uint TabID; // 0x10
	public string TabName; // 0x18
	public int Priority; // 0x20
	public uint MallType; // 0x24
	public uint DiscountIsOpen; // 0x28

	// Methods

	// RVA: 0x153AECC Offset: 0x153AECC VA: 0x153AECC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153AED8 Offset: 0x153AED8 VA: 0x153AED8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153B050 Offset: 0x153B050 VA: 0x153B050 Slot: 14
	public uint GetId() { }

	// RVA: 0x153B058 Offset: 0x153B058 VA: 0x153B058
	public void .ctor() { }
}
