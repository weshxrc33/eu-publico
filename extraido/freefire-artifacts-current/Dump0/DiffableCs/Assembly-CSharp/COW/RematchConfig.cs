// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RematchConfig : CSVBaseData, IGetId // TypeDefIndex: 11833
{

	// Fields
	public int ID; // 0x10
	public float EmergencyEffect; // 0x14
	public int ScanInterval; // 0x18
	public int RematchBrRankingLimit; // 0x1C
	public int BooyahExtraTime; // 0x20
	public int RematchCountdown; // 0x24

	// Methods

	// RVA: 0x4F35780 Offset: 0x4F35780 VA: 0x4F35780 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F357DC Offset: 0x4F357DC VA: 0x4F357DC Slot: 14
	public uint GetId() { }

	// RVA: 0x4F35834 Offset: 0x4F35834 VA: 0x4F35834 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F3588C Offset: 0x4F3588C VA: 0x4F3588C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F358E4 Offset: 0x4F358E4 VA: 0x4F358E4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F35A04 Offset: 0x4F35A04 VA: 0x4F35A04
	public void .ctor() { }

	// RVA: 0x4F35A8C Offset: 0x4F35A8C VA: 0x4F35A8C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F35AD8 Offset: 0x4F35AD8 VA: 0x4F35AD8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F35AE0 Offset: 0x4F35AE0 VA: 0x4F35AE0
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F35AE8 Offset: 0x4F35AE8 VA: 0x4F35AE8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
