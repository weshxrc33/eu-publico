// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopAchievementProgressUpdate // TypeDefIndex: 7487
{

	// Fields
	[ProtoMember(1)]
	public ulong user_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string achievement_label_key; // 0x18
	[ProtoMember(3)]
	public ulong target_progress; // 0x20

	// Methods

	// RVA: 0x3A939F0 Offset: 0x3A939F0 VA: 0x3A939F0
	public void .ctor() { }
}
