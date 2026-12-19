// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WL26SYSSpineGo : UIModelWL26SYS.SpineGo // TypeDefIndex: 15574
{

	// Fields
	private Nullable<Vector3> m_WorldPosition; // 0x74
	private Vector3 m_From; // 0x84
	private Vector3 m_To; // 0x90
	private float m_Duration; // 0x9C
	private float m_Time; // 0xA0
	private bool m_IsMoving; // 0xA4
	private Nullable<EWL26SYSChessmanMovementDirection> m_MovingDirection; // 0xA8
	private GameObject m_StepGo; // 0xB0
	private UILabel m_StepLabel; // 0xB8
	private GameObject m_IdleUIFXGo; // 0xC0
	private GameObject m_MoveUIFXGo; // 0xC8
	private bool m_MovementEffectsEnabled; // 0xD0
	private IAnimatedAlpha[] m_AnimatedAlpha; // 0xD8
	private float m_AlphaFrom; // 0xE0
	private float m_AlphaTo; // 0xE4
	private float m_AlphaDelay; // 0xE8
	private float m_AlphaDuration; // 0xEC
	private float m_AlphaTime; // 0xF0
	private bool m_IsAlphaPlaying; // 0xF4

	// Methods

	// RVA: 0x1A086A8 Offset: 0x1A086A8 VA: 0x1A086A8
	public void .ctor() { }

	// RVA: 0x1A086B8 Offset: 0x1A086B8 VA: 0x1A086B8 Slot: 6
	protected override void OnOnEffectGoLoadedCompleteCallback(Object obj, Transform parent) { }

	// RVA: 0x1A08E70 Offset: 0x1A08E70 VA: 0x1A08E70
	public void SetRemainingSteps(uint remainingSteps) { }

	// RVA: 0x1A08D9C Offset: 0x1A08D9C VA: 0x1A08D9C
	public void HideRemainingSteps() { }

	// RVA: 0x1A08FDC Offset: 0x1A08FDC VA: 0x1A08FDC Slot: 8
	public override void Destroy() { }

	// RVA: 0x1A0913C Offset: 0x1A0913C VA: 0x1A0913C Slot: 9
	public virtual void SetPosition(Vector3 position) { }

	// RVA: 0x1A09294 Offset: 0x1A09294 VA: 0x1A09294 Slot: 10
	public virtual Vector3 GetPosition() { }

	// RVA: 0x1A093DC Offset: 0x1A093DC VA: 0x1A093DC Slot: 11
	public virtual void Update(float deltaTime) { }

	// RVA: 0x1A09748 Offset: 0x1A09748 VA: 0x1A09748
	public void SetAlpha(float from, float to, float duration, float delay = 0) { }

	// RVA: 0x1A08AA0 Offset: 0x1A08AA0 VA: 0x1A08AA0
	private void ApplyAlpha(float alpha) { }

	// RVA: 0x1A09520 Offset: 0x1A09520 VA: 0x1A09520
	private void UpdateAlpha(float deltaTime) { }

	// RVA: 0x1A09840 Offset: 0x1A09840 VA: 0x1A09840
	public void Moving(Vector3 to, float duration, float delay = 0) { }

	// RVA: 0x1A090D8 Offset: 0x1A090D8 VA: 0x1A090D8
	public void StopMoving() { }

	// RVA: 0x1A099AC Offset: 0x1A099AC VA: 0x1A099AC
	public void SetMovementEffectsEnabled(bool enabled) { }

	// RVA: 0x1A0961C Offset: 0x1A0961C VA: 0x1A0961C
	public void FinishMoving() { }

	// RVA: 0x1A08BEC Offset: 0x1A08BEC VA: 0x1A08BEC
	private void RefreshMovementEffects() { }

	// RVA: 0x1A09A28 Offset: 0x1A09A28 VA: 0x1A09A28
	protected static bool IsDirectionMirrored(EWL26SYSChessmanMovementDirection direction) { }

	// RVA: 0x1A09A84 Offset: 0x1A09A84 VA: 0x1A09A84 Slot: 12
	public virtual void SetDirection(EWL26SYSChessmanMovementDirection direction) { }

	// RVA: 0x1A09CD4 Offset: 0x1A09CD4 VA: 0x1A09CD4
	public void <>iFixBaseProxy_OnOnEffectGoLoadedCompleteCallback(Object P0, Transform P1) { }

	// RVA: 0x1A09CDC Offset: 0x1A09CDC VA: 0x1A09CDC
	public void <>iFixBaseProxy_Destroy() { }
}
