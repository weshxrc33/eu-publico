// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopModeTagData : CSVBaseData // TypeDefIndex: 27387
{

	// Fields
	public uint ID; // 0x10
	public string Comment; // 0x18
	public string TagKey; // 0x20
	public bool IsObsolete; // 0x28
	public int TagFilter; // 0x2C
	public int TagColor; // 0x30
	public int Priority; // 0x34
	public uint CraftlandTagType; // 0x38

	// Methods

	// RVA: 0x4DA63A8 Offset: 0x4DA63A8 VA: 0x4DA63A8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DA640C Offset: 0x4DA640C VA: 0x4DA640C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DA66B0 Offset: 0x4DA66B0 VA: 0x4DA66B0
	public void .ctor() { }

	// RVA: 0x4DA6738 Offset: 0x4DA6738 VA: 0x4DA6738
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DA6784 Offset: 0x4DA6784 VA: 0x4DA6784
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
