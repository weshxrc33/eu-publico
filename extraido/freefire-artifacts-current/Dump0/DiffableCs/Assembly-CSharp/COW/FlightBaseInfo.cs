// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FlightBaseInfo : CollectionBaseInfo, IComparable<FlightBaseInfo> // TypeDefIndex: 25665
{

	// Fields
	public FlightData flight_data; // 0x30

	// Methods

	// RVA: 0x477D06C Offset: 0x477D06C VA: 0x477D06C
	public void .ctor() { }

	// RVA: 0x477D074 Offset: 0x477D074 VA: 0x477D074
	public void .ctor(uint itemid) { }

	[IDTag(0)]
	// RVA: 0x477D2A8 Offset: 0x477D2A8 VA: 0x477D2A8
	public static FlightBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477D34C Offset: 0x477D34C VA: 0x477D34C
	public static FlightBaseInfo op_Implicit(SkyboardData data) { }

	// RVA: 0x477D3F0 Offset: 0x477D3F0 VA: 0x477D3F0 Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477D4E0 Offset: 0x477D4E0 VA: 0x477D4E0 Slot: 6
	public int CompareTo(FlightBaseInfo other) { }

	// RVA: 0x477D54C Offset: 0x477D54C VA: 0x477D54C
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
