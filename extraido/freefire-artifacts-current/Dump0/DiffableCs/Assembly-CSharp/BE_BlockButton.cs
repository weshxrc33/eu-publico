// Dll : Assembly-CSharp.dll
// Namespace: 
public class BE_BlockButton : MonoBehaviour, I_BE_BlockButton // TypeDefIndex: 366
{

	// Fields
	private UIWidget m_Widget; // 0x20
	private UIButton m_Btn; // 0x28
	private BoxCollider m_Collider; // 0x30
	private Transform m_Transform; // 0x38
	private BlockData m_BlockData; // 0x40
	private BlockData m_ClonedBlockData; // 0x48
	private BE_DragDropManager m_DragDropMgr; // 0x50

	// Properties
	public UIWidget Widget { get; }
	public UIButton Btn { get; }
	public BoxCollider Collider { get; }
	public Transform Transform { get; }

	// Methods

	// RVA: 0x2AB0EE4 Offset: 0x2AB0EE4 VA: 0x2AB0EE4 Slot: 5
	public UIWidget get_Widget() { }

	// RVA: 0x2AB0EEC Offset: 0x2AB0EEC VA: 0x2AB0EEC Slot: 6
	public UIButton get_Btn() { }

	// RVA: 0x2AB0EF4 Offset: 0x2AB0EF4 VA: 0x2AB0EF4 Slot: 7
	public BoxCollider get_Collider() { }

	// RVA: 0x2AB0EFC Offset: 0x2AB0EFC VA: 0x2AB0EFC Slot: 4
	public Transform get_Transform() { }

	// RVA: 0x2AB0F04 Offset: 0x2AB0F04 VA: 0x2AB0F04
	private void Awake() { }

	// RVA: 0x2AB10E8 Offset: 0x2AB10E8 VA: 0x2AB10E8
	public void Init(BlockData data) { }

	// RVA: 0x2AB1120 Offset: 0x2AB1120 VA: 0x2AB1120
	public void Show() { }

	// RVA: 0x2AB1148 Offset: 0x2AB1148 VA: 0x2AB1148
	public void Hide() { }

	// RVA: 0x2AB1170 Offset: 0x2AB1170 VA: 0x2AB1170 Slot: 8
	public void UpdateDepth(int startDepth = 1) { }

	// RVA: 0x2AB1230 Offset: 0x2AB1230 VA: 0x2AB1230
	private void SetDataBlockToSlot(BE_BlockSectionHeader_Slot slot, BE_Base blockBase) { }

	// RVA: 0x2AB17C0 Offset: 0x2AB17C0 VA: 0x2AB17C0
	private void UpdateBlockItemVal(BE_BlockSectionHeader_Slot slot, ValueData vData, bool updateReturnType = true) { }

	// RVA: 0x2AB1CE0 Offset: 0x2AB1CE0 VA: 0x2AB1CE0
	private BE_Base CreateBlock() { }

	// RVA: 0x2AB1F8C Offset: 0x2AB1F8C VA: 0x2AB1F8C
	private void OnBtnClick() { }

	[IteratorStateMachine]
	// RVA: 0x2AB23FC Offset: 0x2AB23FC VA: 0x2AB23FC
	private IEnumerator WaitForSetDataBlockToSlot(BE_BlockSectionHeader_Slot slot, BE_Base blockBase) { }

	// RVA: 0x2AB21C0 Offset: 0x2AB21C0 VA: 0x2AB21C0
	private bool EnableCreateBlock(BlockData newData) { }

	// RVA: 0x2AB24D0 Offset: 0x2AB24D0 VA: 0x2AB24D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 363
{

	// Fields
	public static readonly BE_BlockButton.<>c <>9; // 0x0
	public static Predicate<ValueData> <>9__21_0; // 0x8

	// Methods

	// RVA: 0x2AB24D8 Offset: 0x2AB24D8 VA: 0x2AB24D8
	private static void .cctor() { }

	// RVA: 0x2AB253C Offset: 0x2AB253C VA: 0x2AB253C
	public void .ctor() { }

	// RVA: 0x2AB2544 Offset: 0x2AB2544 VA: 0x2AB2544
	internal bool <UpdateBlockItemVal>b__21_0(ValueData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 364
{

	// Fields
	public string typeInfoString; // 0x10

	// Methods

	// RVA: 0x2AB1CD8 Offset: 0x2AB1CD8 VA: 0x2AB1CD8
	public void .ctor() { }

	// RVA: 0x2AB25A8 Offset: 0x2AB25A8 VA: 0x2AB25A8
	internal bool <UpdateBlockItemVal>b__1(ECAVarTypeDefine e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForSetDataBlockToSlot>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 365
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BE_BlockButton <>4__this; // 0x20
	public BE_BlockSectionHeader_Slot slot; // 0x28
	public BE_Base blockBase; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2AB24A4 Offset: 0x2AB24A4 VA: 0x2AB24A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2AB25D4 Offset: 0x2AB25D4 VA: 0x2AB25D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2AB25D8 Offset: 0x2AB25D8 VA: 0x2AB25D8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2AB26BC Offset: 0x2AB26BC VA: 0x2AB26BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2AB26C4 Offset: 0x2AB26C4 VA: 0x2AB26C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2AB2704 Offset: 0x2AB2704 VA: 0x2AB2704 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
