// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimeLeaderboardDesc : IMessage // TypeDefIndex: 10983
{

	// Fields
	[ProtoMember(1)]
	public uint leaderboard_type; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string region; // 0x18
	[ProtoMember(3)]
	public uint leaderboard_switch; // 0x20
	[ProtoMember(4)]
	public uint min_points; // 0x24
	[ProtoMember(5)]
	public uint friend_min_points; // 0x28

	// Methods

	// RVA: 0x40ADEAC Offset: 0x40ADEAC VA: 0x40ADEAC
	public void .ctor() { }

	// RVA: 0x40ADF10 Offset: 0x40ADF10 VA: 0x40ADF10 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
