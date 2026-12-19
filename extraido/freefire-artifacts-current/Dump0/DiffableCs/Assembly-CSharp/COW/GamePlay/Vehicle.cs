// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class Vehicle : AttackableEntity, DINIFPDHMOP, JOOIOMGCLOO, JMFCHMAHLBB, NNPBPAGCGAA<LevelMissile>, PPKHMMIJKJN, IPVSItemActive, MOIBDFMJKDI, IEventContext // TypeDefIndex: 37958
{

	// Fields
	private const float JEOBIFAIKEK = 3.6;
	private const float LEAHEFAJMLG = 0.5;
	private const float HDLOELHAJFA = 0.1;
	private static Vector3 MCLCDFILIGK; // 0x0
	private static float HMKJKENAGDM; // 0xC
	private static float HPGGDKLONKF; // 0x10
	private const uint FCJDPGHODLB = 119;
	private Dictionary<int, float> PEACDKKPGFC; // 0x88
	public const uint ISVISIBLE_STREAMER = 4;
	public const uint ISVISIBLE_ONBOARD = 8;
	public const uint ISVISIBLE_UGC = 16;
	protected BitArrayBoolean PIFFEEMFDCA; // 0x90
	private static Dictionary<int, ResourceID> LMDNBPEADHB; // 0x18
	protected VehicleControllerInterface KEPMGCOONNJ; // 0x98
	private CarAudioComponent LFHPCGHLFNF; // 0xA0
	protected VehicleSkinInfoBase FDDDEPJEKIE; // 0xA8
	protected VehicleSkinInfoBase CMJJCIIGODM; // 0xB0
	public BaseLevelObjectRendererCollection RendererCollector; // 0xB8
	public VehicleSkinPropertyData SkinPropData; // 0xC0
	protected uint GGHNEHIEOIL; // 0xC8
	protected bool NOEHBEGDGLM; // 0xCC
	protected ResourceID PFHCMFFHMOF; // 0xD0
	public string m_VehicleDefaultResourceName; // 0xD8
	public float m_CameraHeightScale; // 0xE0
	public float m_CameraDistanceScale; // 0xE4
	public float m_CameraMinPitch; // 0xE8
	public float m_CameraMaxPitch; // 0xEC
	public Vector3 CameraPosOffset; // 0xF0
	public float m_CameraHeightScale_PassengerFire; // 0xFC
	public float m_CameraDistanceScale_PassengerFire; // 0x100
	public bool m_CanPassengerSteering; // 0x104
	public bool m_UpdateAnimSteerAngle; // 0x105
	public bool m_UpdateAnimSteerAngleHD; // 0x106
	public Player DriverPlayer; // 0x108
	protected ADPILIKFBAN JMHANNOLKPF; // 0x110
	public BoxCollider LevelTrigger; // 0x118
	public LevelVehicle LevelVehicle; // 0x120
	public Rigidbody VehicleRigidBody; // 0x128
	public GameObject[] HideAfterBroken; // 0x130
	public bool EnableSetSeatVisible; // 0x138
	public GameObject DriverSeat; // 0x140
	public GameObject[] PassengerSeat; // 0x148
	private ResourceID NEMGHLMMGIB; // 0x150
	public Transform[] GetOffPositions; // 0x158
	public Vehicle.SmokeParam[] SmokeParams; // 0x160
	public Transform ExplodePoint1; // 0x168
	public Transform ExplodePoint2; // 0x170
	public const int DRIVER_SEAT_INDEX = 0;
	protected Vector3 LEKGADKJLPH; // 0x178
	private Vector3 CCJAEFCDCMI; // 0x184
	protected Vector3 ICHMPMNFAKH; // 0x190
	public HMGPJFPFGNN LastDriver; // 0x1A0
	private WheelCollider[] PHHFNOOMCEJ; // 0x1B8
	protected bool KLGNFCICNHB; // 0x1C0
	protected HMGPJFPFGNN[] BPCPDNIJPBP; // 0x1C8
	private bool DIDCJDAMJIN; // 0x1D0
	public int[] AnimPoses; // 0x1D8
	private LDDOLCACKHH NPMMPOFGPNJ; // 0x1E0
	private int KCDJLFFPKMC; // 0x1E8
	private float AJJODONHGAC; // 0x1EC
	private float BNGMCDPBJNM; // 0x1F0
	public float m_MaxExtent; // 0x1F4
	public float MaxExtentParam; // 0x1F8
	[CompilerGenerated]
	private Bounds <GMBKOCIGDAJ>k__BackingField; // 0x1FC
	private Vehicle.PBHFBGPNKOD MKCPDFFHCLA; // 0x214
	protected uint GCNBAHEPADC; // 0x218
	protected uint AILBGIAMODD; // 0x21C
	protected Vehicle.FNIOKOCMLBN IDAGHNBHDMD; // 0x220
	private bool IFPEJFHKLMH; // 0x228
	private bool CIAFDKHKMJE; // 0x229
	private Queue<Vector3> DOAFCJAIIHC; // 0x230
	private Vector3 JMIPKCCHCFK; // 0x238
	private Queue<Vector3> OBMCLGEJGNF; // 0x248
	private Vector3 AGDJDBDOBBJ; // 0x250
	protected Vector3 NIECPPNJLDG; // 0x25C
	private HitDetectColliderHelper JJNKDIIACOB; // 0x268
	protected bool PPHLJNAIPCB; // 0x270
	protected bool GJIHLNDJJGG; // 0x271
	private CommonParticleEffect DCEEOKJFHNP; // 0x278
	private GameObject CMLDEGAPGDB; // 0x280
	private Dictionary<int, List<int>> MHOLIBGCCIL; // 0x288
	protected Dictionary<int, List<int>> EDNHOKEIFLC; // 0x290
	protected int BPOMEIEFBCM; // 0x298
	protected bool KBPLAGNHPPN; // 0x29C
	protected bool OHBGGECKFOI; // 0x29D
	private float PCBILMKAKLN; // 0x2A0
	private float LNLFMFJGODA; // 0x2A4
	private float GCOHICEFIEE; // 0x2A8
	private LevelAirVortex DKFJCFHCDPD; // 0x2B0
	private float MPGPGDKHFOC; // 0x2B8
	private float BJCENHKKGKG; // 0x2BC
	public VehicleEffect[] m_Effecects; // 0x2C0
	public VehicleConfig config; // 0x2C8
	public VehicleUpgradeSetting[] VehicleUpgrades; // 0x2D0
	public int BoostStartEffectIndex; // 0x2D8
	public int BoostLoopEffectIndex; // 0x2DC
	public int BoostEndEffectIndex; // 0x2E0
	public int JumpStartEffectIndex; // 0x2E4
	public int JumpLoopEffectIndex; // 0x2E8
	public int JumpEndEffectIndex; // 0x2EC
	public TssSdtFloat BoostDurationRate; // 0x2F0
	public TssSdtFloat BoostCDRate; // 0x2F8
	protected TssSdtFloat ODPJOCHKNBL; // 0x300
	public TssSdtFloat JumpCDRate; // 0x308
	protected TssSdtFloat FGBOCNLNCLH; // 0x310
	protected TssSdtFloat DAPEGPCEFHO; // 0x318
	protected TssSdtFloat FONPHOFIECD; // 0x320
	protected TssSdtFloat FHEKKMJDEOF; // 0x328
	public Transform[] MissilePositions; // 0x330
	private const int DNBGNEPNMOK = 14;
	public Dictionary<int, LevelMissile> Missiles; // 0x338
	protected ODGOBEIMHHO HHLDNGHHJKG; // 0x340
	public Transform AimingCameraPos; // 0x348
	public Transform HornPos; // 0x350
	private GameObject FIIALJNLJHG; // 0x358
	private bool DOIDCOLJIBJ; // 0x360
	private bool JHJKLLANMDF; // 0x361
	[HideInInspector]
	public bool IsDuringDrift; // 0x362
	private Timer MAHNHDENCIH; // 0x368
	private Timer EMKAPEPNMOD; // 0x370
	private Vehicle.DBKPDLDDLGP AABKJNCECHL; // 0x378
	private const float PBAKAHGKMFF = 1;
	protected bool BJIAAHLBMEC; // 0x380
	protected bool GOKJGCMOJIL; // 0x381
	public Transform MachineGunRoot; // 0x388
	public Transform MachineGunRotY; // 0x390
	public Transform MachineGunRotX; // 0x398
	public Transform MachineGunFirePoint; // 0x3A0
	private float HKKLMAGDONJ; // 0x3A8
	private bool KIBGEHFCMNC; // 0x3AC
	private bool OAEEDGOIOBH; // 0x3AD
	private float MCCOJLIGKIN; // 0x3B0
	private float JFOGKNGEMDG; // 0x3B4
	public string ImpactConcreteSound; // 0x3B8
	public string ImpactBodySound; // 0x3C0
	protected bool LCKEJOBIMNF; // 0x3C8
	protected List<Renderer> DJMJECPPMIF; // 0x3D0
	protected bool NCMBPJCNLOE; // 0x3D8
	[CompilerGenerated]
	private bool <FMADPEGHCAF>k__BackingField; // 0x3D9
	private OMDOLGHHCIC DBAJKPFAMKG; // 0x3E0
	private readonly AudioPlaybackParams_Unity IMPIOBCKEDG; // 0x3E8
	private uint IAAAFGLIHOF; // 0x3F0
	private uint FNKMNNLFGEF; // 0x3F4
	private Rigidbody IFNKDPHGJLJ; // 0x3F8
	protected float OGAMBBNOEMI; // 0x400
	private float ENOPLHHEICP; // 0x404
	private static List<Collider> KLPDJJBBLGB; // 0x20
	private Collider[] IKKPLAAELKO; // 0x408
	private Matrix4x4[] JAALFONNBEE; // 0x410
	private int EDBCJJAAJDI; // 0x418
	private bool HPMBGGPEOGG; // 0x41C
	private Collider[] JMFCFILAJCB; // 0x420
	private Vehicle.MKPFMOGEKML NNIGOBNAGHB; // 0x428
	private float MDOLGNGEOOI; // 0x430
	private float GBEBPGPOGDP; // 0x434
	private int GNFBBJAIGGP; // 0x438
	private Vector3 FDALGKMIMBF; // 0x43C
	private Vector3 BLNLHAPAMBJ; // 0x448
	private float BBEJFBHCAHB; // 0x454
	private const uint KFEMEMGJMAH = 128;
	private const uint INJMDAKJHEL = 64;
	private const uint CLIKDJMDKDD = 32;
	protected const uint BOOELEGHJAN = 16;
	protected const uint NGDPLHHDMMJ = 4;
	private const uint GDOACHCEGFK = 31;
	private bool OCGMOIEKOAM; // 0x458
	private List<CommonParticleEffect> JNFIPNFAJGP; // 0x460
	public float StopBoostCollisionAngle; // 0x468
	public float StopBoostCollisionYAngle; // 0x46C
	private List<float> GDDNCGFPBNO; // 0x470
	private bool FMJLNPDFKNJ; // 0x478
	public JBEPLCLMGNM Weapon; // 0x480
	public JBEPLCLMGNM SecondaryWeapon; // 0x488
	protected GameObject FBJEKKOJKAH; // 0x490
	protected Transform ECOBKHCOJDG; // 0x498
	private const float GDEDCBCPOOK = 4;
	private FKNNANGFOAL FKEKMCILOPI; // 0x4A0
	private ResourceID GPBBILGBJKJ; // 0x4A4
	private bool EPKNJCLPOPB; // 0x4A8
	private uint OEHBFMPAKEJ; // 0x4AC
	private bool IKNCHBIDLGF; // 0x4B0

	// Properties
	private Dictionary<int, float> LLMAPMCMOCG { get; set; }
	public VehicleControllerInterface AKFMEIKAKOM { get; }
	public virtual CarAudioComponent FAFCJKECDIA { get; }
	public uint KCGONEFOPBF { get; }
	public Vector3 FOCABOIGIKO { get; }
	public HMGPJFPFGNN AAANHGKFFEN { get; set; }
	public HMGPJFPFGNN[] OFODCPNLPIP { get; }
	public float AIDLOMKMPCD { get; }
	public Bounds ABEPKFNOHNH { get; set; }
	public bool CNGAGKFBAJM { get; }
	public bool LPABKAHAPHI { get; }
	public bool HEJGNIBIMMD { get; }
	private Dictionary<int, List<int>> MNHEJIGJHOL { get; set; }
	public virtual bool NPLLBJPMGAE { get; }
	protected Dictionary<int, List<int>> CEFMHIDLOEJ { get; set; }
	public virtual bool NJAJAEHADMH { get; }
	public bool NBFLILKMHAP { get; }
	public bool LBFFHKHBAAK { get; }
	public bool BKHCOOMNIGN { get; set; }
	public virtual EControlMode JDBBCPMPJDB { get; }
	public override bool APDDBBOIFFM { get; }
	public int NHPCKJECEIP { get; set; }
	public int KPHGGGLKECP { get; set; }
	public bool JLDKAEOCHPM { get; }
	public virtual bool ONLICECHLIB { get; }
	public bool GDCPFCELGNG { get; }

	// Methods

	// RVA: 0x6DEB584 Offset: 0x6DEB584 VA: 0x6DEB584
	private Dictionary<int, float> OGJJGGKNJLO() { }

	// RVA: 0x6DEB658 Offset: 0x6DEB658 VA: 0x6DEB658
	private void LDIDKIHCKOB(Dictionary<int, float> JMBIHKHIHFF) { }

	// RVA: 0x6DEB6C8 Offset: 0x6DEB6C8 VA: 0x6DEB6C8
	public VehicleControllerInterface get_CarController() { }

	// RVA: 0x6DEB77C Offset: 0x6DEB77C VA: 0x6DEB77C Slot: 95
	public virtual CarAudioComponent get_VehicleAudio() { }

	// RVA: 0x6DEB88C Offset: 0x6DEB88C VA: 0x6DEB88C
	protected bool OLOACEPFEME() { }

	// RVA: 0x6DEB9A8 Offset: 0x6DEB9A8 VA: 0x6DEB9A8
	public bool CanPassengerFire() { }

	// RVA: 0x6DEBA08 Offset: 0x6DEBA08 VA: 0x6DEBA08
	public uint get_Speed() { }

	// RVA: 0x6DEBAF0 Offset: 0x6DEBAF0 VA: 0x6DEBAF0
	public Vector3 get_DisplayVelocity() { }

	// RVA: 0x6DEBB5C Offset: 0x6DEBB5C VA: 0x6DEBB5C
	public HMGPJFPFGNN get_Driver() { }

	// RVA: 0x6DEBBDC Offset: 0x6DEBBDC VA: 0x6DEBBDC
	public void set_Driver(HMGPJFPFGNN JMBIHKHIHFF) { }

	// RVA: 0x6DEBC9C Offset: 0x6DEBC9C VA: 0x6DEBC9C
	public HMGPJFPFGNN[] get_PlayersInVehicle() { }

	// RVA: 0x6DEBCFC Offset: 0x6DEBCFC VA: 0x6DEBCFC
	public float get_TargetCameraHeight() { }

	[CompilerGenerated]
	// RVA: 0x6DEBD5C Offset: 0x6DEBD5C VA: 0x6DEBD5C
	public Bounds get_Bounds() { }

	[CompilerGenerated]
	// RVA: 0x6DEBD74 Offset: 0x6DEBD74 VA: 0x6DEBD74
	protected void BCCEOKCKJBC(Bounds JMBIHKHIHFF) { }

	// RVA: 0x6DEBD8C Offset: 0x6DEBD8C VA: 0x6DEBD8C
	public bool get_IsModelVisible() { }

	// RVA: 0x6DEBDE4 Offset: 0x6DEBDE4 VA: 0x6DEBDE4
	public bool get_IsExploded() { }

	// RVA: 0x6DEBE3C Offset: 0x6DEBE3C VA: 0x6DEBE3C
	public bool get_IsInShoal() { }

	// RVA: 0x6DEBED4 Offset: 0x6DEBED4 VA: 0x6DEBED4
	private Dictionary<int, List<int>> HNHKHKPPKGJ() { }

	// RVA: 0x6DEBFA4 Offset: 0x6DEBFA4 VA: 0x6DEBFA4
	private void EEMOBLLAGAB(Dictionary<int, List<int>> JMBIHKHIHFF) { }

	// RVA: 0x6DEC014 Offset: 0x6DEC014 VA: 0x6DEC014 Slot: 96
	public virtual bool get_IsInWater() { }

	// RVA: 0x6DEC0B4 Offset: 0x6DEC0B4 VA: 0x6DEC0B4
	protected Dictionary<int, List<int>> HIBBCHKACFK() { }

	// RVA: 0x6DEC18C Offset: 0x6DEC18C VA: 0x6DEC18C
	protected void CNDDDJAIMOC(Dictionary<int, List<int>> JMBIHKHIHFF) { }

	// RVA: 0x6DEC1FC Offset: 0x6DEC1FC VA: 0x6DEC1FC Slot: 97
	public virtual bool get_IsParachutingOrOnBoard() { }

	// RVA: 0x6DEC268 Offset: 0x6DEC268 VA: 0x6DEC268
	public bool get_IsInResetCD() { }

	// RVA: 0x6DEC2C8 Offset: 0x6DEC2C8 VA: 0x6DEC2C8
	public bool get_IsInAutoDrive() { }

	[CompilerGenerated]
	// RVA: 0x6DEC328 Offset: 0x6DEC328 VA: 0x6DEC328
	public bool get_isLocalPlayerInVehicle() { }

	[CompilerGenerated]
	// RVA: 0x6DEC330 Offset: 0x6DEC330 VA: 0x6DEC330
	private void FNNKOEALAHD(bool JMBIHKHIHFF) { }

	// RVA: 0x6DEC338 Offset: 0x6DEC338 VA: 0x6DEC338 Slot: 98
	public virtual EControlMode get_ControlMode() { }

	// RVA: 0x6DEC3E0 Offset: 0x6DEC3E0 VA: 0x6DEC3E0 Slot: 70
	public override bool IsVisible() { }

	// RVA: 0x6DEC444 Offset: 0x6DEC444 VA: 0x6DEC444 Slot: 74
	public override uint GetAttackableID() { }

	// RVA: 0x6DEC51C Offset: 0x6DEC51C VA: 0x6DEC51C Slot: 75
	public override JCLCCLCFPOO GetAttackableType() { }

	// RVA: 0x6DEC57C Offset: 0x6DEC57C VA: 0x6DEC57C Slot: 77
	public override bool get_IsMovableEntity() { }

	// RVA: 0x6DEC848 Offset: 0x6DEC848 VA: 0x6DEC848 Slot: 99
	public virtual void SetEnterLevelTrigger(VehicleCollision PIOBPFEFNBH, Collider IOKLCGOOKLO, bool IBMGBFJHMAH) { }

	// RVA: 0x6DEE264 Offset: 0x6DEE264 VA: 0x6DEE264
	private void OEBLBLOJFJA(Collider IOKLCGOOKLO, bool IBMGBFJHMAH) { }

	// RVA: 0x6DEE7BC Offset: 0x6DEE7BC VA: 0x6DEE7BC Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x6DEF75C Offset: 0x6DEF75C VA: 0x6DEF75C Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x6DF01D0 Offset: 0x6DF01D0 VA: 0x6DF01D0 Slot: 23
	public override void OnRecycleClearData() { }

	// RVA: 0x6DF023C Offset: 0x6DF023C VA: 0x6DF023C
	public void ClearData() { }

	// RVA: 0x6DF1B70 Offset: 0x6DF1B70 VA: 0x6DF1B70 Slot: 21
	public override void OnReUse() { }

	// RVA: 0x6DF1C4C Offset: 0x6DF1C4C VA: 0x6DF1C4C Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6DEF690 Offset: 0x6DEF690 VA: 0x6DEF690
	public void RegistToPVSManager() { }

	// RVA: 0x6DEFFA0 Offset: 0x6DEFFA0 VA: 0x6DEFFA0
	public void UnRegistToPVSManager() { }

	// RVA: 0x6DF1F0C Offset: 0x6DF1F0C VA: 0x6DF1F0C Slot: 100
	protected virtual void IJADCOHKFPI() { }

	// RVA: 0x6DF20E4 Offset: 0x6DF20E4 VA: 0x6DF20E4
	public void SetUpgradeModelRenderers(GameObject CDHOHPLEAOL, bool AOOOANCHPOM) { }

	// RVA: 0x6DF1CDC Offset: 0x6DF1CDC VA: 0x6DF1CDC Slot: 91
	public void SetRenderersActive(bool PBBCLKAALFD) { }

	// RVA: 0x6DF2498 Offset: 0x6DF2498 VA: 0x6DF2498 Slot: 101
	protected virtual VehicleControllerInterface PNGPDMICBJB() { }

	// RVA: 0x6DF24F0 Offset: 0x6DF24F0 VA: 0x6DF24F0 Slot: 102
	protected virtual void EBGGJGAFBII(float HPPPDDCCIEI, float OEMLMONOANJ) { }

	// RVA: 0x6DF268C Offset: 0x6DF268C VA: 0x6DF268C
	public void OnHitIceWall(bool NJLFNGOPKAG) { }

	// RVA: 0x6DF2944 Offset: 0x6DF2944 VA: 0x6DF2944 Slot: 103
	public virtual void ApplyVechileControl(CIIDHGBAIPC CBIFFLFBINA, Vector3 FBGMAMGKDJM) { }

	// RVA: 0x6DF3A9C Offset: 0x6DF3A9C VA: 0x6DF3A9C
	public static Vector3 ConvertAxisToGasBreak(Vector3 FBGMAMGKDJM, out float HCGPGGHHFDI, out float DLOJHMHACNH, bool MCPJPICJGKO = true) { }

	// RVA: 0x6DF40D4 Offset: 0x6DF40D4 VA: 0x6DF40D4
	private bool NCONHFFCDBK() { }

	// RVA: 0x6DF41E8 Offset: 0x6DF41E8 VA: 0x6DF41E8 Slot: 104
	protected virtual void INAIFOFNGKG(bool NKJBGGDEANL) { }

	// RVA: 0x6DF4498 Offset: 0x6DF4498 VA: 0x6DF4498
	private bool IGOOPAHADFD() { }

	// RVA: 0x6DF451C Offset: 0x6DF451C VA: 0x6DF451C
	private void NHNFFAEEGGO(float IJNHIKOJHJJ, bool KMDKEHPICCL) { }

	// RVA: 0x6DF4B98 Offset: 0x6DF4B98 VA: 0x6DF4B98
	private LevelAirVortex CKEDBBEMGND(Vector3 ODKONNAAALE) { }

	// RVA: 0x6DF4E68 Offset: 0x6DF4E68 VA: 0x6DF4E68
	private void PHDMEHJLGHL() { }

	// RVA: 0x6DF5430 Offset: 0x6DF5430 VA: 0x6DF5430
	private float JOKLLGAADMI() { }

	// RVA: 0x6DF5620 Offset: 0x6DF5620 VA: 0x6DF5620
	private bool COGGELAKNFL(float IOPGJGAGPFC) { }

	// RVA: 0x6DF5738 Offset: 0x6DF5738 VA: 0x6DF5738 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DF7730 Offset: 0x6DF7730 VA: 0x6DF7730
	private static List<Collider> DCJKMMOPDDC() { }

	// RVA: 0x6DF7874 Offset: 0x6DF7874 VA: 0x6DF7874
	private Collider[] DMFHAFBJDHG() { }

	// RVA: 0x6DF7930 Offset: 0x6DF7930 VA: 0x6DF7930
	private static float KCGDNGHKPOH(bool BOCPNKADDBC) { }

	// RVA: 0x6DF7A08 Offset: 0x6DF7A08 VA: 0x6DF7A08
	private Vehicle.MKPFMOGEKML KGFNHOIDJIC() { }

	// RVA: 0x6DF7ACC Offset: 0x6DF7ACC VA: 0x6DF7ACC
	private void MEGEJJLEFPN(int GMNFOKAPAHO) { }

	// RVA: 0x6DF6988 Offset: 0x6DF6988 VA: 0x6DF6988
	private bool DIOFJKOJNML() { }

	// RVA: 0x6DF9090 Offset: 0x6DF9090 VA: 0x6DF9090
	private bool DACEJCDKHCP(Bounds NCHLDFDPOFI) { }

	// RVA: 0x6DF9330 Offset: 0x6DF9330 VA: 0x6DF9330
	private bool PFNGIPDEEGI(float KDIEGDJBDHK, out Vector3 DIBFKINHJIP, out float OGBEJMGCCOA) { }

	// RVA: 0x6DF8CB0 Offset: 0x6DF8CB0 VA: 0x6DF8CB0
	private bool GJFICOBCMGM() { }

	// RVA: 0x6DF82D0 Offset: 0x6DF82D0 VA: 0x6DF82D0
	private bool GIFECGMDNNM() { }

	// RVA: 0x6DF8860 Offset: 0x6DF8860 VA: 0x6DF8860
	private bool JHHCKEABNIF(Bounds NCHLDFDPOFI) { }

	// RVA: 0x6DFA380 Offset: 0x6DFA380 VA: 0x6DFA380
	private void DLBFKDLLKIA(Vector3 HHFFAAOGFMO, bool BMMDPEAPDGP) { }

	// RVA: 0x6DF7CD0 Offset: 0x6DF7CD0 VA: 0x6DF7CD0
	private bool JANEBCPBIOM() { }

	// RVA: 0x6DF7D58 Offset: 0x6DF7D58 VA: 0x6DF7D58
	private bool EDJOHAFDOEF() { }

	// RVA: 0x6DF8560 Offset: 0x6DF8560 VA: 0x6DF8560
	private bool GKEJNBNEJFH() { }

	// RVA: 0x6DFA490 Offset: 0x6DFA490 VA: 0x6DFA490
	private bool BAIONPKGLLN(out int ALMFLHJJLFB) { }

	// RVA: 0x6DFA8F8 Offset: 0x6DFA8F8 VA: 0x6DFA8F8
	private static bool OKCNGJPGHPA(WheelCollider LKOEHICGAJB, float IENLIIJJPDG, out float IHAMCDJMPDM) { }

	// RVA: 0x6DF922C Offset: 0x6DF922C VA: 0x6DF922C
	private bool OOJJGGAOCBO(out int HLKGEDKCMID, out int DCKNHLDOPHA) { }

	// RVA: 0x6DFAAD4 Offset: 0x6DFAAD4 VA: 0x6DFAAD4
	private bool JFCLKBIEFED() { }

	// RVA: 0x6DFAB84 Offset: 0x6DFAB84 VA: 0x6DFAB84
	private bool BALPCNEFMGD(out float OFKHBDPPGKP, out float GFOGMPPFPLP, out int DPJKCLFCEBE, out int KEIPBFCOPHH, out int ACEMNKFIPGK, out int CCEFFLKHPMG) { }

	// RVA: 0x6DFAE50 Offset: 0x6DFAE50 VA: 0x6DFAE50
	private bool JBICABOIFEG() { }

	// RVA: 0x6DFB018 Offset: 0x6DFB018 VA: 0x6DFB018
	private bool MNBLPCAABIE() { }

	// RVA: 0x6DF7FA0 Offset: 0x6DF7FA0 VA: 0x6DF7FA0
	private bool OKFOOFAFODK() { }

	// RVA: 0x6DF9E98 Offset: 0x6DF9E98 VA: 0x6DF9E98
	private bool BIPPKMAEPKF() { }

	// RVA: 0x6DFB454 Offset: 0x6DFB454 VA: 0x6DFB454
	private bool IGBIDKDGKPO(bool LILFDKAOPFC) { }

	// RVA: 0x6DFB7F4 Offset: 0x6DFB7F4 VA: 0x6DFB7F4
	private static bool HHDHCGMBHBM(int ALMFLHJJLFB, float[] IJAIANKGFOH, bool[] NADOHJKFJIF, float[] KAGCPCGCBBO, bool[] IFEFFLIFHJK, int DCMGEILFGLP, out int NMPIIFLCMLC, out int CCNCJPFEIPK) { }

	// RVA: 0x6DFB690 Offset: 0x6DFB690 VA: 0x6DFB690
	private bool GGAAAFOAGKM(out int NMPIIFLCMLC, out int CCNCJPFEIPK) { }

	// RVA: 0x6DFB52C Offset: 0x6DFB52C VA: 0x6DFB52C
	private bool BNBJGJEHPFH(out int NMPIIFLCMLC, out int CCNCJPFEIPK) { }

	// RVA: 0x6DFB2BC Offset: 0x6DFB2BC VA: 0x6DFB2BC
	private bool EKGDAKIEBBI() { }

	// RVA: 0x6DFA0D8 Offset: 0x6DFA0D8 VA: 0x6DFA0D8
	private float BDMPCGCLOOL() { }

	// RVA: 0x6DF8028 Offset: 0x6DF8028 VA: 0x6DF8028
	private bool FEHAGLEEHJA(out Bounds NCHLDFDPOFI) { }

	// RVA: 0x6DFBAF8 Offset: 0x6DFBAF8 VA: 0x6DFBAF8
	protected void FIJEGMMDDDE() { }

	// RVA: 0x6DFBB74 Offset: 0x6DFBB74 VA: 0x6DFBB74
	private bool NADOLBICDIB(Transform IJIDOPPGOOA) { }

	// RVA: 0x6DFBE20 Offset: 0x6DFBE20 VA: 0x6DFBE20
	private bool MDFPPGFFNIH(Collider PKINKLNLCAM) { }

	// RVA: 0x6DFC014 Offset: 0x6DFC014 VA: 0x6DFC014
	private static Matrix4x4 CIDBJKGJBGL(Transform CBNHGCKJMKG, Transform IJIDOPPGOOA) { }

	// RVA: 0x6DF9BC0 Offset: 0x6DF9BC0 VA: 0x6DF9BC0
	private static void DANBKNNNCGA(Matrix4x4 EFINOPJKMBB, Matrix4x4 MNMLAOBABOA, out Vector3 CABHIFKGMCO, out Quaternion DMNMLKEHKLF) { }

	// RVA: 0x6DFC2B4 Offset: 0x6DFC2B4 VA: 0x6DFC2B4
	private void MDKIBCFNJPN(int EHEEIEDIFCM) { }

	// RVA: 0x6DFC478 Offset: 0x6DFC478 VA: 0x6DFC478
	private void IIJEKNBABJK() { }

	// RVA: 0x6DF998C Offset: 0x6DF998C VA: 0x6DF998C
	private void HFAFEBODCEA() { }

	// RVA: 0x6DF9B14 Offset: 0x6DF9B14 VA: 0x6DF9B14
	private bool HAIFJEPGMEB(Collider PKINKLNLCAM) { }

	// RVA: 0x6DFC714 Offset: 0x6DFC714 VA: 0x6DFC714 Slot: 105
	protected virtual bool AOBACIDKBEG(Collider PKINKLNLCAM) { }

	// RVA: 0x6DF9CE0 Offset: 0x6DF9CE0 VA: 0x6DF9CE0
	private bool BFHPCAHBFGO(Collider PKINKLNLCAM) { }

	// RVA: 0x6DF9A94 Offset: 0x6DF9A94 VA: 0x6DF9A94
	private int OIMGPADPKKM() { }

	// RVA: 0x6DFC778 Offset: 0x6DFC778 VA: 0x6DFC778
	protected void DANOJKGGGGD(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DFCC6C Offset: 0x6DFCC6C VA: 0x6DFCC6C Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6DFD874 Offset: 0x6DFD874 VA: 0x6DFD874
	public void CheckAndPlayBeHitVibrate() { }

	// RVA: 0x6DFD974 Offset: 0x6DFD974 VA: 0x6DFD974
	public void PlayCollisionVibrate() { }

	// RVA: 0x6DFD5FC Offset: 0x6DFD5FC VA: 0x6DFD5FC
	private void GGKALGLHDDK() { }

	// RVA: 0x6DFDA74 Offset: 0x6DFDA74 VA: 0x6DFDA74 Slot: 106
	protected virtual bool JJJGECHHGEL() { }

	// RVA: 0x6DEFEE8 Offset: 0x6DEFEE8 VA: 0x6DEFEE8
	private void NINBHIBONDO() { }

	// RVA: 0x6DFDAD4 Offset: 0x6DFDAD4 VA: 0x6DFDAD4 Slot: 27
	public override void OnPaused() { }

	// RVA: 0x6DFDBE0 Offset: 0x6DFDBE0 VA: 0x6DFDBE0 Slot: 28
	public override void OnResumed() { }

	// RVA: 0x6DFDCEC Offset: 0x6DFDCEC VA: 0x6DFDCEC Slot: 107
	protected virtual void HHEBCAMIDAA() { }

	// RVA: 0x6DFDF2C Offset: 0x6DFDF2C VA: 0x6DFDF2C Slot: 108
	public virtual void LockSpeed() { }

	// RVA: 0x6DFE084 Offset: 0x6DFE084 VA: 0x6DFE084 Slot: 109
	public virtual void UnLockSpeed() { }

	// RVA: 0x6DFE1B4 Offset: 0x6DFE1B4 VA: 0x6DFE1B4 Slot: 110
	public virtual void StartAutoDrive() { }

	// RVA: 0x6DF1420 Offset: 0x6DF1420 VA: 0x6DF1420
	public void StopAutoDrive() { }

	// RVA: 0x6DFE220 Offset: 0x6DFE220 VA: 0x6DFE220 Slot: 111
	public virtual void RequestAutoDrive(bool GCDNEOOIDCF) { }

	// RVA: 0x6DFE284 Offset: 0x6DFE284 VA: 0x6DFE284
	public LDDOLCACKHH GetVehicleData() { }

	// RVA: 0x6DFE2DC Offset: 0x6DFE2DC VA: 0x6DFE2DC Slot: 112
	public virtual void SetVehicleData(LDDOLCACKHH BHALEMFNGJN, VehicleConfigData DLIDOJEJMMC, int KEBDLGKGDKF) { }

	// RVA: 0x6DFE4A8 Offset: 0x6DFE4A8 VA: 0x6DFE4A8
	private void KKMIOJBCKDP(VehicleConfigData DLIDOJEJMMC) { }

	// RVA: 0x6DFE7B0 Offset: 0x6DFE7B0 VA: 0x6DFE7B0 Slot: 113
	protected virtual void IBBPAOJALHH(Dictionary<string, VehicleControllerInfo> NBENINBGMEH) { }

	// RVA: 0x6DFEA44 Offset: 0x6DFEA44 VA: 0x6DFEA44 Slot: 114
	protected virtual void OMGJGMJKGOM() { }

	// RVA: 0x6DFEB24 Offset: 0x6DFEB24 VA: 0x6DFEB24 Slot: 115
	protected virtual void LAHBBIBCCDC(Player EBJFCDMDKEM) { }

	// RVA: 0x6DFECA4 Offset: 0x6DFECA4 VA: 0x6DFECA4
	public void ChangeState(bool GKAJIAAGLDF, Player EBJFCDMDKEM, bool HCNMPGLJCEN = false, int AEEFBFFOCEH = -1, uint MNJEDOIMHJK = 0, bool ADFAIMHMKEK = false) { }

	// RVA: 0x6E006D8 Offset: 0x6E006D8 VA: 0x6E006D8
	public void GetOffByCannon(HMGPJFPFGNN BGOHGFAJAKG) { }

	// RVA: 0x6E0085C Offset: 0x6E0085C VA: 0x6E0085C Slot: 116
	public virtual void SetPassergerWeapon(int KPEGLIGKHDC, HMGPJFPFGNN BGOHGFAJAKG) { }

	// RVA: 0x6E005C8 Offset: 0x6E005C8 VA: 0x6E005C8
	private void PKNPNNNBOKN() { }

	// RVA: 0x6E0046C Offset: 0x6E0046C VA: 0x6E0046C
	public int GetPlayerSeat(HMGPJFPFGNN LFAPFFBCNIB) { }

	// RVA: 0x6DEE3CC Offset: 0x6DEE3CC VA: 0x6DEE3CC
	public bool AnyPassenger() { }

	// RVA: 0x6E008D8 Offset: 0x6E008D8 VA: 0x6E008D8 Slot: 117
	protected virtual void FLMENJKLIIE(float GEJCEDEJEEG) { }

	// RVA: 0x6E009EC Offset: 0x6E009EC VA: 0x6E009EC Slot: 118
	protected virtual void IGLLNPKFMMC(bool LNNELHKPJFC) { }

	// RVA: 0x6E000B4 Offset: 0x6E000B4 VA: 0x6E000B4
	public int GetEmptyPassengerSeat() { }

	// RVA: 0x6E001EC Offset: 0x6E001EC VA: 0x6E001EC
	public bool IsSeatEmpty(int GHGJEKDHLEN) { }

	// RVA: 0x6E00BCC Offset: 0x6E00BCC VA: 0x6E00BCC Slot: 119
	public virtual bool SetSeat(int GHGJEKDHLEN, HMGPJFPFGNN HEMMGKMEMIJ) { }

	// RVA: 0x6E01388 Offset: 0x6E01388 VA: 0x6E01388
	public void SyncStateWithServer(Vector3 NAMFLEDCGNB, Quaternion OKGMOEJNIAC, byte ODDAOLJPJOH) { }

	// RVA: 0x6E017D4 Offset: 0x6E017D4 VA: 0x6E017D4
	public void InitState(Vector3 NAMFLEDCGNB, Quaternion OKGMOEJNIAC, bool HPPPANPFIFF, List<FDLLJBAIAKK> ENMPKNBCMAA) { }

	// RVA: 0x6E0248C Offset: 0x6E0248C VA: 0x6E0248C
	public void PushSyncState(KBGMFEENKON ODAMNLLNGLC, uint OPDKCEKJAFJ) { }

	// RVA: 0x6E02A84 Offset: 0x6E02A84 VA: 0x6E02A84
	public void PushSyncSimplePosition(HLKJJEAPHKC FAKAFDHGPFN, uint OPDKCEKJAFJ) { }

	// RVA: 0x6E02934 Offset: 0x6E02934 VA: 0x6E02934
	private void JOHPMGEIIGD() { }

	// RVA: 0x6E0282C Offset: 0x6E0282C VA: 0x6E0282C
	private void EMKAKLFJANN(uint OPDKCEKJAFJ, uint JMOPPPLOFCB) { }

	// RVA: 0x6E02B98 Offset: 0x6E02B98 VA: 0x6E02B98 Slot: 120
	protected virtual void GLCMPAKDKJK() { }

	// RVA: 0x6E03B1C Offset: 0x6E03B1C VA: 0x6E03B1C
	public void SyncTransform(Vector3 NAMFLEDCGNB, Quaternion OKGMOEJNIAC) { }

	// RVA: 0x6DF17C0 Offset: 0x6DF17C0 VA: 0x6DF17C0
	private void MMNCEFDDBGN(bool PKDCMPPAHPC) { }

	[IDTag(0)]
	// RVA: 0x6E03C40 Offset: 0x6E03C40 VA: 0x6E03C40 Slot: 121
	public virtual void SetupCamera(VehicleDriverCamera EJEOIJHHHGE) { }

	[IDTag(1)]
	// RVA: 0x6E03E08 Offset: 0x6E03E08 VA: 0x6E03E08
	public void SetupCamera(VehiclePassengerCamera EJEOIJHHHGE) { }

	// RVA: 0x6E03F74 Offset: 0x6E03F74 VA: 0x6E03F74 Slot: 122
	public virtual byte GetCurrentPackedOp() { }

	// RVA: 0x6E027A4 Offset: 0x6E027A4 VA: 0x6E027A4
	public float GetSteeringFromPackedOp(byte OLAHDKHNOPB) { }

	// RVA: 0x6DEEDE0 Offset: 0x6DEEDE0 VA: 0x6DEEDE0
	private void KDOACGHPIHJ(Vehicle.PBHFBGPNKOD MFLPPNKPDJO, uint JDMMEAKMMJA = 0, bool AOFDBGNKCBG = false) { }

	[IteratorStateMachine]
	// RVA: 0x6E04348 Offset: 0x6E04348 VA: 0x6E04348
	protected IEnumerator CHNOMKIDACF(bool NJNNGDPCFBL, uint MPANKDAEAAM) { }

	[IteratorStateMachine]
	// RVA: 0x6DF43C8 Offset: 0x6DF43C8 VA: 0x6DF43C8
	protected IEnumerator INKJCKCFICG(CollisionDetectionMode CBBEPDEKBLN, uint MPANKDAEAAM) { }

	// RVA: 0x6DF1484 Offset: 0x6DF1484 VA: 0x6DF1484
	private void OMLMHPGBNMI(bool BNMEJKMAJHP) { }

	// RVA: 0x6E04418 Offset: 0x6E04418 VA: 0x6E04418 Slot: 123
	protected virtual ResourceID ODKOMAFHOAC() { }

	// RVA: 0x6DEF3F0 Offset: 0x6DEF3F0 VA: 0x6DEF3F0
	private void OBCBDELFEEN() { }

	// RVA: 0x6DEF53C Offset: 0x6DEF53C VA: 0x6DEF53C
	private void GCHHAODGOMC() { }

	// RVA: 0x6E04878 Offset: 0x6E04878 VA: 0x6E04878 Slot: 124
	protected virtual void COGIJPIHEON(bool JBIJFIGOFMH) { }

	// RVA: 0x6DF18C8 Offset: 0x6DF18C8 VA: 0x6DF18C8
	private void LPIMJHKMLAN(bool JBIJFIGOFMH) { }

	// RVA: 0x6E04C8C Offset: 0x6E04C8C VA: 0x6E04C8C
	public void SetUGCVisibility(bool PKDCMPPAHPC) { }

	// RVA: 0x6E04D44 Offset: 0x6E04D44 VA: 0x6E04D44 Slot: 125
	public virtual void SetVisibility(uint GCDNEOOIDCF, bool KJIKKJLHGCO) { }

	// RVA: 0x6E058B8 Offset: 0x6E058B8 VA: 0x6E058B8 Slot: 81
	public Vector3 GetCameraTrackableEntityPosition() { }

	// RVA: 0x6E0594C Offset: 0x6E0594C VA: 0x6E0594C Slot: 83
	public Quaternion GetCameraTrackableEntityAimRotation() { }

	// RVA: 0x6E059E0 Offset: 0x6E059E0 VA: 0x6E059E0 Slot: 82
	public Vector3 GetCameraTrackableEntityTopPosition() { }

	// RVA: 0x6E05C50 Offset: 0x6E05C50 VA: 0x6E05C50 Slot: 84
	public Transform GetCameraTrackableEntityTransfrom() { }

	// RVA: 0x6E05CC0 Offset: 0x6E05CC0 VA: 0x6E05CC0 Slot: 85
	public bool IsCameraTrackableEntityAlive() { }

	// RVA: 0x6E05D24 Offset: 0x6E05D24 VA: 0x6E05D24
	private CommonParticleEffect COCNHIENPAH(GameObject APDNDLCPIGF, Transform DMNLKHIKMBH, ResourceID KEDOBEABDHB) { }

	// RVA: 0x6E06098 Offset: 0x6E06098 VA: 0x6E06098
	private void DFBOKKJIHNL(ResourceID MIGLAKFDFPP, ResourceID KEDOBEABDHB, Transform DMNLKHIKMBH, Action<CommonParticleEffect> KCKLDNKGKGJ) { }

	// RVA: 0x6E06330 Offset: 0x6E06330 VA: 0x6E06330 Slot: 68
	public override void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint HNIHHCIFGIP = 0) { }

	// RVA: 0x6E01D88 Offset: 0x6E01D88 VA: 0x6E01D88
	public void Dead(float EDCCJIGLFEK) { }

	// RVA: 0x6E06DB0 Offset: 0x6E06DB0 VA: 0x6E06DB0
	public void PreloadRustObject() { }

	// RVA: 0x6E06F84 Offset: 0x6E06F84 VA: 0x6E06F84 Slot: 126
	public virtual void Explode(float FJEKAPJANOD) { }

	// RVA: 0x6E07AE8 Offset: 0x6E07AE8 VA: 0x6E07AE8 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x6E07CB0 Offset: 0x6E07CB0 VA: 0x6E07CB0
	private void KNAKAIMBPFA() { }

	// RVA: 0x6DEFDD8 Offset: 0x6DEFDD8 VA: 0x6DEFDD8
	private void ANCLPKJIGBN() { }

	// RVA: 0x6E07EB0 Offset: 0x6E07EB0 VA: 0x6E07EB0
	private void FOGEKGNPKMB() { }

	// RVA: 0x6E07F7C Offset: 0x6E07F7C VA: 0x6E07F7C
	private void OMGEKFEMHCD() { }

	// RVA: 0x6E06C08 Offset: 0x6E06C08 VA: 0x6E06C08
	private void KOACHELHJIG() { }

	// RVA: 0x6E07D7C Offset: 0x6E07D7C VA: 0x6E07D7C
	private uint IOPGIPFNIMK(ResourceID HJLKOPNDBLO, ResourceID JPHOMBOMPKF) { }

	// RVA: 0x6DEFA04 Offset: 0x6DEFA04 VA: 0x6DEFA04
	private void FHLMDCHKMCM() { }

	[IteratorStateMachine]
	// RVA: 0x6E08024 Offset: 0x6E08024 VA: 0x6E08024
	private IEnumerator IFMAMPMENBL(float PCECDOJFDCB, CommonParticleEffect MIGLAKFDFPP) { }

	// RVA: 0x6E036C4 Offset: 0x6E036C4 VA: 0x6E036C4
	public void CheckAndStartSmoke(float NGABJMPPLBK) { }

	// RVA: 0x6E08114 Offset: 0x6E08114 VA: 0x6E08114
	private void MCKIKCPABBJ() { }

	// RVA: 0x6E08774 Offset: 0x6E08774 VA: 0x6E08774
	private CommonParticleEffect PFOHOLFNMOO(GameObject APDNDLCPIGF, Vector3 NAMFLEDCGNB) { }

	// RVA: 0x6E082D4 Offset: 0x6E082D4 VA: 0x6E082D4
	private void HJMKJCNMJKM(Transform CGBFKGHCDGL, ResourceID DHOAGPPIFPJ, Action<CommonParticleEffect> KCKLDNKGKGJ) { }

	// RVA: 0x6DEFAE8 Offset: 0x6DEFAE8 VA: 0x6DEFAE8
	private void NJONABELCJM() { }

	// RVA: 0x6DF3F74 Offset: 0x6DF3F74 VA: 0x6DF3F74
	public void SendBrakeLightState(bool JBIJFIGOFMH) { }

	// RVA: 0x6DF0E48 Offset: 0x6DF0E48 VA: 0x6DF0E48
	public void SyncBrakeLight(bool NKJBGGDEANL) { }

	// RVA: 0x6E08AAC Offset: 0x6E08AAC VA: 0x6E08AAC
	public void SendHornState(bool JBIJFIGOFMH) { }

	// RVA: 0x6DF1010 Offset: 0x6DF1010 VA: 0x6DF1010
	public void SyncHorn(bool JBIJFIGOFMH) { }

	// RVA: 0x6E08CA8 Offset: 0x6E08CA8 VA: 0x6E08CA8
	public void SendGearVFXState() { }

	// RVA: 0x6E08EB4 Offset: 0x6E08EB4 VA: 0x6E08EB4
	public void EnableGearVFX() { }

	// RVA: 0x6E093F8 Offset: 0x6E093F8 VA: 0x6E093F8
	private void IJFFMGLPDNL(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x6E09780 Offset: 0x6E09780 VA: 0x6E09780
	public void OnVehicleReset() { }

	// RVA: 0x6E09870 Offset: 0x6E09870 VA: 0x6E09870
	public void NotifyServerGotForceSyncInfo(uint HPICKHMJOAA, uint MHGGPJNIMKN) { }

	// RVA: 0x6E099FC Offset: 0x6E099FC VA: 0x6E099FC Slot: 62
	public override Vector3 GetAttackableCenterWS() { }

	// RVA: 0x6E09B50 Offset: 0x6E09B50 VA: 0x6E09B50 Slot: 78
	public override bool CanAssistByUGC(float LLAJHDGCGFD) { }

	// RVA: 0x6E09C60 Offset: 0x6E09C60 VA: 0x6E09C60 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x6E03664 Offset: 0x6E03664 VA: 0x6E03664
	public int get_CurHP() { }

	// RVA: 0x6E06A28 Offset: 0x6E06A28 VA: 0x6E06A28
	public void set_CurHP(int JMBIHKHIHFF) { }

	// RVA: 0x6E03604 Offset: 0x6E03604 VA: 0x6E03604
	public int get_MaxHP() { }

	// RVA: 0x6E09CBC Offset: 0x6E09CBC VA: 0x6E09CBC
	public void set_MaxHP(int JMBIHKHIHFF) { }

	// RVA: 0x6E09D30 Offset: 0x6E09D30 VA: 0x6E09D30
	public bool IsLowSpeed() { }

	// RVA: 0x6E09DE8 Offset: 0x6E09DE8 VA: 0x6E09DE8
	public bool IsMiddleSpeed() { }

	// RVA: 0x6E09F08 Offset: 0x6E09F08 VA: 0x6E09F08
	public bool IsHighSpeed() { }

	// RVA: 0x6E0A028 Offset: 0x6E0A028 VA: 0x6E0A028
	public bool IsDustMaxSpeed() { }

	// RVA: 0x6E0A0E0 Offset: 0x6E0A0E0 VA: 0x6E0A0E0
	public float GetResetLeftTime() { }

	// RVA: 0x6E0A140 Offset: 0x6E0A140 VA: 0x6E0A140 Slot: 127
	public virtual Vector3 GetVelocity() { }

	// RVA: 0x6E06A9C Offset: 0x6E06A9C VA: 0x6E06A9C
	public bool IsLocalPlayerOnBoard() { }

	// RVA: 0x6E0A214 Offset: 0x6E0A214 VA: 0x6E0A214
	public bool IsTeammateOnBoard() { }

	// RVA: 0x6DEE5B4 Offset: 0x6DEE5B4 VA: 0x6DEE5B4
	public bool IsDriverLocalPlayer() { }

	// RVA: 0x6E0A3A8 Offset: 0x6E0A3A8 VA: 0x6E0A3A8
	public bool HasTeammatesOnBoard(HMGPJFPFGNN ALHLOGHNGIC, HMGPJFPFGNN HDJFBBNCLHI) { }

	// RVA: 0x6E0A668 Offset: 0x6E0A668 VA: 0x6E0A668
	public bool HasNonTeammateOnBoard(HMGPJFPFGNN ALHLOGHNGIC) { }

	// RVA: 0x6E0A908 Offset: 0x6E0A908 VA: 0x6E0A908
	public void CollisionEnter(Collider DKNFKCFMLOI, bool CDPMPOKPACN, Vector3 BPLKLIICDKO) { }

	// RVA: 0x6E0C6D4 Offset: 0x6E0C6D4 VA: 0x6E0C6D4 Slot: 128
	protected virtual void OnCollisionEnter(Collision DKNFKCFMLOI) { }

	// RVA: 0x6E0CFAC Offset: 0x6E0CFAC VA: 0x6E0CFAC Slot: 129
	protected virtual void OONDOLPOFCN(Collision DKNFKCFMLOI) { }

	// RVA: 0x6E0B29C Offset: 0x6E0B29C VA: 0x6E0B29C
	private void KFLMPBEONGI(Collider DKNFKCFMLOI, bool CDPMPOKPACN, Vector3 BPLKLIICDKO) { }

	// RVA: 0x6E0D998 Offset: 0x6E0D998 VA: 0x6E0D998 Slot: 65
	public override bool NeedAssit() { }

	// RVA: 0x6E0D010 Offset: 0x6E0D010 VA: 0x6E0D010
	private void CHJAEENGAHF(Vector3 BPLKLIICDKO) { }

	// RVA: 0x6E0D490 Offset: 0x6E0D490 VA: 0x6E0D490
	private void HIOCLFKLABM(int CDMGFBPGJBE) { }

	// RVA: 0x6E0B7E0 Offset: 0x6E0B7E0 VA: 0x6E0B7E0
	private void LELGAHEAKOC(Collider DKNFKCFMLOI, bool CDPMPOKPACN, Vector3 BPLKLIICDKO) { }

	// RVA: 0x6E0AAC4 Offset: 0x6E0AAC4 VA: 0x6E0AAC4
	private void MFKKJADFODD(Collider DKNFKCFMLOI, bool CDPMPOKPACN, Vector3 BPLKLIICDKO, float JPBBBCJCNBN) { }

	// RVA: 0x6E0C9C8 Offset: 0x6E0C9C8 VA: 0x6E0C9C8
	private void HLDEBIKCAJE(Collision DKNFKCFMLOI) { }

	// RVA: 0x6E0E39C Offset: 0x6E0E39C VA: 0x6E0E39C
	public string[] GetVehicleDynamicAnimClipRes() { }

	// RVA: 0x6E0E3FC Offset: 0x6E0E3FC VA: 0x6E0E3FC
	public string[] GetPassengerDynamicAnimClipRes() { }

	// RVA: 0x6E0E45C Offset: 0x6E0E45C VA: 0x6E0E45C Slot: 130
	public virtual AnimationID GetAnimName() { }

	// RVA: 0x6E0E508 Offset: 0x6E0E508 VA: 0x6E0E508
	public int GetAnimPose(HMGPJFPFGNN HEMMGKMEMIJ) { }

	// RVA: 0x6E0DC38 Offset: 0x6E0DC38 VA: 0x6E0DC38
	private static int KNKNGBICBOB(Vehicle JBMPFMACHCD) { }

	// RVA: 0x6E0DDE0 Offset: 0x6E0DDE0 VA: 0x6E0DDE0
	protected float GKEGHFDCDEE(float KINDDAJAODF) { }

	// RVA: 0x6E0DF48 Offset: 0x6E0DF48 VA: 0x6E0DF48
	private void BNMKALHHKAK(int PFLFKDEKGKC, HMGPJFPFGNN JMFBIBMAPGC) { }

	// RVA: 0x6E0DA84 Offset: 0x6E0DA84 VA: 0x6E0DA84
	private bool OBHDMPPPEPK(int GFHPKLKJEJJ, float LFLCFKIEFAG) { }

	// RVA: 0x6E0E6B4 Offset: 0x6E0E6B4 VA: 0x6E0E6B4 Slot: 131
	public virtual void SyncChangeShape(byte PACALFLMOPP) { }

	// RVA: 0x6E0E76C Offset: 0x6E0E76C VA: 0x6E0E76C Slot: 132
	public virtual void SendChangeShape() { }

	// RVA: 0x6E0E7C8 Offset: 0x6E0E7C8 VA: 0x6E0E7C8 Slot: 133
	public virtual void SyncParachuteState(byte HKFDKOHDDEG) { }

	// RVA: 0x6E0E82C Offset: 0x6E0E82C VA: 0x6E0E82C
	public bool IsLocalAuth() { }

	// RVA: 0x6E0E894 Offset: 0x6E0E894 VA: 0x6E0E894
	public void SyncChangeAuth(bool AOHNJAJCNIN, uint JDMMEAKMMJA) { }

	// RVA: 0x6E0E928 Offset: 0x6E0E928 VA: 0x6E0E928
	public void SyncChangeSeat(FDLLJBAIAKK KDBEECBLKGE, FDLLJBAIAKK EIENHLODFGA, float EAEOFDEMINO) { }

	// RVA: 0x6DF6EFC Offset: 0x6DF6EFC VA: 0x6DF6EFC
	private void CHIIOFCCHHH() { }

	// RVA: 0x6E0EEC0 Offset: 0x6E0EEC0 VA: 0x6E0EEC0
	public bool HasPendingChangeSeatRequest() { }

	// RVA: 0x6E0EF28 Offset: 0x6E0EF28 VA: 0x6E0EF28 Slot: 134
	protected virtual void CJAEFHHEKMJ() { }

	// RVA: 0x6E0EF84 Offset: 0x6E0EF84 VA: 0x6E0EF84 Slot: 135
	protected virtual void AMOKNKFFDMP() { }

	// RVA: 0x6DF72B4 Offset: 0x6DF72B4 VA: 0x6DF72B4
	private void HHMJBIBBCKA(FDLLJBAIAKK KDBEECBLKGE, FDLLJBAIAKK EIENHLODFGA) { }

	// RVA: 0x6E0EFE0 Offset: 0x6E0EFE0 VA: 0x6E0EFE0 Slot: 80
	public bool DriverHasInput() { }

	// RVA: 0x6DF39D4 Offset: 0x6DF39D4 VA: 0x6DF39D4
	public bool get_IsBoosting() { }

	// RVA: 0x6E0F0D0 Offset: 0x6E0F0D0 VA: 0x6E0F0D0 Slot: 136
	public virtual bool get_IsJumping() { }

	// RVA: 0x6E0F198 Offset: 0x6E0F198 VA: 0x6E0F198
	public bool get_HasMissleLauncher() { }

	// RVA: 0x6E0F208 Offset: 0x6E0F208 VA: 0x6E0F208
	protected IEOBEDCFOGJ EPGFBNCPFFN(CKDLPOMNIAL OADIMEDFCLO) { }

	// RVA: 0x6E0F040 Offset: 0x6E0F040 VA: 0x6E0F040
	protected bool LLKIBKFGNKI(CKDLPOMNIAL OADIMEDFCLO) { }

	// RVA: 0x6E00A80 Offset: 0x6E00A80 VA: 0x6E00A80
	public void StopUseItem(CKDLPOMNIAL OADIMEDFCLO) { }

	// RVA: 0x6E00B18 Offset: 0x6E00B18 VA: 0x6E00B18
	protected void ALEGJEPOICH(CKDLPOMNIAL OADIMEDFCLO, bool EDHNKEMKHBO) { }

	// RVA: 0x6E0F2A4 Offset: 0x6E0F2A4 VA: 0x6E0F2A4 Slot: 137
	public virtual bool IsGranded() { }

	// RVA: 0x6E0F3BC Offset: 0x6E0F3BC VA: 0x6E0F3BC
	public bool InWaterAndShouldBreak() { }

	// RVA: 0x6E0F44C Offset: 0x6E0F44C VA: 0x6E0F44C
	public void AddWeapon(JBEPLCLMGNM HPAKKCNDGNG) { }

	// RVA: 0x6E0F584 Offset: 0x6E0F584 VA: 0x6E0F584
	public void ActiveWeapon(JBEPLCLMGNM HPAKKCNDGNG) { }

	// RVA: 0x6E0F6A8 Offset: 0x6E0F6A8 VA: 0x6E0F6A8 Slot: 138
	public virtual void InitStateWithPlayer(bool BNFOCHEGDIM, byte CCOHEAGHEKA, Player JANOCFGEMGM, bool HCNMPGLJCEN = false, int AEEFBFFOCEH = -1) { }

	// RVA: 0x6E0F758 Offset: 0x6E0F758 VA: 0x6E0F758 Slot: 139
	public virtual void StartOnBoard() { }

	// RVA: 0x6E0F7B4 Offset: 0x6E0F7B4 VA: 0x6E0F7B4 Slot: 140
	public virtual void StartSkyDiving() { }

	// RVA: 0x6E0F810 Offset: 0x6E0F810 VA: 0x6E0F810 Slot: 141
	public virtual void StartParachute() { }

	// RVA: 0x6E0F86C Offset: 0x6E0F86C VA: 0x6E0F86C Slot: 142
	public virtual bool IsInParachuteJumpState() { }

	// RVA: 0x6E0F8C0 Offset: 0x6E0F8C0 VA: 0x6E0F8C0 Slot: 143
	public virtual void OnBevActionCome() { }

	// RVA: 0x6E0F91C Offset: 0x6E0F91C VA: 0x6E0F91C Slot: 144
	public virtual bool IsOnBoard() { }

	// RVA: 0x6E0F970 Offset: 0x6E0F970 VA: 0x6E0F970 Slot: 145
	public virtual void StopParachutEffect() { }

	// RVA: 0x6E0F9CC Offset: 0x6E0F9CC VA: 0x6E0F9CC Slot: 146
	public virtual void SyncAirDropState(byte AOKFHPKKDCC) { }

	// RVA: 0x6E0FAC8 Offset: 0x6E0FAC8 VA: 0x6E0FAC8
	private void CJICOJPCCFA() { }

	// RVA: 0x6E0FD64 Offset: 0x6E0FD64 VA: 0x6E0FD64
	private void NFAHAHHDMND() { }

	// RVA: 0x6DEFE80 Offset: 0x6DEFE80 VA: 0x6DEFE80
	private void BIIFEADMAOO() { }

	// RVA: 0x6DF6CCC Offset: 0x6DF6CCC VA: 0x6DF6CCC
	private void FGGEAAGGGEL(Vector3 HPOJGCIBGJM) { }

	// RVA: 0x6E05788 Offset: 0x6E05788 VA: 0x6E05788
	protected void MHFDPLGOBDF(bool LMMICKKKMFH) { }

	// RVA: 0x6E0FF04 Offset: 0x6E0FF04 VA: 0x6E0FF04 Slot: 87
	public void Mount(int KPOPBJOJPNH, LevelMissile HJPGAINMBDF) { }

	// RVA: 0x6E10340 Offset: 0x6E10340 VA: 0x6E10340
	private void IBKIFNCFLJP(int KPOPBJOJPNH, LevelMissile HJPGAINMBDF) { }

	// RVA: 0x6E1053C Offset: 0x6E1053C VA: 0x6E1053C Slot: 88
	public void UnMount(int KPOPBJOJPNH, LevelMissile HJPGAINMBDF) { }

	// RVA: 0x6DF1970 Offset: 0x6DF1970 VA: 0x6DF1970 Slot: 89
	public void ReleaseMounted() { }

	// RVA: 0x6E106B4 Offset: 0x6E106B4 VA: 0x6E106B4 Slot: 147
	public virtual void OpenDriverFireHudInNeed() { }

	// RVA: 0x6E00374 Offset: 0x6E00374 VA: 0x6E00374
	public void OpenPassengerSkillHudInNeed() { }

	// RVA: 0x6DFFFB8 Offset: 0x6DFFFB8 VA: 0x6DFFFB8
	private void CDAEIHIEPJD() { }

	// RVA: 0x6E107C0 Offset: 0x6E107C0 VA: 0x6E107C0 Slot: 148
	public virtual void SyncVehicleStable(bool HCAMMFGKPCP) { }

	// RVA: 0x6E10824 Offset: 0x6E10824 VA: 0x6E10824 Slot: 149
	public virtual void SyncVehicleSkin(uint JHJNPFLNDDM, bool LLHGCCMHAJE = false) { }

	// RVA: 0x6E10FF4 Offset: 0x6E10FF4 VA: 0x6E10FF4
	public void SwitchVehicleSkinBuff() { }

	[IDTag(0)]
	// RVA: 0x6E11148 Offset: 0x6E11148 VA: 0x6E11148
	public static VehicleSkinInfoBase GetSkinInfoFromPool(ResourceID KMDCMHFGNEI) { }

	[IDTag(1)]
	// RVA: 0x6E04510 Offset: 0x6E04510 VA: 0x6E04510
	public void GetSkinInfoFromPool(ResourceID KMDCMHFGNEI, Action<VehicleSkinInfoBase> KCKLDNKGKGJ) { }

	// RVA: 0x6E10DDC Offset: 0x6E10DDC VA: 0x6E10DDC
	protected void JBJBJOKKGHK(ResourceID DAHFHKFIFPP, bool GOHNKEMCMLB) { }

	// RVA: 0x6E0347C Offset: 0x6E0347C VA: 0x6E0347C
	private void ILONIICHNHI() { }

	// RVA: 0x6E11330 Offset: 0x6E11330 VA: 0x6E11330
	private void DAEAPDJGFPK(uint EIECGJDANGA, bool BDLCIABCFAM, Object APLOHOJKLAG) { }

	// RVA: 0x6DF00C8 Offset: 0x6DF00C8 VA: 0x6DF00C8
	private void AKABBLIGFIN(bool GCMCEJBKMBH) { }

	// RVA: 0x6E114C8 Offset: 0x6E114C8 VA: 0x6E114C8 Slot: 150
	protected virtual void FODPNPLKMLO(VehicleSkinInfoBase EHIAKCHAABD) { }

	// RVA: 0x6E11EE0 Offset: 0x6E11EE0 VA: 0x6E11EE0 Slot: 151
	protected virtual void JNDEKHDKDOH() { }

	// RVA: 0x6E11D48 Offset: 0x6E11D48 VA: 0x6E11D48
	private void IDEGNCJCAHI() { }

	// RVA: 0x6E11C00 Offset: 0x6E11C00 VA: 0x6E11C00
	private void GDLPBKMMOHB(VehicleSkinInfoBase GBALFEDNMKD) { }

	// RVA: 0x6E11FE4 Offset: 0x6E11FE4 VA: 0x6E11FE4
	private VehicleSkinData MDFAKCJAKBO() { }

	// RVA: 0x6E12148 Offset: 0x6E12148 VA: 0x6E12148
	private bool FCKGAGLDBLE(VehicleSkinData GADCHHEEGPN) { }

	// RVA: 0x6E122C4 Offset: 0x6E122C4 VA: 0x6E122C4 Slot: 152
	public virtual void ChangeProperty(string CNEIHENGFCB, float IOEPFOEEPFG) { }

	// RVA: 0x6E130D0 Offset: 0x6E130D0 VA: 0x6E130D0
	public uint GetCurRealSkinID() { }

	// RVA: 0x6E13128 Offset: 0x6E13128 VA: 0x6E13128
	public bool GetCurRealSkinReady() { }

	// RVA: 0x6E13180 Offset: 0x6E13180 VA: 0x6E13180
	public GameObject GetCurrentVehicleSkinRoot() { }

	// RVA: 0x6E13260 Offset: 0x6E13260 VA: 0x6E13260 Slot: 92
	private string COW.GamePlay.IUGCBridgingEntity.UGCEntityID() { }

	// RVA: 0x6E13358 Offset: 0x6E13358 VA: 0x6E13358 Slot: 93
	private string COW.GamePlay.IUGCBridgingEntity.UGCArchTypeID() { }

	// RVA: 0x6E13450 Offset: 0x6E13450 VA: 0x6E13450 Slot: 94
	private bool COW.GamePlay.IUGCBridgingEntity.IsStatic() { }

	// RVA: 0x6E13534 Offset: 0x6E13534 VA: 0x6E13534
	public void SetVelocity(Vector3 HOBIAEEIOPJ) { }

	// RVA: 0x6E13648 Offset: 0x6E13648 VA: 0x6E13648
	public ADPILIKFBAN GetPilotMode() { }

	// RVA: 0x6E136A8 Offset: 0x6E136A8 VA: 0x6E136A8
	public void SetPilotMode(ADPILIKFBAN MCKPAINKNPJ) { }

	// RVA: 0x6E13710 Offset: 0x6E13710 VA: 0x6E13710
	public bool IsBountyMoto() { }

	// RVA: 0x6E137AC Offset: 0x6E137AC VA: 0x6E137AC Slot: 153
	public virtual string GetIconInMap() { }

	// RVA: 0x6E13834 Offset: 0x6E13834 VA: 0x6E13834 Slot: 154
	public virtual bool IsLimitTimeUsage() { }

	// RVA: 0x6E13890 Offset: 0x6E13890 VA: 0x6E13890
	public void RefreshControllerSpeedScale() { }

	// RVA: 0x6E13B84 Offset: 0x6E13B84 VA: 0x6E13B84 Slot: 155
	public virtual void PlayEffect(uint EPAFLCAHJMH) { }

	// RVA: 0x6E13BE0 Offset: 0x6E13BE0 VA: 0x6E13BE0 Slot: 156
	public virtual bool CanDriverFire() { }

	// RVA: 0x6E13C34 Offset: 0x6E13C34 VA: 0x6E13C34 Slot: 157
	public virtual void ForceStop(bool EGBAHLHIDOI = false) { }

	// RVA: 0x6E13D4C Offset: 0x6E13D4C VA: 0x6E13D4C Slot: 158
	public virtual void ForceBrake() { }

	// RVA: 0x6E13E64 Offset: 0x6E13E64 VA: 0x6E13E64 Slot: 159
	public virtual bool IsMoving() { }

	// RVA: 0x6E13EBC Offset: 0x6E13EBC VA: 0x6E13EBC Slot: 160
	public virtual bool IsBrakeTurning() { }

	// RVA: 0x6E13F18 Offset: 0x6E13F18 VA: 0x6E13F18 Slot: 161
	public virtual bool ShouldAlignAimToVehicleForward() { }

	// RVA: 0x6E13F6C Offset: 0x6E13F6C VA: 0x6E13F6C Slot: 162
	public virtual bool CanRequestOverdrive() { }

	// RVA: 0x6E13FCC Offset: 0x6E13FCC VA: 0x6E13FCC Slot: 163
	public virtual void RemoveForDestroy(bool HJBFKDAEBJE) { }

	// RVA: 0x6E14028 Offset: 0x6E14028 VA: 0x6E14028 Slot: 164
	public virtual ResourceID GetDustResourceID() { }

	// RVA: 0x6E140DC Offset: 0x6E140DC VA: 0x6E140DC
	public bool IsShowSpeedLine() { }

	// RVA: 0x6E14198 Offset: 0x6E14198 VA: 0x6E14198
	public bool IsShowHorseMoveEffect() { }

	// RVA: 0x6E142D4 Offset: 0x6E142D4 VA: 0x6E142D4 Slot: 165
	public virtual ResourceID GetSpeedLineEffect() { }

	// RVA: 0x6E14388 Offset: 0x6E14388 VA: 0x6E14388 Slot: 166
	public virtual string GetTeammateVehicleIcon() { }

	// RVA: 0x6E14410 Offset: 0x6E14410 VA: 0x6E14410 Slot: 167
	public virtual void RefreshIdleHoldWeaponAnim() { }

	// RVA: 0x6E14464 Offset: 0x6E14464 VA: 0x6E14464 Slot: 168
	public virtual void RefreshHealState() { }

	// RVA: 0x6E144C0 Offset: 0x6E144C0 VA: 0x6E144C0 Slot: 169
	public virtual ResourceID GetWeaponHitEffect() { }

	// RVA: 0x6E1457C Offset: 0x6E1457C VA: 0x6E1457C Slot: 170
	public virtual ResourceID GetWeaponHitSound() { }

	// RVA: 0x6E14638 Offset: 0x6E14638 VA: 0x6E14638 Slot: 171
	public virtual ResourceID GetHitSound() { }

	// RVA: 0x6E146F4 Offset: 0x6E146F4 VA: 0x6E146F4 Slot: 172
	protected virtual Bounds IGFFONOLEGN(Transform APLOHOJKLAG, bool DJKABDLOOLH = false) { }

	// RVA: 0x6E147C0 Offset: 0x6E147C0 VA: 0x6E147C0 Slot: 173
	public virtual bool CanIgnoreAimAssistBySkill() { }

	// RVA: 0x6E14818 Offset: 0x6E14818 VA: 0x6E14818
	public void .ctor() { }

	// RVA: 0x6E14DE8 Offset: 0x6E14DE8 VA: 0x6E14DE8
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x6E14F78 Offset: 0x6E14F78 VA: 0x6E14F78
	private void BBBLPPJFCFP(VehicleSkinInfoBase GBALFEDNMKD) { }

	[CompilerGenerated]
	// RVA: 0x6E15090 Offset: 0x6E15090 VA: 0x6E15090
	private void LBCBMOKDHMP(CommonParticleEffect MIGLAKFDFPP) { }

	[CompilerGenerated]
	// RVA: 0x6E150D4 Offset: 0x6E150D4 VA: 0x6E150D4
	private void BHKNBOCNCHN(CommonParticleEffect MIGLAKFDFPP) { }

	// RVA: 0x6E151A0 Offset: 0x6E151A0 VA: 0x6E151A0
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x6E151A8 Offset: 0x6E151A8 VA: 0x6E151A8
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x6E151B0 Offset: 0x6E151B0 VA: 0x6E151B0
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x6E151B8 Offset: 0x6E151B8 VA: 0x6E151B8
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x6E151C0 Offset: 0x6E151C0 VA: 0x6E151C0
	public bool <>iFixBaseProxy_NeedAssit() { }

	// RVA: 0x6E151C8 Offset: 0x6E151C8 VA: 0x6E151C8
	public Vector3 <>iFixBaseProxy_GetAttackableCenterWS() { }

	// RVA: 0x6E151D0 Offset: 0x6E151D0 VA: 0x6E151D0
	public bool <>iFixBaseProxy_IsVisible() { }

	// RVA: 0x6E151D8 Offset: 0x6E151D8 VA: 0x6E151D8
	public uint <>iFixBaseProxy_GetAttackableID() { }

	// RVA: 0x6E151E0 Offset: 0x6E151E0 VA: 0x6E151E0
	public JCLCCLCFPOO <>iFixBaseProxy_GetAttackableType() { }

	// RVA: 0x6E151E8 Offset: 0x6E151E8 VA: 0x6E151E8
	public bool <>iFixBaseProxy_get_IsMovableEntity() { }

	// RVA: 0x6E151F0 Offset: 0x6E151F0 VA: 0x6E151F0
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x6E151F8 Offset: 0x6E151F8 VA: 0x6E151F8
	public void <>iFixBaseProxy_OnRecycleClearData() { }

	// RVA: 0x6E15200 Offset: 0x6E15200 VA: 0x6E15200
	public void <>iFixBaseProxy_OnReUse() { }

	// RVA: 0x6E15208 Offset: 0x6E15208 VA: 0x6E15208
	public void <>iFixBaseProxy_OnPaused() { }

	// RVA: 0x6E15210 Offset: 0x6E15210 VA: 0x6E15210
	public void <>iFixBaseProxy_OnResumed() { }

	// RVA: 0x6E15218 Offset: 0x6E15218 VA: 0x6E15218
	public void <>iFixBaseProxy_TakeDamage(AIKKFGIADLN P0, EMCCNFPLHJJ P1, List<float> P2, uint P3) { }

	// RVA: 0x6E15220 Offset: 0x6E15220 VA: 0x6E15220
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x6E15228 Offset: 0x6E15228 VA: 0x6E15228
	public bool <>iFixBaseProxy_CanAssistByUGC(float P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class FNIOKOCMLBN : ShadowStateBase // TypeDefIndex: 37943
{

	// Fields
	public Vector3 ANAIGJIFOAK; // 0x24
	public Quaternion EENNOFPPBCF; // 0x30
	public Quaternion NAOHCOCPGBI; // 0x40
	public Vector3 NKJJDGNCAMB; // 0x50
	public float LCABIEMFLDD; // 0x5C
	public Vector3 CIIBADFCFHN; // 0x60

	// Methods

	// RVA: 0x6E15F80 Offset: 0x6E15F80 VA: 0x6E15F80
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PBHFBGPNKOD // TypeDefIndex: 37944
{

	// Fields
	public int value__; // 0x0
	public const Vehicle.PBHFBGPNKOD EVehicleAuthState_None = 0;
	public const Vehicle.PBHFBGPNKOD EVehicleAuthState_Local = 1;
	public const Vehicle.PBHFBGPNKOD EVehicleAuthState_Network = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SmokeParam // TypeDefIndex: 37945
{

	// Fields
	public float HpRate; // 0x10
	public string ResID; // 0x18
	public Transform Transform; // 0x20

	// Methods

	// RVA: 0x6E15F88 Offset: 0x6E15F88 VA: 0x6E15F88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class RustObjectScaleCache : MonoBehaviour // TypeDefIndex: 37946
{

	// Fields
	public Vector3 OriginalScale; // 0x20

	// Methods

	// RVA: 0x6E15F90 Offset: 0x6E15F90 VA: 0x6E15F90
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DBKPDLDDLGP // TypeDefIndex: 37947
{

	// Fields
	public FDLLJBAIAKK GIACLLGDJFO; // 0x10
	public FDLLJBAIAKK DJHAKOFENDG; // 0x18

	// Methods

	// RVA: 0x6E15F98 Offset: 0x6E15F98 VA: 0x6E15F98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class MKPFMOGEKML // TypeDefIndex: 37948
{

	// Fields
	internal const int GNGAJKMPKGE = 8;
	internal const int AEPMNDOCOGO = 4;
	internal const int ADIJEJPOJCM = 4;
	internal readonly float[] MJFGGGPJAAJ; // 0x10
	internal readonly float[] LAMLBCIKBAN; // 0x18
	internal readonly float[] PPKKJONACAH; // 0x20
	internal readonly float[] IKBFCJJBFDC; // 0x28
	internal readonly bool[] IPEKBFMMJOP; // 0x30
	internal readonly bool[] AADGMHAPHFN; // 0x38
	internal readonly float[] MJJKOBHFFJI; // 0x40
	internal readonly bool[] DLECHEEPKJO; // 0x48
	internal readonly float[] GBHKLAFDDOF; // 0x50
	internal readonly bool[] PCDGLCLCLKM; // 0x58

	// Methods

	// RVA: 0x6E15FA0 Offset: 0x6E15FA0 VA: 0x6E15FA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class IDGLOILIMFI // TypeDefIndex: 37949
{

	// Fields
	public Vehicle GNOIJAKDDPN; // 0x10
	public ResourceID IJNPKCNDFGJ; // 0x18
	public Action<CommonParticleEffect> KCKLDNKGKGJ; // 0x20
	public Transform DMNLKHIKMBH; // 0x28
	public ResourceID KEDOBEABDHB; // 0x30

	// Methods

	// RVA: 0x6E16120 Offset: 0x6E16120 VA: 0x6E16120
	public void .ctor() { }

	// RVA: 0x6E16128 Offset: 0x6E16128 VA: 0x6E16128
	internal void DCIMDAKNIKB(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class DOBJBIGMJGP // TypeDefIndex: 37950
{

	// Fields
	public Vehicle GNOIJAKDDPN; // 0x10
	public float FJEKAPJANOD; // 0x18

	// Methods

	// RVA: 0x6E163BC Offset: 0x6E163BC VA: 0x6E163BC
	public void .ctor() { }

	// RVA: 0x6E163C4 Offset: 0x6E163C4 VA: 0x6E163C4
	internal void BPPFEIOGABD(CommonParticleEffect MIGLAKFDFPP) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class FJAJMJBHMAJ // TypeDefIndex: 37951
{

	// Fields
	public Vehicle GNOIJAKDDPN; // 0x10
	public Transform CGBFKGHCDGL; // 0x18
	public Action<CommonParticleEffect> KCKLDNKGKGJ; // 0x20

	// Methods

	// RVA: 0x6E16428 Offset: 0x6E16428 VA: 0x6E16428
	public void .ctor() { }

	// RVA: 0x6E16430 Offset: 0x6E16430 VA: 0x6E16430
	internal void HFMLOPOJALF(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class EBNPPBAMHNG // TypeDefIndex: 37952
{

	// Fields
	public Vehicle GNOIJAKDDPN; // 0x10
	public ResourceID IJNPKCNDFGJ; // 0x18
	public Vector3 BPLKLIICDKO; // 0x1C

	// Methods

	// RVA: 0x6E166DC Offset: 0x6E166DC VA: 0x6E166DC
	public void .ctor() { }

	// RVA: 0x6E166E4 Offset: 0x6E166E4 VA: 0x6E166E4
	internal void OHAEPDMDDKB(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class DKLEMLHPFKD // TypeDefIndex: 37953
{

	// Fields
	public Vehicle GNOIJAKDDPN; // 0x10
	public ResourceID IJNPKCNDFGJ; // 0x18
	public int CDMGFBPGJBE; // 0x1C

	// Methods

	// RVA: 0x6E16A54 Offset: 0x6E16A54 VA: 0x6E16A54
	public void .ctor() { }

	// RVA: 0x6E16A5C Offset: 0x6E16A5C VA: 0x6E16A5C
	internal void IAMBNJCBAFK(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class BGEHCDFOJLA // TypeDefIndex: 37954
{

	// Fields
	public Vehicle GNOIJAKDDPN; // 0x10
	public ResourceID KMDCMHFGNEI; // 0x18
	public Action<VehicleSkinInfoBase> KCKLDNKGKGJ; // 0x20

	// Methods

	// RVA: 0x6E16E80 Offset: 0x6E16E80 VA: 0x6E16E80
	public void .ctor() { }

	// RVA: 0x6E16E88 Offset: 0x6E16E88 VA: 0x6E16E88
	internal void GAEEHLAAFGK(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class DLHFBEPLKIP : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37955
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public uint MPANKDAEAAM; // 0x20
	public Vehicle GNOIJAKDDPN; // 0x28
	public CollisionDetectionMode CBBEPDEKBLN; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6E17104 Offset: 0x6E17104 VA: 0x6E17104
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6E17130 Offset: 0x6E17130 VA: 0x6E17130 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6E17134 Offset: 0x6E17134 VA: 0x6E17134 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6E17274 Offset: 0x6E17274 VA: 0x6E17274 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6E1727C Offset: 0x6E1727C VA: 0x6E1727C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6E172BC Offset: 0x6E172BC VA: 0x6E172BC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class BAECIOMAICH : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37956
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public uint MPANKDAEAAM; // 0x20
	public Vehicle GNOIJAKDDPN; // 0x28
	public bool NJNNGDPCFBL; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6E172C4 Offset: 0x6E172C4 VA: 0x6E172C4
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6E172F0 Offset: 0x6E172F0 VA: 0x6E172F0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6E172F4 Offset: 0x6E172F4 VA: 0x6E172F4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6E17434 Offset: 0x6E17434 VA: 0x6E17434 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6E1743C Offset: 0x6E1743C VA: 0x6E1743C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6E1747C Offset: 0x6E1747C VA: 0x6E1747C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class ELMPMEPFPEJ : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 37957
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public float PCECDOJFDCB; // 0x20
	public CommonParticleEffect MIGLAKFDFPP; // 0x28
	public Vehicle GNOIJAKDDPN; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6E17484 Offset: 0x6E17484 VA: 0x6E17484
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6E174B0 Offset: 0x6E174B0 VA: 0x6E174B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6E174B4 Offset: 0x6E174B4 VA: 0x6E174B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6E17658 Offset: 0x6E17658 VA: 0x6E17658 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6E17660 Offset: 0x6E17660 VA: 0x6E17660 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6E176A0 Offset: 0x6E176A0 VA: 0x6E176A0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
