// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EighthBSettingDesc // TypeDefIndex: 10974
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint TokenConsume; // 0x14
	[ProtoMember(3)]
	public List<EighthBSettingDesc.LinkageTaskInfo> linkage_task; // 0x18
	[ProtoMember(4)]
	public uint linkage_daily_limit; // 0x20
	[ProtoMember(5)]
	public uint draw_steps; // 0x24
	[ProtoMember(6, IsPacked = true)]
	public uint[] fillings_num; // 0x28
	[ProtoMember(7)]
	public uint random_pool_item; // 0x30
	[ProtoMember(8)]
	public uint ai_generate_times; // 0x34
	[ProtoMember(9)]
	public bool is_leader_default; // 0x38
	[ProtoMember(10)]
	public uint linkage_br_gopos; // 0x3C
	[DefaultValue("")]
	[ProtoMember(11)]
	public string linkage_br_sub_gopos; // 0x40
	[ProtoMember(12)]
	public uint linkage_cs_gopos; // 0x48
	[ProtoMember(13)]
	[DefaultValue("")]
	public string linkage_cs_sub_gopos; // 0x50
	[DefaultValue("")]
	[ProtoMember(14)]
	public string train_cdn_url; // 0x58

	// Methods

	// RVA: 0x40AD850 Offset: 0x40AD850 VA: 0x40AD850
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class LinkageTaskInfo // TypeDefIndex: 10973
{

	// Fields
	[ProtoMember(1)]
	public uint cdt_type; // 0x10
	[ProtoMember(2)]
	public uint cdt_value; // 0x14
	[ProtoMember(3)]
	public uint token_cnt; // 0x18
	[ProtoMember(4)]
	public uint game_mode; // 0x1C

	// Methods

	// RVA: 0x40AD928 Offset: 0x40AD928 VA: 0x40AD928
	public void .ctor() { }
}
