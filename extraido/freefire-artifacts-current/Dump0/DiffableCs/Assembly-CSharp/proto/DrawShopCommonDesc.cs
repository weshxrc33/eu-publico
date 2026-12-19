// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawShopCommonDesc : IMessage // TypeDefIndex: 11073
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public uint open_priority_switch; // 0x14
	[ProtoMember(3)]
	public uint priority; // 0x18
	[ProtoMember(4)]
	public bool is_tab_vfx; // 0x1C
	[ProtoMember(5)]
	public uint independent_entrance_type; // 0x20

	// Methods

	// RVA: 0x40B1E88 Offset: 0x40B1E88 VA: 0x40B1E88
	public void .ctor() { }

	// RVA: 0x40B1E90 Offset: 0x40B1E90 VA: 0x40B1E90 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
