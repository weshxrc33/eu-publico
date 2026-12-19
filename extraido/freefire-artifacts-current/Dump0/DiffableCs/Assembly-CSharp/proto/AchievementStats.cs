// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AchievementStats // TypeDefIndex: 9066
{

	// Fields
	[ProtoMember(1)]
	public EAchievement.Type type; // 0x10
	[ProtoMember(2)]
	public uint level; // 0x14
	[ProtoMember(3)]
	public uint points; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] awarded_level; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string rank_info; // 0x28

	// Methods

	// RVA: 0x3CAB1AC Offset: 0x3CAB1AC VA: 0x3CAB1AC
	public void .ctor() { }
}
