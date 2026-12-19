// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
public class UITextureClipper : MonoBehaviour // TypeDefIndex: 41509
{

	// Fields
	public static bool s_isValid; // 0x0
	private UITexture m_UITex; // 0x20
	private UIPanel m_panel; // 0x28
	private Vector4 m_lastClipRange; // 0x30
	private Vector3 m_lastPos; // 0x40
	private Quaternion m_lastRot; // 0x4C
	private Vector3 m_lastScale; // 0x5C
	private Rect m_lastUVRect; // 0x68
	private float m_lastFinalAlpha; // 0x78
	private List<Vector2> m_worldPosOffestList; // 0x80
	private Vector2[] m_texBound; // 0x88
	private List<Vector2> m_boundList; // 0x90
	private List<Vector2> m_inputPosList; // 0x98
	private List<Vector2> m_outputPosList; // 0xA0

	// Methods

	// RVA: 0x13D3384 Offset: 0x13D3384 VA: 0x13D3384
	private void OnEnable() { }

	// RVA: 0x13D354C Offset: 0x13D354C VA: 0x13D354C
	private void OnDisable() { }

	// RVA: 0x13D374C Offset: 0x13D374C VA: 0x13D374C
	private void LateUpdate() { }

	// RVA: 0x13D3C2C Offset: 0x13D3C2C VA: 0x13D3C2C
	private void OnFill() { }

	// RVA: 0x13D43E8 Offset: 0x13D43E8 VA: 0x13D43E8
	private bool IsOutside(Vector2 p) { }

	// RVA: 0x13D44DC Offset: 0x13D44DC VA: 0x13D44DC
	private void CalculateVertices(Vector2 bound1, Vector2 bound2) { }

	// RVA: 0x13D48E0 Offset: 0x13D48E0 VA: 0x13D48E0
	private Vector2 Intersect(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4) { }

	// RVA: 0x13D4938 Offset: 0x13D4938 VA: 0x13D4938
	public void .ctor() { }

	// RVA: 0x13D4CF4 Offset: 0x13D4CF4 VA: 0x13D4CF4
	private static void .cctor() { }
}
