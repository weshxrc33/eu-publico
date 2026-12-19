// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LeaderboardItem // TypeDefIndex: 7691
{

	// Fields
	[ProtoMember(5)]
	public ulong unique_id; // 0x10
	[ProtoMember(2)]
	public double score; // 0x18
	[ProtoMember(3)]
	public LeaderboardProfile profile; // 0x20
	[ProtoMember(4)]
	public int pos; // 0x28

	// Methods

	// RVA: 0x3A99040 Offset: 0x3A99040 VA: 0x3A99040
	public void .ctor() { }
}
