// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UINIP26SYSStarItemController // TypeDefIndex: 15189
{

	// Fields
	private const float IDLE_FIRST_DELAY_MAX = 4;
	private const float IDLE_INTERVAL_MIN = 3;
	private const float IDLE_INTERVAL_MAX = 8;
	private const float IDLE_DEFER_MIN = 0.3;
	private const float IDLE_DEFER_MAX = 1.5;
	private const float IDLE_PLAY_TIMEOUT = 10;
	private const float IDLE_SPEED_MIN = 0.85;
	private const float IDLE_SPEED_MAX = 1.15;
	private UINIP26SYSStarItemView m_View; // 0x10
	private VFXCreateHelper m_IdleVFX; // 0x18
	private ParticleSystem[] m_IdleSystems; // 0x20
	private int m_NodeIndex; // 0x28
	private UINIP26SYSStarBoardSim.EStarKind m_Kind; // 0x2C
	private float m_HitEffectRemain; // 0x30
	private UINIP26SYSStarItemController.EIdleFxState m_IdleState; // 0x34
	private float m_IdleTimer; // 0x38
	private bool m_IdlePlayStarted; // 0x3C
	private bool m_Selected; // 0x3D

	// Properties
	public UINIP26SYSStarItemView View { get; }
	public int NodeIndex { get; }
	public UINIP26SYSStarBoardSim.EStarKind Kind { get; }
	public bool IsPlayingHit { get; }
	public bool IsIdleFxPlaying { get; }
	public bool IsIdleFxReady { get; }

	// Methods

	// RVA: 0x18C7640 Offset: 0x18C7640 VA: 0x18C7640
	public UINIP26SYSStarItemView get_View() { }

	// RVA: 0x18C7698 Offset: 0x18C7698 VA: 0x18C7698
	public int get_NodeIndex() { }

	// RVA: 0x18C76F0 Offset: 0x18C76F0 VA: 0x18C76F0
	public UINIP26SYSStarBoardSim.EStarKind get_Kind() { }

	// RVA: 0x18C7748 Offset: 0x18C7748 VA: 0x18C7748
	public bool get_IsPlayingHit() { }

	// RVA: 0x18C77A8 Offset: 0x18C77A8 VA: 0x18C77A8
	public bool get_IsIdleFxPlaying() { }

	// RVA: 0x18C78F8 Offset: 0x18C78F8 VA: 0x18C78F8
	public bool get_IsIdleFxReady() { }

	// RVA: 0x18C796C Offset: 0x18C796C VA: 0x18C796C
	public void Bind(UINIP26SYSStarItemView view) { }

	// RVA: 0x18C7C38 Offset: 0x18C7C38 VA: 0x18C7C38
	public void SetData(int nodeIndex, UINIP26SYSStarBoardSim.EStarKind kind) { }

	// RVA: 0x18C8040 Offset: 0x18C8040 VA: 0x18C8040
	public void GetCollisionCircle(out float x, out float y, out float radius) { }

	// RVA: 0x18C818C Offset: 0x18C818C VA: 0x18C818C
	public void PlayHit() { }

	// RVA: 0x18C7E78 Offset: 0x18C7E78 VA: 0x18C7E78
	public void SetSelected(bool selected) { }

	// RVA: 0x18C88DC Offset: 0x18C88DC VA: 0x18C88DC
	public void SetPosition(float x, float y) { }

	// RVA: 0x18C7EDC Offset: 0x18C7EDC VA: 0x18C7EDC
	public void ResetIdle() { }

	// RVA: 0x18C8D04 Offset: 0x18C8D04 VA: 0x18C8D04
	public void BeginIdleFx() { }

	// RVA: 0x18C9048 Offset: 0x18C9048 VA: 0x18C9048
	public void DeferIdleFx() { }

	// RVA: 0x18C911C Offset: 0x18C911C VA: 0x18C911C
	public void Tick(float dt) { }

	// RVA: 0x18C9430 Offset: 0x18C9430 VA: 0x18C9430
	public void Destroy() { }

	// RVA: 0x18C8794 Offset: 0x18C8794 VA: 0x18C8794
	private void RefreshScale() { }

	// RVA: 0x18C8B98 Offset: 0x18C8B98 VA: 0x18C8B98
	private void PlayIdlePresentation() { }

	// RVA: 0x18C8E54 Offset: 0x18C8E54 VA: 0x18C8E54
	private void EnterIdleWaiting(float delay) { }

	// RVA: 0x18C92EC Offset: 0x18C92EC VA: 0x18C92EC
	private void TickIdleFx(float dt) { }

	// RVA: 0x18C95B8 Offset: 0x18C95B8 VA: 0x18C95B8
	private void TryBindIdleSystems() { }

	// RVA: 0x18C8ECC Offset: 0x18C8ECC VA: 0x18C8ECC
	private void TryStartIdleSystems() { }

	// RVA: 0x18C9794 Offset: 0x18C9794 VA: 0x18C9794
	private bool IsIdleSystemsAlive() { }

	// RVA: 0x18C8344 Offset: 0x18C8344 VA: 0x18C8344
	private void ClearIdleSystems() { }

	// RVA: 0x18C781C Offset: 0x18C781C VA: 0x18C781C
	private bool IsViewVisible() { }

	// RVA: 0x18C8580 Offset: 0x18C8580 VA: 0x18C8580
	private void PlayClip(AnimationClip clip) { }

	// RVA: 0x18C89E4 Offset: 0x18C89E4 VA: 0x18C89E4
	private void StopPresentation() { }

	// RVA: 0x18C7B00 Offset: 0x18C7B00 VA: 0x18C7B00
	public static bool TryResolveKind(UINIP26SYSStarItemView view, out UINIP26SYSStarBoardSim.EStarKind kind) { }

	// RVA: 0x18C8478 Offset: 0x18C8478 VA: 0x18C8478
	private static void SetEffectActive(GameObject effect, bool active) { }

	// RVA: 0x18C98E4 Offset: 0x18C98E4 VA: 0x18C98E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EIdleFxState // TypeDefIndex: 15188
{

	// Fields
	public int value__; // 0x0
	public const UINIP26SYSStarItemController.EIdleFxState None = 0;
	public const UINIP26SYSStarItemController.EIdleFxState Waiting = 1;
	public const UINIP26SYSStarItemController.EIdleFxState Ready = 2;
	public const UINIP26SYSStarItemController.EIdleFxState Playing = 3;
}
