// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewbiePushDesc // TypeDefIndex: 10491
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] delivery_ids; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string title1; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string content1; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string title2; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string content2; // 0x38

	// Methods

	// RVA: 0x3FB56A4 Offset: 0x3FB56A4 VA: 0x3FB56A4
	public void .ctor() { }
}
