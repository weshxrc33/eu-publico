// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MetropolisMatchStats // TypeDefIndex: 9349
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] unlock_weapon_ids; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] unlock_vehicle_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] unlock_flight_ids; // 0x20
	[ProtoMember(4)]
	public uint delta_bonus_times; // 0x28

	// Methods

	// RVA: 0x3CB2D5C Offset: 0x3CB2D5C VA: 0x3CB2D5C
	public void .ctor() { }
}
