// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HuntingGroundLikePVEInfo : IMessage // TypeDefIndex: 7221
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] unlocked_difficulties; // 0x18
	[ProtoMember(3)]
	public List<HuntingGroundLikePVERecords> records; // 0x20
	[ProtoMember(4)]
	public List<PVERewardHistory> reward_history; // 0x28

	// Methods

	// RVA: 0x3A8E308 Offset: 0x3A8E308 VA: 0x3A8E308
	public void .ctor() { }

	// RVA: 0x3A8E3E8 Offset: 0x3A8E3E8 VA: 0x3A8E3E8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
