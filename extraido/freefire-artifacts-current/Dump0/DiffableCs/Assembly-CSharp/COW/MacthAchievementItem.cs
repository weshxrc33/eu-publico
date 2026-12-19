// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class MacthAchievementItem // TypeDefIndex: 17940
{

	// Fields
	private MacthAchievementItem.ReplayMatchAchievementItemData mAchievementItemData; // 0x10
	private MacthAchievementItem.ReplayFeedbackItemData feedbackData; // 0x18
	private GameObject go; // 0x20
	private UIButton button; // 0x28
	private GameObject effect; // 0x30

	// Methods

	// RVA: 0x24F7B5C Offset: 0x24F7B5C VA: 0x24F7B5C
	public void .ctor(MacthAchievementItem.ReplayMatchAchievementItemData aData, GameObject sprite) { }

	// RVA: 0x24F7E8C Offset: 0x24F7E8C VA: 0x24F7E8C
	public void .ctor(MacthAchievementItem.ReplayFeedbackItemData data, GameObject sprite) { }

	// RVA: 0x24F811C Offset: 0x24F811C VA: 0x24F811C
	private void OnClickMedal() { }

	// RVA: 0x24F83D8 Offset: 0x24F83D8 VA: 0x24F83D8
	private void OnClick() { }

	// RVA: 0x24F8A68 Offset: 0x24F8A68 VA: 0x24F8A68
	public void Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ReplayFeedbackItemData // TypeDefIndex: 17938
{

	// Fields
	public IngameFeedbackData data; // 0x10
	public int count; // 0x18

	// Methods

	// RVA: 0x24F8CC4 Offset: 0x24F8CC4 VA: 0x24F8CC4
	public void .ctor(IngameFeedbackData feedData, int item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DefaultMember("Item")]
public class ReplayMatchAchievementItemData // TypeDefIndex: 17939
{

	// Fields
	public ReplayMatchAchievementData data; // 0x10
	public int count; // 0x18
	public List<string[]> args; // 0x20
	[CompilerGenerated]
	private int <args_count>k__BackingField; // 0x28

	// Properties
	public int args_count { get; set; }
	public string[] Item { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x24F8D0C Offset: 0x24F8D0C VA: 0x24F8D0C
	public int get_args_count() { }

	[CompilerGenerated]
	// RVA: 0x24F8D14 Offset: 0x24F8D14 VA: 0x24F8D14
	private void set_args_count(int value) { }

	// RVA: 0x24F8D1C Offset: 0x24F8D1C VA: 0x24F8D1C
	public void AddArgs(string[] parmas) { }

	// RVA: 0x24F8EAC Offset: 0x24F8EAC VA: 0x24F8EAC
	public string[] get_Item(int index) { }

	[IDTag(0)]
	// RVA: 0x24F8F84 Offset: 0x24F8F84 VA: 0x24F8F84
	internal static List<MacthAchievementItem.ReplayMatchAchievementItemData> GetReplayMatchAchievementItemDatas(List<ReplayAchievementData> achievementList, List<ReplayAchievementArgs> achievementArgsList) { }

	[IDTag(1)]
	// RVA: 0x24F9764 Offset: 0x24F9764 VA: 0x24F9764
	internal static List<MacthAchievementItem.ReplayMatchAchievementItemData> GetReplayMatchAchievementItemDatas(uint[] achievements, List<MatchEventAchievementArgs> args_list) { }

	// RVA: 0x24F9394 Offset: 0x24F9394 VA: 0x24F9394
	private static MacthAchievementItem.ReplayMatchAchievementItemData GetReplayMatchAchievementItemData(uint id, List<MacthAchievementItem.ReplayMatchAchievementItemData> list) { }

	[IDTag(1)]
	// RVA: 0x24F9AAC Offset: 0x24F9AAC VA: 0x24F9AAC
	private static string[] GetAchievementArgs(int index, List<MatchEventAchievementArgs> list) { }

	[IDTag(0)]
	// RVA: 0x24F9568 Offset: 0x24F9568 VA: 0x24F9568
	private static string[] GetAchievementArgs(uint serial, List<ReplayAchievementArgs> list) { }

	// RVA: 0x24F9D54 Offset: 0x24F9D54 VA: 0x24F9D54
	private static int MatchAchievementSort(MacthAchievementItem.ReplayMatchAchievementItemData left, MacthAchievementItem.ReplayMatchAchievementItemData right) { }

	// RVA: 0x24F858C Offset: 0x24F858C VA: 0x24F858C
	internal static string GetAchievementDesc(MacthAchievementItem.ReplayMatchAchievementItemData achievement_data) { }

	// RVA: 0x24F9560 Offset: 0x24F9560 VA: 0x24F9560
	public void .ctor() { }
}
