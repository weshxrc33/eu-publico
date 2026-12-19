// Dll : Assembly-CSharp.dll
// Namespace: 
public class VirtualBrandGainData : CSVBaseData, IGetId // TypeDefIndex: 31
{

	// Fields
	public uint BrandID; // 0x10
	public ResourceID GainAnim; // 0x14
	public ResourceID GainAnimA; // 0x18
	public ResourceID GainStatu; // 0x1C

	// Methods

	// RVA: 0x153C7DC Offset: 0x153C7DC VA: 0x153C7DC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153C984 Offset: 0x153C984 VA: 0x153C984 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153C990 Offset: 0x153C990 VA: 0x153C990 Slot: 14
	public uint GetId() { }

	// RVA: 0x153C998 Offset: 0x153C998 VA: 0x153C998
	public void .ctor() { }
}
