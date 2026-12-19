// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountCollectionsRes // TypeDefIndex: 7760
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] collection_actions; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] collection_skill_skins; // 0x18
	[ProtoMember(3)]
	public uint load_out_v2; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] final_shots; // 0x28
	[ProtoMember(5)]
	public uint super_emote; // 0x30
	[ProtoMember(6)]
	public uint loading_card; // 0x34
	[ProtoMember(7)]
	public uint avatar_frame; // 0x38
	[ProtoMember(8)]
	public uint finish_move; // 0x3C
	[ProtoMember(9)]
	public uint mvp_info_board; // 0x40
	[ProtoMember(10)]
	public uint mvp_head_sign; // 0x44

	// Methods

	// RVA: 0x3A9AE08 Offset: 0x3A9AE08 VA: 0x3A9AE08
	public void .ctor() { }
}
