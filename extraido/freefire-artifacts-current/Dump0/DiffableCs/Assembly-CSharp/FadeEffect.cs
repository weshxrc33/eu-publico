// Dll : Assembly-CSharp.dll
// Namespace: 
public class FadeEffect : MonoBehaviour // TypeDefIndex: 231
{

	// Fields
	public Renderer Render; // 0x20
	public bool ContinueFromCurrentAlpha; // 0x28
	private FadeEffect.FadeState m_CurState; // 0x2C
	private Action m_CallBack; // 0x30
	private Material m_CachedMat; // 0x38
	private Color m_StartColor; // 0x40
	private float m_StartAlpha; // 0x50
	private float m_CurAlpha; // 0x54
	private float m_Duration; // 0x58
	private float m_Time; // 0x5C
	private bool m_FadeStarted; // 0x60

	// Methods

	// RVA: 0x155DCE0 Offset: 0x155DCE0 VA: 0x155DCE0
	private void Awake() { }

	// RVA: 0x155DF10 Offset: 0x155DF10 VA: 0x155DF10
	public void Fade(FadeEffect.FadeState state, float duration, Action callBack) { }

	// RVA: 0x155E06C Offset: 0x155E06C VA: 0x155E06C
	private float GetContinuationAlpha(FadeEffect.FadeState nextState) { }

	// RVA: 0x155E2D8 Offset: 0x155E2D8 VA: 0x155E2D8
	private void Update() { }

	// RVA: 0x155E210 Offset: 0x155E210 VA: 0x155E210
	private void ApplyCurrentAlpha() { }

	// RVA: 0x155E36C Offset: 0x155E36C VA: 0x155E36C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FadeState // TypeDefIndex: 230
{

	// Fields
	public int value__; // 0x0
	public const FadeEffect.FadeState Stay = 0;
	public const FadeEffect.FadeState FadeIn = 1;
	public const FadeEffect.FadeState FadeOut = 2;
}
