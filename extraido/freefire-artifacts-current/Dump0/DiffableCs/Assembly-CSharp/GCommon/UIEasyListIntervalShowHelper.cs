// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIEasyListIntervalShowHelper : MonoBehaviour // TypeDefIndex: 38618
{

	// Fields
	public float ShowRewardsInterval; // 0x20
	public float ScrollInterval; // 0x24
	private bool needScroll; // 0x28
	private int m_PlayedRealIndex; // 0x2C
	private float m_LastPlayTime; // 0x30
	private IntervalItem m_IntervalItemInfo; // 0x38
	private bool m_Suspend; // 0x40
	private bool m_ForceStopIntervalPlay; // 0x41
	private HashSet<int> m_HasPlayedIndex; // 0x48
	public Func<int, Action, bool> SuspendAction; // 0x50
	public Action PlayIntervalDone; // 0x58
	private bool m_NewShow; // 0x60
	[HideInInspector]
	public bool UseNewItem; // 0x61
	[HideInInspector]
	public bool ShowTween; // 0x62

	// Methods

	// RVA: 0x70E99D4 Offset: 0x70E99D4 VA: 0x70E99D4
	private void Update() { }

	// RVA: 0x70E9EE4 Offset: 0x70E9EE4 VA: 0x70E9EE4
	public void IntervalShowItem(IntervalItem intervalItem, IntervalItemStyle style = 0, bool newShow = false) { }

	// RVA: 0x70EA3EC Offset: 0x70EA3EC VA: 0x70EA3EC
	public bool GetCurIndexPlayedState(int index) { }

	// RVA: 0x70EA45C Offset: 0x70EA45C VA: 0x70EA45C
	public void MakePlayedIndexSet(int index) { }

	// RVA: 0x70EA4CC Offset: 0x70EA4CC VA: 0x70EA4CC
	public void SetIntervalExtraInfo(int index) { }

	// RVA: 0x70EA580 Offset: 0x70EA580 VA: 0x70EA580
	public void ForceStopIntervalPlay() { }

	// RVA: 0x70EA58C Offset: 0x70EA58C VA: 0x70EA58C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x70EA62C Offset: 0x70EA62C VA: 0x70EA62C
	private int <IntervalShowItem>b__15_0() { }

	[CompilerGenerated]
	// RVA: 0x70EA634 Offset: 0x70EA634 VA: 0x70EA634
	private int <IntervalShowItem>b__15_1() { }

	[CompilerGenerated]
	// RVA: 0x70EA63C Offset: 0x70EA63C VA: 0x70EA63C
	private void <SetIntervalExtraInfo>b__18_0() { }
}
