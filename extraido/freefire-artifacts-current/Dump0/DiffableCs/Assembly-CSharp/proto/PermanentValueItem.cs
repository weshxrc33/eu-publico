// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PermanentValueItem : IMessage // TypeDefIndex: 6610
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint permanent_value; // 0x14

	// Methods

	// RVA: 0x3985CF4 Offset: 0x3985CF4 VA: 0x3985CF4
	public void .ctor() { }

	// RVA: 0x3985CFC Offset: 0x3985CFC VA: 0x3985CFC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
