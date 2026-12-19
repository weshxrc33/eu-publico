// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PhotoFilterSettingDesc : IMessage // TypeDefIndex: 10827
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string filter_name; // 0x18
	[ProtoMember(4)]
	public uint filter_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string filter_cdn; // 0x28
	[ProtoMember(6)]
	public uint type; // 0x30
	[ProtoMember(7)]
	public uint is_vertical_uifx; // 0x34
	[DefaultValue("")]
	[ProtoMember(8)]
	public string uifx_resource; // 0x38
	[ProtoMember(9)]
	public uint is_lobby_2d_uifx; // 0x40

	// Methods

	// RVA: 0x40A6720 Offset: 0x40A6720 VA: 0x40A6720
	public void .ctor() { }

	// RVA: 0x40A67A4 Offset: 0x40A67A4 VA: 0x40A67A4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
