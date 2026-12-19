// Dll : Assembly-CSharp.dll
// Namespace: COW.CustomPVS
public class LPVSItemAttacher // TypeDefIndex: 32173
{

	// Fields
	public ushort ID; // 0x10
	public GameObject gameObject; // 0x18
	public const uint PVS_VISIBLE = 1;
	public const uint STREAMER_VISIBLE = 2;
	private BitArrayBoolean m_IsVisible; // 0x20
	private List<MeshRenderer> m_Renderers; // 0x28
	private bool m_CullParticleSystem; // 0x30
	private List<ParticleSystemRenderer> m_ParticleSystemRenderers; // 0x38
	private static List<MeshRenderer> m_TempRenderers; // 0x0
	private static List<ParticleSystemRenderer> m_TempPSRenderers; // 0x8

	// Properties
	public Transform transform { get; }

	// Methods

	// RVA: 0x553AC74 Offset: 0x553AC74 VA: 0x553AC74
	public Transform get_transform() { }

	// RVA: 0x553AD40 Offset: 0x553AD40 VA: 0x553AD40
	public void Init(ushort id, GameObject go) { }

	// RVA: 0x553B0E4 Offset: 0x553B0E4 VA: 0x553B0E4
	public void Clear() { }

	// RVA: 0x553B15C Offset: 0x553B15C VA: 0x553B15C
	private bool IsChild(Transform t) { }

	// RVA: 0x553B274 Offset: 0x553B274 VA: 0x553B274
	private bool CheckRenderers(bool isForce = false) { }

	// RVA: 0x553ADD4 Offset: 0x553ADD4 VA: 0x553ADD4
	public void ResetRenderers(bool needClear = true) { }

	// RVA: 0x553B804 Offset: 0x553B804 VA: 0x553B804
	public void ResetPartialRenderers(GameObject go) { }

	// RVA: 0x553BCC0 Offset: 0x553BCC0 VA: 0x553BCC0
	public void Register(bool cullParticleSystem = false) { }

	// RVA: 0x553BF3C Offset: 0x553BF3C VA: 0x553BF3C
	public void UnRegister() { }

	// RVA: 0x553C0F0 Offset: 0x553C0F0 VA: 0x553C0F0
	public void Refresh(uint flag = 1) { }

	// RVA: 0x553C640 Offset: 0x553C640 VA: 0x553C640
	public bool GetVisible() { }

	// RVA: 0x553C6A4 Offset: 0x553C6A4 VA: 0x553C6A4
	public List<MeshRenderer> GetRenderers() { }

	// RVA: 0x553C170 Offset: 0x553C170 VA: 0x553C170
	public void SetVisible(bool isVisible, bool isForce = false, uint flag = 1) { }

	// RVA: 0x553B62C Offset: 0x553B62C VA: 0x553B62C
	private void SetRendererEnable(Renderer r, bool enable) { }

	// RVA: 0x553C704 Offset: 0x553C704 VA: 0x553C704
	public void .ctor() { }
}
