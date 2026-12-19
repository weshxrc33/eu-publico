// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponExpansionAbilityConfigData : CSVBaseData, IGetId // TypeDefIndex: 12029
{

	// Fields
	public uint ID; // 0x10
	public uint ExpansionAbilityType; // 0x14
	public ResourceID HudIcon; // 0x18
	public ResourceID SoundFire; // 0x1C
	public ResourceID SoundNoAmmo; // 0x20
	public ResourceID OptionalResID0; // 0x24
	public ResourceID OptionalResID1; // 0x28

	// Methods

	// RVA: 0x519B398 Offset: 0x519B398 VA: 0x519B398 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519B3F4 Offset: 0x519B3F4 VA: 0x519B3F4 Slot: 14
	public uint GetId() { }

	// RVA: 0x519B44C Offset: 0x519B44C VA: 0x519B44C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x519B4A4 Offset: 0x519B4A4 VA: 0x519B4A4 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x519B4FC Offset: 0x519B4FC VA: 0x519B4FC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x519B698 Offset: 0x519B698 VA: 0x519B698
	public void .ctor() { }

	// RVA: 0x519B720 Offset: 0x519B720 VA: 0x519B720
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519B76C Offset: 0x519B76C VA: 0x519B76C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x519B774 Offset: 0x519B774 VA: 0x519B774
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x519B77C Offset: 0x519B77C VA: 0x519B77C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
