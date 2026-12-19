// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCustomCardGiveReq // TypeDefIndex: 9307
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public ulong target_account_id; // 0x18
	[ProtoMember(3)]
	public uint card_id; // 0x20
	[ProtoMember(4)]
	public uint serial; // 0x24

	// Methods

	// RVA: 0x3CB14F4 Offset: 0x3CB14F4 VA: 0x3CB14F4
	public void .ctor() { }
}
