// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal abstract class UIInventoryItemControllerBase : UIBaseController, IEventContext // TypeDefIndex: 24421
{

	// Fields
	protected UIItem m_Item; // 0xB0
	protected bool m_DragIn; // 0xB8
	protected UIEventListener m_eventListener; // 0xC0
	private Coroutine m_longPressCoroutine; // 0xC8
	protected int m_SelectCount; // 0xD0
	protected bool m_IsAmmo; // 0xD4
	protected List<int> m_LineList; // 0xD8

	// Methods

	// RVA: 0x4399EDC Offset: 0x4399EDC VA: 0x4399EDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x439A428 Offset: 0x439A428 VA: 0x439A428
	private void onDragStartItem(GameObject go) { }

	// RVA: 0x439A598 Offset: 0x439A598 VA: 0x439A598
	private void OnPressItem(GameObject go, bool state) { }

	// RVA: 0x439A50C Offset: 0x439A50C VA: 0x439A50C
	private void StopLongPressCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x439A6BC Offset: 0x439A6BC VA: 0x439A6BC
	private IEnumerator TryLongPress() { }

	// RVA: 0x439A798 Offset: 0x439A798 VA: 0x439A798
	private void OnClickItem(GameObject go) { }

	// RVA: 0x439A8A0 Offset: 0x439A8A0 VA: 0x439A8A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x439A9A4 Offset: 0x439A9A4 VA: 0x439A9A4
	public UIItem GetUIItem() { }

	// RVA: 0x439AA04 Offset: 0x439AA04 VA: 0x439AA04 Slot: 56
	public virtual LGDPEFPFOBK GetItem() { }

	// RVA: 0x439AA7C Offset: 0x439AA7C VA: 0x439AA7C Slot: 57
	public virtual int GetCount() { }

	// RVA: 0x439AAF4 Offset: 0x439AAF4 VA: 0x439AAF4
	public int GetCapacity() { }

	// RVA: 0x439AB84 Offset: 0x439AB84 VA: 0x439AB84
	public int GetSelectCapacity() { }

	// RVA: 0x439AC14 Offset: 0x439AC14 VA: 0x439AC14
	public uint GetUniqueNetID() { }

	// RVA: 0x439AC94 Offset: 0x439AC94 VA: 0x439AC94
	public bool IsEqualUniqueNetID(uint uniqueNetID) { }

	// RVA: 0x439AD30 Offset: 0x439AD30 VA: 0x439AD30 Slot: 58
	public virtual void OnDrapStart() { }

	// RVA: 0x439B058 Offset: 0x439B058 VA: 0x439B058
	public void ResetNoDrag() { }

	// RVA: 0x439B1D0 Offset: 0x439B1D0 VA: 0x439B1D0 Slot: 59
	public virtual bool OnDrapRelease(UIInventoryItemDragDropContainer container) { }

	// RVA: 0x439B484 Offset: 0x439B484 VA: 0x439B484 Slot: 60
	protected virtual bool HandleReleaseEvent(UIInventoryItemDragDropContainer container) { }

	// RVA: 0x439B4E8 Offset: 0x439B4E8 VA: 0x439B4E8 Slot: 61
	protected virtual void OnItemToggleChanged() { }

	//  Slot: 62
	public abstract UIToggle GetToggle();

	//  Slot: 63
	public abstract GameObject GetHighlightGO();

	//  Slot: 64
	public abstract void SetHighlightGoActive(bool paramActive);

	//  Slot: 65
	public abstract GameObject GetDragGO();

	//  Slot: 66
	public abstract GameObject GetNonDragGO();

	//  Slot: 67
	public abstract GameObject GetDragRedGo();

	// RVA: 0x439B8BC Offset: 0x439B8BC VA: 0x439B8BC
	public void SetSelectCount(int count) { }

	// RVA: 0x439B940 Offset: 0x439B940 VA: 0x439B940
	public int GetSelectCount() { }

	// RVA: 0x439B9A0 Offset: 0x439B9A0 VA: 0x439B9A0
	public void SetDeltaCount(int deltaCount) { }

	// RVA: 0x439BA78 Offset: 0x439BA78 VA: 0x439BA78
	private bool CheckDragInLockedNumArea(int deltaCount) { }

	// RVA: 0x439BC24 Offset: 0x439BC24 VA: 0x439BC24
	public bool IsInLockedNumArea() { }

	// RVA: 0x439BD44 Offset: 0x439BD44 VA: 0x439BD44 Slot: 68
	public virtual void ClearSelectCount() { }

	// RVA: 0x439BDA4 Offset: 0x439BDA4 VA: 0x439BDA4
	public void SetIsAmmo(bool value) { }

	// RVA: 0x439BE0C Offset: 0x439BE0C VA: 0x439BE0C
	public void ClearLineList() { }

	// RVA: 0x439BE9C Offset: 0x439BE9C VA: 0x439BE9C
	public void AddLine(int line) { }

	// RVA: 0x439BFFC Offset: 0x439BFFC VA: 0x439BFFC
	public List<int> GetLineList() { }

	// RVA: 0x439C05C Offset: 0x439C05C VA: 0x439C05C
	public int GetLineCount() { }

	// RVA: 0x439C0F4 Offset: 0x439C0F4 VA: 0x439C0F4
	protected void .ctor() { }

	// RVA: 0x439C17C Offset: 0x439C17C VA: 0x439C17C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x439C184 Offset: 0x439C184 VA: 0x439C184
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TryLongPress>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24420
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIInventoryItemControllerBase <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x439A76C Offset: 0x439A76C VA: 0x439A76C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x439C18C Offset: 0x439C18C VA: 0x439C18C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x439C190 Offset: 0x439C190 VA: 0x439C190 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x439C2E4 Offset: 0x439C2E4 VA: 0x439C2E4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x439C2EC Offset: 0x439C2EC VA: 0x439C2EC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x439C32C Offset: 0x439C32C VA: 0x439C32C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
