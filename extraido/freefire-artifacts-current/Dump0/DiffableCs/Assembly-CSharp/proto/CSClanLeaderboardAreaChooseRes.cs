// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClanLeaderboardAreaChooseRes // TypeDefIndex: 8036
{

	// Fields
	[ProtoMember(1)]
	public uint area_id; // 0x10
	[ProtoMember(2)]
	public long choose_area_time; // 0x18
	[ProtoMember(3)]
	public List<ClanAreaLeaderboardInfo> leaderboards; // 0x20

	// Methods

	// RVA: 0x3BA49A0 Offset: 0x3BA49A0 VA: 0x3BA49A0
	public void .ctor() { }
}
