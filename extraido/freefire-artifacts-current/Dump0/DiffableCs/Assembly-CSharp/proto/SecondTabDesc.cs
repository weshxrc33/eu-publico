// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SecondTabDesc : IMessage // TypeDefIndex: 10879
{

	// Fields
	[ProtoMember(1)]
	public uint second_tab_id; // 0x10
	[ProtoMember(2)]
	public uint first_tab_id; // 0x14
	[ProtoMember(3)]
	public uint priority; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string icon; // 0x20
	[ProtoMember(5)]
	public int quantity_adjust; // 0x28
	[ProtoMember(6)]
	public bool is_hide; // 0x2C
	[ProtoMember(7)]
	public bool is_need_filter; // 0x2D

	// Methods

	// RVA: 0x40A93E4 Offset: 0x40A93E4 VA: 0x40A93E4
	public void .ctor() { }

	// RVA: 0x40A9448 Offset: 0x40A9448 VA: 0x40A9448 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
