// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopAchievementProgressResult // TypeDefIndex: 7488
{

	// Fields
	[ProtoMember(1)]
	public ulong user_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string achievement_label_key; // 0x18
	[ProtoMember(3)]
	public WorkshopAchievementProgress progress; // 0x20
	[ProtoMember(4)]
	public bool newly_completed; // 0x28
	[ProtoMember(5)]
	public EWorkshopAchievement.Result result; // 0x2C

	// Methods

	// RVA: 0x3A93A54 Offset: 0x3A93A54 VA: 0x3A93A54
	public void .ctor() { }
}
