// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HeadPicBaseInfo : CollectionBaseInfo, IComparable<HeadPicBaseInfo>, IEventContext // TypeDefIndex: 25659
{

	// Fields
	public uint headpic_id; // 0x30
	public HeadPicData headpic_data; // 0x38
	public Item headpic_item; // 0x40

	// Methods

	// RVA: 0x477B674 Offset: 0x477B674 VA: 0x477B674
	public void .ctor(uint headpicId) { }

	[IDTag(0)]
	// RVA: 0x477B8AC Offset: 0x477B8AC VA: 0x477B8AC
	public static HeadPicBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477B948 Offset: 0x477B948 VA: 0x477B948
	public static HeadPicBaseInfo op_Implicit(HeadPicData pd) { }

	// RVA: 0x477B9EC Offset: 0x477B9EC VA: 0x477B9EC Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477BADC Offset: 0x477BADC VA: 0x477BADC Slot: 6
	public int CompareTo(HeadPicBaseInfo other) { }

	// RVA: 0x477BB48 Offset: 0x477BB48 VA: 0x477BB48
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
