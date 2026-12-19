// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ShowSF50BCareerEmoteNtf // TypeDefIndex: 1886
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint career_id; // 0x18
	[ProtoMember(3)]
	public uint career_level; // 0x1C
	[DefaultValue("")]
	[ProtoMember(4)]
	public string career_title; // 0x20

	// Methods

	// RVA: 0x22096C8 Offset: 0x22096C8 VA: 0x22096C8
	public void .ctor() { }
}
