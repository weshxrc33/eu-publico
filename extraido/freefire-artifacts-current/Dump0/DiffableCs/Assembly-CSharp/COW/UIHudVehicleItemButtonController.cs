// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal abstract class UIHudVehicleItemButtonController : UIHudButtonBaseController // TypeDefIndex: 22253
{

	// Fields
	protected UISprite m_CDProgress; // 0xB8
	protected GameObject m_CDMask; // 0xC0
	protected UISprite m_EffectingProgress; // 0xC8
	protected CKDLPOMNIAL m_TargetSlot; // 0xD0
	protected float m_CdEndTime; // 0xD4
	private float m_CdTime; // 0xD8
	private float m_LeftTime; // 0xDC
	protected Vehicle m_Vehicle; // 0xE0
	protected IEOBEDCFOGJ m_Inv; // 0xE8

	// Properties
	protected bool IsInCd { get; }

	// Methods

	// RVA: 0x39D1A38 Offset: 0x39D1A38 VA: 0x39D1A38 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39D2BB4 Offset: 0x39D2BB4 VA: 0x39D2BB4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39D308C Offset: 0x39D308C VA: 0x39D308C Slot: 60
	protected virtual void OnPlayerGetOnVehicle(uint playerId) { }

	// RVA: 0x39DD364 Offset: 0x39DD364 VA: 0x39DD364 Slot: 61
	protected virtual void OnPlayerGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x39DD480 Offset: 0x39DD480 VA: 0x39DD480
	protected void OnLocalVehicleEquipChange(LevelVehicle ctx) { }

	// RVA: 0x39DD4EC Offset: 0x39DD4EC VA: 0x39DD4EC
	protected void OnLocalVehicleUseItem(IEOBEDCFOGJ ctx) { }

	[IDTag(1)]
	// RVA: 0x39D2E88 Offset: 0x39D2E88 VA: 0x39D2E88
	protected void CheckAndUpdateVisibility() { }

	[IDTag(0)]
	// RVA: 0x39D50EC Offset: 0x39D50EC VA: 0x39D50EC
	protected void CheckAndUpdateVisibility(LevelVehicle veh) { }

	// RVA: 0x39D32B0 Offset: 0x39D32B0 VA: 0x39D32B0 Slot: 62
	protected virtual bool ShouldHide() { }

	// RVA: 0x39DD58C Offset: 0x39DD58C VA: 0x39DD58C Slot: 63
	protected virtual void Update() { }

	// RVA: 0x39DD818 Offset: 0x39DD818 VA: 0x39DD818 Slot: 64
	protected virtual void UpdateCd(IEOBEDCFOGJ item) { }

	// RVA: 0x39DD9E4 Offset: 0x39DD9E4 VA: 0x39DD9E4
	protected bool get_IsInCd() { }

	// RVA: 0x39DDAA0 Offset: 0x39DDAA0 VA: 0x39DDAA0 Slot: 65
	protected virtual float GetEffectingTime() { }

	// RVA: 0x39DDC90 Offset: 0x39DDC90 VA: 0x39DDC90 Slot: 66
	protected virtual float GetEffectingTimeLeft() { }

	// RVA: 0x39DDB88 Offset: 0x39DDB88 VA: 0x39DDB88
	protected IEOBEDCFOGJ GetInv() { }

	// RVA: 0x39D1DA0 Offset: 0x39D1DA0 VA: 0x39D1DA0
	protected void .ctor() { }

	// RVA: 0x39DDD78 Offset: 0x39DDD78 VA: 0x39DDD78
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39DDD80 Offset: 0x39DDD80 VA: 0x39DDD80
	public void <>iFixBaseProxy_OnUIDestory() { }
}
