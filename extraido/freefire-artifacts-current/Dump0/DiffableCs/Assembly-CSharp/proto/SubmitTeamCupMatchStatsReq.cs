// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SubmitTeamCupMatchStatsReq // TypeDefIndex: 7744
{

	// Fields
	[ProtoMember(1)]
	public ulong match_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lock_region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string noti_region; // 0x20
	[ProtoMember(4)]
	public CupMatchStats stats; // 0x28

	// Methods

	// RVA: 0x3A9A7F8 Offset: 0x3A9A7F8 VA: 0x3A9A7F8
	public void .ctor() { }
}
