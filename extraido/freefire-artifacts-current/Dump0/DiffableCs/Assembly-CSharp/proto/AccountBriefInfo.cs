// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountBriefInfo // TypeDefIndex: 6655
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic basic_info; // 0x10
	[ProtoMember(2)]
	public SocialBasicInfo social_info; // 0x18
	[ProtoMember(4)]
	public uint br_heroic_mark_count; // 0x20
	[ProtoMember(5)]
	public uint cs_heroic_mark_count; // 0x24
	[ProtoMember(6)]
	public uint br_master_mark_count; // 0x28
	[ProtoMember(7)]
	public uint cs_master_mark_count; // 0x2C
	[ProtoMember(8)]
	public uint br_grandmaster_mark_count; // 0x30
	[ProtoMember(9)]
	public uint cs_grandmaster_mark_count; // 0x34

	// Methods

	// RVA: 0x3A83BE4 Offset: 0x3A83BE4 VA: 0x3A83BE4
	public void .ctor() { }
}
