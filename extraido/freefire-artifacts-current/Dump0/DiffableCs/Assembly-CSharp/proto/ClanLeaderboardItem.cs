// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanLeaderboardItem // TypeDefIndex: 7693
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	public double score; // 0x18
	[ProtoMember(3)]
	public ClanLeaderboardProfile clan_profile; // 0x20
	[ProtoMember(4)]
	public int pos; // 0x28

	// Methods

	// RVA: 0x3A99050 Offset: 0x3A99050 VA: 0x3A99050
	public void .ctor() { }
}
