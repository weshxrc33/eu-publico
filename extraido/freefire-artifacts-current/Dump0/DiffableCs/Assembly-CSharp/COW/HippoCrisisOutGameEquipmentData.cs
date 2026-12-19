// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisOutGameEquipmentData : IHippoCrisisEquipmentBackpackData // TypeDefIndex: 26144
{

	// Fields
	public IHippoCrisisBackPackItemUIData m_MainWeapon1; // 0x10
	public IHippoCrisisBackPackItemUIData m_MainWeapon2; // 0x18
	public IHippoCrisisBackPackItemUIData m_SecondaryWeapon; // 0x20
	public IHippoCrisisBackPackItemUIData m_MeleeWeapon; // 0x28
	public IHippoCrisisBackPackItemUIData m_BodyArmor; // 0x30
	public IHippoCrisisBackPackItemUIData m_Helmet; // 0x38
	public IHippoCrisisBackPackItemUIData m_SkillChip; // 0x40
	public IHippoCrisisBackPackItemUIData m_Backpack; // 0x48
	public List<IHippoCrisisBackPackItemUIData> m_BackpackItems; // 0x50
	public List<IHippoCrisisBackPackItemUIData> m_SafeBox; // 0x58
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x60
	public List<HippoInventoryEquipItem> m_AllEquipments; // 0x68

	// Properties
	public UIModelHippoCrisis ModelHippoCrisis { get; }
	public uint BackpackTotalcapacity { get; }
	public uint BackpackRemainingcapacity { get; }
	public uint BackpackUsagecapacity { get; }
	public IHippoCrisisBackPackItemUIData MainWeapon1 { get; }
	public IHippoCrisisBackPackItemUIData MainWeapon2 { get; }
	public IHippoCrisisBackPackItemUIData SecondaryWeapon { get; }
	public IHippoCrisisBackPackItemUIData MeleeWeapon { get; }
	public IHippoCrisisBackPackItemUIData BodyArmor { get; }
	public IHippoCrisisBackPackItemUIData Helmet { get; }
	public IHippoCrisisBackPackItemUIData SkillChip { get; }
	public IHippoCrisisBackPackItemUIData Backpack { get; }
	public List<IHippoCrisisBackPackItemUIData> BackpackItems { get; }
	public List<IHippoCrisisBackPackItemUIData> SafeBoxItems { get; }
	public uint SafeBoxTotalcapacity { get; }
	public uint SafeBoxRemainingcapacity { get; }
	private uint COW.IHippoCrisisEquipmentBackpackData.AllEquipmentValue { get; }
	public uint AllEquipmentWeight { get; }

	// Methods

	// RVA: 0x48F706C Offset: 0x48F706C VA: 0x48F706C
	public UIModelHippoCrisis get_ModelHippoCrisis() { }

	// RVA: 0x48F7138 Offset: 0x48F7138 VA: 0x48F7138 Slot: 5
	public uint get_BackpackTotalcapacity() { }

	// RVA: 0x48F72B0 Offset: 0x48F72B0 VA: 0x48F72B0 Slot: 6
	public uint get_BackpackRemainingcapacity() { }

	// RVA: 0x48F74F8 Offset: 0x48F74F8 VA: 0x48F74F8 Slot: 4
	public uint get_BackpackUsagecapacity() { }

	// RVA: 0x48F7718 Offset: 0x48F7718 VA: 0x48F7718 Slot: 10
	public IHippoCrisisBackPackItemUIData get_MainWeapon1() { }

	// RVA: 0x48F7770 Offset: 0x48F7770 VA: 0x48F7770 Slot: 11
	public IHippoCrisisBackPackItemUIData get_MainWeapon2() { }

	// RVA: 0x48F77D0 Offset: 0x48F77D0 VA: 0x48F77D0 Slot: 12
	public IHippoCrisisBackPackItemUIData get_SecondaryWeapon() { }

	// RVA: 0x48F7830 Offset: 0x48F7830 VA: 0x48F7830 Slot: 13
	public IHippoCrisisBackPackItemUIData get_MeleeWeapon() { }

	// RVA: 0x48F7890 Offset: 0x48F7890 VA: 0x48F7890 Slot: 14
	public IHippoCrisisBackPackItemUIData get_BodyArmor() { }

	// RVA: 0x48F78F0 Offset: 0x48F78F0 VA: 0x48F78F0 Slot: 15
	public IHippoCrisisBackPackItemUIData get_Helmet() { }

	// RVA: 0x48F7950 Offset: 0x48F7950 VA: 0x48F7950 Slot: 16
	public IHippoCrisisBackPackItemUIData get_SkillChip() { }

	// RVA: 0x48F79B0 Offset: 0x48F79B0 VA: 0x48F79B0 Slot: 17
	public IHippoCrisisBackPackItemUIData get_Backpack() { }

	// RVA: 0x48F7A10 Offset: 0x48F7A10 VA: 0x48F7A10 Slot: 18
	public List<IHippoCrisisBackPackItemUIData> get_BackpackItems() { }

	// RVA: 0x48F7A70 Offset: 0x48F7A70 VA: 0x48F7A70 Slot: 19
	public List<IHippoCrisisBackPackItemUIData> get_SafeBoxItems() { }

	// RVA: 0x48F7AD0 Offset: 0x48F7AD0 VA: 0x48F7AD0 Slot: 7
	public uint get_SafeBoxTotalcapacity() { }

	// RVA: 0x48F7BAC Offset: 0x48F7BAC VA: 0x48F7BAC Slot: 8
	public uint get_SafeBoxRemainingcapacity() { }

	// RVA: 0x48F7DE0 Offset: 0x48F7DE0 VA: 0x48F7DE0 Slot: 9
	private uint COW.IHippoCrisisEquipmentBackpackData.get_AllEquipmentValue() { }

	// RVA: 0x48F8258 Offset: 0x48F8258 VA: 0x48F8258
	public uint get_AllEquipmentWeight() { }

	// RVA: 0x48F86D0 Offset: 0x48F86D0 VA: 0x48F86D0 Slot: 20
	public bool RepairItem(List<IHippoCrisisBackPackItemUIData> items) { }

	// RVA: 0x48F8A64 Offset: 0x48F8A64 VA: 0x48F8A64 Slot: 24
	private bool COW.IHippoCrisisEquipmentBackpackData.DropItem(IHippoCrisisBackPackItemUIData item, uint dropNum, EHippoInventory.EquipType equipType, EHippoCrisisEquipmentSlot inventorySlot = -1) { }

	// RVA: 0x48F8B5C Offset: 0x48F8B5C VA: 0x48F8B5C Slot: 25
	public bool SplitItem(IHippoCrisisBackPackItemUIData item, uint splitNum, EHippoInventory.EquipType fromEquipType, EHippoInventory.EquipType targetEquipType) { }

	// RVA: 0x48F9840 Offset: 0x48F9840 VA: 0x48F9840 Slot: 22
	private bool COW.IHippoCrisisEquipmentBackpackData.ExchangeItem(IHippoCrisisBackPackItemUIData fromItem, IHippoCrisisBackPackItemUIData toItem, EHippoInventory.EquipType fromEquipType, EHippoInventory.EquipType toEquipType, EHippoCrisisEquipmentSlot fromItemSlot = -1, EHippoCrisisEquipmentSlot toItemSlot = -1) { }

	// RVA: 0x48F9BE8 Offset: 0x48F9BE8 VA: 0x48F9BE8 Slot: 21
	public bool AddItem(IHippoCrisisBackPackItemUIData item, EHippoInventory.EquipType targetEquipType, EHippoCrisisEquipmentSlot targetSlot) { }

	// RVA: 0x48F9050 Offset: 0x48F9050 VA: 0x48F9050 Slot: 23
	public bool MoveItem(IHippoCrisisBackPackItemUIData item, EHippoInventory.EquipType fromEquipType, EHippoCrisisEquipmentSlot fromSlot, EHippoInventory.EquipType toEquipType, EHippoCrisisEquipmentSlot toSlot) { }

	// RVA: 0x48F99B4 Offset: 0x48F99B4 VA: 0x48F99B4
	public void RemoveItem(IHippoCrisisBackPackItemUIData item, EHippoInventory.EquipType fromEquipType, EHippoCrisisEquipmentSlot fromSlot) { }

	// RVA: 0x48F9D18 Offset: 0x48F9D18 VA: 0x48F9D18
	private void UnequipItemBySlot(EHippoCrisisEquipmentSlot fromSlot, IHippoCrisisBackPackItemUIData item) { }

	// RVA: 0x48FA03C Offset: 0x48FA03C VA: 0x48FA03C
	private void UnequipAttachFromItem(IHippoCrisisBackPackItemUIData item, IHippoCrisisBackPackItemUIData attach) { }

	// RVA: 0x48FA5F4 Offset: 0x48FA5F4 VA: 0x48FA5F4
	private void EquipAttachForItem(IHippoCrisisBackPackItemUIData item, IHippoCrisisBackPackItemUIData attach) { }

	// RVA: 0x48F919C Offset: 0x48F919C VA: 0x48F919C
	private void AddItemInteral(IHippoCrisisBackPackItemUIData item, EHippoInventory.EquipType targetEquipType, EHippoCrisisEquipmentSlot targetSlot) { }

	// RVA: 0x48FA840 Offset: 0x48FA840 VA: 0x48FA840
	private void EquipItemBySlot(IHippoCrisisBackPackItemUIData item, EHippoCrisisEquipmentSlot fromSlot) { }

	// RVA: 0x48FAB64 Offset: 0x48FAB64 VA: 0x48FAB64
	public void .ctor() { }

	// RVA: 0x48FAC68 Offset: 0x48FAC68 VA: 0x48FAC68
	public void .ctor(CSGetHippoInventoryAccountInfoRes info) { }

	// RVA: 0x48FB444 Offset: 0x48FB444 VA: 0x48FB444
	public void UpdateInfoByModifyInfos(List<HippoInventoryChangeInfo> change_list) { }

	// RVA: 0x48FAFFC Offset: 0x48FAFFC VA: 0x48FAFFC
	public void RefreshAllEquipmentFromtList() { }

	// RVA: 0x48FC100 Offset: 0x48FC100 VA: 0x48FC100
	public static void CopyOutGameItemUIDataList(ref List<IHippoCrisisBackPackItemUIData> sourceList, List<IHippoCrisisBackPackItemUIData> targetList) { }

	// RVA: 0x48FC3D4 Offset: 0x48FC3D4 VA: 0x48FC3D4
	public static void CopyFrom(ref HippoCrisisOutGameEquipmentData source, HippoCrisisOutGameEquipmentData target) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 26140
{

	// Fields
	public IHippoCrisisBackPackItemUIData item; // 0x10

	// Methods

	// RVA: 0x48FC5C4 Offset: 0x48FC5C4 VA: 0x48FC5C4
	public void .ctor() { }

	// RVA: 0x48FC5CC Offset: 0x48FC5CC VA: 0x48FC5CC
	internal bool <SplitItem>b__0(IHippoCrisisBackPackItemUIData o) { }

	// RVA: 0x48FC718 Offset: 0x48FC718 VA: 0x48FC718
	internal bool <SplitItem>b__1(IHippoCrisisBackPackItemUIData o) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 26141
{

	// Fields
	public IHippoCrisisBackPackItemUIData item; // 0x10

	// Methods

	// RVA: 0x48FC864 Offset: 0x48FC864 VA: 0x48FC864
	public void .ctor() { }

	// RVA: 0x48FC86C Offset: 0x48FC86C VA: 0x48FC86C
	internal bool <RemoveItem>b__0(IHippoCrisisBackPackItemUIData x) { }

	// RVA: 0x48FC9B8 Offset: 0x48FC9B8 VA: 0x48FC9B8
	internal bool <RemoveItem>b__1(IHippoCrisisBackPackItemUIData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0 // TypeDefIndex: 26142
{

	// Fields
	public HippoInventoryChangeInfo modify; // 0x10

	// Methods

	// RVA: 0x48FCB04 Offset: 0x48FCB04 VA: 0x48FCB04
	public void .ctor() { }

	// RVA: 0x48FCB0C Offset: 0x48FCB0C VA: 0x48FCB0C
	internal bool <UpdateInfoByModifyInfos>b__1(IHippoCrisisBackPackItemUIData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_1 // TypeDefIndex: 26143
{

	// Fields
	public HippoInventoryEquipItem changeItem; // 0x10

	// Methods

	// RVA: 0x48FCBEC Offset: 0x48FCBEC VA: 0x48FCBEC
	public void .ctor() { }

	// RVA: 0x48FCBF4 Offset: 0x48FCBF4 VA: 0x48FCBF4
	internal bool <UpdateInfoByModifyInfos>b__0(HippoCrisisOutGameItemUIData a) { }
}
