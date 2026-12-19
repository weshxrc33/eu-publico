// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewPlayerV3GrowPathController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18107
{

	// Fields
	private UIModelNewPlayerV3 m_ModelNewPlayer; // 0xB0
	private UINewPlayerV3GrowPathView m_View; // 0xB8
	private UIModelProfile m_ModelProfile; // 0xC0
	private Vector2 ITEM_SIZE; // 0xC8
	private Vector2 ITEM_SIZE_SINGLE_TAIL; // 0xD0
	private Vector2 ITEM_SIZE_DOUBLE_TAIL; // 0xD8
	private Vector2 ITEM_SIZE_HEAD; // 0xE0
	private int m_LastSelectIndex; // 0xE8
	private UINewPlayerV3GrowPathDetailAwardPopController m_GrowPathDetailAwardPopController; // 0xF0
	private Coroutine m_CoroutineRefreshView; // 0xF8
	private bool m_HasInitTable2Item; // 0x100

	// Methods

	// RVA: 0x263BAB4 Offset: 0x263BAB4 VA: 0x263BAB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x263BB60 Offset: 0x263BB60 VA: 0x263BB60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x263C070 Offset: 0x263C070 VA: 0x263C070 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x263C0D4 Offset: 0x263C0D4 VA: 0x263C0D4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x263C138 Offset: 0x263C138 VA: 0x263C138 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x263BDB8 Offset: 0x263BDB8 VA: 0x263BDB8
	private void InitTable2TemPlate() { }

	// RVA: 0x263C19C Offset: 0x263C19C VA: 0x263C19C
	private void InitTable2Item() { }

	// RVA: 0x263C714 Offset: 0x263C714 VA: 0x263C714
	public void RefreshView(bool needScrollToCurLevel = false) { }

	// RVA: 0x263C938 Offset: 0x263C938 VA: 0x263C938
	public void ShowPreview(AwardDesc awardItemInfo, EInventory.AwardType awardType, string previewCDNUrl) { }

	// RVA: 0x263CB2C Offset: 0x263CB2C VA: 0x263CB2C
	public int GetLastSelectIndex() { }

	[IteratorStateMachine]
	// RVA: 0x263C870 Offset: 0x263C870 VA: 0x263C870
	private IEnumerator RefreshViewInternal(bool needScrollToCurLevel) { }

	// RVA: 0x263CBB8 Offset: 0x263CBB8 VA: 0x263CBB8
	private void RefreshCurLevelText() { }

	// RVA: 0x263CD84 Offset: 0x263CD84 VA: 0x263CD84
	private void RefreshRewardItemList() { }

	// RVA: 0x263CF80 Offset: 0x263CF80 VA: 0x263CF80
	private void ScrollToCurLevel() { }

	// RVA: 0x263BFE8 Offset: 0x263BFE8 VA: 0x263BFE8
	private void TryRequestLevelRewardsDisplayDesc() { }

	// RVA: 0x263D110 Offset: 0x263D110 VA: 0x263D110
	public void OnItemClick(int index, bool force = false) { }

	// RVA: 0x263D32C Offset: 0x263D32C VA: 0x263D32C
	public void OnDetailAwardPopOpen(Vector3 startfrom, List<AwardDesc> awardDescs, uint level) { }

	// RVA: 0x263E0CC Offset: 0x263E0CC VA: 0x263E0CC
	public void OnDetailAwardPopCLose() { }

	// RVA: 0x263E144 Offset: 0x263E144 VA: 0x263E144 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x263E214 Offset: 0x263E214 VA: 0x263E214 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x263E2A0 Offset: 0x263E2A0 VA: 0x263E2A0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x263E33C Offset: 0x263E33C VA: 0x263E33C
	private UITable2.IUITable2Item <InitTable2TemPlate>b__16_0() { }

	[CompilerGenerated]
	// RVA: 0x263E45C Offset: 0x263E45C VA: 0x263E45C
	private UITable2.IUITable2Item <InitTable2TemPlate>b__16_1() { }

	[CompilerGenerated]
	// RVA: 0x263E57C Offset: 0x263E57C VA: 0x263E57C
	private UITable2.IUITable2Item <InitTable2TemPlate>b__16_2() { }

	[CompilerGenerated]
	// RVA: 0x263E69C Offset: 0x263E69C VA: 0x263E69C
	private UITable2.IUITable2Item <InitTable2TemPlate>b__16_3() { }

	[CompilerGenerated]
	// RVA: 0x263E7BC Offset: 0x263E7BC VA: 0x263E7BC
	private UITable2.IUITable2Item <InitTable2TemPlate>b__16_4() { }

	// RVA: 0x263E8DC Offset: 0x263E8DC VA: 0x263E8DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x263E8E4 Offset: 0x263E8E4 VA: 0x263E8E4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x263E8EC Offset: 0x263E8EC VA: 0x263E8EC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x263E8F4 Offset: 0x263E8F4 VA: 0x263E8F4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshViewInternal>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18106
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINewPlayerV3GrowPathController <>4__this; // 0x20
	public bool needScrollToCurLevel; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x263CB8C Offset: 0x263CB8C VA: 0x263CB8C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x263E8FC Offset: 0x263E8FC VA: 0x263E8FC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x263E900 Offset: 0x263E900 VA: 0x263E900 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x263E9C4 Offset: 0x263E9C4 VA: 0x263E9C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x263E9CC Offset: 0x263E9CC VA: 0x263E9CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x263EA0C Offset: 0x263EA0C VA: 0x263EA0C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
