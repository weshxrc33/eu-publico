// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarFrameBaseInfo : CollectionBaseInfo, IComparable<AvatarFrameBaseInfo> // TypeDefIndex: 25658
{

	// Fields
	public uint avatarFrameId; // 0x30
	public CollectionAvatarFrameData avatarFrameData; // 0x38
	public Item avatarFrameItem; // 0x40
	public bool isPrime; // 0x48
	public bool isEquip; // 0x49

	// Methods

	// RVA: 0x477AF6C Offset: 0x477AF6C VA: 0x477AF6C
	public void .ctor(uint avatarFrameId) { }

	[IDTag(0)]
	// RVA: 0x477B1A4 Offset: 0x477B1A4 VA: 0x477B1A4
	public static AvatarFrameBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477B248 Offset: 0x477B248 VA: 0x477B248
	public static AvatarFrameBaseInfo op_Implicit(CollectionAvatarFrameData data) { }

	// RVA: 0x477B2EC Offset: 0x477B2EC VA: 0x477B2EC Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477B3DC Offset: 0x477B3DC VA: 0x477B3DC Slot: 6
	public int CompareTo(AvatarFrameBaseInfo other) { }

	// RVA: 0x477B618 Offset: 0x477B618 VA: 0x477B618
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
