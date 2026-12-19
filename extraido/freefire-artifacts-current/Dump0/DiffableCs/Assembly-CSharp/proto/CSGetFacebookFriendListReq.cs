// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFacebookFriendListReq // TypeDefIndex: 8115
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string token; // 0x10
	[ProtoMember(2)]
	public bool need_presence; // 0x18
	[ProtoMember(3)]
	public bool need_stats; // 0x19
	[ProtoMember(4)]
	public bool need_ranking_stats; // 0x1A
	[ProtoMember(5)]
	public bool need_casual_stats; // 0x1B
	[ProtoMember(6)]
	public bool need_cs_ranking_stats; // 0x1C
	[ProtoMember(7)]
	public bool need_pve_stats; // 0x1D
	[ProtoMember(8)]
	public bool need_hippo_ranking_stats; // 0x1E

	// Methods

	// RVA: 0x3BA6E3C Offset: 0x3BA6E3C VA: 0x3BA6E3C
	public void .ctor() { }
}
