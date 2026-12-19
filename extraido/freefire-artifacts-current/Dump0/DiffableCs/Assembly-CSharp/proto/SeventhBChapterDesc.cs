// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeventhBChapterDesc // TypeDefIndex: 10898
{

	// Fields
	[ProtoMember(1)]
	public uint chapter_id; // 0x10
	[ProtoMember(2)]
	public uint sub_chapter_id; // 0x14
	[ProtoMember(3)]
	public uint progress; // 0x18
	[ProtoMember(4)]
	public uint share_activity_id; // 0x1C
	[ProtoMember(5)]
	public AwardDesc award; // 0x20
	[ProtoMember(6)]
	public bool unlock_discount; // 0x28

	// Methods

	// RVA: 0x40AA81C Offset: 0x40AA81C VA: 0x40AA81C
	public void .ctor() { }
}
