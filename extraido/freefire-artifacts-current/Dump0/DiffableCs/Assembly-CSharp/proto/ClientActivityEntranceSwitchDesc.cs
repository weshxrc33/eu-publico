// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClientActivityEntranceSwitchDesc : IMessage // TypeDefIndex: 7926
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public long show_time; // 0x18
	[ProtoMember(3)]
	public long start_time_stamp; // 0x20
	[ProtoMember(4)]
	public long end_time_stamp; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string go_url; // 0x30
	[ProtoMember(6)]
	public uint go_pos; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string cdn_url; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string tip_cdn_url; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string start_time; // 0x50
	[DefaultValue("")]
	[ProtoMember(10)]
	public string end_time; // 0x58

	// Methods

	// RVA: 0x3BA05C4 Offset: 0x3BA05C4 VA: 0x3BA05C4
	public void .ctor() { }

	// RVA: 0x3BA0668 Offset: 0x3BA0668 VA: 0x3BA0668 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
