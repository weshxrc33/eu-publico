// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AchievementUpdateNtf // TypeDefIndex: 1571
{

	// Fields
	[ProtoMember(1)]
	public List<AchievementStatsUpdateInfo> ach_stats; // 0x10
	[ProtoMember(2)]
	public List<AchievementEntryUpdateInfo> ach_entries; // 0x18
	[ProtoMember(3)]
	public bool sync_history; // 0x20

	// Methods

	// RVA: 0x220068C Offset: 0x220068C VA: 0x220068C
	public void .ctor() { }
}
