// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSLoadoutAttackSetData : CSVBaseData, IGetId // TypeDefIndex: 11401
{

	// Fields
	public string DescKey; // 0x10
	public uint[] ReinforceCost; // 0x18
	public uint Stock; // 0x20
	public uint Magezine; // 0x24
	public uint Foregrip; // 0x28
	public uint Muzzle; // 0x2C
	public uint id; // 0x30
	public uint type; // 0x34

	// Methods

	// RVA: 0x475A54C Offset: 0x475A54C VA: 0x475A54C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4759CF8 Offset: 0x4759CF8 VA: 0x4759CF8 Slot: 14
	public uint GetId() { }

	// RVA: 0x475A5A8 Offset: 0x475A5A8 VA: 0x475A5A8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x475A600 Offset: 0x475A600 VA: 0x475A600 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x475A658 Offset: 0x475A658 VA: 0x475A658 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x475A7B0 Offset: 0x475A7B0 VA: 0x475A7B0
	public void .ctor() { }

	// RVA: 0x475A838 Offset: 0x475A838 VA: 0x475A838
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x475A884 Offset: 0x475A884 VA: 0x475A884
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x475A88C Offset: 0x475A88C VA: 0x475A88C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x475A894 Offset: 0x475A894 VA: 0x475A894
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
