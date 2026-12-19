// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimPlayerCallbackRewardRes // TypeDefIndex: 8168
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint callback_id; // 0x18
	[ProtoMember(3)]
	public uint task_id; // 0x1C
	[ProtoMember(4)]
	public ExchangeChangeData exchange_awards; // 0x20

	// Methods

	// RVA: 0x3BA84A8 Offset: 0x3BA84A8 VA: 0x3BA84A8
	public void .ctor() { }
}
