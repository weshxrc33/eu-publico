// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopSubscribeSlotInfo // TypeDefIndex: 7069
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	public EWorkshop.SlotState slot_state; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string workshop_code; // 0x18
	[ProtoMember(4)]
	public WorkshopBasicInfo workshop_basic_info; // 0x20
	[ProtoMember(5)]
	public long subscribe_at; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string original_workshop_code; // 0x30
	[ProtoMember(7)]
	public WorkshopLoadingInfo loading_info; // 0x38

	// Methods

	// RVA: 0x3A8B3D4 Offset: 0x3A8B3D4 VA: 0x3A8B3D4
	public void .ctor() { }
}
