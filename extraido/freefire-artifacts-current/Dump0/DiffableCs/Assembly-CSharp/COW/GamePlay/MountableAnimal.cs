// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class MountableAnimal : AmphibiousVehicle // TypeDefIndex: 35295
{

	// Fields
	public Transform FrontPivot; // 0x4F8
	public Transform BackPivot; // 0x500
	public string[] DefaultSkinResourceNames; // 0x508
	public float WalkMaxSpeedScale; // 0x510
	public float InWaterMaxSpeedScale; // 0x514
	public float FireMaxSpeedScale; // 0x518
	public HorseParam horseParam; // 0x520
	public float JumpTime; // 0x528
	public float JumpMaxAngle; // 0x52C
	public float MinAirTimeToAllowJump; // 0x530
	public float stopKeepLerpMove; // 0x534
	public float keepMoveStateDuringIdle; // 0x538
	public float Fix3pJumpVelFrame; // 0x53C
	private float MLONBKGMOGK; // 0x540
	private float AIDGMIAIFMD; // 0x544
	private float DPGOMABJJJJ; // 0x548
	private float IFADLMGKPFD; // 0x54C
	private bool HJODCBEFAKC; // 0x550
	public float PivotHeight; // 0x554
	public float OffSetHeight; // 0x558
	public float checkLandDeltaTime; // 0x55C
	public float CheckFallHeight; // 0x560
	private MountableAnimalAnimator OOCGEBHFMHE; // 0x568
	private Player AEEAHADGOAM; // 0x570
	public HorseObstacleAvoidance m_ObstacleAvoidance; // 0x578
	private Transform LCDKEMDOGMG; // 0x580
	private Transform JAIKKGFEDBO; // 0x588
	private float GMLDBGDFOOL; // 0x590
	private Queue<Vector3> OGLLKGMOMLN; // 0x598
	private Vector3 IAJPPMPJNLG; // 0x5A0
	private Vector3 PADJCOJJGML; // 0x5AC
	private Vector3 BOMMACPILEN; // 0x5B8
	private bool MKNALOLAPBO; // 0x5C4
	private bool CNBCMGMCDEA; // 0x5C5
	private bool PAJABMPFCHM; // 0x5C6
	private bool POHDBPPOEGI; // 0x5C7
	private float CPGNMPONJFG; // 0x5C8
	private static int HDGPGBNHJKL; // 0x0
	private readonly EntityVisualEffectManager OJALKDKIIOI; // 0x5D0
	private VisualInstanceHolder HKBPHIDFGIF; // 0x5D8
	private JNHPMNJDKEN KELLLEFMJIB; // 0x5E0
	private float GLIHCABCLHL; // 0x5E8
	private float MNOMOKBDFOE; // 0x5EC
	private float GKANJECLOCK; // 0x5F0
	public float SteerSmoothFactor; // 0x5F4
	private float CDDDBOMHACH; // 0x5F8
	private Func<Collider, bool> HDGHFBOIFPM; // 0x600
	public HorseColliderOpt horseColliderOpt; // 0x608
	public CustomBounds[] m_CustomBounds; // 0x610
	private bool FGCAOGFLICA; // 0x618
	private GameObject FKHGHLINPEK; // 0x620

	// Properties
	public float HKCOHFLHJOJ { get; set; }
	public override EControlMode JDBBCPMPJDB { get; }
	public override bool ONLICECHLIB { get; }

	// Methods

	// RVA: 0x6204F84 Offset: 0x6204F84 VA: 0x6204F84
	public float get_JumpMaxHeight() { }

	// RVA: 0x6204FE4 Offset: 0x6204FE4 VA: 0x6204FE4
	public void set_JumpMaxHeight(float JMBIHKHIHFF) { }

	// RVA: 0x62051E0 Offset: 0x62051E0 VA: 0x62051E0 Slot: 98
	public override EControlMode get_ControlMode() { }

	// RVA: 0x6205240 Offset: 0x6205240 VA: 0x6205240 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x62054F8 Offset: 0x62054F8 VA: 0x62054F8 Slot: 103
	public override void ApplyVechileControl(CIIDHGBAIPC CBIFFLFBINA, Vector3 FBGMAMGKDJM) { }

	// RVA: 0x6205F84 Offset: 0x6205F84 VA: 0x6205F84
	private void HPDMLOKCFIO(CIIDHGBAIPC CBIFFLFBINA, ref Vector3 FBGMAMGKDJM) { }

	// RVA: 0x62061EC Offset: 0x62061EC VA: 0x62061EC
	private bool CAEPMHFICAH() { }

	// RVA: 0x62063D8 Offset: 0x62063D8 VA: 0x62063D8
	private bool EBPFOCNPGHP() { }

	// RVA: 0x620684C Offset: 0x620684C VA: 0x620684C
	private bool CPLJLCJHPPM(Vector3 JPONPIIILIK) { }

	// RVA: 0x6206AC0 Offset: 0x6206AC0 VA: 0x6206AC0
	private static bool LNBGANLNOGK(Vector3 OKPODCOONEK, Vector3 JPONPIIILIK, float NCMAKBIPPDN, float CNBJENCPENB, float COAEPCNOMMO, int IAFEKOKHCND, float HHDHNMJMMCM, float IOMOEBJBMCK, float MEPFDHBODGD) { }

	// RVA: 0x6206D1C Offset: 0x6206D1C VA: 0x6206D1C Slot: 136
	public override bool get_IsJumping() { }

	// RVA: 0x6206DA4 Offset: 0x6206DA4 VA: 0x6206DA4 Slot: 174
	protected override void GEDCFMMKDOI(HIGBFPGGPLF PACALFLMOPP) { }

	// RVA: 0x6207A9C Offset: 0x6207A9C VA: 0x6207A9C Slot: 111
	public override void RequestAutoDrive(bool GCDNEOOIDCF) { }

	// RVA: 0x6207B28 Offset: 0x6207B28 VA: 0x6207B28 Slot: 110
	public override void StartAutoDrive() { }

	// RVA: 0x6207B94 Offset: 0x6207B94 VA: 0x6207B94 Slot: 148
	public override void SyncVehicleStable(bool HCAMMFGKPCP) { }

	// RVA: 0x6207E84 Offset: 0x6207E84 VA: 0x6207E84 Slot: 130
	public override AnimationID GetAnimName() { }

	// RVA: 0x6207F7C Offset: 0x6207F7C VA: 0x6207F7C
	public AnimationID GetPassengerAnimName() { }

	// RVA: 0x6208240 Offset: 0x6208240 VA: 0x6208240 Slot: 118
	protected override void IGLLNPKFMMC(bool LNNELHKPJFC) { }

	// RVA: 0x62087D0 Offset: 0x62087D0 VA: 0x62087D0 Slot: 99
	public override void SetEnterLevelTrigger(VehicleCollision PIOBPFEFNBH, Collider IOKLCGOOKLO, bool IBMGBFJHMAH) { }

	// RVA: 0x6208930 Offset: 0x6208930 VA: 0x6208930 Slot: 131
	public override void SyncChangeShape(byte JBIJFIGOFMH) { }

	// RVA: 0x6208AD0 Offset: 0x6208AD0 VA: 0x6208AD0 Slot: 121
	public override void SetupCamera(VehicleDriverCamera EJEOIJHHHGE) { }

	// RVA: 0x6208B4C Offset: 0x6208B4C VA: 0x6208B4C Slot: 119
	public override bool SetSeat(int GHGJEKDHLEN, HMGPJFPFGNN HEMMGKMEMIJ) { }

	// RVA: 0x6209568 Offset: 0x6209568 VA: 0x6209568 Slot: 150
	protected override void FODPNPLKMLO(VehicleSkinInfoBase EHIAKCHAABD) { }

	// RVA: 0x620A5E4 Offset: 0x620A5E4 VA: 0x620A5E4
	private Transform CDMFMEJMIIK() { }

	// RVA: 0x6209E8C Offset: 0x6209E8C VA: 0x6209E8C
	private void CDCHCMBJHOG(Player MMMHPMGFDIE) { }

	// RVA: 0x6209C50 Offset: 0x6209C50 VA: 0x6209C50
	private void CMJAFHLDBLP() { }

	// RVA: 0x620A748 Offset: 0x620A748 VA: 0x620A748 Slot: 114
	protected override void OMGJGMJKGOM() { }

	// RVA: 0x620A7B8 Offset: 0x620A7B8 VA: 0x620A7B8 Slot: 115
	protected override void LAHBBIBCCDC(Player EBJFCDMDKEM) { }

	// RVA: 0x620AD6C Offset: 0x620AD6C VA: 0x620AD6C Slot: 153
	public override string GetIconInMap() { }

	// RVA: 0x620ADF4 Offset: 0x620ADF4 VA: 0x620ADF4 Slot: 166
	public override string GetTeammateVehicleIcon() { }

	// RVA: 0x620AE7C Offset: 0x620AE7C VA: 0x620AE7C Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x620BBB8 Offset: 0x620BBB8 VA: 0x620BBB8
	private void OFGKPJEGCKA() { }

	// RVA: 0x620BDF0 Offset: 0x620BDF0 VA: 0x620BDF0
	private void COCLGFDMDDM() { }

	// RVA: 0x6207118 Offset: 0x6207118 VA: 0x6207118
	private void DNODILDPPPF() { }

	// RVA: 0x620C508 Offset: 0x620C508 VA: 0x620C508
	private void PGOEGFDCLNB() { }

	// RVA: 0x620B4F0 Offset: 0x620B4F0 VA: 0x620B4F0
	private void EMDIJDLCHNE(Vector3 COOGAAHGEIB, float JFNNEFJACOK) { }

	// RVA: 0x620C8A0 Offset: 0x620C8A0 VA: 0x620C8A0 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x620D0E4 Offset: 0x620D0E4 VA: 0x620D0E4 Slot: 107
	protected override void HHEBCAMIDAA() { }

	// RVA: 0x620D4C4 Offset: 0x620D4C4 VA: 0x620D4C4
	private bool HNJLPLMAKHJ(Collider ONDAHBAMEEP) { }

	// RVA: 0x620B8B0 Offset: 0x620B8B0 VA: 0x620B8B0
	protected Vector3 ELHPFNPEEKJ(bool FAEPCDHNMFB = false) { }

	// RVA: 0x620CBB0 Offset: 0x620CBB0 VA: 0x620CBB0
	private bool HNJFCOPOCAF() { }

	// RVA: 0x620D600 Offset: 0x620D600 VA: 0x620D600 Slot: 156
	public override bool CanDriverFire() { }

	// RVA: 0x620D670 Offset: 0x620D670 VA: 0x620D670 Slot: 65
	public override bool NeedAssit() { }

	// RVA: 0x620D730 Offset: 0x620D730 VA: 0x620D730 Slot: 66
	public override bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x620D7D8 Offset: 0x620D7D8 VA: 0x620D7D8 Slot: 67
	public override bool IsSameTeamWithPlayerID(HMGPJFPFGNN IFAFBFBKMDG) { }

	// RVA: 0x620D9D4 Offset: 0x620D9D4 VA: 0x620D9D4 Slot: 62
	public override Vector3 GetAttackableCenterWS() { }

	// RVA: 0x620DBA0 Offset: 0x620DBA0 VA: 0x620DBA0 Slot: 158
	public override void ForceBrake() { }

	// RVA: 0x620DCA4 Offset: 0x620DCA4 VA: 0x620DCA4
	private void HNGIMGOLELK(float OABGHOOGAPH) { }

	// RVA: 0x620E264 Offset: 0x620E264 VA: 0x620E264 Slot: 157
	public override void ForceStop(bool EGBAHLHIDOI = false) { }

	// RVA: 0x620E554 Offset: 0x620E554 VA: 0x620E554
	private void JMJHNFHIEJC() { }

	// RVA: 0x6207068 Offset: 0x6207068 VA: 0x6207068
	private void CFDFDEDOFOD() { }

	// RVA: 0x620E7D0 Offset: 0x620E7D0 VA: 0x620E7D0
	private void KMBNGLJGOJB() { }

	// RVA: 0x620E830 Offset: 0x620E830 VA: 0x620E830
	private void CBEMLHOFKCB() { }

	// RVA: 0x6205A4C Offset: 0x6205A4C VA: 0x6205A4C
	private bool EJKNCMMECBM() { }

	// RVA: 0x620E988 Offset: 0x620E988 VA: 0x620E988 Slot: 160
	public override bool IsBrakeTurning() { }

	// RVA: 0x620EA5C Offset: 0x620EA5C VA: 0x620EA5C Slot: 161
	public override bool ShouldAlignAimToVehicleForward() { }

	// RVA: 0x620EB60 Offset: 0x620EB60 VA: 0x620EB60
	private bool IPBHHHBIMKA(float KLAEAOEAPNJ, out float BOBMBCFODKM) { }

	// RVA: 0x6205B24 Offset: 0x6205B24 VA: 0x6205B24
	private void FLJCLFNIOOK(Vector3 FBGMAMGKDJM) { }

	// RVA: 0x620EF60 Offset: 0x620EF60 VA: 0x620EF60 Slot: 159
	public override bool IsMoving() { }

	// RVA: 0x620F114 Offset: 0x620F114 VA: 0x620F114 Slot: 162
	public override bool CanRequestOverdrive() { }

	// RVA: 0x620F30C Offset: 0x620F30C VA: 0x620F30C Slot: 163
	public override void RemoveForDestroy(bool HJBFKDAEBJE) { }

	// RVA: 0x620F4AC Offset: 0x620F4AC VA: 0x620F4AC
	private void MNKGJEFEIPC() { }

	// RVA: 0x620FB00 Offset: 0x620FB00 VA: 0x620FB00 Slot: 164
	public override ResourceID GetDustResourceID() { }

	// RVA: 0x620FBBC Offset: 0x620FBBC VA: 0x620FBBC Slot: 165
	public override ResourceID GetSpeedLineEffect() { }

	// RVA: 0x620FC78 Offset: 0x620FC78 VA: 0x620FC78 Slot: 100
	protected override void IJADCOHKFPI() { }

	// RVA: 0x620FE14 Offset: 0x620FE14 VA: 0x620FE14 Slot: 123
	protected override ResourceID ODKOMAFHOAC() { }

	// RVA: 0x620FF58 Offset: 0x620FF58 VA: 0x620FF58 Slot: 129
	protected override void OONDOLPOFCN(Collision DKNFKCFMLOI) { }

	// RVA: 0x6210070 Offset: 0x6210070 VA: 0x6210070 Slot: 105
	protected override bool AOBACIDKBEG(Collider PKINKLNLCAM) { }

	// RVA: 0x6210104 Offset: 0x6210104 VA: 0x6210104
	private bool IDJIJAKBPOO(Player DKJHHNCOGOJ, Collider PKINKLNLCAM) { }

	// RVA: 0x620A314 Offset: 0x620A314 VA: 0x620A314
	public void SetPilotMode(byte JDDCOOFIPFN, byte PJNPMDCNNCA) { }

	// RVA: 0x6210418 Offset: 0x6210418 VA: 0x6210418 Slot: 167
	public override void RefreshIdleHoldWeaponAnim() { }

	// RVA: 0x6210574 Offset: 0x6210574 VA: 0x6210574
	public void RefreshPassengerHoldWeaponAnim(Player EBJFCDMDKEM) { }

	[IDTag(1)]
	// RVA: 0x6210478 Offset: 0x6210478 VA: 0x6210478
	private void GBKBNPGHMDF() { }

	[IDTag(0)]
	// RVA: 0x620A0E0 Offset: 0x620A0E0 VA: 0x620A0E0
	private void GBKBNPGHMDF(Player EBJFCDMDKEM) { }

	// RVA: 0x6210700 Offset: 0x6210700 VA: 0x6210700
	private uint EBLFBDGEDDF(LLKBKJNHFAO HPAKKCNDGNG) { }

	// RVA: 0x6210778 Offset: 0x6210778 VA: 0x6210778 Slot: 168
	public override void RefreshHealState() { }

	// RVA: 0x6210A3C Offset: 0x6210A3C VA: 0x6210A3C Slot: 169
	public override ResourceID GetWeaponHitEffect() { }

	// RVA: 0x6210AF8 Offset: 0x6210AF8 VA: 0x6210AF8 Slot: 170
	public override ResourceID GetWeaponHitSound() { }

	// RVA: 0x6210BB4 Offset: 0x6210BB4 VA: 0x6210BB4 Slot: 171
	public override ResourceID GetHitSound() { }

	// RVA: 0x6210C70 Offset: 0x6210C70 VA: 0x6210C70 Slot: 172
	protected override Bounds IGFFONOLEGN(Transform APLOHOJKLAG, bool DJKABDLOOLH = false) { }

	// RVA: 0x6210D4C Offset: 0x6210D4C VA: 0x6210D4C Slot: 173
	public override bool CanIgnoreAimAssistBySkill() { }

	// RVA: 0x6210DF8 Offset: 0x6210DF8 VA: 0x6210DF8 Slot: 124
	protected override void COGIJPIHEON(bool JBIJFIGOFMH) { }

	// RVA: 0x6211098 Offset: 0x6211098 VA: 0x6211098 Slot: 155
	public override void PlayEffect(uint EPAFLCAHJMH) { }

	// RVA: 0x6211294 Offset: 0x6211294 VA: 0x6211294 Slot: 106
	protected override bool JJJGECHHGEL() { }

	// RVA: 0x6211350 Offset: 0x6211350 VA: 0x6211350
	public void .ctor() { }

	// RVA: 0x62114F8 Offset: 0x62114F8 VA: 0x62114F8
	public EControlMode <>iFixBaseProxy_get_ControlMode() { }

	// RVA: 0x6211500 Offset: 0x6211500 VA: 0x6211500
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x6211508 Offset: 0x6211508 VA: 0x6211508
	public void <>iFixBaseProxy_ApplyVechileControl(CIIDHGBAIPC P0, Vector3 P1) { }

	// RVA: 0x6211510 Offset: 0x6211510 VA: 0x6211510
	public bool <>iFixBaseProxy_get_IsJumping() { }

	// RVA: 0x6211518 Offset: 0x6211518 VA: 0x6211518
	public void <>iFixBaseProxy_GEDCFMMKDOI(HIGBFPGGPLF P0) { }

	// RVA: 0x6211520 Offset: 0x6211520 VA: 0x6211520
	public void <>iFixBaseProxy_RequestAutoDrive(bool P0) { }

	// RVA: 0x6211528 Offset: 0x6211528 VA: 0x6211528
	public void <>iFixBaseProxy_StartAutoDrive() { }

	// RVA: 0x6211530 Offset: 0x6211530 VA: 0x6211530
	public void <>iFixBaseProxy_SyncVehicleStable(bool P0) { }

	// RVA: 0x6211538 Offset: 0x6211538 VA: 0x6211538
	public AnimationID <>iFixBaseProxy_GetAnimName() { }

	// RVA: 0x6211540 Offset: 0x6211540 VA: 0x6211540
	public void <>iFixBaseProxy_IGLLNPKFMMC(bool P0) { }

	// RVA: 0x6211548 Offset: 0x6211548 VA: 0x6211548
	public void <>iFixBaseProxy_SetEnterLevelTrigger(VehicleCollision P0, Collider P1, bool P2) { }

	// RVA: 0x6211550 Offset: 0x6211550 VA: 0x6211550
	public void <>iFixBaseProxy_SyncChangeShape(byte P0) { }

	// RVA: 0x6211558 Offset: 0x6211558 VA: 0x6211558
	public void <>iFixBaseProxy_SetupCamera(VehicleDriverCamera P0) { }

	// RVA: 0x6211560 Offset: 0x6211560 VA: 0x6211560
	public bool <>iFixBaseProxy_SetSeat(int P0, HMGPJFPFGNN P1) { }

	// RVA: 0x6211594 Offset: 0x6211594 VA: 0x6211594
	public void <>iFixBaseProxy_FODPNPLKMLO(VehicleSkinInfoBase P0) { }

	// RVA: 0x621159C Offset: 0x621159C VA: 0x621159C
	public void <>iFixBaseProxy_OMGJGMJKGOM() { }

	// RVA: 0x62115A4 Offset: 0x62115A4 VA: 0x62115A4
	public void <>iFixBaseProxy_LAHBBIBCCDC(Player P0) { }

	// RVA: 0x62115AC Offset: 0x62115AC VA: 0x62115AC
	public string <>iFixBaseProxy_GetIconInMap() { }

	// RVA: 0x62115B4 Offset: 0x62115B4 VA: 0x62115B4
	public string <>iFixBaseProxy_GetTeammateVehicleIcon() { }

	// RVA: 0x62115BC Offset: 0x62115BC VA: 0x62115BC
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x62115C4 Offset: 0x62115C4 VA: 0x62115C4
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x62115CC Offset: 0x62115CC VA: 0x62115CC
	public void <>iFixBaseProxy_HHEBCAMIDAA() { }

	// RVA: 0x62115D4 Offset: 0x62115D4 VA: 0x62115D4
	public bool <>iFixBaseProxy_CanDriverFire() { }

	// RVA: 0x62115DC Offset: 0x62115DC VA: 0x62115DC
	public bool <>iFixBaseProxy_NeedAssit() { }

	// RVA: 0x62115E4 Offset: 0x62115E4 VA: 0x62115E4
	public bool <>iFixBaseProxy_CanAssitByWeapon(Player P0, LLKBKJNHFAO P1) { }

	// RVA: 0x62115EC Offset: 0x62115EC VA: 0x62115EC
	public bool <>iFixBaseProxy_IsSameTeamWithPlayerID(HMGPJFPFGNN P0) { }

	// RVA: 0x6211620 Offset: 0x6211620 VA: 0x6211620
	public Vector3 <>iFixBaseProxy_GetAttackableCenterWS() { }

	// RVA: 0x6211628 Offset: 0x6211628 VA: 0x6211628
	public void <>iFixBaseProxy_ForceBrake() { }

	// RVA: 0x6211630 Offset: 0x6211630 VA: 0x6211630
	public void <>iFixBaseProxy_ForceStop(bool P0) { }

	// RVA: 0x6211638 Offset: 0x6211638 VA: 0x6211638
	public bool <>iFixBaseProxy_IsBrakeTurning() { }

	// RVA: 0x6211640 Offset: 0x6211640 VA: 0x6211640
	public bool <>iFixBaseProxy_ShouldAlignAimToVehicleForward() { }

	// RVA: 0x6211648 Offset: 0x6211648 VA: 0x6211648
	public bool <>iFixBaseProxy_IsMoving() { }

	// RVA: 0x6211650 Offset: 0x6211650 VA: 0x6211650
	public bool <>iFixBaseProxy_CanRequestOverdrive() { }

	// RVA: 0x6211658 Offset: 0x6211658 VA: 0x6211658
	public void <>iFixBaseProxy_RemoveForDestroy(bool P0) { }

	// RVA: 0x6211660 Offset: 0x6211660 VA: 0x6211660
	public ResourceID <>iFixBaseProxy_GetDustResourceID() { }

	// RVA: 0x6211668 Offset: 0x6211668 VA: 0x6211668
	public ResourceID <>iFixBaseProxy_GetSpeedLineEffect() { }

	// RVA: 0x6211670 Offset: 0x6211670 VA: 0x6211670
	public void <>iFixBaseProxy_IJADCOHKFPI() { }

	// RVA: 0x6211678 Offset: 0x6211678 VA: 0x6211678
	public ResourceID <>iFixBaseProxy_ODKOMAFHOAC() { }

	// RVA: 0x6211680 Offset: 0x6211680 VA: 0x6211680
	public void <>iFixBaseProxy_OONDOLPOFCN(Collision P0) { }

	// RVA: 0x6211688 Offset: 0x6211688 VA: 0x6211688
	public bool <>iFixBaseProxy_AOBACIDKBEG(Collider P0) { }

	// RVA: 0x6211690 Offset: 0x6211690 VA: 0x6211690
	public void <>iFixBaseProxy_RefreshIdleHoldWeaponAnim() { }

	// RVA: 0x6211698 Offset: 0x6211698 VA: 0x6211698
	public void <>iFixBaseProxy_RefreshHealState() { }

	// RVA: 0x62116A0 Offset: 0x62116A0 VA: 0x62116A0
	public ResourceID <>iFixBaseProxy_GetWeaponHitEffect() { }

	// RVA: 0x62116A8 Offset: 0x62116A8 VA: 0x62116A8
	public ResourceID <>iFixBaseProxy_GetWeaponHitSound() { }

	// RVA: 0x62116B0 Offset: 0x62116B0 VA: 0x62116B0
	public ResourceID <>iFixBaseProxy_GetHitSound() { }

	// RVA: 0x62116B8 Offset: 0x62116B8 VA: 0x62116B8
	public Bounds <>iFixBaseProxy_IGFFONOLEGN(Transform P0, bool P1) { }

	// RVA: 0x62116C0 Offset: 0x62116C0 VA: 0x62116C0
	public bool <>iFixBaseProxy_CanIgnoreAimAssistBySkill() { }

	// RVA: 0x62116C8 Offset: 0x62116C8 VA: 0x62116C8
	public void <>iFixBaseProxy_COGIJPIHEON(bool P0) { }

	// RVA: 0x62116D0 Offset: 0x62116D0 VA: 0x62116D0
	public void <>iFixBaseProxy_PlayEffect(uint P0) { }

	// RVA: 0x62116D8 Offset: 0x62116D8 VA: 0x62116D8
	public bool <>iFixBaseProxy_JJJGECHHGEL() { }
}
