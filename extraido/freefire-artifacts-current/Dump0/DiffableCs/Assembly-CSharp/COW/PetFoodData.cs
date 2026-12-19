// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class PetFoodData : CSVBaseData // TypeDefIndex: 11773
{

	// Fields
	public int ID; // 0x10
	public string Name; // 0x18
	public int Exp; // 0x20
	public uint[] SuitPetIDList; // 0x28

	// Methods

	// RVA: 0x4F26390 Offset: 0x4F26390 VA: 0x4F26390 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F263EC Offset: 0x4F263EC VA: 0x4F263EC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F265A8 Offset: 0x4F265A8 VA: 0x4F265A8
	public void .ctor() { }

	// RVA: 0x4F26630 Offset: 0x4F26630 VA: 0x4F26630
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2667C Offset: 0x4F2667C VA: 0x4F2667C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
