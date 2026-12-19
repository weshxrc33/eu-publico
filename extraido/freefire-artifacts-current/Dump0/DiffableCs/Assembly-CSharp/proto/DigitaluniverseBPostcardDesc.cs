// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DigitaluniverseBPostcardDesc // TypeDefIndex: 10591
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string description; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string postcard_resource; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string start_time; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string end_time; // 0x38

	// Methods

	// RVA: 0x3FB9FBC Offset: 0x3FB9FBC VA: 0x3FB9FBC
	public void .ctor() { }
}
