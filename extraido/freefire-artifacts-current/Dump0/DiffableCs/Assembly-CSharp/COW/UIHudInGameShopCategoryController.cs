// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInGameShopCategoryController : UIBaseController // TypeDefIndex: 21517
{

	// Fields
	private UIHudInGameShopCategoryView m_View; // 0xB0
	private int m_Category; // 0xB8
	private Dictionary<int, UIHudInGameShopItemController> m_ItemControllers; // 0xC0

	// Properties
	public int Category { get; }

	// Methods

	// RVA: 0x3610DA4 Offset: 0x3610DA4 VA: 0x3610DA4
	public int get_Category() { }

	// RVA: 0x3610E04 Offset: 0x3610E04 VA: 0x3610E04
	public static ResourceID GetResourceID() { }

	// RVA: 0x3610EB0 Offset: 0x3610EB0 VA: 0x3610EB0 Slot: 20
	public override bool IsSuspended() { }

	// RVA: 0x3610FEC Offset: 0x3610FEC VA: 0x3610FEC Slot: 26
	protected override void OnUIInit() { }

	[IDTag(0)]
	// RVA: 0x361127C Offset: 0x361127C VA: 0x361127C
	public void SetUIData(uint category, List<HPNFKCFLLDJ> itemList) { }

	[IDTag(1)]
	[IteratorStateMachine]
	// RVA: 0x3611E68 Offset: 0x3611E68 VA: 0x3611E68
	public IEnumerator SetUIData(uint category, List<HPNFKCFLLDJ> itemList, int cntPerFrame) { }

	// RVA: 0x3611F8C Offset: 0x3611F8C VA: 0x3611F8C
	public void RefreshUIData(List<HPNFKCFLLDJ> itemList) { }

	// RVA: 0x36117BC Offset: 0x36117BC VA: 0x36117BC
	private void SetCategoryLabel(uint filter) { }

	// RVA: 0x36124CC Offset: 0x36124CC VA: 0x36124CC
	public void .ctor() { }

	// RVA: 0x3612584 Offset: 0x3612584 VA: 0x3612584
	public bool <>iFixBaseProxy_IsSuspended() { }

	// RVA: 0x361258C Offset: 0x361258C VA: 0x361258C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21515
{

	// Fields
	public static readonly UIHudInGameShopCategoryController.<>c <>9; // 0x0
	public static Comparison<Transform> <>9__8_0; // 0x8
	public static Comparison<Transform> <>9__9_0; // 0x10

	// Methods

	// RVA: 0x3612594 Offset: 0x3612594 VA: 0x3612594
	private static void .cctor() { }

	// RVA: 0x36125F8 Offset: 0x36125F8 VA: 0x36125F8
	public void .ctor() { }

	// RVA: 0x3612600 Offset: 0x3612600 VA: 0x3612600
	internal int <SetUIData>b__8_0(Transform item1, Transform item2) { }

	// RVA: 0x361287C Offset: 0x361287C VA: 0x361287C
	internal int <SetUIData>b__9_0(Transform item1, Transform item2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetUIData>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21516
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudInGameShopCategoryController <>4__this; // 0x20
	public uint category; // 0x28
	public List<HPNFKCFLLDJ> itemList; // 0x30
	public int cntPerFrame; // 0x38
	private int <i>5__2; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3611F60 Offset: 0x3611F60 VA: 0x3611F60
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3612A80 Offset: 0x3612A80 VA: 0x3612A80 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3612A84 Offset: 0x3612A84 VA: 0x3612A84 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3612FC0 Offset: 0x3612FC0 VA: 0x3612FC0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3612FC8 Offset: 0x3612FC8 VA: 0x3612FC8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3613008 Offset: 0x3613008 VA: 0x3613008 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
