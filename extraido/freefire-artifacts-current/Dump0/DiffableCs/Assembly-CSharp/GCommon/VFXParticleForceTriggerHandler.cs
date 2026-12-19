// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class VFXParticleForceTriggerHandler : MonoBehaviour // TypeDefIndex: 38744
{

	// Fields
	private VFXParticleForce m_VfxForce; // 0x20
	private ParticleSystem m_ParticleSystem; // 0x28
	private List<ParticleSystem.Particle> m_InsideParticle; // 0x30
	private Matrix4x4 m_CachedLocalToWorldMatrix; // 0x38
	private Matrix4x4 m_CachedWorldToLocalMatrix; // 0x78
	private static int s_ParticleCount; // 0x0
	private static int s_LastFrameCount; // 0x4

	// Methods

	// RVA: 0x713B474 Offset: 0x713B474 VA: 0x713B474
	public void Initialize(VFXParticleForce force, ParticleSystem ps) { }

	// RVA: 0x713C0F4 Offset: 0x713C0F4 VA: 0x713C0F4
	public void OnParticleTrigger() { }

	// RVA: 0x713C660 Offset: 0x713C660 VA: 0x713C660
	public void .ctor() { }
}
