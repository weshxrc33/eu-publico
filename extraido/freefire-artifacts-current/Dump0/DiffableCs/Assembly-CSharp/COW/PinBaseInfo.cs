// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PinBaseInfo : CollectionBaseInfo, IComparable<PinBaseInfo> // TypeDefIndex: 25666
{

	// Fields
	public PinData pin_data; // 0x30

	// Methods

	// RVA: 0x477D5A8 Offset: 0x477D5A8 VA: 0x477D5A8
	public void .ctor(uint itemid) { }

	[IDTag(0)]
	// RVA: 0x477D7DC Offset: 0x477D7DC VA: 0x477D7DC
	public static PinBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477D880 Offset: 0x477D880 VA: 0x477D880
	public static PinBaseInfo op_Implicit(PinData data) { }

	// RVA: 0x477D924 Offset: 0x477D924 VA: 0x477D924 Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477DA14 Offset: 0x477DA14 VA: 0x477DA14 Slot: 6
	public int CompareTo(PinBaseInfo other) { }

	// RVA: 0x477DA80 Offset: 0x477DA80 VA: 0x477DA80
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
