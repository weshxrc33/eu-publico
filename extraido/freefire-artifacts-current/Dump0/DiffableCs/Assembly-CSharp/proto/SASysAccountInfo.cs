// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SASysAccountInfo // TypeDefIndex: 10160
{

	// Fields
	[ProtoMember(1)]
	public uint total_prestige; // 0x10
	[ProtoMember(2)]
	public uint total_match_count; // 0x14
	[ProtoMember(3)]
	public ulong role_change_match_id; // 0x18
	[ProtoMember(4)]
	public List<SASysMatchData> highlight_data; // 0x20
	[ProtoMember(5)]
	public List<SASysAccountInfo.BadgePrestige> new_badge_prestiges; // 0x28
	[ProtoMember(6)]
	public SASysModeMatchData br_data; // 0x30
	[ProtoMember(7)]
	public SASysModeMatchData cs_data; // 0x38
	[ProtoMember(8)]
	public uint flame_level; // 0x40
	[ProtoMember(9)]
	public uint choose_clan_id; // 0x44
	[ProtoMember(10)]
	public uint choose_pose_id; // 0x48
	[ProtoMember(11)]
	public bool is_use_loading; // 0x4C
	[DefaultValue("")]
	[ProtoMember(12)]
	public string role_cdn_url; // 0x50
	[ProtoMember(13, IsPacked = true)]
	public ulong[] highlight_match_ids_by_client; // 0x58

	// Methods

	// RVA: 0x3DBB318 Offset: 0x3DBB318 VA: 0x3DBB318
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class BadgePrestige // TypeDefIndex: 10159
{

	// Fields
	[ProtoMember(2)]
	public uint prestige; // 0x10
	[ProtoMember(3, IsPacked = true)]
	public uint[] ids; // 0x18
	[ProtoMember(4)]
	public uint end_time; // 0x20

	// Methods

	// RVA: 0x3DBB424 Offset: 0x3DBB424 VA: 0x3DBB424
	public void .ctor() { }
}
