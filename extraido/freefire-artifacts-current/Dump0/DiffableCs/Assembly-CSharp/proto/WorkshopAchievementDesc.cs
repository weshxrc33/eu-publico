// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopAchievementDesc // TypeDefIndex: 7484
{

	// Fields
	[ProtoMember(1)]
	public ulong achievement_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string workshop_code; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string name; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string description; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string icon_url; // 0x30
	[ProtoMember(6)]
	public ulong target_progress; // 0x38
	[ProtoMember(8)]
	public uint weight; // 0x40
	[ProtoMember(9)]
	public bool is_hidden; // 0x44
	[ProtoMember(10)]
	public EWorkshopAchievement.State state; // 0x48
	[ProtoMember(11)]
	public WorkshopAchievementLocalization localization; // 0x50
	[ProtoMember(12)]
	[DefaultValue("")]
	public string label_key; // 0x58
	[ProtoMember(13)]
	public long shelf_time; // 0x60
	[ProtoMember(14)]
	public long under_time; // 0x68
	[ProtoMember(15)]
	public EWorkshopAchievement.Status status; // 0x70
	[ProtoMember(16)]
	public long update_time; // 0x78

	// Methods

	// RVA: 0x3A93884 Offset: 0x3A93884 VA: 0x3A93884
	public void .ctor() { }
}
