// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupNameOverwriteDesc : IMessage // TypeDefIndex: 10654
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint cup_id; // 0x14
	[ProtoMember(3)]
	public uint name_type; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string language; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string content; // 0x28

	// Methods

	// RVA: 0x3FBCA4C Offset: 0x3FBCA4C VA: 0x3FBCA4C
	public void .ctor() { }

	// RVA: 0x3FBCAC0 Offset: 0x3FBCAC0 VA: 0x3FBCAC0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
