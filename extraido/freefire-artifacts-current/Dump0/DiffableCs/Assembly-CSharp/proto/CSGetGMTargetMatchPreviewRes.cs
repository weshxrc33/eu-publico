// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGMTargetMatchPreviewRes // TypeDefIndex: 7677
{

	// Fields
	[ProtoMember(1)]
	public bool in_match; // 0x10
	[ProtoMember(2)]
	public bool joinable; // 0x11
	[ProtoMember(3)]
	public uint reject_reason; // 0x14
	[ProtoMember(4)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(5)]
	public ulong target_account_id; // 0x20
	[ProtoMember(7)]
	public ulong match_id; // 0x28
	[ProtoMember(8)]
	public uint game_mode; // 0x30
	[ProtoMember(9)]
	public uint match_mode; // 0x34
	[ProtoMember(10)]
	public uint group_mode; // 0x38
	[ProtoMember(11)]
	public long room_create_time; // 0x40
	[ProtoMember(12)]
	public uint cfg_min_time; // 0x48
	[ProtoMember(13)]
	public uint cfg_max_time; // 0x4C
	[ProtoMember(14)]
	public uint map_id; // 0x50

	// Methods

	// RVA: 0x3A98C64 Offset: 0x3A98C64 VA: 0x3A98C64
	public void .ctor() { }
}
