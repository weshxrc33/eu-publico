// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AchievementConfigDesc // TypeDefIndex: 10774
{

	// Fields
	[ProtoMember(1)]
	public EAchievement.Type achievement_type; // 0x10
	[ProtoMember(2)]
	public uint level; // 0x14
	[ProtoMember(3)]
	public uint lower_bound; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string type_icon; // 0x20
	[ProtoMember(5)]
	public List<AwardDesc> awards; // 0x28

	// Methods

	// RVA: 0x3FC1B74 Offset: 0x3FC1B74 VA: 0x3FC1B74
	public void .ctor() { }
}
