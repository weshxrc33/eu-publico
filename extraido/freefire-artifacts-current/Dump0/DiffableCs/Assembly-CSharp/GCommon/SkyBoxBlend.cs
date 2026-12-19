// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class SkyBoxBlend : MonoBehaviour // TypeDefIndex: 38976
{

	// Fields
	private const string m_BlendKeyword = "SKY_BLEND";
	private static readonly int m_BlendPropertyID; // 0x0
	private static readonly int m_CloudBlendPropertyID; // 0x4
	public Color FogColor; // 0x20
	public float FogStart; // 0x30
	public float FogEnd; // 0x34
	public float VolumeSize; // 0x38
	public float LerpDis; // 0x3C
	public Material BlendMat; // 0x40
	private bool m_Ready; // 0x48
	private bool m_EnableKeyWord; // 0x49
	private float m_FogDefaultStart; // 0x4C
	private float m_FogDefaultEnd; // 0x50
	private Color m_FogDefaultColor; // 0x54
	private Material m_DefaultSkyboxMaterial; // 0x68
	private float m_SqrDistance; // 0x70
	private float m_Lerp; // 0x74
	private float m_SqrOutRadius; // 0x78
	private float m_SqrVolumeSize; // 0x7C

	// Methods

	// RVA: 0x71A6AC4 Offset: 0x71A6AC4 VA: 0x71A6AC4
	private void Awake() { }

	// RVA: 0x71A6ADC Offset: 0x71A6ADC VA: 0x71A6ADC
	private void Update() { }

	// RVA: 0x71A721C Offset: 0x71A721C VA: 0x71A721C
	public void UpdateDefault() { }

	// RVA: 0x71A748C Offset: 0x71A748C VA: 0x71A748C
	public void Stop() { }

	// RVA: 0x71A7494 Offset: 0x71A7494 VA: 0x71A7494
	private void OnDrawGizmos() { }

	// RVA: 0x71A752C Offset: 0x71A752C VA: 0x71A752C
	public void .ctor() { }

	// RVA: 0x71A7548 Offset: 0x71A7548 VA: 0x71A7548
	private static void .cctor() { }
}
