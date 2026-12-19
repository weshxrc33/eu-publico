// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetDigitaluniverseBInfoRes // TypeDefIndex: 9107
{

	// Fields
	[ProtoMember(1)]
	public uint charactergate_story_group_id; // 0x10
	[ProtoMember(2)]
	public uint charactergate_mission_progress; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] charactergate_claimed_award; // 0x18
	[ProtoMember(4)]
	public long time_attack_expire_at; // 0x20
	[ProtoMember(5)]
	public ELimitedEvent.DigitaluniverseBTimeAttackStatus time_attack_status; // 0x28
	[ProtoMember(6)]
	public uint eventgate_mission_progress; // 0x2C
	[ProtoMember(7, IsPacked = true)]
	public uint[] eventgate_claimed_award; // 0x30
	[ProtoMember(8)]
	public uint collectiongate_mission_progress; // 0x38
	[ProtoMember(9, IsPacked = true)]
	public uint[] collectiongate_claimed_award; // 0x40
	[ProtoMember(10)]
	public uint clothgate_mission_progress; // 0x48
	[ProtoMember(11, IsPacked = true)]
	public uint[] clothgate_claimed_award; // 0x50
	[ProtoMember(12)]
	public uint mapgate_mission_progress; // 0x58
	[ProtoMember(13, IsPacked = true)]
	public uint[] mapgate_claimed_award; // 0x60

	// Methods

	// RVA: 0x3CAC394 Offset: 0x3CAC394 VA: 0x3CAC394
	public void .ctor() { }
}
