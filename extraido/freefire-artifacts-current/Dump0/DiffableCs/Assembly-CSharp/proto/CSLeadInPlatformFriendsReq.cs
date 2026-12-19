// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLeadInPlatformFriendsReq // TypeDefIndex: 8172
{

	// Fields
	[ProtoMember(1)]
	public AccountIDSlice platform_friends; // 0x10
	[ProtoMember(2)]
	public uint add_from; // 0x18
	[ProtoMember(3)]
	public uint platform_sdk_id; // 0x1C
	[DefaultValue("")]
	[ProtoMember(4)]
	public string token; // 0x20
	[ProtoMember(5)]
	public uint platform_type; // 0x28
	[ProtoMember(6)]
	public uint friend_tag; // 0x2C
	[ProtoMember(7)]
	public ulong match_id; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string workshop_code; // 0x38

	// Methods

	// RVA: 0x3BA8734 Offset: 0x3BA8734 VA: 0x3BA8734
	public void .ctor() { }
}
