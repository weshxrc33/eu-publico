// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventCDNDesc : IMessage // TypeDefIndex: 10506
{

	// Fields
	[ProtoMember(1)]
	public uint cdn_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string cdn_url; // 0x20

	// Methods

	// RVA: 0x3FB6EB8 Offset: 0x3FB6EB8 VA: 0x3FB6EB8
	public void .ctor() { }

	// RVA: 0x3FB6F2C Offset: 0x3FB6F2C VA: 0x3FB6F2C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
