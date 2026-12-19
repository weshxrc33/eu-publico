// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class ABFileInfo // TypeDefIndex: 6424
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string OpState; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string FullName; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string Hash; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string ZipHash; // 0x28
	[ProtoMember(5)]
	public long Size; // 0x30
	[ProtoMember(6)]
	public long ZipSize; // 0x38
	[ProtoMember(7)]
	public bool IsCompressed; // 0x40
	[DefaultValue("")]
	[ProtoMember(8)]
	public string FileType; // 0x48
	[ProtoMember(9)]
	public bool ASTC; // 0x50
	[ProtoMember(10)]
	public bool hasDependencies; // 0x51

	// Methods

	// RVA: 0x3983244 Offset: 0x3983244 VA: 0x3983244
	public void .ctor() { }
}
