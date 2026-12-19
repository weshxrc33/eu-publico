// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class IAPInfoItem // TypeDefIndex: 8344
{

	// Fields
	[ProtoMember(1)]
	public uint pool_id; // 0x10
	[ProtoMember(2)]
	public uint store_id; // 0x14
	[ProtoMember(3)]
	public uint create_time; // 0x18
	[ProtoMember(4)]
	public uint end_time; // 0x1C
	[ProtoMember(5)]
	public EStore.IapType iap_type; // 0x20
	[ProtoMember(6)]
	public EStore.RebateCardBillStatus status; // 0x24
	[DefaultValue("")]
	[ProtoMember(7)]
	public string title; // 0x28
	[ProtoMember(8)]
	public uint batch_number; // 0x30
	[ProtoMember(9)]
	public uint update_time; // 0x34

	// Methods

	// RVA: 0x3C95298 Offset: 0x3C95298 VA: 0x3C95298
	public void .ctor() { }
}
