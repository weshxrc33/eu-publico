// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PortalInfo : CSVBaseData, IGetId // TypeDefIndex: 11794
{

	// Fields
	public string Name; // 0x10
	public ResourceID ResourceID; // 0x18
	public ResourceID SafeZoneEffect; // 0x1C
	public uint ID; // 0x20

	// Methods

	// RVA: 0x4F2C2E0 Offset: 0x4F2C2E0 VA: 0x4F2C2E0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2C33C Offset: 0x4F2C33C VA: 0x4F2C33C Slot: 14
	public uint GetId() { }

	// RVA: 0x4F2C394 Offset: 0x4F2C394 VA: 0x4F2C394 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F2C3EC Offset: 0x4F2C3EC VA: 0x4F2C3EC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F2C444 Offset: 0x4F2C444 VA: 0x4F2C444 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F2C58C Offset: 0x4F2C58C VA: 0x4F2C58C
	public void .ctor() { }

	// RVA: 0x4F2C614 Offset: 0x4F2C614 VA: 0x4F2C614
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2C660 Offset: 0x4F2C660 VA: 0x4F2C660
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F2C668 Offset: 0x4F2C668 VA: 0x4F2C668
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F2C670 Offset: 0x4F2C670 VA: 0x4F2C670
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
