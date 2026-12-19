// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WorkshopCompletedAchievementInfo // TypeDefIndex: 2470
{

	// Fields
	[ProtoMember(1)]
	public ulong achievement_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string workshop_code; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string label_key; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string name; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string description; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string icon_url; // 0x38
	[ProtoMember(7)]
	public ulong target_progress; // 0x40
	[ProtoMember(9)]
	public long first_completed_at; // 0x48

	// Methods

	// RVA: 0x23177CC Offset: 0x23177CC VA: 0x23177CC
	public void .ctor() { }
}
