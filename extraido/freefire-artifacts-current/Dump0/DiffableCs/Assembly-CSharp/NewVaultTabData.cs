// Dll : Assembly-CSharp.dll
// Namespace: 
public class NewVaultTabData : CSVBaseData, IGetId // TypeDefIndex: 23
{

	// Fields
	public int TabID; // 0x10
	public string TabName; // 0x18
	public int Priority; // 0x20
	public int IsHide; // 0x24

	// Methods

	// RVA: 0x153B334 Offset: 0x153B334 VA: 0x153B334 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153B340 Offset: 0x153B340 VA: 0x153B340 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153B480 Offset: 0x153B480 VA: 0x153B480 Slot: 14
	public uint GetId() { }

	// RVA: 0x153B488 Offset: 0x153B488 VA: 0x153B488
	public void .ctor() { }
}
