// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopEditorChoiceInfo // TypeDefIndex: 7081
{

	// Fields
	[ProtoMember(1)]
	public uint order; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string picture; // 0x18
	[ProtoMember(3)]
	public WorkshopBasicInfo workshop_basic_info; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string workshop_code; // 0x28

	// Methods

	// RVA: 0x3A8B85C Offset: 0x3A8B85C VA: 0x3A8B85C
	public void .ctor() { }
}
