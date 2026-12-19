// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommonParticleEffect : ReusableObject // TypeDefIndex: 13822
{

	// Fields
	public bool AutoDestory; // 0x48
	public float DelayDestoryTime; // 0x4C
	private float m_DelayDestroyMoment; // 0x50
	[SerializeField]
	protected ParticleSystem[] m_Particles; // 0x58

	// Methods

	// RVA: 0x6A2FD24 Offset: 0x6A2FD24 VA: 0x6A2FD24
	private void Start() { }

	// RVA: 0x6A2FDC8 Offset: 0x6A2FDC8 VA: 0x6A2FDC8
	private void OnEnable() { }

	// RVA: 0x6A2FE3C Offset: 0x6A2FE3C VA: 0x6A2FE3C Slot: 6
	protected virtual void Update() { }

	// RVA: 0x6A30100 Offset: 0x6A30100 VA: 0x6A30100
	public bool IsParticleAlive() { }

	// RVA: 0x6A30188 Offset: 0x6A30188 VA: 0x6A30188
	public void Play() { }

	// RVA: 0x6A2FFD8 Offset: 0x6A2FFD8 VA: 0x6A2FFD8
	public void Stop() { }

	// RVA: 0x6A30310 Offset: 0x6A30310 VA: 0x6A30310
	public void .ctor() { }
}
