// Dll : Assembly-CSharp.dll
// Namespace: COW
public class VehicleSkinBaseInfo : CollectionBaseInfo, IComparable<VehicleSkinBaseInfo> // TypeDefIndex: 25668
{

	// Fields
	public VehicleSkinData vehicle_skin_data; // 0x30
	public uint vehicle_id; // 0x38

	// Methods

	// RVA: 0x477E0E0 Offset: 0x477E0E0 VA: 0x477E0E0
	public void .ctor(uint itemid) { }

	[IDTag(1)]
	// RVA: 0x477E31C Offset: 0x477E31C VA: 0x477E31C
	public static VehicleSkinBaseInfo op_Implicit(Item it) { }

	[IDTag(0)]
	// RVA: 0x477E3B8 Offset: 0x477E3B8 VA: 0x477E3B8
	public static VehicleSkinBaseInfo op_Implicit(VehicleSkinData data) { }

	// RVA: 0x477E454 Offset: 0x477E454 VA: 0x477E454 Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477E564 Offset: 0x477E564 VA: 0x477E564 Slot: 6
	public int CompareTo(VehicleSkinBaseInfo other) { }

	// RVA: 0x477E5D0 Offset: 0x477E5D0 VA: 0x477E5D0
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
