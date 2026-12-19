// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUpdateWorkshopBasicInfoReq // TypeDefIndex: 8840
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	public EWorkshop.SlotType slot_type; // 0x14
	[ProtoMember(3)]
	public WorkshopBasicInfo basic_info; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string language; // 0x20

	// Methods

	// RVA: 0x3CA28C0 Offset: 0x3CA28C0 VA: 0x3CA28C0
	public void .ctor() { }
}
