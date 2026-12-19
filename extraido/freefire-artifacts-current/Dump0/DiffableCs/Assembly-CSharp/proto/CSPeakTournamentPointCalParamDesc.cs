// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPeakTournamentPointCalParamDesc : IMessage // TypeDefIndex: 10993
{

	// Fields
	[ProtoMember(1)]
	public uint default_point; // 0x10
	[ProtoMember(2)]
	public double MinEaRatio; // 0x18
	[ProtoMember(3)]
	public double MaxEaRatio; // 0x20
	[ProtoMember(4)]
	public uint min_point; // 0x28
	[ProtoMember(5)]
	public uint max_point; // 0x2C
	[ProtoMember(6)]
	public bool is_new_algorithm; // 0x30

	// Methods

	// RVA: 0x40AF028 Offset: 0x40AF028 VA: 0x40AF028
	public void .ctor() { }

	// RVA: 0x40AF030 Offset: 0x40AF030 VA: 0x40AF030 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
