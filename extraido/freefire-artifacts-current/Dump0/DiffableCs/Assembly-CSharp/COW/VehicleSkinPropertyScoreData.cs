// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VehicleSkinPropertyScoreData : CSVBaseData // TypeDefIndex: 12016
{

	// Fields
	public uint ID; // 0x10
	public string Name; // 0x18
	public string Region; // 0x20
	public int Damage; // 0x28
	public int Speed; // 0x2C
	public int Acceleration; // 0x30
	public int ReduceDamage; // 0x34
	public int HP; // 0x38
	public int Controllabilty; // 0x3C

	// Methods

	// RVA: 0x50E4A34 Offset: 0x50E4A34 VA: 0x50E4A34 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50E4A90 Offset: 0x50E4A90 VA: 0x50E4A90 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50E4D34 Offset: 0x50E4D34 VA: 0x50E4D34
	public void .ctor() { }

	// RVA: 0x50E4DBC Offset: 0x50E4DBC VA: 0x50E4DBC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50E4E08 Offset: 0x50E4E08 VA: 0x50E4E08
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
