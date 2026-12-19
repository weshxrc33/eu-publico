// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FullscreenABTestDesc : IMessage // TypeDefIndex: 10402
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint account_id; // 0x18
	[ProtoMember(3)]
	public uint anim_id; // 0x1C
	[ProtoMember(4)]
	public uint anim_type; // 0x20
	[ProtoMember(5)]
	public uint system_pos; // 0x24
	[ProtoMember(6)]
	public uint go_pos; // 0x28
	[ProtoMember(7)]
	[DefaultValue("")]
	public string fullscreen_resource_id_a; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string fullscreen_resource_id_b; // 0x38
	[ProtoMember(9)]
	[DefaultValue("")]
	public string skin_resource_list_a; // 0x40
	[ProtoMember(10)]
	[DefaultValue("")]
	public string skin_resource_list_b; // 0x48

	// Methods

	// RVA: 0x3EC1C10 Offset: 0x3EC1C10 VA: 0x3EC1C10
	public void .ctor() { }

	// RVA: 0x3EC1CB4 Offset: 0x3EC1CB4 VA: 0x3EC1CB4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
