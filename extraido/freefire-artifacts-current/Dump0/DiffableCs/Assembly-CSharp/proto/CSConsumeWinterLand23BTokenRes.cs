// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSConsumeWinterLand23BTokenRes // TypeDefIndex: 9372
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2)]
	public bool is_used_free; // 0x14
	[ProtoMember(3)]
	public uint left_must_drop_num; // 0x18
	[ProtoMember(4)]
	public ExchangeChangeData rewards; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public List<ELottery.RareType> rare_results; // 0x28

	// Methods

	// RVA: 0x3CB3530 Offset: 0x3CB3530 VA: 0x3CB3530
	public void .ctor() { }
}
