// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class VehicleJumpController : MonoBehaviour, VehicleControllerInterface // TypeDefIndex: 37973
{

	// Fields
	public Rigidbody m_Rigid; // 0x20
	public RCC_WheelCollider[] m_Wheels; // 0x28
	public CarJumpParam m_Param; // 0x30
	public float m_BoostDirYOffSet; // 0x38
	public MotorcycleWheelController[] m_MotorcycleWheels; // 0x40
	protected Vector3 NJNAHCOKKOJ; // 0x48
	protected bool MIAODKHIPIG; // 0x54
	protected float MLOPOMILAMP; // 0x58
	protected int CFJPJOIFFKK; // 0x5C
	private const int BCOBMEGFGDG = 3;
	private TssSdtFloat MOOEELOPLGH; // 0x60
	protected float EONBFOGOJEG; // 0x68
	[CompilerGenerated]
	private float <ELLMNJJKDDF>k__BackingField; // 0x6C
	[CompilerGenerated]
	private int <ILGDCAIEGEL>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <OIEFCGIHEBG>k__BackingField; // 0x74
	[CompilerGenerated]
	private bool <DLOIEBKJCLB>k__BackingField; // 0x78
	[CompilerGenerated]
	private float <LCIEDDMIGCI>k__BackingField; // 0x7C
	[CompilerGenerated]
	private float <BAFHPEDKMFB>k__BackingField; // 0x80
	protected float KCGONEFOPBF; // 0x84
	[CompilerGenerated]
	private float <LDGODIJENGE>k__BackingField; // 0x88
	private bool ANFNHOCDKCJ; // 0x8C
	private List<WheelColliderInterface> PHHFNOOMCEJ; // 0x90

	// Properties
	public bool HPOMMPJHAKJ { get; }
	public float JJPIIAFDKJF { get; set; }
	public VehicleControllerInfo OACAAPCALBC { get; }
	public int KCGLGIFNMHE { get; set; }
	public float NPMMKFOELNH { get; set; }
	public bool JPOEGBANHJB { get; set; }
	public float OCGCHHEBLGH { get; set; }
	public float BIBAEIBKDBB { get; set; }
	public Transform KCGHHHKFINJ { get; }
	public float CIIBADFCFHN { get; }
	public float IBFGBPCFIIP { get; set; }
	public bool NPLLBJPMGAE { get; set; }
	public List<WheelColliderInterface> IAGNKIGHLME { get; }
	public bool IMIPPAPHMKE { get; }

	// Methods

	// RVA: 0x6E1C110 Offset: 0x6E1C110 VA: 0x6E1C110 Slot: 6
	public bool get_ReachSpeedAndTurnMax() { }

	[CompilerGenerated]
	// RVA: 0x6E1C16C Offset: 0x6E1C16C VA: 0x6E1C16C Slot: 10
	public float get_BrakeInput() { }

	[CompilerGenerated]
	// RVA: 0x6E1C174 Offset: 0x6E1C174 VA: 0x6E1C174
	public void set_BrakeInput(float JMBIHKHIHFF) { }

	// RVA: 0x6E1C17C Offset: 0x6E1C17C VA: 0x6E1C17C Slot: 19
	public VehicleControllerInfo get_ControllerInfo() { }

	[CompilerGenerated]
	// RVA: 0x6E1C1DC Offset: 0x6E1C1DC VA: 0x6E1C1DC Slot: 12
	public int get_Direction() { }

	[CompilerGenerated]
	// RVA: 0x6E1C1E4 Offset: 0x6E1C1E4 VA: 0x6E1C1E4
	public void set_Direction(int JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6E1C1EC Offset: 0x6E1C1EC VA: 0x6E1C1EC Slot: 9
	public float get_GasInput() { }

	[CompilerGenerated]
	// RVA: 0x6E1C1F4 Offset: 0x6E1C1F4 VA: 0x6E1C1F4
	public void set_GasInput(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6E1C1FC Offset: 0x6E1C1FC VA: 0x6E1C1FC Slot: 5
	public bool get_ModelVisible() { }

	[CompilerGenerated]
	// RVA: 0x6E1C204 Offset: 0x6E1C204 VA: 0x6E1C204 Slot: 4
	public void set_ModelVisible(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6E1C20C Offset: 0x6E1C20C VA: 0x6E1C20C Slot: 7
	public float get_SteerAngle() { }

	[CompilerGenerated]
	// RVA: 0x6E1C214 Offset: 0x6E1C214 VA: 0x6E1C214
	public void set_SteerAngle(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6E1C21C Offset: 0x6E1C21C VA: 0x6E1C21C Slot: 11
	public float get_SteerInput() { }

	[CompilerGenerated]
	// RVA: 0x6E1C224 Offset: 0x6E1C224 VA: 0x6E1C224
	public void set_SteerInput(float JMBIHKHIHFF) { }

	// RVA: 0x6E1C22C Offset: 0x6E1C22C VA: 0x6E1C22C Slot: 18
	public Transform get_VehicleCOM() { }

	// RVA: 0x6E1C28C Offset: 0x6E1C28C VA: 0x6E1C28C Slot: 8
	public float get_Velocity() { }

	[CompilerGenerated]
	// RVA: 0x6E1C2EC Offset: 0x6E1C2EC VA: 0x6E1C2EC
	public void set_CurEngineRPM(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6E1C2F4 Offset: 0x6E1C2F4 VA: 0x6E1C2F4 Slot: 14
	public float get_CurEngineRPM() { }

	// RVA: 0x6E1C2FC Offset: 0x6E1C2FC VA: 0x6E1C2FC Slot: 15
	public float CaculateVehicleRevs() { }

	// RVA: 0x6E1C35C Offset: 0x6E1C35C VA: 0x6E1C35C Slot: 38
	public int GetWheelType(GameObject APDNDLCPIGF) { }

	// RVA: 0x6E1C3C0 Offset: 0x6E1C3C0 VA: 0x6E1C3C0 Slot: 41
	public void SetJumpHeightRate(float LHLGBJPNHLI) { }

	// RVA: 0x6E1C448 Offset: 0x6E1C448 VA: 0x6E1C448 Slot: 16
	public bool get_IsInWater() { }

	// RVA: 0x6E1C4A8 Offset: 0x6E1C4A8 VA: 0x6E1C4A8 Slot: 17
	public void set_IsInWater(bool JMBIHKHIHFF) { }

	// RVA: 0x6E1C510 Offset: 0x6E1C510 VA: 0x6E1C510
	public List<WheelColliderInterface> get_WheelColliders() { }

	// RVA: 0x6E1C784 Offset: 0x6E1C784 VA: 0x6E1C784 Slot: 39
	public void StartBoost(float CBLBAPCGJKG, float KOLAMDENAOM, float NGIDOGAOBPK, bool POHDGPOFCCN = false) { }

	// RVA: 0x6E1C8BC Offset: 0x6E1C8BC VA: 0x6E1C8BC Slot: 40
	public void StopBoost() { }

	// RVA: 0x6E1C918 Offset: 0x6E1C918 VA: 0x6E1C918 Slot: 13
	public bool get_IsGrounded() { }

	// RVA: 0x6E1C978 Offset: 0x6E1C978 VA: 0x6E1C978 Slot: 21
	public void SetControllerInfo(VehicleControllerInfo CDMGFBPGJBE) { }

	// RVA: 0x6E1C9DC Offset: 0x6E1C9DC VA: 0x6E1C9DC Slot: 26
	public void SetDriverSpeedScale(float MIKKIMGJLHB) { }

	// RVA: 0x6E1CA4C Offset: 0x6E1CA4C VA: 0x6E1CA4C Slot: 27
	public float GetDriverSpeedScale() { }

	// RVA: 0x6E1CAAC Offset: 0x6E1CAAC VA: 0x6E1CAAC Slot: 23
	public void SetMaxSpeedScale(float MIKKIMGJLHB) { }

	// RVA: 0x6E1CB1C Offset: 0x6E1CB1C VA: 0x6E1CB1C Slot: 24
	public float GetCurrentMaxSpeed() { }

	// RVA: 0x6E1CB7C Offset: 0x6E1CB7C VA: 0x6E1CB7C Slot: 25
	public float GetCurrentMaxHighYSpeed() { }

	// RVA: 0x6E1CBE4 Offset: 0x6E1CBE4 VA: 0x6E1CBE4 Slot: 42
	public void SetHightSpeedSteerAngleRate(float LHLGBJPNHLI) { }

	// RVA: 0x6E1CC54 Offset: 0x6E1CC54 VA: 0x6E1CC54 Slot: 48
	public virtual void SetEngineTorqueRate(float LHLGBJPNHLI) { }

	// RVA: 0x6E1CCC4 Offset: 0x6E1CCC4 VA: 0x6E1CCC4 Slot: 49
	public virtual void SetBrakeTorqueRate(float LHLGBJPNHLI) { }

	// RVA: 0x6E1CD34 Offset: 0x6E1CD34 VA: 0x6E1CD34 Slot: 50
	public virtual float GetEngineTorqueRate() { }

	// RVA: 0x6E1CD94 Offset: 0x6E1CD94 VA: 0x6E1CD94 Slot: 51
	public virtual float GetBrakeTorqueRate() { }

	// RVA: 0x6E1CDF4 Offset: 0x6E1CDF4 VA: 0x6E1CDF4 Slot: 22
	public void SetVehicleEnable(bool OCGPBOOMGCP, bool PMNKNHDFCEE = false) { }

	// RVA: 0x6E1CE6C Offset: 0x6E1CE6C VA: 0x6E1CE6C
	public void Active() { }

	// RVA: 0x6E1CECC Offset: 0x6E1CECC VA: 0x6E1CECC Slot: 37
	public void StartEngine() { }

	// RVA: 0x6E1CFB0 Offset: 0x6E1CFB0 VA: 0x6E1CFB0 Slot: 36
	public void KillEngine() { }

	// RVA: 0x6E1D00C Offset: 0x6E1D00C VA: 0x6E1D00C Slot: 30
	public void UpdateVehicleSpeed(float PCMJBGCOEMN, float HOBIAEEIOPJ) { }

	// RVA: 0x6E1D084 Offset: 0x6E1D084 VA: 0x6E1D084 Slot: 31
	public void UpdateVehicleSteerAngle(float KBIIGAAFJBL) { }

	// RVA: 0x6E1D0F4 Offset: 0x6E1D0F4 VA: 0x6E1D0F4 Slot: 33
	public void VehicleLasyUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6E1D3AC Offset: 0x6E1D3AC VA: 0x6E1D3AC Slot: 52
	protected virtual void FDFJHNICFFO(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6E1D548 Offset: 0x6E1D548 VA: 0x6E1D548 Slot: 53
	public virtual void VehicleLazyFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	[IDTag(0)]
	// RVA: 0x6E1D844 Offset: 0x6E1D844 VA: 0x6E1D844 Slot: 54
	public virtual void VehicleUpdateInput(bool HLFBFFIAEEL, bool MHJBALOJNHD, Vector3 FBGMAMGKDJM) { }

	[IDTag(1)]
	// RVA: 0x6E1D910 Offset: 0x6E1D910 VA: 0x6E1D910 Slot: 55
	public virtual void VehicleUpdateInput(float HLFBFFIAEEL, float MHJBALOJNHD, Vector3 FBGMAMGKDJM) { }

	// RVA: 0x6E1D9D0 Offset: 0x6E1D9D0 VA: 0x6E1D9D0 Slot: 56
	protected virtual void FKFNNEAOLMB() { }

	// RVA: 0x6E1DC60 Offset: 0x6E1DC60 VA: 0x6E1DC60 Slot: 20
	public void BindVehicleSkin(VehicleSkinInfoBase DOOBJKKFKJE) { }

	// RVA: 0x6E1DCC4 Offset: 0x6E1DCC4 VA: 0x6E1DCC4 Slot: 28
	public void LockMaxSpeed(float KJFCIJHFHHM) { }

	// RVA: 0x6E1DD34 Offset: 0x6E1DD34 VA: 0x6E1DD34 Slot: 29
	public void UnLockMaxSpeed() { }

	// RVA: 0x6E1DD90 Offset: 0x6E1DD90 VA: 0x6E1DD90 Slot: 47
	public void ForceStop() { }

	// RVA: 0x6E1DDEC Offset: 0x6E1DDEC VA: 0x6E1DDEC
	public void .ctor() { }
}
