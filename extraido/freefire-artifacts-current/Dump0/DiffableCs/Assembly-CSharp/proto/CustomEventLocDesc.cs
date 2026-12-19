// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventLocDesc : IMessage // TypeDefIndex: 10505
{

	// Fields
	[ProtoMember(1)]
	public uint loc_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string language; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string content; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string color; // 0x28

	// Methods

	// RVA: 0x3FB6D5C Offset: 0x3FB6D5C VA: 0x3FB6D5C
	public void .ctor() { }

	// RVA: 0x3FB6DE0 Offset: 0x3FB6DE0 VA: 0x3FB6DE0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
