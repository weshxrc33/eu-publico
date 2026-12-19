// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopDirtyPicture // TypeDefIndex: 7083
{

	// Fields
	[ProtoMember(1)]
	public uint map_cover_id; // 0x10
	[ProtoMember(2)]
	public List<string> ban_reasons; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string model_result; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] toxic_idx; // 0x28
	[ProtoMember(5)]
	public List<string> toxic_reasons; // 0x30

	// Methods

	// RVA: 0x3A8B944 Offset: 0x3A8B944 VA: 0x3A8B944
	public void .ctor() { }
}
