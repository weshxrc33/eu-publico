// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PetActionData : CSVBaseData // TypeDefIndex: 11766
{

	// Fields
	public uint ID; // 0x10
	public int Type; // 0x14
	public float Time; // 0x18
	public int PetID; // 0x1C
	public int PetLevel; // 0x20
	public string ResourceName; // 0x28
	public ResourceID ActionSound; // 0x30
	public ResourceID ActionMoodSound; // 0x34
	public bool IsActive; // 0x38
	public ResourceID AnimResource; // 0x3C
	public ResourceID ActionVFX; // 0x40

	// Methods

	// RVA: 0x4F25080 Offset: 0x4F25080 VA: 0x4F25080 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F250DC Offset: 0x4F250DC VA: 0x4F250DC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F2546C Offset: 0x4F2546C VA: 0x4F2546C
	public void .ctor() { }

	// RVA: 0x4F254F4 Offset: 0x4F254F4 VA: 0x4F254F4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F25540 Offset: 0x4F25540 VA: 0x4F25540
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
