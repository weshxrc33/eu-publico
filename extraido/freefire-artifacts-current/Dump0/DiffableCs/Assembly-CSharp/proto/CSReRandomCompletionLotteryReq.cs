// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSReRandomCompletionLotteryReq // TypeDefIndex: 8226
{

	// Fields
	[ProtoMember(1)]
	public uint lottery_id; // 0x10
	[ProtoMember(2)]
	public uint lottery_sub_id; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] id_list; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string nick_name; // 0x20

	// Methods

	// RVA: 0x3BAD490 Offset: 0x3BAD490 VA: 0x3BAD490
	public void .ctor() { }
}
