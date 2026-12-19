// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VeteranData : CSVBaseData // TypeDefIndex: 12017
{

	// Fields
	public string Region; // 0x10
	public int LeaveDays; // 0x18
	public int VeteranDuration; // 0x1C
	public int VeteranLevel; // 0x20

	// Methods

	// RVA: 0x50E4E10 Offset: 0x50E4E10 VA: 0x50E4E10 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50E4E68 Offset: 0x50E4E68 VA: 0x50E4E68 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50E5024 Offset: 0x50E5024 VA: 0x50E5024
	public void .ctor() { }

	// RVA: 0x50E50AC Offset: 0x50E50AC VA: 0x50E50AC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50E50F8 Offset: 0x50E50F8 VA: 0x50E50F8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
