// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimeCDNDesc : IMessage // TypeDefIndex: 10734
{

	// Fields
	[ProtoMember(1)]
	public uint privilege_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string advertisement_url; // 0x20

	// Methods

	// RVA: 0x3FBF414 Offset: 0x3FBF414 VA: 0x3FBF414
	public void .ctor() { }

	// RVA: 0x3FBF488 Offset: 0x3FBF488 VA: 0x3FBF488 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
