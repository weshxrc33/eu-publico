// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class UIEffectAlphaFollowParentV2 : MonoBehaviour // TypeDefIndex: 41772
{

	// Fields
	public bool ChangeChildren; // 0x20
	private UIWidget m_ParentWidget; // 0x28
	private Renderer m_CachedRenderer; // 0x30
	private List<Renderer> m_CachedChildrenRenderers; // 0x38
	private MaterialPropertyBlock propertyBlock; // 0x40
	private int[] m_ArrayPropertyId; // 0x48
	private float m_LastAlpha; // 0x50

	// Methods

	// RVA: 0x1519C98 Offset: 0x1519C98 VA: 0x1519C98
	public void Start() { }

	// RVA: 0x1519FDC Offset: 0x1519FDC VA: 0x1519FDC
	public void RebindParentWidget() { }

	// RVA: 0x1519FE0 Offset: 0x1519FE0 VA: 0x1519FE0
	private void LateUpdate() { }

	// RVA: 0x151A218 Offset: 0x151A218 VA: 0x151A218
	private void UpdateAlpha(Renderer renderer, float alpha) { }

	// RVA: 0x1519DA4 Offset: 0x1519DA4 VA: 0x1519DA4
	private void CacheParentWidget() { }

	// RVA: 0x1519E90 Offset: 0x1519E90 VA: 0x1519E90
	private void CacheSelfRenderer() { }

	// RVA: 0x1519EFC Offset: 0x1519EFC VA: 0x1519EFC
	private void CacheChildrenRendererAndPtcSys() { }

	// RVA: 0x151A38C Offset: 0x151A38C VA: 0x151A38C
	public void .ctor() { }
}
