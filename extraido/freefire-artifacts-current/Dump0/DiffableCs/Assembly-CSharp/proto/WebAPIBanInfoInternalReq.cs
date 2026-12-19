// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WebAPIBanInfoInternalReq // TypeDefIndex: 9076
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string env; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	public long expire_at; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string ban_reason; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string ban_message; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string operator_id; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string lock_region; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string noti_region; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string ban_type; // 0x50

	// Methods

	// RVA: 0x3CAB54C Offset: 0x3CAB54C VA: 0x3CAB54C
	public void .ctor() { }
}
