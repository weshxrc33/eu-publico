// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLotteryExtraRewardReq // TypeDefIndex: 8206
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint condition_num; // 0x14
	[ProtoMember(3)]
	public uint chest_sub_id; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] completion_condition_nums; // 0x20

	// Methods

	// RVA: 0x3BAAC08 Offset: 0x3BAAC08 VA: 0x3BAAC08
	public void .ctor() { }
}
