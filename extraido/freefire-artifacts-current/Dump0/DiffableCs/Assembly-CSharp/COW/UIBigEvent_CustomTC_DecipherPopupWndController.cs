// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomTC_DecipherPopupWndController : UIPopupWindowController, IBigEventTemplateIdentifier // TypeDefIndex: 14890
{

	// Fields
	private UIBigEvent_CustomTC_DecipherPopupWndView m_View; // 0xF0
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xF8
	private UIModelBigEvent_CustomTC m_UIModelCustomTC; // 0x100
	private CustomTCPieceInfo m_PieceInfo; // 0x108
	private CustomTCPieceInfo.TCPieceState m_PieceState; // 0x110
	private bool m_IsDecoding; // 0x114
	private Coroutine m_ScrollProgressCoroutine; // 0x118
	private ResourceID m_DecipherVFXResID; // 0x120
	private GameObject m_DecipherVFXGO; // 0x128
	private ResourceID m_SuccessVFXResID; // 0x130
	private GameObject m_SuccessVFXGO; // 0x138
	private const string TC_IDLE_ANIM = "UIFX_Jumpsuit23B_DecipherPopupWnd_Stand";
	private const string TC_OPEN_ANIM = "UIFX_Jumpsuit23B_DecipherPopupWnd_Open";
	private const string TC_DECIPHER_ANIM = "UIFX_Jumpsuit23B_DecipherPopupWnd_Noise";
	private const string TC_PERFECT_ANIM = "UIFX_Jumpsuit23B_DecipherPopupWnd_Explode";
	private const string TC_VIEW_OPEN_ANIM = "UIFX_Jumpsuit23B_DecipherPopupWnd_UiOpen";
	private const string TC_VIEW_EXOLODE_ANIM = "UIFX_Jumpsuit23B_DecipherPopupWnd_UiExplode";
	private const string TC_VIEW_SUCCESS_ANIM = "UIFX_Jumpsuit23B_DecipherPopupWnd_UiSuccesslabel";
	private Animation m_VFX_Animation; // 0x140
	private uint m_OldProgress; // 0x148
	private uint m_TargetProgress; // 0x14C
	private uint m_Multiple; // 0x150
	private float m_AnimationTime; // 0x154
	private const float ScrollTime = 0.8;
	private float m_Open_Time; // 0x158
	private float m_Decipher_Time; // 0x15C
	private float m_Perfect_Time; // 0x160
	private float m_uiOpen_Time; // 0x164
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x168

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x178C16C Offset: 0x178C16C VA: 0x178C16C
	public static ResourceID GetResourceID() { }

	// RVA: 0x178C210 Offset: 0x178C210 VA: 0x178C210 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x178C57C Offset: 0x178C57C VA: 0x178C57C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x178C89C Offset: 0x178C89C VA: 0x178C89C
	public void SetPieceInfo(uint pieceId, uint oldProgress, uint targetProgress, uint multiple) { }

	// RVA: 0x178CB14 Offset: 0x178CB14 VA: 0x178CB14
	private void SetProgressInfo(uint oldProgress, uint targetProgress, uint multiple) { }

	[IDTag(1)]
	// RVA: 0x178D0C4 Offset: 0x178D0C4 VA: 0x178D0C4
	public void PlayProgressInfo(uint oldProgress, uint targetProgress, uint multiple) { }

	[IDTag(0)]
	// RVA: 0x178D16C Offset: 0x178D16C VA: 0x178D16C
	private void PlayProgressInfo() { }

	[IteratorStateMachine]
	// RVA: 0x178CD30 Offset: 0x178CD30 VA: 0x178CD30
	private IEnumerator WaitOpenAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x178D5E8 Offset: 0x178D5E8 VA: 0x178D5E8
	private IEnumerator ScrollProgress() { }

	// RVA: 0x178CDD8 Offset: 0x178CDD8 VA: 0x178CDD8
	private void RefreshViewBeforeAnim() { }

	// RVA: 0x178D6E8 Offset: 0x178D6E8 VA: 0x178D6E8
	private void RefreshViewEndAnim() { }

	// RVA: 0x178DD64 Offset: 0x178DD64 VA: 0x178DD64
	private void MakeItemPixelPerfect() { }

	// RVA: 0x178DE68 Offset: 0x178DE68 VA: 0x178DE68
	private void InitEffectVFX() { }

	// RVA: 0x178C698 Offset: 0x178C698 VA: 0x178C698
	private void DestoryEffectVFX() { }

	// RVA: 0x178E46C Offset: 0x178E46C VA: 0x178E46C
	private void OnClickDecipherBtn() { }

	// RVA: 0x178E4E4 Offset: 0x178E4E4 VA: 0x178E4E4 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x178E93C Offset: 0x178E93C VA: 0x178E93C
	private void OnCloseBtnClick() { }

	// RVA: 0x178E998 Offset: 0x178E998 VA: 0x178E998
	private void OnMaskCloseBtnClick() { }

	// RVA: 0x178EA18 Offset: 0x178EA18 VA: 0x178EA18 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x178CBF0 Offset: 0x178CBF0 VA: 0x178CBF0
	protected void PlayAnimationSafe(Animation animation, string clipName) { }

	// RVA: 0x178EA70 Offset: 0x178EA70 VA: 0x178EA70 Slot: 81
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x178EAC8 Offset: 0x178EAC8 VA: 0x178EAC8 Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x178EAD0 Offset: 0x178EAD0 VA: 0x178EAD0
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x178E5FC Offset: 0x178E5FC VA: 0x178E5FC Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x178EAD8 Offset: 0x178EAD8 VA: 0x178EAD8
	public void .ctor() { }

	// RVA: 0x178EB58 Offset: 0x178EB58 VA: 0x178EB58
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x178EB60 Offset: 0x178EB60 VA: 0x178EB60
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x178EB68 Offset: 0x178EB68 VA: 0x178EB68
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x178EB70 Offset: 0x178EB70 VA: 0x178EB70
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollProgress>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14888
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigEvent_CustomTC_DecipherPopupWndController <>4__this; // 0x20
	private int <FinalCount>5__2; // 0x28
	private float <deltaCount>5__3; // 0x2C
	private float <NowCount>5__4; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x178D6BC Offset: 0x178D6BC VA: 0x178D6BC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x178EB78 Offset: 0x178EB78 VA: 0x178EB78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x178EB7C Offset: 0x178EB7C VA: 0x178EB7C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x178EE68 Offset: 0x178EE68 VA: 0x178EE68 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x178EE70 Offset: 0x178EE70 VA: 0x178EE70 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x178EEB0 Offset: 0x178EEB0 VA: 0x178EEB0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitOpenAnimation>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14889
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigEvent_CustomTC_DecipherPopupWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x178D690 Offset: 0x178D690 VA: 0x178D690
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x178EEB8 Offset: 0x178EEB8 VA: 0x178EEB8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x178EEBC Offset: 0x178EEBC VA: 0x178EEBC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x178EFD0 Offset: 0x178EFD0 VA: 0x178EFD0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x178EFD8 Offset: 0x178EFD8 VA: 0x178EFD8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x178F018 Offset: 0x178F018 VA: 0x178F018 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
