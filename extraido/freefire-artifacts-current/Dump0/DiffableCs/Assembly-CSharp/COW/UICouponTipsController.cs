// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICouponTipsController : UIPopupWindowController // TypeDefIndex: 16459
{

	// Fields
	private UICouponTipsView m_View; // 0xF0
	private List<Item> m_ItemList; // 0xF8
	private List<GameObject> m_ItemContainers; // 0x100
	private const int m_MinContentWidth = 215;
	private const int m_Padding = 17;

	// Methods

	// RVA: 0x1DA95FC Offset: 0x1DA95FC VA: 0x1DA95FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1DA96A0 Offset: 0x1DA96A0 VA: 0x1DA96A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DA98C8 Offset: 0x1DA98C8 VA: 0x1DA98C8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1DA9924 Offset: 0x1DA9924 VA: 0x1DA9924 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1DA997C Offset: 0x1DA997C VA: 0x1DA997C Slot: 60
	public override int MinGroupDepth() { }

	[IDTag(0)]
	// RVA: 0x1DA99E0 Offset: 0x1DA99E0 VA: 0x1DA99E0
	public void SetData(string title, string tips, Vector3 itemPos, Item item1, Item item2) { }

	[IDTag(1)]
	// RVA: 0x1DA9F8C Offset: 0x1DA9F8C VA: 0x1DA9F8C
	public void SetData(string title, string tips, Vector3 itemPos, List<Item> list) { }

	// RVA: 0x1DA9D30 Offset: 0x1DA9D30 VA: 0x1DA9D30
	private void RefreshItem() { }

	[IteratorStateMachine]
	// RVA: 0x1DA9EAC Offset: 0x1DA9EAC VA: 0x1DA9EAC
	private IEnumerator SetPosition(Vector3 itemPos) { }

	// RVA: 0x1DAA38C Offset: 0x1DAA38C VA: 0x1DAA38C
	public void .ctor() { }

	// RVA: 0x1DAA46C Offset: 0x1DAA46C VA: 0x1DAA46C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DAA474 Offset: 0x1DAA474 VA: 0x1DAA474
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1DAA47C Offset: 0x1DAA47C VA: 0x1DAA47C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1DAA484 Offset: 0x1DAA484 VA: 0x1DAA484
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16458
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICouponTipsController <>4__this; // 0x20
	public Vector3 itemPos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1DAA360 Offset: 0x1DAA360 VA: 0x1DAA360
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1DAA48C Offset: 0x1DAA48C VA: 0x1DAA48C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1DAA490 Offset: 0x1DAA490 VA: 0x1DAA490 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1DAA5F4 Offset: 0x1DAA5F4 VA: 0x1DAA5F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1DAA5FC Offset: 0x1DAA5FC VA: 0x1DAA5FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1DAA63C Offset: 0x1DAA63C VA: 0x1DAA63C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
