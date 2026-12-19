// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RankingTitleInfo : IMessage // TypeDefIndex: 2360
{

	// Fields
	[ProtoMember(1)]
	public uint title_cfg_id; // 0x10
	[ProtoMember(2)]
	public ulong leaderboard_id; // 0x18
	[ProtoMember(3)]
	public uint rank; // 0x20
	[ProtoMember(4)]
	public long expire_time; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string region; // 0x30

	// Methods

	// RVA: 0x2312B6C Offset: 0x2312B6C VA: 0x2312B6C
	public void .ctor() { }

	// RVA: 0x2312BD0 Offset: 0x2312BD0 VA: 0x2312BD0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
