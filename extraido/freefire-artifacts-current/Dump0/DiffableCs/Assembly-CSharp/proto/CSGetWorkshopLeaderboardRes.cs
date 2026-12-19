// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopLeaderboardRes // TypeDefIndex: 8917
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	public List<WorkshopLeaderboard> leaderboard; // 0x18
	[ProtoMember(3)]
	public uint size; // 0x20

	// Methods

	// RVA: 0x3CA522C Offset: 0x3CA522C VA: 0x3CA522C
	public void .ctor() { }
}
