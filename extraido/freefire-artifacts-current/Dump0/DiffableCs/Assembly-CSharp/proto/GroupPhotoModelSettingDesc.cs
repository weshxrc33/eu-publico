// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GroupPhotoModelSettingDesc : IMessage // TypeDefIndex: 10802
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint pose_place; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string resource_name; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string position1; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string rotation1; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string position2; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string rotation2; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string rank_position1; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string rank_rotation1; // 0x48
	[ProtoMember(10)]
	[DefaultValue("")]
	public string rank_position2; // 0x50
	[ProtoMember(11)]
	[DefaultValue("")]
	public string rank_rotation2; // 0x58

	// Methods

	// RVA: 0x3FC3FE0 Offset: 0x3FC3FE0 VA: 0x3FC3FE0
	public void .ctor() { }

	// RVA: 0x3FC40C4 Offset: 0x3FC40C4 VA: 0x3FC40C4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
