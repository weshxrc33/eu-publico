// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FourSymbolsChatDesc // TypeDefIndex: 10657
{

	// Fields
	[ProtoMember(1)]
	public uint four_symbols_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string text_key; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string go_pos_key; // 0x20
	[ProtoMember(4)]
	public uint go_pos_id; // 0x28
	[ProtoMember(5)]
	public uint sub_go_pos_id; // 0x2C
	[ProtoMember(6)]
	public uint weight; // 0x30

	// Methods

	// RVA: 0x3FBD134 Offset: 0x3FBD134 VA: 0x3FBD134
	public void .ctor() { }
}
