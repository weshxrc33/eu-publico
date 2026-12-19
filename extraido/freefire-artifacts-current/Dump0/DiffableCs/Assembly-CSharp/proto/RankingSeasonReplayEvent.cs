// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingSeasonReplayEvent // TypeDefIndex: 7252
{

	// Fields
	[ProtoMember(1)]
	public ERanking.SeasonReplayEventType type; // 0x10
	[ProtoMember(2)]
	public uint date; // 0x14
	[ProtoMember(3)]
	public uint value; // 0x18
	[ProtoMember(4)]
	public float value_float; // 0x1C

	// Methods

	// RVA: 0x3A8ED80 Offset: 0x3A8ED80 VA: 0x3A8ED80
	public void .ctor() { }
}
