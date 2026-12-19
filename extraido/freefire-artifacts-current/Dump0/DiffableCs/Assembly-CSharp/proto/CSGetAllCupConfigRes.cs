// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAllCupConfigRes : IMessage // TypeDefIndex: 7706
{

	// Fields
	[ProtoMember(1)]
	public List<CSGetCupConfigRes> settings; // 0x10
	[ProtoMember(2)]
	public CupTeamDesc team_setting; // 0x18
	[ProtoMember(4)]
	public List<CupRuleDesc> rules; // 0x20

	// Methods

	// RVA: 0x3A993AC Offset: 0x3A993AC VA: 0x3A993AC
	public void .ctor() { }

	// RVA: 0x3A9948C Offset: 0x3A9948C VA: 0x3A9948C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
