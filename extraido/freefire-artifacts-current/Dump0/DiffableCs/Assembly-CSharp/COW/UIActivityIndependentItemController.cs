// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityIndependentItemController : UIActivityOperationController // TypeDefIndex: 15353
{

	// Fields
	protected ClientActivityDesc m_Desc; // 0xE0
	protected UIActivityIndependentItemView m_View; // 0xE8
	protected UIModelActivity m_Model; // 0xF0
	protected List<UIStandardItemMiniController> m_ItemList; // 0xF8
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0x100
	protected UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0x104

	// Properties
	public bool ShowModel { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x19534B8 Offset: 0x19534B8 VA: 0x19534B8
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x19534C0 Offset: 0x19534C0 VA: 0x19534C0
	public bool get_ShowModel() { }

	// RVA: 0x19534C8 Offset: 0x19534C8 VA: 0x19534C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x195356C Offset: 0x195356C VA: 0x195356C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1953890 Offset: 0x1953890 VA: 0x1953890 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1953994 Offset: 0x1953994 VA: 0x1953994 Slot: 72
	public virtual void SetViewData(ClientActivityDesc desc) { }

	[IteratorStateMachine]
	// RVA: 0x1954344 Offset: 0x1954344 VA: 0x1954344
	private IEnumerator ResetPosition() { }

	// RVA: 0x1954418 Offset: 0x1954418 VA: 0x1954418 Slot: 73
	public virtual void RefreshItemState() { }

	// RVA: 0x1954990 Offset: 0x1954990 VA: 0x1954990 Slot: 74
	protected virtual void OnOperate() { }

	// RVA: 0x1954A90 Offset: 0x1954A90 VA: 0x1954A90
	public void .ctor() { }

	// RVA: 0x1954B1C Offset: 0x1954B1C VA: 0x1954B1C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1954B24 Offset: 0x1954B24 VA: 0x1954B24
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 15351
{

	// Fields
	public AwardDesc awardDesc; // 0x10

	// Methods

	// RVA: 0x195433C Offset: 0x195433C VA: 0x195433C
	public void .ctor() { }

	// RVA: 0x1954B2C Offset: 0x1954B2C VA: 0x1954B2C
	internal void <SetViewData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetPosition>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15352
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIActivityIndependentItemController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x19543EC Offset: 0x19543EC VA: 0x19543EC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1954C3C Offset: 0x1954C3C VA: 0x1954C3C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1954C40 Offset: 0x1954C40 VA: 0x1954C40 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1954CD0 Offset: 0x1954CD0 VA: 0x1954CD0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1954CD8 Offset: 0x1954CD8 VA: 0x1954CD8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1954D18 Offset: 0x1954D18 VA: 0x1954D18 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
