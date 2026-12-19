// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetInteractionRecordRes // TypeDefIndex: 7535
{

	// Fields
	[ProtoMember(1)]
	public List<CSGetInteractionRecordRes.InteractionRecord> interactions; // 0x10
	[ProtoMember(2)]
	public uint total_num; // 0x18
	[ProtoMember(3)]
	public uint today_num; // 0x1C

	// Methods

	// RVA: 0x3A94208 Offset: 0x3A94208 VA: 0x3A94208
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class InteractionRecord // TypeDefIndex: 7534
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic info; // 0x10
	[ProtoMember(2)]
	public long interact_at; // 0x18
	[ProtoMember(3)]
	public uint match_mode; // 0x20
	[ProtoMember(4)]
	public uint game_mode; // 0x24
	[ProtoMember(5)]
	public bool liked; // 0x28
	[ProtoMember(6)]
	public bool is_gifted; // 0x29
	[ProtoMember(7)]
	public List<SpectateRewardInfo> spectate_rewards; // 0x30

	// Methods

	// RVA: 0x3A94294 Offset: 0x3A94294 VA: 0x3A94294
	public void .ctor() { }
}
