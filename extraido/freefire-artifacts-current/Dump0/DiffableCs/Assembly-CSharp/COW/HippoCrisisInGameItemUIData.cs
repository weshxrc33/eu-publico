// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisInGameItemUIData : IHippoCrisisBackPackItemUIData // TypeDefIndex: 26150
{

	// Fields
	private ulong m_UniqueId; // 0x10
	private uint m_ItemID; // 0x18
	private Nullable<uint> m_Durability; // 0x1C
	private Nullable<uint> m_AmmoNum; // 0x24
	private Nullable<uint> m_AmmoCapacity; // 0x2C
	private uint m_Num; // 0x34
	private uint m_SelectedNum; // 0x38
	private MLCCIBBAOAN m_Type; // 0x3C
	private List<IHippoCrisisBackPackItemUIData> m_Attachments; // 0x40
	private CHJDJHMPOJG m_ItemData; // 0x48
	private Dictionary<int, IHippoCrisisBackPackItemUIData> m_AttachmentsDic; // 0x50
	public EHippoInventory.EquipType EquipType; // 0x58
	private bool m_IsAttachment; // 0x5C
	public ulong AttachToEquipUniqueId; // 0x60
	public EHippoCrisisEquipmentSlot EquipSlot; // 0x68

	// Properties
	public bool IsAttachment { get; }
	public List<IHippoCrisisBackPackItemUIData> Attachments { get; }
	public MLCCIBBAOAN ItemType { get; }
	public ulong UniqueId { get; }
	public uint Itemid { get; }
	public Nullable<uint> Durability { get; set; }
	public uint Num { get; set; }
	public bool IsEnergyWeapon { get; }
	public Nullable<uint> AmmoNum { get; set; }
	public Nullable<uint> AmmoCapacity { get; }
	public uint TotalWeight { get; }
	public uint TotalValue { get; }
	public uint TotalBuyPrice { get; }
	public uint SelectedNum { get; set; }

	// Methods

	// RVA: 0x48FE940 Offset: 0x48FE940 VA: 0x48FE940
	public bool get_IsAttachment() { }

	// RVA: 0x4904D6C Offset: 0x4904D6C VA: 0x4904D6C
	public void .ctor() { }

	// RVA: 0x4901504 Offset: 0x4901504 VA: 0x4901504
	public void .ctor(ulong uniqueId, uint dataId, uint num, EHippoInventory.EquipType equipType, uint durability = 0) { }

	// RVA: 0x49019AC Offset: 0x49019AC VA: 0x49019AC
	public bool AddAttachment(IHippoCrisisBackPackItemUIData attachment, out IHippoCrisisBackPackItemUIData originItemUIData) { }

	// RVA: 0x4901DE8 Offset: 0x4901DE8 VA: 0x4901DE8
	public bool RemoveAttachment(IHippoCrisisBackPackItemUIData attachment, out IHippoCrisisBackPackItemUIData originItemUIData) { }

	// RVA: 0x4904E60 Offset: 0x4904E60 VA: 0x4904E60 Slot: 18
	public List<IHippoCrisisBackPackItemUIData> get_Attachments() { }

	// RVA: 0x48FE8A8 Offset: 0x48FE8A8 VA: 0x48FE8A8 Slot: 6
	public MLCCIBBAOAN get_ItemType() { }

	// RVA: 0x48FE850 Offset: 0x48FE850 VA: 0x48FE850 Slot: 4
	public ulong get_UniqueId() { }

	// RVA: 0x4904EC0 Offset: 0x4904EC0 VA: 0x4904EC0 Slot: 5
	public uint get_Itemid() { }

	// RVA: 0x4904F20 Offset: 0x4904F20 VA: 0x4904F20 Slot: 7
	public Nullable<uint> get_Durability() { }

	// RVA: 0x4904F80 Offset: 0x4904F80 VA: 0x4904F80 Slot: 8
	public void set_Durability(Nullable<uint> value) { }

	// RVA: 0x4904FE8 Offset: 0x4904FE8 VA: 0x4904FE8 Slot: 13
	public uint get_Num() { }

	// RVA: 0x4905048 Offset: 0x4905048 VA: 0x4905048 Slot: 14
	public void set_Num(uint value) { }

	// RVA: 0x49050B0 Offset: 0x49050B0 VA: 0x49050B0 Slot: 9
	public bool get_IsEnergyWeapon() { }

	// RVA: 0x490529C Offset: 0x490529C VA: 0x490529C Slot: 10
	public Nullable<uint> get_AmmoNum() { }

	// RVA: 0x49054D8 Offset: 0x49054D8 VA: 0x49054D8 Slot: 11
	public void set_AmmoNum(Nullable<uint> value) { }

	// RVA: 0x4905530 Offset: 0x4905530 VA: 0x4905530 Slot: 12
	public Nullable<uint> get_AmmoCapacity() { }

	// RVA: 0x490572C Offset: 0x490572C VA: 0x490572C Slot: 15
	public uint get_TotalWeight() { }

	// RVA: 0x49059E0 Offset: 0x49059E0 VA: 0x49059E0 Slot: 16
	public uint get_TotalValue() { }

	// RVA: 0x4905C9C Offset: 0x4905C9C VA: 0x4905C9C Slot: 17
	public uint get_TotalBuyPrice() { }

	// RVA: 0x4905F54 Offset: 0x4905F54 VA: 0x4905F54
	public uint get_SelectedNum() { }

	// RVA: 0x4905FB4 Offset: 0x4905FB4 VA: 0x4905FB4
	public void set_SelectedNum(uint value) { }
}
