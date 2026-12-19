// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PUint32KeyVal : IMessage // TypeDefIndex: 2363
{

	// Fields
	[ProtoMember(1)]
	public uint key; // 0x10
	[ProtoMember(2)]
	public uint val; // 0x14

	// Methods

	// RVA: 0x23135C8 Offset: 0x23135C8 VA: 0x23135C8
	public void .ctor() { }

	// RVA: 0x23135D0 Offset: 0x23135D0 VA: 0x23135D0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
