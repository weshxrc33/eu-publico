// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GuildWarPlayerTitleInfo // TypeDefIndex: 1675
{

	// Fields
	[ProtoMember(1)]
	public uint title_id; // 0x10
	[ProtoMember(2)]
	public uint title_cfg_id; // 0x14
	[ProtoMember(3)]
	public ulong leaderboard_id; // 0x18
	[ProtoMember(4)]
	public ulong clan_id; // 0x20
	[ProtoMember(5)]
	public uint rank; // 0x28
	[ProtoMember(6)]
	public long expire_time; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string region; // 0x38

	// Methods

	// RVA: 0x220180C Offset: 0x220180C VA: 0x220180C
	public void .ctor() { }
}
