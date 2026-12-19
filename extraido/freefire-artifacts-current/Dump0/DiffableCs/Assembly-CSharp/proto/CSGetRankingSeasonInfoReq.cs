// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetRankingSeasonInfoReq // TypeDefIndex: 7631
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lock_region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string noti_region; // 0x20

	// Methods

	// RVA: 0x3A96004 Offset: 0x3A96004 VA: 0x3A96004
	public void .ctor() { }
}
