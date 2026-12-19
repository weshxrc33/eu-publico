// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GroupPhotoTemplatePosition : IMessage // TypeDefIndex: 10804
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string pose_male; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string pose_female; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string name_bar_position; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string pose_position; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string pose_cdn; // 0x30
	[ProtoMember(6)]
	public uint name_bar_target; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string switch_position; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string season_replay_name_bar_position; // 0x48
	[ProtoMember(9)]
	public uint season_replay_name_bar_target; // 0x50
	[ProtoMember(10)]
	[DefaultValue("")]
	public string pose_light; // 0x58
	[DefaultValue("")]
	[ProtoMember(11)]
	public string chosen_pose_cdn; // 0x60
	[DefaultValue("")]
	[ProtoMember(12)]
	public string switch_btn_center; // 0x68
	[DefaultValue("")]
	[ProtoMember(13)]
	public string switch_btn_size; // 0x70
	[ProtoMember(14)]
	[DefaultValue("")]
	public string rank_name_bar_position; // 0x78
	[ProtoMember(15)]
	[DefaultValue("")]
	public string rank_pose_position; // 0x80

	// Methods

	// RVA: 0x3FC4424 Offset: 0x3FC4424 VA: 0x3FC4424
	public void .ctor() { }

	// RVA: 0x3FC4548 Offset: 0x3FC4548 VA: 0x3FC4548 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
