// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingMultiModeBonusDesc : IMessage // TypeDefIndex: 10875
{

	// Fields
	[ProtoMember(1)]
	public uint rank; // 0x10
	[ProtoMember(2)]
	public uint auxiliary_mode_rank; // 0x14
	[ProtoMember(3)]
	public float bonus_ratio; // 0x18

	// Methods

	// RVA: 0x40A8E8C Offset: 0x40A8E8C VA: 0x40A8E8C
	public void .ctor() { }

	// RVA: 0x40A8E94 Offset: 0x40A8E94 VA: 0x40A8E94 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
