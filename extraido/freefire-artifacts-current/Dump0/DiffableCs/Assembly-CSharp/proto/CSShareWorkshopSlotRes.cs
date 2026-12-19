// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSShareWorkshopSlotRes // TypeDefIndex: 8845
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string workshop_code; // 0x18
	[ProtoMember(4)]
	public long update_time; // 0x20
	[ProtoMember(5)]
	public uint reward_general_times; // 0x28
	[ProtoMember(6)]
	public uint remain_reward_count; // 0x2C

	// Methods

	// RVA: 0x3CA29B0 Offset: 0x3CA29B0 VA: 0x3CA29B0
	public void .ctor() { }
}
