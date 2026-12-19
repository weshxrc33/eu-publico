// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WorkshopReviewResult // TypeDefIndex: 2476
{

	// Fields
	[ProtoMember(1)]
	public WorkshopDirtyWords dirty_words; // 0x10
	[ProtoMember(2)]
	public WorkshopDirtyPictures dirty_pictures; // 0x18
	[ProtoMember(3)]
	public uint result; // 0x20
	[ProtoMember(4)]
	public WorkshopDirtyPictures dirty_screenshots; // 0x28

	// Methods

	// RVA: 0x2317BBC Offset: 0x2317BBC VA: 0x2317BBC
	public void .ctor() { }
}
