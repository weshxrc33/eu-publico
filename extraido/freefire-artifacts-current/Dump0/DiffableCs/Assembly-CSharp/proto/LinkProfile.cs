// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LinkProfile // TypeDefIndex: 8071
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(2)]
	public uint link_start_timestamp; // 0x14
	[ProtoMember(3)]
	public uint link_end_timestamp; // 0x18
	[ProtoMember(4)]
	public uint link_max; // 0x1C
	[ProtoMember(5)]
	public uint link_game_daily_max; // 0x20
	[ProtoMember(6)]
	public uint link_exchange_daily_max; // 0x24
	[ProtoMember(7)]
	public uint game_link; // 0x28
	[ProtoMember(8)]
	public uint exchange_link; // 0x2C
	[ProtoMember(9)]
	public uint link_show_timestamp; // 0x30
	[ProtoMember(10)]
	public uint level_free; // 0x34
	[ProtoMember(11)]
	public EProfile.LinkProfileTagType tag_type; // 0x38

	// Methods

	// RVA: 0x3BA6420 Offset: 0x3BA6420 VA: 0x3BA6420
	public void .ctor() { }
}
