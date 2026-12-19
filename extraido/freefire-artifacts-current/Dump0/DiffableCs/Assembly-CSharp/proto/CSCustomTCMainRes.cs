// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCustomTCMainRes // TypeDefIndex: 9315
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public CustomTCConstantDesc constant; // 0x18
	[ProtoMember(3)]
	public List<CustomTCPieceDesc> pieces; // 0x20
	[ProtoMember(4)]
	public List<CustomTCRewardDesc> rewards; // 0x28
	[ProtoMember(5)]
	public List<CSCustomTCMainRes.RewardInfo> reward_infos; // 0x30
	[ProtoMember(6)]
	public uint current_piece; // 0x38
	[ProtoMember(7)]
	public uint progress; // 0x3C
	[ProtoMember(8)]
	public uint free_count; // 0x40

	// Methods

	// RVA: 0x3CB152C Offset: 0x3CB152C VA: 0x3CB152C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class RewardInfo // TypeDefIndex: 9314
{

	// Fields
	[ProtoMember(1)]
	public uint piece; // 0x10
	[ProtoMember(2)]
	public uint amount; // 0x14

	// Methods

	// RVA: 0x3CB1660 Offset: 0x3CB1660 VA: 0x3CB1660
	public void .ctor() { }
}
