// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AdminDebugRoomMatchmakingReq // TypeDefIndex: 9432
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ulong conn_id; // 0x18
	[ProtoMember(3)]
	public AdminDebugRoomMatchmakingInfo info; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string country_code; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string lock_region; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string noti_region; // 0x38

	// Methods

	// RVA: 0x3DABC6C Offset: 0x3DABC6C VA: 0x3DABC6C
	public void .ctor() { }
}
