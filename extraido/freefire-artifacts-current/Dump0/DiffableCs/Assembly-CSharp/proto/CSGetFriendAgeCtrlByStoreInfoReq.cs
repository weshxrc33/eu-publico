// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFriendAgeCtrlByStoreInfoReq // TypeDefIndex: 9961
{

	// Fields
	[ProtoMember(1)]
	public ulong friend_id; // 0x10
	[ProtoMember(2)]
	public bool is_platform_friend; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string access_token; // 0x20

	// Methods

	// RVA: 0x3DB67DC Offset: 0x3DB67DC VA: 0x3DB67DC
	public void .ctor() { }
}
