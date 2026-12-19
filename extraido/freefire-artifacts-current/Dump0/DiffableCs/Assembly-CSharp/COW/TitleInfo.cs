// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TitleInfo : CollectionBaseInfo, IComparable<TitleInfo> // TypeDefIndex: 25671
{

	// Fields
	public TitleData title_data; // 0x30

	// Methods

	// RVA: 0x477F420 Offset: 0x477F420 VA: 0x477F420
	public void .ctor(uint itemid) { }

	[IDTag(0)]
	// RVA: 0x477F688 Offset: 0x477F688 VA: 0x477F688
	public static TitleInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477F72C Offset: 0x477F72C VA: 0x477F72C
	public static TitleInfo op_Implicit(TitleData data) { }

	// RVA: 0x477F7D0 Offset: 0x477F7D0 VA: 0x477F7D0 Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477F8C0 Offset: 0x477F8C0 VA: 0x477F8C0 Slot: 6
	public int CompareTo(TitleInfo other) { }

	// RVA: 0x477FC04 Offset: 0x477FC04 VA: 0x477FC04
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
