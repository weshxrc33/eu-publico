// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopGiftCodeSheetBasicInfo // TypeDefIndex: 7117
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string sheet_name; // 0x10
	[ProtoMember(2)]
	public EWorkshop.GiftCodeType gift_code_type; // 0x18
	[ProtoMember(3)]
	public long create_time; // 0x20
	[ProtoMember(4)]
	public long start_time; // 0x28
	[ProtoMember(5)]
	public long expire_time; // 0x30
	[ProtoMember(6)]
	public uint max_use_times; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string sheet_id; // 0x40
	[ProtoMember(8)]
	public long last_clear_time; // 0x48

	// Methods

	// RVA: 0x3A8CF7C Offset: 0x3A8CF7C VA: 0x3A8CF7C
	public void .ctor() { }
}
