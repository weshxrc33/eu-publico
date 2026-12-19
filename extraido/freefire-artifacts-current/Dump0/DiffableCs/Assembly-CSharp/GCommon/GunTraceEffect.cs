// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class GunTraceEffect : ReusableObject // TypeDefIndex: 38613
{

	// Fields
	public float DelayDestoryTime; // 0x48
	public float Speed; // 0x4C
	public float SpeedFactor; // 0x50
	public bool IsFPPEff; // 0x54
	private float m_StartTime; // 0x58
	private Renderer m_Renderer; // 0x60
	private float m_BlendFactor; // 0x68
	private Material m_material; // 0x70
	private Material m_OriginalMaterial; // 0x78
	private Material m_AppliedSourceMaterial; // 0x80
	private LineRenderer m_LineRenderer; // 0x88
	private Color m_OriginalStartColor; // 0x90
	private Color m_OriginalEndColor; // 0xA0
	private bool m_OriginalColorSaved; // 0xB0

	// Methods

	// RVA: 0x70E872C Offset: 0x70E872C VA: 0x70E872C
	private void Start() { }

	// RVA: 0x70E8CCC Offset: 0x70E8CCC VA: 0x70E8CCC Slot: 4
	public override void Prepare() { }

	// RVA: 0x70E8878 Offset: 0x70E8878 VA: 0x70E8878
	private void EnsureLineRenderer() { }

	// RVA: 0x70E8A64 Offset: 0x70E8A64 VA: 0x70E8A64
	public void ApplyUGCMaterial(Material material) { }

	// RVA: 0x70E8E04 Offset: 0x70E8E04 VA: 0x70E8E04
	private void ReleaseRuntimeMaterial() { }

	// RVA: 0x70E8EE4 Offset: 0x70E8EE4 VA: 0x70E8EE4
	public void OnDestroy() { }

	// RVA: 0x70E8F0C Offset: 0x70E8F0C VA: 0x70E8F0C
	private void Update() { }

	// RVA: 0x70E9094 Offset: 0x70E9094 VA: 0x70E9094
	public void .ctor() { }
}
