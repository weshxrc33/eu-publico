// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFriendBRAntiAddictionInfoReq // TypeDefIndex: 9958
{

	// Fields
	[ProtoMember(1)]
	public ulong friend_id; // 0x10
	[ProtoMember(2)]
	public bool is_platform_friend; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string access_token; // 0x20

	// Methods

	// RVA: 0x3DB6768 Offset: 0x3DB6768 VA: 0x3DB6768
	public void .ctor() { }
}
