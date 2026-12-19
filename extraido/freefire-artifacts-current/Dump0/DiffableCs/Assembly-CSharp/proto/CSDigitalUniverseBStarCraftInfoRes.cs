// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSDigitalUniverseBStarCraftInfoRes // TypeDefIndex: 9118
{

	// Fields
	[ProtoMember(1)]
	public List<CSDigitalUniverseBStarCraftInfoRes.PlayerInfo> player_infos; // 0x10
	[ProtoMember(2)]
	public uint daily_assistance_times; // 0x18
	[ProtoMember(3)]
	public List<CSDigitalUniverseBStarCraftInfoRes.AssistanceInfo> assistance_history; // 0x20
	[ProtoMember(4)]
	public uint upvoted_times; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string message_text; // 0x30
	[ProtoMember(6, IsPacked = true)]
	public uint[] claimed_target_list; // 0x38
	[ProtoMember(7)]
	public ulong assist_timestamp; // 0x40

	// Methods

	// RVA: 0x3CAC508 Offset: 0x3CAC508 VA: 0x3CAC508
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class PlayerInfo // TypeDefIndex: 9116
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint progress; // 0x18
	[ProtoMember(3)]
	public uint gravitational_value; // 0x1C
	[ProtoMember(4)]
	public ulong assistance_left_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string nick_name; // 0x28
	[ProtoMember(6)]
	public uint group_times; // 0x30
	[ProtoMember(7)]
	public uint assistance_times; // 0x34
	[ProtoMember(8)]
	public uint head_pic; // 0x38
	[ProtoMember(9)]
	public long upvote_timestamp; // 0x40

	// Methods

	// RVA: 0x3CAC614 Offset: 0x3CAC614 VA: 0x3CAC614
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class AssistanceInfo // TypeDefIndex: 9117
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string nick_name; // 0x18
	[ProtoMember(3)]
	public uint head_pic; // 0x20
	[ProtoMember(4)]
	public ulong timestamp; // 0x28

	// Methods

	// RVA: 0x3CAC678 Offset: 0x3CAC678 VA: 0x3CAC678
	public void .ctor() { }
}
