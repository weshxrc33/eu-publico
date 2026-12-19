// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPeakPreTeamPointDesc : IMessage // TypeDefIndex: 11066
{

	// Fields
	[ProtoMember(1)]
	public uint pre_team_num; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] players; // 0x18

	// Methods

	// RVA: 0x40B1AD4 Offset: 0x40B1AD4 VA: 0x40B1AD4
	public void .ctor() { }

	// RVA: 0x40B1ADC Offset: 0x40B1ADC VA: 0x40B1ADC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
