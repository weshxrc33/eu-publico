// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFlame25BSettingRes // TypeDefIndex: 9798
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public Flame25BSettingDesc settings; // 0x18
	[ProtoMember(3)]
	public List<Flame25BLevelDesc> levels; // 0x20
	[ProtoMember(4)]
	public List<Flame25BPoseDesc> poses; // 0x28
	[ProtoMember(5)]
	public List<Flame25BClanDesc> clans; // 0x30
	[ProtoMember(6)]
	public List<Flame25BPropDesc> props; // 0x38
	[ProtoMember(7)]
	public List<Flame25BBadgeDesc> badges; // 0x40
	[ProtoMember(8)]
	public List<Flame25BPlayerEventDesc> player_events; // 0x48
	[ProtoMember(9)]
	public List<Flame25BGlobalEventDesc> global_events; // 0x50

	// Methods

	// RVA: 0x3DB3620 Offset: 0x3DB3620 VA: 0x3DB3620
	public void .ctor() { }
}
