// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HippoCrisisOutGameItemUIData : IHippoCrisisBackPackItemUIData, IEventContext // TypeDefIndex: 26149
{

	// Fields
	private ulong m_UniqueId; // 0x10
	private uint m_ItemID; // 0x18
	private Nullable<uint> m_Durability; // 0x1C
	private Nullable<uint> m_AmmoNum; // 0x24
	private uint m_Num; // 0x2C
	private uint m_SelectedNum; // 0x30
	private MLCCIBBAOAN m_Type; // 0x34
	private List<IHippoCrisisBackPackItemUIData> m_Attachments; // 0x38
	private CHJDJHMPOJG m_ItemData; // 0x40

	// Properties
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

	// RVA: 0x490226C Offset: 0x490226C VA: 0x490226C
	public void .ctor() { }

	// RVA: 0x4902308 Offset: 0x4902308 VA: 0x4902308
	public void .ctor(IHippoCrisisBackPackItemUIData targetData) { }

	// RVA: 0x49028E0 Offset: 0x49028E0 VA: 0x49028E0
	public void .ctor(HippoInventoryItem item) { }

	// RVA: 0x4902DA8 Offset: 0x4902DA8 VA: 0x4902DA8
	public void .ctor(HippoInventoryItem item) { }

	// RVA: 0x4902C50 Offset: 0x4902C50 VA: 0x4902C50
	public void .ctor(HippoInventoryItem.AttachmentInfo attachmentInfo) { }

	// RVA: 0x49030A8 Offset: 0x49030A8 VA: 0x49030A8
	public void .ctor(HippoInventoryItem.AttachmentInfo attachmentInfo) { }

	// RVA: 0x4903200 Offset: 0x4903200 VA: 0x4903200
	public void .ctor(ItemCollect item) { }

	// RVA: 0x4903310 Offset: 0x4903310 VA: 0x4903310
	public void .ctor(uint itemId) { }

	// RVA: 0x4903414 Offset: 0x4903414 VA: 0x4903414
	public int ItemLevel() { }

	// RVA: 0x490348C Offset: 0x490348C VA: 0x490348C Slot: 18
	public List<IHippoCrisisBackPackItemUIData> get_Attachments() { }

	// RVA: 0x49034E4 Offset: 0x49034E4 VA: 0x49034E4 Slot: 6
	public MLCCIBBAOAN get_ItemType() { }

	// RVA: 0x48FCC6C Offset: 0x48FCC6C VA: 0x48FCC6C Slot: 4
	public ulong get_UniqueId() { }

	// RVA: 0x49035DC Offset: 0x49035DC VA: 0x49035DC Slot: 5
	public uint get_Itemid() { }

	// RVA: 0x4903634 Offset: 0x4903634 VA: 0x4903634 Slot: 7
	public Nullable<uint> get_Durability() { }

	// RVA: 0x490368C Offset: 0x490368C VA: 0x490368C Slot: 8
	public void set_Durability(Nullable<uint> value) { }

	// RVA: 0x49036F4 Offset: 0x49036F4 VA: 0x49036F4 Slot: 13
	public uint get_Num() { }

	// RVA: 0x490374C Offset: 0x490374C VA: 0x490374C Slot: 14
	public void set_Num(uint value) { }

	// RVA: 0x49037B4 Offset: 0x49037B4 VA: 0x49037B4 Slot: 9
	public bool get_IsEnergyWeapon() { }

	// RVA: 0x49039F0 Offset: 0x49039F0 VA: 0x49039F0 Slot: 10
	public Nullable<uint> get_AmmoNum() { }

	// RVA: 0x4903A50 Offset: 0x4903A50 VA: 0x4903A50 Slot: 11
	public void set_AmmoNum(Nullable<uint> value) { }

	// RVA: 0x4903AB8 Offset: 0x4903AB8 VA: 0x4903AB8 Slot: 12
	public Nullable<uint> get_AmmoCapacity() { }

	// RVA: 0x4903E98 Offset: 0x4903E98 VA: 0x4903E98 Slot: 15
	public uint get_TotalWeight() { }

	// RVA: 0x4904180 Offset: 0x4904180 VA: 0x4904180 Slot: 16
	public uint get_TotalValue() { }

	// RVA: 0x4904470 Offset: 0x4904470 VA: 0x4904470 Slot: 17
	public uint get_TotalBuyPrice() { }

	// RVA: 0x4904760 Offset: 0x4904760 VA: 0x4904760
	public uint get_SelectedNum() { }

	// RVA: 0x49047C0 Offset: 0x49047C0 VA: 0x49047C0
	public void set_SelectedNum(uint value) { }

	[IDTag(0)]
	// RVA: 0x4904828 Offset: 0x4904828 VA: 0x4904828
	public static void CopyFrom(ref IHippoCrisisBackPackItemUIData source, IHippoCrisisBackPackItemUIData target) { }

	[IDTag(1)]
	// RVA: 0x4904A84 Offset: 0x4904A84 VA: 0x4904A84
	public static void CopyFrom(ref HippoCrisisOutGameItemUIData source, HippoCrisisOutGameItemUIData target) { }

	// RVA: 0x4904C84 Offset: 0x4904C84 VA: 0x4904C84
	public static void SplitFrom(ref IHippoCrisisBackPackItemUIData source, IHippoCrisisBackPackItemUIData target, uint splitNum) { }
}
