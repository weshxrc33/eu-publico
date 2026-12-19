// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountMetropolisInfoRes // TypeDefIndex: 9348
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] weapon_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] vehicle_ids; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] flight_ids; // 0x28
	[ProtoMember(5)]
	public uint used_bonus_times; // 0x30
	[ProtoMember(6)]
	public uint recently_gained_cash; // 0x34

	// Methods

	// RVA: 0x3CB2D54 Offset: 0x3CB2D54 VA: 0x3CB2D54
	public void .ctor() { }
}
