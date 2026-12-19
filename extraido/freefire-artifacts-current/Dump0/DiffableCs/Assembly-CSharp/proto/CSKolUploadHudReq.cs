// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSKolUploadHudReq // TypeDefIndex: 9871
{

	// Fields
	[ProtoMember(1)]
	public byte[] hud_info; // 0x10
	[ProtoMember(2)]
	public uint hud_index; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string title; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string description; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] tags; // 0x30
	[ProtoMember(9)]
	public uint operate_type; // 0x38

	// Methods

	// RVA: 0x3DB4FE0 Offset: 0x3DB4FE0 VA: 0x3DB4FE0
	public void .ctor() { }
}
