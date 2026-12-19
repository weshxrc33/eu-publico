// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameHPDamageEffect : MonoBehaviour // TypeDefIndex: 24362
{

	// Fields
	public UISprite m_HpDamage; // 0x20
	private float m_StartFillAmout; // 0x28
	private float m_EndFillAmount; // 0x2C
	public float ShrinkTime; // 0x30
	private bool m_IsShrinking; // 0x34
	private float m_ShrinkLeftTime; // 0x38

	// Methods

	// RVA: 0x437C930 Offset: 0x437C930 VA: 0x437C930
	private void Awake() { }

	// RVA: 0x437CA3C Offset: 0x437CA3C VA: 0x437CA3C
	private void FixedUpdate() { }

	// RVA: 0x437CCBC Offset: 0x437CCBC VA: 0x437CCBC
	public void OnTakeDamage(float startFillAmount, float endFillAmount) { }

	// RVA: 0x437CDD0 Offset: 0x437CDD0 VA: 0x437CDD0
	private void ShrinkHPDamage() { }

	// RVA: 0x437CBBC Offset: 0x437CBBC VA: 0x437CBBC
	private void StopShrink() { }

	// RVA: 0x437CECC Offset: 0x437CECC VA: 0x437CECC
	public void .ctor() { }
}
