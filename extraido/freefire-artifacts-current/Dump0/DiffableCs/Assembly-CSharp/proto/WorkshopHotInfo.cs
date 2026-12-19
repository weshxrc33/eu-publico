// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopHotInfo // TypeDefIndex: 7070
{

	// Fields
	[ProtoMember(1)]
	public uint order; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string picture; // 0x18
	[ProtoMember(4)]
	public WorkshopBasicInfo workshop_basic_info; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string workshop_code; // 0x28
	[ProtoMember(6)]
	public uint recommend_mode; // 0x30
	[ProtoMember(7)]
	public uint icon_type; // 0x34

	// Methods

	// RVA: 0x3A8B448 Offset: 0x3A8B448 VA: 0x3A8B448
	public void .ctor() { }
}
