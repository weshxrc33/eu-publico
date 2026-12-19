// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewKeyActionSettingController : UISettingContentBase // TypeDefIndex: 22830
{

	// Fields
	private UINewKeyActionSettingView m_View; // 0xC0
	private Dictionary<int, UINewKeyActionContentController> m_DictContentCtr; // 0xC8
	private Dictionary<string, KeyActionSettingData> m_KeyCodeMapping; // 0xD0
	private Dictionary<string, UINewKeyActionItemController> m_NewKeyActionItemCantRepeat; // 0xD8
	private List<KeyActionSettingData> m_TypeNoneKeyActionCantRepeat; // 0xE0
	private Dictionary<string, KeyCode> m_ChangedKeyActionMapCache; // 0xE8
	private UserKeyActionManager m_UserKeyActionInstance; // 0xF0
	private UINewKeyActionItemController m_CurItemCtr; // 0xF8
	private bool m_WaitingForKey; // 0x100

	// Methods

	// RVA: 0x3CBBF30 Offset: 0x3CBBF30 VA: 0x3CBBF30
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CBBFDC Offset: 0x3CBBFDC VA: 0x3CBBFDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CBCA00 Offset: 0x3CBCA00 VA: 0x3CBCA00 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3CBCAAC Offset: 0x3CBCAAC VA: 0x3CBCAAC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3CBCB10 Offset: 0x3CBCB10 VA: 0x3CBCB10 Slot: 36
	protected override void OnVisibilityChanged() { }

	[IteratorStateMachine]
	// RVA: 0x3CBCC94 Offset: 0x3CBCC94 VA: 0x3CBCC94
	private IEnumerator RefreshScroll() { }

	// RVA: 0x3CBC32C Offset: 0x3CBC32C VA: 0x3CBC32C
	private void GenerateKeyActionContent() { }

	// RVA: 0x3CBC5D8 Offset: 0x3CBC5D8 VA: 0x3CBC5D8
	private void GenerateKeyActionItem() { }

	// RVA: 0x3CBCDB8 Offset: 0x3CBCDB8 VA: 0x3CBCDB8
	private void OnItemClick(UINewKeyActionItemController ctrl) { }

	// RVA: 0x3CBCFB0 Offset: 0x3CBCFB0 VA: 0x3CBCFB0
	private void OnGUI() { }

	// RVA: 0x3CBD248 Offset: 0x3CBD248 VA: 0x3CBD248
	private bool ExistConflictKeyCode(KeyCode keyCode, string actionName, ref string conflictName) { }

	// RVA: 0x3CBCBA8 Offset: 0x3CBCBA8 VA: 0x3CBCBA8
	private void UncheckCurKeyItem() { }

	// RVA: 0x3CBD704 Offset: 0x3CBD704 VA: 0x3CBD704
	private void OnResetButtonClick() { }

	// RVA: 0x3CBD954 Offset: 0x3CBD954 VA: 0x3CBD954
	private void OnSaveButtonClick() { }

	// RVA: 0x3CBDBA4 Offset: 0x3CBDBA4 VA: 0x3CBDBA4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3CBDD78 Offset: 0x3CBDD78 VA: 0x3CBDD78
	private void <OnResetButtonClick>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x3CBE120 Offset: 0x3CBE120 VA: 0x3CBE120
	private void <OnSaveButtonClick>b__22_0() { }

	// RVA: 0x3CBE3A0 Offset: 0x3CBE3A0 VA: 0x3CBE3A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CBE3A8 Offset: 0x3CBE3A8 VA: 0x3CBE3A8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3CBE3B0 Offset: 0x3CBE3B0 VA: 0x3CBE3B0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3CBE3B8 Offset: 0x3CBE3B8 VA: 0x3CBE3B8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 22828
{

	// Fields
	public UINewKeyActionItemController itemCtr; // 0x10
	public UINewKeyActionSettingController <>4__this; // 0x18

	// Methods

	// RVA: 0x3CBCD70 Offset: 0x3CBCD70 VA: 0x3CBCD70
	public void .ctor() { }

	// RVA: 0x3CBE3C0 Offset: 0x3CBE3C0 VA: 0x3CBE3C0
	internal void <GenerateKeyActionItem>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshScroll>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22829
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UINewKeyActionSettingController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3CBCD44 Offset: 0x3CBCD44 VA: 0x3CBCD44
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3CBE3E0 Offset: 0x3CBE3E0 VA: 0x3CBE3E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3CBE3E4 Offset: 0x3CBE3E4 VA: 0x3CBE3E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3CBE5C8 Offset: 0x3CBE5C8 VA: 0x3CBE5C8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3CBE5D0 Offset: 0x3CBE5D0 VA: 0x3CBE5D0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3CBE610 Offset: 0x3CBE610 VA: 0x3CBE610 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
