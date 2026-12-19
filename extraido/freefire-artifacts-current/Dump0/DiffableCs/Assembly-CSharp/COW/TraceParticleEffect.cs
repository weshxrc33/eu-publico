// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class TraceParticleEffect : ReusableObject // TypeDefIndex: 13825
{

	// Fields
	public float Speed; // 0x48
	public float AddSpeed; // 0x4C
	public float Gravity; // 0x50
	public float DestroyTime; // 0x54
	public float StopDistance; // 0x58
	public float OffY; // 0x5C
	public Transform Target; // 0x60
	public Vector3 TargetPos; // 0x68
	public bool NeedReachTarget; // 0x74
	[SerializeField]
	protected ParticleSystem[] m_Particles; // 0x78
	private float m_StartTime; // 0x80
	private TraceParticleEffect.Callback m_Complete; // 0x88
	private float m_Speed; // 0x90
	private float m_AddSpeed; // 0x94
	private float m_Distance; // 0x98
	private bool m_IsReachedTarget; // 0x9C
	private bool m_IsPlaying; // 0x9D
	private float m_DefaultSpeed; // 0xA0
	private float m_DefaultAddSpeed; // 0xA4
	private float m_DefaultGravity; // 0xA8
	private float m_DefaultStopDistance; // 0xAC

	// Methods

	// RVA: 0x6A30B10 Offset: 0x6A30B10 VA: 0x6A30B10
	private void Awake() { }

	// RVA: 0x6A30B7C Offset: 0x6A30B7C VA: 0x6A30B7C
	private void Start() { }

	// RVA: 0x6A30C20 Offset: 0x6A30C20 VA: 0x6A30C20 Slot: 6
	protected virtual void Update() { }

	// RVA: 0x6A31180 Offset: 0x6A31180 VA: 0x6A31180
	public void Play() { }

	// RVA: 0x6A31024 Offset: 0x6A31024 VA: 0x6A31024
	public void Stop() { }

	// RVA: 0x6A313DC Offset: 0x6A313DC VA: 0x6A313DC Slot: 5
	protected override void DoRecycle() { }

	// RVA: 0x6A31488 Offset: 0x6A31488 VA: 0x6A31488
	public void AddComplete(TraceParticleEffect.Callback fun) { }

	// RVA: 0x6A314F0 Offset: 0x6A314F0 VA: 0x6A314F0
	public void .ctor() { }

	// RVA: 0x6A3150C Offset: 0x6A3150C VA: 0x6A3150C
	public void <>iFixBaseProxy_DoRecycle() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class Callback : MulticastDelegate // TypeDefIndex: 13824
{

	// Methods

	// RVA: 0x6A3156C Offset: 0x6A3156C VA: 0x6A3156C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6A3160C Offset: 0x6A3160C VA: 0x6A3160C Slot: 13
	public virtual void Invoke();

	// RVA: 0x6A31620 Offset: 0x6A31620 VA: 0x6A31620 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x6A31678 Offset: 0x6A31678 VA: 0x6A31678 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
