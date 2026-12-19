// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewPlayerV3ExploreCampController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18100
{

	// Fields
	private const string TIP_TEXT = "T_49_MF_EXPLORE_QUESTION";
	private const string PROGRESS_TEXT = "T_49_MF_EXPLORE_UNLOCK";
	private const float TASK_ITEM_ANIM_INTERVAL = 0.1;
	private UINewPlayerV3ExploreCampView m_View; // 0xB0
	private UIModelNewPlayerV3 m_ModelNewPlayerV3; // 0xB8
	private bool m_HasFinishedInit; // 0xC0
	private Coroutine m_HandleTaskItemsCoroutine; // 0xC8
	private uint m_CurSectionID; // 0xD0
	private List<uint> m_SectionIDList; // 0xD8
	private List<UINewPlayerV3ExploreCampTaskTabController> m_TabList; // 0xE0
	private List<GameObject> m_BarFourList; // 0xE8
	private List<GameObject> m_BarFiveList; // 0xF0
	private UIStandardItemMiniController m_RewardItem; // 0xF8
	private List<Transform> m_TaskItemParentList; // 0x100
	private List<UINewPlayerV3ExploreCampTaskItemController> m_TaskItemControllerList; // 0x108

	// Methods

	// RVA: 0x2633AC8 Offset: 0x2633AC8 VA: 0x2633AC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2633B7C Offset: 0x2633B7C VA: 0x2633B7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26347A8 Offset: 0x26347A8 VA: 0x26347A8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x263480C Offset: 0x263480C VA: 0x263480C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2634870 Offset: 0x2634870 VA: 0x2634870 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x26348D4 Offset: 0x26348D4 VA: 0x26348D4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2634BA0 Offset: 0x2634BA0 VA: 0x2634BA0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x26349DC Offset: 0x26349DC VA: 0x26349DC
	public void InitView() { }

	// RVA: 0x2635094 Offset: 0x2635094 VA: 0x2635094
	public void SelectNewestUnlockSection() { }

	// RVA: 0x2634C2C Offset: 0x2634C2C VA: 0x2634C2C
	private void InitTab() { }

	// RVA: 0x2631CFC Offset: 0x2631CFC VA: 0x2631CFC
	public void RefreshTab() { }

	// RVA: 0x2635CEC Offset: 0x2635CEC VA: 0x2635CEC
	public void OnTabClick(int clickTabIndex) { }

	// RVA: 0x2636300 Offset: 0x2636300 VA: 0x2636300
	public void InitTaskItems() { }

	// RVA: 0x263695C Offset: 0x263695C VA: 0x263695C
	public void RefreshTaskItems() { }

	[IteratorStateMachine]
	// RVA: 0x2636238 Offset: 0x2636238 VA: 0x2636238
	public IEnumerator HandleTaskItemsOnTabSelect(bool needShowDisappearAnim = true) { }

	// RVA: 0x2636FA0 Offset: 0x2636FA0 VA: 0x2636FA0
	public float GetTaskItemDisappearAnimLength() { }

	// RVA: 0x2631E78 Offset: 0x2631E78 VA: 0x2631E78
	public void HandleTaskItemsOnUIReshow() { }

	[IteratorStateMachine]
	// RVA: 0x2637228 Offset: 0x2637228 VA: 0x2637228
	private IEnumerator PlayTaskItemAppearAnim() { }

	// RVA: 0x2631F18 Offset: 0x2631F18 VA: 0x2631F18
	public void RefreshReward() { }

	// RVA: 0x2634B30 Offset: 0x2634B30 VA: 0x2634B30
	public void OnUpdateInfo() { }

	// RVA: 0x2637304 Offset: 0x2637304 VA: 0x2637304
	public void ClaimReward() { }

	// RVA: 0x2637450 Offset: 0x2637450 VA: 0x2637450
	private void OnTipBtnClick() { }

	// RVA: 0x2637708 Offset: 0x2637708 VA: 0x2637708
	public void .ctor() { }

	// RVA: 0x2637790 Offset: 0x2637790 VA: 0x2637790
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2637798 Offset: 0x2637798 VA: 0x2637798
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x26377A0 Offset: 0x26377A0 VA: 0x26377A0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x26377A8 Offset: 0x26377A8 VA: 0x26377A8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HandleTaskItemsOnTabSelect>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18098
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public bool needShowDisappearAnim; // 0x20
	public UINewPlayerV3ExploreCampController <>4__this; // 0x28
	private List.Enumerator<UINewPlayerV3ExploreCampTaskItemController> <>7__wrap1; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2636F74 Offset: 0x2636F74 VA: 0x2636F74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26377B0 Offset: 0x26377B0 VA: 0x26377B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2637828 Offset: 0x2637828 VA: 0x2637828 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x2637FF0 Offset: 0x2637FF0 VA: 0x2637FF0
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x2638080 Offset: 0x2638080 VA: 0x2638080 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2638088 Offset: 0x2638088 VA: 0x2638088 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26380C8 Offset: 0x26380C8 VA: 0x26380C8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayTaskItemAppearAnim>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18099
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINewPlayerV3ExploreCampController <>4__this; // 0x20
	private List.Enumerator<UINewPlayerV3ExploreCampTaskItemController> <>7__wrap1; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x26372D8 Offset: 0x26372D8 VA: 0x26372D8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26380D0 Offset: 0x26380D0 VA: 0x26380D0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2638148 Offset: 0x2638148 VA: 0x2638148 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x26384F0 Offset: 0x26384F0 VA: 0x26384F0
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x2638580 Offset: 0x2638580 VA: 0x2638580 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2638588 Offset: 0x2638588 VA: 0x2638588 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x26385C8 Offset: 0x26385C8 VA: 0x26385C8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
