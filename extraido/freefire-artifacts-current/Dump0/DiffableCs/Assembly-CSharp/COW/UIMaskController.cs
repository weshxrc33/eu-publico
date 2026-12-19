// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIMaskController : UIBaseController // TypeDefIndex: 22709
{

	// Fields
	private UIMaskView m_View; // 0xB0
	private float m_CurAnimStepChangeDuration; // 0xB8
	private float m_FadeDuration; // 0xBC
	private float m_LightDuration; // 0xC0
	private float m_AnimStableDuration; // 0xC4
	private EMaskAnimType m_AnimType; // 0xC8
	private bool m_isAnimFinsihDisableMask; // 0xCC
	private float m_AnimChangeTimePass; // 0xD0
	private float m_AnimStableTimePass; // 0xD4
	private UIMaskController.EAnimStep m_AnimStep; // 0xD8
	private Color m_LerpBeginAnimColor; // 0xDC
	private Color m_LerpEndAnimColor; // 0xEC

	// Methods

	// RVA: 0x3C2071C Offset: 0x3C2071C VA: 0x3C2071C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C207C8 Offset: 0x3C207C8 VA: 0x3C207C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C20964 Offset: 0x3C20964 VA: 0x3C20964
	public void SetMask(bool enabled) { }

	// RVA: 0x3C209E4 Offset: 0x3C209E4 VA: 0x3C209E4
	public void SetMaskColor(Color color) { }

	// RVA: 0x3C20A94 Offset: 0x3C20A94 VA: 0x3C20A94
	public void BeginMaskAnim(EMaskAnimType maskAnimType, bool isAnimFinsihDisableMask, float fadeDuration, float lightDuration, float stableDuration = 0) { }

	// RVA: 0x3C20DD8 Offset: 0x3C20DD8 VA: 0x3C20DD8
	private bool IsTwiceChangeAnim() { }

	// RVA: 0x3C20E44 Offset: 0x3C20E44 VA: 0x3C20E44
	private bool IsCurFadeChange() { }

	// RVA: 0x3C20EF8 Offset: 0x3C20EF8 VA: 0x3C20EF8
	private bool IsCurLightChange() { }

	// RVA: 0x3C20BFC Offset: 0x3C20BFC VA: 0x3C20BFC
	private void InitCurChangeAnimStep() { }

	// RVA: 0x3C20FAC Offset: 0x3C20FAC VA: 0x3C20FAC
	private void Update() { }

	// RVA: 0x3C2100C Offset: 0x3C2100C VA: 0x3C2100C
	private void UpdateAnim() { }

	// RVA: 0x3C21170 Offset: 0x3C21170 VA: 0x3C21170
	private void UpdateChangeAnim() { }

	// RVA: 0x3C2127C Offset: 0x3C2127C VA: 0x3C2127C
	private void OnChangeAnimEnd() { }

	// RVA: 0x3C210A4 Offset: 0x3C210A4 VA: 0x3C210A4
	private void UpdateStableAnim() { }

	// RVA: 0x3C213E0 Offset: 0x3C213E0 VA: 0x3C213E0
	private void OnStableAnimEnd() { }

	// RVA: 0x3C21348 Offset: 0x3C21348 VA: 0x3C21348
	private void OnAnimFinished() { }

	// RVA: 0x3C21448 Offset: 0x3C21448 VA: 0x3C21448
	public void .ctor() { }

	// RVA: 0x3C214E0 Offset: 0x3C214E0 VA: 0x3C214E0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EAnimStep // TypeDefIndex: 22708
{

	// Fields
	public int value__; // 0x0
	public const UIMaskController.EAnimStep AnimStep_Finished = 0;
	public const UIMaskController.EAnimStep AnimStep_FirstChange = 1;
	public const UIMaskController.EAnimStep AnimStep_Stable = 2;
	public const UIMaskController.EAnimStep AnimStep_SecondChange = 3;
}
