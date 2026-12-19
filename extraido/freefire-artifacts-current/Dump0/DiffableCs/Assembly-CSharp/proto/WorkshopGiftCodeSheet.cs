// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopGiftCodeSheet // TypeDefIndex: 7116
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string sheet_name; // 0x10
	[ProtoMember(2)]
	public EWorkshop.GiftCodeType gift_code_type; // 0x18
	[ProtoMember(3)]
	public long start_time; // 0x20
	[ProtoMember(4)]
	public long expire_time; // 0x28
	[ProtoMember(5)]
	public uint max_use_times; // 0x30

	// Methods

	// RVA: 0x3A8CF18 Offset: 0x3A8CF18 VA: 0x3A8CF18
	public void .ctor() { }
}
