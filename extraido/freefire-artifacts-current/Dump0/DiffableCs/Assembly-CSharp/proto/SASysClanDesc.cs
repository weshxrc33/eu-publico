// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SASysClanDesc // TypeDefIndex: 11145
{

	// Fields
	[ProtoMember(1)]
	public uint clan_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string icon_cdn; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string bg_cdn; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string clan_name; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string affix_name; // 0x30

	// Methods

	// RVA: 0x41B34B0 Offset: 0x41B34B0 VA: 0x41B34B0
	public void .ctor() { }
}
