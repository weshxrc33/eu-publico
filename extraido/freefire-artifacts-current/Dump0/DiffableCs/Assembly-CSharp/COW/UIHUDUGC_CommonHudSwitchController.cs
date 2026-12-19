// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_CommonHudSwitchController : UIHUDUGC_InternalHudController // TypeDefIndex: 19569
{

	// Fields
	private Dictionary<int, List<UIBaseController>> m_CommonHuds; // 0xC8
	private UGCCommonHudSwitchHudRepItem m_LogicComponent; // 0xD0
	private Dictionary<int, bool> m_CommonHudSwitchs; // 0xD8
	private Dictionary<int, Action> m_PropertyActions; // 0xE0

	// Methods

	// RVA: 0x2C402EC Offset: 0x2C402EC VA: 0x2C402EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C40398 Offset: 0x2C40398 VA: 0x2C40398 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C40450 Offset: 0x2C40450 VA: 0x2C40450 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C407C0 Offset: 0x2C407C0 VA: 0x2C407C0 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C40850 Offset: 0x2C40850 VA: 0x2C40850
	public void BindHud(UIHUDUGC_CommonHudSwitchController.ECommonHudType hudType, UIBaseController hud) { }

	// RVA: 0x2C40A78 Offset: 0x2C40A78 VA: 0x2C40A78
	private void SetHudVisibility(UIHUDUGC_CommonHudSwitchController.ECommonHudType hudType, bool show) { }

	// RVA: 0x2C40D20 Offset: 0x2C40D20 VA: 0x2C40D20
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2C40DA0 Offset: 0x2C40DA0 VA: 0x2C40DA0
	private void OnCrouchSwitchChanged(bool cur) { }

	// RVA: 0x2C40E10 Offset: 0x2C40E10 VA: 0x2C40E10
	private void OnCreepSwitchChanged(bool cur) { }

	// RVA: 0x2C40E80 Offset: 0x2C40E80 VA: 0x2C40E80
	private void OnJumpSwitchChanged(bool cur) { }

	// RVA: 0x2C40EF0 Offset: 0x2C40EF0 VA: 0x2C40EF0
	private void OnFireSwitchChanged(bool cur) { }

	// RVA: 0x2C40F60 Offset: 0x2C40F60 VA: 0x2C40F60
	private void OnMovingJoystickChanged(bool cur) { }

	// RVA: 0x2C410BC Offset: 0x2C410BC VA: 0x2C410BC
	private void OnTeammatesInfoChanged(bool cur) { }

	// RVA: 0x2C4112C Offset: 0x2C4112C VA: 0x2C4112C
	private void OnAttackGrenadeChanged(bool cur) { }

	// RVA: 0x2C4119C Offset: 0x2C4119C VA: 0x2C4119C
	private void OnDefenceGrenadeChanged(bool cur) { }

	// RVA: 0x2C4120C Offset: 0x2C4120C VA: 0x2C4120C
	private void OnSpeedUpChanged(bool cur) { }

	// RVA: 0x2C41350 Offset: 0x2C41350 VA: 0x2C41350
	public void .ctor() { }

	// RVA: 0x2C41484 Offset: 0x2C41484 VA: 0x2C41484
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2C4148C Offset: 0x2C4148C VA: 0x2C4148C
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C41494 Offset: 0x2C41494 VA: 0x2C41494
	public void <>iFixBaseProxy_DestroyEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECommonHudType // TypeDefIndex: 19568
{

	// Fields
	public int value__; // 0x0
	public const UIHUDUGC_CommonHudSwitchController.ECommonHudType Crouch = 0;
	public const UIHUDUGC_CommonHudSwitchController.ECommonHudType Creep = 1;
	public const UIHUDUGC_CommonHudSwitchController.ECommonHudType Jump = 2;
	public const UIHUDUGC_CommonHudSwitchController.ECommonHudType Fire = 3;
	public const UIHUDUGC_CommonHudSwitchController.ECommonHudType MovingJoystick = 4;
	public const UIHUDUGC_CommonHudSwitchController.ECommonHudType TeammatesInfo = 5;
	public const UIHUDUGC_CommonHudSwitchController.ECommonHudType AttackGrenade = 6;
	public const UIHUDUGC_CommonHudSwitchController.ECommonHudType DefenceGrenade = 7;
	public const UIHUDUGC_CommonHudSwitchController.ECommonHudType SpeedUp = 8;
}
