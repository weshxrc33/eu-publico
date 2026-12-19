// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AdminDebugMatchmakingReq // TypeDefIndex: 9427
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ulong conn_id; // 0x18
	[ProtoMember(3)]
	public AdminDebugMatchmakingInfo info; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string country_code; // 0x28
	[ProtoMember(5)]
	public uint plat_id; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string noti_region; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string client_version_code; // 0x40

	// Methods

	// RVA: 0x3DAB988 Offset: 0x3DAB988 VA: 0x3DAB988
	public void .ctor() { }
}
