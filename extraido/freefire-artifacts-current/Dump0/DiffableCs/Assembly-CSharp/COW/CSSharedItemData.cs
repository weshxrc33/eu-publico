// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSSharedItemData : CSVBaseData, IGetId, IEventContext // TypeDefIndex: 11412
{

	// Fields
	public static bool LocIdxSerialized; // 0x0
	public uint iID; // 0x10
	public uint nameId; // 0x14
	public uint descriptionId; // 0x18
	private ResourceID m_iconRes; // 0x1C
	public byte Rare; // 0x20
	public bool isUnique; // 0x21
	public byte IconInAB; // 0x22
	public byte itemType; // 0x23
	public byte collectionType; // 0x24

	// Properties
	public ResourceID iconRes { get; set; }
	public string name { get; }
	public string description { get; }
	public virtual ResourceID BigIcon { get; }
	public byte subType { get; }
	public string endTime { get; }

	// Methods

	// RVA: 0x475F220 Offset: 0x475F220 VA: 0x475F220
	public ResourceID get_iconRes() { }

	// RVA: 0x475F2FC Offset: 0x475F2FC VA: 0x475F2FC
	public void set_iconRes(ResourceID value) { }

	// RVA: 0x475F35C Offset: 0x475F35C VA: 0x475F35C
	public string get_name() { }

	// RVA: 0x475F3EC Offset: 0x475F3EC VA: 0x475F3EC
	public string get_description() { }

	// RVA: 0x475F6AC Offset: 0x475F6AC VA: 0x475F6AC Slot: 14
	public uint GetId() { }

	// RVA: 0x475F704 Offset: 0x475F704 VA: 0x475F704 Slot: 15
	public virtual ResourceID get_BigIcon() { }

	// RVA: 0x475F61C Offset: 0x475F61C VA: 0x475F61C
	public byte get_subType() { }

	// RVA: 0x475F818 Offset: 0x475F818 VA: 0x475F818
	public string get_endTime() { }

	// RVA: 0x475F1B8 Offset: 0x475F1B8 VA: 0x475F1B8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x475EBE8 Offset: 0x475EBE8 VA: 0x475EBE8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x475F0D4 Offset: 0x475F0D4 VA: 0x475F0D4
	public void .ctor() { }

	// RVA: 0x475F8A8 Offset: 0x475F8A8 VA: 0x475F8A8 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x475F950 Offset: 0x475F950 VA: 0x475F950 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x475FBFC Offset: 0x475FBFC VA: 0x475FBFC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x475FC04 Offset: 0x475FC04 VA: 0x475FC04
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x475FC50 Offset: 0x475FC50 VA: 0x475FC50
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x475FC58 Offset: 0x475FC58 VA: 0x475FC58
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
