// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class TraceParticleEffectBezier : ReusableObject // TypeDefIndex: 13827
{

	// Fields
	public float Speed; // 0x48
	public float AddSpeed; // 0x4C
	public float Gravity; // 0x50
	public float DestroyTime; // 0x54
	public float OffY; // 0x58
	public Transform Target; // 0x60
	[SerializeField]
	protected ParticleSystem[] m_Particles; // 0x68
	private float m_StartTime; // 0x70
	private TraceParticleEffectBezier.Callback m_Complete; // 0x78
	private Vector3 m_StartPos; // 0x80
	private Vector3 m_EndPos; // 0x8C
	private Vector3 m_ControlPos; // 0x98
	private float m_T; // 0xA4
	private float m_BezierLength; // 0xA8
	private float m_CurSpeed; // 0xAC
	private float m_CurAddSpeed; // 0xB0
	private bool isPosFlying; // 0xB4

	// Methods

	// RVA: 0x6A31684 Offset: 0x6A31684 VA: 0x6A31684
	private void Start() { }

	// RVA: 0x6A31728 Offset: 0x6A31728 VA: 0x6A31728 Slot: 6
	protected virtual void Update() { }

	[IDTag(1)]
	// RVA: 0x6A31C98 Offset: 0x6A31C98 VA: 0x6A31C98
	public void Play(Vector3 endPos) { }

	[IDTag(0)]
	// RVA: 0x6A31F7C Offset: 0x6A31F7C VA: 0x6A31F7C
	public void Play() { }

	// RVA: 0x6A322C8 Offset: 0x6A322C8 VA: 0x6A322C8
	public void Stop() { }

	// RVA: 0x6A31A9C Offset: 0x6A31A9C VA: 0x6A31A9C
	private float CalcBezierLength(Vector3 p0, Vector3 p1, Vector3 p2, int segments) { }

	// RVA: 0x6A323F0 Offset: 0x6A323F0 VA: 0x6A323F0 Slot: 5
	protected override void DoRecycle() { }

	// RVA: 0x6A324E4 Offset: 0x6A324E4 VA: 0x6A324E4
	public void AddComplete(TraceParticleEffectBezier.Callback fun) { }

	// RVA: 0x6A3254C Offset: 0x6A3254C VA: 0x6A3254C
	public void .ctor() { }

	// RVA: 0x6A32560 Offset: 0x6A32560 VA: 0x6A32560
	public void <>iFixBaseProxy_DoRecycle() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class Callback : MulticastDelegate // TypeDefIndex: 13826
{

	// Methods

	// RVA: 0x6A325C0 Offset: 0x6A325C0 VA: 0x6A325C0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x6A32660 Offset: 0x6A32660 VA: 0x6A32660 Slot: 13
	public virtual void Invoke();

	// RVA: 0x6A32674 Offset: 0x6A32674 VA: 0x6A32674 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x6A326CC Offset: 0x6A326CC VA: 0x6A326CC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
