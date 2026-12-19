// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIVirtualBrandShowCaseObtainSetController : UIBaseController // TypeDefIndex: 24004
{

	// Fields
	private UIVirtualBrandShowCaseObtainSetView m_View; // 0xB0
	private BrandShowCaseTabType m_TabType; // 0xB8
	private GameObject m_GainAnim; // 0xC0
	private const string IN_ANIM = "UIVirtualBrandShowCaseObtainSet_In";
	private const string OUT_ANIM = "UIVirtualBrandShowCaseObtainSet_Out";
	private const string WIDE_IN_ANIM = "UIVirtualBrandShowCaseObtainSet_Wide_In";
	private const string WIDE_OUT_ANIM = "UIVirtualBrandShowCaseObtainSet_Wide_Out";
	private const string ANIM_PARAM = "IsIn";
	private const float OUT_ANIM_TIME = 0.5;
	private Coroutine m_AnimCor; // 0xC8

	// Methods

	// RVA: 0x4229594 Offset: 0x4229594 VA: 0x4229594
	public static ResourceID GetResourceID() { }

	// RVA: 0x4229640 Offset: 0x4229640 VA: 0x4229640 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4226248 Offset: 0x4226248 VA: 0x4226248
	public void SetViewData(uint brandId, uint setId) { }

	// RVA: 0x422993C Offset: 0x422993C VA: 0x422993C
	private void OnBtnSkipClick() { }

	[IteratorStateMachine]
	// RVA: 0x4229874 Offset: 0x4229874 VA: 0x4229874
	private IEnumerator PlayAnim(bool isIn) { }

	// RVA: 0x4229A04 Offset: 0x4229A04 VA: 0x4229A04
	public void .ctor() { }

	// RVA: 0x4229A8C Offset: 0x4229A8C VA: 0x4229A8C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAnim>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24003
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIVirtualBrandShowCaseObtainSetController <>4__this; // 0x20
	public bool isIn; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x42299D8 Offset: 0x42299D8 VA: 0x42299D8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4229A94 Offset: 0x4229A94 VA: 0x4229A94 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4229A98 Offset: 0x4229A98 VA: 0x4229A98 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4229DB4 Offset: 0x4229DB4 VA: 0x4229DB4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4229DBC Offset: 0x4229DBC VA: 0x4229DBC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4229DFC Offset: 0x4229DFC VA: 0x4229DFC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
