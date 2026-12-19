// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPeakTournamentAwardDesc : IMessage // TypeDefIndex: 10992
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[ProtoMember(2)]
	public uint point; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> awards; // 0x18

	// Methods

	// RVA: 0x40AED74 Offset: 0x40AED74 VA: 0x40AED74
	public void .ctor() { }

	// RVA: 0x40AEE00 Offset: 0x40AEE00 VA: 0x40AEE00 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
