// Dll : Assembly-CSharp.dll
// Namespace: 
public class UICutsceneBlackMask : MonoBehaviour // TypeDefIndex: 56
{

	// Fields
	public UISprite MaskSprite; // 0x20
	private float m_AnimChangeDuration; // 0x28
	private float m_AnimStableDuration; // 0x2C
	private EMaskAnimType m_AnimType; // 0x30
	private bool m_isAnimFinsihDisableMask; // 0x34
	private float m_AnimChangeTimePass; // 0x38
	private float m_AnimStableTimePass; // 0x3C
	private UICutsceneBlackMask.EAnimStep m_AnimStep; // 0x40
	private Color m_LerpBeginAnimColor; // 0x44
	private Color m_LerpEndAnimColor; // 0x54

	// Methods

	// RVA: 0x1542C7C Offset: 0x1542C7C VA: 0x1542C7C
	public void BeginMaskAnim(EMaskAnimType maskAnimType, bool isAnimFinsihDisableMask, float changeDuration, float stableDuration = 0) { }

	// RVA: 0x154435C Offset: 0x154435C VA: 0x154435C
	private bool IsTwiceChangeAnim() { }

	// RVA: 0x1544370 Offset: 0x1544370 VA: 0x1544370
	private bool IsCurFadeChange() { }

	// RVA: 0x15443CC Offset: 0x15443CC VA: 0x15443CC
	private bool IsCurLightChange() { }

	// RVA: 0x1544278 Offset: 0x1544278 VA: 0x1544278
	private void InitCurChangeAnimStep() { }

	// RVA: 0x1544428 Offset: 0x1544428 VA: 0x1544428
	private void Update() { }

	// RVA: 0x15444B0 Offset: 0x15444B0 VA: 0x15444B0
	private void UpdateAnim() { }

	// RVA: 0x1544594 Offset: 0x1544594 VA: 0x1544594
	private void UpdateChangeAnim() { }

	// RVA: 0x15446B8 Offset: 0x15446B8 VA: 0x15446B8
	private void OnChangeAnimEnd() { }

	// RVA: 0x1544538 Offset: 0x1544538 VA: 0x1544538
	private void UpdateStableAnim() { }

	// RVA: 0x1544794 Offset: 0x1544794 VA: 0x1544794
	private void OnStableAnimEnd() { }

	// RVA: 0x1544740 Offset: 0x1544740 VA: 0x1544740
	private void OnAnimFinished() { }

	// RVA: 0x15447A0 Offset: 0x15447A0 VA: 0x15447A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EAnimStep // TypeDefIndex: 55
{

	// Fields
	public int value__; // 0x0
	public const UICutsceneBlackMask.EAnimStep AnimStep_Finished = 0;
	public const UICutsceneBlackMask.EAnimStep AnimStep_FirstChange = 1;
	public const UICutsceneBlackMask.EAnimStep AnimStep_Stable = 2;
	public const UICutsceneBlackMask.EAnimStep AnimStep_SecondChange = 3;
}
