// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionTrialData : CSVBaseData, IGetId // TypeDefIndex: 11375
{

	// Fields
	public string[] Region; // 0x10
	public uint Item; // 0x18

	// Methods

	// RVA: 0x463BCE8 Offset: 0x463BCE8 VA: 0x463BCE8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x463BD44 Offset: 0x463BD44 VA: 0x463BD44 Slot: 14
	public uint GetId() { }

	// RVA: 0x463BD9C Offset: 0x463BD9C VA: 0x463BD9C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x463BDF4 Offset: 0x463BDF4 VA: 0x463BDF4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x463BE4C Offset: 0x463BE4C VA: 0x463BE4C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x463BEEC Offset: 0x463BEEC VA: 0x463BEEC
	public void .ctor() { }

	// RVA: 0x463BF74 Offset: 0x463BF74 VA: 0x463BF74
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x463BFC0 Offset: 0x463BFC0 VA: 0x463BFC0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x463BFC8 Offset: 0x463BFC8 VA: 0x463BFC8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x463BFD0 Offset: 0x463BFD0 VA: 0x463BFD0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
