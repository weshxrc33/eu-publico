// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponPowerLeaderboardSettingsDesc : IMessage // TypeDefIndex: 10843
{

	// Fields
	[ProtoMember(1)]
	public long choose_area_time; // 0x10
	[ProtoMember(2)]
	public bool auto_choose_area; // 0x18

	// Methods

	// RVA: 0x40A70B8 Offset: 0x40A70B8 VA: 0x40A70B8
	public void .ctor() { }

	// RVA: 0x40A70C0 Offset: 0x40A70C0 VA: 0x40A70C0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
