// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRankingMultiModeBonusDesc : IMessage // TypeDefIndex: 10874
{

	// Fields
	[ProtoMember(1)]
	public uint cs_rank; // 0x10
	[ProtoMember(2)]
	public uint auxiliary_mode_rank; // 0x14
	[ProtoMember(3)]
	public uint bonus_value; // 0x18

	// Methods

	// RVA: 0x40A8DE8 Offset: 0x40A8DE8 VA: 0x40A8DE8
	public void .ctor() { }

	// RVA: 0x40A8DF0 Offset: 0x40A8DF0 VA: 0x40A8DF0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
