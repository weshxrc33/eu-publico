// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EmoteBaseInfo : CollectionBaseInfo, IComparable<EmoteBaseInfo> // TypeDefIndex: 25669
{

	// Fields
	public EmoteData emote_data; // 0x30
	public uint emoteId; // 0x38

	// Methods

	// RVA: 0x477E62C Offset: 0x477E62C VA: 0x477E62C
	public void .ctor(uint itemid) { }

	[IDTag(0)]
	// RVA: 0x477E860 Offset: 0x477E860 VA: 0x477E860
	public static EmoteBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477E904 Offset: 0x477E904 VA: 0x477E904
	public static EmoteBaseInfo op_Implicit(EmoteData data) { }

	// RVA: 0x477E9A8 Offset: 0x477E9A8 VA: 0x477E9A8 Slot: 6
	public int CompareTo(EmoteBaseInfo other) { }
}
