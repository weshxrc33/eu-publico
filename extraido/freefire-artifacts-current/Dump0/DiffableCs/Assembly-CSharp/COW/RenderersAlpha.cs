// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RenderersAlpha : MonoBehaviour // TypeDefIndex: 13823
{

	// Fields
	[SerializeField]
	[Range(0, 1)]
	private float m_Alpha; // 0x20
	private List<Renderer> m_Renderers; // 0x28
	private readonly List<int> m_ColorPropertyIDs; // 0x30
	private Dictionary<Renderer, float> m_DefaultAlphaValue; // 0x38

	// Methods

	// RVA: 0x6A30320 Offset: 0x6A30320 VA: 0x6A30320
	private void Awake() { }

	// RVA: 0x6A303D4 Offset: 0x6A303D4 VA: 0x6A303D4
	public void SetAlpha(float alpha) { }

	// RVA: 0x6A30820 Offset: 0x6A30820 VA: 0x6A30820
	public void .ctor() { }
}
