// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchTaskItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 22435
{

	// Fields
	private UIElitePassChallengeItemView m_View; // 0xB0
	private UICountDownController m_CDController; // 0xB8
	private JAOINJHFCPM m_CurMatchMode; // 0xC0
	private List<UIStandardItemMiniController> m_RewardItemCtrlList; // 0xC8
	public ERankingTask.State TaskState; // 0xD0
	private uint DelayCallID; // 0xD4

	// Methods

	// RVA: 0x3AC1348 Offset: 0x3AC1348 VA: 0x3AC1348
	public static ResourceID GetResourceID() { }

	// RVA: 0x3AC13F4 Offset: 0x3AC13F4 VA: 0x3AC13F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3AC16E8 Offset: 0x3AC16E8 VA: 0x3AC16E8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3AC17B0 Offset: 0x3AC17B0 VA: 0x3AC17B0
	private void SetViewData(int index, object data) { }

	// RVA: 0x3AC1A90 Offset: 0x3AC1A90 VA: 0x3AC1A90
	private void InitViewAllKindData(int index, object data) { }

	[IDTag(0)]
	// RVA: 0x3AC1C90 Offset: 0x3AC1C90 VA: 0x3AC1C90
	private void InitViewData(int index, RankingTaskInfo taskInfo) { }

	// RVA: 0x3AC3ABC Offset: 0x3AC3ABC VA: 0x3AC3ABC
	public UIWidget GetItemWidget() { }

	[IDTag(1)]
	// RVA: 0x3AC2700 Offset: 0x3AC2700 VA: 0x3AC2700
	private void InitViewData(int index, CSRankingTaskInfo taskInfo) { }

	// RVA: 0x3AC3170 Offset: 0x3AC3170 VA: 0x3AC3170
	private void SetCountDownView(ulong endTime) { }

	// RVA: 0x3AC34D4 Offset: 0x3AC34D4 VA: 0x3AC34D4
	private void SetReward(List<BaseItemInfo> lst) { }

	// RVA: 0x3AC3958 Offset: 0x3AC3958 VA: 0x3AC3958
	private void SetBtnView(ERankingTask.State state, ERankingTask.Type tasktype) { }

	// RVA: 0x3AC3B24 Offset: 0x3AC3B24 VA: 0x3AC3B24
	private void OnGoTaskClick() { }

	// RVA: 0x3AC3F04 Offset: 0x3AC3F04 VA: 0x3AC3F04 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3AC3F98 Offset: 0x3AC3F98 VA: 0x3AC3F98 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3AC4030 Offset: 0x3AC4030 VA: 0x3AC4030 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x3AC40AC Offset: 0x3AC40AC VA: 0x3AC40AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3AC416C Offset: 0x3AC416C VA: 0x3AC416C
	private void <SetCountDownView>b__14_0() { }

	// RVA: 0x3AC41EC Offset: 0x3AC41EC VA: 0x3AC41EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3AC41F4 Offset: 0x3AC41F4 VA: 0x3AC41F4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22433
{

	// Fields
	public static readonly UILadderMatchTaskItemController.<>c <>9; // 0x0
	public static Predicate<uint> <>9__11_0; // 0x8
	public static Converter<uint, object> <>9__11_1; // 0x10
	public static Predicate<uint> <>9__13_0; // 0x18
	public static Converter<uint, object> <>9__13_1; // 0x20

	// Methods

	// RVA: 0x3AC41FC Offset: 0x3AC41FC VA: 0x3AC41FC
	private static void .cctor() { }

	// RVA: 0x3AC4260 Offset: 0x3AC4260 VA: 0x3AC4260
	public void .ctor() { }

	// RVA: 0x3AC4268 Offset: 0x3AC4268 VA: 0x3AC4268
	internal bool <InitViewData>b__11_0(uint i) { }

	// RVA: 0x3AC4274 Offset: 0x3AC4274 VA: 0x3AC4274
	internal object <InitViewData>b__11_1(uint s) { }

	// RVA: 0x3AC42D8 Offset: 0x3AC42D8 VA: 0x3AC42D8
	internal bool <InitViewData>b__13_0(uint i) { }

	// RVA: 0x3AC42E4 Offset: 0x3AC42E4 VA: 0x3AC42E4
	internal object <InitViewData>b__13_1(uint s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 22434
{

	// Fields
	public UILadderMatchTaskItemController <>4__this; // 0x10
	public int index; // 0x18
	public object data; // 0x20

	// Methods

	// RVA: 0x3AC1A88 Offset: 0x3AC1A88 VA: 0x3AC1A88
	public void .ctor() { }

	// RVA: 0x3AC4348 Offset: 0x3AC4348 VA: 0x3AC4348
	internal void <SetViewData>b__0() { }
}
