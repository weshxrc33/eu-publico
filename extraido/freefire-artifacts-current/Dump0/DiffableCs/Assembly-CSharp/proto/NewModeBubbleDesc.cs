// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewModeBubbleDesc : IMessage // TypeDefIndex: 10856
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string bubble_key; // 0x18

	// Methods

	// RVA: 0x40A8254 Offset: 0x40A8254 VA: 0x40A8254
	public void .ctor() { }

	// RVA: 0x40A82B8 Offset: 0x40A82B8 VA: 0x40A82B8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
