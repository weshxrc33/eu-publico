// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponSkinUpgradeConfig : CSVBaseData // TypeDefIndex: 12044
{

	// Fields
	public uint weapon_skin_id; // 0x10
	public uint reward_item2; // 0x14
	public uint reward_item; // 0x18
	public uint WeaponID; // 0x1C
	public uint weapon_set; // 0x20
	public uint level; // 0x24
	public uint next_id; // 0x28
	public List<WeaponSkinUpdateItemDesc> items; // 0x30
	public WeaponSkinUpdateItemDesc exchange_item; // 0x38

	// Methods

	// RVA: 0x51A1878 Offset: 0x51A1878 VA: 0x51A1878 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x51A1D14 Offset: 0x51A1D14 VA: 0x51A1D14 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51A1D70 Offset: 0x51A1D70 VA: 0x51A1D70
	private static void AppendUpgradeItem(ref List<WeaponSkinUpdateItemDesc> list, uint itemType, uint itemId, uint itemNum) { }

	// RVA: 0x51A1C04 Offset: 0x51A1C04 VA: 0x51A1C04
	public static List<WeaponSkinUpdateItemDesc> BuildUpgradeItems(uint itemType1, uint itemId1, uint itemNum1, uint itemType2, uint itemId2, uint itemNum2, uint itemType3, uint itemId3, uint itemNum3) { }

	// RVA: 0x51A1F38 Offset: 0x51A1F38 VA: 0x51A1F38
	public void .ctor() { }

	// RVA: 0x51A1FC0 Offset: 0x51A1FC0 VA: 0x51A1FC0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x51A1FC8 Offset: 0x51A1FC8 VA: 0x51A1FC8
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}
