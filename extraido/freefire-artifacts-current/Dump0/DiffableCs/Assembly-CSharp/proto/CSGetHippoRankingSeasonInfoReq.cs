// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetHippoRankingSeasonInfoReq // TypeDefIndex: 9561
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lock_region; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string noti_region; // 0x20

	// Methods

	// RVA: 0x3DAEACC Offset: 0x3DAEACC VA: 0x3DAEACC
	public void .ctor() { }
}
