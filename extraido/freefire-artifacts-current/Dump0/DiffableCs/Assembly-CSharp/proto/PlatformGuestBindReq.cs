// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PlatformGuestBindReq // TypeDefIndex: 6672
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string guest_open_id; // 0x20
	[ProtoMember(4)]
	public uint guest_platform_type; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string guest_access_token; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string access_token; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string open_id; // 0x40
	[ProtoMember(8)]
	public uint platform_type; // 0x48
	[ProtoMember(9)]
	public uint platform_sdk_id; // 0x4C
	[ProtoMember(10)]
	public ulong uid; // 0x50
	[DefaultValue("")]
	[ProtoMember(11)]
	public string lock_region; // 0x58
	[ProtoMember(12)]
	public uint client_type; // 0x60
	[DefaultValue("")]
	[ProtoMember(13)]
	public string nickname; // 0x68
	[DefaultValue("")]
	[ProtoMember(14)]
	public string ip_address; // 0x70

	// Methods

	// RVA: 0x3A858F8 Offset: 0x3A858F8 VA: 0x3A858F8
	public void .ctor() { }
}
