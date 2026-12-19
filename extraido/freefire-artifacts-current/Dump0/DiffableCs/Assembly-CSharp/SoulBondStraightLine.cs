// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
[RequireComponent]
public class SoulBondStraightLine : MonoBehaviour, ILinkTwoPointEffect // TypeDefIndex: 359
{

	// Fields
	[HideInInspector]
	public Transform CachedTransform; // 0x20
	private LineRenderer m_LineRenderer; // 0x28
	private List<Material> m_LinerendererMat; // 0x30
	private int m_ColorProperty; // 0x38
	private bool m_NeedSetLinerendererPosCount; // 0x3C
	private Vector3 m_StartPos; // 0x40
	private Vector3 m_EndPos; // 0x4C
	private Nullable<float> m_BaseWidthMultiplier; // 0x58
	private float m_LastWidthMultiplier; // 0x60
	private Nullable<float> m_LastAphaScale; // 0x64

	// Methods

	// RVA: 0x2AAFB78 Offset: 0x2AAFB78 VA: 0x2AAFB78
	private void Awake() { }

	// RVA: 0x2AAFC74 Offset: 0x2AAFC74 VA: 0x2AAFC74
	private void OnEnable() { }

	// RVA: 0x2AAFD24 Offset: 0x2AAFD24 VA: 0x2AAFD24
	private void LateUpdate() { }

	// RVA: 0x2AAFDA0 Offset: 0x2AAFDA0 VA: 0x2AAFDA0 Slot: 4
	public void SetPointPos(Vector3 start, Vector3 end) { }

	// RVA: 0x2AAFD28 Offset: 0x2AAFD28 VA: 0x2AAFD28
	private void DrawLine() { }

	// RVA: 0x2AAFDB0 Offset: 0x2AAFDB0 VA: 0x2AAFDB0
	public void ScaleLineWidth(float scale) { }

	// RVA: 0x2AAFF38 Offset: 0x2AAFF38 VA: 0x2AAFF38
	public void ScaleLineAlpha(float t) { }

	// RVA: 0x2AB0170 Offset: 0x2AB0170 VA: 0x2AB0170
	public void .ctor() { }
}
