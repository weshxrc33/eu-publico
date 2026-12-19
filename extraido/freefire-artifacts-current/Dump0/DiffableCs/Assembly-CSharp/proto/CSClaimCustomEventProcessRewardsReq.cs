// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimCustomEventProcessRewardsReq // TypeDefIndex: 8554
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] process_ids; // 0x18

	// Methods

	// RVA: 0x3C9C308 Offset: 0x3C9C308 VA: 0x3C9C308
	public void .ctor() { }
}
