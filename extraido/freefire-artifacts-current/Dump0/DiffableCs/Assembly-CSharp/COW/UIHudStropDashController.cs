// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudStropDashController : UIHudButtonBaseController // TypeDefIndex: 22083
{

	// Fields
	public const string BUTTON_MAPPING_NAME = "StropDash";
	private UIHudStropDashView m_View; // 0xB8
	private float m_DashTotalTime; // 0xC0
	private float m_DashRemainTime; // 0xC4
	private uint m_RemainTimes; // 0xC8

	// Methods

	// RVA: 0x391926C Offset: 0x391926C VA: 0x391926C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3919318 Offset: 0x3919318 VA: 0x3919318 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x39193A0 Offset: 0x39193A0 VA: 0x39193A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3919708 Offset: 0x3919708 VA: 0x3919708
	private void OnBtnCoolDownClick() { }

	// RVA: 0x3919890 Offset: 0x3919890 VA: 0x3919890
	private void Update() { }

	// RVA: 0x3919E90 Offset: 0x3919E90 VA: 0x3919E90
	private void RefreshDashBuff(float duration) { }

	// RVA: 0x3919F04 Offset: 0x3919F04 VA: 0x3919F04
	private void ResetDashTime(bool isUsing) { }

	// RVA: 0x3919F6C Offset: 0x3919F6C VA: 0x3919F6C
	private void OnChangeCancelVisible(UiGrenadeCrosshairFireContext ctx) { }

	// RVA: 0x391A018 Offset: 0x391A018 VA: 0x391A018 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x391A118 Offset: 0x391A118 VA: 0x391A118
	public void .ctor() { }

	// RVA: 0x391A18C Offset: 0x391A18C VA: 0x391A18C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x391A194 Offset: 0x391A194 VA: 0x391A194
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
