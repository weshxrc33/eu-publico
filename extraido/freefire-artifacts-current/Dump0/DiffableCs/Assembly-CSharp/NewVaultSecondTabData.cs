// Dll : Assembly-CSharp.dll
// Namespace: 
public class NewVaultSecondTabData : CSVBaseData, IGetId // TypeDefIndex: 24
{

	// Fields
	public int SecondTabID; // 0x10
	public int TabID; // 0x14
	public string Icon; // 0x18
	public ResourceID IconRes; // 0x20
	public int Priority; // 0x24
	public int IsHide; // 0x28
	public int Modifier; // 0x2C
	public int IsNeedFilter; // 0x30

	// Methods

	// RVA: 0x153B530 Offset: 0x153B530 VA: 0x153B530 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153B53C Offset: 0x153B53C VA: 0x153B53C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153B714 Offset: 0x153B714 VA: 0x153B714 Slot: 14
	public uint GetId() { }

	// RVA: 0x153B71C Offset: 0x153B71C VA: 0x153B71C
	public void .ctor() { }
}
