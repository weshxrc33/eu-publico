// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AwardDesc : IMessage // TypeDefIndex: 7280
{

	// Fields
	[ProtoMember(1)]
	public EInventory.AwardType award_type; // 0x10
	[ProtoMember(2)]
	public uint award_id; // 0x14
	[ProtoMember(3)]
	public uint award_num; // 0x18
	[ProtoMember(4)]
	public uint award_max_num; // 0x1C
	[ProtoMember(5)]
	public uint award_expire_time; // 0x20
	[ProtoMember(6)]
	public uint award_level; // 0x24

	// Methods

	// RVA: 0x3A8F50C Offset: 0x3A8F50C VA: 0x3A8F50C
	public void .ctor() { }

	// RVA: 0x3A8F514 Offset: 0x3A8F514 VA: 0x3A8F514 Slot: 4
	public void ParseFrom(ProtoReader reader) { }

	// RVA: 0x3A8F60C Offset: 0x3A8F60C VA: 0x3A8F60C
	public AwardDesc Clone() { }
}
