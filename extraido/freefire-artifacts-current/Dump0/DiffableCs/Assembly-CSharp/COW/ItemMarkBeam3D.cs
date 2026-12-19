// Dll : Assembly-CSharp.dll
// Namespace: COW
[DefaultExecutionOrder(250)]
internal sealed class ItemMarkBeam3D : MonoBehaviour // TypeDefIndex: 17224
{

	// Fields
	private const int BeamRenderQueue = 3000;
	private const int DotDepthOffset = 1;
	private UIPanel m_Panel; // 0x20
	private UISprite m_Beam; // 0x28
	private UISprite m_Dot; // 0x30
	private Transform m_Transform; // 0x38
	private Transform m_Probe; // 0x40
	private Behaviour m_Owner; // 0x48
	private Camera m_Camera; // 0x50
	private bool m_Shown; // 0x58
	private Vector3 m_Foot; // 0x5C
	private float m_WorldPerPixel; // 0x68

	// Methods

	// RVA: 0x214BBB0 Offset: 0x214BBB0 VA: 0x214BBB0
	public static ItemMarkBeam3D Create(UISprite beamTemplate, UISprite dotTemplate, Transform probe, Camera camera, Behaviour owner) { }

	// RVA: 0x214C46C Offset: 0x214C46C VA: 0x214C46C
	private void Init(UISprite beamTemplate, UISprite dotTemplate, Transform probe, Camera camera, Behaviour owner) { }

	// RVA: 0x214C684 Offset: 0x214C684 VA: 0x214C684
	private UISprite CreateSprite(string spriteObjectName, UISprite template, UIWidget.Pivot pivot, int depth) { }

	// RVA: 0x214BDFC Offset: 0x214BDFC VA: 0x214BDFC
	private static int ResolveLayer(Camera gameCamera) { }

	// RVA: 0x214C8FC Offset: 0x214C8FC VA: 0x214C8FC
	private static void ApplyMaterialState(Material material) { }

	// RVA: 0x214CA68 Offset: 0x214CA68 VA: 0x214CA68
	private static bool IsHudRenderingEnabled() { }

	// RVA: 0x214CB7C Offset: 0x214CB7C VA: 0x214CB7C
	public Vector3 GetTopWorldPoint() { }

	// RVA: 0x214CCCC Offset: 0x214CCCC VA: 0x214CCCC
	private bool IsOwnerVisible() { }

	// RVA: 0x214CE6C Offset: 0x214CE6C VA: 0x214CE6C
	public void SetCamera(Camera camera) { }

	// RVA: 0x214CEDC Offset: 0x214CEDC VA: 0x214CEDC
	public void SetShown(bool shown) { }

	// RVA: 0x214CFE0 Offset: 0x214CFE0 VA: 0x214CFE0
	public bool Apply(Vector3 foot, float worldPerPixel, int beamWidthPx, int beamHeightPx, int dotSizePx, Color beamColor, Color dotColor, float fillAmount, bool dotVisible) { }

	// RVA: 0x214D678 Offset: 0x214D678 VA: 0x214D678
	private void LateUpdate() { }

	// RVA: 0x214D3F0 Offset: 0x214D3F0 VA: 0x214D3F0
	private void UpdateTransform() { }

	// RVA: 0x214D780 Offset: 0x214D780 VA: 0x214D780
	public void .ctor() { }
}
