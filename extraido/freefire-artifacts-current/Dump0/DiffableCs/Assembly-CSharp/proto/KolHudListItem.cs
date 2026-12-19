// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class KolHudListItem // TypeDefIndex: 9876
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint head_pic; // 0x20
	[ProtoMember(4)]
	public uint avatar_frame; // 0x24
	[ProtoMember(5)]
	public PrimePrivilegeDetail prime_privilege_detail; // 0x28
	[ProtoMember(6)]
	public ExternalIconInfo external_icon_info; // 0x30
	[ProtoMember(7)]
	public BadgeInfo badge_info; // 0x38
	[ProtoMember(8)]
	public uint hud_index; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string title; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string description; // 0x50
	[ProtoMember(11, IsPacked = true)]
	public uint[] tags; // 0x58
	[ProtoMember(12)]
	public ulong likes; // 0x60

	// Methods

	// RVA: 0x3DB522C Offset: 0x3DB522C VA: 0x3DB522C
	public void .ctor() { }
}
