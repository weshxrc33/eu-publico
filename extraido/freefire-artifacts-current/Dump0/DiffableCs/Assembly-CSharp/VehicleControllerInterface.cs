// Dll : Assembly-CSharp.dll
// Namespace: 
public interface VehicleControllerInterface // TypeDefIndex: 682
{

	// Properties
	public abstract bool ModelVisible { get; set; }
	public abstract bool ReachSpeedAndTurnMax { get; }
	public abstract float SteerAngle { get; }
	public abstract float Velocity { get; }
	public abstract float GasInput { get; }
	public abstract float BrakeInput { get; }
	public abstract float SteerInput { get; }
	public abstract int Direction { get; }
	public abstract bool IsGrounded { get; }
	public abstract float CurEngineRPM { get; }
	public abstract bool IsInWater { get; set; }
	public abstract Transform VehicleCOM { get; }
	public abstract VehicleControllerInfo ControllerInfo { get; }

	// Methods

	//  Slot: 0
	public abstract void set_ModelVisible(bool value);

	//  Slot: 1
	public abstract bool get_ModelVisible();

	//  Slot: 2
	public abstract bool get_ReachSpeedAndTurnMax();

	//  Slot: 3
	public abstract float get_SteerAngle();

	//  Slot: 4
	public abstract float get_Velocity();

	//  Slot: 5
	public abstract float get_GasInput();

	//  Slot: 6
	public abstract float get_BrakeInput();

	//  Slot: 7
	public abstract float get_SteerInput();

	//  Slot: 8
	public abstract int get_Direction();

	//  Slot: 9
	public abstract bool get_IsGrounded();

	//  Slot: 10
	public abstract float get_CurEngineRPM();

	//  Slot: 11
	public abstract float CaculateVehicleRevs();

	//  Slot: 12
	public abstract bool get_IsInWater();

	//  Slot: 13
	public abstract void set_IsInWater(bool value);

	//  Slot: 14
	public abstract Transform get_VehicleCOM();

	//  Slot: 15
	public abstract VehicleControllerInfo get_ControllerInfo();

	//  Slot: 16
	public abstract void BindVehicleSkin(VehicleSkinInfoBase skin_info);

	//  Slot: 17
	public abstract void SetControllerInfo(VehicleControllerInfo i);

	//  Slot: 18
	public abstract void SetVehicleEnable(bool isEnable, bool switchController = false);

	//  Slot: 19
	public abstract void SetMaxSpeedScale(float scale);

	//  Slot: 20
	public abstract float GetCurrentMaxSpeed();

	//  Slot: 21
	public abstract float GetCurrentMaxHighYSpeed();

	//  Slot: 22
	public abstract void SetDriverSpeedScale(float scale);

	//  Slot: 23
	public abstract float GetDriverSpeedScale();

	//  Slot: 24
	public abstract void LockMaxSpeed(float speed);

	//  Slot: 25
	public abstract void UnLockMaxSpeed();

	//  Slot: 26
	public abstract void UpdateVehicleSpeed(float rpm, float velocity);

	//  Slot: 27
	public abstract void UpdateVehicleSteerAngle(float steerAngle);

	//  Slot: 28
	public abstract void VehicleLazyFixedUpdate(float gameTime, float deltaTime);

	//  Slot: 29
	public abstract void VehicleLasyUpdate(float gameTime, float deltaTime);

	//  Slot: 30
	public abstract void VehicleUpdateInput(bool gas, bool brake, Vector3 steer);

	//  Slot: 31
	public abstract void VehicleUpdateInput(float gas, float brake, Vector3 steer);

	//  Slot: 32
	public abstract void KillEngine();

	//  Slot: 33
	public abstract void StartEngine();

	//  Slot: 34
	public abstract int GetWheelType(GameObject go);

	//  Slot: 35
	public abstract void StartBoost(float torque, float maxSpeed, float angle, bool ingoreVelocityChange = false);

	//  Slot: 36
	public abstract void StopBoost();

	//  Slot: 37
	public abstract void SetJumpHeightRate(float rate);

	//  Slot: 38
	public abstract void SetHightSpeedSteerAngleRate(float rate);

	//  Slot: 39
	public abstract void SetEngineTorqueRate(float rate);

	//  Slot: 40
	public abstract void SetBrakeTorqueRate(float rate);

	//  Slot: 41
	public abstract float GetEngineTorqueRate();

	//  Slot: 42
	public abstract float GetBrakeTorqueRate();

	//  Slot: 43
	public abstract void ForceStop();
}
