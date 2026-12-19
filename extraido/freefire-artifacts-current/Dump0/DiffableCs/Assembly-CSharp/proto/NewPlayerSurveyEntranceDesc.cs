// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewPlayerSurveyEntranceDesc : IMessage // TypeDefIndex: 10276
{

	// Fields
	[ProtoMember(1)]
	public uint survey_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string survey_link; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] level_limit; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] uid_num; // 0x30
	[ProtoMember(6, IsPacked = true)]
	public uint[] newbie_choice; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string language; // 0x40
	[ProtoMember(8)]
	public bool is_open; // 0x48
	[ProtoMember(9)]
	public uint rewards_show_type; // 0x4C
	[ProtoMember(10)]
	public uint rewards_show_id; // 0x50
	[ProtoMember(11)]
	public uint rewards_show_num; // 0x54
	[ProtoMember(12)]
	public uint rewards_show_time; // 0x58

	// Methods

	// RVA: 0x3DC0040 Offset: 0x3DC0040 VA: 0x3DC0040
	public void .ctor() { }

	// RVA: 0x3DC00C4 Offset: 0x3DC00C4 VA: 0x3DC00C4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
