// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFFWSAccountGuessingInfoRes // TypeDefIndex: 8748
{

	// Fields
	[ProtoMember(1)]
	public List<FFWSTeamResultsDesc> team_results; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] ai_guess_results; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] player_guess_results; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public List<ELimitedEvent.FFWSGuessingAwardStatus> award_status; // 0x28

	// Methods

	// RVA: 0x3CA10BC Offset: 0x3CA10BC VA: 0x3CA10BC
	public void .ctor() { }
}
