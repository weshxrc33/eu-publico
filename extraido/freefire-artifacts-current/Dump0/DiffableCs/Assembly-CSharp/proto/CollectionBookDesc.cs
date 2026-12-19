// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CollectionBookDesc : IComparable // TypeDefIndex: 10791
{

	// Fields
	[ProtoMember(1)]
	public uint book_id; // 0x10
	[ProtoMember(2)]
	public EStore.HyperBookType type; // 0x14
	[ProtoMember(3)]
	public long time_pre_start; // 0x18
	[ProtoMember(4)]
	public long time_pre_end; // 0x20
	[ProtoMember(5)]
	public long time_open_start; // 0x28
	[ProtoMember(6)]
	public long time_open_end; // 0x30
	[ProtoMember(7)]
	public uint go_pos; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string sub_go_pos; // 0x40
	[ProtoMember(9)]
	public uint sort_id; // 0x48
	[ProtoMember(10)]
	public uint obtain_go_pos; // 0x4C
	[ProtoMember(11)]
	[DefaultValue("")]
	public string obtain_sub_go_pos; // 0x50
	[ProtoMember(12)]
	public uint preview_config_index; // 0x58
	[ProtoMember(13)]
	public bool is_use_general_token; // 0x5C
	[ProtoMember(14)]
	public bool is_hide; // 0x5D
	private int m_HiddenPageIdx; // 0x60
	private int m_BigRewardIdx; // 0x64
	private List<CollectionBookItemDesc> m_CollectionBookItemDescList; // 0x68

	// Properties
	public int HiddenPageIdx { get; }
	public int BigRewardIdx { get; }
	public List<CollectionBookItemDesc> CollectionBookItemDescList { get; }

	// Methods

	// RVA: 0x3FC1EC8 Offset: 0x3FC1EC8 VA: 0x3FC1EC8
	public void .ctor() { }

	// RVA: 0x3FC1FA4 Offset: 0x3FC1FA4 VA: 0x3FC1FA4
	private void OnConstructor() { }

	// RVA: 0x3FC202C Offset: 0x3FC202C VA: 0x3FC202C
	public int get_HiddenPageIdx() { }

	// RVA: 0x3FC2034 Offset: 0x3FC2034 VA: 0x3FC2034
	public int get_BigRewardIdx() { }

	// RVA: 0x3FC203C Offset: 0x3FC203C VA: 0x3FC203C
	public List<CollectionBookItemDesc> get_CollectionBookItemDescList() { }

	// RVA: 0x3FC2044 Offset: 0x3FC2044 VA: 0x3FC2044
	public void AddCollectionBookItemDesc(CollectionBookItemDesc itemDesc) { }

	// RVA: 0x3FC21F4 Offset: 0x3FC21F4 VA: 0x3FC21F4
	public void AddCollectionBookBigRewardItemDesc(CollectionBookItemDesc itemDesc) { }

	// RVA: 0x3FC2270 Offset: 0x3FC2270 VA: 0x3FC2270
	public CollectionBookItemDesc GetCollectionBookItemDesc(int index) { }

	// RVA: 0x3FC2300 Offset: 0x3FC2300 VA: 0x3FC2300
	public void SortCollectionBookItemDesc() { }

	// RVA: 0x3FC235C Offset: 0x3FC235C VA: 0x3FC235C
	public int GetBookPageCount() { }

	// RVA: 0x3FC23B4 Offset: 0x3FC23B4 VA: 0x3FC23B4 Slot: 4
	public int CompareTo(object obj) { }

	// RVA: 0x3FC2464 Offset: 0x3FC2464 VA: 0x3FC2464
	public List<AwardDesc> GetHyperBookAwardList() { }
}
