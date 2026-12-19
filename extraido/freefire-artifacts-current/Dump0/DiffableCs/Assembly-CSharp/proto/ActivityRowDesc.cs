// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityRowDesc : IMessage // TypeDefIndex: 10271
{

	// Fields
	[ProtoMember(1)]
	public uint row_id; // 0x10
	[ProtoMember(2)]
	public uint go_pos; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x18

	// Methods

	// RVA: 0x3DBF9F8 Offset: 0x3DBF9F8 VA: 0x3DBF9F8
	public void .ctor() { }

	// RVA: 0x3DBFA5C Offset: 0x3DBFA5C VA: 0x3DBFA5C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
