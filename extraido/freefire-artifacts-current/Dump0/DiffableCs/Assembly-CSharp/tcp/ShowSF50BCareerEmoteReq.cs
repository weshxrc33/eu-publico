// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ShowSF50BCareerEmoteReq // TypeDefIndex: 1885
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public uint career_id; // 0x18
	[ProtoMember(3)]
	public uint career_level; // 0x1C
	[ProtoMember(4)]
	[DefaultValue("")]
	public string career_title; // 0x20

	// Methods

	// RVA: 0x2209664 Offset: 0x2209664 VA: 0x2209664
	public void .ctor() { }
}
