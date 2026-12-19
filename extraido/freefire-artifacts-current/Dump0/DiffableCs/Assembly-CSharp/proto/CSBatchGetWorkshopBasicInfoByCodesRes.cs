// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBatchGetWorkshopBasicInfoByCodesRes // TypeDefIndex: 9932
{

	// Fields
	[ProtoMember(1)]
	public List<CSBatchGetWorkshopBasicInfoByCodesRes.WorkshopBasicInfoWithState> infos; // 0x10

	// Methods

	// RVA: 0x3DB6134 Offset: 0x3DB6134 VA: 0x3DB6134
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class WorkshopBasicInfoWithState // TypeDefIndex: 9931
{

	// Fields
	[ProtoMember(1)]
	public EWorkshop.SlotState state; // 0x10
	[ProtoMember(2)]
	public WorkshopBasicInfo info; // 0x18

	// Methods

	// RVA: 0x3DB61C0 Offset: 0x3DB61C0 VA: 0x3DB61C0
	public void .ctor() { }
}
