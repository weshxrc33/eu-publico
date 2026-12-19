// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisLeftPrizeNumberItemController : UIBaseController // TypeDefIndex: 17118
{

	// Fields
	public const float ROLL_DURATION = 0.32;
	public const float ROLL_DELAY_INTERVAL = 0.05;
	public const float HIGHLIGHT_DURATION = 0.15;
	private const float ROLL_OFFSET_Y = 30;
	private const float HIGHLIGHT_BRIGHTNESS = 1.25;
	private UIGachaIchisLeftPrizeNumberItemView m_View; // 0xB0
	private int m_CurrentDigit; // 0xB8
	private int m_TargetDigit; // 0xBC
	private float m_RollDelay; // 0xC0
	private float m_RollElapsed; // 0xC4
	private float m_HighlightElapsed; // 0xC8
	private bool m_IsRolling; // 0xCC
	private bool m_IsHighlighting; // 0xCD
	private bool m_LabelStateCached; // 0xCE
	private Vector3 m_NumberBaseLocalPosition; // 0xD0
	private Vector3 m_ChangeBaseLocalPosition; // 0xDC
	private Color m_NumberBaseColor; // 0xE8
	private Color m_ChangeBaseColor; // 0xF8

	// Methods

	// RVA: 0x20B69A8 Offset: 0x20B69A8 VA: 0x20B69A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x20B6A5C Offset: 0x20B6A5C VA: 0x20B6A5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20B6F4C Offset: 0x20B6F4C VA: 0x20B6F4C Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(1)]
	// RVA: 0x20B705C Offset: 0x20B705C VA: 0x20B705C
	public void SetDigit(int digit) { }

	// RVA: 0x20B7398 Offset: 0x20B7398 VA: 0x20B7398
	public void SetDigitImmediate(int digit) { }

	[IDTag(0)]
	// RVA: 0x20B70D0 Offset: 0x20B70D0 VA: 0x20B70D0
	public void SetDigit(int digit, float delay, bool animate) { }

	// RVA: 0x20B76C0 Offset: 0x20B76C0 VA: 0x20B76C0
	public void SetText(string text) { }

	// RVA: 0x20B788C Offset: 0x20B788C VA: 0x20B788C
	public int GetCurrentDigit() { }

	// RVA: 0x20B78EC Offset: 0x20B78EC VA: 0x20B78EC
	private void Update() { }

	// RVA: 0x20B7988 Offset: 0x20B7988 VA: 0x20B7988
	private void UpdateRollAnimation(float deltaTime) { }

	// RVA: 0x20B7DE8 Offset: 0x20B7DE8 VA: 0x20B7DE8
	private void FinishRollAnimation() { }

	// RVA: 0x20B7C2C Offset: 0x20B7C2C VA: 0x20B7C2C
	private void UpdateHighlightAnimation(float deltaTime) { }

	// RVA: 0x20B740C Offset: 0x20B740C VA: 0x20B740C
	private void SetDigitImmediateInternal(int digit) { }

	// RVA: 0x20B6FF8 Offset: 0x20B6FF8 VA: 0x20B6FF8
	private void StopDigitAnimation() { }

	// RVA: 0x20B6BF4 Offset: 0x20B6BF4 VA: 0x20B6BF4
	private void CacheLabelState() { }

	// RVA: 0x20B6DA0 Offset: 0x20B6DA0 VA: 0x20B6DA0
	private void ResetLabelState() { }

	// RVA: 0x20B7508 Offset: 0x20B7508 VA: 0x20B7508
	private void ApplyLabelState(UILabel label, Color baseColor, float alpha, float brightness, Vector3 localPosition) { }

	// RVA: 0x20B7FFC Offset: 0x20B7FFC VA: 0x20B7FFC
	public void .ctor() { }

	// RVA: 0x20B808C Offset: 0x20B808C VA: 0x20B808C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20B8094 Offset: 0x20B8094 VA: 0x20B8094
	public void <>iFixBaseProxy_OnUIDestory() { }
}
