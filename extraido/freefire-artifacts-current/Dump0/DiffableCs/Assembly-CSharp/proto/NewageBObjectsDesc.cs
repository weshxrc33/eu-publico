// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewageBObjectsDesc // TypeDefIndex: 10821
{

	// Fields
	[ProtoMember(1)]
	public uint stage; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	public uint exchange_num; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> awards; // 0x20
	[ProtoMember(5)]
	public uint activity_id; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] skin_award_ids; // 0x30

	// Methods

	// RVA: 0x40A62E0 Offset: 0x40A62E0 VA: 0x40A62E0
	public void .ctor() { }
}
