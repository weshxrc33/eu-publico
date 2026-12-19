// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LobbyGameEnterStyleDesc : IMessage // TypeDefIndex: 10266
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string start_time; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string end_time; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string lobby_start_icon; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string lobby_start_vfx; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string lobby_start_fontcolor; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string match_fontcolor; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string lobby_mode_icon; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string lobby_mode_vfx; // 0x50
	[ProtoMember(10)]
	[DefaultValue("")]
	public string mode_fontcolor; // 0x58
	[ProtoMember(11)]
	[DefaultValue("")]
	public string mode_map_fontcolor; // 0x60
	[ProtoMember(12)]
	[DefaultValue("")]
	public string mode_ranked_fontcolor; // 0x68
	[ProtoMember(13)]
	[DefaultValue("")]
	public string mode_buff_fontcolor; // 0x70
	[DefaultValue("")]
	[ProtoMember(14)]
	public string mode_buff_vfx; // 0x78
	[DefaultValue("")]
	[ProtoMember(15)]
	public string lobby_mode_bg; // 0x80
	[DefaultValue("")]
	[ProtoMember(16)]
	public string match_queue_icon; // 0x88
	[DefaultValue("")]
	[ProtoMember(17)]
	public string preset_icon; // 0x90
	[DefaultValue("")]
	[ProtoMember(18)]
	public string preset_bg; // 0x98
	[ProtoMember(19)]
	[DefaultValue("")]
	public string info_preset_icon; // 0xA0

	// Methods

	// RVA: 0x3DBECE0 Offset: 0x3DBECE0 VA: 0x3DBECE0
	public void .ctor() { }

	// RVA: 0x3DBEE54 Offset: 0x3DBEE54 VA: 0x3DBEE54 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
