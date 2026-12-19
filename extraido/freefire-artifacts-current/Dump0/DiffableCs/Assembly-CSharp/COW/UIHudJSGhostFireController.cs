// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudJSGhostFireController : UIBaseController // TypeDefIndex: 17228
{

	// Fields
	private const float FireClickInterval = 0.5;
	private UIHudJSGhostFireView m_View; // 0xB0
	private float m_NextFireClickTime; // 0xB8
	private float m_AutoFireCDEndTime; // 0xBC
	private float m_AutoFireCDDuration; // 0xC0
	private bool m_AutoFireEnabled; // 0xC4

	// Methods

	// RVA: 0x2151120 Offset: 0x2151120 VA: 0x2151120
	public static ResourceID GetResourceID() { }

	// RVA: 0x21511D4 Offset: 0x21511D4 VA: 0x21511D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2151520 Offset: 0x2151520 VA: 0x2151520
	public void RefreshForDeadGhost() { }

	// RVA: 0x21515AC Offset: 0x21515AC VA: 0x21515AC
	public void ResetForEnterDeadGhost() { }

	// RVA: 0x2151644 Offset: 0x2151644 VA: 0x2151644 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x21517C4 Offset: 0x21517C4 VA: 0x21517C4
	private void Update() { }

	// RVA: 0x21514B4 Offset: 0x21514B4 VA: 0x21514B4
	private void RefreshView() { }

	// RVA: 0x2151954 Offset: 0x2151954 VA: 0x2151954
	private void UpdateCD() { }

	// RVA: 0x2151B64 Offset: 0x2151B64 VA: 0x2151B64
	private void SetReady(bool ready) { }

	// RVA: 0x2151C70 Offset: 0x2151C70 VA: 0x2151C70
	private void SetCDProgress(float fillAmount) { }

	// RVA: 0x2151F98 Offset: 0x2151F98 VA: 0x2151F98
	private bool UpdateAutoFireCD() { }

	// RVA: 0x2151D98 Offset: 0x2151D98 VA: 0x2151D98
	private void SetAutoFireCDProgress(float fillAmount, bool visible) { }

	// RVA: 0x2151ED4 Offset: 0x2151ED4 VA: 0x2151ED4
	private void StartAutoFireCD() { }

	// RVA: 0x21522D0 Offset: 0x21522D0 VA: 0x21522D0
	private void OnClickFire() { }

	// RVA: 0x2152060 Offset: 0x2152060 VA: 0x2152060
	private bool TryFire(bool isAuto) { }

	// RVA: 0x2152344 Offset: 0x2152344 VA: 0x2152344
	public void .ctor() { }

	// RVA: 0x21523CC Offset: 0x21523CC VA: 0x21523CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21523D4 Offset: 0x21523D4 VA: 0x21523D4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
