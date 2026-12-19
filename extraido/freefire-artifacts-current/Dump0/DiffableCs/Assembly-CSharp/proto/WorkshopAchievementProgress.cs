// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopAchievementProgress // TypeDefIndex: 7485
{

	// Fields
	[ProtoMember(1)]
	public ulong achievement_id; // 0x10
	[ProtoMember(2)]
	public ulong progress; // 0x18
	[ProtoMember(3)]
	public bool completed; // 0x20
	[ProtoMember(4)]
	public long first_completed_at; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string label_key; // 0x30

	// Methods

	// RVA: 0x3A93928 Offset: 0x3A93928 VA: 0x3A93928
	public void .ctor() { }
}
