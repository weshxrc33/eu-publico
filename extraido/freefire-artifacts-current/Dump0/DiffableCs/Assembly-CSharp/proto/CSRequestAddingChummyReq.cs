// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRequestAddingChummyReq // TypeDefIndex: 9039
{

	// Fields
	[ProtoMember(1)]
	public ulong target_id; // 0x10
	[ProtoMember(2)]
	public EChummy.MultiRelationType multi_relation_type; // 0x18
	[ProtoMember(3)]
	public EChummy.RequestType request_type; // 0x1C
	[ProtoMember(4)]
	public uint add_from; // 0x20

	// Methods

	// RVA: 0x3CA9D80 Offset: 0x3CA9D80 VA: 0x3CA9D80
	public void .ctor() { }
}
