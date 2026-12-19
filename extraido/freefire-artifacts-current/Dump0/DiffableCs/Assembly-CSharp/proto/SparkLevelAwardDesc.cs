// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SparkLevelAwardDesc // TypeDefIndex: 11044
{

	// Fields
	[ProtoMember(1)]
	public uint level; // 0x10
	[ProtoMember(2)]
	public uint exp_upgrade; // 0x14
	[ProtoMember(3)]
	public uint stage_change; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public List<EFriend.SparkFeatureUnlockType> feature_unlock; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string feature_icon; // 0x28
	[ProtoMember(6)]
	public AwardDesc spark_level_award; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string feature_title; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string feature_content; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string feature_icon_ash; // 0x48
	[ProtoMember(10)]
	[DefaultValue("")]
	public string feature_announce_icon; // 0x50
	[ProtoMember(11)]
	[DefaultValue("")]
	public string gacha_icon; // 0x58

	// Methods

	// RVA: 0x40B0CE4 Offset: 0x40B0CE4 VA: 0x40B0CE4
	public void .ctor() { }
}
