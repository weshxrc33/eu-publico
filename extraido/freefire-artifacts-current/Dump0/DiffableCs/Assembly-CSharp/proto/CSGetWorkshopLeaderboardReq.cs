// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopLeaderboardReq // TypeDefIndex: 8916
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	public List<string> leaderboard_name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string language; // 0x20

	// Methods

	// RVA: 0x3CA5164 Offset: 0x3CA5164 VA: 0x3CA5164
	public void .ctor() { }
}
