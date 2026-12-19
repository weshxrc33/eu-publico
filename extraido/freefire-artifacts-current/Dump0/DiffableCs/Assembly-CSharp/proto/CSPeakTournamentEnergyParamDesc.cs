// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPeakTournamentEnergyParamDesc : IMessage // TypeDefIndex: 10998
{

	// Fields
	[ProtoMember(1)]
	public bool is_open; // 0x10
	[ProtoMember(2)]
	public uint win_extra_point_threshold; // 0x14
	[ProtoMember(3)]
	public uint no_extra_point_threshold; // 0x18
	[ProtoMember(4)]
	public uint hide_threshold; // 0x1C

	// Methods

	// RVA: 0x40AF148 Offset: 0x40AF148 VA: 0x40AF148
	public void .ctor() { }

	// RVA: 0x40AF150 Offset: 0x40AF150 VA: 0x40AF150 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
