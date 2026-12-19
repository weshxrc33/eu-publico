// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ExtraPassiveDeviceData : CSVBaseData, IGetId // TypeDefIndex: 11454
{

	// Fields
	public string button_icon; // 0x10
	public int passive_device_type; // 0x18
	public uint id; // 0x1C

	// Methods

	// RVA: 0x4884588 Offset: 0x4884588 VA: 0x4884588 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4884654 Offset: 0x4884654 VA: 0x4884654 Slot: 14
	public uint GetId() { }

	// RVA: 0x48846AC Offset: 0x48846AC VA: 0x48846AC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4884708 Offset: 0x4884708 VA: 0x4884708 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4884760 Offset: 0x4884760 VA: 0x4884760
	public void .ctor() { }

	// RVA: 0x48847E8 Offset: 0x48847E8 VA: 0x48847E8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x48847F0 Offset: 0x48847F0 VA: 0x48847F0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x488483C Offset: 0x488483C VA: 0x488483C
	public uint <>iFixBaseProxy_GetUIntKey() { }
}
