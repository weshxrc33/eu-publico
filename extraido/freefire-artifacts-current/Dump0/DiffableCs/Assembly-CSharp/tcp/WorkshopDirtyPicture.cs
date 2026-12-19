// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WorkshopDirtyPicture // TypeDefIndex: 2472
{

	// Fields
	[ProtoMember(1)]
	public uint map_cover_id; // 0x10
	[ProtoMember(2)]
	public List<string> ban_reasons; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] toxic_idx; // 0x20
	[ProtoMember(4)]
	public List<string> toxic_reasons; // 0x28

	// Methods

	// RVA: 0x23178E4 Offset: 0x23178E4 VA: 0x23178E4
	public void .ctor() { }
}
