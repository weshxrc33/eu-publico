// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class JerseyCaptureModule : MonoBehaviour // TypeDefIndex: 38725
{

	// Fields
	private const int CaptureTimeoutFrames = 60;
	private const int MaxRetryCount = 2;
	private const int PurgeIntervalFrames = 300;
	private const int RigLoadRetryFrames = 300;
	private const int RigLoadTimeoutFrames = 900;
	private const int InGame3PTextureSize = 64;
	private static readonly Vector3 s_RigPosition; // 0x0
	private static JerseyCaptureModule s_Instance; // 0x10
	private readonly List<JerseyCaptureHandle> m_Handles; // 0x20
	private readonly List<JerseyCaptureHandle> m_Queue; // 0x28
	private GameObject m_Rig; // 0x30
	private CaptureCustomToMaterial m_RigScript; // 0x38
	private bool m_RigLoading; // 0x40
	private uint m_RigLoadTicket; // 0x44
	private int m_RigLoadStartFrame; // 0x48
	private int m_NextRigLoadFrame; // 0x4C
	private bool m_Capturing; // 0x50
	private JerseyCaptureHandle m_CurrentHandle; // 0x58
	private JerseyCaptureInfo m_CurrentInfo; // 0x60
	private RenderTexture m_CurrentRt; // 0x68
	private int m_CurrentStartFrame; // 0x70
	private int m_LastPurgeFrame; // 0x74

	// Methods

	// RVA: 0x71243CC Offset: 0x71243CC VA: 0x71243CC
	public static void UpdateInfo(JerseyCaptureHandle handle, JerseyCaptureInfo info) { }

	// RVA: 0x71243FC Offset: 0x71243FC VA: 0x71243FC
	public static RenderTexture Acquire(JerseyCaptureHandle handle) { }

	// RVA: 0x7124A18 Offset: 0x7124A18 VA: 0x7124A18
	public static void Release(JerseyCaptureHandle handle) { }

	// RVA: 0x71244D0 Offset: 0x71244D0 VA: 0x71244D0
	private static JerseyCaptureModule GetOrCreateInstance() { }

	// RVA: 0x71246DC Offset: 0x71246DC VA: 0x71246DC
	private RenderTexture AcquireInternal(JerseyCaptureHandle handle) { }

	// RVA: 0x7124D18 Offset: 0x7124D18 VA: 0x7124D18
	private static bool IsInGame3P(JerseyCaptureInfo info) { }

	// RVA: 0x7124BB0 Offset: 0x7124BB0 VA: 0x7124BB0
	private void ReleaseInternal(JerseyCaptureHandle handle) { }

	// RVA: 0x7124F58 Offset: 0x7124F58 VA: 0x7124F58
	private void Enqueue(JerseyCaptureHandle handle) { }

	// RVA: 0x7124D48 Offset: 0x7124D48 VA: 0x7124D48
	private void DetachRt(JerseyCaptureHandle handle) { }

	// RVA: 0x7125140 Offset: 0x7125140 VA: 0x7125140
	private void Update() { }

	// RVA: 0x7125FE4 Offset: 0x7125FE4 VA: 0x7125FE4
	private JerseyCaptureHandle DequeueNext() { }

	// RVA: 0x7126188 Offset: 0x7126188 VA: 0x7126188
	private void StartCapture(JerseyCaptureHandle handle) { }

	// RVA: 0x71262F4 Offset: 0x71262F4 VA: 0x71262F4
	private void ResetCurrent() { }

	// RVA: 0x712633C Offset: 0x712633C VA: 0x712633C
	private void OnRigCaptureFinished(RenderTexture rt, bool rendered) { }

	// RVA: 0x7125290 Offset: 0x7125290 VA: 0x7125290
	private void OnCaptureFailed(int waitedFrames, bool timeout) { }

	// RVA: 0x71259B8 Offset: 0x71259B8 VA: 0x71259B8
	private void PurgeDeadHandles() { }

	// RVA: 0x7125B1C Offset: 0x7125B1C VA: 0x7125B1C
	private bool EnsureRig() { }

	// RVA: 0x71266BC Offset: 0x71266BC VA: 0x71266BC
	private void ResetRigLoad() { }

	// RVA: 0x7126960 Offset: 0x7126960 VA: 0x7126960
	private void OnRigLoaded(uint ticket, bool isSuccess, Object obj) { }

	// RVA: 0x71266C8 Offset: 0x71266C8 VA: 0x71266C8
	private void SetupRig(GameObject go) { }

	// RVA: 0x7126578 Offset: 0x7126578 VA: 0x7126578
	private void DestroyRig() { }

	// RVA: 0x7126B78 Offset: 0x7126B78 VA: 0x7126B78
	private void OnDestroy() { }

	// RVA: 0x7124E44 Offset: 0x7124E44 VA: 0x7124E44
	private static RenderTexture CreateRt(int size, bool useMipMap) { }

	// RVA: 0x7125060 Offset: 0x7125060 VA: 0x7125060
	private static void ClearRt(RenderTexture rt) { }

	// RVA: 0x7124C34 Offset: 0x7124C34 VA: 0x7124C34
	private static void DestroyRt(RenderTexture rt) { }

	// RVA: 0x7126E80 Offset: 0x7126E80 VA: 0x7126E80
	public void .ctor() { }

	// RVA: 0x7126F30 Offset: 0x7126F30 VA: 0x7126F30
	private static void .cctor() { }
}
