// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudStormBuffProgressController : UIBaseController // TypeDefIndex: 13660
{

	// Fields
	protected UIHudStormBuffProgressView m_View; // 0xB0
	private float m_EndTimeSec; // 0xB8
	private float m_DurationSec; // 0xBC
	private VisualInstanceHolder m_UIFXHolder1; // 0xC0
	private VisualInstanceHolder m_UIFXHolder2; // 0xC8
	private VisualInstanceHolder m_UIFXHolder3; // 0xD0
	private uint m_FlyDelayCallId; // 0xD8
	private TweenPosition m_FlyTween; // 0xE0
	private Action m_OnFlyFinished; // 0xE8
	private const float FlyDurationSec = 0.5;

	// Methods

	// RVA: 0x65D5FB0 Offset: 0x65D5FB0 VA: 0x65D5FB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x65D6054 Offset: 0x65D6054 VA: 0x65D6054 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x65D637C Offset: 0x65D637C VA: 0x65D637C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x65D656C Offset: 0x65D656C VA: 0x65D656C
	public void FlyToBuffAfterDelay(float delaySec, Action onFlyFinished) { }

	// RVA: 0x65D6720 Offset: 0x65D6720 VA: 0x65D6720
	private void StartFlyToBuff() { }

	// RVA: 0x65D6924 Offset: 0x65D6924 VA: 0x65D6924
	private void OnFlyFinished() { }

	// RVA: 0x65D6A30 Offset: 0x65D6A30 VA: 0x65D6A30
	private void PlayVFX() { }

	// RVA: 0x65D6D0C Offset: 0x65D6D0C VA: 0x65D6D0C
	public void SetTime(float endTimeSec, float durationSec) { }

	// RVA: 0x65D6D8C Offset: 0x65D6D8C VA: 0x65D6D8C
	private void Update() { }

	// RVA: 0x65D61DC Offset: 0x65D61DC VA: 0x65D61DC
	private void UpdateProgress() { }

	// RVA: 0x65D6DE4 Offset: 0x65D6DE4 VA: 0x65D6DE4
	public void .ctor() { }

	// RVA: 0x65D6E6C Offset: 0x65D6E6C VA: 0x65D6E6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x65D6E74 Offset: 0x65D6E74 VA: 0x65D6E74
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
