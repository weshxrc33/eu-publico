// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TraceParticleEffectBezierWithTime : MonoBehaviour // TypeDefIndex: 13828
{

	// Fields
	public float Duration; // 0x20
	public EEaseType EaseType; // 0x24
	public Action OnCompleteCallback; // 0x28
	private ParticleSystem[] m_Particles; // 0x30
	private TrailRenderer[] m_Trails; // 0x38
	private Transform m_Target; // 0x40
	private Vector3 m_StartPos; // 0x48
	private Vector3 m_EndPos; // 0x54
	private float m_StartTime; // 0x60
	private bool m_IsPlaying; // 0x64

	// Methods

	// RVA: 0x6A326D8 Offset: 0x6A326D8 VA: 0x6A326D8 Slot: 4
	protected virtual void Update() { }

	// RVA: 0x6A32B74 Offset: 0x6A32B74 VA: 0x6A32B74
	public void Play(Transform target, float duration) { }

	// RVA: 0x6A32E8C Offset: 0x6A32E8C VA: 0x6A32E8C
	public void Stop() { }

	// RVA: 0x6A32AFC Offset: 0x6A32AFC VA: 0x6A32AFC
	private void OnComplete() { }

	// RVA: 0x6A32FC8 Offset: 0x6A32FC8 VA: 0x6A32FC8
	private void OnDisable() { }

	// RVA: 0x6A3303C Offset: 0x6A3303C VA: 0x6A3303C
	public void .ctor() { }
}
