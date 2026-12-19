// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class UIEffectAlphaFollowParent : MonoBehaviour // TypeDefIndex: 41771
{

	// Fields
	public bool ChangeChildren; // 0x20
	private UIWidget m_ParentWidget; // 0x28
	private Renderer m_CachedRenderer; // 0x30
	private List<Renderer> m_CachedChildrenRenderers; // 0x38
	private List<ParticleSystem> m_CachedChildrenParticleSystems; // 0x40
	private int[] m_ArrayPropertyId; // 0x48
	private float m_LastAlpha; // 0x50

	// Methods

	// RVA: 0x1518F74 Offset: 0x1518F74 VA: 0x1518F74
	private void Start() { }

	// RVA: 0x151945C Offset: 0x151945C VA: 0x151945C
	private void LateUpdate() { }

	// RVA: 0x1519790 Offset: 0x1519790 VA: 0x1519790
	private void UpdateAlpha(Renderer renderer, float alpha) { }

	// RVA: 0x1519A14 Offset: 0x1519A14 VA: 0x1519A14
	private void UpdateAlpha(ParticleSystem ptcSys, float alpha) { }

	// RVA: 0x1518FA0 Offset: 0x1518FA0 VA: 0x1518FA0
	private void CacheParentWidget() { }

	// RVA: 0x151908C Offset: 0x151908C VA: 0x151908C
	private void CacheSelfRenderer() { }

	// RVA: 0x1519148 Offset: 0x1519148 VA: 0x1519148
	private void CacheChildrenRendererAndPtcSys() { }

	// RVA: 0x1519BB4 Offset: 0x1519BB4 VA: 0x1519BB4
	public void .ctor() { }
}
