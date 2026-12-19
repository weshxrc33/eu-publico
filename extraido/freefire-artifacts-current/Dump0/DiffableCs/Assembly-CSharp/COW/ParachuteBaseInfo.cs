// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ParachuteBaseInfo : CollectionBaseInfo, IComparable<ParachuteBaseInfo> // TypeDefIndex: 25663
{

	// Fields
	public ParachuteData parachute_data; // 0x30

	// Methods

	// RVA: 0x477C60C Offset: 0x477C60C VA: 0x477C60C
	public void .ctor(uint itemid) { }

	[IDTag(0)]
	// RVA: 0x477C840 Offset: 0x477C840 VA: 0x477C840
	public static ParachuteBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477C8E4 Offset: 0x477C8E4 VA: 0x477C8E4
	public static ParachuteBaseInfo op_Implicit(ParachuteData data) { }

	// RVA: 0x477C988 Offset: 0x477C988 VA: 0x477C988 Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477CA78 Offset: 0x477CA78 VA: 0x477CA78 Slot: 6
	public int CompareTo(ParachuteBaseInfo other) { }

	// RVA: 0x477CAE4 Offset: 0x477CAE4 VA: 0x477CAE4
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
