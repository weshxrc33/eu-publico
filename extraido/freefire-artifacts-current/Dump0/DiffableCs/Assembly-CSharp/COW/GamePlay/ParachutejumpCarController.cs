// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class ParachutejumpCarController : MonoBehaviour, VehicleControllerInterface // TypeDefIndex: 37935
{

	// Fields
	public Transform VehicleMeshBody; // 0x20
	protected Rigidbody GHGGKCHHADN; // 0x28
	public ParachutejumpCarController.LCKCKIOFOHK CurKinematicState; // 0x30
	public ParachutejumpCarController.JJEPABILEAJ onParachuteStateChange; // 0x38
	public ParachutejumpCarController.DJGONEJGGEG onParachuteStateTick; // 0x40
	[CompilerGenerated]
	private bool <DLOIEBKJCLB>k__BackingField; // 0x48
	[CompilerGenerated]
	private float <LCIEDDMIGCI>k__BackingField; // 0x4C
	[CompilerGenerated]
	private float <ICGAFEJDJKE>k__BackingField; // 0x50
	[CompilerGenerated]
	private float <OIEFCGIHEBG>k__BackingField; // 0x54
	[CompilerGenerated]
	private float <ELLMNJJKDDF>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <BAFHPEDKMFB>k__BackingField; // 0x5C
	[CompilerGenerated]
	private int <ILGDCAIEGEL>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <OAGMKNLLLMN>k__BackingField; // 0x64
	[CompilerGenerated]
	private float <LDGODIJENGE>k__BackingField; // 0x68
	private bool ANFNHOCDKCJ; // 0x6C
	[CompilerGenerated]
	private Transform <KIFADIBPDFN>k__BackingField; // 0x70
	[CompilerGenerated]
	private VehicleControllerInfo <GGMJILDJPCB>k__BackingField; // 0x78
	private bool DONIDCOKAAC; // 0x80
	private Vector3 GJCOFJPJFDJ; // 0x84
	private float AKMDKPOHBDN; // 0x90
	private float DCIOAIHOILA; // 0x94
	private float DODEPMAEJAG; // 0x98
	private Vector3 FBFNACCAKEP; // 0x9C

	// Properties
	public bool HPOMMPJHAKJ { get; }
	public bool JPOEGBANHJB { get; set; }
	public float OCGCHHEBLGH { get; set; }
	public float CIIBADFCFHN { get; set; }
	public float NPMMKFOELNH { get; set; }
	public float JJPIIAFDKJF { get; set; }
	public float BIBAEIBKDBB { get; set; }
	public int KCGLGIFNMHE { get; set; }
	public bool IMIPPAPHMKE { get; set; }
	public float IBFGBPCFIIP { get; set; }
	public bool NPLLBJPMGAE { get; set; }
	public Transform KCGHHHKFINJ { get; set; }
	public VehicleControllerInfo OACAAPCALBC { get; set; }

	// Methods

	// RVA: 0x6DE5210 Offset: 0x6DE5210 VA: 0x6DE5210 Slot: 6
	public bool get_ReachSpeedAndTurnMax() { }

	[CompilerGenerated]
	// RVA: 0x6DE526C Offset: 0x6DE526C VA: 0x6DE526C Slot: 4
	public void set_ModelVisible(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE5274 Offset: 0x6DE5274 VA: 0x6DE5274 Slot: 5
	public bool get_ModelVisible() { }

	[CompilerGenerated]
	// RVA: 0x6DE527C Offset: 0x6DE527C VA: 0x6DE527C
	public void set_SteerAngle(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE5284 Offset: 0x6DE5284 VA: 0x6DE5284 Slot: 7
	public float get_SteerAngle() { }

	[CompilerGenerated]
	// RVA: 0x6DE528C Offset: 0x6DE528C VA: 0x6DE528C
	public void set_Velocity(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE5294 Offset: 0x6DE5294 VA: 0x6DE5294 Slot: 8
	public float get_Velocity() { }

	[CompilerGenerated]
	// RVA: 0x6DE529C Offset: 0x6DE529C VA: 0x6DE529C
	public void set_GasInput(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE52A4 Offset: 0x6DE52A4 VA: 0x6DE52A4 Slot: 9
	public float get_GasInput() { }

	[CompilerGenerated]
	// RVA: 0x6DE52AC Offset: 0x6DE52AC VA: 0x6DE52AC
	public void set_BrakeInput(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE52B4 Offset: 0x6DE52B4 VA: 0x6DE52B4 Slot: 10
	public float get_BrakeInput() { }

	[CompilerGenerated]
	// RVA: 0x6DE52BC Offset: 0x6DE52BC VA: 0x6DE52BC
	public void set_SteerInput(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE52C4 Offset: 0x6DE52C4 VA: 0x6DE52C4 Slot: 11
	public float get_SteerInput() { }

	[CompilerGenerated]
	// RVA: 0x6DE52CC Offset: 0x6DE52CC VA: 0x6DE52CC
	public void set_Direction(int JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE52D4 Offset: 0x6DE52D4 VA: 0x6DE52D4 Slot: 12
	public int get_Direction() { }

	[CompilerGenerated]
	// RVA: 0x6DE52DC Offset: 0x6DE52DC VA: 0x6DE52DC
	public void set_IsGrounded(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE52E4 Offset: 0x6DE52E4 VA: 0x6DE52E4 Slot: 13
	public bool get_IsGrounded() { }

	[CompilerGenerated]
	// RVA: 0x6DE52EC Offset: 0x6DE52EC VA: 0x6DE52EC
	public void set_CurEngineRPM(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE52F4 Offset: 0x6DE52F4 VA: 0x6DE52F4 Slot: 14
	public float get_CurEngineRPM() { }

	// RVA: 0x6DE52FC Offset: 0x6DE52FC VA: 0x6DE52FC Slot: 15
	public float CaculateVehicleRevs() { }

	// RVA: 0x6DE535C Offset: 0x6DE535C VA: 0x6DE535C Slot: 41
	public void SetJumpHeightRate(float LHLGBJPNHLI) { }

	// RVA: 0x6DE53CC Offset: 0x6DE53CC VA: 0x6DE53CC Slot: 16
	public bool get_IsInWater() { }

	// RVA: 0x6DE542C Offset: 0x6DE542C VA: 0x6DE542C Slot: 17
	public void set_IsInWater(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE5494 Offset: 0x6DE5494 VA: 0x6DE5494
	public void set_VehicleCOM(Transform JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE549C Offset: 0x6DE549C VA: 0x6DE549C Slot: 18
	public Transform get_VehicleCOM() { }

	[CompilerGenerated]
	// RVA: 0x6DE54A4 Offset: 0x6DE54A4 VA: 0x6DE54A4
	public void set_ControllerInfo(VehicleControllerInfo JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x6DE54AC Offset: 0x6DE54AC VA: 0x6DE54AC Slot: 19
	public VehicleControllerInfo get_ControllerInfo() { }

	// RVA: 0x6DE54B4 Offset: 0x6DE54B4 VA: 0x6DE54B4 Slot: 20
	public void BindVehicleSkin(VehicleSkinInfoBase DOOBJKKFKJE) { }

	// RVA: 0x6DE5518 Offset: 0x6DE5518 VA: 0x6DE5518 Slot: 21
	public void SetControllerInfo(VehicleControllerInfo CDMGFBPGJBE) { }

	// RVA: 0x6DE557C Offset: 0x6DE557C VA: 0x6DE557C Slot: 22
	public void SetVehicleEnable(bool OCGPBOOMGCP, bool PMNKNHDFCEE = false) { }

	// RVA: 0x6DE55F4 Offset: 0x6DE55F4 VA: 0x6DE55F4 Slot: 23
	public void SetMaxSpeedScale(float MIKKIMGJLHB) { }

	// RVA: 0x6DE5664 Offset: 0x6DE5664 VA: 0x6DE5664 Slot: 42
	public void SetHightSpeedSteerAngleRate(float LHLGBJPNHLI) { }

	// RVA: 0x6DE56D4 Offset: 0x6DE56D4 VA: 0x6DE56D4 Slot: 43
	public void SetEngineTorqueRate(float LHLGBJPNHLI) { }

	// RVA: 0x6DE5744 Offset: 0x6DE5744 VA: 0x6DE5744 Slot: 44
	public void SetBrakeTorqueRate(float LHLGBJPNHLI) { }

	// RVA: 0x6DE57B4 Offset: 0x6DE57B4 VA: 0x6DE57B4 Slot: 26
	public void SetDriverSpeedScale(float MIKKIMGJLHB) { }

	// RVA: 0x6DE5824 Offset: 0x6DE5824 VA: 0x6DE5824 Slot: 24
	public float GetCurrentMaxSpeed() { }

	// RVA: 0x6DE5884 Offset: 0x6DE5884 VA: 0x6DE5884 Slot: 25
	public float GetCurrentMaxHighYSpeed() { }

	// RVA: 0x6DE58E4 Offset: 0x6DE58E4 VA: 0x6DE58E4 Slot: 45
	public float GetEngineTorqueRate() { }

	// RVA: 0x6DE5944 Offset: 0x6DE5944 VA: 0x6DE5944 Slot: 46
	public float GetBrakeTorqueRate() { }

	// RVA: 0x6DE59A4 Offset: 0x6DE59A4 VA: 0x6DE59A4 Slot: 27
	public float GetDriverSpeedScale() { }

	// RVA: 0x6DE5A04 Offset: 0x6DE5A04 VA: 0x6DE5A04 Slot: 30
	public void UpdateVehicleSpeed(float PCMJBGCOEMN, float HOBIAEEIOPJ) { }

	// RVA: 0x6DE5A7C Offset: 0x6DE5A7C VA: 0x6DE5A7C Slot: 31
	public void UpdateVehicleSteerAngle(float KBIIGAAFJBL) { }

	// RVA: 0x6DE5AEC Offset: 0x6DE5AEC VA: 0x6DE5AEC Slot: 33
	public void VehicleLasyUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DE5B64 Offset: 0x6DE5B64 VA: 0x6DE5B64 Slot: 36
	public void KillEngine() { }

	// RVA: 0x6DE5BC0 Offset: 0x6DE5BC0 VA: 0x6DE5BC0 Slot: 38
	public int GetWheelType(GameObject APDNDLCPIGF) { }

	// RVA: 0x6DE5C24 Offset: 0x6DE5C24 VA: 0x6DE5C24 Slot: 39
	public void StartBoost(float CBLBAPCGJKG, float KOLAMDENAOM, float NGIDOGAOBPK, bool POHDGPOFCCN = false) { }

	// RVA: 0x6DE5CB8 Offset: 0x6DE5CB8 VA: 0x6DE5CB8 Slot: 40
	public void StopBoost() { }

	// RVA: 0x6DE5D14 Offset: 0x6DE5D14 VA: 0x6DE5D14
	protected void Awake() { }

	// RVA: 0x6DE5DB0 Offset: 0x6DE5DB0 VA: 0x6DE5DB0 Slot: 37
	public void StartEngine() { }

	[IDTag(0)]
	// RVA: 0x6DE5EA0 Offset: 0x6DE5EA0 VA: 0x6DE5EA0 Slot: 34
	public void VehicleUpdateInput(bool HLFBFFIAEEL, bool MHJBALOJNHD, Vector3 FBGMAMGKDJM) { }

	[IDTag(1)]
	// RVA: 0x6DE5F54 Offset: 0x6DE5F54 VA: 0x6DE5F54 Slot: 35
	public void VehicleUpdateInput(float HLFBFFIAEEL, float MHJBALOJNHD, Vector3 FBGMAMGKDJM) { }

	// RVA: 0x6DE2998 Offset: 0x6DE2998 VA: 0x6DE2998
	public void ChangeToKinematicState(ParachutejumpCarController.LCKCKIOFOHK HNPLGIGIANI) { }

	// RVA: 0x6DE5FFC Offset: 0x6DE5FFC VA: 0x6DE5FFC Slot: 32
	public void VehicleLazyFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DE6128 Offset: 0x6DE6128 VA: 0x6DE6128
	public void FixedUpdateOnBoard(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DE61C0 Offset: 0x6DE61C0 VA: 0x6DE61C0
	public void FixdUpdateSkiDiving(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DE63DC Offset: 0x6DE63DC VA: 0x6DE63DC
	public void FixdUpdateParachuting(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DE6730 Offset: 0x6DE6730 VA: 0x6DE6730
	private void LBBIGLEGHDJ(float JFNNEFJACOK, float OOHGAFGGNGK, float JOKFAEEMFFI, float CGCNGMICLHC, float HPJEBLOHNNM) { }

	// RVA: 0x6DE68B0 Offset: 0x6DE68B0 VA: 0x6DE68B0
	private void ILLJPFGCEHA(float JFNNEFJACOK, float LDJNGNNPLLA) { }

	// RVA: 0x6DE6D1C Offset: 0x6DE6D1C VA: 0x6DE6D1C Slot: 28
	public void LockMaxSpeed(float KJFCIJHFHHM) { }

	// RVA: 0x6DE6D8C Offset: 0x6DE6D8C VA: 0x6DE6D8C Slot: 29
	public void UnLockMaxSpeed() { }

	// RVA: 0x6DE6DE8 Offset: 0x6DE6DE8 VA: 0x6DE6DE8 Slot: 47
	public void ForceStop() { }

	// RVA: 0x6DE6E44 Offset: 0x6DE6E44 VA: 0x6DE6E44
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LCKCKIOFOHK // TypeDefIndex: 37932
{

	// Fields
	public int value__; // 0x0
	public const ParachutejumpCarController.LCKCKIOFOHK None = 0;
	public const ParachutejumpCarController.LCKCKIOFOHK OnBoard = 1;
	public const ParachutejumpCarController.LCKCKIOFOHK SkyDiving = 2;
	public const ParachutejumpCarController.LCKCKIOFOHK Parachuting = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class JJEPABILEAJ : MulticastDelegate // TypeDefIndex: 37933
{

	// Methods

	// RVA: 0x6DE1A88 Offset: 0x6DE1A88 VA: 0x6DE1A88
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x6DE6F54 Offset: 0x6DE6F54 VA: 0x6DE6F54 Slot: 13
	public virtual void Invoke(ParachutejumpCarController.LCKCKIOFOHK FIIFOFDFGDJ);

	// RVA: 0x6DE6F68 Offset: 0x6DE6F68 VA: 0x6DE6F68 Slot: 14
	public virtual IAsyncResult BeginInvoke(ParachutejumpCarController.LCKCKIOFOHK FIIFOFDFGDJ, AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x6DE7024 Offset: 0x6DE7024 VA: 0x6DE7024 Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class DJGONEJGGEG : MulticastDelegate // TypeDefIndex: 37934
{

	// Methods

	// RVA: 0x6DE1B2C Offset: 0x6DE1B2C VA: 0x6DE1B2C
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x6DE70B8 Offset: 0x6DE70B8 VA: 0x6DE70B8 Slot: 13
	public virtual void Invoke(ParachutejumpCarController.LCKCKIOFOHK FIIFOFDFGDJ, float JGPEBEGNBGC, float JFNNEFJACOK);

	// RVA: 0x6DE70CC Offset: 0x6DE70CC VA: 0x6DE70CC Slot: 14
	public virtual IAsyncResult BeginInvoke(ParachutejumpCarController.LCKCKIOFOHK FIIFOFDFGDJ, float JGPEBEGNBGC, float JFNNEFJACOK, AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x6DE71C0 Offset: 0x6DE71C0 VA: 0x6DE71C0 Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}
