// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewPlayerLevelUpLimitTimeData : CSVBaseData // TypeDefIndex: 11709
{

	// Fields
	public string DateOB52; // 0x10
	public uint LevelUpperLimit; // 0x18
	public uint NewPlayerDays; // 0x1C
	public uint StoreLevel; // 0x20
	public uint NewBieOfferDays; // 0x24

	// Methods

	// RVA: 0x4DDF794 Offset: 0x4DDF794 VA: 0x4DDF794 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDF81C Offset: 0x4DDF81C VA: 0x4DDF81C
	public ulong GetDateOB52Timestamp() { }

	// RVA: 0x4DDFB48 Offset: 0x4DDFB48 VA: 0x4DDFB48 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDFC50 Offset: 0x4DDFC50 VA: 0x4DDFC50
	public void .ctor() { }

	// RVA: 0x4DDFCD8 Offset: 0x4DDFCD8 VA: 0x4DDFCD8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDFD24 Offset: 0x4DDFD24 VA: 0x4DDFD24
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
