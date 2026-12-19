// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopAccumulatedDataRes // TypeDefIndex: 8921
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	public List<WorkshopAccumulatedData> acc_data; // 0x18

	// Methods

	// RVA: 0x3CA5460 Offset: 0x3CA5460 VA: 0x3CA5460
	public void .ctor() { }
}
