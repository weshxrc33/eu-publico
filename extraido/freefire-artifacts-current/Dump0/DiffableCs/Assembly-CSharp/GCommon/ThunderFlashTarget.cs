// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[DisallowMultipleComponent]
public class ThunderFlashTarget : MonoBehaviour // TypeDefIndex: 38732
{

	// Fields
	public ThunderFlashTargetKind Kind; // 0x20
	public GameObject LightningBody; // 0x28
	public Renderer[] WindowRenderers; // 0x30
	public string ColorPropertyName; // 0x38
	public bool UseMaterialPropertyBlock; // 0x40
	public Animation TargetAnimation; // 0x48
	public string AnimationClipName; // 0x50
	private const string c_TintColorProperty = "_TintColor";
	private const string c_BaseColorProperty = "_BaseColor";
	private const string c_ColorProperty = "_Color";
	private static int s_TintColorID; // 0x0
	private static int s_BaseColorID; // 0x4
	private static int s_ColorID; // 0x8
	private static bool s_ShaderIDsInited; // 0xC
	private bool m_Driving; // 0x58
	private Renderer[] m_Renderers; // 0x60
	private int[] m_ColorIDs; // 0x68
	private Color[] m_BaseColors; // 0x70
	private MaterialPropertyBlock m_PropertyBlock; // 0x78
	private Animation m_Animation; // 0x80

	// Properties
	public bool IsDriving { get; }

	// Methods

	// RVA: 0x7133D20 Offset: 0x7133D20 VA: 0x7133D20
	public bool get_IsDriving() { }

	// RVA: 0x7133D28 Offset: 0x7133D28 VA: 0x7133D28
	private void Awake() { }

	// RVA: 0x7134360 Offset: 0x7134360 VA: 0x7134360
	private void OnEnable() { }

	// RVA: 0x71343E0 Offset: 0x71343E0 VA: 0x71343E0
	private void OnDisable() { }

	// RVA: 0x71331D8 Offset: 0x71331D8 VA: 0x71331D8
	public void BeginFlash() { }

	// RVA: 0x713338C Offset: 0x713338C VA: 0x713338C
	public void ApplyFlash(float weight, Color flashColor) { }

	// RVA: 0x71332AC Offset: 0x71332AC VA: 0x71332AC
	public void EndFlash() { }

	// RVA: 0x7134568 Offset: 0x7134568 VA: 0x7134568
	private void SetBodyActive(bool active) { }

	// RVA: 0x7134470 Offset: 0x7134470 VA: 0x7134470
	private void PlayAnimation() { }

	// RVA: 0x7134644 Offset: 0x7134644 VA: 0x7134644
	private void WriteColor(int index, Color color) { }

	// RVA: 0x71340D8 Offset: 0x71340D8 VA: 0x71340D8
	private void CacheWindowStates() { }

	// RVA: 0x7134888 Offset: 0x7134888 VA: 0x7134888
	private int ResolveColorPropertyID(Material material) { }

	// RVA: 0x7133FA8 Offset: 0x7133FA8 VA: 0x7133FA8
	private static void InitShaderIDs() { }

	// RVA: 0x7134A60 Offset: 0x7134A60 VA: 0x7134A60
	public void .ctor() { }

	// RVA: 0x7134AF8 Offset: 0x7134AF8 VA: 0x7134AF8
	private static void .cctor() { }
}
