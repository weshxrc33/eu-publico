// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HighlightEventPriorityData : CSVBaseData, IGetId // TypeDefIndex: 11520
{

	// Fields
	public uint Priority; // 0x10
	public uint EventID; // 0x14

	// Methods

	// RVA: 0x49BDED4 Offset: 0x49BDED4 VA: 0x49BDED4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BDF30 Offset: 0x49BDF30 VA: 0x49BDF30 Slot: 14
	public uint GetId() { }

	// RVA: 0x49BDF88 Offset: 0x49BDF88 VA: 0x49BDF88 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BDFE0 Offset: 0x49BDFE0 VA: 0x49BDFE0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49BE038 Offset: 0x49BE038 VA: 0x49BE038 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BE0D8 Offset: 0x49BE0D8 VA: 0x49BE0D8
	public void .ctor() { }

	// RVA: 0x49BE160 Offset: 0x49BE160 VA: 0x49BE160
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BE1AC Offset: 0x49BE1AC VA: 0x49BE1AC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BE1B4 Offset: 0x49BE1B4 VA: 0x49BE1B4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49BE1BC Offset: 0x49BE1BC VA: 0x49BE1BC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
