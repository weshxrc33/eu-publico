// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FFWSTeamResultsDesc // TypeDefIndex: 10623
{

	// Fields
	[ProtoMember(1)]
	public uint team_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] scores; // 0x18
	[ProtoMember(3)]
	public bool is_champion; // 0x20

	// Methods

	// RVA: 0x3FBB5FC Offset: 0x3FBB5FC VA: 0x3FBB5FC
	public void .ctor() { }
}
