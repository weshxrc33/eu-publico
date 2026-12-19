// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCompletionLotteryGainItemsReq // TypeDefIndex: 8227
{

	// Fields
	[ProtoMember(1)]
	public uint lottery_id; // 0x10
	[ProtoMember(2)]
	public uint lottery_sub_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] id_list; // 0x18

	// Methods

	// RVA: 0x3BAD4F4 Offset: 0x3BAD4F4 VA: 0x3BAD4F4
	public void .ctor() { }
}
