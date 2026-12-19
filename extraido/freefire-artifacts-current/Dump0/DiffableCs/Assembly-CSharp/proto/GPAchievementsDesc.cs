// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GPAchievementsDesc // TypeDefIndex: 11042
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string gp_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string name; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string desc; // 0x28
	[ProtoMember(5)]
	public long start_time; // 0x30
	[ProtoMember(6)]
	public long end_time; // 0x38
	[ProtoMember(7)]
	public GPAchievementCdt conditions; // 0x40

	// Methods

	// RVA: 0x40B0C58 Offset: 0x40B0C58 VA: 0x40B0C58
	public void .ctor() { }
}
