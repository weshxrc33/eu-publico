// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopHistoryInfo // TypeDefIndex: 7072
{

	// Fields
	[ProtoMember(1)]
	public WorkshopBasicInfo workshop_basic_info; // 0x10
	[ProtoMember(2)]
	public EWorkshop.SlotState slot_state; // 0x18
	[ProtoMember(3)]
	public uint play_times; // 0x1C
	[DefaultValue("")]
	[ProtoMember(4)]
	public string workshop_code; // 0x20
	[ProtoMember(5)]
	public long latest_play_at; // 0x28

	// Methods

	// RVA: 0x3A8B520 Offset: 0x3A8B520 VA: 0x3A8B520
	public void .ctor() { }
}
