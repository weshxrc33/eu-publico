// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IHippoCrisisEquipmentBackpackData // TypeDefIndex: 26147
{

	// Properties
	public abstract uint BackpackUsagecapacity { get; }
	public abstract uint BackpackTotalcapacity { get; }
	public abstract uint BackpackRemainingcapacity { get; }
	public abstract uint SafeBoxTotalcapacity { get; }
	public abstract uint SafeBoxRemainingcapacity { get; }
	public abstract uint AllEquipmentValue { get; }
	public abstract IHippoCrisisBackPackItemUIData MainWeapon1 { get; }
	public abstract IHippoCrisisBackPackItemUIData MainWeapon2 { get; }
	public abstract IHippoCrisisBackPackItemUIData SecondaryWeapon { get; }
	public abstract IHippoCrisisBackPackItemUIData MeleeWeapon { get; }
	public abstract IHippoCrisisBackPackItemUIData BodyArmor { get; }
	public abstract IHippoCrisisBackPackItemUIData Helmet { get; }
	public abstract IHippoCrisisBackPackItemUIData SkillChip { get; }
	public abstract IHippoCrisisBackPackItemUIData Backpack { get; }
	public abstract List<IHippoCrisisBackPackItemUIData> BackpackItems { get; }
	public abstract List<IHippoCrisisBackPackItemUIData> SafeBoxItems { get; }

	// Methods

	//  Slot: 0
	public abstract uint get_BackpackUsagecapacity();

	//  Slot: 1
	public abstract uint get_BackpackTotalcapacity();

	//  Slot: 2
	public abstract uint get_BackpackRemainingcapacity();

	//  Slot: 3
	public abstract uint get_SafeBoxTotalcapacity();

	//  Slot: 4
	public abstract uint get_SafeBoxRemainingcapacity();

	//  Slot: 5
	public abstract uint get_AllEquipmentValue();

	//  Slot: 6
	public abstract IHippoCrisisBackPackItemUIData get_MainWeapon1();

	//  Slot: 7
	public abstract IHippoCrisisBackPackItemUIData get_MainWeapon2();

	//  Slot: 8
	public abstract IHippoCrisisBackPackItemUIData get_SecondaryWeapon();

	//  Slot: 9
	public abstract IHippoCrisisBackPackItemUIData get_MeleeWeapon();

	//  Slot: 10
	public abstract IHippoCrisisBackPackItemUIData get_BodyArmor();

	//  Slot: 11
	public abstract IHippoCrisisBackPackItemUIData get_Helmet();

	//  Slot: 12
	public abstract IHippoCrisisBackPackItemUIData get_SkillChip();

	//  Slot: 13
	public abstract IHippoCrisisBackPackItemUIData get_Backpack();

	//  Slot: 14
	public abstract List<IHippoCrisisBackPackItemUIData> get_BackpackItems();

	//  Slot: 15
	public abstract List<IHippoCrisisBackPackItemUIData> get_SafeBoxItems();

	//  Slot: 16
	public abstract bool RepairItem(List<IHippoCrisisBackPackItemUIData> items);

	//  Slot: 17
	public abstract bool AddItem(IHippoCrisisBackPackItemUIData item, EHippoInventory.EquipType targetEquipType, EHippoCrisisEquipmentSlot targetSlot);

	//  Slot: 18
	public abstract bool ExchangeItem(IHippoCrisisBackPackItemUIData fromItem, IHippoCrisisBackPackItemUIData toItem, EHippoInventory.EquipType fromEquipType, EHippoInventory.EquipType toEquipType, EHippoCrisisEquipmentSlot fromItemSlot = -1, EHippoCrisisEquipmentSlot toItemSlot = -1);

	//  Slot: 19
	public abstract bool MoveItem(IHippoCrisisBackPackItemUIData item, EHippoInventory.EquipType fromEquipType, EHippoCrisisEquipmentSlot fromSlot, EHippoInventory.EquipType toEquipType, EHippoCrisisEquipmentSlot toSlot);

	//  Slot: 20
	public abstract bool DropItem(IHippoCrisisBackPackItemUIData item, uint dropNum, EHippoInventory.EquipType fromEquipType, EHippoCrisisEquipmentSlot fromInventorySlot = -1);

	//  Slot: 21
	public abstract bool SplitItem(IHippoCrisisBackPackItemUIData item, uint splitNum, EHippoInventory.EquipType fromEquipType, EHippoInventory.EquipType targetEquipType);
}
