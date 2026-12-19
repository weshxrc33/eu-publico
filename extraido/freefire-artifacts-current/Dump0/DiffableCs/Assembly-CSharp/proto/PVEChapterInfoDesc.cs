// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PVEChapterInfoDesc // TypeDefIndex: 10831
{

	// Fields
	[ProtoMember(1)]
	public uint chapter_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] difficulties; // 0x18
	[ProtoMember(3)]
	public bool is_invisible; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string chapter_name; // 0x28

	// Methods

	// RVA: 0x40A6A50 Offset: 0x40A6A50 VA: 0x40A6A50
	public void .ctor() { }
}
