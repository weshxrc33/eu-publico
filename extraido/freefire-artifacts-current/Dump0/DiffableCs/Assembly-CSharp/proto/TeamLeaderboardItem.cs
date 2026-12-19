// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TeamLeaderboardItem // TypeDefIndex: 7694
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public double score; // 0x18
	[ProtoMember(3)]
	public TeamLeaderboardProfile team_profile; // 0x20
	[ProtoMember(4)]
	public int pos; // 0x28

	// Methods

	// RVA: 0x3A99058 Offset: 0x3A99058 VA: 0x3A99058
	public void .ctor() { }
}
