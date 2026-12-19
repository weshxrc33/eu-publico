// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPlatformFriendListReq // TypeDefIndex: 8116
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string token; // 0x10
	[ProtoMember(2)]
	public uint platform_sdk_id; // 0x18
	[ProtoMember(3)]
	public uint platform_type; // 0x1C
	[ProtoMember(4)]
	public bool need_presence; // 0x20
	[ProtoMember(5)]
	public bool need_stats; // 0x21
	[ProtoMember(6)]
	public bool need_ranking_stats; // 0x22
	[ProtoMember(7)]
	public bool need_casual_stats; // 0x23
	[ProtoMember(8)]
	public bool need_cs_ranking_stats; // 0x24
	[ProtoMember(9)]
	public bool need_pve_stats; // 0x25
	[ProtoMember(10)]
	public bool need_hippo_ranking_stats; // 0x26

	// Methods

	// RVA: 0x3BA6EA0 Offset: 0x3BA6EA0 VA: 0x3BA6EA0
	public void .ctor() { }

	// RVA: 0x3BA6F04 Offset: 0x3BA6F04 VA: 0x3BA6F04 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x3BA709C Offset: 0x3BA709C VA: 0x3BA709C Slot: 2
	public override int GetHashCode() { }
}
