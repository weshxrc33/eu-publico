// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class Helicopter : Vehicle, VehicleControllerInterface // TypeDefIndex: 35286
{

	// Fields
	[Header("Helicopter Only")]
	public Transform ModelTrans; // 0x4B8
	public float ForwardSpeed; // 0x4C0
	public float BackwardSpeed; // 0x4C4
	public float UpSpeed; // 0x4C8
	public float DownSpeed; // 0x4CC
	public float AutoDownSpeed; // 0x4D0
	public float TurnTiltSpeed; // 0x4D4
	public float ForwardTiltSpeed; // 0x4D8
	public float BackwardTiltSpeed; // 0x4DC
	public float TiltRecoverSpeed; // 0x4E0
	public float RideHeight; // 0x4E4
	private float BOMJOKCCGCB; // 0x4E8
	private int GGJPFEIMIGH; // 0x4EC
	public float MaxPosDownThreshold; // 0x4F0
	public float JoyXAngleThreshold; // 0x4F4
	public float JoyThreshold; // 0x4F8
	public float JoyTurnAngleThreshold; // 0x4FC
	public float TurnSpeed; // 0x500
	public int EngineForce; // 0x504
	public int EngineUpThreshold; // 0x508
	public int EngineDownThreshold; // 0x50C
	private Vector2 FAAIOCNHDPF; // 0x510
	private float EGDGJDPJOLN; // 0x518
	private float DBPPEIEINNN; // 0x51C
	private Vector2 EAGHFOMLNOC; // 0x520
	public bool IsOnGround; // 0x528
	private Vector3 DIPGKABGEIK; // 0x52C
	private GameObject[] EECBECOGINO; // 0x538
	public Vector3 CameraEulerAngleOffset; // 0x540
	public float DriverCameraHeight; // 0x54C
	public float DriverCameraDist; // 0x550
	public float DriverCameraLerp; // 0x554
	public LevelCannon[] CannoArray; // 0x558
	private float FFIHPDCOIOK; // 0x560
	private GameObject[] FMIEGIPCAJP; // 0x568
	private bool NDEEKIAKCJA; // 0x570
	private Coroutine NPIMFOPMKOM; // 0x578
	private JNHPMNJDKEN BDBEJJJOEOO; // 0x580
	private float AHNNMKEEIFB; // 0x588
	private uint MKFGEENOJFI; // 0x58C
	private GameObject FBCHHNAOLEI; // 0x590
	private float NPAMBKFLOHE; // 0x598
	public GameObject EatBuffCollider; // 0x5A0
	private Vector3 MCNAEHMPKIG; // 0x5A8
	private bool JGLPAJBJDDH; // 0x5B4
	private const float LJCBGMKCJOI = 40;
	public WheelCollider FrontLeftWheelCollider; // 0x5B8
	public WheelCollider FrontRightWheelCollider; // 0x5C0
	public WheelCollider RearLeftWheelCollider; // 0x5C8
	public WheelCollider RearRightWheelCollider; // 0x5D0
	private bool CIAJMMAFNHG; // 0x5D8
	private int ALBBGEBAOMA; // 0x5DC

	// Properties
	public bool JPOEGBANHJB { get; set; }
	public bool HPOMMPJHAKJ { get; }
	public float OCGCHHEBLGH { get; }
	public float CIIBADFCFHN { get; }
	public float NPMMKFOELNH { get; }
	public float JJPIIAFDKJF { get; }
	public float BIBAEIBKDBB { get; }
	public int KCGLGIFNMHE { get; }
	public bool IMIPPAPHMKE { get; }
	public float IBFGBPCFIIP { get; }
	private bool DNDPDGBEMJL { get; set; }
	public Transform KCGHHHKFINJ { get; }
	public VehicleControllerInfo OACAAPCALBC { get; }

	// Methods

	// RVA: 0x61F7A68 Offset: 0x61F7A68 VA: 0x61F7A68 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x61F7E10 Offset: 0x61F7E10 VA: 0x61F7E10 Slot: 112
	public override void SetVehicleData(LDDOLCACKHH BHALEMFNGJN, VehicleConfigData DLIDOJEJMMC, int KEBDLGKGDKF) { }

	// RVA: 0x61F8098 Offset: 0x61F8098 VA: 0x61F8098
	public void OnGetOutCannon(bool GAMDLGEOCMH) { }

	// RVA: 0x61F8548 Offset: 0x61F8548 VA: 0x61F8548 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x61F9964 Offset: 0x61F9964 VA: 0x61F9964 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x61FA12C Offset: 0x61FA12C VA: 0x61FA12C Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x61FA308 Offset: 0x61FA308 VA: 0x61FA308 Slot: 148
	public override void SyncVehicleStable(bool HCAMMFGKPCP) { }

	// RVA: 0x61F8608 Offset: 0x61F8608 VA: 0x61F8608
	public bool IsLocalPlayer() { }

	// RVA: 0x61FA5F4 Offset: 0x61FA5F4 VA: 0x61FA5F4
	public void SetEngineForce(int JDDCOOFIPFN, int PJNPMDCNNCA) { }

	[IteratorStateMachine]
	// RVA: 0x61FA81C Offset: 0x61FA81C VA: 0x61FA81C
	private IEnumerator LJOIHLANABC() { }

	// RVA: 0x61FA8F8 Offset: 0x61FA8F8 VA: 0x61FA8F8
	public void SetPilotMode(byte JDDCOOFIPFN, byte PJNPMDCNNCA) { }

	// RVA: 0x61FB274 Offset: 0x61FB274 VA: 0x61FB274 Slot: 122
	public override byte GetCurrentPackedOp() { }

	// RVA: 0x61F86E0 Offset: 0x61F86E0 VA: 0x61F86E0
	private void KHOJHICKMBM() { }

	// RVA: 0x61FB38C Offset: 0x61FB38C VA: 0x61FB38C
	private void OKAHIOHMPKF() { }

	[IteratorStateMachine]
	// RVA: 0x61FB66C Offset: 0x61FB66C VA: 0x61FB66C
	private IEnumerator GLCEOJKLIMD(int JIOKDBGLBFC) { }

	[IteratorStateMachine]
	// RVA: 0x61FADE0 Offset: 0x61FADE0 VA: 0x61FADE0
	private IEnumerator GNCBCHKBFFI() { }

	// RVA: 0x61FB53C Offset: 0x61FB53C VA: 0x61FB53C
	private void CGJKAJMOGHM(string GFHPKLKJEJJ, float HMMCDKOPEKL = 2) { }

	// RVA: 0x61F7C80 Offset: 0x61F7C80 VA: 0x61F7C80
	public void SetFlyState(bool MCFJLOCBPAF, bool IAMENMONCDO = false) { }

	// RVA: 0x61F8F3C Offset: 0x61F8F3C VA: 0x61F8F3C
	private void NFMCNONLEND(float JFNNEFJACOK) { }

	// RVA: 0x61F9770 Offset: 0x61F9770 VA: 0x61F9770
	private void KFOBEGMPELJ(float JFNNEFJACOK) { }

	// RVA: 0x61FB970 Offset: 0x61FB970 VA: 0x61FB970 Slot: 104
	protected override void INAIFOFNGKG(bool NKJBGGDEANL) { }

	// RVA: 0x61FBA7C Offset: 0x61FBA7C VA: 0x61FBA7C Slot: 118
	protected override void IGLLNPKFMMC(bool LNNELHKPJFC) { }

	// RVA: 0x61FBB84 Offset: 0x61FBB84 VA: 0x61FBB84 Slot: 121
	public override void SetupCamera(VehicleDriverCamera EJEOIJHHHGE) { }

	// RVA: 0x61F8284 Offset: 0x61F8284 VA: 0x61F8284
	private void BJLIOMNJBJF(bool PIJDBELOGID) { }

	[ContextMenu("SetTrigger")]
	// RVA: 0x61FBC50 Offset: 0x61FBC50 VA: 0x61FBC50
	public void SetTrigger() { }

	[ContextMenu("GetConfigPara")]
	// RVA: 0x61FBD30 Offset: 0x61FBD30 VA: 0x61FBD30
	public void GetConfigPara() { }

	[ContextMenu("DebugFill")]
	// RVA: 0x61FC0B4 Offset: 0x61FC0B4 VA: 0x61FC0B4
	public void DebugFill() { }

	// RVA: 0x61FC2E0 Offset: 0x61FC2E0 VA: 0x61FC2E0
	private void DOBFKEEMOHI() { }

	// RVA: 0x61FC410 Offset: 0x61FC410 VA: 0x61FC410 Slot: 119
	public override bool SetSeat(int GHGJEKDHLEN, HMGPJFPFGNN HEMMGKMEMIJ) { }

	// RVA: 0x61FC7D0 Offset: 0x61FC7D0 VA: 0x61FC7D0 Slot: 116
	public override void SetPassergerWeapon(int KPEGLIGKHDC, HMGPJFPFGNN BGOHGFAJAKG) { }

	// RVA: 0x61FC9B0 Offset: 0x61FC9B0 VA: 0x61FC9B0 Slot: 113
	protected override void IBBPAOJALHH(Dictionary<string, VehicleControllerInfo> NBENINBGMEH) { }

	// RVA: 0x61FB910 Offset: 0x61FB910 VA: 0x61FB910
	private float GGBJPDMABJD() { }

	// RVA: 0x61FCA3C Offset: 0x61FCA3C VA: 0x61FCA3C Slot: 174
	public void set_ModelVisible(bool JMBIHKHIHFF) { }

	// RVA: 0x61FCDA0 Offset: 0x61FCDA0 VA: 0x61FCDA0 Slot: 175
	public bool get_ModelVisible() { }

	// RVA: 0x61FCE00 Offset: 0x61FCE00 VA: 0x61FCE00 Slot: 176
	public bool get_ReachSpeedAndTurnMax() { }

	// RVA: 0x61FCE5C Offset: 0x61FCE5C VA: 0x61FCE5C Slot: 177
	public float get_SteerAngle() { }

	// RVA: 0x61FCEBC Offset: 0x61FCEBC VA: 0x61FCEBC Slot: 178
	public float get_Velocity() { }

	// RVA: 0x61FCF84 Offset: 0x61FCF84 VA: 0x61FCF84 Slot: 179
	public float get_GasInput() { }

	// RVA: 0x61FCFE4 Offset: 0x61FCFE4 VA: 0x61FCFE4 Slot: 180
	public float get_BrakeInput() { }

	// RVA: 0x61FD044 Offset: 0x61FD044 VA: 0x61FD044 Slot: 181
	public float get_SteerInput() { }

	// RVA: 0x61FD0A4 Offset: 0x61FD0A4 VA: 0x61FD0A4 Slot: 182
	public int get_Direction() { }

	// RVA: 0x61FD100 Offset: 0x61FD100 VA: 0x61FD100 Slot: 183
	public bool get_IsGrounded() { }

	// RVA: 0x61FD160 Offset: 0x61FD160 VA: 0x61FD160 Slot: 184
	public float get_CurEngineRPM() { }

	// RVA: 0x61FD1C0 Offset: 0x61FD1C0 VA: 0x61FD1C0 Slot: 186
	private bool VehicleControllerInterface.get_IsInWater() { }

	// RVA: 0x61FD21C Offset: 0x61FD21C VA: 0x61FD21C Slot: 187
	private void VehicleControllerInterface.set_IsInWater(bool JMBIHKHIHFF) { }

	// RVA: 0x61FD280 Offset: 0x61FD280 VA: 0x61FD280 Slot: 188
	public Transform get_VehicleCOM() { }

	// RVA: 0x61FD2E0 Offset: 0x61FD2E0 VA: 0x61FD2E0 Slot: 189
	public VehicleControllerInfo get_ControllerInfo() { }

	// RVA: 0x61FCAB8 Offset: 0x61FCAB8 VA: 0x61FCAB8
	public void ResetPlayerTransformInCannon() { }

	// RVA: 0x61FD3AC Offset: 0x61FD3AC VA: 0x61FD3AC Slot: 185
	public float CaculateVehicleRevs() { }

	// RVA: 0x61FD43C Offset: 0x61FD43C VA: 0x61FD43C
	internal float EADBBBGFLOF() { }

	// RVA: 0x61FD5C0 Offset: 0x61FD5C0 VA: 0x61FD5C0 Slot: 190
	public void BindVehicleSkin(VehicleSkinInfoBase DOOBJKKFKJE) { }

	// RVA: 0x61FA708 Offset: 0x61FA708 VA: 0x61FA708
	private void LCIILPCLIPB(Helicopter.JBPJGMHBNJJ NFGODEOKJDM) { }

	// RVA: 0x61FAE80 Offset: 0x61FAE80 VA: 0x61FAE80
	private void ALKBLLBAIGN(Helicopter.JBPJGMHBNJJ NFGODEOKJDM, bool JMBIHKHIHFF, float IPMBOPLJJCJ = 1) { }

	// RVA: 0x61FB190 Offset: 0x61FB190 VA: 0x61FB190
	private void NGMCHAEIPAO() { }

	// RVA: 0x61FD9A4 Offset: 0x61FD9A4 VA: 0x61FD9A4 Slot: 191
	public void SetControllerInfo(VehicleControllerInfo CDMGFBPGJBE) { }

	// RVA: 0x61FDA08 Offset: 0x61FDA08 VA: 0x61FDA08 Slot: 192
	public void SetVehicleEnable(bool OCGPBOOMGCP, bool PMNKNHDFCEE = false) { }

	// RVA: 0x61FDA80 Offset: 0x61FDA80 VA: 0x61FDA80 Slot: 193
	public void SetMaxSpeedScale(float MIKKIMGJLHB) { }

	// RVA: 0x61FDAF0 Offset: 0x61FDAF0 VA: 0x61FDAF0 Slot: 194
	public float GetCurrentMaxSpeed() { }

	// RVA: 0x61FDB50 Offset: 0x61FDB50 VA: 0x61FDB50 Slot: 195
	public float GetCurrentMaxHighYSpeed() { }

	// RVA: 0x61FDBB0 Offset: 0x61FDBB0 VA: 0x61FDBB0 Slot: 196
	public void SetDriverSpeedScale(float MIKKIMGJLHB) { }

	// RVA: 0x61FDC20 Offset: 0x61FDC20 VA: 0x61FDC20 Slot: 197
	public float GetDriverSpeedScale() { }

	// RVA: 0x61FDC80 Offset: 0x61FDC80 VA: 0x61FDC80 Slot: 198
	public void LockMaxSpeed(float KJFCIJHFHHM) { }

	// RVA: 0x61FDCF0 Offset: 0x61FDCF0 VA: 0x61FDCF0 Slot: 199
	public void UnLockMaxSpeed() { }

	// RVA: 0x61FDD4C Offset: 0x61FDD4C VA: 0x61FDD4C Slot: 200
	public void UpdateVehicleSpeed(float PCMJBGCOEMN, float HOBIAEEIOPJ) { }

	// RVA: 0x61FDDC4 Offset: 0x61FDDC4 VA: 0x61FDDC4 Slot: 201
	public void UpdateVehicleSteerAngle(float KBIIGAAFJBL) { }

	// RVA: 0x61FDE34 Offset: 0x61FDE34 VA: 0x61FDE34 Slot: 202
	public void VehicleLazyFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x61FDEAC Offset: 0x61FDEAC VA: 0x61FDEAC Slot: 203
	public void VehicleLasyUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	[IDTag(0)]
	// RVA: 0x61FDF24 Offset: 0x61FDF24 VA: 0x61FDF24 Slot: 204
	public void VehicleUpdateInput(bool HLFBFFIAEEL, bool MHJBALOJNHD, Vector3 FBGMAMGKDJM) { }

	[IDTag(1)]
	// RVA: 0x61FDFCC Offset: 0x61FDFCC VA: 0x61FDFCC Slot: 205
	public void VehicleUpdateInput(float HLFBFFIAEEL, float MHJBALOJNHD, Vector3 FBGMAMGKDJM) { }

	// RVA: 0x61FE074 Offset: 0x61FE074 VA: 0x61FE074 Slot: 206
	public void KillEngine() { }

	// RVA: 0x61FE0D0 Offset: 0x61FE0D0 VA: 0x61FE0D0 Slot: 207
	public void StartEngine() { }

	// RVA: 0x61FE12C Offset: 0x61FE12C VA: 0x61FE12C Slot: 208
	public int GetWheelType(GameObject APDNDLCPIGF) { }

	// RVA: 0x61FE328 Offset: 0x61FE328 VA: 0x61FE328 Slot: 209
	public void StartBoost(float CBLBAPCGJKG, float KOLAMDENAOM, float NGIDOGAOBPK, bool POHDGPOFCCN = false) { }

	// RVA: 0x61FE3BC Offset: 0x61FE3BC VA: 0x61FE3BC Slot: 210
	public void StopBoost() { }

	// RVA: 0x61FE418 Offset: 0x61FE418 VA: 0x61FE418 Slot: 211
	public void SetJumpHeightRate(float LHLGBJPNHLI) { }

	// RVA: 0x61FE488 Offset: 0x61FE488 VA: 0x61FE488 Slot: 212
	public void SetHightSpeedSteerAngleRate(float LHLGBJPNHLI) { }

	// RVA: 0x61FE4F8 Offset: 0x61FE4F8 VA: 0x61FE4F8 Slot: 213
	public void SetEngineTorqueRate(float LHLGBJPNHLI) { }

	// RVA: 0x61FE568 Offset: 0x61FE568 VA: 0x61FE568 Slot: 214
	public void SetBrakeTorqueRate(float LHLGBJPNHLI) { }

	// RVA: 0x61FE5D8 Offset: 0x61FE5D8 VA: 0x61FE5D8 Slot: 215
	public float GetEngineTorqueRate() { }

	// RVA: 0x61FE638 Offset: 0x61FE638 VA: 0x61FE638 Slot: 216
	public float GetBrakeTorqueRate() { }

	// RVA: 0x61FE698 Offset: 0x61FE698 VA: 0x61FE698 Slot: 217
	public void ForceStop() { }

	// RVA: 0x61FE6F4 Offset: 0x61FE6F4 VA: 0x61FE6F4 Slot: 126
	public override void Explode(float FJEKAPJANOD) { }

	// RVA: 0x61FB77C Offset: 0x61FB77C VA: 0x61FB77C
	private void MNHPKCLNLNH() { }

	// RVA: 0x61FA470 Offset: 0x61FA470 VA: 0x61FA470
	public bool IsInWall() { }

	// RVA: 0x61FE9D4 Offset: 0x61FE9D4 VA: 0x61FE9D4 Slot: 134
	protected override void CJAEFHHEKMJ() { }

	// RVA: 0x61FEA50 Offset: 0x61FEA50 VA: 0x61FEA50 Slot: 135
	protected override void AMOKNKFFDMP() { }

	// RVA: 0x61FEB70 Offset: 0x61FEB70 VA: 0x61FEB70 Slot: 153
	public override string GetIconInMap() { }

	// RVA: 0x61FEBF8 Offset: 0x61FEBF8 VA: 0x61FEBF8 Slot: 154
	public override bool IsLimitTimeUsage() { }

	// RVA: 0x61FEC58 Offset: 0x61FEC58 VA: 0x61FEC58
	public void .ctor() { }

	// RVA: 0x61FEDCC Offset: 0x61FEDCC VA: 0x61FEDCC
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x61FEDD4 Offset: 0x61FEDD4 VA: 0x61FEDD4
	public void <>iFixBaseProxy_SetVehicleData(LDDOLCACKHH P0, VehicleConfigData P1, int P2) { }

	// RVA: 0x61FEDDC Offset: 0x61FEDDC VA: 0x61FEDDC
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x61FEDE4 Offset: 0x61FEDE4 VA: 0x61FEDE4
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x61FEDEC Offset: 0x61FEDEC VA: 0x61FEDEC
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x61FEDF4 Offset: 0x61FEDF4 VA: 0x61FEDF4
	public void <>iFixBaseProxy_SyncVehicleStable(bool P0) { }

	// RVA: 0x61FEDFC Offset: 0x61FEDFC VA: 0x61FEDFC
	public byte <>iFixBaseProxy_GetCurrentPackedOp() { }

	// RVA: 0x61FEE04 Offset: 0x61FEE04 VA: 0x61FEE04
	public void <>iFixBaseProxy_INAIFOFNGKG(bool P0) { }

	// RVA: 0x61FEE0C Offset: 0x61FEE0C VA: 0x61FEE0C
	public void <>iFixBaseProxy_IGLLNPKFMMC(bool P0) { }

	// RVA: 0x61FEE14 Offset: 0x61FEE14 VA: 0x61FEE14
	public void <>iFixBaseProxy_SetupCamera(VehicleDriverCamera P0) { }

	// RVA: 0x61FEE1C Offset: 0x61FEE1C VA: 0x61FEE1C
	public bool <>iFixBaseProxy_SetSeat(int P0, HMGPJFPFGNN P1) { }

	// RVA: 0x61FEE50 Offset: 0x61FEE50 VA: 0x61FEE50
	public void <>iFixBaseProxy_SetPassergerWeapon(int P0, HMGPJFPFGNN P1) { }

	// RVA: 0x61FEE84 Offset: 0x61FEE84 VA: 0x61FEE84
	public void <>iFixBaseProxy_IBBPAOJALHH(Dictionary<string, VehicleControllerInfo> P0) { }

	// RVA: 0x61FEE8C Offset: 0x61FEE8C VA: 0x61FEE8C
	public void <>iFixBaseProxy_Explode(float P0) { }

	// RVA: 0x61FEE94 Offset: 0x61FEE94 VA: 0x61FEE94
	public void <>iFixBaseProxy_CJAEFHHEKMJ() { }

	// RVA: 0x61FEE9C Offset: 0x61FEE9C VA: 0x61FEE9C
	public void <>iFixBaseProxy_AMOKNKFFDMP() { }

	// RVA: 0x61FEEA4 Offset: 0x61FEEA4 VA: 0x61FEEA4
	public string <>iFixBaseProxy_GetIconInMap() { }

	// RVA: 0x61FEEAC Offset: 0x61FEEAC VA: 0x61FEEAC
	public bool <>iFixBaseProxy_IsLimitTimeUsage() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum JBPJGMHBNJJ // TypeDefIndex: 35282
{

	// Fields
	public int value__; // 0x0
	public const Helicopter.JBPJGMHBNJJ Loop = 0;
	public const Helicopter.JBPJGMHBNJJ Start = 1;
	public const Helicopter.JBPJGMHBNJJ MoveLow = 2;
	public const Helicopter.JBPJGMHBNJJ MoveHigh = 3;
	public const Helicopter.JBPJGMHBNJJ AutoDwon = 4;
	public const Helicopter.JBPJGMHBNJJ Upper = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class BNBDJHANNJL : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35283
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Helicopter GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x61FA8CC Offset: 0x61FA8CC VA: 0x61FA8CC
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x61FEEB4 Offset: 0x61FEEB4 VA: 0x61FEEB4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x61FEEB8 Offset: 0x61FEEB8 VA: 0x61FEEB8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x61FEFA4 Offset: 0x61FEFA4 VA: 0x61FEFA4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x61FEFAC Offset: 0x61FEFAC VA: 0x61FEFAC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x61FEFEC Offset: 0x61FEFEC VA: 0x61FEFEC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class LLJOEEEMILJ : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35284
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public int JIOKDBGLBFC; // 0x20
	private int HONMIAGDKJA; // 0x24

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x61FB724 Offset: 0x61FB724 VA: 0x61FB724
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x61FEFF4 Offset: 0x61FEFF4 VA: 0x61FEFF4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x61FEFF8 Offset: 0x61FEFF8 VA: 0x61FEFF8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x61FF210 Offset: 0x61FF210 VA: 0x61FF210 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x61FF218 Offset: 0x61FF218 VA: 0x61FF218 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x61FF258 Offset: 0x61FF258 VA: 0x61FF258 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class ICHEINEOAGF : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35285
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	private int HONMIAGDKJA; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x61FB750 Offset: 0x61FB750 VA: 0x61FB750
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x61FF260 Offset: 0x61FF260 VA: 0x61FF260 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x61FF264 Offset: 0x61FF264 VA: 0x61FF264 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x61FF3C0 Offset: 0x61FF3C0 VA: 0x61FF3C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x61FF3C8 Offset: 0x61FF3C8 VA: 0x61FF3C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x61FF408 Offset: 0x61FF408 VA: 0x61FF408 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
