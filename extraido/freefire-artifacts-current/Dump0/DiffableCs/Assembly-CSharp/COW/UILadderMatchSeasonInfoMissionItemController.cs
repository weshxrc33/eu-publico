// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILadderMatchSeasonInfoMissionItemController : UIBaseController // TypeDefIndex: 17326
{

	// Fields
	private UILadderMatchSeasonInfoMissionItemView m_View; // 0xB0
	public int MissionIndex; // 0xB8
	private List<UIStandardItemMiniController> m_RewardItemCtrlList; // 0xC0

	// Methods

	// RVA: 0x21D65C0 Offset: 0x21D65C0 VA: 0x21D65C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x21D666C Offset: 0x21D666C VA: 0x21D666C Slot: 26
	protected override void OnUIInit() { }

	[IDTag(1)]
	// RVA: 0x21D6808 Offset: 0x21D6808 VA: 0x21D6808
	public void SetRewardData(RankingTaskInfo taskInfo) { }

	[IDTag(0)]
	// RVA: 0x21D75A4 Offset: 0x21D75A4 VA: 0x21D75A4
	public void SetRewardData(CSRankingTaskInfo taskInfo) { }

	// RVA: 0x21D712C Offset: 0x21D712C VA: 0x21D712C
	private void SetReward(List<BaseItemInfo> lst) { }

	// RVA: 0x21D7EF0 Offset: 0x21D7EF0 VA: 0x21D7EF0
	private void RefreshBRMissionInfo() { }

	// RVA: 0x21D8610 Offset: 0x21D8610 VA: 0x21D8610
	private void RefreshCSMissionInfo() { }

	// RVA: 0x21D8D30 Offset: 0x21D8D30 VA: 0x21D8D30
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x21D8DE8 Offset: 0x21D8DE8 VA: 0x21D8DE8
	private void <SetRewardData>b__5_0() { }

	[CompilerGenerated]
	// RVA: 0x21D8DEC Offset: 0x21D8DEC VA: 0x21D8DEC
	private void <SetRewardData>b__6_0() { }

	// RVA: 0x21D8DF0 Offset: 0x21D8DF0 VA: 0x21D8DF0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17325
{

	// Fields
	public static readonly UILadderMatchSeasonInfoMissionItemController.<>c <>9; // 0x0
	public static Predicate<uint> <>9__5_1; // 0x8
	public static Converter<uint, object> <>9__5_2; // 0x10
	public static Predicate<uint> <>9__6_1; // 0x18
	public static Converter<uint, object> <>9__6_2; // 0x20

	// Methods

	// RVA: 0x21D8DF8 Offset: 0x21D8DF8 VA: 0x21D8DF8
	private static void .cctor() { }

	// RVA: 0x21D8E5C Offset: 0x21D8E5C VA: 0x21D8E5C
	public void .ctor() { }

	// RVA: 0x21D8E64 Offset: 0x21D8E64 VA: 0x21D8E64
	internal bool <SetRewardData>b__5_1(uint i) { }

	// RVA: 0x21D8E70 Offset: 0x21D8E70 VA: 0x21D8E70
	internal object <SetRewardData>b__5_2(uint s) { }

	// RVA: 0x21D8ED4 Offset: 0x21D8ED4 VA: 0x21D8ED4
	internal bool <SetRewardData>b__6_1(uint i) { }

	// RVA: 0x21D8EE0 Offset: 0x21D8EE0 VA: 0x21D8EE0
	internal object <SetRewardData>b__6_2(uint s) { }
}
