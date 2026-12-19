// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SwitchDesc : IMessage // TypeDefIndex: 10472
{

	// Fields
	[ProtoMember(1)]
	public ESwitch.SwitchFunc id; // 0x10
	[ProtoMember(2)]
	public bool is_open; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string content; // 0x18
	[ProtoMember(4)]
	public long open_start_time; // 0x20
	[ProtoMember(5)]
	public long open_end_time; // 0x28

	// Methods

	// RVA: 0x3EC6EF8 Offset: 0x3EC6EF8 VA: 0x3EC6EF8
	public void .ctor() { }

	// RVA: 0x3EC6F5C Offset: 0x3EC6F5C VA: 0x3EC6F5C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
