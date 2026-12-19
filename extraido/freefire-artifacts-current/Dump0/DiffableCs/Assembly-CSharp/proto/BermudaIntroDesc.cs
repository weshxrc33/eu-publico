// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BermudaIntroDesc // TypeDefIndex: 10564
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint position_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string cdn_link; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string title; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string desc; // 0x28
	[ProtoMember(6)]
	public bool if_show; // 0x30

	// Methods

	// RVA: 0x3FB9600 Offset: 0x3FB9600 VA: 0x3FB9600
	public void .ctor() { }
}
