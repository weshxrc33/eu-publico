// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPlayerCallbackInfoRes // TypeDefIndex: 8159
{

	// Fields
	[ProtoMember(1)]
	public PlayerCallbackInfo self_callback_info; // 0x10
	[ProtoMember(2)]
	public List<ReturnerCallbackInfo> invited_returner_infos; // 0x18
	[ProtoMember(3)]
	public List<CallbackRequest> sent_requests; // 0x20
	[ProtoMember(4)]
	public List<CallbackRequest> received_requests; // 0x28
	[ProtoMember(5)]
	public uint callback_points; // 0x30
	[ProtoMember(6, IsPacked = true)]
	public uint[] claimed_process; // 0x38

	// Methods

	// RVA: 0x3BA8364 Offset: 0x3BA8364 VA: 0x3BA8364
	public void .ctor() { }
}
