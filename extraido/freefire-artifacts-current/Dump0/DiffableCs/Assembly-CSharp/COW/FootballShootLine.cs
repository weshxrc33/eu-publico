// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FootballShootLine : MonoBehaviour // TypeDefIndex: 13593
{

	// Fields
	private LineRenderer m_LineRender; // 0x20
	private const float interval = 0.2;
	private const int pos_count = 75;
	private float sinOfShootAngleMin; // 0x28
	private float tanOfShootAngleMin; // 0x2C
	private float sinOfHighShootAngleMin; // 0x30
	private float tanOfHighShootAngleMin; // 0x34
	private float sinOfShootAngleMax; // 0x38
	private float tanOfShootAngleMax; // 0x3C
	private bool m_ShowFootballLine; // 0x40

	// Properties
	protected bool ShowFootballLine { get; set; }

	// Methods

	// RVA: 0x61AEAEC Offset: 0x61AEAEC VA: 0x61AEAEC
	private void Start() { }

	// RVA: 0x61AEDFC Offset: 0x61AEDFC VA: 0x61AEDFC
	private void OnDestroy() { }

	// RVA: 0x61AEF08 Offset: 0x61AEF08 VA: 0x61AEF08
	private void Update() { }

	// RVA: 0x61AF61C Offset: 0x61AF61C VA: 0x61AF61C
	private void ClearLine() { }

	// RVA: 0x61AF6A4 Offset: 0x61AF6A4 VA: 0x61AF6A4
	private void DrawLine(Vector3 throwPos, Vector3 throwVel, Vector3 gravity) { }

	// RVA: 0x61AF878 Offset: 0x61AF878 VA: 0x61AF878
	protected bool get_ShowFootballLine() { }

	// RVA: 0x61AF8D0 Offset: 0x61AF8D0 VA: 0x61AF8D0
	protected void set_ShowFootballLine(bool value) { }

	// RVA: 0x61AF94C Offset: 0x61AF94C VA: 0x61AF94C
	private void OnShowFootballLineChanged() { }

	// RVA: 0x61AFA3C Offset: 0x61AFA3C VA: 0x61AFA3C
	private void OnCrossFireChange(bool flag) { }

	// RVA: 0x61AFAD8 Offset: 0x61AFAD8 VA: 0x61AFAD8
	public void .ctor() { }
}
