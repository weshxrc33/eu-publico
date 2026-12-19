// Dll : Assembly-CSharp.dll
// Namespace: 
public class GhostShadowEffectPlayer : MonoBehaviour // TypeDefIndex: 292
{

	// Fields
	public float m_GhostTime; // 0x20
	public float m_GhostDelta; // 0x24
	public Shader ghostShader; // 0x28
	public Color ghostColor; // 0x30
	public float UseLerpDeltaDistance; // 0x40
	public float StopLerpDeltaDistance; // 0x44
	private bool bUseRuntimeDate; // 0x48
	private float m_RuntimeGhostTime; // 0x4C
	private float m_RuntIMEGhostDelta; // 0x50
	private List<Renderer> RenderList; // 0x58
	private List<GhostShadowRoot> myGhostRootList; // 0x60
	private bool isPlaying; // 0x68
	private float lastTime; // 0x6C
	private Vector3 LastPostion; // 0x70
	private Vector3 CurPlayPostion; // 0x7C
	private bool bUsingLerpPostion; // 0x88
	private int m_SpawnedGhostNum; // 0x8C
	private int m_CurActivedGhostNum; // 0x90

	// Properties
	private float CurGhostTime { get; }
	private float CurGhostDelta { get; }

	// Methods

	// RVA: 0x1FD88F0 Offset: 0x1FD88F0 VA: 0x1FD88F0
	private float get_CurGhostTime() { }

	// RVA: 0x1FD890C Offset: 0x1FD890C VA: 0x1FD890C
	private float get_CurGhostDelta() { }

	// RVA: 0x1FD8928 Offset: 0x1FD8928 VA: 0x1FD8928
	public void InitRenderList() { }

	// RVA: 0x1FD8A2C Offset: 0x1FD8A2C VA: 0x1FD8A2C
	public void PlayEffect() { }

	// RVA: 0x1FD8AC8 Offset: 0x1FD8AC8 VA: 0x1FD8AC8
	public void StopEffect() { }

	// RVA: 0x1FD8AD0 Offset: 0x1FD8AD0 VA: 0x1FD8AD0
	public void PlayEffectByDate(float ghostTime, float ghostDelta) { }

	// RVA: 0x1FD8A7C Offset: 0x1FD8A7C VA: 0x1FD8A7C
	private void PlayInit() { }

	// RVA: 0x1FD8B24 Offset: 0x1FD8B24 VA: 0x1FD8B24
	private void Update() { }

	// RVA: 0x1FD9B6C Offset: 0x1FD9B6C VA: 0x1FD9B6C
	private void OnOneRootFinishEffect() { }

	// RVA: 0x1FD929C Offset: 0x1FD929C VA: 0x1FD929C
	private void SpawnGhost() { }

	// RVA: 0x1FD8D44 Offset: 0x1FD8D44 VA: 0x1FD8D44
	private void ActiveLastGhost() { }

	// RVA: 0x1FD9C2C Offset: 0x1FD9C2C VA: 0x1FD9C2C
	public void DisActiveAllEffect() { }

	// RVA: 0x1FD9DD8 Offset: 0x1FD9DD8 VA: 0x1FD9DD8
	public static int Compare(GhostShadowRoot r1, GhostShadowRoot r2) { }

	// RVA: 0x1FD9E00 Offset: 0x1FD9E00 VA: 0x1FD9E00
	public void OnDestroy() { }

	// RVA: 0x1FD9E04 Offset: 0x1FD9E04 VA: 0x1FD9E04
	public void ClearEffect() { }

	// RVA: 0x1FDA184 Offset: 0x1FDA184 VA: 0x1FDA184
	public void .ctor() { }
}
