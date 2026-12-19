// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LineRendererScaleResponder : MonoBehaviour // TypeDefIndex: 24536
{

	// Fields
	[SerializeField]
	private List<LineRenderer> m_LineRenderers; // 0x20
	private float m_ScaleMultiplier; // 0x28
	private readonly List<LineRendererScaleResponder.LineRendererData> m_LineRendererDataList; // 0x30
	private Vector3 m_OriginalScale; // 0x38
	private Vector3 m_LastScale; // 0x44
	private const float SCALE_CHANGE_THRESHOLD_SQR = 0.000000009999999;

	// Methods

	// RVA: 0x4432C8C Offset: 0x4432C8C VA: 0x4432C8C
	private void Awake() { }

	// RVA: 0x4432D08 Offset: 0x4432D08 VA: 0x4432D08
	private void Start() { }

	// RVA: 0x4432D7C Offset: 0x4432D7C VA: 0x4432D7C
	private void InitializeLineRenderers() { }

	// RVA: 0x44331BC Offset: 0x44331BC VA: 0x44331BC
	private void Update() { }

	// RVA: 0x44332D0 Offset: 0x44332D0 VA: 0x44332D0
	private void ApplyScale(Vector3 scale) { }

	// RVA: 0x4433554 Offset: 0x4433554 VA: 0x4433554
	public void ResetToOriginalWidth() { }

	// RVA: 0x443373C Offset: 0x443373C VA: 0x443373C
	public void ForceUpdate() { }

	// RVA: 0x44337EC Offset: 0x44337EC VA: 0x44337EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LineRendererData // TypeDefIndex: 24535
{

	// Fields
	public LineRenderer lineRenderer; // 0x10
	public float originalWidthMultiplier; // 0x18

	// Methods

	// RVA: 0x44330B0 Offset: 0x44330B0 VA: 0x44330B0
	public void .ctor(LineRenderer lr) { }
}
