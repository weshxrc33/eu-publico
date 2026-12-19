// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GroupAnimBaseInfo : CollectionBaseInfo, IComparable<GroupAnimBaseInfo> // TypeDefIndex: 25670
{

	// Fields
	public GroupAnimData group_anim_data; // 0x30

	// Methods

	// RVA: 0x477ECFC Offset: 0x477ECFC VA: 0x477ECFC
	public void .ctor(uint itemid) { }

	[IDTag(0)]
	// RVA: 0x477EF30 Offset: 0x477EF30 VA: 0x477EF30
	public static GroupAnimBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477EFD4 Offset: 0x477EFD4 VA: 0x477EFD4
	public static GroupAnimBaseInfo op_Implicit(EmoteData data) { }

	// RVA: 0x477F078 Offset: 0x477F078 VA: 0x477F078 Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477F168 Offset: 0x477F168 VA: 0x477F168 Slot: 6
	public int CompareTo(GroupAnimBaseInfo other) { }

	// RVA: 0x477F3C4 Offset: 0x477F3C4 VA: 0x477F3C4
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
