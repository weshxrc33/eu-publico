// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomTC_OpenPopupWndController : UIPopupWindowController, IBigEventTemplateIdentifier // TypeDefIndex: 14899
{

	// Fields
	private UIBigEvent_CustomTC_OpenPopupWndView m_View; // 0xF0
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0xF8
	private UIModelBigEvent_CustomTC m_UIModelCustomTC; // 0x100
	private uint m_OpenAnimationDelayCall; // 0x108
	private ResourceID m_TCStartOpenVFXResID; // 0x10C
	private GameObject m_TCStartOpenVFXGO; // 0x110
	private const string TCStartOpenVFXName = "UIFX_Jumpsuit23B_OpenPopupWnd_in";
	private ResourceID m_TCStartPrintVFXResID; // 0x118
	private GameObject m_TCStartPrintVFXGO; // 0x120
	private const string TCStartPrintVFXName = "UIFX_Jumpsuit23B_OpenPopupWnd_loop";
	private ResourceID m_TCStartSuccesVFXResID; // 0x128
	private GameObject m_TCStartSuccesVFXGO; // 0x130
	private const string TCStartSuccesVFXName = "UIFX_Jumpsuit23B_OpenPopupWnd_Sucess";
	private const string START_PRINT_ANIM = "UIFX_Jumpsuit23B_main_loop_ani";
	private const string STSRT_SUCCESS_ANIM = "UIFX_Jumpsuit23B_main_once_ani";
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x138

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1797088 Offset: 0x1797088 VA: 0x1797088
	public static ResourceID GetResourceID() { }

	// RVA: 0x179712C Offset: 0x179712C VA: 0x179712C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1797458 Offset: 0x1797458 VA: 0x1797458 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17977B8 Offset: 0x17977B8 VA: 0x17977B8 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x1797B54 Offset: 0x1797B54 VA: 0x1797B54
	private void StartOpenAnimation() { }

	// RVA: 0x1797D50 Offset: 0x1797D50 VA: 0x1797D50
	private void OnMaskClick(GameObject go, bool press) { }

	[IteratorStateMachine]
	// RVA: 0x1797E6C Offset: 0x1797E6C VA: 0x1797E6C
	private IEnumerator CloseOpenView() { }

	// RVA: 0x1797F40 Offset: 0x1797F40 VA: 0x1797F40
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x1798078 Offset: 0x1798078 VA: 0x1798078 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x17980D0 Offset: 0x17980D0 VA: 0x17980D0
	private void InitEffectVFX() { }

	// RVA: 0x17986C0 Offset: 0x17986C0 VA: 0x17986C0 Slot: 81
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1798718 Offset: 0x1798718 VA: 0x1798718 Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1798720 Offset: 0x1798720 VA: 0x1798720
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1797970 Offset: 0x1797970 VA: 0x1797970 Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x1798728 Offset: 0x1798728 VA: 0x1798728
	public void .ctor() { }

	// RVA: 0x17987A8 Offset: 0x17987A8 VA: 0x17987A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17987B0 Offset: 0x17987B0 VA: 0x17987B0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x17987B8 Offset: 0x17987B8 VA: 0x17987B8
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x17987C0 Offset: 0x17987C0 VA: 0x17987C0
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CloseOpenView>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14898
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigEvent_CustomTC_OpenPopupWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1797F14 Offset: 0x1797F14 VA: 0x1797F14
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17987C8 Offset: 0x17987C8 VA: 0x17987C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17987CC Offset: 0x17987CC VA: 0x17987CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x179889C Offset: 0x179889C VA: 0x179889C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17988A4 Offset: 0x17988A4 VA: 0x17988A4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17988E4 Offset: 0x17988E4 VA: 0x17988E4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
