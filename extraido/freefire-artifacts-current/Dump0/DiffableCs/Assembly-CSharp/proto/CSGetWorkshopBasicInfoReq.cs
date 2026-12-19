// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopBasicInfoReq // TypeDefIndex: 8848
{

	// Fields
	[ProtoMember(1)]
	public EWorkshop.SlotType slot_type; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string access_token; // 0x20

	// Methods

	// RVA: 0x3CA2AEC Offset: 0x3CA2AEC VA: 0x3CA2AEC
	public void .ctor() { }
}
