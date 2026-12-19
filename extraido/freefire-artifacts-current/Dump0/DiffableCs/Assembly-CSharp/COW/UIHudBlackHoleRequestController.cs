// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBlackHoleRequestController : UIBaseController // TypeDefIndex: 21150
{

	// Fields
	private const float RequestResendInterval = 0.5;
	private UIHudBlackHoleRequest_NB2RE_GPView m_View; // 0xB0
	private uint m_TargetBlackHoleID; // 0xB8
	private float m_NextRequestAllowedTime; // 0xBC

	// Methods

	// RVA: 0x3411550 Offset: 0x3411550 VA: 0x3411550
	public static ResourceID GetResourceID() { }

	// RVA: 0x3411604 Offset: 0x3411604 VA: 0x3411604 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3411B24 Offset: 0x3411B24 VA: 0x3411B24 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3411B90 Offset: 0x3411B90 VA: 0x3411B90
	public void SetTarget(uint blackHoleObjID) { }

	// RVA: 0x3411C84 Offset: 0x3411C84 VA: 0x3411C84
	public void ClearTarget() { }

	// RVA: 0x3411E38 Offset: 0x3411E38 VA: 0x3411E38
	private void OnInteractBtnVisibleChange(bool visible) { }

	// RVA: 0x34119A8 Offset: 0x34119A8 VA: 0x34119A8
	private void RefreshInteractConflict() { }

	// RVA: 0x3411EA0 Offset: 0x3411EA0 VA: 0x3411EA0
	private float GetCooldownRemainSec() { }

	// RVA: 0x3411D08 Offset: 0x3411D08 VA: 0x3411D08
	private void RefreshCooldown() { }

	// RVA: 0x341192C Offset: 0x341192C VA: 0x341192C
	private void SetCooldownVisible(bool visible) { }

	// RVA: 0x3412020 Offset: 0x3412020 VA: 0x3412020
	private void Update() { }

	// RVA: 0x3412094 Offset: 0x3412094 VA: 0x3412094
	private void OnRequestBtnClick() { }

	// RVA: 0x3412224 Offset: 0x3412224 VA: 0x3412224
	public void .ctor() { }

	// RVA: 0x34122AC Offset: 0x34122AC VA: 0x34122AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34122B4 Offset: 0x34122B4 VA: 0x34122B4
	public void <>iFixBaseProxy_OnUIReInit() { }
}
