// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SafeZoneDisplayData : CSVBaseData, IGetId // TypeDefIndex: 11853
{

	// Fields
	public string KeyRes; // 0x10
	public uint MinDamage; // 0x18
	public float SoundIntervalCD; // 0x1C
	public ResourceID VFXRes_Black_Blood; // 0x20
	public ResourceID VFXRes; // 0x24
	public ResourceID UIFXRes; // 0x28
	public uint MAXDamage; // 0x2C
	public uint ID; // 0x30

	// Methods

	// RVA: 0x500B3A0 Offset: 0x500B3A0 VA: 0x500B3A0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x500B3FC Offset: 0x500B3FC VA: 0x500B3FC Slot: 14
	public uint GetId() { }

	// RVA: 0x500B454 Offset: 0x500B454 VA: 0x500B454 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x500B4AC Offset: 0x500B4AC VA: 0x500B4AC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x500B504 Offset: 0x500B504 VA: 0x500B504 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x500B6C8 Offset: 0x500B6C8 VA: 0x500B6C8
	public void .ctor() { }

	// RVA: 0x500B750 Offset: 0x500B750 VA: 0x500B750
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x500B79C Offset: 0x500B79C VA: 0x500B79C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x500B7A4 Offset: 0x500B7A4 VA: 0x500B7A4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x500B7AC Offset: 0x500B7AC VA: 0x500B7AC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
