// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VeteranConfigDesc // TypeDefIndex: 10303
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint leave_days; // 0x18
	[ProtoMember(3)]
	public uint chest_leave_days; // 0x1C
	[ProtoMember(8)]
	public uint veteran_switch; // 0x20
	[ProtoMember(14, IsPacked = true)]
	public uint[] veteran_time_class; // 0x28
	[ProtoMember(15)]
	public float auto_mode_prob; // 0x30
	[ProtoMember(19)]
	public uint social_player_mm_count; // 0x34
	[ProtoMember(20)]
	public uint remind_intimacy_limit; // 0x38
	[ProtoMember(21)]
	public uint friends_data_limit; // 0x3C

	// Methods

	// RVA: 0x3DC16C8 Offset: 0x3DC16C8 VA: 0x3DC16C8
	public void .ctor() { }
}
