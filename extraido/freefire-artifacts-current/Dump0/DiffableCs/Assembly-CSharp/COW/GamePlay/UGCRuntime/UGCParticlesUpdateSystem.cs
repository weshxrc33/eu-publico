// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCParticlesUpdateSystem // TypeDefIndex: 38215
{

	// Fields
	private readonly List<UGCParticles> m_Particles; // 0x10
	private readonly List<UGCParticles> m_DirtyParticles; // 0x18
	private readonly List<UGCParticles> m_PendingAddParticles; // 0x20
	private readonly List<UGCParticles> m_PendingDirtyParticles; // 0x28
	private readonly List<UGCParticles> m_PendingRemoveParticles; // 0x30
	private bool m_IsUpdating; // 0x38

	// Methods

	// RVA: 0x6ED51E0 Offset: 0x6ED51E0 VA: 0x6ED51E0
	public void RegisterContinuous(UGCParticles particles) { }

	// RVA: 0x6ED53F4 Offset: 0x6ED53F4 VA: 0x6ED53F4
	public void UnregisterContinuous(UGCParticles particles) { }

	// RVA: 0x6ED5604 Offset: 0x6ED5604 VA: 0x6ED5604
	public void UnregisterAll(UGCParticles particles) { }

	// RVA: 0x6ED5820 Offset: 0x6ED5820 VA: 0x6ED5820
	public void RequestStateUpdate(UGCParticles particles) { }

	[IDTag(0)]
	// RVA: 0x6ED59F4 Offset: 0x6ED59F4 VA: 0x6ED59F4
	public void Update(float deltaTime) { }

	[IDTag(1)]
	// RVA: 0x6ED5D7C Offset: 0x6ED5D7C VA: 0x6ED5D7C
	public void Update() { }

	// RVA: 0x6ED5DE4 Offset: 0x6ED5DE4 VA: 0x6ED5DE4
	public void Clear() { }

	// RVA: 0x6ED5F40 Offset: 0x6ED5F40 VA: 0x6ED5F40
	private void FlushPendingOperations() { }

	// RVA: 0x6ED635C Offset: 0x6ED635C VA: 0x6ED635C
	public void .ctor() { }
}
