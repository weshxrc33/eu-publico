// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopLatestInfo // TypeDefIndex: 7071
{

	// Fields
	[ProtoMember(1)]
	public WorkshopBasicInfo workshop_basic_info; // 0x10
	[ProtoMember(2)]
	public EWorkshop.SlotState slot_state; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string workshop_code; // 0x20
	[ProtoMember(4)]
	public long play_at; // 0x28

	// Methods

	// RVA: 0x3A8B4BC Offset: 0x3A8B4BC VA: 0x3A8B4BC
	public void .ctor() { }
}
