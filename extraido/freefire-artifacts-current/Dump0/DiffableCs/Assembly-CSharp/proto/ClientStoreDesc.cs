// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClientStoreDesc : IMessage // TypeDefIndex: 8356
{

	// Fields
	[ProtoMember(1)]
	public bool revoke_iap_pending_switch; // 0x10
	[ProtoMember(2)]
	public uint revoke_iap_pending_cd; // 0x14

	// Methods

	// RVA: 0x3C959A0 Offset: 0x3C959A0 VA: 0x3C959A0
	public void .ctor() { }

	// RVA: 0x3C959A8 Offset: 0x3C959A8 VA: 0x3C959A8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
