// Dll : Assembly-CSharp.dll
// Namespace: COW
public class QuickUseMedkitSortConfigData : CSVBaseData, IGetId // TypeDefIndex: 11812
{

	// Fields
	public uint id; // 0x10
	public int[] states; // 0x18
	public int[] item_sort; // 0x20

	// Methods

	// RVA: 0x4F30400 Offset: 0x4F30400 VA: 0x4F30400 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F3045C Offset: 0x4F3045C VA: 0x4F3045C Slot: 14
	public uint GetId() { }

	// RVA: 0x4F304B4 Offset: 0x4F304B4 VA: 0x4F304B4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F3062C Offset: 0x4F3062C VA: 0x4F3062C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F306E8 Offset: 0x4F306E8 VA: 0x4F306E8
	public void .ctor() { }

	// RVA: 0x4F30770 Offset: 0x4F30770 VA: 0x4F30770
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F307BC Offset: 0x4F307BC VA: 0x4F307BC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4F307C4 Offset: 0x4F307C4 VA: 0x4F307C4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
