// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BirthdayConfigData : CSVBaseData, IGetId // TypeDefIndex: 11294
{

	// Fields
	public uint Sort; // 0x10
	public uint DaysConfig; // 0x14
	public string Key; // 0x18
	public uint AchID; // 0x20
	public string BirthdayCdn; // 0x28
	public string BirthdayNumCdn; // 0x30
	public string BirthdayDuckCdn; // 0x38
	public string BirthdayGiftCdn1; // 0x40
	public string BirthdayGiftCdn2; // 0x48
	public string BirthdayGiftCdn3; // 0x50
	public uint AwardType; // 0x58
	public uint AwardId; // 0x5C
	public uint AwardNum; // 0x60

	// Methods

	// RVA: 0x4513298 Offset: 0x4513298 VA: 0x4513298 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x45132F4 Offset: 0x45132F4 VA: 0x45132F4 Slot: 14
	public uint GetId() { }

	// RVA: 0x451334C Offset: 0x451334C VA: 0x451334C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x45133A4 Offset: 0x45133A4 VA: 0x45133A4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x45133FC Offset: 0x45133FC VA: 0x45133FC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4513650 Offset: 0x4513650 VA: 0x4513650
	public void .ctor() { }

	// RVA: 0x45136D8 Offset: 0x45136D8 VA: 0x45136D8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4513724 Offset: 0x4513724 VA: 0x4513724
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x451372C Offset: 0x451372C VA: 0x451372C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4513734 Offset: 0x4513734 VA: 0x4513734
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
