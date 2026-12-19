// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSConfirmDismissChummyReq // TypeDefIndex: 9043
{

	// Fields
	[ProtoMember(1)]
	public ulong applicant_id; // 0x10
	[ProtoMember(2)]
	public EChummy.MultiRelationType multi_relation_type; // 0x18
	[ProtoMember(3)]
	public EChummy.RequestType request_type; // 0x1C

	// Methods

	// RVA: 0x3CA9DA0 Offset: 0x3CA9DA0 VA: 0x3CA9DA0
	public void .ctor() { }
}
