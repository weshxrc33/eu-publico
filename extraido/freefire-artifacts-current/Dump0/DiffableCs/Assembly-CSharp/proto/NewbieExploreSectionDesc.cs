// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewbieExploreSectionDesc // TypeDefIndex: 10305
{

	// Fields
	[ProtoMember(1)]
	public uint section_id; // 0x10
	[ProtoMember(2)]
	public uint task_num; // 0x14
	[ProtoMember(3)]
	public AwardDesc reward; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string icon_res; // 0x20

	// Methods

	// RVA: 0x3DC17C0 Offset: 0x3DC17C0 VA: 0x3DC17C0
	public void .ctor() { }
}
