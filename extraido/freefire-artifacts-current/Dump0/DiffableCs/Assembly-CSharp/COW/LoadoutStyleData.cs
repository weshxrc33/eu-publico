// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LoadoutStyleData : CSVBaseData, IGetId // TypeDefIndex: 11642
{

	// Fields
	public uint StyleLoadoutID; // 0x10
	public uint StyleLoadoutLvLimit; // 0x14

	// Methods

	// RVA: 0x4CB3658 Offset: 0x4CB3658 VA: 0x4CB3658 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CB36B4 Offset: 0x4CB36B4 VA: 0x4CB36B4 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CB370C Offset: 0x4CB370C VA: 0x4CB370C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4CB3830 Offset: 0x4CB3830 VA: 0x4CB3830 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CB38D0 Offset: 0x4CB38D0 VA: 0x4CB38D0
	public void .ctor() { }

	// RVA: 0x4CB3958 Offset: 0x4CB3958 VA: 0x4CB3958
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CB39A4 Offset: 0x4CB39A4 VA: 0x4CB39A4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4CB39AC Offset: 0x4CB39AC VA: 0x4CB39AC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
