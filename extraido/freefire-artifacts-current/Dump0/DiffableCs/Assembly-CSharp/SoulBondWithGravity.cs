// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
[RequireComponent]
public class SoulBondWithGravity : MonoBehaviour, ILinkTwoPointEffect // TypeDefIndex: 361
{

	// Fields
	[SerializeField]
	private Transform m_Start; // 0x20
	[SerializeField]
	private Transform m_Middle; // 0x28
	[SerializeField]
	private Transform m_End; // 0x30
	[SerializeField]
	private int m_Interpolation; // 0x38
	[HideInInspector]
	public Transform CachedTransform; // 0x40
	private Vector3[] m_BezierResultCache; // 0x48
	private LineRenderer m_LineRenderer; // 0x50
	private List<Material> m_LinerendererMat; // 0x58
	private int m_ColorProperty; // 0x60
	private float m_MiddleTransDroopRatio; // 0x64
	private bool m_NeedSetLinerendererPosCount; // 0x68
	private float m_MiddleTransMaxDroopHeight; // 0x6C
	private Nullable<float> m_BaseWidthMultiplier; // 0x70
	private float m_LastWidthMultiplier; // 0x78
	private Nullable<float> m_LastAphaScale; // 0x7C

	// Methods

	// RVA: 0x2AB01E0 Offset: 0x2AB01E0 VA: 0x2AB01E0
	private void Awake() { }

	// RVA: 0x2AB0588 Offset: 0x2AB0588 VA: 0x2AB0588
	private void OnEnable() { }

	// RVA: 0x2AB0650 Offset: 0x2AB0650 VA: 0x2AB0650
	private void LateUpdate() { }

	// RVA: 0x2AB09F4 Offset: 0x2AB09F4 VA: 0x2AB09F4 Slot: 4
	public void SetPointPos(Vector3 start, Vector3 end) { }

	// RVA: 0x2AB0A58 Offset: 0x2AB0A58 VA: 0x2AB0A58
	public void SetMaxDroop(float length) { }

	// RVA: 0x2AB0654 Offset: 0x2AB0654 VA: 0x2AB0654
	private void DrawBezier() { }

	// RVA: 0x2AB0A64 Offset: 0x2AB0A64 VA: 0x2AB0A64
	public Vector3 Lerp(float t, bool returnWorldPos = true) { }

	// RVA: 0x2AB0AA8 Offset: 0x2AB0AA8 VA: 0x2AB0AA8
	public void ScaleLineWidth(float scale) { }

	// RVA: 0x2AB0C30 Offset: 0x2AB0C30 VA: 0x2AB0C30
	public void ScaleLineAlpha(float t) { }

	// RVA: 0x2AB0E68 Offset: 0x2AB0E68 VA: 0x2AB0E68
	public void .ctor() { }
}
