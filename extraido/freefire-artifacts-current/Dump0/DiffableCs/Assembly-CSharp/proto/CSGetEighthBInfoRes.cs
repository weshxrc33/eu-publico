// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetEighthBInfoRes // TypeDefIndex: 9652
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] own_decorations; // 0x20
	[ProtoMember(4)]
	public EighthBApplyDecorationInfo apply_decoration_info; // 0x28
	[ProtoMember(5)]
	public List<CSGetEighthBInfoRes.AITrainsInfo> ai_trains; // 0x30
	[ProtoMember(6)]
	public uint ai_generate_times; // 0x38
	[ProtoMember(7)]
	public uint claimable_linkage_token_cnt; // 0x3C
	[ProtoMember(8)]
	public uint got_linkage_token_cnt; // 0x40
	[ProtoMember(9)]
	public CSGetEighthBInfoRes.SeventhBOtherMessageInfo seventhb_message; // 0x48

	// Methods

	// RVA: 0x3DB0598 Offset: 0x3DB0598 VA: 0x3DB0598
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class AITrainsInfo // TypeDefIndex: 9650
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string ai_train; // 0x10
	[ProtoMember(2)]
	public bool is_ban; // 0x18

	// Methods

	// RVA: 0x3DB0624 Offset: 0x3DB0624 VA: 0x3DB0624
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SeventhBOtherMessageInfo // TypeDefIndex: 9651
{

	// Fields
	[ProtoMember(1)]
	public uint send_msg_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string other_message; // 0x18
	[ProtoMember(3)]
	public ulong signature_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string signature; // 0x28

	// Methods

	// RVA: 0x3DB0688 Offset: 0x3DB0688 VA: 0x3DB0688
	public void .ctor() { }
}
