// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClientMysteryShopSwitchDesc // TypeDefIndex: 8379
{

	// Fields
	[ProtoMember(1)]
	public uint pool_id; // 0x10
	[ProtoMember(2)]
	public uint unlock_amount; // 0x14
	[ProtoMember(3)]
	public uint switch_amount; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string shop_cdn; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string switch_cdn; // 0x28
	[ProtoMember(6)]
	public uint cost_gems; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string pool_center_cdn; // 0x38

	// Methods

	// RVA: 0x3C97628 Offset: 0x3C97628 VA: 0x3C97628
	public void .ctor() { }
}
