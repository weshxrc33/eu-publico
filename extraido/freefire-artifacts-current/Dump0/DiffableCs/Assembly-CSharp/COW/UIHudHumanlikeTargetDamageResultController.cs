// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudHumanlikeTargetDamageResultController : UIBaseController // TypeDefIndex: 19317
{

	// Fields
	private UIHudHumanlikeTargetDamageResultView m_View; // 0xB0
	private float m_BeginDamageTime; // 0xB8
	private float m_LastDamageTime; // 0xBC
	private float m_DamageResetTime; // 0xC0
	private bool m_IsFirstHit; // 0xC4
	private uint m_TotalEffectDamage; // 0xC8
	private uint m_RealDamageVal; // 0xCC
	private uint m_ShieldVal; // 0xD0
	private uint m_HeadShotVal; // 0xD4
	private uint m_BodyShotVal; // 0xD8
	private uint m_LimbShotVal; // 0xDC
	private float m_FirstDamageTime; // 0xE0
	private bool m_CanBeKilled; // 0xE4
	private uint m_beDamagerPlayerId; // 0xE8

	// Methods

	// RVA: 0x2B4FC50 Offset: 0x2B4FC50 VA: 0x2B4FC50
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B4FCFC Offset: 0x2B4FCFC VA: 0x2B4FCFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B50244 Offset: 0x2B50244 VA: 0x2B50244
	private void OnCloseDamageResult() { }

	// RVA: 0x2B502B8 Offset: 0x2B502B8 VA: 0x2B502B8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2B504C8 Offset: 0x2B504C8 VA: 0x2B504C8
	private void OnCloseBtnClick() { }

	// RVA: 0x2B5053C Offset: 0x2B5053C VA: 0x2B5053C
	private void OnHumanTargetHumanBecameInVisible(uint playerId) { }

	// RVA: 0x2B505D0 Offset: 0x2B505D0 VA: 0x2B505D0
	private void OnLocalPlayerZoneChanged(int zoneType) { }

	// RVA: 0x2B5064C Offset: 0x2B5064C VA: 0x2B5064C
	public void UpdateData(Player_TrainingHumanTarget player, FIDHDOHBNGM t, uint realDamage, uint shieldDamage) { }

	// RVA: 0x2B50B48 Offset: 0x2B50B48 VA: 0x2B50B48
	private void UpdateVal(float dura) { }

	// RVA: 0x2B50A04 Offset: 0x2B50A04 VA: 0x2B50A04
	private void ClearAllData() { }

	// RVA: 0x2B50D24 Offset: 0x2B50D24 VA: 0x2B50D24
	private void OnTrainTargetDead() { }

	// RVA: 0x2B50E3C Offset: 0x2B50E3C VA: 0x2B50E3C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B50F34 Offset: 0x2B50F34 VA: 0x2B50F34
	public void .ctor() { }

	// RVA: 0x2B50FC0 Offset: 0x2B50FC0 VA: 0x2B50FC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B50FC8 Offset: 0x2B50FC8 VA: 0x2B50FC8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2B50FD0 Offset: 0x2B50FD0 VA: 0x2B50FD0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
