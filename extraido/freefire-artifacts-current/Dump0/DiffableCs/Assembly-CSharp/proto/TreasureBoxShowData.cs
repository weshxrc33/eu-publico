// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TreasureBoxShowData : CSVBaseData, IMessage // TypeDefIndex: 6452
{

	// Fields
	public int Index; // 0x10
	[ProtoMember(1)]
	public uint award_id; // 0x14
	[ProtoMember(2)]
	public bool is_preview; // 0x18
	[ProtoMember(3)]
	public uint preview_avatar; // 0x1C
	[ProtoMember(4)]
	public bool is_big_reward; // 0x20
	[ProtoMember(5)]
	public uint award_num; // 0x24
	[ProtoMember(6)]
	public EInventory.AwardType award_type; // 0x28
	[ProtoMember(7)]
	[DefaultValue("")]
	public string icon; // 0x30
	[ProtoMember(8)]
	public uint reward_level; // 0x38
	[ProtoMember(9)]
	public bool compose_icon; // 0x3C
	[ProtoMember(10)]
	public uint award_time; // 0x40
	[ProtoMember(11)]
	public bool is_preview_probability; // 0x44

	// Methods

	// RVA: 0x3984ED8 Offset: 0x3984ED8 VA: 0x3984ED8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x3984EE4 Offset: 0x3984EE4 VA: 0x3984EE4
	public static TreasureBoxShowData DeserializeOptimizedData(byte[] data, int offset) { }

	// RVA: 0x398512C Offset: 0x398512C VA: 0x398512C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x39850A4 Offset: 0x39850A4 VA: 0x39850A4
	public void .ctor() { }

	// RVA: 0x3985288 Offset: 0x3985288 VA: 0x3985288 Slot: 14
	public void ParseFrom(ProtoReader reader) { }
}
