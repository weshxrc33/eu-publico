// Dll : Assembly-CSharp.dll
// Namespace: 
public class MallV2SecondTabData : CSVBaseData, IGetId // TypeDefIndex: 22
{

	// Fields
	public uint SecondTabID; // 0x10
	public uint TabID; // 0x14
	public string Icon; // 0x18
	public int Priority; // 0x20
	public uint StyleType; // 0x24

	// Methods

	// RVA: 0x153B100 Offset: 0x153B100 VA: 0x153B100 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153B10C Offset: 0x153B10C VA: 0x153B10C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153B284 Offset: 0x153B284 VA: 0x153B284 Slot: 14
	public uint GetId() { }

	// RVA: 0x153B28C Offset: 0x153B28C VA: 0x153B28C
	public void .ctor() { }
}
