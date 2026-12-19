// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWinterLand25BSettingRes // TypeDefIndex: 9765
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public List<BigEventProgressAwardDesc> mini_game_progress_awards; // 0x20
	[ProtoMember(4)]
	public WinterLand25BSettingDesc setting; // 0x28
	[ProtoMember(5)]
	public List<WinterLand25BMiniGameCandyDesc> mini_game_candies; // 0x30
	[ProtoMember(6)]
	public List<WinterLand25BDreamWordDesc> dream_words; // 0x38

	// Methods

	// RVA: 0x3DB2B28 Offset: 0x3DB2B28 VA: 0x3DB2B28
	public void .ctor() { }
}
