// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class WorldSpaceDissolve : MonoBehaviour // TypeDefIndex: 39025
{

	// Fields
	public List<Renderer> targets; // 0x20
	public Transform FadeCenterDummy; // 0x28
	public float AnimCtl; // 0x30
	[HideInInspector]
	public float WaveScale; // 0x34
	[HideInInspector]
	public float HeightScale; // 0x38
	[HideInInspector]
	public bool Invert; // 0x3C
	[HideInInspector]
	public bool TopFront; // 0x3D
	[HideInInspector]
	public Color Color; // 0x40
	[HideInInspector]
	public float CC; // 0x50
	[HideInInspector]
	public float ColorIntensive; // 0x54
	[HideInInspector]
	public float ColorPower; // 0x58
	[HideInInspector]
	public float AlphaIntensive; // 0x5C
	[HideInInspector]
	public Texture DistortTexRG; // 0x60
	[HideInInspector]
	public Vector2 DistortTiling; // 0x68
	[HideInInspector]
	public Vector2 DistortOffset; // 0x70
	[HideInInspector]
	public Vector2 DistortXY; // 0x78
	[HideInInspector]
	public Vector2 DistortPanner; // 0x80
	[HideInInspector]
	public Texture SeamTex; // 0x88
	[HideInInspector]
	public Vector2 SeamTexTiling; // 0x90
	[HideInInspector]
	public Vector2 SeamTexOffset; // 0x98
	[HideInInspector]
	public float SeamSize; // 0xA0
	[HideInInspector]
	public float FixAlpha; // 0xA4
	[HideInInspector]
	public bool SeamAddMul; // 0xA8
	[HideInInspector]
	public bool Updating; // 0xA9
	[HideInInspector]
	public bool _NULL_BasicSettings; // 0xAA
	[HideInInspector]
	public bool _NULL_ColorCorrection; // 0xAB
	[HideInInspector]
	public bool _NULL_Distort; // 0xAC
	[HideInInspector]
	public bool _NULL_Seam; // 0xAD
	private MaterialPropertyBlock _mpb; // 0xB0
	private int DummyPos01_ID; // 0xB8
	private int AnimCtl_ID; // 0xBC
	private int Color_ID; // 0xC0
	private int ColorCorrection_ID; // 0xC4
	private int DistortTexRG_ID; // 0xC8
	private int DistortTexRG_ST_ID; // 0xCC
	private int DistortValue_ID; // 0xD0
	private int SeamTex_ID; // 0xD4
	private int SeamTex_ST_ID; // 0xD8
	private int Vector01_ID; // 0xDC
	private int Toggle_ID; // 0xE0

	// Methods

	// RVA: 0x71B2848 Offset: 0x71B2848 VA: 0x71B2848
	private void InitShaderID() { }

	// RVA: 0x71B2A24 Offset: 0x71B2A24 VA: 0x71B2A24
	public void UpdateData() { }

	// RVA: 0x71B2CE4 Offset: 0x71B2CE4 VA: 0x71B2CE4
	public void InitData() { }

	// RVA: 0x71B2DBC Offset: 0x71B2DBC VA: 0x71B2DBC
	private void Awake() { }

	// RVA: 0x71B2E28 Offset: 0x71B2E28 VA: 0x71B2E28
	private void Start() { }

	// RVA: 0x71B2E4C Offset: 0x71B2E4C VA: 0x71B2E4C
	private void LateUpdate() { }

	// RVA: 0x71B2F9C Offset: 0x71B2F9C VA: 0x71B2F9C
	public void .ctor() { }
}
