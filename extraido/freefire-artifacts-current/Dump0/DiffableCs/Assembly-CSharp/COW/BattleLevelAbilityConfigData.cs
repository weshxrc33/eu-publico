// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BattleLevelAbilityConfigData : CSVBaseData, IGetId // TypeDefIndex: 11287
{

	// Fields
	public uint AbilityID; // 0x10
	public uint Level; // 0x14
	public string DescKey; // 0x18
	public string AbilityIcon; // 0x20
	public int AbilityType; // 0x28
	public string Param1; // 0x30
	public string Param2; // 0x38
	public uint MaxExp; // 0x40

	// Methods

	// RVA: 0x4510B34 Offset: 0x4510B34 VA: 0x4510B34 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4510B90 Offset: 0x4510B90 VA: 0x4510B90 Slot: 14
	public uint GetId() { }

	// RVA: 0x4510BE8 Offset: 0x4510BE8 VA: 0x4510BE8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4510C40 Offset: 0x4510C40 VA: 0x4510C40 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4510C98 Offset: 0x4510C98 VA: 0x4510C98 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4510E28 Offset: 0x4510E28 VA: 0x4510E28
	public void .ctor() { }

	// RVA: 0x4510EB0 Offset: 0x4510EB0 VA: 0x4510EB0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4510EFC Offset: 0x4510EFC VA: 0x4510EFC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4510F04 Offset: 0x4510F04 VA: 0x4510F04
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4510F0C Offset: 0x4510F0C VA: 0x4510F0C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
