// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Typewriter Effect")]
[RequireComponent]
public class TypewriterEffect : MonoBehaviour // TypeDefIndex: 41517
{

	// Fields
	public static TypewriterEffect current; // 0x0
	public int charsPerSecond; // 0x20
	public float fadeInTime; // 0x24
	public float delayOnPeriod; // 0x28
	public float delayOnNewLine; // 0x2C
	public UIScrollView scrollView; // 0x30
	public bool keepFullDimensions; // 0x38
	public List<EventDelegate> onFinished; // 0x40
	private UILabel mLabel; // 0x48
	private string mFullText; // 0x50
	private int mCurrentOffset; // 0x58
	private float mNextChar; // 0x5C
	private bool mReset; // 0x60
	private bool mActive; // 0x61
	private BetterList<TypewriterEffect.FadeEntry> mFade; // 0x68

	// Properties
	public bool isActive { get; }

	// Methods

	// RVA: 0x13D7CB4 Offset: 0x13D7CB4 VA: 0x13D7CB4
	public bool get_isActive() { }

	// RVA: 0x13D7CBC Offset: 0x13D7CBC VA: 0x13D7CBC
	public void SetTargetDuration(float duration) { }

	// RVA: 0x13D7DC0 Offset: 0x13D7DC0 VA: 0x13D7DC0
	private int CalculateCharsPerSecond(string text, float targetTime, float periodDelay, float newLineDelay) { }

	// RVA: 0x13D8018 Offset: 0x13D8018 VA: 0x13D8018
	public void ResetToBeginning() { }

	// RVA: 0x13D8BB0 Offset: 0x13D8BB0 VA: 0x13D8BB0
	public void ResetToBeginningWithNewContent() { }

	// RVA: 0x13D8048 Offset: 0x13D8048 VA: 0x13D8048
	public void Finish() { }

	// RVA: 0x13D8BE4 Offset: 0x13D8BE4 VA: 0x13D8BE4
	private void OnEnable() { }

	// RVA: 0x13D8BF0 Offset: 0x13D8BF0 VA: 0x13D8BF0
	private void OnDisable() { }

	// RVA: 0x13D81CC Offset: 0x13D81CC VA: 0x13D81CC
	private void Update() { }

	// RVA: 0x13D8BF4 Offset: 0x13D8BF4 VA: 0x13D8BF4
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private struct FadeEntry // TypeDefIndex: 41516
{

	// Fields
	public int index; // 0x0
	public string text; // 0x8
	public float alpha; // 0x10
}
