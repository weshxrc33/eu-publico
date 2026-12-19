// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FirstTabDesc : IMessage // TypeDefIndex: 10878
{

	// Fields
	[ProtoMember(1)]
	public uint first_tab_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string first_tab_name; // 0x18
	[ProtoMember(3)]
	public uint priority; // 0x20
	[ProtoMember(4)]
	public bool is_hide; // 0x24

	// Methods

	// RVA: 0x40A92B8 Offset: 0x40A92B8 VA: 0x40A92B8
	public void .ctor() { }

	// RVA: 0x40A931C Offset: 0x40A931C VA: 0x40A931C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
