// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RelayMartDiscountCodeInfo // TypeDefIndex: 7414
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string discount_code; // 0x10
	[ProtoMember(2)]
	public ulong owner_id; // 0x18
	[ProtoMember(3)]
	public ERelayMart.DiscountCodeStatus status; // 0x20
	[ProtoMember(4)]
	public ulong occupant_id; // 0x28
	[ProtoMember(5)]
	public bool is_shared; // 0x30
	[ProtoMember(6)]
	public bool is_rebate_claimed; // 0x31
	[ProtoMember(7)]
	public uint rebate_diamonds; // 0x34

	// Methods

	// RVA: 0x3A923BC Offset: 0x3A923BC VA: 0x3A923BC
	public void .ctor() { }
}
