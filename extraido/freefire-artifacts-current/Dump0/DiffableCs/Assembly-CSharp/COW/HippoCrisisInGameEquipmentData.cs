// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisInGameEquipmentData : IHippoCrisisEquipmentBackpackData // TypeDefIndex: 26145
{

	// Fields
	private static HashSet<int> EquipSlotEnumValus; // 0x0
	public uint m_Totalcapacity; // 0x10
	public uint m_Remainingcapacity; // 0x14
	public uint m_SafeBoxTotalcapacity; // 0x18
	public uint m_SafeBoxRemainingcapacity; // 0x1C
	public IHippoCrisisBackPackItemUIData m_MainWeapon1; // 0x20
	public IHippoCrisisBackPackItemUIData m_MainWeapon2; // 0x28
	public IHippoCrisisBackPackItemUIData m_SecondaryWeapon; // 0x30
	public IHippoCrisisBackPackItemUIData m_MeleeWeapon; // 0x38
	public IHippoCrisisBackPackItemUIData m_BodyArmor; // 0x40
	public IHippoCrisisBackPackItemUIData m_Helmet; // 0x48
	public IHippoCrisisBackPackItemUIData m_SkillChip; // 0x50
	public IHippoCrisisBackPackItemUIData m_Backpack; // 0x58
	public List<IHippoCrisisBackPackItemUIData> m_BackpackItems; // 0x60
	public List<IHippoCrisisBackPackItemUIData> m_SafeBox; // 0x68
	private Dictionary<ulong, IHippoCrisisBackPackItemUIData> m_BackpackItemsDic; // 0x70
	private Dictionary<ulong, IHippoCrisisBackPackItemUIData> m_SafeBoxItemsDic; // 0x78
	private Dictionary<ulong, IHippoCrisisBackPackItemUIData> m_EquipmentsDic; // 0x80
	private Dictionary<ulong, IHippoCrisisBackPackItemUIData> m_AttachmentsDic; // 0x88

	// Properties
	public uint BackpackUsagecapacity { get; }
	public uint BackpackTotalcapacity { get; }
	public uint BackpackRemainingcapacity { get; }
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
	private uint COW.IHippoCrisisEquipmentBackpackData.SafeBoxTotalcapacity { get; }
	private uint COW.IHippoCrisisEquipmentBackpackData.SafeBoxRemainingcapacity { get; }
	private uint COW.IHippoCrisisEquipmentBackpackData.AllEquipmentValue { get; }

	// Methods

	// RVA: 0x48FCCC4 Offset: 0x48FCCC4 VA: 0x48FCCC4
	public static bool IsInEHippoCrisisEquipmentSlot(int slotId) { }

	// RVA: 0x48FD148 Offset: 0x48FD148 VA: 0x48FD148
	public void Clear() { }

	// RVA: 0x48FD2F4 Offset: 0x48FD2F4 VA: 0x48FD2F4 Slot: 4
	public uint get_BackpackUsagecapacity() { }

	// RVA: 0x48FD3F0 Offset: 0x48FD3F0 VA: 0x48FD3F0 Slot: 5
	public uint get_BackpackTotalcapacity() { }

	// RVA: 0x48FD450 Offset: 0x48FD450 VA: 0x48FD450 Slot: 6
	public uint get_BackpackRemainingcapacity() { }

	// RVA: 0x48FD4B0 Offset: 0x48FD4B0 VA: 0x48FD4B0 Slot: 10
	public IHippoCrisisBackPackItemUIData get_MainWeapon1() { }

	// RVA: 0x48FD510 Offset: 0x48FD510 VA: 0x48FD510 Slot: 11
	public IHippoCrisisBackPackItemUIData get_MainWeapon2() { }

	// RVA: 0x48FD570 Offset: 0x48FD570 VA: 0x48FD570 Slot: 12
	public IHippoCrisisBackPackItemUIData get_SecondaryWeapon() { }

	// RVA: 0x48FD5D0 Offset: 0x48FD5D0 VA: 0x48FD5D0 Slot: 13
	public IHippoCrisisBackPackItemUIData get_MeleeWeapon() { }

	// RVA: 0x48FD630 Offset: 0x48FD630 VA: 0x48FD630 Slot: 14
	public IHippoCrisisBackPackItemUIData get_BodyArmor() { }

	// RVA: 0x48FD690 Offset: 0x48FD690 VA: 0x48FD690 Slot: 15
	public IHippoCrisisBackPackItemUIData get_Helmet() { }

	// RVA: 0x48FD6F0 Offset: 0x48FD6F0 VA: 0x48FD6F0 Slot: 16
	public IHippoCrisisBackPackItemUIData get_SkillChip() { }

	// RVA: 0x48FD750 Offset: 0x48FD750 VA: 0x48FD750 Slot: 17
	public IHippoCrisisBackPackItemUIData get_Backpack() { }

	// RVA: 0x48FD7B0 Offset: 0x48FD7B0 VA: 0x48FD7B0 Slot: 18
	public List<IHippoCrisisBackPackItemUIData> get_BackpackItems() { }

	// RVA: 0x48FD810 Offset: 0x48FD810 VA: 0x48FD810 Slot: 19
	public List<IHippoCrisisBackPackItemUIData> get_SafeBoxItems() { }

	// RVA: 0x48FD870 Offset: 0x48FD870 VA: 0x48FD870 Slot: 7
	private uint COW.IHippoCrisisEquipmentBackpackData.get_SafeBoxTotalcapacity() { }

	// RVA: 0x48FD8D0 Offset: 0x48FD8D0 VA: 0x48FD8D0 Slot: 8
	private uint COW.IHippoCrisisEquipmentBackpackData.get_SafeBoxRemainingcapacity() { }

	// RVA: 0x48FD930 Offset: 0x48FD930 VA: 0x48FD930 Slot: 9
	private uint COW.IHippoCrisisEquipmentBackpackData.get_AllEquipmentValue() { }

	// RVA: 0x48FDDA8 Offset: 0x48FDDA8 VA: 0x48FDDA8 Slot: 20
	public bool RepairItem(List<IHippoCrisisBackPackItemUIData> item) { }

	// RVA: 0x48FDE34 Offset: 0x48FDE34 VA: 0x48FDE34 Slot: 21
	public bool AddItem(IHippoCrisisBackPackItemUIData item, EHippoInventory.EquipType targetEquipType, EHippoCrisisEquipmentSlot targetSlot) { }

	// RVA: 0x48FDEB8 Offset: 0x48FDEB8 VA: 0x48FDEB8 Slot: 22
	public bool ExchangeItem(IHippoCrisisBackPackItemUIData fromItem, IHippoCrisisBackPackItemUIData toItem, EHippoInventory.EquipType fromEquipType, EHippoInventory.EquipType toEquipType, EHippoCrisisEquipmentSlot fromItemSlot = -1, EHippoCrisisEquipmentSlot toItemSlot = -1) { }

	// RVA: 0x48FE3AC Offset: 0x48FE3AC VA: 0x48FE3AC Slot: 23
	public bool MoveItem(IHippoCrisisBackPackItemUIData item, EHippoInventory.EquipType fromEquipType, EHippoCrisisEquipmentSlot fromSlot, EHippoInventory.EquipType toEquipType, EHippoCrisisEquipmentSlot toSlot) { }

	// RVA: 0x48FE998 Offset: 0x48FE998 VA: 0x48FE998 Slot: 24
	public bool DropItem(IHippoCrisisBackPackItemUIData item, uint dropNum, EHippoInventory.EquipType equipType, EHippoCrisisEquipmentSlot inventorySlot = -1) { }

	// RVA: 0x48FEBDC Offset: 0x48FEBDC VA: 0x48FEBDC Slot: 25
	public bool SplitItem(IHippoCrisisBackPackItemUIData item, uint splitNum, EHippoInventory.EquipType fromEquipType, EHippoInventory.EquipType targetEquipType) { }

	// RVA: 0x48FEDD0 Offset: 0x48FEDD0 VA: 0x48FEDD0
	public void .ctor() { }

	// RVA: 0x48FEF40 Offset: 0x48FEF40 VA: 0x48FEF40
	public bool TryGetItemUIData(ulong uniqueId, out IHippoCrisisBackPackItemUIData itemUIData) { }

	// RVA: 0x48FF054 Offset: 0x48FF054 VA: 0x48FF054
	public EHippoInventory.EquipType GetEquipType(ulong uniqueId) { }

	// RVA: 0x48FF188 Offset: 0x48FF188 VA: 0x48FF188
	public void ModifyCapacity(uint maxCapacity, uint curCapacity) { }

	// RVA: 0x48FF26C Offset: 0x48FF26C VA: 0x48FF26C
	public void ModifySafeBoxCapacity(uint maxCapacity, uint curCapacity) { }

	[IDTag(1)]
	// RVA: 0x48FF350 Offset: 0x48FF350 VA: 0x48FF350
	public bool AddItemUIData(ulong uniqueId, uint dataId, uint num, EHippoInventory.EquipType targetEquipType, uint durability, int slotId = -1, ulong attachToEquipUniqueId = 0) { }

	[IDTag(0)]
	// RVA: 0x48FFBD0 Offset: 0x48FFBD0 VA: 0x48FFBD0
	public bool AddItemUIData(IHippoCrisisBackPackItemUIData itemUIData, EHippoInventory.EquipType targetEquipType, int slotId = -1, ulong attachToEquipUniqueId = 0) { }

	// RVA: 0x48FF574 Offset: 0x48FF574 VA: 0x48FF574
	public bool RemoveItemUIData(ulong uniqueId) { }

	// RVA: 0x4900F88 Offset: 0x4900F88 VA: 0x4900F88
	public bool MoveItemUIData(ulong uniqueId, EHippoInventory.EquipType targetEquipType, out IHippoCrisisBackPackItemUIData oldItemUIData, int slotId = -1, ulong attachToEquipUniqueId = 0) { }

	// RVA: 0x4901298 Offset: 0x4901298 VA: 0x4901298
	public bool ModifyItemUIData(ulong uniqueId, uint num, uint durability) { }

	[IDTag(1)]
	// RVA: 0x48FF7F4 Offset: 0x48FF7F4 VA: 0x48FF7F4
	private bool AddItemUIDataToBackpack(ulong uniqueId, uint dataId, uint num, uint durability = 0) { }

	[IDTag(0)]
	// RVA: 0x48FFE34 Offset: 0x48FFE34 VA: 0x48FFE34
	private bool AddItemUIDataToBackpack(IHippoCrisisBackPackItemUIData itemUIData) { }

	// RVA: 0x4900924 Offset: 0x4900924 VA: 0x4900924
	private bool RemoveItemUIDataFromBackpack(ulong uniqueId) { }

	[IDTag(1)]
	// RVA: 0x48FF8D4 Offset: 0x48FF8D4 VA: 0x48FF8D4
	private bool AddItemUIDataToSafeBox(ulong uniqueId, uint dataId, uint num, uint durability = 0) { }

	[IDTag(0)]
	// RVA: 0x4900108 Offset: 0x4900108 VA: 0x4900108
	private bool AddItemUIDataToSafeBox(IHippoCrisisBackPackItemUIData itemUIData) { }

	// RVA: 0x4900A4C Offset: 0x4900A4C VA: 0x4900A4C
	private bool RemoveItemUIDataFromSafeBox(ulong uniqueId) { }

	[IDTag(1)]
	// RVA: 0x48FFAAC Offset: 0x48FFAAC VA: 0x48FFAAC
	private bool AddItemUIDataToEquipment(ulong uniqueId, uint dataId, uint num, uint durability, int slot, out IHippoCrisisBackPackItemUIData originItemUIData) { }

	[IDTag(0)]
	// RVA: 0x4900654 Offset: 0x4900654 VA: 0x4900654
	private bool AddItemUIDataToEquipment(IHippoCrisisBackPackItemUIData itemUIData, int slot, out IHippoCrisisBackPackItemUIData originItemUIData) { }

	// RVA: 0x4900D2C Offset: 0x4900D2C VA: 0x4900D2C
	private bool RemoveItemUIDataFromEquipment(ulong uniqueId, int slot, out IHippoCrisisBackPackItemUIData originItemUIData) { }

	// RVA: 0x49016E0 Offset: 0x49016E0 VA: 0x49016E0
	private IHippoCrisisBackPackItemUIData GetEquipmentBySlot(int slot) { }

	// RVA: 0x4901808 Offset: 0x4901808 VA: 0x4901808
	private void SetEquipmentBySlot(int slot, IHippoCrisisBackPackItemUIData itemUIData) { }

	[IDTag(1)]
	// RVA: 0x48FF9B4 Offset: 0x48FF9B4 VA: 0x48FF9B4
	private bool AddItemUIDataToAttachment(ulong uniqueId, uint dataId, ulong attachToEquipUniqueId, out IHippoCrisisBackPackItemUIData originItemUIData) { }

	[IDTag(0)]
	// RVA: 0x49003DC Offset: 0x49003DC VA: 0x49003DC
	private bool AddItemUIDataToAttachment(IHippoCrisisBackPackItemUIData itemUIData, ulong attachToEquipUniqueId, out IHippoCrisisBackPackItemUIData originItemUIData) { }

	// RVA: 0x4900B74 Offset: 0x4900B74 VA: 0x4900B74
	private bool RemoveItemUIDataFromAttachment(ulong uniqueId, ulong attachToEquipUniqueId, out IHippoCrisisBackPackItemUIData originItemUIData) { }
}
