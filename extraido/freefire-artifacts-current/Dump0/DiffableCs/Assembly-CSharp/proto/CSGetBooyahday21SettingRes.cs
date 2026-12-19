// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBooyahday21SettingRes // TypeDefIndex: 8833
{

	// Fields
	[ProtoMember(1)]
	public Booyahday21SettingDesc setting; // 0x10
	[ProtoMember(2)]
	public List<Booyahday21ProcessRewardDesc> process_reward_info; // 0x18
	[ProtoMember(3)]
	public List<BISIntroDesc> bis_intro_info; // 0x20
	[ProtoMember(4)]
	public List<BigEventProcessSettingDesc> bis_event_process; // 0x28

	// Methods

	// RVA: 0x3CA2618 Offset: 0x3CA2618 VA: 0x3CA2618
	public void .ctor() { }
}
