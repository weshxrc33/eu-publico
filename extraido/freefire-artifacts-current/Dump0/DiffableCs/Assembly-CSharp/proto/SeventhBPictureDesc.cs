// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeventhBPictureDesc // TypeDefIndex: 10899
{

	// Fields
	[ProtoMember(1)]
	public uint chapter_id; // 0x10
	[ProtoMember(2)]
	public uint choose_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string picture_info; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string picture_key; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string choose_key; // 0x28

	// Methods

	// RVA: 0x40AA824 Offset: 0x40AA824 VA: 0x40AA824
	public void .ctor() { }
}
