// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Flame25BPublicAccountInfo // TypeDefIndex: 9792
{

	// Fields
	[ProtoMember(1)]
	public uint flame_level; // 0x10
	[ProtoMember(2)]
	public uint choose_clan_id; // 0x14
	[ProtoMember(3)]
	public uint like_total; // 0x18
	[ProtoMember(4)]
	public uint player_like_total; // 0x1C
	[ProtoMember(5)]
	public uint cur_progress; // 0x20
	[ProtoMember(6)]
	public List<Flame25BChooseProp> choose_props; // 0x28
	[ProtoMember(7)]
	[DefaultValue("")]
	public string role_cdn_url; // 0x30
	[ProtoMember(8)]
	public List<Flame25BPublicAccountInfo.Flame25BPropInfo> prop_infos; // 0x38
	[ProtoMember(9, IsPacked = true)]
	public uint[] badge_ids; // 0x40
	[ProtoMember(10)]
	public List<Flame25BPublicAccountInfo.Flame25BEvent> events; // 0x48

	// Methods

	// RVA: 0x3DB3288 Offset: 0x3DB3288 VA: 0x3DB3288
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Flame25BProp // TypeDefIndex: 9789
{

	// Fields
	[ProtoMember(1)]
	public uint prop_id; // 0x10
	[ProtoMember(2)]
	public uint prop_value; // 0x14

	// Methods

	// RVA: 0x3DB33E8 Offset: 0x3DB33E8 VA: 0x3DB33E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Flame25BPropInfo // TypeDefIndex: 9790
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2)]
	public uint match_mode; // 0x14
	[ProtoMember(3)]
	public List<Flame25BPublicAccountInfo.Flame25BProp> props; // 0x18

	// Methods

	// RVA: 0x3DB33F0 Offset: 0x3DB33F0 VA: 0x3DB33F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Flame25BEvent // TypeDefIndex: 9791
{

	// Fields
	[ProtoMember(1)]
	public ulong event_serial_id; // 0x10
	[ProtoMember(2)]
	public uint event_id; // 0x18
	[ProtoMember(3)]
	public uint event_type; // 0x1C
	[ProtoMember(4)]
	public long event_time; // 0x20
	[ProtoMember(5)]
	public uint event_value; // 0x28
	[ProtoMember(6)]
	public uint like_count; // 0x2C

	// Methods

	// RVA: 0x3DB347C Offset: 0x3DB347C VA: 0x3DB347C
	public void .ctor() { }
}
