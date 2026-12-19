// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EffectsScreenFit : MonoBehaviour // TypeDefIndex: 24531
{

	// Fields
	public ParticleSystem[] m_ParticleSystems; // 0x20
	public MeshFilter[] m_MeshFilters; // 0x28
	public Camera cam; // 0x30
	public bool IsScaleXY; // 0x38
	public UIRoot UIRoot; // 0x40
	public Transform Top; // 0x48
	public Transform Down; // 0x50
	public Transform Left; // 0x58
	public Transform Right; // 0x60
	public bool StartFitOnAwake; // 0x68
	private float DEFAULT_WIDTH; // 0x6C
	private float DEFAULT_HEIGHT; // 0x70
	private float m_HeightRatio; // 0x74
	private float m_WidthRatio; // 0x78
	private Vector3 m_LossyScale; // 0x7C
	private float m_ScreenWidth; // 0x88
	private float m_ScreenHeight; // 0x8C

	// Methods

	// RVA: 0x442EE04 Offset: 0x442EE04 VA: 0x442EE04
	private void Start() { }

	// RVA: 0x442F2A8 Offset: 0x442F2A8 VA: 0x442F2A8
	private void Awake() { }

	// RVA: 0x442EE78 Offset: 0x442EE78 VA: 0x442EE78
	private void StartFit() { }

	// RVA: 0x442F65C Offset: 0x442F65C VA: 0x442F65C
	private void SetFourSidesPos() { }

	// RVA: 0x442F764 Offset: 0x442F764 VA: 0x442F764
	private void SetParticle() { }

	// RVA: 0x4430250 Offset: 0x4430250 VA: 0x4430250
	private void SetMesh() { }

	// RVA: 0x4430AEC Offset: 0x4430AEC VA: 0x4430AEC
	private void ChangeShapeScale(ParticleSystem particleSystem, float newScaleX = 0, float newScaleY = 0) { }

	// RVA: 0x4430BE0 Offset: 0x4430BE0 VA: 0x4430BE0
	private void ChangePos(Transform transform, float newX = 0, float newY = 0) { }

	// RVA: 0x4430924 Offset: 0x4430924 VA: 0x4430924
	private void ChangePosByAnchorType(Transform transform, EffectsScreenFit.EffectsAnchorType effectsAnchorType = 0) { }

	// RVA: 0x442F320 Offset: 0x442F320 VA: 0x442F320
	private void ProcessScreenSizeWithNotch(out float screenWidth, out float screenHeight) { }

	// RVA: 0x4430D08 Offset: 0x4430D08 VA: 0x4430D08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EffectsAnchorType // TypeDefIndex: 24530
{

	// Fields
	public int value__; // 0x0
	public const EffectsScreenFit.EffectsAnchorType None = 0;
	public const EffectsScreenFit.EffectsAnchorType Top = 1;
	public const EffectsScreenFit.EffectsAnchorType Down = 2;
	public const EffectsScreenFit.EffectsAnchorType Left = 3;
	public const EffectsScreenFit.EffectsAnchorType Right = 4;
}
