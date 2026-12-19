// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSOpenTreasureBoxesRes // TypeDefIndex: 7868
{

	// Fields
	[ProtoMember(1)]
	public AwardData awards; // 0x10
	[ProtoMember(2)]
	public List<LeftBoxInfo> left_boxes_num; // 0x18
	[ProtoMember(3)]
	public List<ExchangedAward> exchangedAwards; // 0x20
	[ProtoMember(4)]
	public bool is_open_success; // 0x28

	// Methods

	// RVA: 0x3B9D178 Offset: 0x3B9D178 VA: 0x3B9D178
	public void .ctor() { }
}
