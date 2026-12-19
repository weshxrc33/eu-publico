// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanInviteeExtraInfo // TypeDefIndex: 8046
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string target_info; // 0x18
	[ProtoMember(3)]
	public double score; // 0x20
	[ProtoMember(4)]
	public bool is_gold_medal; // 0x28
	[ProtoMember(5)]
	public bool is_silver_medal; // 0x29
	[ProtoMember(6)]
	public bool is_mvp; // 0x2A
	[ProtoMember(7)]
	public uint kill_count; // 0x2C
	[ProtoMember(8)]
	public uint rescue_count; // 0x30
	[ProtoMember(9)]
	public uint revive_count; // 0x34
	[ProtoMember(10, IsPacked = true)]
	public List<EClan.InviteeRecommendReason> reasons; // 0x38

	// Methods

	// RVA: 0x3BA4C2C Offset: 0x3BA4C2C VA: 0x3BA4C2C
	public void .ctor() { }
}
