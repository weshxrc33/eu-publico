// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCallForReviveController : UIBaseController // TypeDefIndex: 21201
{

	// Fields
	private UIHudCallForReviveView m_View; // 0xB0
	private bool m_IsDuringCD; // 0xB8
	private float m_CDEndTime; // 0xBC
	private float m_CurrentCDTime; // 0xC0
	private float m_TotalCDTime; // 0xC4
	private Vector3 m_AutoEnemyMarkPos; // 0xC8

	// Methods

	// RVA: 0x345AE74 Offset: 0x345AE74 VA: 0x345AE74
	public static ResourceID GetResourceID() { }

	// RVA: 0x345AF20 Offset: 0x345AF20 VA: 0x345AF20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x345B358 Offset: 0x345B358 VA: 0x345B358 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x345B4F8 Offset: 0x345B4F8 VA: 0x345B4F8
	private void OnBtnActionClick() { }

	// RVA: 0x345BA88 Offset: 0x345BA88 VA: 0x345BA88
	private void OnCallForReviveEnterCD(float CD) { }

	// RVA: 0x345BBB8 Offset: 0x345BBB8 VA: 0x345BBB8
	private void Update() { }

	// RVA: 0x345B444 Offset: 0x345B444 VA: 0x345B444
	private void SetBtnClickable(bool enable) { }

	// RVA: 0x345BC80 Offset: 0x345BC80 VA: 0x345BC80
	private void OnAbandonLifeShow(UiHudAbandonlifeContext ctx) { }

	// RVA: 0x345BD24 Offset: 0x345BD24 VA: 0x345BD24
	private void OnLocalPlayerDead() { }

	// RVA: 0x345BD98 Offset: 0x345BD98 VA: 0x345BD98
	private void OnLocalPlayerRevive() { }

	// RVA: 0x345BE0C Offset: 0x345BE0C VA: 0x345BE0C
	private void OnAutoEnemyMarkUpdateMarkPos(UiAutoEnemyMarkUpdateMarkPosContext ctx) { }

	// RVA: 0x345B71C Offset: 0x345B71C VA: 0x345B71C
	private void RequestAutoEnemyMark() { }

	// RVA: 0x345BE84 Offset: 0x345BE84 VA: 0x345BE84
	public void .ctor() { }

	// RVA: 0x345BF48 Offset: 0x345BF48 VA: 0x345BF48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x345BF50 Offset: 0x345BF50 VA: 0x345BF50
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
