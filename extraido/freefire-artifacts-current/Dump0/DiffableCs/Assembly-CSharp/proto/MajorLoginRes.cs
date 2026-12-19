// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MajorLoginRes : IMessage // TypeDefIndex: 8305
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lock_region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string noti_region; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string ip_region; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string agora_environment; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string new_active_region; // 0x38
	[ProtoMember(7)]
	public List<string> recommend_regions; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string token; // 0x48
	[ProtoMember(9)]
	public uint ttl; // 0x50
	[DefaultValue("")]
	[ProtoMember(10)]
	public string server_url; // 0x58
	[ProtoMember(12)]
	public uint emulator_score; // 0x60
	[ProtoMember(13)]
	public BlacklistInfoRes blacklist; // 0x68
	[ProtoMember(15)]
	public LoginQueueInfo queue_info; // 0x70
	[ProtoMember(16)]
	[DefaultValue("")]
	public string tp_url; // 0x78
	[ProtoMember(17)]
	public uint app_server_id; // 0x80
	[DefaultValue("")]
	[ProtoMember(19)]
	public string ip_city; // 0x88
	[ProtoMember(20)]
	[DefaultValue("")]
	public string ip_subdivision; // 0x90
	[ProtoMember(21)]
	public uint kts; // 0x98
	[ProtoMember(22)]
	public byte[] ak; // 0xA0
	[ProtoMember(23)]
	public byte[] aiv; // 0xA8
	[DefaultValue("")]
	[ProtoMember(24)]
	public string ffanti_url; // 0xB0
	[ProtoMember(25)]
	public FFAntiConfigDesc ff_anti_config_desc; // 0xB8
	[ProtoMember(26)]
	public bool connection_seed_enabled; // 0xC0
	[ProtoMember(27)]
	[DefaultValue("")]
	public string connection_seed; // 0xC8

	// Methods

	// RVA: 0x3BB3518 Offset: 0x3BB3518 VA: 0x3BB3518
	public void .ctor() { }

	// RVA: 0x3BB3680 Offset: 0x3BB3680 VA: 0x3BB3680 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
