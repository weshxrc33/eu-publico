// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponGunFeelTuningData : CSVBaseData, IGetId // TypeDefIndex: 12032
{

	// Fields
	public uint profile_id; // 0x10
	public uint weapon_id; // 0x14
	public bool replace_accuracy_with_recoil; // 0x18

	// Methods

	// RVA: 0x519CBD0 Offset: 0x519CBD0 VA: 0x519CBD0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x519CC2C Offset: 0x519CC2C VA: 0x519CC2C Slot: 14
	public uint GetId() { }

	// RVA: 0x519CC84 Offset: 0x519CC84 VA: 0x519CC84 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x519CCDC Offset: 0x519CCDC VA: 0x519CCDC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x519CD34 Offset: 0x519CD34 VA: 0x519CD34 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x519CDF0 Offset: 0x519CDF0 VA: 0x519CDF0
	public void .ctor() { }

	// RVA: 0x519CE78 Offset: 0x519CE78 VA: 0x519CE78
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x519CEC4 Offset: 0x519CEC4 VA: 0x519CEC4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x519CECC Offset: 0x519CECC VA: 0x519CECC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x519CED4 Offset: 0x519CED4 VA: 0x519CED4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
