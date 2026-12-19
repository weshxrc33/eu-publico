// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PlatformRegisterReq // TypeDefIndex: 6668
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string nickname; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string access_token; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string open_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string region; // 0x28
	[ProtoMember(5)]
	public uint avatar_id; // 0x30
	[ProtoMember(6)]
	public uint platform_type; // 0x34
	[ProtoMember(7)]
	public uint platform_sdk_id; // 0x38
	[ProtoMember(8)]
	public EAccount.DownloadType source; // 0x3C
	[DefaultValue("")]
	[ProtoMember(10)]
	public string editor_register_key; // 0x40
	[ProtoMember(13)]
	public EAccount.NewbieChoice newbie_choice; // 0x48
	[ProtoMember(14)]
	public byte[] platform_register_info; // 0x50
	[DefaultValue("")]
	[ProtoMember(15)]
	public string language; // 0x58
	[ProtoMember(16)]
	public EAuth.ClientUsingVersion using_version; // 0x60
	[ProtoMember(17)]
	public bool is_newbie_choice; // 0x64
	[ProtoMember(18)]
	public byte[] register_signature; // 0x68
	[ProtoMember(19)]
	public long register_time; // 0x70
	[ProtoMember(20)]
	[DefaultValue("")]
	public string client_version; // 0x78
	[ProtoMember(21)]
	public uint plat_id; // 0x80
	[ProtoMember(22)]
	public byte[] gin_report_data; // 0x88

	// Methods

	// RVA: 0x3A856B8 Offset: 0x3A856B8 VA: 0x3A856B8
	public void .ctor() { }
}
