// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopGiftCodeInfo // TypeDefIndex: 7120
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string gift_code; // 0x10
	[ProtoMember(2)]
	public EWorkshop.GiftCodeType gift_code_type; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string sheet_name; // 0x20
	[ProtoMember(4)]
	public long create_time; // 0x28
	[ProtoMember(5)]
	public long start_time; // 0x30
	[ProtoMember(6)]
	public long expire_time; // 0x38
	[ProtoMember(7)]
	public uint used_times; // 0x40
	[ProtoMember(8)]
	public uint remaining_times; // 0x44
	[ProtoMember(9)]
	public List<WorkshopGiftCodeUsedDetail> used_details; // 0x48

	// Methods

	// RVA: 0x3A8D084 Offset: 0x3A8D084 VA: 0x3A8D084
	public void .ctor() { }
}
