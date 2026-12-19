// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuildWarTitleInfo : IMessage // TypeDefIndex: 6994
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public ulong clan_id; // 0x18
	[ProtoMember(3)]
	public uint title_cfg_id; // 0x20
	[ProtoMember(4)]
	public ulong leaderboard_id; // 0x28
	[ProtoMember(5)]
	public uint rank; // 0x30
	[ProtoMember(6)]
	public long expire_time; // 0x38
	[ProtoMember(7)]
	public long reward_time; // 0x40
	[ProtoMember(8)]
	public bool is_equipped; // 0x48
	public string clan_name; // 0x50

	// Methods

	// RVA: 0x3A899C8 Offset: 0x3A899C8 VA: 0x3A899C8
	public void .ctor() { }

	// RVA: 0x3A89A7C Offset: 0x3A89A7C VA: 0x3A89A7C
	private void OnConstructor() { }

	// RVA: 0x3A89AEC Offset: 0x3A89AEC VA: 0x3A89AEC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
