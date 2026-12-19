// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GroupPhotoTemplateConfigDesc : IMessage // TypeDefIndex: 10803
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string desc; // 0x18
	[ProtoMember(3)]
	public uint go_pos; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x28
	[ProtoMember(5)]
	public long show_time; // 0x30
	[ProtoMember(6)]
	public long stop_show_time; // 0x38

	// Methods

	// RVA: 0x3FC42A0 Offset: 0x3FC42A0 VA: 0x3FC42A0
	public void .ctor() { }

	// RVA: 0x3FC4314 Offset: 0x3FC4314 VA: 0x3FC4314 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
