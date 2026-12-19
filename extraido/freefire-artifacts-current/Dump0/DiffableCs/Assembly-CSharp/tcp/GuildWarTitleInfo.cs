// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GuildWarTitleInfo : IMessage // TypeDefIndex: 2358
{

	// Fields
	[ProtoMember(1)]
	public uint title_cfg_id; // 0x10
	[ProtoMember(2)]
	public ulong leaderboard_id; // 0x18
	[ProtoMember(3)]
	public ulong clan_id; // 0x20
	[ProtoMember(4)]
	public uint rank; // 0x28
	[ProtoMember(5)]
	public long expire_time; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string region; // 0x38
	public string clan_name; // 0x40

	// Methods

	// RVA: 0x231293C Offset: 0x231293C VA: 0x231293C
	public void .ctor() { }

	// RVA: 0x23129F0 Offset: 0x23129F0 VA: 0x23129F0
	private void OnConstructor() { }

	// RVA: 0x2312A60 Offset: 0x2312A60 VA: 0x2312A60 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
