// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMusicFestSettingRes // TypeDefIndex: 8813
{

	// Fields
	[ProtoMember(1)]
	public MusicFestSettingDesc setting; // 0x10
	[ProtoMember(2)]
	public List<MusicFestCardDesc> music_fest_card_desc_list; // 0x18
	[ProtoMember(3)]
	public List<MusicFestCardRewardDesc> music_fest_card_reward_desc_list; // 0x20
	[ProtoMember(4)]
	public List<MusicFestSignInDesc> sign_in_desc_list; // 0x28
	[ProtoMember(5)]
	public List<MusicFestPuzzleDesc> puzzle_desc_list; // 0x30
	[ProtoMember(6)]
	public List<MusicFestPuzzleProgressDesc> puzzle_progress_desc_list; // 0x38
	[ProtoMember(7)]
	public List<MusicFestGachaConditionDesc> gacha_condition_desc_list; // 0x40

	// Methods

	// RVA: 0x3CA2084 Offset: 0x3CA2084 VA: 0x3CA2084
	public void .ctor() { }
}
