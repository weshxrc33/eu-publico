// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public sealed class UINIP26SYSPreviewView : MonoBehaviour // TypeDefIndex: 15223
{

	// Fields
	public UINIP26SYSPreviewItemView ItemTemplate; // 0x20
	public float FixedYLength; // 0x28
	public float CurveBend; // 0x2C
	public float DashLength; // 0x30
	public float GapLength; // 0x34
	public int Thickness; // 0x38
	private const int ArcSampleCount = 32;
	private const float MaxCurveBend = 1;
	private const float StraightBendEpsilon = 0.001;
	private const float MinDashLength = 2;
	private readonly List<UINIP26SYSPreviewItemView> m_Items; // 0x40
	private readonly List<Vector2> m_Points; // 0x48
	private bool m_MissingTemplateLogged; // 0x50

	// Methods

	// RVA: 0x18DE12C Offset: 0x18DE12C VA: 0x18DE12C
	public void Show(Vector2 start, Vector2 target) { }

	// RVA: 0x18DE224 Offset: 0x18DE224 VA: 0x18DE224
	public void BuildPath(Vector2 start, Vector2 target, List<Vector2> points) { }

	// RVA: 0x18DE2D0 Offset: 0x18DE2D0 VA: 0x18DE2D0
	public void ShowPath(List<Vector2> points) { }

	// RVA: 0x18DEA94 Offset: 0x18DEA94 VA: 0x18DEA94
	public void Hide() { }

	// RVA: 0x18DE804 Offset: 0x18DE804 VA: 0x18DE804
	private bool EnsureTemplate() { }

	// RVA: 0x18DEBDC Offset: 0x18DEBDC VA: 0x18DEBDC
	private void DrawDashes(List<Vector2> points) { }

	// RVA: 0x18DF37C Offset: 0x18DF37C VA: 0x18DF37C
	private void EnsureItems(int count) { }

	// RVA: 0x18DE390 Offset: 0x18DE390 VA: 0x18DE390
	private static void BuildArc(Vector2 start, Vector2 end, float bend, List<Vector2> points) { }

	// RVA: 0x18DF1F8 Offset: 0x18DF1F8 VA: 0x18DF1F8
	private static float MeasureLength(List<Vector2> points) { }

	// RVA: 0x18DF5E0 Offset: 0x18DF5E0 VA: 0x18DF5E0
	private static Vector2 SampleAlong(List<Vector2> points, float distance) { }

	// RVA: 0x18DF810 Offset: 0x18DF810 VA: 0x18DF810
	public void .ctor() { }
}
