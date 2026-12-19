// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ItemTCP : IMessage // TypeDefIndex: 1561
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint cnt; // 0x14
	[ProtoMember(3)]
	public uint expire_time; // 0x18

	// Methods

	// RVA: 0x21FFCB4 Offset: 0x21FFCB4 VA: 0x21FFCB4
	public void .ctor() { }

	// RVA: 0x21FFCBC Offset: 0x21FFCBC VA: 0x21FFCBC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
