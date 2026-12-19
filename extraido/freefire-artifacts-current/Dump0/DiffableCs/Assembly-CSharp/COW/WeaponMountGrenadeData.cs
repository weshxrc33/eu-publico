// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponMountGrenadeData : CSVBaseData, IGetId // TypeDefIndex: 12035
{

	// Fields
	public int IntervalPercent; // 0x10
	public int Count; // 0x14
	public float CD; // 0x18
	public string TriggerParam; // 0x20
	public uint GrenadeId; // 0x28
	public uint TriggerType; // 0x2C
	public uint MountType; // 0x30
	public uint WeaponId; // 0x34

	// Methods

	// RVA: 0x519D060 Offset: 0x519D060 VA: 0x519D060 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x519D240 Offset: 0x519D240 VA: 0x519D240 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519D29C Offset: 0x519D29C VA: 0x519D29C Slot: 14
	public uint GetId() { }

	// RVA: 0x519D2F4 Offset: 0x519D2F4 VA: 0x519D2F4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x519D34C Offset: 0x519D34C VA: 0x519D34C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x519D3A4 Offset: 0x519D3A4 VA: 0x519D3A4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x519D4B0 Offset: 0x519D4B0 VA: 0x519D4B0
	public void .ctor() { }

	// RVA: 0x519D538 Offset: 0x519D538 VA: 0x519D538
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x519D540 Offset: 0x519D540 VA: 0x519D540
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519D58C Offset: 0x519D58C VA: 0x519D58C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x519D594 Offset: 0x519D594 VA: 0x519D594
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x519D59C Offset: 0x519D59C VA: 0x519D59C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
