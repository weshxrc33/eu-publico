// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class PCGunTraceEffect : ReusableObject // TypeDefIndex: 38610
{

	// Fields
	public float GunTraceLength; // 0x48
	public float GunTraceSpeed; // 0x4C
	public float SniperGunTraceSpeed; // 0x50
	public float GunSmokeFadeTime; // 0x54
	public float SniperGunSmokeFadeTime; // 0x58
	public float Mobile1PSniperGunSmokeFadeTime; // 0x5C
	public LineRenderer TraceRenderer; // 0x60
	public LineRenderer SmokeRender; // 0x68
	public List<LineRenderer> ExtraSmokeRenders; // 0x70
	public bool IsNeedCheckDistance; // 0x78
	private float m_TraceFlyTime; // 0x7C
	private float m_StartTime; // 0x80
	private float m_BlendFactor; // 0x84
	private Material m_TraceMat; // 0x88
	private static readonly int kSmokeColorTexId; // 0x0
	private Material m_SmokeMat; // 0x90
	private int m_SmokeColorProp; // 0x98
	private Color m_SmokeStartColor; // 0x9C
	private List<Material> m_ExtraSmokeMats; // 0xB0
	private List<int> m_ExtraSmokeColorProps; // 0xB8
	private List<Color> m_ExtraSmokeStartColors; // 0xC0
	private Vector3 m_StartPos; // 0xC8
	private Vector3 m_Speed; // 0xD4
	private float m_GunTraceAllShowTime; // 0xE0
	private float m_GunSmokeFadeTime; // 0xE4
	private float m_GunTraceSpeed; // 0xE8
	private bool m_HasCustomColor; // 0xEC
	private Color m_CustomTraceColor; // 0xF0
	private Color m_OriginalTraceStartColor; // 0x100
	private Color m_OriginalTraceEndColor; // 0x110
	private bool m_OriginalColorSaved; // 0x120
	private bool m_UseSmokeConfig; // 0x121
	private float m_ConfigSmokeLength; // 0x124

	// Methods

	// RVA: 0x70E610C Offset: 0x70E610C VA: 0x70E610C
	private void Start() { }

	// RVA: 0x70E6B6C Offset: 0x70E6B6C VA: 0x70E6B6C
	public void SetTraceColor(Color color) { }

	// RVA: 0x70E6C7C Offset: 0x70E6C7C VA: 0x70E6C7C Slot: 4
	public override void Prepare() { }

	// RVA: 0x70E7110 Offset: 0x70E7110 VA: 0x70E7110
	public void StartSimulate(Vector3 start, Vector3 end, bool isSniper, bool mobile1P, bool useSmokeConfig = false, float smokeLength = 0, float smokeDuration = 0) { }

	// RVA: 0x70E77F0 Offset: 0x70E77F0 VA: 0x70E77F0
	private void Update() { }

	// RVA: 0x70E8000 Offset: 0x70E8000 VA: 0x70E8000
	private Vector3 GetSmokeEndPosition(Vector3 smokeEndPos) { }

	// RVA: 0x70E65D0 Offset: 0x70E65D0 VA: 0x70E65D0
	private void InitExtraSmokeRenders() { }

	// RVA: 0x70E6FF8 Offset: 0x70E6FF8 VA: 0x70E6FF8
	private void SetExtraSmokeRendersEnabled(bool enabled) { }

	// RVA: 0x70E7624 Offset: 0x70E7624 VA: 0x70E7624
	private void ResetExtraSmokeColors() { }

	// RVA: 0x70E7DF8 Offset: 0x70E7DF8 VA: 0x70E7DF8
	private void FadeExtraSmokeColors(float time) { }

	// RVA: 0x70E7C2C Offset: 0x70E7C2C VA: 0x70E7C2C
	private void ResetExtraSmokeRendersPosition() { }

	// RVA: 0x70E8190 Offset: 0x70E8190 VA: 0x70E8190
	private void SetExtraSmokeRendersPosition(Vector3 pos0, Vector3 pos1) { }

	// RVA: 0x70E630C Offset: 0x70E630C VA: 0x70E630C
	private static int ResolveSmokeColorProperty(Material mat) { }

	// RVA: 0x70E6484 Offset: 0x70E6484 VA: 0x70E6484
	private static Color ReadSmokeColor(Material mat, int prop) { }

	// RVA: 0x70E7498 Offset: 0x70E7498 VA: 0x70E7498
	private static void WriteSmokeColor(Material mat, int prop, Color color) { }

	// RVA: 0x70E830C Offset: 0x70E830C VA: 0x70E830C
	public void .ctor() { }

	// RVA: 0x70E8344 Offset: 0x70E8344 VA: 0x70E8344
	private static void .cctor() { }
}
