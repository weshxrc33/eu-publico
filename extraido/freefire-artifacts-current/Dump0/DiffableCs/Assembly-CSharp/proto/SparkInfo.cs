// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SparkInfo : IMessage // TypeDefIndex: 7420
{

	// Fields
	[ProtoMember(1)]
	public EFriend.SparkState state; // 0x10
	[ProtoMember(2)]
	public uint level; // 0x14
	[ProtoMember(3)]
	public ulong exp; // 0x18
	[ProtoMember(4)]
	public uint login_streak_days; // 0x20
	[ProtoMember(5)]
	public uint temper; // 0x24
	[ProtoMember(6, IsPacked = true)]
	public uint[] appearance_item_ids; // 0x28
	[ProtoMember(7)]
	public uint dormant_recover_progress; // 0x30
	[ProtoMember(8)]
	public uint extinguished_recover_progress; // 0x34
	[ProtoMember(9)]
	public uint appearance_stage; // 0x38
	[ProtoMember(10)]
	public List<SparkStageAppearance> stage_appearance_items; // 0x40
	[ProtoMember(11)]
	public uint color_id; // 0x48

	// Methods

	// RVA: 0x3A925F4 Offset: 0x3A925F4 VA: 0x3A925F4
	public void .ctor() { }

	// RVA: 0x3A92680 Offset: 0x3A92680 VA: 0x3A92680 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
