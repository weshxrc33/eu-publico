// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TraceParticleEffectWithTime : MonoBehaviour // TypeDefIndex: 13829
{

	// Fields
	public float Duration; // 0x20
	public EEaseType EaseType; // 0x24
	[SerializeField]
	protected ParticleSystem[] m_Particles; // 0x28
	[SerializeField]
	private Transform m_Target; // 0x30
	private Vector3 m_TargetPos; // 0x38
	private float m_StartTime; // 0x44
	private Vector3 m_StartPosition; // 0x48
	private bool m_IsCompleted; // 0x54
	public Action OnCompleteCallback; // 0x58

	// Methods

	// RVA: 0x6A33050 Offset: 0x6A33050 VA: 0x6A33050
	private void Start() { }

	// RVA: 0x6A330F4 Offset: 0x6A330F4 VA: 0x6A330F4 Slot: 4
	protected virtual void Update() { }

	// RVA: 0x6A331A4 Offset: 0x6A331A4 VA: 0x6A331A4
	private void LerpToTarget() { }

	// RVA: 0x6A333A0 Offset: 0x6A333A0 VA: 0x6A333A0
	private void ProtectedComplete() { }

	// RVA: 0x6A334B8 Offset: 0x6A334B8 VA: 0x6A334B8
	public void Play(Transform target) { }

	// RVA: 0x6A336E8 Offset: 0x6A336E8 VA: 0x6A336E8
	public void Stop() { }

	// RVA: 0x6A33428 Offset: 0x6A33428 VA: 0x6A33428
	private void OnComplete() { }

	// RVA: 0x6A33810 Offset: 0x6A33810 VA: 0x6A33810
	private void OnDisable() { }

	// RVA: 0x6A3388C Offset: 0x6A3388C VA: 0x6A3388C
	public void .ctor() { }
}
