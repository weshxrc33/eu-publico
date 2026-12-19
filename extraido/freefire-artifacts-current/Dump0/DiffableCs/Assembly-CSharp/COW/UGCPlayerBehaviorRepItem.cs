// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPlayerBehaviorRepItem // TypeDefIndex: 14081
{

	// Fields
	public const int PROP_ID_MOVEMENTSTATUS = -338000;
	public const int PROP_ID_SPRINTSTATUS = -338001;
	public const int PROP_ID_ATTACKSTATUS = -338002;
	public const int PROP_ID_JUMPSTATUS = -338003;
	public const int PROP_ID_CLIMBSTATUS = -338004;
	public const int PROP_ID_GETONASDRIVERSTATUS = -338005;
	public const int PROP_ID_GETONASPASSENGERSTATUS = -338006;
	public const int PROP_ID_GETOFFVEHICLESTATUS = -338007;
	public const int PROP_ID_DRIVINGSTATUS = -338008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnMovementStatusChangeEvent; // 0x18
	public Action<int> OnSprintStatusChangeEvent; // 0x20
	public Action<int> OnAttackStatusChangeEvent; // 0x28
	public Action<int> OnJumpStatusChangeEvent; // 0x30
	public Action<int> OnClimbStatusChangeEvent; // 0x38
	public Action<int> OnGetOnAsDriverStatusChangeEvent; // 0x40
	public Action<int> OnGetOnAsPassengerStatusChangeEvent; // 0x48
	public Action<int> OnGetOffVehicleStatusChangeEvent; // 0x50
	public Action<int> OnDrivingStatusChangeEvent; // 0x58
	[CompilerGenerated]
	private int <MovementStatus>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <SprintStatus>k__BackingField; // 0x64
	[CompilerGenerated]
	private int <AttackStatus>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <JumpStatus>k__BackingField; // 0x6C
	[CompilerGenerated]
	private int <ClimbStatus>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <GetOnAsDriverStatus>k__BackingField; // 0x74
	[CompilerGenerated]
	private int <GetOnAsPassengerStatus>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <GetOffVehicleStatus>k__BackingField; // 0x7C
	[CompilerGenerated]
	private int <DrivingStatus>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x88

	// Properties
	public int MovementStatus { get; set; }
	public int SprintStatus { get; set; }
	public int AttackStatus { get; set; }
	public int JumpStatus { get; set; }
	public int ClimbStatus { get; set; }
	public int GetOnAsDriverStatus { get; set; }
	public int GetOnAsPassengerStatus { get; set; }
	public int GetOffVehicleStatus { get; set; }
	public int DrivingStatus { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777DF50 Offset: 0x777DF50 VA: 0x777DF50
	public int get_MovementStatus() { }

	[CompilerGenerated]
	// RVA: 0x777DF58 Offset: 0x777DF58 VA: 0x777DF58
	private void set_MovementStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777DF60 Offset: 0x777DF60 VA: 0x777DF60
	public int get_SprintStatus() { }

	[CompilerGenerated]
	// RVA: 0x777DF68 Offset: 0x777DF68 VA: 0x777DF68
	private void set_SprintStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777DF70 Offset: 0x777DF70 VA: 0x777DF70
	public int get_AttackStatus() { }

	[CompilerGenerated]
	// RVA: 0x777DF78 Offset: 0x777DF78 VA: 0x777DF78
	private void set_AttackStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777DF80 Offset: 0x777DF80 VA: 0x777DF80
	public int get_JumpStatus() { }

	[CompilerGenerated]
	// RVA: 0x777DF88 Offset: 0x777DF88 VA: 0x777DF88
	private void set_JumpStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777DF90 Offset: 0x777DF90 VA: 0x777DF90
	public int get_ClimbStatus() { }

	[CompilerGenerated]
	// RVA: 0x777DF98 Offset: 0x777DF98 VA: 0x777DF98
	private void set_ClimbStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777DFA0 Offset: 0x777DFA0 VA: 0x777DFA0
	public int get_GetOnAsDriverStatus() { }

	[CompilerGenerated]
	// RVA: 0x777DFA8 Offset: 0x777DFA8 VA: 0x777DFA8
	private void set_GetOnAsDriverStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777DFB0 Offset: 0x777DFB0 VA: 0x777DFB0
	public int get_GetOnAsPassengerStatus() { }

	[CompilerGenerated]
	// RVA: 0x777DFB8 Offset: 0x777DFB8 VA: 0x777DFB8
	private void set_GetOnAsPassengerStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777DFC0 Offset: 0x777DFC0 VA: 0x777DFC0
	public int get_GetOffVehicleStatus() { }

	[CompilerGenerated]
	// RVA: 0x777DFC8 Offset: 0x777DFC8 VA: 0x777DFC8
	private void set_GetOffVehicleStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777DFD0 Offset: 0x777DFD0 VA: 0x777DFD0
	public int get_DrivingStatus() { }

	[CompilerGenerated]
	// RVA: 0x777DFD8 Offset: 0x777DFD8 VA: 0x777DFD8
	private void set_DrivingStatus(int value) { }

	[CompilerGenerated]
	// RVA: 0x777DFE0 Offset: 0x777DFE0 VA: 0x777DFE0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777DFE8 Offset: 0x777DFE8 VA: 0x777DFE8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777DFF0 Offset: 0x777DFF0 VA: 0x777DFF0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777E27C Offset: 0x777E27C VA: 0x777E27C
	public void OnDestroy() { }

	// RVA: 0x777E3F4 Offset: 0x777E3F4 VA: 0x777E3F4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
