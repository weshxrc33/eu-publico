// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudRouletteGrenadeController : UIBaseController // TypeDefIndex: 21962
{

	// Fields
	private static float MaxMoveDis; // 0x0
	private static float CancelRadius; // 0x4
	private static float CancelRadiusSquare; // 0x8
	private UIHudRouletteGrenadeView m_View; // 0xB0
	private List<UIHudGrenadeItem> m_SingleItemList; // 0xB8
	private List<UIHudGrenadeItem> m_DoubleItemList; // 0xC0
	protected int m_CustomGrenadeSlot; // 0xC8
	private List<UIHudGrenadeItem> m_CurrentItemList; // 0xD0
	private UIHudGrenadeItem m_SelectItem; // 0xD8
	private int m_SelectIndex; // 0xE0
	private float m_FixedRatio; // 0xE4

	// Methods

	// RVA: 0x389D528 Offset: 0x389D528 VA: 0x389D528
	public static ResourceID GetResourceID() { }

	// RVA: 0x389D5D4 Offset: 0x389D5D4 VA: 0x389D5D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x389D9EC Offset: 0x389D9EC VA: 0x389D9EC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x389E6E8 Offset: 0x389E6E8 VA: 0x389E6E8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x389E74C Offset: 0x389E74C VA: 0x389E74C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x389E7B0 Offset: 0x389E7B0 VA: 0x389E7B0
	private void OnRefreshCSShop() { }

	// RVA: 0x389E434 Offset: 0x389E434 VA: 0x389E434
	private void SwapSlotItems(int value) { }

	// RVA: 0x389E814 Offset: 0x389E814 VA: 0x389E814
	private void OnItemAccountChanged(uint itemID) { }

	// RVA: 0x389F06C Offset: 0x389F06C VA: 0x389F06C
	public void SetViewData(Vector3 curDirection, bool isShow, bool globalStop) { }

	// RVA: 0x389F65C Offset: 0x389F65C VA: 0x389F65C
	private void SetSelectItem(UIHudGrenadeItem item) { }

	[IteratorStateMachine]
	// RVA: 0x389F868 Offset: 0x389F868 VA: 0x389F868
	private IEnumerator DoShowHint(Vector3 targetPos) { }

	// RVA: 0x389F974 Offset: 0x389F974 VA: 0x389F974 Slot: 37
	protected override void SetControllerCursorEvent(Action OnShow, Action OnHideOrDestory) { }

	// RVA: 0x389FB6C Offset: 0x389FB6C VA: 0x389FB6C
	private void StartInfinityIceWall(GEvent data) { }

	// RVA: 0x389FBD4 Offset: 0x389FBD4 VA: 0x389FBD4
	private void ForceRefreshInfinityIcon() { }

	// RVA: 0x389EDFC Offset: 0x389EDFC VA: 0x389EDFC
	private ResourceID GetOverrideIconByItemID(uint itemID) { }

	// RVA: 0x389FDAC Offset: 0x389FDAC VA: 0x389FDAC
	public void .ctor() { }

	// RVA: 0x389FE44 Offset: 0x389FE44 VA: 0x389FE44
	private static void .cctor() { }

	// RVA: 0x389FEA4 Offset: 0x389FEA4 VA: 0x389FEA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x389FEAC Offset: 0x389FEAC VA: 0x389FEAC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x389FEB4 Offset: 0x389FEB4 VA: 0x389FEB4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x389FEBC Offset: 0x389FEBC VA: 0x389FEBC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21960
{

	// Fields
	public static readonly UIHudRouletteGrenadeController.<>c <>9; // 0x0
	public static Action <>9__22_0; // 0x8
	public static Action <>9__22_1; // 0x10

	// Methods

	// RVA: 0x389FEC4 Offset: 0x389FEC4 VA: 0x389FEC4
	private static void .cctor() { }

	// RVA: 0x389FF28 Offset: 0x389FF28 VA: 0x389FF28
	public void .ctor() { }

	// RVA: 0x389FF30 Offset: 0x389FF30 VA: 0x389FF30
	internal void <SetControllerCursorEvent>b__22_0() { }

	// RVA: 0x389FF88 Offset: 0x389FF88 VA: 0x389FF88
	internal void <SetControllerCursorEvent>b__22_1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DoShowHint>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21961
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudRouletteGrenadeController <>4__this; // 0x20
	public Vector3 targetPos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x389F948 Offset: 0x389F948 VA: 0x389F948
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x389FFE0 Offset: 0x389FFE0 VA: 0x389FFE0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x389FFE4 Offset: 0x389FFE4 VA: 0x389FFE4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x38A01CC Offset: 0x38A01CC VA: 0x38A01CC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x38A01D4 Offset: 0x38A01D4 VA: 0x38A01D4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x38A0214 Offset: 0x38A0214 VA: 0x38A0214 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
