// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DrawLineManager : MonoSingleton<DrawLineManager> // TypeDefIndex: 18165
{

	// Fields
	public List<Rect> EditorUIRectList; // 0x20
	public MapEditorType CurrentMapEditorType; // 0x28
	public bool IsMapOpen; // 0x2C
	public bool OpenDrawFunction; // 0x2D
	private int MaxCtrlZCount; // 0x30
	private int ZPostion; // 0x34
	private Color CurrentColor; // 0x38
	private LineRenderer lineRenderer; // 0x48
	private Transform LinesTrans; // 0x50
	private Camera Camera; // 0x58
	private Vector3 position; // 0x60
	private int index; // 0x6C
	private Vector3 m_StartPos; // 0x70
	private int LengthOfLineRenderer; // 0x7C
	private LineRenderer m_CurrentlLine; // 0x80
	public List<GameObject> LineList; // 0x88
	public Stack<GameObject> LinesUndo; // 0x90
	private int pointCount; // 0x98
	private float angle; // 0x9C
	private List<Vector3> points; // 0xA0
	private LineRenderer m_HeadLineRendererLeft; // 0xA8
	private LineRenderer m_HeadLineRendererRight; // 0xB0

	// Methods

	// RVA: 0x266A4F4 Offset: 0x266A4F4 VA: 0x266A4F4 Slot: 5
	public override void Init() { }

	// RVA: 0x266AAA8 Offset: 0x266AAA8 VA: 0x266AAA8
	private void Update() { }

	// RVA: 0x266BEFC Offset: 0x266BEFC VA: 0x266BEFC
	private void ResetLine() { }

	// RVA: 0x266BDC8 Offset: 0x266BDC8 VA: 0x266BDC8
	public void Undo() { }

	// RVA: 0x266C018 Offset: 0x266C018 VA: 0x266C018
	private void ResycleStack() { }

	// RVA: 0x266C1C4 Offset: 0x266C1C4 VA: 0x266C1C4
	private void InstantiateLine() { }

	// RVA: 0x266ADF4 Offset: 0x266ADF4 VA: 0x266ADF4
	private void ProcessDraw(bool MouseHoverOnButton = false) { }

	// RVA: 0x266B900 Offset: 0x266B900 VA: 0x266B900
	private void ProcessDrawArrowLine(bool MouseHoverOnButton = false) { }

	// RVA: 0x266B070 Offset: 0x266B070 VA: 0x266B070
	private void ProcessLine(bool MouseHoverOnButton = false) { }

	// RVA: 0x266B32C Offset: 0x266B32C VA: 0x266B32C
	private void ProcessDrawCircle(bool MouseHoverOnButton = false) { }

	// RVA: 0x266C708 Offset: 0x266C708 VA: 0x266C708
	public void SetColor(Color color) { }

	// RVA: 0x266C7A4 Offset: 0x266C7A4 VA: 0x266C7A4
	public void Clear(bool resetstate = true) { }

	// RVA: 0x266C9AC Offset: 0x266C9AC VA: 0x266C9AC
	public void .ctor() { }

	// RVA: 0x266CBAC Offset: 0x266CBAC VA: 0x266CBAC
	public void <>iFixBaseProxy_Init() { }
}
