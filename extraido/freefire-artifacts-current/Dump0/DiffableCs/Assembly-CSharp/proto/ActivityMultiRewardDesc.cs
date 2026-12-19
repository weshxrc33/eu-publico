// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityMultiRewardDesc // TypeDefIndex: 10264
{

	// Fields
	[ProtoMember(1)]
	public uint activity_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] cdt_value_range; // 0x18
	[ProtoMember(3)]
	public List<AwardDesc> awards; // 0x20

	// Methods

	// RVA: 0x3DBE8BC Offset: 0x3DBE8BC VA: 0x3DBE8BC
	public void .ctor() { }
}
