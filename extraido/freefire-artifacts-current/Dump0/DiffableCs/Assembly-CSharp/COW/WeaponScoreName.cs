// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponScoreName : CSVBaseData, IComparable<WeaponScoreName> // TypeDefIndex: 11342
{

	// Fields
	public string scoreName; // 0x10
	public string scoreName2; // 0x18
	public uint sort; // 0x20
	public uint scoreId; // 0x24
	public string description; // 0x28

	// Methods

	// RVA: 0x4627BF4 Offset: 0x4627BF4 VA: 0x4627BF4 Slot: 14
	public int CompareTo(WeaponScoreName other) { }

	// RVA: 0x4627C68 Offset: 0x4627C68 VA: 0x4627C68 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4627CC4 Offset: 0x4627CC4 VA: 0x4627CC4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4627F18 Offset: 0x4627F18 VA: 0x4627F18
	public void .ctor() { }

	// RVA: 0x4627FA0 Offset: 0x4627FA0 VA: 0x4627FA0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4627FEC Offset: 0x4627FEC VA: 0x4627FEC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
