// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal interface ONIFEDDFOOH // TypeDefIndex: 36811
{

	// Properties
	public abstract HMGPJFPFGNN HMGPJFPFGNN { get; }
	public abstract FDAJGPHKDCE FLBNHDILJHD { get; }
	public abstract Player DNBNNJBNHOJ { get; }

	// Methods

	//  Slot: 0
	public abstract List<Vector3> GetBoundingBoxList();

	//  Slot: 1
	public abstract GameObject GetGameObject();

	//  Slot: 2
	public abstract HMGPJFPFGNN get_PlayerID();

	//  Slot: 3
	public abstract bool IsInVehicle();

	//  Slot: 4
	public abstract Vehicle VehicleIAmIn();

	//  Slot: 5
	public abstract bool IsPassengerInVehicleCanFire();

	//  Slot: 6
	public abstract bool IsVehicleSupportDriverWeaponFire();

	//  Slot: 7
	public abstract bool IsOnStrop();

	//  Slot: 8
	public abstract bool IsOnChair();

	//  Slot: 9
	public abstract bool IsInCatapult();

	//  Slot: 10
	public abstract bool IsOnGrapplingHook();

	//  Slot: 11
	public abstract bool IsOnHook();

	//  Slot: 12
	public abstract bool IsOnVMEHook();

	//  Slot: 13
	public abstract bool HasGrapplingHook();

	//  Slot: 14
	public abstract bool HasHook();

	//  Slot: 15
	public abstract bool HasVMEHook();

	//  Slot: 16
	public abstract LevelStrop GetStropIAmOn();

	//  Slot: 17
	public abstract LGDPEFPFOBK GetItemOnHand();

	//  Slot: 18
	public abstract LGDPEFPFOBK GetRealItemOnHand();

	//  Slot: 19
	public abstract FDAJGPHKDCE get_LastAimingTargetFromWeapon();

	//  Slot: 20
	public abstract bool HasHeuristicTarget();

	//  Slot: 21
	public abstract FDAJGPHKDCE GetHeuristicTarget();

	//  Slot: 22
	public abstract bool IsTargetFriend(FDAJGPHKDCE CCPIDIPIAJB);

	//  Slot: 23
	public abstract bool HeuristicTargetIsFriend();

	//  Slot: 24
	public abstract bool GetSightingState();

	//  Slot: 25
	public abstract bool IsSightingUIAvailable();

	//  Slot: 26
	public abstract void OnSightingUIStateChange(bool GKPMLDBGCOG, float IOIFAOICKCN);

	//  Slot: 27
	public abstract bool IsLockFire();

	//  Slot: 28
	public abstract bool IsShowLockFireUI();

	//  Slot: 29
	public abstract float GetLockFireFinishProgress();

	//  Slot: 30
	public abstract bool IsReallyInStealth();

	//  Slot: 31
	public abstract Player get_TrackingPlayer();
}
