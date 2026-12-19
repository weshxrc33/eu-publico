// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCommonHudSwitchHudRepItem // TypeDefIndex: 13957
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1044000;
	public const int PROP_ID_CROUCHSWITCH = -1044001;
	public const int PROP_ID_CREEPSWITCH = -1044002;
	public const int PROP_ID_JUMPSWITCH = -1044003;
	public const int PROP_ID_FIRESWITCH = -1044004;
	public const int PROP_ID_MOVINGJOYSTICKSWITCH = -1044005;
	public const int PROP_ID_TEAMMATESINFOSWITCH = -1044006;
	public const int PROP_ID_ATTACKGRENADESWITCH = -1044007;
	public const int PROP_ID_DEFENCEGRENADESWITCH = -1044008;
	public const int PROP_ID_SPEEDUPSWITCH = -1044009;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnCrouchSwitchChangeEvent; // 0x20
	public Action<bool> OnCreepSwitchChangeEvent; // 0x28
	public Action<bool> OnJumpSwitchChangeEvent; // 0x30
	public Action<bool> OnFireSwitchChangeEvent; // 0x38
	public Action<bool> OnMovingJoystickSwitchChangeEvent; // 0x40
	public Action<bool> OnTeammatesInfoSwitchChangeEvent; // 0x48
	public Action<bool> OnAttackGrenadeSwitchChangeEvent; // 0x50
	public Action<bool> OnDefenceGrenadeSwitchChangeEvent; // 0x58
	public Action<bool> OnSpeedupSwitchChangeEvent; // 0x60
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x68
	[CompilerGenerated]
	private bool <CrouchSwitch>k__BackingField; // 0x69
	[CompilerGenerated]
	private bool <CreepSwitch>k__BackingField; // 0x6A
	[CompilerGenerated]
	private bool <JumpSwitch>k__BackingField; // 0x6B
	[CompilerGenerated]
	private bool <FireSwitch>k__BackingField; // 0x6C
	[CompilerGenerated]
	private bool <MovingJoystickSwitch>k__BackingField; // 0x6D
	[CompilerGenerated]
	private bool <TeammatesInfoSwitch>k__BackingField; // 0x6E
	[CompilerGenerated]
	private bool <AttackGrenadeSwitch>k__BackingField; // 0x6F
	[CompilerGenerated]
	private bool <DefenceGrenadeSwitch>k__BackingField; // 0x70
	[CompilerGenerated]
	private bool <SpeedupSwitch>k__BackingField; // 0x71
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public bool OpenState { get; set; }
	public bool CrouchSwitch { get; set; }
	public bool CreepSwitch { get; set; }
	public bool JumpSwitch { get; set; }
	public bool FireSwitch { get; set; }
	public bool MovingJoystickSwitch { get; set; }
	public bool TeammatesInfoSwitch { get; set; }
	public bool AttackGrenadeSwitch { get; set; }
	public bool DefenceGrenadeSwitch { get; set; }
	public bool SpeedupSwitch { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC4D38 Offset: 0x6FC4D38 VA: 0x6FC4D38
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6FC4D40 Offset: 0x6FC4D40 VA: 0x6FC4D40
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC4D48 Offset: 0x6FC4D48 VA: 0x6FC4D48
	public bool get_CrouchSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FC4D50 Offset: 0x6FC4D50 VA: 0x6FC4D50
	private void set_CrouchSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC4D58 Offset: 0x6FC4D58 VA: 0x6FC4D58
	public bool get_CreepSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FC4D60 Offset: 0x6FC4D60 VA: 0x6FC4D60
	private void set_CreepSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC4D68 Offset: 0x6FC4D68 VA: 0x6FC4D68
	public bool get_JumpSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FC4D70 Offset: 0x6FC4D70 VA: 0x6FC4D70
	private void set_JumpSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC4D78 Offset: 0x6FC4D78 VA: 0x6FC4D78
	public bool get_FireSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FC4D80 Offset: 0x6FC4D80 VA: 0x6FC4D80
	private void set_FireSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC4D88 Offset: 0x6FC4D88 VA: 0x6FC4D88
	public bool get_MovingJoystickSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FC4D90 Offset: 0x6FC4D90 VA: 0x6FC4D90
	private void set_MovingJoystickSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC4D98 Offset: 0x6FC4D98 VA: 0x6FC4D98
	public bool get_TeammatesInfoSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FC4DA0 Offset: 0x6FC4DA0 VA: 0x6FC4DA0
	private void set_TeammatesInfoSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC4DA8 Offset: 0x6FC4DA8 VA: 0x6FC4DA8
	public bool get_AttackGrenadeSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FC4DB0 Offset: 0x6FC4DB0 VA: 0x6FC4DB0
	private void set_AttackGrenadeSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC4DB8 Offset: 0x6FC4DB8 VA: 0x6FC4DB8
	public bool get_DefenceGrenadeSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FC4DC0 Offset: 0x6FC4DC0 VA: 0x6FC4DC0
	private void set_DefenceGrenadeSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC4DC8 Offset: 0x6FC4DC8 VA: 0x6FC4DC8
	public bool get_SpeedupSwitch() { }

	[CompilerGenerated]
	// RVA: 0x6FC4DD0 Offset: 0x6FC4DD0 VA: 0x6FC4DD0
	private void set_SpeedupSwitch(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC4DD8 Offset: 0x6FC4DD8 VA: 0x6FC4DD8
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC4DE0 Offset: 0x6FC4DE0 VA: 0x6FC4DE0
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC4DE8 Offset: 0x6FC4DE8 VA: 0x6FC4DE8
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC5098 Offset: 0x6FC5098 VA: 0x6FC5098
	public void OnDestroy() { }

	// RVA: 0x6FC5220 Offset: 0x6FC5220 VA: 0x6FC5220
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
