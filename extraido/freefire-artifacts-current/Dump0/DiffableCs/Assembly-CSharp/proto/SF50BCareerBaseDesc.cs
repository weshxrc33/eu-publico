// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SF50BCareerBaseDesc // TypeDefIndex: 11002
{

	// Fields
	[ProtoMember(1)]
	public uint career_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string career_name; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string career_desc; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string career_icon; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string career_cdn_id; // 0x30

	// Methods

	// RVA: 0x40AF2C0 Offset: 0x40AF2C0 VA: 0x40AF2C0
	public void .ctor() { }
}
