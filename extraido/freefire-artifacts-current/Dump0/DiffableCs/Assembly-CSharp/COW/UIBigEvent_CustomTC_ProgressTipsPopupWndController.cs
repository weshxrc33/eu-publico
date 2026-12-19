// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomTC_ProgressTipsPopupWndController : UIPopupWindowController, IBigEventTemplateIdentifier // TypeDefIndex: 14908
{

	// Fields
	private UIBigEvent_CustomTC_ProgressTipsPopupWndView m_View; // 0xF0
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0xF8
	private UIModelBigEvent_CustomTC m_UIModelCustomTC; // 0x100
	private UIRoot m_UIRoot; // 0x108
	private const float m_HeightSpace = 40;
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x110

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x179EF38 Offset: 0x179EF38 VA: 0x179EF38
	public static ResourceID GetResourceID() { }

	// RVA: 0x179EFDC Offset: 0x179EFDC VA: 0x179EFDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x179F2F0 Offset: 0x179F2F0 VA: 0x179F2F0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x179F34C Offset: 0x179F34C VA: 0x179F34C Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x179CE2C Offset: 0x179CE2C VA: 0x179CE2C
	public void SetViewData(Vector3 itempos, CustomTCPieceInfo pieceInfo) { }

	[IteratorStateMachine]
	// RVA: 0x179F3A4 Offset: 0x179F3A4 VA: 0x179F3A4
	private IEnumerator SetPosition(Vector3 itempos) { }

	// RVA: 0x179F4B0 Offset: 0x179F4B0 VA: 0x179F4B0 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x179F6B4 Offset: 0x179F6B4 VA: 0x179F6B4 Slot: 81
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x179F70C Offset: 0x179F70C VA: 0x179F70C Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x179F714 Offset: 0x179F714 VA: 0x179F714
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x179F5C8 Offset: 0x179F5C8 VA: 0x179F5C8 Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x179F71C Offset: 0x179F71C VA: 0x179F71C
	public void .ctor() { }

	// RVA: 0x179F724 Offset: 0x179F724 VA: 0x179F724
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x179F72C Offset: 0x179F72C VA: 0x179F72C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x179F734 Offset: 0x179F734 VA: 0x179F734
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x179F73C Offset: 0x179F73C VA: 0x179F73C
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14907
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigEvent_CustomTC_ProgressTipsPopupWndController <>4__this; // 0x20
	public Vector3 itempos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x179F484 Offset: 0x179F484 VA: 0x179F484
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x179F744 Offset: 0x179F744 VA: 0x179F744 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x179F748 Offset: 0x179F748 VA: 0x179F748 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x179F97C Offset: 0x179F97C VA: 0x179F97C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x179F984 Offset: 0x179F984 VA: 0x179F984 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x179F9C4 Offset: 0x179F9C4 VA: 0x179F9C4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
