// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPeakTournamentCDNDesc : IMessage // TypeDefIndex: 11011
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string cdn_url; // 0x18

	// Methods

	// RVA: 0x40AFBC4 Offset: 0x40AFBC4 VA: 0x40AFBC4
	public void .ctor() { }

	// RVA: 0x40AFC28 Offset: 0x40AFC28 VA: 0x40AFC28 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
