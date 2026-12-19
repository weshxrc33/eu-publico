// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBPSendPremiumPassReq // TypeDefIndex: 8273
{

	// Fields
	[ProtoMember(1)]
	public ulong receive_account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint banner_id; // 0x20
	[ProtoMember(4)]
	public uint head_pic; // 0x24

	// Methods

	// RVA: 0x3BB0854 Offset: 0x3BB0854 VA: 0x3BB0854
	public void .ctor() { }
}
