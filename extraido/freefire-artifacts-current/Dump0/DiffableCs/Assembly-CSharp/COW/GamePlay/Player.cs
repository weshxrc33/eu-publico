// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class Player : AttackableEntity, AJFNBOLNFHD, JOOIOMGCLOO, ONIFEDDFOOH, IReusableObjectOwner, JMFCHMAHLBB, MOIBDFMJKDI, IEventContext // TypeDefIndex: 34095
{

	// Fields
	private Material[] JILDJFLJMCI; // 0x88
	private bool APABJHDNHDA; // 0x90
	private Material IGHAKIBNOJB; // 0x98
	private Material DLCGMCGNPCO; // 0xA0
	private MaterialPropertyBlock JGCKKFMNJCB; // 0xA8
	private uint EKDGEIKEDOM; // 0xB0
	private UMAData DIGDEDABKMB; // 0xB8
	private LazyDictionary<uint, uint> MNLONOLELFF; // 0xC0
	private LazyDictionary<uint, uint> BIAJENNJFMH; // 0xC8
	private readonly LazyDictionary<uint, GPABHBPMNLB> GIJGCACMDCK; // 0xD0
	private readonly List<DBFHCIFNPJF> HLINKHHPIBF; // 0xD8
	private readonly HashSet<uint> DIJDDNJJOEJ; // 0xE0
	public bool IsFrozenKnockDown; // 0xE8
	[CompilerGenerated]
	private bool <GDGPLAIGNIA>k__BackingField; // 0xE9
	private Dictionary<ulong, Player.ANIKAFJJJMK> BPMKICHIOIA; // 0xF0
	private ResourceID BGDOPONFKJE; // 0xF8
	private HashSet<uint> HLIHDKBBDLF; // 0x100
	private ResourceID FOLAEEDBOON; // 0x108
	private ResourceID FDAHOGHIOEB; // 0x10C
	private Vector3 AFDLBONJIEK; // 0x110
	private Dictionary<uint, Player.GEKNAHLNEBH> EANAIGMMDDN; // 0x120
	private bool FPILPHOALHC; // 0x128
	private Dictionary<uint, Player.PCBFKJMEMIG> OFDLGIHGNKI; // 0x130
	private readonly Dictionary<uint, int> FDDPPIBMPGJ; // 0x138
	private AudioResource DIHJFBIKJKF; // 0x140
	private readonly HashSet<uint> GAANHJCPEDA; // 0x148
	private readonly Dictionary<uint, Player.GDBNHCNEEJE> LOGIPIEKHPK; // 0x150
	private uint EANEEIHKIPH; // 0x158
	private Vector3 NMAJMPNENAF; // 0x15C
	private List<uint> GACDAAOJLJP; // 0x168
	private UIHudStormBuffProgressController BIPCIJLAJOI; // 0x170
	private const float ECJMOECMFJA = 1;
	private Dictionary<uint, List<uint>> EJCILMJIANN; // 0x178
	private Dictionary<uint, List<uint>> NHDJPMLEMKI; // 0x180
	private Dictionary<uint, OAEJAOHALBJ> MHFOJCMGENN; // 0x188
	private Comparison<LBEGNBJCAOD> PEGOHAHOBBA; // 0x190
	private List<LBEGNBJCAOD> LDOBLBGOIKH; // 0x198
	private List<LBEGNBJCAOD> DJFNDNGCEHE; // 0x1A0
	private List<LBEGNBJCAOD> BNPJOJFEDMF; // 0x1A8
	private Comparison<FOJDIENJPEP> AODNNNKGIAB; // 0x1B0
	private List<FOJDIENJPEP> EFOGIEEICPE; // 0x1B8
	private uint NDLKNOMPLKL; // 0x1C0
	private uint CIIJPIDPPFK; // 0x1C4
	private uint EBMNEEHJMCC; // 0x1C8
	private bool LFOHODKMJHH; // 0x1CC
	private LLAJDCIDIPF MOBHAJIJJLH; // 0x1D0
	private PABGEHGIKIL EPDGAHEGKAD; // 0x1D8
	private HJAGIEJPDGB PIPEFFPLLJI; // 0x1E0
	private Dictionary<uint, Player.IPHJJEBANLI> OMPMPBOHIIJ; // 0x1E8
	private Dictionary<uint, NPAANKEJOKB> KCAOBCGKMHM; // 0x1F0
	private MEMJDPIMBDK APKIEEPHDFJ; // 0x1F8
	private LOEHBEGEOPM BNKIBKOGHCG; // 0x200
	private Dictionary<ulong, Player.FCKMILOGOFF> IJDPFIFFPKC; // 0x208
	private Dictionary<uint, Player.EKEDADOLANC> FMKNDOJFLCP; // 0x210
	private Dictionary<ulong, Player.GJGFNGFMMAP> EANDPNHNKPO; // 0x218
	private bool MFILLABHJON; // 0x220
	private readonly Dictionary<uint, float> MJIMKLCKACN; // 0x228
	private int CFANLEOIPGM; // 0x230
	private int DNFIGCHENPO; // 0x234
	private bool AKPLBKIIGHF; // 0x238
	private Dictionary<uint, Player.PNFEIFFLAML> MFEDADKAHKK; // 0x240
	private GameObject ANGIMKAHMKC; // 0x248
	private HashSet<uint> JNAHCDNICOI; // 0x250
	private HashSet<uint> GJOGFBCEDFE; // 0x258
	private uint DKDMFICGFBM; // 0x260
	private uint MBOGAELLIJL; // 0x264
	private GameObject NLOMEHJHCCA; // 0x268
	private uint CIJMGFFENJD; // 0x270
	private float LIKCECICFIK; // 0x274
	public float GBFootballEndTime; // 0x278
	public float GBFootballStartTime; // 0x27C
	private GBGPFootballHitFlyTrigger JGDJPHHDGJH; // 0x280
	private bool JLNIOPHFNCD; // 0x288
	private bool IJAFBKJMDNG; // 0x289
	private bool FCDHLCNGHCP; // 0x28A
	[CompilerGenerated]
	private Vector3 <FFIIFLHAPIO>k__BackingField; // 0x28C
	private Coroutine NMDDNINPNDG; // 0x298
	private float AFHLDPOHCBO; // 0x2A0
	private Player DNGPCBHMAAG; // 0x2A8
	private Vector3 EBCCDAPMMEC; // 0x2B0
	private float LKELKPPKLNB; // 0x2BC
	private const float HDACDAKBAPN = 0.1;
	private bool BCNLNECBLGK; // 0x2C0
	public uint InteractingReviveBoxID; // 0x2C4
	public LevelSeafoodLittleGirl CurrSeafoodLittleGirl; // 0x2C8
	public bool UGCRequestJump; // 0x2D0
	public bool UGCStartFiring; // 0x2D1
	public int JumpCount; // 0x2D4
	[CompilerGenerated]
	private bool <GLBLKGHHINA>k__BackingField; // 0x2D8
	[CompilerGenerated]
	private PhysicalCCT <IAGCOKJGJJC>k__BackingField; // 0x2E0
	private Vector3 FPABPCMMAPD; // 0x2E8
	public static Player.PEEAPHEFEGD m_PlayerFiringEvt; // 0x0
	public static Player.MNHMDDLNBME m_PlayerHPChangeEvt; // 0x8
	public static Player.FANJCCEMMAH m_PlayerEPChangeEvt; // 0x10
	public static Player.NPBHAGEDMLL m_PlayerIncreaseShootAndMoveSpeedSyncEvt; // 0x18
	public static Player.IFOHMGLFMCJ m_PlayerTeamShieldEvt; // 0x20
	public static Player.GJADLKKNMAA m_PlayerLandingFightProtectionInfoChangeEvt; // 0x28
	public static Player.HKBMFHCMBKN m_PlayerSerachEvt; // 0x30
	public static Player.ABDFGGBFAOA m_PlayerAimEvt; // 0x38
	public static Player.BGPHLFDNCBG PlayerSkillBrightEvt; // 0x40
	public static Player.IEMHAKOMAJJ PetSkillBrightEvt; // 0x48
	public static Player.GNIDMOIIDOP PlayerSkillPassiveCDEvt; // 0x50
	public static Player.KLIGIIDNIFG PetSkillCDEvt; // 0x58
	public static Player.CNFBGMLAIBF HudPlayerSkillBrightAnimEvt; // 0x60
	public static Player.IDJFPBHDBHA HudPetSkillBrightAnimEvt; // 0x68
	public static Player.AOABLHIIKFC HudPlayerSkillFlashAnimEvt; // 0x70
	public static Player.FNMPCKBJAAG HudPetSkillFlashAnimEvt; // 0x78
	public static Player.MKOKPCMGJHK HudPetSkillChangeIconEvt; // 0x80
	public static Player.EMJGIBCJLOF HudPlayerSkillPassiveCDAnimEvt; // 0x88
	public static Player.LDKKKGOJCMB HudPetSkillCDAnimEvt; // 0x90
	public static Player.LJHFPAPOOIN m_LocalPlayerHitEvt; // 0x98
	public static Player.AHOBOJNHDEB m_LPickupAreaEvt; // 0xA0
	public static Player.DHABMIBMENJ m_PickupAreaEvt; // 0xA8
	public static Player.DOODOOJMPCC m_PreparationCancelEvt; // 0xB0
	public static Player.MMMLMCNDFDO m_PlayerSPChangeEvt; // 0xB8
	public static Player.OEJDEAOGEGF hitArmorEvent; // 0xC0
	public static Player.HGMJFCMJAGC PlayerIDEvt; // 0xC8
	public static Player.EDNCHBCACFE PlayerBoolStateEvt; // 0xD0
	public static Player.ICDHPFKEDKO PlayerKillEvt; // 0xD8
	public static Player.PONHGFMOCNL PersonaHitEvt; // 0xE0
	public static Player.CMGFOIMCBHN PersonaBreakEvt; // 0xE8
	public static Player.PNMKAFJOPBC PlayerChangeTeamEvt; // 0xF0
	private bool PCPJEEMNMNJ; // 0x2F4
	private static readonly Player.OLONMBAMCBM POAMMCEGBPE; // 0xF8
	private Player.OLONMBAMCBM AADEKPOLKKP; // 0x2F8
	public LazyDictionary<uint, uint> InventoryMap3P; // 0x300
	public LevelBombModeBomb TriggerBombModeBomb; // 0x308
	protected Player.FHINCLNDNLD HKMILBAMPFC; // 0x310
	protected Dictionary<HMGPJFPFGNN, Player.FHINCLNDNLD> CJJPDDLANKN; // 0x318
	protected ResourceID FNLCMIBLOEF; // 0x320
	protected uint HLKENAAGNOK; // 0x324
	protected GameObject EEFMMCLGEPM; // 0x328
	protected ResourceID AFGBFIGINMF; // 0x330
	private Dictionary<uint, int> OFIFFGAILAP; // 0x338
	private Dictionary<int, uint> EEDECLLFDII; // 0x340
	private Dictionary<int, uint> EFBMEGJBLOE; // 0x348
	private LazyDictionary<uint, GameObject> GGBJHOPIHDJ; // 0x350
	protected GameObject EMOINDFBEDA; // 0x358
	protected uint NFDHCBIEIDI; // 0x360
	public bool isInZeppelin; // 0x364
	protected uint JEFFKHHCGAF; // 0x368
	private bool GJLBHIJNGAH; // 0x36C
	private bool GBEMEMLBHEO; // 0x36D
	private float ACPNCMIEBNN; // 0x370
	private float JBCBDOAEFIB; // 0x374
	protected bool CLCPEBKNOFD; // 0x378
	protected GameObject JIGBACJPILF; // 0x380
	private Dictionary<uint, ushort> FMLIPBHMIBD; // 0x388
	public List<LevelMovePlatform> m_PendingMovePlatformList; // 0x390
	protected Vector3 PKDLAHCEIPM; // 0x398
	public bool UseAimForwardAsForward; // 0x3A4
	public bool NeedShowVehicleScanTips; // 0x3A5
	public bool NeedShowVehicleFortressTips; // 0x3A6
	private bool LOFICNEHLOA; // 0x3A7
	private bool IKPDJJIGLCO; // 0x3A8
	public bool IsPersonaEPDown; // 0x3A9
	public bool IsPersonaEPUp; // 0x3AA
	public Action LateUpdateFunc; // 0x3B0
	protected bool LGJBCONJIMJ; // 0x3B8
	protected Vector3 HLCCJOOGMLI; // 0x3BC
	private float JPKIENLAAIA; // 0x3C8
	private Action MNONCFKGKDD; // 0x3D0
	private float KPHAOGAPNKG; // 0x3D8
	private float LKJIAPCFKMC; // 0x3DC
	public static float REQUEST_STROP_ACTION_CD; // 0x100
	private float OBBELPCKDKI; // 0x3E0
	public static OKPIHDBPENE s_bbUpdateRes; // 0x108
	private static List<string> JBOCGPHECFC; // 0x110
	private static Dictionary<string, Player.ADMNGLOGIDL> KMCAJJMJFHA; // 0x118
	protected readonly LazyDictionary<uint, WeaponSkinRightDesc> JCMHGMLIMNE; // 0x3E8
	[CompilerGenerated]
	private bool <IJCIIELNADO>k__BackingField; // 0x3F0
	[CompilerGenerated]
	private float <CBCCGEAHAIA>k__BackingField; // 0x3F4
	private KOBFDPCGFND COFIHDBFFBE; // 0x3F8
	[CompilerGenerated]
	private bool <NLPFINILHKA>k__BackingField; // 0x3FC
	private List<Player.HHGFFNFHCGI> CGGCIFBFKNA; // 0x400
	protected GameObject AIDCOGCJJFK; // 0x408
	private EmoteLeaderCollider GBLKGKIHENG; // 0x410
	protected GameObject EHDHNDKJPMO; // 0x418
	protected bool FNGGPJGCNLE; // 0x420
	public uint m_KnockDownDamagePerSec; // 0x424
	private bool DNADIDMIALM; // 0x428
	protected uint NHGJPFGDKBF; // 0x42C
	private ODAOOGDOENO OIGFIDIBBPO; // 0x430
	private OMDOLGHHCIC DBAJKPFAMKG; // 0x438
	[CompilerGenerated]
	private float <HGMLMOMMIAF>k__BackingField; // 0x440
	[CompilerGenerated]
	private BCEIECBLPEM <KFLPLILOBEG>k__BackingField; // 0x444
	private CommonMeshEffect GELMKADDPMJ; // 0x448
	private float HBEJPAINMGK; // 0x450
	private ResourceID CBBMHLKGDLC; // 0x454
	private bool CODLPGOKPKO; // 0x458
	public Transform MainCameraTransform; // 0x460
	private Player.PPEBAKCDIGC OJLJBBPAOEJ; // 0x468
	private uint GELBAEMDGPG; // 0x46C
	protected ulong KOFIDKBHDBD; // 0x470
	public bool IsCadet; // 0x478
	protected HMGPJFPFGNN JDDGEGLJPPD; // 0x480
	protected bool NKGLJMGAAEE; // 0x498
	protected ulong JCPOONIFNID; // 0x4A0
	[CompilerGenerated]
	private int <FOAMAHBCNEF>k__BackingField; // 0x4A8
	public uint TeamModeID; // 0x4AC
	public bool IsShowEquip; // 0x4B0
	[CompilerGenerated]
	private HMGPJFPFGNN <AFLEJMDADNE>k__BackingField; // 0x4B8
	[CompilerGenerated]
	private uint <IAJHANAMCMG>k__BackingField; // 0x4D0
	[CompilerGenerated]
	private string <HGJNFGEBDKN>k__BackingField; // 0x4D8
	[CompilerGenerated]
	private string <PEFHALLLKNL>k__BackingField; // 0x4E0
	[CompilerGenerated]
	private uint <KJAKEDPLDIN>k__BackingField; // 0x4E8
	[CompilerGenerated]
	private uint <IKNLPPMDKFE>k__BackingField; // 0x4EC
	public bool PartyGameComboChanged; // 0x4F0
	public uint PartyGameMusicShootingIndex; // 0x4F4
	public uint ServerGameMusicShootingIndex; // 0x4F8
	protected object ODCJOIGJFLP; // 0x500
	protected string ELAEOPJOCGD; // 0x508
	public string OriginalNickName; // 0x510
	public bool IsClientBot; // 0x518
	private bool AGGAGCKPEFC; // 0x519
	private ulong FCCCNIBKCAB; // 0x520
	private uint OKBMKFOBOIN; // 0x528
	private List<AvatarSkillData> IKFACMGKLHI; // 0x530
	protected bool HOMCGBPPAJC; // 0x538
	[CompilerGenerated]
	private bool <PONFHGGBMLI>k__BackingField; // 0x539
	private EPreparationTimerType BLDEBJAKPDA; // 0x53C
	protected TBlackBoard PMJIGCJCCOP; // 0x540
	protected UserControlHandler CFGCFOJMDMO; // 0x548
	protected CharacterController DCDEAPCHEEH; // 0x550
	private bool GDKFBPFAIHC; // 0x558
	private bool OHBIHFMELPA; // 0x559
	private uint MAHFPHNIFHL; // 0x55C
	private bool HEGCFGMJOND; // 0x560
	private bool POEBONMLBKL; // 0x561
	protected uint FEHHEDOJCGN; // 0x564
	protected bool MLHFINNCDNJ; // 0x568
	[CompilerGenerated]
	private uint <JBNNNAFCMEI>k__BackingField; // 0x56C
	public bool m_GetInVehicle; // 0x570
	protected bool BKFCGCIOMAL; // 0x571
	[CompilerGenerated]
	private bool <POIIEAOLGPN>k__BackingField; // 0x572
	[CompilerGenerated]
	private bool <DNGGJECOONL>k__BackingField; // 0x573
	[CompilerGenerated]
	private bool <LLOFOGGLGKK>k__BackingField; // 0x574
	[CompilerGenerated]
	private bool <GNHCMHGFPDE>k__BackingField; // 0x575
	[CompilerGenerated]
	private AvatarEffect.EPlayerLastKillState <KCPDLPECIMI>k__BackingField; // 0x578
	[CompilerGenerated]
	private bool <CACNLKFEBGP>k__BackingField; // 0x57C
	private bool NBCKPCONDKP; // 0x57D
	private bool AFLAFKCIKFA; // 0x57E
	private bool NOJJACBMEAI; // 0x57F
	private bool CJLKKEPCPDN; // 0x580
	private bool OGHAPHKHEPF; // 0x581
	[CompilerGenerated]
	private bool <MABBPCJLEOF>k__BackingField; // 0x582
	protected LevelAmmoBox IDDHGBDOCOM; // 0x588
	[CompilerGenerated]
	private uint <IOIBLEDEFOD>k__BackingField; // 0x590
	[CompilerGenerated]
	private string <LJDLHECNAFP>k__BackingField; // 0x598
	[CompilerGenerated]
	private bool <ILJCPNIMPHI>k__BackingField; // 0x5A0
	public Vector3 TeamMapMark; // 0x5A4
	public bool ShowMapMark; // 0x5B0
	public bool ShowMarkBtn; // 0x5B1
	public uint CachedLastDriveVehicleObjID; // 0x5B4
	public float InCount; // 0x5B8
	public float UnCount; // 0x5BC
	public uint GetCount; // 0x5C0
	public uint AimCount; // 0x5C4
	private Quaternion KPJBJIPPDEA; // 0x5C8
	public float Speed; // 0x5D8
	private float KDIKCPAIFOF; // 0x5DC
	private Queue<float> HOFFMNDPEEN; // 0x5E0
	public float ACount; // 0x5E8
	private bool FPGLLDABNJI; // 0x5EC
	private bool BHHDDBNOIKE; // 0x5ED
	private bool NPMNKCCKMLC; // 0x5EE
	private bool HPGLEGOCNIH; // 0x5EF
	private bool DLKOKBOPCOM; // 0x5F0
	private bool FKJKGNGKKGE; // 0x5F1
	private float IHDDDCIIGCG; // 0x5F4
	protected AvatarEffect PNAFDDEIFFC; // 0x5F8
	protected GameObject NPJHEECONON; // 0x600
	protected PropAnimComponent OENEAGDFKCK; // 0x608
	protected GameObject DACEJLFFPAL; // 0x610
	protected ResourceID HILBGGLPDFP; // 0x618
	protected BattleFlagConfigData ALGOBJJOGAM; // 0x620
	protected IEnumerator AJNMABKFKEI; // 0x628
	protected IEnumerator POPJPAAMJAE; // 0x630
	protected IEnumerator PHBELMIGNGM; // 0x638
	private uint MMGGCKBCILE; // 0x640
	private bool EMFFLGHPCKI; // 0x644
	[CompilerGenerated]
	private bool <AFEADLODBHM>k__BackingField; // 0x645
	private uint LCKMKIJFHKI; // 0x648
	private uint OPECBAMHJFA; // 0x64C
	private int MKOBEADHBHO; // 0x650
	private uint IINCBPHHNJD; // 0x654
	private uint KCCMEOMGLLC; // 0x658
	private uint MLPBEBFFLPP; // 0x65C
	public bool lockTransformMusicWhenUpdate; // 0x660
	private uint DOCLBBDAKID; // 0x664
	[CompilerGenerated]
	private EDuoEmoteStage <MAJJAOPMAJD>k__BackingField; // 0x668
	private uint CEMFKIPCBCJ; // 0x66C
	private ResourceID ONNGPACDGMC; // 0x670
	[CompilerGenerated]
	private uint <PLKGFLMKMJN>k__BackingField; // 0x674
	public LLKBKJNHFAO ActiveUISightingWeapon; // 0x678
	protected NMOIKEFPIIJ PKCDNEFNKDF; // 0x680
	public bool NextFireActionFromAuxButton; // 0x688
	[CompilerGenerated]
	private Quaternion <FABFBCAOJLP>k__BackingField; // 0x68C
	private FDAJGPHKDCE ADLBOJDIGBC; // 0x6A0
	private static Player EGGFMHCAJKD; // 0x120
	[CompilerGenerated]
	private Quaternion <OKOONBOMFOO>k__BackingField; // 0x6A8
	public PAANDJMBFPK m_AimAssist; // 0x6B8
	public AKIBFIEGKAB m_AimAssistForIceWall; // 0x6C0
	[CompilerGenerated]
	private bool <OOMHCFJHOOJ>k__BackingField; // 0x6C8
	private float IFHNPFEPGEE; // 0x6CC
	private bool PFAJCJCHMDM; // 0x6D0
	private bool GIFJOCJIGCH; // 0x6D1
	private bool KBPAHDBHLMI; // 0x6D2
	private HashSet<int> MJKODBGPJLM; // 0x6D8
	private EAimAssist AEMKEONCNGA; // 0x6E0
	private LLKDKHNLKLC KANGNIAELKN; // 0x6E8
	private GBLBPEIBBFE BOMLIANPOME; // 0x6F0
	protected LCHKFEMNNCB EFKNNILBNKC; // 0x6F8
	protected MGCLLPBFNCA LININGMHEPA; // 0x700
	protected PNENKICOHND FHKBNICOEJK; // 0x708
	protected FollowCamera NPIGAIENJIN; // 0x710
	protected ITransformNode JPACKCKBADE; // 0x718
	protected ITransformNode HMLALBOMDAL; // 0x720
	protected ITransformNode INEPNBALPHG; // 0x728
	protected ITransformNode KNJOKBDGPMN; // 0x730
	protected ITransformNode KADGPAFBOAC; // 0x738
	protected ITransformNode EECJAPHIMMI; // 0x740
	protected ITransformNode AAPGFKBKNCI; // 0x748
	protected ITransformNode DPLNKFDAHPP; // 0x750
	protected ITransformNode APHIAECBMMD; // 0x758
	protected ITransformNode EEFKPLNIDLN; // 0x760
	protected ITransformNode OFOPKIODGPG; // 0x768
	protected ITransformNode EFHCJPCCEHA; // 0x770
	protected ITransformNode MKDLGMJMGGK; // 0x778
	protected Transform DHAEKPLOBKB; // 0x780
	protected ITransformNode MICENIOIEPG; // 0x788
	protected ITransformNode DIDMKIFFHKD; // 0x790
	protected ITransformNode FOGNMODFNDO; // 0x798
	protected ITransformNode CFHOCGBOEEH; // 0x7A0
	protected ITransformNode JJHDJGHFMEL; // 0x7A8
	protected ITransformNode AFPCCHJCJHB; // 0x7B0
	protected Collider ECGMGLKPHAG; // 0x7B8
	protected AACOHFNEAJJ OBLDMCJDNGE; // 0x7C0
	protected DKCPHCFCDBN JMBGFLMICKJ; // 0x7C8
	protected FKGMCMAFMLK KOOIKFIFLGN; // 0x7D0
	private bool GDBCOEALFDK; // 0x7D8
	protected NewPlayerAnimationSystemComponent FCJAEEBIPPK; // 0x7E0
	protected PlayerAttributes PPDMHPONIEF; // 0x7E8
	protected AvatarManager BOMCDKLAAPD; // 0x7F0
	protected AvatarDynamicEffectManager BLCMPJFLAKM; // 0x7F8
	protected AvatarPropManager NHHBBEIFIAH; // 0x800
	protected PropertyData GEEOOOEHGML; // 0x808
	protected BigHeadComponent HCJLFIBKMMA; // 0x810
	private PlayerAdminAbuseShapeComponent FHCOFHINIBJ; // 0x818
	protected BigHeadDataConfig APHJCBHPCDM; // 0x820
	protected float GMKODECJDEA; // 0x828
	protected bool FCDDEBBIFNI; // 0x82C
	protected GameObject KOFGDAEEHNA; // 0x830
	private IceWallMakerData PMOKGFIKBOI; // 0x838
	[CompilerGenerated]
	private bool <EPJMMGIDDKH>k__BackingField; // 0x840
	[CompilerGenerated]
	private bool <BMKONGKJFGM>k__BackingField; // 0x841
	protected NavMeshAgent OGAEBPNLPKL; // 0x848
	[CompilerGenerated]
	private NetworkPet <HCEFCEFGBMK>k__BackingField; // 0x850
	private bool BMAIFAOBHFK; // 0x858
	public bool PetForceHide; // 0x859
	private bool FGLENBJBKOM; // 0x85A
	[CompilerGenerated]
	private bool <HANAKCCHJLE>k__BackingField; // 0x85B
	private bool CBKCAEIGBMM; // 0x85C
	[CompilerGenerated]
	private bool <COCIBDLPOCC>k__BackingField; // 0x85D
	[CompilerGenerated]
	private uint <HHBBPIJHPFN>k__BackingField; // 0x860
	private float EEGABLDJDMC; // 0x864
	private Vector3 AALGPNNAFDB; // 0x868
	private float OABNMKMNCDH; // 0x874
	public const float RECOVER_FROM_HIT_FLY_INTERVAL = 0.5;
	public POBDEPMEKID HitFlyInfo; // 0x878
	private bool CPMCGNCKIGN; // 0x880
	private bool JKCLMOANMGN; // 0x881
	private float BPEHINGCHLP; // 0x884
	private float EGMDNABDNOM; // 0x888
	protected bool NBIALNHJLEI; // 0x88C
	protected const int LGCBMPKGMNM = 3;
	public uint CallSetAimRotationCount; // 0x890
	public string TeamColorStr; // 0x898
	protected BFLJELIKOKO BDINPCKJMML; // 0x8A0
	protected TBTAction MMKOFHJNDBO; // 0x8A8
	protected NAEPGDMBJPC LNOLMFBBDED; // 0x8B0
	protected TBTAction LMCCIOHINIL; // 0x8B8
	protected TBTAction BMEGKLKPMEO; // 0x8C0
	[CompilerGenerated]
	private bool <DDBPMDMHGBL>k__BackingField; // 0x8C8
	private Player.CEIIKFIIFHB CBOPILCNJMN; // 0x8CC
	private bool MHIICKGONBP; // 0x8D0
	private Player.BJIMBEGFOKP FAEEDECOOHP; // 0x8D4
	private int OPAKMAOBODB; // 0x8D8
	private List<int> FHKCCNHGFJG; // 0x8E0
	private PBJFPNMNEIK AMOGBPBIKFJ; // 0x8E8
	private EntityInfo AFPIMELEADF; // 0x8F0
	private Player.JILFIOFILDJ JAHJOCFDKNP; // 0x908
	private EntityInfo PCGFPGJGILJ; // 0x910
	protected List<Player.JILFIOFILDJ> FIHDNPIHHHH; // 0x928
	protected List<Player.JILFIOFILDJ> DBOIJDDNLLF; // 0x930
	private List<EntityInfo> CMGANJFACGK; // 0x938
	protected int LAOCPFHDJOI; // 0x940
	protected Vector3 FCELMCGOFGJ; // 0x944
	protected Vector3 IBNNDLDBEDB; // 0x950
	protected bool NMBCADHOMGD; // 0x95C
	protected bool KFKIKDCDNKJ; // 0x95D
	private List<int> PHOGPFELMHL; // 0x960
	private List<int> MNHEJIGJHOL; // 0x968
	private List<int> CEFMHIDLOEJ; // 0x970
	private Dictionary<uint, float> FOEJHAHNMAK; // 0x978
	private List<ClimbingTrigger> IBOCDIGMCMH; // 0x980
	private ClimbingTrigger CKBNMIFJMIF; // 0x988
	private bool HKFBIFPACLM; // 0x990
	private bool JECNGOJONHJ; // 0x991
	private Collider GFDKFDGLHNK; // 0x998
	public LevelDoor CurProcessLevelDoor; // 0x9A0
	protected Vector3 HBKPFHPPFGI; // 0x9A8
	protected Vehicle GBAOHOKAIGP; // 0x9B8
	public LevelTechBuildSafeZoneController m_SafeZoneCtrlIAmIn; // 0x9C0
	public LevelAstrolGate m_AstrolGateIAmIn; // 0x9C8
	protected LevelStrop MKKLFDLCPLL; // 0x9D0
	protected int JEAOMENPIIO; // 0x9D8
	protected bool DIIKOCBLPML; // 0x9DC
	protected float EGEHEFFKKEC; // 0x9E0
	public bool IsStropDash; // 0x9E4
	protected FerrisWheelSeatGroup GFHMDFOLDPN; // 0x9E8
	protected float LODEBDNKOAA; // 0x9F0
	protected float KNKGMAKOGCH; // 0x9F4
	protected bool PMKBGCKKGNI; // 0x9F8
	protected Vector3 CPFGJPKBDON; // 0x9FC
	protected Vector3 JPPFIONNHDP; // 0xA08
	protected Vector3 ADOANNLEIKM; // 0xA14
	protected Vector3 OGEDBPFOBNK; // 0xA20
	protected LevelChair DMPEAIJANHO; // 0xA30
	protected LevelSeesaw DHNAKJODIPP; // 0xA38
	protected int KBLIGFGGMNO; // 0xA40
	protected LevelCatapult DNMGOPNELPH; // 0xA48
	protected LevelCannon EMFMFCAENIM; // 0xA50
	protected Quaternion INECGPFCENJ; // 0xA58
	protected Quaternion AALNKOEKEPP; // 0xA68
	protected LevelFerrisWheel LJKKMFANJJI; // 0xA78
	protected ITransformNode LJIGGAOOHDF; // 0xA80
	protected ITransformNode CNLGKDEADPG; // 0xA88
	protected ITransformNode CMHCMICFMKN; // 0xA90
	protected ITransformNode AEBHJNEMBIC; // 0xA98
	protected ITransformNode DNHGJONNPIJ; // 0xAA0
	protected ITransformNode PNJPOBFEBGP; // 0xAA8
	protected ITransformNode AFGDBLGPDBF; // 0xAB0
	private float FJCBDMIGABC; // 0xAB8
	private float PLEHFCNNCFK; // 0xABC
	private AudioResource JJPAHIMFEIC; // 0xAC0
	protected Vector3 OGLHIICHMJK; // 0xAC8
	protected LevelGrapplingHook GICCAKDEIEA; // 0xAD8
	private PlayerLagHint HJLDNLHCBMA; // 0xAE0
	protected LevelSwingSpider JEJFAAHEOFN; // 0xAE8
	internal LevelSwing PIOOMNJAMON; // 0xAF0
	protected bool DKLHCMHGKGK; // 0xAF8
	protected uint GODCELICIGC; // 0xAFC
	protected float BBEJFBHCAHB; // 0xB00
	[CompilerGenerated]
	private bool <EIGKDDEGIPE>k__BackingField; // 0xB04
	[CompilerGenerated]
	private bool <CMJPCLLAKAO>k__BackingField; // 0xB05
	[CompilerGenerated]
	private bool <JAAAPOHGGBN>k__BackingField; // 0xB06
	private uint EHJJCDCHJLB; // 0xB08
	[CompilerGenerated]
	private bool <CGEBFPPJPCL>k__BackingField; // 0xB0C
	[CompilerGenerated]
	private bool <ECAMBJMIMKL>k__BackingField; // 0xB0D
	protected bool OICJMMIBCMF; // 0xB0E
	protected Vector3 ECBKEHBLFHB; // 0xB10
	protected Vector3 LNDBFAAEEJG; // 0xB1C
	protected bool KNBAMKDBNJD; // 0xB28
	protected bool FGHFFCADEAC; // 0xB29
	protected Vector3 MOPLCIOIIJE; // 0xB2C
	public int BlockUserControlExceptCancel; // 0xB38
	[CompilerGenerated]
	private bool <AGNJCHAPKFC>k__BackingField; // 0xB3C
	[CompilerGenerated]
	private bool <JBDAGEBFMNB>k__BackingField; // 0xB3D
	[CompilerGenerated]
	private bool <IBFEODGFAHB>k__BackingField; // 0xB3E
	[CompilerGenerated]
	private bool <HLBCMFFIKAM>k__BackingField; // 0xB3F
	[CompilerGenerated]
	private bool <AGNCOJEGGAD>k__BackingField; // 0xB40
	private bool HPMMEPKFMFB; // 0xB41
	private bool DDPHNBBPBHO; // 0xB42
	private bool MOLNOEPJPLB; // 0xB43
	private bool CIENCMNMIKF; // 0xB44
	public int GetOffVehicleFrameCount; // 0xB48
	public Nullable<Vector3> ServerGetOffPosition; // 0xB4C
	public int TeleportFrameCount; // 0xB5C
	[CompilerGenerated]
	private bool <IOFJNBCDHOD>k__BackingField; // 0xB60
	private bool NGDBPPDAOAG; // 0xB61
	protected const uint ICIGJJINKJD = 1;
	protected const uint LECJEKIOBJO = 2;
	protected const uint GOMLLLFOEPN = 4;
	protected const uint KPDCLGACLIE = 8;
	protected const uint CJPODEGDPDN = 16;
	protected const uint HKDBMEFFKNM = 32;
	protected const uint ADOCGLGADJB = 64;
	protected const uint PIILJFOICMA = 128;
	protected const uint MPBMEILEOEC = 256;
	protected const uint BGMGANKEBLD = 512;
	protected const uint PLBELIJNJJC = 1024;
	protected const uint DHJFFJGAAJF = 2048;
	protected const uint MONKKNOCICC = 4096;
	protected const uint FDEFEEPGIAJ = 8192;
	protected const uint DJNJDPKOLLN = 16384;
	protected const uint HMOAEJFJOJO = 32768;
	protected const uint ICGFNJJMDEH = 65536;
	protected const uint LDOCHKJKDFO = 131072;
	protected BitArrayBoolean BCPEOONICPE; // 0xB68
	public const uint ISVISIBLE_CAMERA = 1;
	public const uint ISVISIBLE_VEHICLE = 2;
	public const uint ISVISIBLE_STREAMER = 4;
	public const uint ISVISIBLE_ONBOARD = 8;
	public const uint ISVISIBLE_SKILL = 16;
	public const uint ISVISIBLE_ALIVE = 32;
	public const uint ISVISIBLE_INCUTSCENE = 64;
	public const uint ISVISIBLE_PRI = 128;
	public const uint ISVISIBLE_Transform = 256;
	public const uint ISVISIBLE_ZoneChange = 512;
	public const uint ISVISIBLE_Animation = 1024;
	public const uint ISVISIBLE_WereWolfDead = 2048;
	public const uint ISVISIBLE_SceneEdit = 4096;
	public const uint ISVISIBLE_PHOTOGRAPH = 8192;
	public const uint ISVISIBLE_UGCVISIBILITY = 16384;
	public const uint ISVISIBLE_WAITING_CABIN = 32768;
	public const uint ISVISIBLE_LASTKILL = 65536;
	public const uint ISVISIBLE_LEAVING = 131072;
	public const uint ISVISIBLE_FPP_Mode = 262144;
	public const uint ISVISIBLE_Fligh_Async_Load = 524288;
	public const uint ISVISIBLE_DynamicPVS = 1048576;
	public const uint ISVISIBLE_CAMERA_MODE = 2097152;
	public const uint ISVISIBLE_HIPPOCRISIS_RETREAT = 4194304;
	public const uint ISVISIBLE_FLIGHTHIDEMODEL = 8388608;
	public const uint ISVISIBLE_STEALTH_BLIND = 16777216;
	public const uint ISVISIBLE_CAMERA_MODE_FREEZE_TEMPLATE = 33554432;
	public const uint ISVISIBLE_FLIGHT_OPENING_ANIM = 67108864;
	public const uint ISVISIBLE_LOBBYSOCIAL = 134217728;
	public const uint ISVISIBLE_NINTH = 268435456;
	public const uint ISVISIBLE_ABSORB = 268435456;
	public const uint ISVISIBLE_GM = 268435456;
	[CompilerGenerated]
	private bool <KBOHKEMHGEO>k__BackingField; // 0xB70
	private uint JKGFLMBDIME; // 0xB74
	protected BitArrayBoolean PIFFEEMFDCA; // 0xB78
	protected bool KDNMDFNHLGF; // 0xB80
	protected Transform DNOMEDPKBOC; // 0xB88
	protected List<GJGHHDOCGBM> MCGAEKFCNAG; // 0xB90
	public bool IsSkillActive; // 0xB98
	private bool MKOFEMGPCFJ; // 0xB99
	private bool FANDFOAJIJA; // 0xB9A
	private Texture2D MBKOLEOENDA; // 0xBA0
	private float JDNPCHDOFMI; // 0xBA8
	private float IGBBNEMCHBF; // 0xBAC
	private float LGGJFNHKFLI; // 0xBB0
	private const float OKAHLADFFPC = 0.02;
	private const float OACEPEMKEIP = 0.5;
	private JNHPMNJDKEN NKMDDEENOEG; // 0xBB8
	private GIEBCJDKJJF PEIMHNPPOCD; // 0xBC0
	private JNHPMNJDKEN GFNAKGHOBJL; // 0xBC8
	protected CapsuleHuman BFOPFGBNIKN; // 0xBD0
	private CapsuleCollider BNEBOGAOHLN; // 0xBD8
	private readonly float DNIAKDMNGDP; // 0xBE0
	private readonly Vector3 PIHGNNCNBNG; // 0xBE4
	private bool KHLADPOLFOG; // 0xBF0
	private GameObject NBMMEHEAIDD; // 0xBF8
	private List<CapsuleCollider> BMEAMHAFOJP; // 0xC00
	private AudioResource DILMBOIANHB; // 0xC08
	protected bool KMBCKOJMOIF; // 0xC10
	protected bool FHIBNNEOPEB; // 0xC11
	protected bool MFGLMICKAMC; // 0xC12
	protected bool JFLDLPDDEDG; // 0xC13
	protected int LBBGEGFLEGJ; // 0xC14
	private LevelTriggerFountain.CLJHLNMECGB DFLMIOIDGDM; // 0xC18
	private List<LevelTriggerHumanTire> JDDINFGPEKN; // 0xC20
	private INLOKDLLJIC.FIHOJDDHNIG BJMLAPPLELF; // 0xC28
	private LevelLockBountyVehicle OCBGBAPONOJ; // 0xC30
	private LevelTeamGatherPoint IEHONKDNJEL; // 0xC38
	private LevelBountyBox JDHPDCNIMOD; // 0xC40
	private LevelWeRunBox MDEIFHBDPBE; // 0xC48
	private LMKOFLDAPDC OCEMKOCOABN; // 0xC50
	private Player.COGAFBDFOMJ AGJELKCBHGH; // 0xC58
	[CompilerGenerated]
	private uint <GBBNOLHHMJN>k__BackingField; // 0xC5C
	[CompilerGenerated]
	private BadgeInfoInGame <FIFJADBIAOK>k__BackingField; // 0xC60
	[CompilerGenerated]
	private JIGDCKPCMFL <FMLEEGBIIHB>k__BackingField; // 0xC68
	[CompilerGenerated]
	private JIGDCKPCMFL <EHABHEMPEGB>k__BackingField; // 0xC70
	[CompilerGenerated]
	private MBPKCJJNBOL <BLGDJCPOKLB>k__BackingField; // 0xC78
	[CompilerGenerated]
	private GFKLEBHDMNP <PMPLNEFBOAH>k__BackingField; // 0xC80
	private float BPEIJFEFCPE; // 0xC88
	private float FKAEOLNGECJ; // 0xC8C
	private float MFMPAHDJJPH; // 0xC90
	private float FHOFAFPFDBC; // 0xC94
	public float LevelInstrumentUseCDEndTime; // 0xC98
	public float LevelWishingTreeUseCDEndTime; // 0xC9C
	public float WaitingCupUseCDEndTime; // 0xCA0
	private bool MEGOICPDNFL; // 0xCA4
	private float NMBGBDDBIJM; // 0xCA8
	private bool KOHFBNFBOOM; // 0xCAC
	public static byte[] _expBytes; // 0x128
	public bool recyling; // 0xCAD
	private static PropertyInfo PMALPKKMKGE; // 0x130
	private Avatar LJPIAJDJCPC; // 0xCB0
	private uint KEHDJIGLCPD; // 0xCB8
	[CompilerGenerated]
	private bool <KIOMJDIJKKK>k__BackingField; // 0xCBC
	[CompilerGenerated]
	private byte <FFODLEDNADP>k__BackingField; // 0xCBD
	private bool ADMBBOKBLJI; // 0xCBE
	protected bool PGCGIFJLPDI; // 0xCBF
	protected float CNENLEKBJOK; // 0xCC0
	private uint JGPHMDDAPCE; // 0xCC4
	private uint DCBKAHHDBDN; // 0xCC8
	private bool FLODDNIHBHI; // 0xCCC
	private bool EBODIOKICMN; // 0xCCD
	protected LEIDHOPHNBO ABGLLHBLPBG; // 0xCD0
	private uint CFCJDPGAKAL; // 0xCD8
	protected ResourceID BLMAHLOHMHG; // 0xCDC
	protected ResourceID CCGIHFDABNG; // 0xCE0
	protected ResourceID PGFINDAOBBI; // 0xCE4
	public ResourceID m_FlightLandAnimEffctResID; // 0xCE8
	public float LandAnimClipTime; // 0xCEC
	public Player.FMMPPDGAMIJ PrevFallingState; // 0xCF0
	protected SkyboardData ECOEOHOCECM; // 0xCF8
	protected FlightData AEBCBEFKHEB; // 0xD00
	protected FlightData CLFGBIEFEOG; // 0xD08
	protected PlayerAudioComponent PNPGKLHDFBE; // 0xD10
	protected PreviewTeamFlightView MGDOGEDFIAE; // 0xD18
	protected GameObject NCFGBHMPIOF; // 0xD20
	protected Flight JOMKKGNICHN; // 0xD28
	protected GameObject MCDMAOOCBKN; // 0xD30
	private uint OEOHGAKBEAN; // 0xD38
	private PlayableDirector KMGHNJJIHPM; // 0xD40
	private PreviewTeamFlightView IKKKCKGFPOE; // 0xD48
	private FlightData MMCLODIKJHH; // 0xD50
	private bool BOMFKJMBBJN; // 0xD58
	private bool NLNACMKOHLC; // 0xD59
	protected GameObject IJGPHJILNIE; // 0xD60
	protected Parachute OOAKPEMAAGL; // 0xD68
	private uint MHPPAKJHKHF; // 0xD70
	protected bool GFGNKDGFEKB; // 0xD74
	private uint DLEFFHNDFGD; // 0xD78
	private uint MKAGOGDCOBM; // 0xD7C
	private ResourceID JNLAHAKBAFK; // 0xD80
	private bool FIBLNAGJLMI; // 0xD84
	private uint MOJAOAKHJJP; // 0xD88
	protected uint KHEGDNPEDDC; // 0xD8C
	protected GameObject CIIKLDDMBPB; // 0xD90
	protected GameObject OGNNNELEDFP; // 0xD98
	protected ResourceID CJAMMBAFPOA; // 0xDA0
	protected uint BFNCLJHMAJM; // 0xDA4
	protected GameObject LPALKEAKLCJ; // 0xDA8
	protected ResourceID JOMDFPOCKHJ; // 0xDB0
	protected uint OAENCPJMHLL; // 0xDB4
	protected GameObject NLNLPCFJGPI; // 0xDB8
	protected GameObject ECIGABGCMDG; // 0xDC0
	protected uint FNGAGMAONME; // 0xDC8
	protected StropRing IDLDCKOAKMC; // 0xDD0
	protected uint DLDCBPLIFDI; // 0xDD8
	protected uint MAAIPLCNGKG; // 0xDDC
	protected uint EGBDCFEFHDO; // 0xDE0
	protected uint BEPPMPPBCLF; // 0xDE4
	public GameObject m_CamouflageUniformGO; // 0xDE8
	protected GameObject HEHMHMOEOJG; // 0xDF0
	protected GameObject NGLNBEAEMIE; // 0xDF8
	protected GameObject JACNFJHJBAE; // 0xE00
	protected LevelHayrickOrigin HLDDHFJEGIJ; // 0xE08
	protected LevelHayrickEnd FNJLEJJPJFD; // 0xE10
	private GameObject PCPEACMPLAK; // 0xE18
	protected GameObject DILMIMEGGBM; // 0xE20
	protected ResourceID FOBOGOPGGJP; // 0xE28
	protected GameObject PBFKCEKHBBO; // 0xE30
	protected ResourceID BCDNEAFOMAC; // 0xE38
	protected ResourceID IBKIFBKDLNB; // 0xE3C
	private Dictionary<int, ResourceID> EKCGKCJJGAL; // 0xE40
	[CompilerGenerated]
	private Player.PBCEEDHGGOF <BCNBPKFNCFJ>k__BackingField; // 0xE48
	private GameObject OCLCGOPNHBI; // 0xE50
	private bool LEFCGFBJIEO; // 0xE58
	private bool KENCPCOLFLJ; // 0xE59
	private bool KEIHEMNHJPP; // 0xE5A
	private bool CEOEEBPDCND; // 0xE5B
	private Player.JILFIOFILDJ CGPJEGBEHEI; // 0xE60
	private ResourceID KPGFJEDJCDM; // 0xE68
	private uint GPGEPFHDEJN; // 0xE6C
	private float BOCCCOBHPPB; // 0xE70
	private float IDKOIJGEFIN; // 0xE74
	private LevelHighPointPushTrigger.HLEALEPJHGD ILKKDLEENMN; // 0xE78
	private Vector3 MGIKMMPFGOH; // 0xE7C
	private float NMNFKPOOHIA; // 0xE88
	public bool isInTrainingShootAreaTrigger; // 0xE8C
	private LCNFDJLBFAD LLNNBANEABC; // 0xE90
	private GELGJDDLGMN ACJJNJIEMOK; // 0xE94
	private EntityInfo OOPPPIMPAIP; // 0xE98
	public float LastSmartFireTime; // 0xEB0
	public bool IsLastSmartFire; // 0xEB4
	public uint SmartIceWallSwapUid; // 0xEB8
	public bool m_EnableParachutingOnPlatform; // 0xEBC
	private bool BGNPPKBKMNG; // 0xEBD
	private uint EDFKFJDMDDI; // 0xEC0
	private bool BJMOKJLKDKH; // 0xEC4
	private Quaternion HGBOGALMDDA; // 0xEC8
	private float PLFAOOEAMCM; // 0xED8
	private const float DKKLBPLIMII = 35;
	private const float MPHJIJGJMPH = 135;
	private float FLBDEHHHGPB; // 0xEDC
	protected HMGPJFPFGNN KMGGOJHDEFE; // 0xEE0
	protected bool FNIMGLEPFPK; // 0xEF8
	public float m_ControlDirectionResetTime; // 0xEFC
	public float m_AuxAimResetTime; // 0xF00
	public float m_MinAngleX; // 0xF04
	public float m_MaxAngleX; // 0xF08
	private float JOHAIPMPJPA; // 0xF0C
	[CompilerGenerated]
	private bool <COLIDCOHEJB>k__BackingField; // 0xF10
	private float DIAAHLHEFCM; // 0xF14
	private JNHPMNJDKEN AHIECPJOJOL; // 0xF18
	private JNHPMNJDKEN BDIDJEBPDHD; // 0xF20
	public bool LastAimingInfoFromWeaponAdjusted; // 0xF28
	private bool GJBBOBBABLN; // 0xF29
	private bool OMCJJKEFDPC; // 0xF2A
	[CompilerGenerated]
	private FDAJGPHKDCE <CIAJAPHKPFN>k__BackingField; // 0xF30
	private Player.EFCIAAAGKIN HCBACBJLPDL; // 0xF38
	private Func<Collider, bool> LDBNIICNFPE; // 0xF40
	private uint OODDKHBPEEO; // 0xF48
	private static readonly Stack<Player.LJHFPAPOOIN> OEFFPBKCIKI; // 0x138
	public float LastPlayBulletTrackEffectTime; // 0xF4C
	private ResourceID BBGKIMFLLFO; // 0xF50
	private uint LMACHAKFNDI; // 0xF54
	private uint FBHFGKKJDKO; // 0xF58
	private GameObject CBGLOOEANEE; // 0xF60
	private uint KAJGLLLDMDI; // 0xF68
	private GameObject BHHOEBLHINK; // 0xF70
	private GameObject BBMLFJFHOHE; // 0xF78
	private GameObject PAIBCLNGEIH; // 0xF80
	private GameObject OKHCJACKKED; // 0xF88
	private GameObject LCIIGFEAFBL; // 0xF90
	private GameObject LKILFOKLIAE; // 0xF98
	private GameObject HPHNCNFBFMM; // 0xFA0
	private bool FIKCLJKGJHE; // 0xFA8
	private ResourceID OCIEEKIDAPA; // 0xFAC
	private uint EGFPEGCFKDH; // 0xFB0
	private uint MLCEFGECKKC; // 0xFB4
	private ResourceID LPFFAFGLNFN; // 0xFB8
	private uint EKCPODGOBII; // 0xFBC
	private uint ECEELBPFDCE; // 0xFC0
	private bool ILNMAJJLFFL; // 0xFC4
	private const float MEICPGEMBEF = 1;
	private uint AOBBFOJBOCP; // 0xFC8
	private int JEGDGKLODGM; // 0xFCC
	private ResourceID KACFBKENHNI; // 0xFD0
	private uint HBPLAILBNKP; // 0xFD4
	private uint PJGPCIGGHCL; // 0xFD8
	public bool Is3PStopFire_WaitingChangeClipAnim; // 0xFDC
	private List<NGCAMEHGOBO> GAIHIAGPLHL; // 0xFE0
	private RuntimeAnimatorController PFLKCIMPGIK; // 0xFE8
	private float DGBEEJAFMNJ; // 0xFF0
	private bool FLFEJCPALLD; // 0xFF4
	private uint KGFNAIMBMEJ; // 0xFF8
	private float NCADLPILHDM; // 0xFFC
	private float CMNBNEMMCHN; // 0x1000
	private float DBEMHBFODPJ; // 0x1004
	private int GJMBAIHPNBD; // 0x1008
	private float PFFBELGMFDP; // 0x100C
	private float PLLAINODEBB; // 0x1010
	private float CCLHKCDHAJN; // 0x1014
	private float LDCKACNFIPP; // 0x1018
	private float BAHGGNPFAEK; // 0x101C
	private bool JHEBMCIAKDB; // 0x1020
	private bool NBEBGHCFOIO; // 0x1021
	private bool NOILGJMCPGG; // 0x1022
	private bool COOPHDBKIHM; // 0x1023
	private float MLDHHDCCNED; // 0x1024
	private float IEAPIGFOHIL; // 0x1028
	private bool BNJEEANGFLD; // 0x102C
	public const float IPHONE_DPI = 326;
	public const float MAX_ROTATION_DELTA = 300;
	public const float ROTATION_EXPONENT = 5;
	public bool EnableUserControl; // 0x102D
	public float m_LastPlayFallingLandTime; // 0x1030
	private float NKEGKHHMKCG; // 0x1034
	protected LevelItemPlant CBICCOIEBIF; // 0x1038
	public float NBEatNoodleStartTime; // 0x1040
	public float SeafoodEatCookieStartTime; // 0x1044
	public float EatInfiniteCakeStartTime; // 0x1048
	public float ActionWinterLandDeerStartTime; // 0x104C
	private bool NKMANKMCLDD; // 0x1050
	private float CMCAAKKIEGH; // 0x1054
	private uint GOFCGAMDPIH; // 0x1058
	private LinkedList<Vector2> CEPMEMBKLIE; // 0x1060
	private Collider[] PCCCIKLIFJH; // 0x1068
	private const float CDADGIHGHNC = 0.05;
	[CompilerGenerated]
	private bool <CKPNIFMCJHN>k__BackingField; // 0x1070
	private Quaternion NBLFIADFMED; // 0x1074
	private bool FLBHNGNJJOM; // 0x1084
	protected GameObject OPPKPHLDDDJ; // 0x1088
	protected ResourceID GMNFGINPHDC; // 0x1090
	private List<Vector3> OLBLHDEDGKI; // 0x1098
	[CompilerGenerated]
	private bool <EADMMKOBCAD>k__BackingField; // 0x10A0
	[CompilerGenerated]
	private bool <IAPDKFEHICI>k__BackingField; // 0x10A1
	[CompilerGenerated]
	private float <LDGLFKHFAMH>k__BackingField; // 0x10A4
	[CompilerGenerated]
	private float <FPHJFNAHPOB>k__BackingField; // 0x10A8
	private ResourceID INFLMAHFLLC; // 0x10AC
	private uint OCLIPBCHBAC; // 0x10B0
	private uint LAGPGNMAJKM; // 0x10B4
	private ResourceID IMLDLJLAPCM; // 0x10B8
	private uint LIFOEIAKENG; // 0x10BC
	private bool BPGNJPCCBNP; // 0x10C0
	private bool GKEELKENCMM; // 0x10C1
	private GameObject HMEPPMIPEFP; // 0x10C8
	private uint HEJOEALHMCM; // 0x10D0
	private ResourceID PEJHFOCCIFD; // 0x10D4
	private DanceGroupHitbox PEKMILBONFD; // 0x10D8
	private CheckBoxCrossHairTrigger KBGMNOGNAGO; // 0x10E0
	protected List<GameObject> NNOJICJOFKL; // 0x10E8
	private int HLDOGCGPPKK; // 0x10F0
	[CompilerGenerated]
	private bool <ICJFJNABCMH>k__BackingField; // 0x10F4
	private int JMPLHHBBJFO; // 0x10F8
	protected bool BFBDOHAJKEI; // 0x10FC
	private ResourceID HBNEECIPBIM; // 0x1100
	private bool FOACKBFIPCI; // 0x1104
	private float KOFJPJKHMHC; // 0x1108
	private uint PHDMKHGGPMH; // 0x110C
	private ResourceID BDPFOBGHKIB; // 0x1110
	private uint BEABBHFOFPF; // 0x1114
	private uint LAHIOPELLGJ; // 0x1118
	private Quaternion JNPIHNMLNOO; // 0x111C
	protected Player.OKGEDBJPAKE PGGPNNJACKM; // 0x1130
	private bool OJFLEILPGIJ; // 0x1138
	private float GIGADNJBHGJ; // 0x113C
	private Vector2 NNDGGNLDHCD; // 0x1140
	private bool IIGHGOFPKNN; // 0x1148
	private float GKBPJFBJHHO; // 0x114C
	private Vector2 BLCDNDDCOCK; // 0x1150
	private bool GMBOBINCHIB; // 0x1158
	private PCAirTrailView NOIGBOJJIED; // 0x1160
	private LevelEmote NDMOHCDLOKB; // 0x1168
	private ResourceID AMBBNHHIECI; // 0x1170
	private GameObject JKLEOMJJDPP; // 0x1178
	private LazyDictionary<uint, Vector3> EMPMBKNHPMI; // 0x1180
	private Vector3 PGAFCIAIJKJ; // 0x1188
	private Dictionary<GameObject, Transform> MLOKAMNJNEK; // 0x1198
	private const uint EHPCEKJIEGM = 2;
	private uint KCIPPPELAFB; // 0x11A0
	private GameObject OHNFFPDKADH; // 0x11A8
	private uint GJBLOGHFIJC; // 0x11B0
	private uint HAMLDJELEDG; // 0x11B4
	private uint CHOBMCFMJCF; // 0x11B8
	private readonly List<Player.IONIBEJBKKI> KKPPKDJDCGJ; // 0x11C0
	private float BHPIGNAOKNE; // 0x11C8
	private uint AGOKDHIJPEA; // 0x11CC
	protected BitArrayBoolean EGILDDMCLFE; // 0x11D0
	protected AvatarTrace ALOINPMIOJM; // 0x11D8
	[CompilerGenerated]
	private bool <GHBBENNOFOP>k__BackingField; // 0x11E0
	public const uint ISOUTLINEVISIBLE_LOCALPLAYER_ALIVE = 1;
	public const uint ISOUTLINEVISIBLE_SKILL_TRANSFORM = 2;
	public const uint ISOUTLINEVISIBLE_SKILL_AuroraBoy3P = 4;
	public const uint ISOUTLINEVISIBLE_3P_ALIVE = 8;
	public const uint ISOUTLINEVISIBLE_STEALTH = 16;
	private string INBCKKKALDJ; // 0x11E8
	private PLHPGKLDALK KKPKFKFPLIP; // 0x11F0
	private Nullable<int> HDHNLIBPODA; // 0x11F8
	private float MMABDDFBJBI; // 0x1200
	private float MPINOJBEOJG; // 0x1204
	private bool HPLHHOEGOLO; // 0x1208
	private List<uint> MFDKGHFOBCK; // 0x1210
	private GameObject CHEDFKEKIEL; // 0x1218
	private GameObject HAELGJJDHNP; // 0x1220
	public float LastLockFireFinishTime; // 0x1228
	public const float LockFireFinishContinueShootInterval = 0.1;
	public float LastInvincibleOverTime; // 0x122C
	private float HFANAHCCPFG; // 0x1230
	private float NPCDGLNENBJ; // 0x1234
	private float ECMEKAHOKJA; // 0x1238
	private float DINFPILFEPH; // 0x123C
	private float OAHDGMLLNJN; // 0x1240
	private bool EBEHEKHMIFI; // 0x1244
	private List<float> IIAHBADNOCF; // 0x1248
	private uint PAIECFBIEFD; // 0x1250
	private uint MDJNFFLJMHA; // 0x1254
	public bool IsAtPartyGameSoloDanceBattleField; // 0x1258
	public bool IsPartyGameSoloDancePreparing; // 0x1259
	public bool IsPartyGameSoloDanceBattling; // 0x125A
	public const int UGCAnimationClipType_Fist = 0;
	public const int UGCAnimationClipType_Pistol = 1;
	public const int UGCAnimationClipType_Gun = 2;
	private Dictionary<string, AnimationClip> JENEMMIBMEG; // 0x1260
	private Dictionary<string, AnimationClip> MDCPKGHMKKA; // 0x1268
	private Dictionary<string, AnimationClip> KFHNGBKMAOK; // 0x1270
	private int CBGEJCEEJMC; // 0x1278
	private Dictionary<string, AnimationClip> BGHCNMIPIDE; // 0x1280
	public static Dictionary<byte, string> FallingActionCollectionType2Suffix; // 0x140
	private uint CDKPEPJEDPJ; // 0x1288
	private EntityVisualEffectManager IHPNKOLDPPJ; // 0x1290
	private uint HLBGNDCHGDB; // 0x1298
	private uint JMKCBHIGOKC; // 0x129C
	private HMGPJFPFGNN OBJLFMDBMCK; // 0x12A0
	private bool DCNJIDPBGNB; // 0x12B8
	private GameObject MAGEFCLELMO; // 0x12C0
	private ResourceID DMPKKLELJCB; // 0x12C8
	private AudioResource LJMJBNHEEAE; // 0x12D0
	private int BAJLBLCAFHJ; // 0x12D8
	private int BFMIDNMIFNK; // 0x12DC
	private Dictionary<int, uint> GJGGGFKAINI; // 0x12E0
	private EntityVisualEffectManager DLMIOJOPPGI; // 0x12E8
	public VisualEffectLoadMethod m_LoadMode; // 0x12F0
	private string HJECHGABIOD; // 0x12F8
	private string NKLFLIILECF; // 0x1300
	protected CLFDDBIAOKA GJEPPPPFCID; // 0x1308
	private uint DLPMDFIIPKJ; // 0x1310
	protected uint NFDMNHKEACJ; // 0x1314
	private uint LEIBFBOAPNM; // 0x1318
	private bool LGDGJABIHPD; // 0x131C
	private uint MCKHFIGKIBN; // 0x1320
	protected Dictionary<byte, uint> IAEHGNLDIFD; // 0x1328
	protected List<MHHNLEJBAJL> IALIOMJENAG; // 0x1330
	private Dictionary<byte, Dictionary<byte, byte>> CLEMBPKELHA; // 0x1338
	private Dictionary<byte, Dictionary<byte, byte>> BOGCBAFAGEF; // 0x1340
	private HashSet<string> LDLCABIMNFE; // 0x1348
	private int MDNAOLLEGGA; // 0x1350
	private int BEHOJEFKCFH; // 0x1354
	private int ACHKEFFODDL; // 0x1358
	private int GFIFJMIDBLA; // 0x135C
	private readonly List<MHHNLEJBAJL> EDKICAKNGKC; // 0x1360
	private readonly List<uint> FPJDOJACLKF; // 0x1368
	private readonly List<byte> KJAFJLFBHEJ; // 0x1370
	private ushort MGNEJEGNCLL; // 0x1378
	private uint LEJCPIPNMHJ; // 0x137C
	private byte DPHJHEHPFBE; // 0x1380
	[CompilerGenerated]
	private bool <CICHIEIEHKL>k__BackingField; // 0x1381
	[CompilerGenerated]
	private ushort <COOEEILHHDD>k__BackingField; // 0x1382
	[CompilerGenerated]
	private ushort <MJMFNKGPEFG>k__BackingField; // 0x1384
	[CompilerGenerated]
	private float <AKDFLMPDKFJ>k__BackingField; // 0x1388
	[CompilerGenerated]
	private float <JGMCAEFKLFE>k__BackingField; // 0x138C
	[CompilerGenerated]
	private bool <CCIGMIMHGND>k__BackingField; // 0x1390
	[CompilerGenerated]
	private bool <KBEMPLJHPPM>k__BackingField; // 0x1391
	[CompilerGenerated]
	private int <KMFCBPCGNFB>k__BackingField; // 0x1394
	[CompilerGenerated]
	private int <EGJBPOIPDNG>k__BackingField; // 0x1398
	[CompilerGenerated]
	private int <OMKPJFDGOGJ>k__BackingField; // 0x139C
	[CompilerGenerated]
	private int <IIKFNJDHDLF>k__BackingField; // 0x13A0
	private const int FFLAIACHDAO = 20;
	public Player.BPIPJHNGBCD ActSkillUpdateKinmaticsCall; // 0x13A8
	protected OPLHPMKNDGE OJBALIIMHIP; // 0x13B0
	[CompilerGenerated]
	private bool <OBOBDAPANKE>k__BackingField; // 0x13B8
	[CompilerGenerated]
	private bool <NKDLOMFHCJL>k__BackingField; // 0x13B9
	[CompilerGenerated]
	private bool <BPHCJHBAOAL>k__BackingField; // 0x13BA
	[CompilerGenerated]
	private bool <NLDIFMFIAGI>k__BackingField; // 0x13BB
	private VisualInstanceHolder HACDDIDCOEE; // 0x13C0
	public bool IsKnockedDownBleed; // 0x13C8
	public bool IsKnockDownBleedingFromGS; // 0x13C9
	private GameObject FHDPMECJAMO; // 0x13D0
	private ResourceID AKFJAILNPCL; // 0x13D8
	private GameObject NHNFMLPEMME; // 0x13E0
	private ResourceID LILBNJDOFJJ; // 0x13E8
	private Player.CKNKKGAGBII BLFPBPGJAIG; // 0x13EC
	private bool NPNAHBDFADF; // 0x13F0
	public GameObject m_TransformObject; // 0x13F8
	private MeshRenderer[] DBKONOJGDHG; // 0x1400
	private string KMNHIAAMBMD; // 0x1408
	private Dictionary<int, PLHPGKLDALK> DGJFFGEGJNL; // 0x1410
	private Nullable<int> CBKMEKEBMNO; // 0x1418
	private Dictionary<int, int> HMGHJGOGFHA; // 0x1420
	public NBSkillTransformAnimCtrl m_NBTransformAnimator; // 0x1428
	public GBGPFootballAnimatorController m_GBGPTransformAnimator; // 0x1430
	protected List<OOADMBAGAPO> FGBPBONPEBJ; // 0x1438
	[CompilerGenerated]
	private PPHDIINADFA <CIADPNEMHAA>k__BackingField; // 0x1440
	private readonly JNECECHPKIN HKNKPANBILC; // 0x1448
	protected bool EPEBLKOPPDE; // 0x1450
	protected GameObject BONKMKIADCN; // 0x1458
	private bool CFKANEFKIBI; // 0x1460
	public uint LevelSantinoDummyID; // 0x1464
	private ResourceID ENOJJBELLCF; // 0x1468
	private uint EMHMAFDCPNN; // 0x146C
	private uint ABPHMPCMDLP; // 0x1470
	public ResourceID PlayerSkillBlowUpIceWallExplorEffect; // 0x1474
	private Transform KPOBCPJBJJI; // 0x1478
	private CameraAnimationManager GCJLIFLGHGP; // 0x1480
	public int ReleaseActiveSkillHudToFireIndex; // 0x1488
	private LazyDictionary<int, Player.OLGANGPPNLA> EEAPLGCMBBB; // 0x1490
	private int PDEFJHODCPH; // 0x1498
	private bool AIKJEIJMAIK; // 0x149C
	private bool OJIKBEJKLDA; // 0x149D
	private bool OJPGLAOKJAJ; // 0x149E
	private bool AAENNANAIKG; // 0x149F
	private bool MJFBIJJLOAO; // 0x14A0
	private bool OLGCKPBEABN; // 0x14A1
	private bool CACJOJGIJJO; // 0x14A2
	private bool GDKHEIJLIDM; // 0x14A3
	private int NJCHHKMOOLC; // 0x14A4
	private int KNDBIHEJLCD; // 0x14A8
	private SkinnedMeshRenderer[] NGEEKNFCEBN; // 0x14B0
	private List<MeshRenderer> FJPKOIDBGPH; // 0x14B8
	private JDKPNDFPAPC HDEHCHHBAEM; // 0x14C0
	private bool EPOHKOCLAAG; // 0x14C4
	private static List<int> IHIDEMJBOCG; // 0x148
	private const float ELGIHBJGIBK = 0.75;
	[CompilerGenerated]
	private bool <HEMHGJHJODI>k__BackingField; // 0x14C5
	private Player.HNHAGOANOBB JAOBBOJBFLA; // 0x14C8
	private Player.PPLLMJIMLLE DPCJMCAMEHK; // 0x14CC
	public static float SkateBoardHalfLen; // 0x150
	private bool PBGHIDGFLHI; // 0x14D0
	private int EKCHPCCDFFG; // 0x14D4
	private bool NCMCKMELKJI; // 0x14D8
	private uint JMIHOBEDHJI; // 0x14DC
	private HashSet<ArcGenerator> BAMELOAKCME; // 0x14E0
	private Dictionary<int, HashSet<Collider>> AOFAIODLFPN; // 0x14E8
	private ArcGenerator NMCHLELNKID; // 0x14F0
	private BezierSlide JEEHNPPLPAB; // 0x14F8
	private float NBCKDAPMEMH; // 0x1500
	private ArcGenerator HPPPHGFBJCJ; // 0x1508
	private BezierSlide BHHCFPJBKMO; // 0x1510
	private float MEGONNJBABI; // 0x1518
	private NALFEDHPECH KMKFIKNEPLI; // 0x151C
	private Vector3 NACPNEFFHED; // 0x1520
	[CompilerGenerated]
	private Vector3 <JMMFEOHKAHP>k__BackingField; // 0x152C
	[CompilerGenerated]
	private Vector3 <JAOIABJNDDM>k__BackingField; // 0x1538
	private Vector3 NJHLBPIEMPO; // 0x1544
	[CompilerGenerated]
	private bool <BDHMFBLAOBI>k__BackingField; // 0x1550
	private Vector3 IJBCCOPIOLD; // 0x1554
	private float OAAAHKDNBAC; // 0x1560
	private float FBIPEDOALFI; // 0x1564
	private float IOIKPPILIOK; // 0x1568
	private Vector3 JBCGMNINLGL; // 0x156C
	private float GEMGNDNBDGL; // 0x1578
	private uint MHGHEGDDKPB; // 0x157C
	private AGDIHBBHIPH BLLJDAPHIGA; // 0x1580
	private Dictionary<ResourceID, uint> LMJKNKPCFLO; // 0x1588
	private uint CGHDBLACNEG; // 0x1590
	private GameObject HPLPDCLKFFL; // 0x1598
	protected BHCIPMLHANB HLNAMMBHOMB; // 0x15A0
	private EKNIICALKFA ADCKEIHOCIC; // 0x15A8
	private readonly AudioPlaybackParams_Unity EMAPLKEMGLM; // 0x15B0
	private uint KJONMEKNAPC; // 0x15B8
	private uint GFHDHPCLBAK; // 0x15BC
	private uint EDJPHIECLLB; // 0x15C0
	private uint FDJIGAGFNGB; // 0x15C4
	private AudioSource CFOLCPBCFJG; // 0x15C8
	protected uint NDHBCDPKOKM; // 0x15D0
	protected uint KBMMCKGHNIG; // 0x15D4
	private uint IBGMHGHIKFI; // 0x15D8
	private static bool HDNFCKMPJKE; // 0x154
	private uint LHPMHEFLECI; // 0x15DC
	private uint ACDHNGOHGEN; // 0x15E0
	private uint KJFAFBNEBNP; // 0x15E4
	private uint LECPPFNLEPM; // 0x15E8
	private JIBNIHAEEBL CIJNFBPPIEK; // 0x15EC
	private Vector3 HKMFFFAHPDE; // 0x15F0
	private List<AutoTagClassificationData> CAJGLCIGCCA; // 0x1600
	private bool OOLJCAIFAMD; // 0x1608
	private uint AFFKBOJFDCK; // 0x160C
	private Player.AvatarTransformer FPHBGKMMBFP; // 0x1610
	private bool PIBKFHDBIIC; // 0x1618
	private uint AEHJPIMKNII; // 0x161C
	private EAvatarModelIngameType EHLIGPBJNCN; // 0x1620
	[CompilerGenerated]
	private EAvatarModelIngameType <JJIDNHCJJGO>k__BackingField; // 0x1624
	[CompilerGenerated]
	private EAvatarModelIngameType <JDBDAKIBLEK>k__BackingField; // 0x1628
	[CompilerGenerated]
	private uint <LFNGPMPECKL>k__BackingField; // 0x162C
	private ResourceID PAPHHIDODBN; // 0x1630
	private AnimationRuntimeHandle EOBFLPHHCBE; // 0x1638
	private PlayerBigHeadPreHangUpdater EEPHPIGGBDK; // 0x1640
	private uint LICGICCLGCP; // 0x1648
	protected uint KPJKOMDFPOP; // 0x164C
	private uint DJOPBOJHJIP; // 0x1650
	private uint EGNOFCLEAIE; // 0x1654
	private float FOOKLDMKGCK; // 0x1658
	private float AGOPEMPDNKE; // 0x165C
	private float BGPJJFKIGBK; // 0x1660
	private List<Vector3> OPCGBOMLLHL; // 0x1668
	private float GALFHFLEDLC; // 0x1670
	private float BHIMFJPJLFJ; // 0x1674
	private Vector3 CGKMAJKEKIB; // 0x1678
	private float MHJFNLPHOMF; // 0x1684
	private uint MBEIEBBLDKK; // 0x1688
	private Action<int> MPLCFJHBDJN; // 0x1690
	private Action<int> DJGNOFFCPGE; // 0x1698
	private Coroutine NIPCNKLKDHB; // 0x16A0
	private uint AALEDDEEOBF; // 0x16A8
	private Coroutine IGLGEEOEAKH; // 0x16B0
	protected Player.JOACEPLLDFP EODMMLFFFEK; // 0x16B8
	[CompilerGenerated]
	private PVEEnergyBallManager <PIHNNNIIHBB>k__BackingField; // 0x16C0
	private Dictionary<uint, Player.JFGHMAMCHDI> LIPHBDEMEIJ; // 0x16C8
	private ObjectPool<Player.HHGFFNFHCGI> ALNFGCDMMBD; // 0x16D0
	private List<uint> JMDCBNOEBDB; // 0x16D8
	private List<uint> OBIDKKEBJEN; // 0x16E0
	private uint GJNFNBIBLMG; // 0x16E8
	private uint LLLJGILIEJA; // 0x16EC
	private LazyDictionary<uint, uint> GOGHOLDFCFA; // 0x16F0
	public SafeReference<uint> EnableShowAirdropWeaponMark; // 0x16F8
	public bool TempHideAirdropWeaponMarkOnBeHit; // 0x1700
	public float AirdropWeaponMarkMaxDistance; // 0x1704
	public SafeReference<uint> AirdropCaptureSpeedUp; // 0x1708
	public SafeReference<uint> EnableRevivePointStore; // 0x1710
	public int RevivePointStoreItemId; // 0x1718
	public SafeReference<uint> BuffDelayDestroyLoadoutScanner; // 0x1720
	public SafeReference<uint> BuffUpgradeTacticShop; // 0x1728
	private Player JCHKCNIEEKK; // 0x1730
	private Player PIIGAECLOEE; // 0x1738
	private GameObject LDNLHBBJLMM; // 0x1740
	private ShoulderRideBattleAnimSync NBBEJOHAFJG; // 0x1748
	private uint BGEFIGGJMAM; // 0x1750
	private uint BAAGKLAMOID; // 0x1754
	private const float HNJGACOPOOD = 0.1;
	private bool BAOFEAGCBCG; // 0x1758
	private Player.FPDHGNAKIKE EBHEFIGMKMM; // 0x175C
	private List<uint> CCGBFMKNLKL; // 0x1760
	private Vector3 KOACCDCGMIJ; // 0x1768
	private Vector3 GOAAGEFFBIM; // 0x1774
	private bool AFGOBCMOAED; // 0x1780
	private float MDJPHOMDNHP; // 0x1784
	private bool DLCIBPEIHNB; // 0x1788
	private const float EPFHDFCPECN = 180;
	private float DFGMPMILAMB; // 0x178C
	private float KCEHCHNDAFL; // 0x1790
	private float MDBOPPEJMMK; // 0x1794
	private float FFGMNHKDDEE; // 0x1798
	private float GJDEBMNNNPN; // 0x179C
	private float PHBHICHPEEE; // 0x17A0
	private float HBBPJDPHAGC; // 0x17A4
	private float KHDHPELGJMC; // 0x17A8
	private Vector3 DFKPMEHJILE; // 0x17AC
	private ClimbingTrigger DFECNLKBAIH; // 0x17B8
	private Vector3 OPIDDIHFFEJ; // 0x17C0
	private float JFPLDPMCAPP; // 0x17CC
	private bool DDLPCEAPGMA; // 0x17D0
	private float DHMEBGBHBDO; // 0x17D4
	private float AEKEGPLDBOG; // 0x17D8
	private List<Collider> KLJNGAFCBHA; // 0x17E0
	private Quaternion CKLGJMOMOBI; // 0x17E8
	private Quaternion AMJJLLNMGHM; // 0x17F8
	private Quaternion BMJILMJAPFP; // 0x1808
	private Quaternion BGEKPNKGCMP; // 0x1818
	private ClimbingTrigger KMGICLNEDFJ; // 0x1828
	private const float JDGJDIIEGNA = 0.11;
	private Dictionary<HMGPJFPFGNN, Player.MHFFDELDCJF> IPJCNHIJBBJ; // 0x1830
	private List<uint> AOLMGNHLFBH; // 0x1838
	private static Dictionary<HMGPJFPFGNN, Player.NGCJJAIKDPN> IPEHHDHFJJL; // 0x158
	public float minAngleInCreep; // 0x1840
	public float maxAngleInCreep; // 0x1844
	private JNHPMNJDKEN IPACJDGBNFM; // 0x1848
	private Nullable<bool> KPBJPENDDIG; // 0x1850
	private float OCKGPIDDNNB; // 0x1854
	private float HGAHFDFEGCH; // 0x1858
	protected GameObject MDDNJLINKFB; // 0x1860
	protected GameObject[] NFKDCCFPMED; // 0x1868
	protected Player.LAHFFAEJGKP POGGHGFGLMD; // 0x1870
	public bool IsDoubleJumpTriggered; // 0x1874
	public float ResetSecondJumpRushTime; // 0x1878
	protected GameObject NPJMNJJKPHN; // 0x1880
	protected GameObject JFOOKKDKEDK; // 0x1888
	protected HAMEACEEJIG DGEOHJBHOGP; // 0x1890
	private List<uint> CKHBPHHIDAD; // 0x1898
	private HashSet<uint> OGPINENBEDE; // 0x18A0
	private LazyDictionary<uint, uint> PLFHKLOLHHE; // 0x18A8
	[CompilerGenerated]
	private byte <JBBHLCCMBKC>k__BackingField; // 0x18B0
	[CompilerGenerated]
	private bool <MBAFLIEBMPN>k__BackingField; // 0x18B1
	private float ANKMCFLMJIO; // 0x18B4
	private uint EFICLNHJMII; // 0x18B8
	private DuoEmoteInviteCollider FLFGEFAGGMO; // 0x18C0
	private CooperateEmoteCollider PFKOCOAGIBN; // 0x18C8
	public HMGPJFPFGNN DuoPlayerId; // 0x18D0
	public bool ResetCabinWaitingFlagForPlayDuoEmote; // 0x18E8
	public EmoteExtralInfo EmoteExtralInfo; // 0x18F0
	public LazyDictionary<HMGPJFPFGNN, int> CooperateEmoteServantPlayerInfo; // 0x18F8
	public int CooperateEmoteSeat; // 0x1900
	public HMGPJFPFGNN CooperateEmoteLeadPlayerID; // 0x1908
	public bool ResetCabinWaitingFlagForPlayCooperateEmote; // 0x1920
	[CompilerGenerated]
	private Action<bool> <MAJODGJJMMJ>k__BackingField; // 0x1928
	[CompilerGenerated]
	private uint <AOGIBGDCMOM>k__BackingField; // 0x1930
	private uint NFDMOKGKACI; // 0x1934
	private GameObject EECBPEHHALK; // 0x1938
	private CameraAnimationManager IGBOKDLMBPC; // 0x1940
	private ResourceID CCHCMEJBOBJ; // 0x1948
	private bool FPGBBANFFAP; // 0x194C
	protected uint IHHIEKIFBHE; // 0x1950
	protected uint EMEGGMPNHCD; // 0x1954
	protected INKHPNMPFAH LABABHCKMLK; // 0x1958
	protected LJFBECKELBP AIFMJPPMIKD; // 0x1960
	protected bool EIKPFLGDEJB; // 0x1968
	protected LLKBKJNHFAO CEMHJOIHAHH; // 0x1970
	protected ResourceID EHDFEJBFNID; // 0x1978
	protected uint DILDMKFMDIJ; // 0x197C
	protected uint JOBMFDNHCJG; // 0x1980
	private GameObject FBNOHDEACFK; // 0x1988
	private GameObject HDFKHEBMGFO; // 0x1990
	private List<BoneNameRef> LDJLLNGAEPA; // 0x1998
	private List<BoneNameRef> KHFDPGGCDOL; // 0x19A0
	private bool NCHHHABMLLL; // 0x19A8
	private bool BLMINEOPLOO; // 0x19A9
	protected ResourceID BMLNMGJAHDK; // 0x19AC
	protected bool OHMKLJAMDAL; // 0x19B0
	protected bool HDAPDHNMJLO; // 0x19B1
	protected GameObject LMGCMFMHDOO; // 0x19B8
	protected GameObject CKMFAILBEPD; // 0x19C0
	protected ResourceID EHIBKLHFHGG; // 0x19C8
	protected LJFBECKELBP CFCGHKFLMNB; // 0x19D0
	protected bool GFANEGKBLEJ; // 0x19D8
	private uint CJLLAAFJEJD; // 0x19DC
	private float LFFJHFHPLDH; // 0x19E0
	private uint LEOIOCFJMCA; // 0x19E4
	private bool IOLBOPJIBOE; // 0x19E8
	public bool IsPlayExecutorCamera; // 0x19E9
	public float LastFireBtnDownTime; // 0x19EC
	public const uint FISTWEAPONID = 1;
	private JNHPMNJDKEN EJLABDPOCDP; // 0x19F0
	protected Player JIGDMOHIMJC; // 0x19F8
	private Transform FPOOLCGJCEO; // 0x1A00
	private CameraAnimationManager KHIEMCHHBNH; // 0x1A08
	private uint FNCBGEHNOIF; // 0x1A10
	[CompilerGenerated]
	private bool <KGIPKFEHIGE>k__BackingField; // 0x1A14
	[CompilerGenerated]
	private bool <EOEKOKCLEGB>k__BackingField; // 0x1A15
	private float ANHKJCOKCOI; // 0x1A18
	protected Vector3 DDCHACLLCAM; // 0x1A1C
	protected ABHKOFHDAHM MLMHDAGMJCG; // 0x1A28
	private bool EBLAMILLBHJ; // 0x1A50
	private GameObject AIAPHGNEDHE; // 0x1A58
	private bool CGPABIFBMNI; // 0x1A60
	private byte KNCAGHCONEK; // 0x1A61
	private bool ACLOEHDOMLK; // 0x1A62
	private int MLLLNDMICKH; // 0x1A64
	private ResourceID JFMNNJPBAHP; // 0x1A68
	protected FKPEAAGBOAH EKLBDJMDCHM; // 0x1A70
	public float StartGlideTime; // 0x1A78
	private FoldWingConfigData DGDNOKNFKIF; // 0x1A80
	private FoldWingConfigData JDDMDAKAKDC; // 0x1A88
	private ResourceID ABJPOJMODOE; // 0x1A90
	private bool HDPECHOGBDM; // 0x1A94
	private bool AJPNPGDHBKI; // 0x1A95
	private bool GAGEEJHONOD; // 0x1A96
	private ResourceID DNNJKGBIBLN; // 0x1A98
	private uint EAFGKBNGAAO; // 0x1A9C
	private uint PNNMNOMBJDF; // 0x1AA0
	private GameObject ONHBHOAFHJG; // 0x1AA8
	private Animator LGKMHCJIDHA; // 0x1AB0
	private AnimationID EENOPBALEKC; // 0x1AB8
	private uint LIGIPDOCMKJ; // 0x1ABC
	private uint BONLKIIIPAJ; // 0x1AC0
	private bool LDJLHPNAOHM; // 0x1AC4
	private uint HJLEBFEDHGH; // 0x1AC8
	private bool AECNKPFNJAA; // 0x1ACC
	public GameObject m_FoldWingIAmIn; // 0x1AD0
	private bool JLLDCNKKNEJ; // 0x1AD8
	private HMGPJFPFGNN OCPNGELMLHH; // 0x1AE0
	private HMGPJFPFGNN JOAAOOHLLKM; // 0x1AF8
	private EBLOHCPPINK IKMBEKOPICP; // 0x1B10
	private bool KPPFHPLOPNH; // 0x1B14
	private bool ECGLELFHFIB; // 0x1B15
	private bool IHGCDMAHMJB; // 0x1B16
	private uint MKHDKEPBBBN; // 0x1B18
	private uint HBONFGMOGIF; // 0x1B1C
	private Vector3 HFEDHCHNMDB; // 0x1B20
	private int JEOFONKBBHP; // 0x1B2C
	private uint BJJOJEJMBAM; // 0x1B30
	private FollowMoveEmoteTrigger HEAJCAOLNMI; // 0x1B38
	private bool LIHHOJEBPKA; // 0x1B40
	private bool DLJOHHNBCOK; // 0x1B41
	private bool BEIMOFHNMBN; // 0x1B42
	private bool DMFPCINADNN; // 0x1B43
	private const float JKPLOMGAFOP = 1.2;
	private float HBINMAABPBC; // 0x1B44
	private bool NHLCBPGHCCO; // 0x1B48
	private float NNPJGFEFIAI; // 0x1B4C
	private bool IMAAMEPNJDE; // 0x1B50
	private bool FDGLEHAFBLD; // 0x1B51
	private uint BNJCAMKEDLN; // 0x1B54
	private uint PFJFADBEIFK; // 0x1B58
	private bool OCDGNALNFEA; // 0x1B5C
	private ResourceID BGAEJNEPLPG; // 0x1B60
	private int HKIKDANJINP; // 0x1B64
	private float AKBBIGIDKBJ; // 0x1B68
	private bool FGNKJIPAONG; // 0x1B6C
	private const uint KNOFBLHEPJK = 278559549;
	private const string LJOIFMHBKEE = "TXT_OB11_JRW_EMOTE_WAITINGLAND_TIP01";
	private const int FCPPFFMFKEB = 0;
	private const ulong PFADDCNHGMP = 4294967295;
	private const int IPOGHOJAGLF = 32;
	private const ulong NJFONLFMPBA = 3;
	private const int AHHDKAGEHMF = 48;
	private const ulong MJOPCKODACJ = 1;
	protected float FEMKCKHMIPC; // 0x1B70
	protected GameObject AHEDKGLOCJK; // 0x1B78
	protected SphereCollider HBICHDFNMIM; // 0x1B80
	protected Football KHDCIPCLGBG; // 0x1B88
	protected FootballHitTrigger APHBAGMJPEH; // 0x1B90
	public Vector3 m_FootballHitVelocity; // 0x1B98
	protected float PMLLCAOJCOL; // 0x1BA4
	protected bool NONBFHLOMAL; // 0x1BA8
	public static readonly float FOOTBALL_MOVE_EPSILON; // 0x160
	protected Vector3 HHCEELFJPID; // 0x1BAC
	protected GameObject FHHIKENMJBI; // 0x1BB8
	protected AudioSource EAOFEMEDLKB; // 0x1BC0
	private UIHudChatBoxController PFHLLJKIKKC; // 0x1BC8
	private GameObject FNEFHECDLPL; // 0x1BD0
	private GameObject PLELKODCJIH; // 0x1BD8
	private VisualInstanceHolder DIOGCBPLCLL; // 0x1BE0
	private VisualInstanceHolder KKFEJPGDBOL; // 0x1BE8
	private static readonly Dictionary<string, int> MKGBAIIKPJO; // 0x168
	private readonly StackDictionary<int, int> AJDHKMBNGJG; // 0x1BF0
	public static ResourceID[] FPP_Male_Low_HP_Sound_Array; // 0x170
	public static ResourceID[] FPP_Female_Low_HP_Sound_Array; // 0x178
	public static ResourceID[] FPP_Male_Recover_Hp_Sound_Array; // 0x180
	public static ResourceID[] FPP_Female_Recover_Hp_Sound_Array; // 0x188
	public float m_FPPLastPlayRecoverSoundTime; // 0x1BF8
	public float m_FPPLastPlayLowHpSoundTime; // 0x1BFC
	public GameObject m_FPPLastRecoverSound; // 0x1C00
	public GameObject m_FPPLastLowHpSound; // 0x1C08
	private TransformNode FNLAIGFGBPB; // 0x1C10
	private float NDKCJKMKINE; // 0x1C18
	private float EJOIBMNKPCG; // 0x1C1C
	private Player_FPPModel JHMPJAANFEK; // 0x1C20
	private GameObject LCFOJDLHOBG; // 0x1C28
	private bool FOCLMKENOMG; // 0x1C30
	private TransformNode IPGEBBKKAEJ; // 0x1C38
	private Vector3 DJOCKIJGFLK; // 0x1C40
	private Vector3 MKOHMGLKDDL; // 0x1C4C
	private Vector3 JOJPCKFLLOH; // 0x1C58
	private ResourceID KEKIAJNDGDL; // 0x1C64
	private uint COBGADALNOM; // 0x1C68
	private uint LILMHBBCIGF; // 0x1C6C
	private Vector3 AHNPGFMJCPE; // 0x1C70
	private uint MGANLDGDBNL; // 0x1C7C
	private uint KAKLHBBKMMN; // 0x1C80
	private const float IMDPPIKELAC = 1.5;
	private Quaternion CNPEIKPCKFO; // 0x1C84
	public Quaternion m_CurrentAimRotation; // 0x1C94
	private Quaternion AMEGBCAGNAJ; // 0x1CA4
	private float HHJGCDEIEDJ; // 0x1CB4
	private float KJEIDNBLCFL; // 0x1CB8
	private Quaternion ENJPCMCDPGD; // 0x1CBC
	private Quaternion PCMHAMKKKAL; // 0x1CCC
	private Quaternion EHKAJNIFLJJ; // 0x1CDC
	private Quaternion NOAHABKGBJE; // 0x1CEC
	private float GEDMAIHLANM; // 0x1CFC
	private float BIOKCGLKKMK; // 0x1D00
	private float AAHHBIBFOMC; // 0x1D04
	private float AKCCGCKNEFL; // 0x1D08
	private bool GPMFKIHGIAJ; // 0x1D0C
	private bool OBAEKFJCADP; // 0x1D0D
	private bool KBGKJAAGCCF; // 0x1D0E
	private float KNGAOONBCCP; // 0x1D10
	private uint DFMMGPGAGHM; // 0x1D14
	private float JANPKEEJLLP; // 0x1D18
	private bool FGPLECPABPO; // 0x1D1C
	private uint AIMEIEMCEAH; // 0x1D20
	private float MNILJIBHFML; // 0x1D24
	private float CBGOHMAGFAC; // 0x1D28
	private int FKICBKAHHMO; // 0x1D2C
	private Vector3 DJOAJIHCKGL; // 0x1D30
	private float MJMMOBFNICO; // 0x1D3C
	private Player.GDOBNCPLKIB DGDGEFBCPBI; // 0x1D40
	private bool DMFAGIOCHNC; // 0x1D44
	private float ECILKBKOBFC; // 0x1D48
	private bool FFOKJLOGHCA; // 0x1D4C
	private bool NMGDJFEKKAD; // 0x1D4D
	private bool AGOAFLBDABL; // 0x1D4E
	private bool BDGDLFJFGEL; // 0x1D4F
	private bool OEHPBIKLOGN; // 0x1D50
	private bool MFIIDOPKPMH; // 0x1D51
	protected bool AMFPFLLHKOD; // 0x1D52
	protected uint INFJGIDKNJI; // 0x1D54
	[CompilerGenerated]
	private LevelDWShield <MNFPDEAMEAE>k__BackingField; // 0x1D58
	private float MMLOBDBAFIJ; // 0x1D60
	private int DDIPEFEBBOE; // 0x1D64
	private float IHOJJHEHGPN; // 0x1D68
	private bool MNHJIPNIEFI; // 0x1D6C
	private uint OJLAPGJEEGB; // 0x1D70
	private uint NLJEHABMBIK; // 0x1D74
	private uint CAAJDOJJICG; // 0x1D78
	private float FPGOKGEKAEI; // 0x1D7C
	private int FNINCEOFNCF; // 0x1D80
	private int LCNGHPNFNPH; // 0x1D84
	private uint EBAAGPJNMEF; // 0x1D88
	private float JKGJDGIOLEL; // 0x1D8C
	private Player.ADEKJJOBDJK[] DHDLHNODAIH; // 0x1D90
	private int ALLDKAAMOKI; // 0x1D98
	private int DCEMHDEBLOL; // 0x1D9C
	private Collider[] PNLNLLCBCPM; // 0x1DA0
	private RaycastHit[] JMFLKGHDIBK; // 0x1DA8
	private int OLOGEHMBIIN; // 0x1DB0
	private bool EJHCBJENBID; // 0x1DB4
	private float GCKJJDBPGAB; // 0x1DB8
	private float GGGPCDNNABI; // 0x1DBC
	private Vector3 DAHDKGPFFCK; // 0x1DC0
	private float BHMGCDFFCJA; // 0x1DCC
	private float FEMLENLENLC; // 0x1DD0
	private float JNBLHOAFEFB; // 0x1DD4
	private float PHAKDLFPHMC; // 0x1DD8
	private float IBEIOGNPCLH; // 0x1DDC
	private float DPBKIKJGIFL; // 0x1DE0
	private Vector3 OMMBHGCODAE; // 0x1DE4
	private bool JGAEBFLCMHN; // 0x1DF0
	private uint EDNNECNMIOB; // 0x1DF4
	private Vector3 PCLNOJNNHGE; // 0x1DF8
	private bool NJNGLIEOIMC; // 0x1E04
	private bool GIFEOEIPAAD; // 0x1E05
	private HMGPJFPFGNN HALLAPPBAED; // 0x1E08
	private HGLGCJPLLHH CJDMAPAFPGE; // 0x1E20
	private List<Player> ALJMKGILJEH; // 0x1E28
	private RaycastHit[] ICBLNPHKDBI; // 0x1E30
	private BaseLevelObject GFDBDANFHAE; // 0x1E38
	private PBJNFPCLIJA PJBAKCHKHFC; // 0x1E40
	private Player JIMAGABICDC; // 0x1E48
	private static readonly float[] ONKFCLEHIGK; // 0x190
	private RaycastHit[] MFIGKADENAG; // 0x1E50
	private const int ICFIPIACCDK = 512;
	private Dictionary<Collider, Player.BLABECAAFFO> IKGNOGIKMEJ; // 0x1E58
	private List<Player.MHCOMBHKKMK> POOIEFAMHFC; // 0x1E60
	private float FINLBMJAFLL; // 0x1E68
	protected Vector3 IABLDCEGNCL; // 0x1E6C
	private ResourceID JEKBAIJMOJI; // 0x1E78
	protected HAPMOBIHENP AJOCKOBBKJK; // 0x1E80
	protected GameObject FKGJCDKFJCB; // 0x1E88
	private JNHPMNJDKEN BOAOCBKKPMP; // 0x1E90
	private const int NLHGCFMBPOD = 3;
	private Vector3[] GMDMBJCJHFC; // 0x1E98
	private BBGDNKOJHBG LJPIANEODHI; // 0x1EA0
	private LevelObjectJSGhost MEHODNGEEMK; // 0x1EA8
	private bool FIIEIHAHIMO; // 0x1EB0
	private float KGILAGOIDKK; // 0x1EB4
	private bool KBIBDFPEOOC; // 0x1EB8
	private bool NMNCALMIBAO; // 0x1EB9
	private GameObject MOCNFALKADF; // 0x1EC0
	private JSGhostModel LDMKPNOIHLP; // 0x1EC8
	private ResourceID KLCGBDEBJDK; // 0x1ED0
	private OPKDDPLAMAK GHKDHGHKKHG; // 0x1ED8
	private readonly FBBKIFIKODH EIKKCOAFMBC; // 0x1EE0
	private HMGPJFPFGNN OCBPNKGIOLK; // 0x1EE8
	private readonly List<uint> PLIHPJOCADN; // 0x1F00
	private Transform[] MJLAKGGGLPH; // 0x1F08
	private bool IAHPODOKPEI; // 0x1F10
	private bool HLPELNHNPGL; // 0x1F11
	private uint ONPIKEOLGOP; // 0x1F14
	private HMGPJFPFGNN BPLHGHAMCJF; // 0x1F18
	private uint DBKAIFOEOOJ; // 0x1F30
	private Animation EMJMOGIBDMO; // 0x1F38
	private uint INNIIHFKPGL; // 0x1F40
	private bool DJIEAFLDOMD; // 0x1F44
	private bool OOGNABMHHIE; // 0x1F45
	private bool BDGKKLEAMHC; // 0x1F46
	private bool DGGIFAAENMN; // 0x1F47
	private float OGFJMKDBGDB; // 0x1F48
	private float BLIFNFIGMPK; // 0x1F4C
	private float LLFGEHCNLAP; // 0x1F50
	private float MNAADNAGFKE; // 0x1F54
	private float KHDANGNPHCG; // 0x1F58
	private float CCPGJCIBPFL; // 0x1F5C
	private uint EAAHFGKNFKH; // 0x1F60
	private uint OACBPHOHIEB; // 0x1F64
	private bool ENBBKMKICFM; // 0x1F68
	private float GHKFPMDGOFF; // 0x1F6C
	private float BDAHHBDKENN; // 0x1F70
	private RaycastHit[] DGEKGGHKCCF; // 0x1F78
	private bool GOLDEMMDEJG; // 0x1F80
	private float OPGPADPIJAF; // 0x1F84
	private float PKBIBLBJBMA; // 0x1F88
	private uint LFJAANKHGDJ; // 0x1F8C
	private uint MNHGBLEGAHN; // 0x1F90
	private MEPAJJEHKCF AMACLOLLJME; // 0x1F94
	private Vector3 EJDIDBNAHLC; // 0x1F98
	private bool OEPHFKAKAAP; // 0x1FA4
	private uint LGKFLDIBNCK; // 0x1FA8
	private uint LMAGKPFAHIH; // 0x1FAC
	private uint ILAKGLOMFLJ; // 0x1FB0
	private uint EJHDMKAEDGG; // 0x1FB4
	private uint HNBHLCDJOLH; // 0x1FB8
	private Vector3 PFPIODDNPEC; // 0x1FBC
	private Vector3 GCAIJOGAMKE; // 0x1FC8
	private Vector3 EBBGCJAGNLM; // 0x1FD4
	private bool JFMDAGICJLI; // 0x1FE0
	private uint OGCJKNNLGFD; // 0x1FE4
	private uint AKFMECKJNKC; // 0x1FE8
	private uint DPJCAIHJCEB; // 0x1FEC
	private uint JDFDBJJDPHF; // 0x1FF0
	private bool NAMEKJOHEDG; // 0x1FF4
	private OADPKMKOKEB MLFAAIAJNII; // 0x1FF8
	private uint CCAKHPGAHAK; // 0x1FFC
	private bool IPOPBJKBFHE; // 0x2000
	private bool BHONBBODAAE; // 0x2001
	private Func<Collider, bool> DKINFDDAJJF; // 0x2008
	private bool OHLJMJOJDLO; // 0x2010
	private uint ALGMPJNFOMP; // 0x2014
	private readonly Player.DPOJFHJMAPD LFPFOLCGIAA; // 0x2018
	[CompilerGenerated]
	private Action<Player.DPOJFHJMAPD> PHOAGJGHJON; // 0x2020
	private MBBMMHFBGOD NMDBCLLHOPJ; // 0x2028
	private uint MJDNMJHJGPE; // 0x2030
	private MBBMMHFBGOD NLHAMNDICHP; // 0x2038
	private uint KONFJBPOJLF; // 0x2040
	private JKPEGOAABAN KEJIPMGFCPJ; // 0x2044
	private bool LDEHMDNINFK; // 0x2048
	private const float ILANAHLMHFC = 1;
	private MBBMMHFBGOD BMFNOMIIEDG; // 0x2050
	private uint MMIEFJAHFNK; // 0x2058
	private bool PEBAHPDPLBO; // 0x205C
	private float GMDCIAAOEDP; // 0x2060
	private IOLFNNCNHNJ DMGPAPNIENA; // 0x2064
	private int BGKLCNEJJKM; // 0x2068
	private readonly Dictionary<int, int> EGJFBBCAHEP; // 0x2070
	private bool EHINFPHEDFD; // 0x2078
	private bool LLBGAGHBDHE; // 0x2079
	private byte HFODKLJFMDD; // 0x207A
	private bool JNGFIHIBOCB; // 0x207B
	private bool AIBPIIMIDKM; // 0x207C
	private float KONGEEHCKLI; // 0x2080
	private const float EIONJAEJHPK = 30;
	private bool CLMHAKEMLOB; // 0x2084
	private uint BENOODPDCME; // 0x2088
	private uint PKMBMCACHLD; // 0x208C
	private uint CLDCFAENLLB; // 0x2090
	private bool GNHOHHOGMNC; // 0x2094
	private bool AOHBEDLNJNI; // 0x2095
	private VisualInstanceHolder NLLPPFIHKHC; // 0x2098
	private VisualInstanceHolder BKJFACHEABO; // 0x20A0
	private bool LIFLCAKBLNP; // 0x20A8
	private bool JAGHIMEHKGO; // 0x20A9
	private bool AMBEJIGNCHE; // 0x20AA
	private Player LKNPBLALDEO; // 0x20B0
	private float IEOHLCLHHMH; // 0x20B8
	private float MCGAJFFAKCG; // 0x20BC
	private float ICGPIAJGNIN; // 0x20C0
	private float HGIJMNFOCCI; // 0x20C4
	private bool KJDLFCKGHIL; // 0x20C8
	private bool IDLCNNHOFAO; // 0x20C9
	private FCLIMEBAODL KOKJKPCDHBP; // 0x20D0
	private GameObject KLPCPFOGPMC; // 0x20D8
	private GameObject PAHKFNDKGAP; // 0x20E0
	private LevelNipCatapult PJDDFGCLBML; // 0x20E8
	private LevelNipCatapult HBAKHNOFADJ; // 0x20F0
	private bool FAOFCMBLLHB; // 0x20F8
	private bool DEFBHLKNGPN; // 0x20F9
	private bool POPJELHKJJB; // 0x20FA
	private bool IPDLPHBCHMP; // 0x20FB
	private uint JMIBFCPBECE; // 0x20FC
	private uint EHIDJPEHGAC; // 0x2100
	private uint DEMNMGMGFIC; // 0x2104
	private float LGPDCNAEDJK; // 0x2108
	internal float FILGDBALFNO; // 0x210C
	private float EJJLABOALPB; // 0x2110
	private Quaternion MBJHNNCCCMG; // 0x2114
	private Quaternion HMNEEEDKELK; // 0x2124
	private float FBCOFHFNACG; // 0x2134
	protected LevelMovePlatform PGPEBHCMICK; // 0x2138
	protected Vector3 AEJFHINPLII; // 0x2140
	protected Vector3 IBBBEKIICOB; // 0x214C
	public SafeReference<uint> PersonalShopUpgrade; // 0x2158
	private MBBMMHFBGOD NLBFHFNEDJP; // 0x2160
	private uint MIPHJKGOBHJ; // 0x2168
	public const byte SnowOwlGlidingCustomParamMask = 16;
	public const byte SkillJumpMovementFlag = 32;
	public const byte SkillJumpParityFlag = 64;
	[CompilerGenerated]
	private bool <CEKBMMAHGGG>k__BackingField; // 0x216C
	[CompilerGenerated]
	private bool <OGCLIHPDOLH>k__BackingField; // 0x216D
	[CompilerGenerated]
	private float <AJNLMLAAEFL>k__BackingField; // 0x2170
	private float EGBLOCLEEBG; // 0x2174
	protected Player.DLELIGPICPB MIFFPBABMFI; // 0x2178
	private bool DFINHINOPLG; // 0x2180
	private uint CJHLJAIEDNF; // 0x2184
	private float HONHLBALCCF; // 0x2188
	private float KPMPOFFPELM; // 0x218C
	private float DCDEMCPKJBG; // 0x2190
	private float IPDIKMEKCMA; // 0x2194
	private bool GLEBAEMAJJA; // 0x2198
	private bool FHNDMFMLDOG; // 0x2199
	private float MKKPPACDHOK; // 0x219C
	private float GJMMDOFGKPA; // 0x21A0
	private float GELFLPHLBII; // 0x21A4
	private float MEADEONNPEN; // 0x21A8
	private float IOEMMNMBIDJ; // 0x21AC
	private bool HCEIBANEDGH; // 0x21B0
	private bool HKPGKNODOKJ; // 0x21B1
	private Vector3 GOJCDIGJPDE; // 0x21B4
	private float OMINPMICKOJ; // 0x21C0
	private ControllerColliderHit IPLJEHIBENM; // 0x21C8
	private RaycastHit[] KCAAKOECKKN; // 0x21D0
	public const float GroundDetectionBackDistance = 0.002;
	public float MinGroundDetectionDistance; // 0x21D8
	public Vector3 m_GroundHitNormal; // 0x21DC
	public Vector3 m_GroundHitPos; // 0x21E8
	public bool m_GroundHitResult; // 0x21F4
	[CompilerGenerated]
	private bool <BOKKMNLNFEI>k__BackingField; // 0x21F5
	[CompilerGenerated]
	private bool <GPFKGLCBLCP>k__BackingField; // 0x21F6
	private bool AABJDAOHDDN; // 0x21F7
	private bool FCGOEIKLDOH; // 0x21F8
	private const int FBBBJIABHGM = 128;
	private const int PMMOFKENMFI = 64;
	private const int GGHBBDGJKLI = 63;
	private const uint DDONEPDLHPJ = 520817950;
	private IEnumerator NIOHJCCFHHL; // 0x2200
	private uint MFBGBLGLDBB; // 0x2208
	private uint DBDJGPOEBFL; // 0x220C
	private uint NOCGNFCGGHI; // 0x2210
	private bool HGMBFHPKCOC; // 0x2214
	private int NAKKGIPGLII; // 0x2218
	private byte AFHIJECFBAI; // 0x221C
	protected EMKNPFMCLNB KIEFNNHJJPN; // 0x2220
	private bool GFPCOIEEBDD; // 0x2224
	private bool GAIOLGJHGJH; // 0x2225
	[CompilerGenerated]
	private bool <GNGBCPILKHN>k__BackingField; // 0x2226
	private uint MDGJOAJIEEF; // 0x2228
	private uint OPKFAFPPACL; // 0x222C
	private uint HBOONHGOJJK; // 0x2230
	public float LastHitEffectTime; // 0x2234
	public float LastHealHitEffectTiem; // 0x2238
	private uint AJIGIKANBMP; // 0x223C
	protected int CNAPEPGBNEA; // 0x2240
	private bool JBDLKDDIMDJ; // 0x2244
	private List<uint> CHBFHKNFMGD; // 0x2248
	private ResourceID MEAHAHDLKFI; // 0x2250
	private uint PGKOFHMGJLF; // 0x2254
	[CompilerGenerated]
	private byte <OKDABDELCCF>k__BackingField; // 0x2258
	private uint HBLMIHFLHLG; // 0x225C
	private uint EHIACBIOHBA; // 0x2260
	private GameObject EMBBMOFFAMD; // 0x2268
	private uint CMJKGPFLDKG; // 0x2270
	public byte IIVEggType; // 0x2274
	[CompilerGenerated]
	private bool <KLNMGGLIHPD>k__BackingField; // 0x2275
	private bool AHJFKDJBCPL; // 0x2276
	private int ILBNLIHJPEO; // 0x2278
	[CompilerGenerated]
	private Vector3 <LNCKAHOEIKI>k__BackingField; // 0x227C
	[CompilerGenerated]
	private Vector3 <DPDLGJJDDOC>k__BackingField; // 0x2288
	[CompilerGenerated]
	private Vector3 <BDCJFKDHHKB>k__BackingField; // 0x2294
	private int IAGLEEKIFJB; // 0x22A0
	private Material LGLEHJEGNFG; // 0x22A8
	public Player.HMLDBIELBHL DisableJump; // 0x22B0
	public Player.HMLDBIELBHL LockInput; // 0x22B8
	public Player.HMLDBIELBHL LockInput_ExcludeSkillCancel; // 0x22C0
	public Player.HMLDBIELBHL LockInput_ExcludeChangeWeapon; // 0x22C8
	public Player.HMLDBIELBHL LockInput_ExcludeReloadWeapon; // 0x22D0
	public Player.HMLDBIELBHL LockMove; // 0x22D8
	public float LockMoveSpeedDecayPerFrame; // 0x22E0
	private int JPFDLPGHIPB; // 0x22E4
	public Player.HMLDBIELBHL BlockUserMoveControlByReason; // 0x22E8
	public Player.HMLDBIELBHL lockUpdateRotation; // 0x22F0
	public Player.HMLDBIELBHL lockCameraRotationUpdate; // 0x22F8
	public Player.HMLDBIELBHL lockForward; // 0x2300
	public Player.KLDIAMABPHM lockFire; // 0x2308
	public Player.HMLDBIELBHL LockAnim; // 0x2310
	public Player.HMLDBIELBHL ForceMove; // 0x2318
	public Player.HMLDBIELBHL ForceMoveToForward; // 0x2320
	public Player.HMLDBIELBHL LockFreeMove; // 0x2328
	public Player.HMLDBIELBHL LockFastRun; // 0x2330
	public float LockRunSpeed; // 0x2338
	private Dictionary<uint, Player.HMLDBIELBHL> IDHPICEIBAB; // 0x2340
	[CompilerGenerated]
	private bool <JEOACCMNLGO>k__BackingField; // 0x2348
	public float FlyUPDistance; // 0x234C
	private int MKNBNGDPCKN; // 0x2350
	private float OCKCIHHEEFN; // 0x2354
	private uint LAOOLNNMOIJ; // 0x2358
	private bool MOEOJIDAGJA; // 0x235C
	private uint PBFJKLHCBJP; // 0x2360
	private bool OLCCGGLCJPJ; // 0x2364
	private int OGACMAIKGIP; // 0x2368
	private bool MBLCNNKOEHD; // 0x236C
	private bool KGNIHDDIKPE; // 0x236D
	private HMGPJFPFGNN FLKINDHBBNG; // 0x2370
	private bool BNJFAEDEFAL; // 0x2388
	private Vector3 JJIBCKJLJDE; // 0x238C
	private uint JELIKJNAMNG; // 0x2398
	public bool IsSFRoleplayPhantomActive; // 0x239C
	public bool IsSFRoleplaySummonerActive; // 0x239D
	public float SummonerBoxRadius; // 0x23A0
	public float SummonerBoxCastingTime; // 0x23A4
	public float SummonerNotebookCastingTime; // 0x23A8
	public float SummonerEndCastingTime; // 0x23AC
	public uint SummonerStartEmotionID; // 0x23B0
	public uint SummonerEndEmotionID; // 0x23B4
	private int LHMKCEJGBLL; // 0x23B8
	private bool GPPBAEGGOIN; // 0x23BC
	private HMGPJFPFGNN KPCOHLELDDM; // 0x23C0
	private Dictionary<uint, NCFIHJABFMD> GKLLPIJGHDL; // 0x23D8
	private HashSet<uint> EEEKLFHHIHD; // 0x23E0
	private uint GLELHANPFKN; // 0x23E8
	private Dictionary<uint, Player.ONLNCEEFABD> MLBKACICIKL; // 0x23F0
	private List<uint> DHMJPAFKDFA; // 0x23F8
	public const JKLBHBEFFAI SkateboardJumpPose = 11;
	public const JKLBHBEFFAI SkateboardSecondJumpPose = 13;
	private Player.OKGEDBJPAKE LJFNHLKDBCA; // 0x2400
	private Player.OKGEDBJPAKE COJEGELBCOJ; // 0x2408
	private Player.OKGEDBJPAKE ONOHOMHLBCC; // 0x2410
	private Player.OKGEDBJPAKE GNEGOGGDOMA; // 0x2418
	private ResourceID GOKJGKNFNKM; // 0x2420
	private ResourceID BEODJGOMAHL; // 0x2424
	private GameObject FJPPCBGBCCA; // 0x2428
	private GameObject OCFNFFIFPDC; // 0x2430
	private GameObject EHKAHEBJFLC; // 0x2438
	private VisualInstanceHolder IELFDCEGHHC; // 0x2440
	private bool HNBDBJEBFLK; // 0x2448
	private int JCGPGPKKDDJ; // 0x244C
	protected float MEKGNLJGAEG; // 0x2450
	protected float PGDAMPPGABJ; // 0x2454
	protected ushort GDEFIEOJFMN; // 0x2458
	private float OLKELPOLAKG; // 0x245C
	protected float ELCBMHBLFNH; // 0x2460
	protected GameObject MNMLOAEEIPL; // 0x2468
	protected ENBGBNHOOPG DFGPPGNEHLE; // 0x2470
	private float ONLBEMIHEKN; // 0x2478
	private VehicleDriverCameraTarget CCMOCDAADCN; // 0x2480
	[CompilerGenerated]
	private NAALCLJBNEO <HGHDDBEGEKO>k__BackingField; // 0x2488
	private static readonly float KFBEEPEPNGM; // 0x198
	private static readonly float AJPNHEJBGAB; // 0x19C
	public float SkySurfingTotalDurationForLog; // 0x2490
	public float SkyDivingTotalDurationForLog; // 0x2494
	public uint SkySlidingPressBtnCountForLog; // 0x2498
	public int SkyDivingSwitchPosTimes; // 0x249C
	public bool LogUsedSkyDiving; // 0x24A0
	public bool LogUsedJoystickDuringDiving; // 0x24A1
	public bool LogIsLeadingJumpOff; // 0x24A2
	public JKLBHBEFFAI FlightMonoPose; // 0x24A4
	private float OILFENOFNDJ; // 0x24A8
	private float HICEIHLHICL; // 0x24AC
	private Player.OKGEDBJPAKE AAEANCBOGHP; // 0x24B0
	public const JKLBHBEFFAI SnowSlideGrabPose = 30;
	private const byte PBBKOMLFPNO = 15;
	private const int KPPLNNPHIGG = 4;
	[CompilerGenerated]
	private bool <LJMOACPNGGF>k__BackingField; // 0x24B8
	public GKGAIAABGBC CurSnowSlideWay; // 0x24C0
	public bool InSnowSlideWayDashing; // 0x24C8
	public float SnowSlideWayVSpeedRatio; // 0x24CC
	public float SnowSlideWayRisingGravity; // 0x24D0
	public float SnowSlideWayFallingGravity; // 0x24D4
	private bool BCCLAALHHEL; // 0x24D8
	public bool IsInWinterlandIslandCylinder; // 0x24D9
	public bool WinterlandIgnoreHighFalling; // 0x24DA
	public float WinterlandIslandFallingAutoUseSnowSlideTime; // 0x24DC
	private float GKBOCDHAHLD; // 0x24E0
	private uint CBJBPACMAKI; // 0x24E4
	public bool m_LastGrabRotateDirLeft; // 0x24E8
	public Vector3 m_CurrentRotateDirection; // 0x24EC
	[CompilerGenerated]
	private float <AEGCALHDFCA>k__BackingField; // 0x24F8
	private float LAPLMHONLBA; // 0x24FC
	private float JIFPHNHHBMB; // 0x2500
	[CompilerGenerated]
	private bool <KGHHOJPPIEG>k__BackingField; // 0x2504
	public bool Is3PDashBefore; // 0x2505
	protected GameObject BHJGFILIGLD; // 0x2508
	private uint ECNIIABENFJ; // 0x2510
	private uint NIHJHKHPKDH; // 0x2514
	private uint GAFKODLFFDC; // 0x2518
	private VisualInstanceHolder LMBIHLNIJJM; // 0x2520
	private float JBLICINMLAG; // 0x2528
	private Vector3 JLJDKFIPHIO; // 0x252C
	private const float HGABCMAIHPG = 0.5;
	private const float IPJMAEMMABJ = 1;
	private const float PNNFCOJGIJH = 0.8;
	private uint NPJMCHCPLGE; // 0x2538
	private uint LAHFLGDPDCM; // 0x253C
	private uint HJAIBNBENGA; // 0x2540
	private uint GPFJCPAMKPM; // 0x2544
	private uint BHDBAOLPAEI; // 0x2548
	private uint IANMAAFFLOJ; // 0x254C
	private uint CNOGHDKBEOE; // 0x2550
	private uint BHGFDIDBJHJ; // 0x2554
	private uint NMDNNLCGNHF; // 0x2558
	private PlayerSocialLobbyDeformPreHangUpdater PJFKMNANDHF; // 0x2560
	private VisualInstanceHolder GMLMOMHAPDO; // 0x2568
	private bool NELPLJKGCJA; // 0x2570
	private Vector3 BEPDCICAEKH; // 0x2574
	protected ITransformNode NAOBLNFAEJC; // 0x2580
	protected ITransformNode JKAENFKDPIL; // 0x2588
	protected ITransformNode LCBMKMLMIFC; // 0x2590
	protected ITransformNode KFIKFKHBELE; // 0x2598
	protected ITransformNode OPNDKABIKOH; // 0x25A0
	protected ITransformNode ODFBCCDNCBE; // 0x25A8
	protected ITransformNode JLCNILKIBNE; // 0x25B0
	protected ITransformNode NAAFENAFNFD; // 0x25B8
	protected ITransformNode KLKFBKEJOCK; // 0x25C0
	private Transform DEMCFCGEGFM; // 0x25C8
	private Quaternion JDBBOCDNPNM; // 0x25D0
	private float CHAOMCGAPAG; // 0x25E0
	private float GEIIEEFOCNP; // 0x25E4
	protected Player.EBDEOHGGDGH IDEMJHAKKPB; // 0x25E8
	public bool IsDieingOnParachute; // 0x25F0
	public const string IceFestivalBoostDamageIconName = "FF_UI_ingame_hud_WL26_GP_Weapon_KillIcon";
	private const string HFCKHMNOOGF = "ANIM_ICEFESTIVAL_KNOCKDOWN_CUSTOMIZE_MALE";
	private const string JGDIOJKHEAO = "ANIM_ICEFESTIVAL_KNOCKDOWN_CUSTOMIZE_FEMALE";
	private int CCPHDMOGDOA; // 0x25F4
	private bool IMEAPBPFIDJ; // 0x25F8
	private bool JEFLAJCBBLJ; // 0x25F9
	private Player.MKEPIHCHMJF BEFIPCKLPBH; // 0x25FC
	protected ArrayMap<Player.DHOPOCELBFA> HEICDNPHNMC; // 0x2600
	private bool JHIPKMGCCCN; // 0x2608
	private float KEONPJKBPDF; // 0x260C
	private static string DDOEHMKEPDG; // 0x1A0
	private static Shader ICEAKCNOLJF; // 0x1A8
	private static Color IEPCGODKIIA; // 0x1B0
	private static Color KEACDCNCION; // 0x1C0
	private static Color KICOOJFHEBN; // 0x1D0
	private static Color JOBPGKHPGMG; // 0x1E0
	private static Color DFGNKFPBBJG; // 0x1F0
	private static Color ADGFEDOHPEC; // 0x200
	private static Color ELKNFKAIAON; // 0x210
	private static readonly PLHPGKLDALK OMLAJAGNDIH; // 0x220
	private List<uint> MBMKPCLJPDI; // 0x2610
	private PLHPGKLDALK OCLBFMECFLM; // 0x2618
	protected Dictionary<uint, FKBFKHAEDMB> IKNANBEOHCN; // 0x2620
	private Vector4 KDPMKEHEPDF; // 0x2628
	private int JMBIHOLGFMM; // 0x2638
	private int FNPMMBHDKJH; // 0x263C
	private int KOOBECCLNOC; // 0x2640
	private int JBBOBLLEPMK; // 0x2644
	private int ALBKKFKKAFH; // 0x2648
	private bool DHLOODHDPKO; // 0x264C
	private bool KBHPEBHCODJ; // 0x264D
	private List<StealthRendererHandler> HHBFLEBJIEG; // 0x2650
	private SuperEmoteCameraAnimationManager COPGMIIBEJI; // 0x2658
	private GameObject NHNMLEJINBM; // 0x2660
	private SuperEmoteCollider KLEFCCHDNNP; // 0x2668
	private uint FCHEKKAJKOM; // 0x2670
	private uint EMOHHCLHGJB; // 0x2674
	private List<uint> NGKJGIMLOHG; // 0x2678
	private bool OLEDEIIMIMM; // 0x2680
	private HashSet<uint> LDDKALPFLIE; // 0x2688
	private EJEADKJFAFG PGEIHNDNEIE; // 0x2690
	private GameObject PFKLKEFLLGB; // 0x2698
	private ResourceID AKLLNCMGHHK; // 0x26A0
	private GameObject GFPMNLBMKBI; // 0x26A8
	private uint PFIKPMKMKMB; // 0x26B0
	private ResourceID JGDBCPNOOMP; // 0x26B4
	public bool ResetCabinWaitingFlagForPlaySuperEmote; // 0x26B8
	public bool LocalPlayerWaitingAsyncSuperEmote; // 0x26B9
	private uint GABMKFELKPI; // 0x26BC
	public bool BlockUserMoveControl; // 0x26C0
	public bool IsCreepClearSuperEmote; // 0x26C1
	[CompilerGenerated]
	private uint <JBFKLDJNJDG>k__BackingField; // 0x26C4
	private RuntimeAnimatorController IGBGAIKALEN; // 0x26C8
	private HMGPJFPFGNN JAOKBIHCOIA; // 0x26D0
	protected uint DAGADGGNNPN; // 0x26E8
	protected uint AMKMPIIEJIK; // 0x26EC
	protected int PLBCAJOLMLM; // 0x26F0
	protected byte NEENBPNNPIM; // 0x26F4
	private uint NKJFFHGCDJB; // 0x26F8
	private uint APNHLEFENJC; // 0x26FC
	private bool DMNEPNIANKM; // 0x2700
	private bool AHJMJDDLCNO; // 0x2701
	private bool AKOAJAPOKKG; // 0x2702
	private bool PPAKMBPEABC; // 0x2703
	private bool BCEHKJEPBFK; // 0x2704
	private bool FDFHCJAEALM; // 0x2705
	private Vector3 MDHOMGFOLEO; // 0x2708
	private byte CONEDDDFADL; // 0x2714
	private OAMOOFPNMCH CAOKOIOPJCG; // 0x2718
	private Vector3 EKEDCJIPEBG; // 0x271C
	private bool AALOCHCKFLC; // 0x2728
	public bool IsResetTeamFlightAnim; // 0x2729
	private bool BOLMCKELOFG; // 0x272A
	public Player.CFCBIBMBDBI m_TeamParachuteCallBack; // 0x2730
	public Player.FJLGOBJDCBA m_OnPlayerPhysxStateSwtich; // 0x2738
	public Player.DHHEOHBGFAN m_OnLeaderWantChangeTransfom; // 0x2740
	private bool PCIGOOFIHDA; // 0x2748
	private float ICDMHLMJMMJ; // 0x274C
	private bool AHDPDLKFFIE; // 0x2750
	private bool MLDJMOIHBEL; // 0x2751
	private bool GHDBLFJKKED; // 0x2752
	private UIHudTokenGunProgressController GGHCKMCOJKA; // 0x2758
	private ResourceID ILGJFHKLONI; // 0x2760
	protected MPMNEEGFDPD EHOJOONPJPO; // 0x2768
	protected Collider KMOKAAMHNGL; // 0x2770
	private float ABJMNBPIHMH; // 0x2778
	private float OOFPLBIKDDF; // 0x277C
	private int CBPLIOCNGBC; // 0x2780
	private JNHPMNJDKEN MILMJIEKCNA; // 0x2788
	private Player.ODGOJDLNIME JABHGPNJKBK; // 0x2790
	private GameObject OBBNNJODFAO; // 0x2798
	private bool FHOCNGFOFEH; // 0x27A0
	[CompilerGenerated]
	private float <KGKLAJIGDMO>k__BackingField; // 0x27A4
	[CompilerGenerated]
	private uint <CKIPMHGECPD>k__BackingField; // 0x27A8
	private uint CMLKCOOCOCO; // 0x27AC
	private uint IKLIKNMIBIH; // 0x27B0
	public bool IsWaitAstrolTeleport; // 0x27B4
	private Coroutine HCOJLFOCAGK; // 0x27B8
	private uint CCAONAOKFKI; // 0x27C0
	private uint JFGHGFFOGJB; // 0x27C4
	private uint LGHBNIDGAGN; // 0x27C8
	private Dictionary<int, Player.CNMAFBMHCEE> GGJMHLACAPI; // 0x27D0
	[CompilerGenerated]
	private UGCCustomPlayer <JIMAOJEFEOL>k__BackingField; // 0x27D8
	protected bool DOCCMOPJALB; // 0x27E0
	[CompilerGenerated]
	private bool <FGNMCPHNMAE>k__BackingField; // 0x27E1
	[CompilerGenerated]
	private bool <APNNJLGBLEH>k__BackingField; // 0x27E2
	[CompilerGenerated]
	private bool <BHFNOGMIBCP>k__BackingField; // 0x27E3
	[CompilerGenerated]
	private bool <LBLKPCNMDLO>k__BackingField; // 0x27E4
	[CompilerGenerated]
	private bool <MMMACDEDKMC>k__BackingField; // 0x27E5
	private bool DHFNNPOHBEN; // 0x27E6
	protected bool JPNIFPBODBA; // 0x27E7
	private Player.GKKGJHNIFKJ DCNICNAPNNJ; // 0x27E8
	[CompilerGenerated]
	private UGCPlayerBridge <FLIBCJAKHEP>k__BackingField; // 0x27F0
	private const int MPADNCGOAOK = 2;
	private const int LPJIMCJLFNN = 64;
	private Player.UGCRigidbodyCollisionHandler EMBIGEDJEDA; // 0x27F8
	private Dictionary<string, int> FGGCCDKKHJF; // 0x2800
	private HashSet<string> MIMHCHBENBI; // 0x2808
	private List<string> KBOELHCAALE; // 0x2810
	private Collider[] GELIKHHAFNM; // 0x2818
	private object[] GFHCEAFKIPN; // 0x2820
	private MHHIFCNPGNC HAJHGCLGPIJ; // 0x2828
	private Dictionary<uint, Player.BBHNGGPAEMD> LANANAAALEK; // 0x2830
	private Dictionary<uint, float> HGNCNFAOENM; // 0x2838
	private Dictionary<uint, float> EOGDPFJMBJB; // 0x2840
	private JNHPMNJDKEN NDHCLKBGNBM; // 0x2848
	private AOMHHOAGAPF LCFPACIPIHN; // 0x2850
	private Dictionary<uint, uint> IHPECHBDJIH; // 0x2858
	private Dictionary<uint, uint> DHEFCFIKMME; // 0x2860
	[CompilerGenerated]
	private HashSet<uint> <BBLJGPHMICH>k__BackingField; // 0x2868
	private int BENCFMJIHDF; // 0x2870
	private Dictionary<uint, HashSet<uint>> CHKNKFJNEOP; // 0x2878
	private static HashSet<uint> DPOADDLPCCA; // 0x228
	private readonly LazyDictionary<int, Color> ENOKNAENOFL; // 0x2880
	private readonly string BFMBOCOAPLI; // 0x2888
	private PLHPGKLDALK GHACEKDEPDD; // 0x2890
	public readonly int CfgDonotSortCnt; // 0x2898
	private readonly uint NPGKFGAHIHL; // 0x289C
	private BitArray64 KCHCBFKBDMI; // 0x28A0
	private Player.IHCIBIOELFA NHFNFFIDDEL; // 0x28A8
	private bool NJLMLAJNOAA; // 0x28B0
	public bool IsClientSkillCharging; // 0x28B1
	public bool IsPlayingSkillAnim; // 0x28B2
	private LevelScout FGHKNKKIBBI; // 0x28B8
	private LevelScout.DLELIGPICPB KMLMADHJKPO; // 0x28C0

	// Properties
	public bool NHFPHJNCBGF { get; set; }
	public Comparison<LBEGNBJCAOD> GNOELMMDAOH { get; }
	private List<LBEGNBJCAOD> CDFBNHCNGMD { get; }
	private List<LBEGNBJCAOD> CGDFDCHEKEH { get; }
	private List<LBEGNBJCAOD> NCPLBHCBEMP { get; }
	public Comparison<FOJDIENJPEP> HAHHIJGIBJP { get; }
	private List<FOJDIENJPEP> HOGGKNCFNDN { get; }
	private bool JHFDMKLLLML { set; }
	public bool JNBOKGGCAGE { get; set; }
	public bool GHGMMCONLGP { get; set; }
	public bool GFNCHJFCIBC { get; set; }
	public Vector3 DFJFGPPJEPG { get; set; }
	public float ELCLIHBAKDN { get; }
	public Player KMPMHGBNLHM { get; }
	public Vector3 COFGEIONGEL { get; }
	public bool CMDLGJIGNHH { get; set; }
	public PhysicalCCT BCACNGMNECL { get; set; }
	public bool AMAOPOLBDIG { get; set; }
	public Player.OLONMBAMCBM KLGFIECCFIG { get; set; }
	public Vector3 AJOIAOJPDHN { get; }
	public bool PMKACPECDBK { get; set; }
	public float JGEFPCGEFKA { get; set; }
	public KOBFDPCGFND PPPBKMIBGLG { get; set; }
	public bool KEMMCCALKMB { get; set; }
	public bool LOAJPBAPEPL { get; set; }
	public List<Player.HHGFFNFHCGI> HLBMBEKKFIN { get; }
	public bool BDIBFMOPFMO { get; set; }
	public ODAOOGDOENO LPEDNCODGEM { get; }
	public float HKIBMNDMOBM { get; set; }
	public BCEIECBLPEM EOGLNEKIHNP { get; set; }
	public CommonMeshEffect GFBKEEDEEPN { get; set; }
	public float KNAOIDFGNPG { get; set; }
	public ulong KDCEAHJEKMD { get; set; }
	public HMGPJFPFGNN HMGPJFPFGNN { get; set; }
	public ulong ELODPFFBJIN { get; set; }
	public ulong NFEFONLALLP { get; }
	public int PHCNIJNIOBJ { get; set; }
	public HMGPJFPFGNN DKMHOLNAOBJ { get; set; }
	public uint GGJCHPHDIMG { get; set; }
	public string AMJHIMKIEDA { get; set; }
	public string LOGFDDECAEF { get; set; }
	public uint NAGCICBBLHO { get; set; }
	public uint PHEDOHGBCMG { get; set; }
	public object EFFGBPFIIFB { get; set; }
	public string HLBIIMCAOHA { get; set; }
	public string IAMDAGGLNMG { get; }
	public bool CFPALIAJIMM { get; set; }
	public ulong OIEBHCBJDLI { get; set; }
	public uint CEGDGHDEEIC { get; set; }
	public List<AvatarSkillData> DIJMAMJCCKK { get; }
	public bool EADOEJMPKGB { get; set; }
	public EPreparationTimerType PMGCDJLOLPJ { get; set; }
	public bool AJKANIJKFNA { get; }
	public bool DPLGJPGMANA { get; }
	public bool HJGFKAJHOEL { get; }
	public bool GNMHJBGCCLG { get; set; }
	public CharacterController FDCAPBDHFDK { get; }
	public bool CDEDHAKNHJF { get; set; }
	public bool GDNEGAMLNKA { get; set; }
	public uint IFICHGGDLIL { get; set; }
	public bool MDILNCDBFJM { get; set; }
	public bool MIAMMHLEDIH { get; set; }
	public uint ACGHIHBNKPM { get; set; }
	public bool NCEBNIKBNAE { get; set; }
	public bool HFKHMFGODAN { get; }
	public bool OPFCAOCKHBL { get; set; }
	public bool MGPBPPLGHKM { get; set; }
	public bool NJHOKBPBCHP { get; set; }
	public bool FEIOLKKFPKH { get; set; }
	public bool BGLACADMBNC { get; }
	public bool ECBFNJPNADI { get; }
	public AvatarEffect.EPlayerLastKillState EGKEPMGKDMF { get; set; }
	public bool MBEKIMIAFFB { get; set; }
	public bool MMBJJCICFGK { get; set; }
	public bool IPCGDDOJNHE { get; set; }
	public uint HOBANOMKKJI { get; set; }
	public string CBOJKEDLNJA { get; set; }
	public bool FGGCKJGFEIG { get; set; }
	private Queue<float> GKELKFMPDAA { get; }
	public bool BPMKLCNJNGE { get; set; }
	public EDuoEmoteStage OKOPPAEMPKI { get; set; }
	public uint GBOLIHHEJOG { get; }
	public uint BPMAEEJNNED { get; }
	public bool GKFMGMHBIAD { get; }
	public uint OJKFFJKBIEH { get; set; }
	public uint IFJDLBNPCDG { get; set; }
	protected Quaternion ANNHCMNJILB { get; set; }
	protected Quaternion DBBOGAIODHD { get; set; }
	public bool EBGMABLIHCJ { get; set; }
	public bool GFOJLPEPOOD { get; set; }
	public bool PKJLHNLGMNI { get; set; }
	public bool HJAIBCNEIPG { get; }
	public HashSet<int> HFAFDKLGACM { get; }
	public bool PPDAACGJMFJ { get; }
	public float OHIGMPLEFJD { get; }
	public EAimAssist LKAPFBEIIIB { get; }
	public bool EMPGMFELODH { get; }
	public bool GPOGMJKGLPG { get; }
	public bool GEBKGGLGGNL { get; }
	public bool LMKNOPDILOC { get; }
	public bool BKFALNLEMKL { get; }
	public bool FPDMGEGGLNA { get; }
	public FollowCamera FOPKHOOLGGD { get; set; }
	public virtual Collider IKKFOPILKEA { get; }
	public FKGMCMAFMLK FKGMCMAFMLK { get; }
	public NewPlayerAnimationSystemComponent KBIJGJGNGMD { get; }
	public AvatarManager JIIHBNLNNLO { get; }
	public IceWallMakerData BKHODDCLAIJ { get; }
	public PlayerAttributes OKBHMHKHEAM { get; }
	public bool ODCMOAHJKJN { get; set; }
	public bool FDCINHHACJO { get; set; }
	public Transform LNGNKJGNCPN { get; }
	public Transform FMEHLJBOBOI { get; }
	public Transform MIDFDBBCFAP { get; }
	public Transform GEFKJOLBMIC { get; }
	public Transform NACHLIKEGKJ { get; }
	public Transform OFMAAHKBENM { get; }
	public Transform KPECFICCIMO { get; }
	public Transform NCEAKPFOECO { get; }
	public NavMeshAgent GJDLJHDCBLK { get; }
	public NetworkPet BFCGOOIACAG { get; set; }
	public bool BPHNDDIAFIB { get; set; }
	public bool HPIAEBDCPHM { get; set; }
	public bool LKOCKKHPHHP { get; set; }
	public bool JEFBFHBEBLC { get; set; }
	public bool CKGFMFCLFDF { get; set; }
	public uint MLMHNEGGFKG { get; set; }
	public float GKBPOPKICDD { get; set; }
	public Vector3 EAEBKOFEBLC { get; set; }
	public bool BHGMEEKDFNC { get; }
	public virtual bool HBNJGJLGAAK { get; }
	public bool DEDCOLFEFFC { get; }
	public bool FNNBICPOPAA { get; }
	public bool HNFKIAMONDI { get; }
	public bool DPBHHHKGLAN { get; }
	public bool BEEJFLHOHHE { get; set; }
	public Player.CEIIKFIIFHB BOGLMJBGHGD { get; }
	public EntityInfo NBDDFJINAEO { get; }
	public Player.JILFIOFILDJ MCHNLOEIBKN { get; }
	public EntityInfo PEKLIGIPHKC { get; }
	public bool BGNHHMENFJO { get; }
	public bool HEJGNIBIMMD { get; }
	public bool NPLLBJPMGAE { get; }
	public bool AELFPFIPMMO { get; }
	public bool BMIGDMJFPGG { get; }
	public bool IHDBGKDCNKG { get; }
	public bool FBBEAGLDBGO { get; }
	public bool DHCAHAMEGMO { get; }
	public bool OJBJCGKIOOE { get; }
	public bool ACNAGIJGCIF { get; }
	public bool MNDFMCHNCPB { get; }
	public bool CDFMBDGIOPN { get; }
	public bool MINFBCAMICH { get; }
	public bool OEFMBDOMKIA { get; }
	public bool LHDGEMNHCNC { get; }
	public bool FCNIDNGKALH { get; }
	public LevelGrapplingHook PCJADJDCIHF { get; set; }
	public int CCGNCBAJHOH { get; set; }
	public float HEGPIOPCJHP { get; set; }
	public bool NEPDEGGAJOI { get; set; }
	public LevelSwingSpider JEAOKPPEGIB { get; set; }
	public bool DEILAMICFEH { get; }
	public bool LOGGAOCMGNH { get; set; }
	public bool IMCJDJJEDPM { get; set; }
	public bool PIOOLLLBPHN { get; set; }
	public bool OBPCEEAAMKI { get; set; }
	public bool KFPBKDEKKHH { get; set; }
	public bool PLEEINGBLIB { get; set; }
	public bool LMCHEENFNAG { get; set; }
	public bool PCKLAEGFCCO { get; set; }
	public bool AMOIMCEDGDL { get; }
	public bool CFLJACIPDDD { get; }
	public bool NDHDOLGCNEH { get; set; }
	public bool LEABIBIJPDM { get; }
	public bool KAKPKIIHMPA { get; }
	public bool CMOCHOEJOIG { get; set; }
	public bool JOALGJFIMKC { get; set; }
	public bool JFKDPDPLOOO { get; set; }
	public bool KAFBFMFPGDP { get; set; }
	public LevelChair LLBNBFHKGLP { get; }
	public LevelSeesaw MIHNJPFCKCH { get; }
	public int HDNJPNADLAP { get; }
	public bool EMGGNMEONAP { get; }
	public int ONKHPGPACLM { get; }
	public AnimationID LBFENJCBNGD { get; }
	public bool NJLOHCFGFKI { get; }
	public Transform CCJNPBAGMDC { get; }
	public Transform PENMGADLBDH { get; }
	public Transform PGGHMGELOAF { get; }
	public Transform NNDBEOFAINM { get; }
	public Transform JFODHDNIBMO { get; }
	public Transform OFGDOGNNJOM { get; }
	public Transform MHLMPDJNKCJ { get; }
	public Transform LBCJMMLBMFF { get; }
	public Transform AOCBNFDHCLK { get; }
	public Transform AOKAMBCBHMC { get; }
	public bool NICBFFDEKGC { get; }
	public bool MNBIKPOBLBH { get; }
	public bool LDBDPKJLEMF { get; }
	public bool IJOLBBFAEFD { get; }
	public bool LOEGPFBEMHE { get; }
	public bool AOHKFLAABIH { get; }
	public bool LIKCHBCOIIB { get; }
	public bool LPBKOBHMIEO { get; }
	public bool IGPNMPOBOGA { get; }
	public bool GPNDIHCACPN { get; }
	public bool NHMGPJMFKED { get; }
	public bool MOBNCJBBBDH { get; }
	public bool ADMDPEKFLMF { get; }
	public bool GOPKLFCGJHO { get; }
	public bool EFOKLOPPJFL { get; }
	public bool FEOHLAMIJCF { get; }
	public bool ABOPLKBJOPB { get; set; }
	public bool JNLPIEELOHF { get; }
	public bool LBFIKJGEMKK { get; }
	public bool MDNDFDLELCD { get; set; }
	public bool PKAIFNJNLMD { get; }
	public bool FGFPGBALPAH { get; }
	public bool JOFLKCEEKHM { get; set; }
	public List<GJGHHDOCGBM> DPBEGJBEGPO { get; }
	public bool KNEAPHHHEJH { get; set; }
	public bool FMACBCGBNCE { get; set; }
	public CapsuleHuman MLJIBIHDFND { get; }
	public List<CapsuleCollider> BMNOCGOBMPL { get; }
	public LevelLockBountyVehicle KOBCPGAMMHA { get; }
	public LevelTeamGatherPoint IMCOBIEPGAJ { get; }
	public LevelBountyBox OPHGLHKNOBE { get; }
	public LevelWeRunBox ALNPGJLPINE { get; }
	public LevelTriggerHumanTire PACKIIFBPMN { get; }
	public LMKOFLDAPDC LMKOFLDAPDC { get; }
	public Player.COGAFBDFOMJ KCLIHCNFILK { get; set; }
	public uint PFACJNNEKFP { get; set; }
	public BadgeInfoInGame ENCOAIEFAAI { get; set; }
	public JIGDCKPCMFL CIBGELBLHHC { get; set; }
	public JIGDCKPCMFL OLHKFNHGGDN { get; set; }
	public MBPKCJJNBOL CGBMBFJGFCI { get; set; }
	public GFKLEBHDMNP CMNGJOBMIDO { get; set; }
	public float FBLCJOPPGCF { get; set; }
	public float GIIPMJDCHDH { get; set; }
	public float PLLJAGJLMJD { get; set; }
	public float OEJINDJINKP { get; set; }
	public bool PCLDGJGGOJL { get; set; }
	public bool DGIPPAIOGJN { get; }
	public bool GHECIIFGFED { get; set; }
	public byte OMCGFDIJDKD { get; set; }
	public uint DNLIPFEHCFC { get; }
	public bool CEAAFECOLKH { get; }
	public LEIDHOPHNBO EKIMNDPJNGF { set; }
	public ResourceID NKDLHAMKPND { get; }
	public ResourceID FOGPALCBIIG { get; }
	public ResourceID NBGEJDCNHOK { get; set; }
	public ResourceID MOMNIPJLPLG { get; set; }
	public ResourceID ODHFEOIGFLG { get; set; }
	public ResourceID HAJKIBNGMMF { get; set; }
	public SkyboardData PPNHHIIEFMI { get; set; }
	public FlightData NKCHLHGONBN { get; set; }
	public bool JICFFAAFCDI { get; }
	public FlightData CBALCPIIJFJ { get; set; }
	public PlayerAudioComponent IFDGEJJICMI { get; }
	public Parachute PPPJJKLPCCP { get; }
	public bool MOPMCDMOFPE { get; }
	public Flight AHFLIBOIKCI { get; }
	public Dictionary<int, ResourceID> KBFHKMADOBC { get; }
	public Player.PBCEEDHGGOF OFIEOOCENNB { get; set; }
	public LCNFDJLBFAD CGKGDHOCHPM { get; set; }
	public GELGJDDLGMN CJLMOHPCKOM { get; set; }
	public bool CBEKDONJBFA { get; set; }
	public bool POCOAMEOBNL { get; set; }
	public JNHPMNJDKEN AKFKKAECLBE { get; }
	public JNHPMNJDKEN CFAKHMDDONM { get; }
	public FDAJGPHKDCE FLBNHDILJHD { get; set; }
	public Vector3 DGOPGIGOALL { get; }
	public Vector3 EKBPANAKDPK { get; }
	public bool ABIMBKCLNMN { get; }
	public BaseLevelObject IFIBDCNLOND { get; }
	public bool GMCBMFPILMC { get; set; }
	public bool JDCJHEICKKJ { get; }
	public bool MJKKIPLAOEM { get; }
	public bool JGLALCAKPEM { get; set; }
	public bool PJCKAKFLHDJ { get; set; }
	public bool LBFDFLOLMME { get; }
	public bool BNCOAOMOOIO { get; }
	public bool CPJPKAOGCMF { get; }
	public bool NKDAJPMNCNC { get; }
	public bool HLCPNCHBALN { get; }
	public bool NOIPCGCFHDG { get; }
	public float IAIBBDAHGKH { get; set; }
	public float KNDLNBJJCBK { get; set; }
	public bool LBCEIHIJILF { get; }
	public bool CBPCMCJBFHI { get; }
	public bool AIDIGHPEEMC { get; }
	public CheckBoxCrossHairTrigger LNONKKEPMHB { get; }
	public bool ANIPIMGIAOP { get; }
	public int IOPEGEAHLLI { get; }
	public Player DNBNNJBNHOJ { get; }
	public bool GODDFDGMPJG { get; set; }
	public int JEIHFAIPOCH { get; }
	public bool LEHLBDOIHGL { get; set; }
	public virtual BaseProfileInfo OLICPHADKIK { get; }
	private Dictionary<GameObject, Transform> LBBDKLKBJGP { get; }
	public bool JPMGMEJMMAH { get; set; }
	public float JLBPOMCEKKH { get; set; }
	public float FHFJELGLNPF { get; set; }
	public bool LGEPHNPDDGG { get; }
	public float ILPHADNDMNC { get; }
	public float NNNGCAHCCEF { get; }
	public float JBKGIGHJMCK { get; }
	public override bool DAHBOABJLAI { get; }
	public bool NJNDKCDKGHI { get; }
	public bool FBPCIALFHHC { get; }
	public override bool APDDBBOIFFM { get; }
	public int CEMLCGAKNHD { get; }
	public bool IHOMPKDJGBO { get; }
	protected Dictionary<byte, uint> LJHBECPJOPH { get; }
	protected List<MHHNLEJBAJL> DOHEOBDMPHP { get; }
	private HashSet<string> CKLGJEFIKPM { get; }
	private Dictionary<byte, Dictionary<byte, byte>> JNFDFCINNLN { get; }
	private Dictionary<byte, Dictionary<byte, byte>> KDIFFBDHIJL { get; }
	public int AJLNIFHCEAH { get; }
	public int EOBNLHCIAGK { get; }
	public int NILKECOLDPN { get; }
	public int GMNCMOFEFAE { get; }
	public ushort HBNOKEEAPIG { get; }
	public bool GAJFKEPLGGC { get; set; }
	public ushort NCPIKJNBAAM { get; set; }
	public ushort IMOFACBJIGE { get; set; }
	public float GPBLKGBJPFH { get; set; }
	public float AKIOKPCPAAP { get; set; }
	public bool NGDOMIIGHNK { get; set; }
	public bool BACEOIBNDCL { get; set; }
	public int JLIBAMEEEHE { get; set; }
	public int LCFKPMNAKMB { get; set; }
	public int CICKFGMOJKJ { get; set; }
	public int HPPALOGCFOM { get; set; }
	public bool PFBGDJGCGEE { get; }
	public bool NDFJDNNPHGA { get; set; }
	public bool HKHOMIKBJLP { get; set; }
	public bool CKKDCDEOAIJ { get; set; }
	public bool AGKNNPLMJBN { get; set; }
	public bool DDDAIINHMEH { get; }
	public PPHDIINADFA HGAAOPNNHBN { get; set; }
	public List<OOADMBAGAPO> FBJIECAJDFC { get; }
	public bool POFKMMIMGCP { get; }
	public bool AMHKDLAIGOP { get; set; }
	public ArcGenerator JJPLJNMAANG { get; }
	public BezierSlide OJPAKGLLMNL { get; }
	public float IOMHLAHKGCL { get; }
	private Vector3 FELOBDEPAMH { get; }
	private Vector3 NJIBNPBOIIN { get; set; }
	private Vector3 NMLFDAKLJLD { get; set; }
	private bool NLOFCKKDFNJ { get; set; }
	private AGDIHBBHIPH OKDIJBPFFNN { get; }
	public bool PGNANBDMAJB { get; }
	public EAvatarModelIngameType GAKKCEOJNHP { get; set; }
	public EAvatarModelIngameType AILLGDMLGOH { get; set; }
	public EAvatarModelIngameType BMBOLGPALOM { get; }
	public AvatarTransformData NMAPOEOPDKK { get; }
	public bool CODNIMNFJKH { get; }
	public uint FBHPLNOHDNJ { get; set; }
	public PVEEnergyBallManager LHNNEJLJCCA { get; set; }
	public Player JLIKFDIKGMM { get; }
	public Player OOFACFDCDLD { get; }
	public bool EIFEHBJINOA { get; }
	public bool DNLDHJGEAOB { get; }
	public bool MDBIHAMOHBJ { get; }
	public Player FKJFHHJBGOI { get; }
	private static float MLFFLIDHAKJ { get; }
	private static float LFGENIKKAGJ { get; }
	public bool NFDGIAOLADC { get; }
	public float AJBMJMPKFLJ { get; }
	public bool DCNEJBIJOKK { get; }
	public bool GAMAOGNCJFL { get; }
	public ClimbingTrigger HPMBMBJHOND { get; }
	private static float NHIKCJBJFLM { get; }
	private float PLBBMJGEOLB { get; }
	private float KCLMHFBGLHP { get; }
	public List<Collider> EFPNFFMPJDJ { get; }
	public float GNFMMNBPOIA { get; set; }
	public Vector3 CPHFIJPCPFM { get; set; }
	private Dictionary<HMGPJFPFGNN, Player.MHFFDELDCJF> NMMIEBLJGIM { get; }
	public bool HMEKMBKLMCI { get; }
	public bool HIGKLJHINIG { get; }
	public bool BAJJCBMNCPE { get; }
	public bool HCNNAFMDILJ { get; }
	public byte NNDAAHBFGON { get; set; }
	public bool AGNGMAHJAIM { get; set; }
	public Action<bool> ALJBGFOEINE { get; set; }
	public uint DAPGJECACLF { get; set; }
	public bool ENBHDEHFALF { get; }
	public bool BIMOIAACADB { get; }
	public LLKBKJNHFAO JNIDJKFMNCF { get; }
	public LJFBECKELBP PFHGNIOBKNE { get; }
	public bool EFCPGPGDKNB { get; }
	public bool NFJHEHNOLIF { get; }
	public bool KBGCEBFMJLJ { get; }
	public bool CFBNFLMDHGC { get; set; }
	public bool LPLFLEGPHCN { get; }
	public bool IJIGLCINKEF { get; }
	public bool GADMHCHCNAL { get; }
	public bool JOBHKFACOOP { get; }
	public bool PBNGNLCKOEF { get; set; }
	public bool EIBLFCEJOBL { get; }
	public byte KHMJDOCNCPH { get; }
	public bool KEMKNAHMKBL { get; }
	public int JLCMLFODBAO { get; }
	public FKPEAAGBOAH BHEOKBMJLME { get; set; }
	public bool JMCPBBEDFFI { get; }
	public bool IGKFAJKBNON { get; }
	public FoldWingConfigData ICBPGKGDLEJ { get; }
	private bool PIHICHKDCDH { get; }
	public bool KLOBAFDLAMO { get; set; }
	internal bool BONKMLLDFMF { get; }
	public static uint LEOCNNCCDPO { get; }
	public HMGPJFPFGNN FGIDFGDAIGA { get; }
	public HMGPJFPFGNN LOJFIBFPPOC { get; }
	public EBLOHCPPINK CALFNPEKMGB { get; }
	private EBLOHCPPINK KLGDOEMCMNI { get; }
	public bool PPAOKCOOCAK { get; }
	public bool NFGKFAFGDDM { get; }
	public bool EFCPHJLCMAJ { get; }
	public bool DKOJHMCFHCN { get; }
	public bool ENEDGAEIKFF { get; }
	public Football HOCENCNLKOP { get; }
	public float OMBOBDCOCOM { get; }
	public bool IDIBAJNPJFJ { get; }
	public FootstepMaterial OOBPHKIHCME { get; }
	public Player_FPPModel IINAFBGBJCM { get; }
	public bool LCDICKLFJGN { get; }
	public LevelDWShield JHKGDKLNEFD { get; set; }
	public int IGDPGEKAGCH { get; }
	public int EDFJAADMCPC { get; }
	public int EIDLHLHMAJH { get; }
	public float EPJEOOPNAOC { get; }
	public bool ADBDMGIBFKF { get; }
	public bool BAOLCLBBHDH { get; }
	public bool LOBNMKFMOJO { get; }
	public bool HKKBEFIMAJP { get; }
	public HAPMOBIHENP GPLGEHDPIAB { get; }
	public bool DDPCOFOJIBO { get; }
	public JNHPMNJDKEN LJOFGLBJCFB { get; }
	public bool KCOMPGHPHAA { get; }
	public BBGDNKOJHBG MBPENIMEFKO { get; }
	public LevelObjectJSGhost EOCCKLAHDKI { get; }
	public OPKDDPLAMAK OFJGPNIAFDB { get; }
	public HMGPJFPFGNN NANCGPFBLLI { get; }
	public FoldWingConfigData FBBCPKDHNCE { get; }
	public uint AHPIADLMDGC { get; }
	public JKPEGOAABAN HGOCHKNAKBA { get; set; }
	public bool POJMIOHPJLH { get; set; }
	public bool MIOFLNJOHME { get; }
	public IOLFNNCNHNJ JDHJEDDFMOJ { get; }
	public int CCNLCGLEJEL { get; }
	public bool BHHAAEIJECD { get; }
	public bool OFBACLGNMFD { get; }
	public bool LJEKKJLLGLF { get; }
	public bool GDKBMNFGGON { get; set; }
	public bool NHFCJENLGOK { get; set; }
	public bool ELKKIMJBEAA { get; }
	public bool EHLGLDLODDL { get; }
	public uint DBJKJLEOCFK { get; }
	public uint DKKONINEMDJ { get; }
	public uint MMGIFLDIPPF { get; }
	public bool OBDLPFGBIKK { get; }
	public bool DPPLAEGFCFG { get; }
	public bool AHGCMFEDHOG { get; }
	public bool AOPJLEDJJIM { get; }
	public bool DGAENPPEFDH { get; }
	public Player JLAOOIIMBGE { get; set; }
	public float PKDIDPEBPGH { get; set; }
	public float DAJOBLKCMOG { get; }
	public float PDPMPPCBEKF { get; set; }
	public float GNMBGCKGIIM { get; }
	public float HPDJPEOLOEA { get; set; }
	public float ALJCOGBAPLF { get; }
	public float KLHLGFNONKJ { get; set; }
	public float EIFGIAJOJMI { get; }
	public bool IEFLFENAMIC { get; }
	public bool OJNKOBHDKME { get; }
	public FCLIMEBAODL MAEHGJAPKJG { get; }
	public bool JDFJLCMKJCN { get; }
	public bool ALHHOCIIDGD { get; }
	public uint MOBNFLGGEEA { get; }
	public Vector3 FGCBMNMPAPE { get; }
	public bool LGDGMKMCMNP { get; }
	public bool CDGOEIPMPDA { get; }
	public bool BKAHFCGNNDC { get; set; }
	public bool NAIEPGEBBNC { get; set; }
	public float MCEFKGKLPPG { get; set; }
	public bool CGJNLKAMJKI { get; }
	public Player.DLELIGPICPB DMLPMLACFFA { get; }
	protected float JEKMHIMBEPF { get; }
	protected float CFPNMKMENGO { get; }
	public Vector3 LDCLIJBCEHD { get; }
	public bool NLDEJDHNFIK { get; }
	public bool OLDILLPKIMB { get; set; }
	public bool IHHGNBGIBIF { get; set; }
	public int NHPCKJECEIP { get; set; }
	public int KPHGGGLKECP { get; set; }
	public uint IIPMMAHNPKJ { get; }
	public int FGNFDKBJJNI { get; }
	public int APKPCOKLKON { get; }
	public int DBFCCJFFION { get; set; }
	public int FFFGMGLHAIN { get; set; }
	public int DNBBKDPHBBH { get; }
	public int KGHFLKJDHDE { get; set; }
	public int DHOMFLEBCDF { get; set; }
	public int LMENJIEEJNP { get; set; }
	public bool PHDGKAAPCBE { get; }
	public uint HNIIMMFHKJE { get; }
	public int IMMIFCCFFOE { get; set; }
	public int BFIPDAFLNCP { get; }
	public int JFMOHIOCPGI { get; }
	public int LDFHIECGJPG { get; }
	public bool AGJCFDNCJDN { get; }
	public int GNDMHGIPDHP { get; }
	public bool PCHFHFEFJCD { get; }
	public int BEHLMAENIFN { get; }
	public uint CKKGMJGEECB { get; }
	public bool GLFLIFAHMMF { get; }
	public uint PMIOEHPFCFM { get; }
	public int MEKNFPEDGOB { get; }
	public float DEBEDEDICCD { get; }
	public int HJKCIBOCCNI { get; }
	public int BNJJKFFIIHK { get; set; }
	public int MBJFAFOCAOJ { get; }
	public int MKBKLKONIJC { get; }
	public int BDONLDNFJOJ { get; }
	public uint KLKJBKDNGIB { get; }
	public bool EEEAJDDPMKF { get; }
	public int GOFIPFFBFCG { get; }
	public int LMDBKHIFIKE { get; }
	public float DKMIAPFHEJH { get; }
	public int GBLFFBFNAHP { get; }
	public PNCFBPGPEPL MAABGMINFDO { get; }
	public int FBEJHHAHNAE { get; }
	public bool JKJHJFIHIEI { get; }
	public bool CDCEMELOMAL { get; }
	public int NBCMDBFBAPD { get; }
	public int HFFGGIAKLNB { get; }
	public int HKNAHCPIMHH { get; }
	public byte ABEJFKJODCK { get; }
	public int OFKFGEMNNGH { get; }
	public int IMKNDEDCBFM { get; }
	public uint IJKIDMEGKAA { get; }
	public bool KBDJPMHMIDE { get; set; }
	public int FJFFOKDBNCL { get; }
	public int KDLHBOFGLBB { get; }
	public int ODJBJIGJIKK { get; }
	public bool EKNLGOCHNBB { get; }
	public int MMBHJOJKONF { get; }
	public uint BJMLFNHDIDJ { get; }
	public int GGFKGIPHAIF { get; }
	public uint OOPOFMJAKBB { get; }
	public int GOAIGGAGCCL { get; }
	public uint BKFOABCGANC { get; }
	public bool HNAPKBHOCAN { get; }
	public int GENJCACHFBE { get; }
	public uint CMMONMJJNKP { get; }
	public uint ABMOPJDNCPM { get; }
	public byte NFIIGBLPCLL { get; }
	public bool AAEMKHHAIDN { get; }
	public byte AMIBBPODGLM { get; }
	public int BJOLBKNPHPM { get; }
	public byte AIMLHALIDDB { get; }
	public int IGKMELODDLJ { get; }
	public uint HDGEAMPMGJM { get; }
	public int KPEIBJEJLDD { get; }
	public float JICDIEPKDFC { get; }
	public uint HAPDGKLGHNN { get; }
	public uint KIDMAJPMBCA { get; }
	public float MJJFKBLCNKD { get; }
	public float DANMOEINGEA { get; }
	public uint LFLADHMCCGM { get; }
	public int EPGPFEHIHBJ { get; }
	public float DFFCFBEPLLI { get; }
	public uint LLBHGNKEJAN { get; }
	public bool NOCCEDIPDGD { get; }
	public int KFEKJPEHAMA { get; }
	public float FNIAMIECFMD { get; }
	public bool BDGHIAMIMDK { get; }
	public byte MAPMGLHMJCF { get; }
	public byte CEALKBGPCCF { get; }
	public byte GMIIFHGGCPP { get; }
	public JDCPPEDBDFA KEFOKAFDPAG { get; }
	public int LBEJGNGJJAB { get; }
	public bool IMNADFEOIAD { get; }
	public byte OAPDBHCCMHG { get; }
	public bool CEAEIHHHNCI { get; }
	public uint HFJKLGGCANF { get; }
	public uint CNLABLJHEJC { get; }
	public uint HNPLFEHJAEN { get; }
	public float MOCFGHIKOGF { get; }
	public bool DKMEOLPOHOF { set; }
	public int AJLGCJENMML { get; }
	public uint FOCFDLLCFIC { get; }
	public uint BHNCMGNKIMH { get; }
	public bool EMBAADKEIEE { get; }
	public bool GKPMLDBGCOG { get; set; }
	public float JPPJNMDGGNN { get; }
	public int JPHOIIFHAKD { get; }
	public int PJBCEBDAAJM { get; }
	public bool CBGEHNCGPLG { get; }
	public bool DHOFPIIDPNB { get; }
	public bool AAAHDNECEEA { get; }
	public byte HMHGLEMKDCD { get; set; }
	public byte BMBCGAGEJMM { get; }
	public int LFENABBBAPG { get; }
	public byte POJJGGIDEPH { get; }
	public ushort JBILNGHELGE { get; }
	public byte GDCIANGEBLM { get; }
	public byte IDHFOMIBLMG { get; }
	public bool NLIKACMJCFB { get; }
	public bool DCHADPAMPGC { get; }
	public byte MJKEAOHENOL { get; }
	public byte ALIICHBPCLI { get; }
	public ushort EBBPDPALAJE { get; }
	public byte EINBEEOAOLF { get; }
	public byte JGMCMBGAMBN { get; }
	public uint AMGHIHLCPMI { get; }
	public byte LIEOHJICEKI { get; }
	public uint EOJJFLPPOCE { get; }
	public int BAADMMLEBIH { get; }
	public uint GMOAMOJKLDJ { get; }
	public uint HOJGIBOAOOH { get; }
	public bool DOADIMFEEJH { get; }
	public uint KCNAFEFEFIG { get; }
	public uint IGCGFIPGPOH { get; }
	public uint EJHBMLEKGOA { get; }
	public uint PHFLLLGBAMF { get; }
	public uint DPAAAELPCKC { get; }
	public bool PICHEEFPDIA { get; }
	public ulong HEKINMBPPGD { get; }
	public bool ODHOPMNNJPD { get; }
	public bool MFKKFFNEILD { get; }
	public bool FAMBBHCMKHG { get; }
	public int FEBKLKLDLGJ { get; }
	public uint OBAOGJIHPPE { get; }
	public bool DIMLGJGNLOI { get; }
	public bool HOPPOLAIKFN { get; set; }
	public bool OMGBCJLKHFI { get; }
	public bool PLALDLLAOCE { get; }
	public bool GHAOEOFPBFK { get; set; }
	public int HIAEHIEOOAI { get; set; }
	public Vector3 CFEEDDELPAJ { get; set; }
	public Vector3 DCOJJGCMHCE { get; set; }
	public Vector3 JLOEBKMGJLC { get; set; }
	public bool NFIEEKHMBBI { get; }
	public uint DFMJEBLFNDN { get; }
	public uint BOJIDCMEHHJ { get; }
	public int BGNEMOLBKJC { get; }
	public uint LDPHODOENPD { get; }
	public float FKABKFMLDLM { get; }
	public bool GCFPNCGKBGE { get; }
	public bool LCFKPBDDFNF { get; }
	public bool HGDJKGKHLIG { get; }
	public uint LJEFOKMCIMN { get; }
	public bool BEPGJJPAKDH { get; }
	public float MCOILOJPGGC { get; }
	public bool DCGEOHKGKMB { get; set; }
	public virtual bool NNMLKLBDMLB { get; }
	public float PLNLBFGEINA { get; set; }
	public uint NENKMPNCGDK { get; set; }
	public bool OJNKAPGLBDD { get; set; }
	public uint NBDHLLPFNKI { get; }
	private List<uint> HNLAMCDEEEE { get; }
	public bool GFJMBHEIJGI { get; }
	public bool LNBPGEOHCNG { get; }
	public bool ACGBHMACAGL { get; }
	public bool DAIBFGHCGDN { get; }
	public VehicleDriverCameraTarget EHPOPLNEICA { get; }
	protected NAALCLJBNEO NAALCLJBNEO { get; set; }
	public bool MNNJECCNOBC { get; }
	public bool BHNNHINDHHL { get; }
	public bool DFPPLHEKOAJ { get; }
	public bool HLFJHAFMHAM { get; set; }
	public bool JEHAEGJMKHI { get; }
	public bool PKAMHJECMCK { get; }
	public GDODLOEFMDO INJHJNLHBNI { get; }
	public bool NMHODFCJAPH { get; }
	public bool DPFNNELHGOP { get; }
	public bool HDBDFBCDEDB { get; }
	public float OADONCDLAPD { get; set; }
	public bool DIFDABFGHEO { get; set; }
	public Transform FFBHIFIADPJ { get; }
	public Transform KEBOBGGMIHD { get; }
	public Transform ABNEIJLLACG { get; }
	public Transform GEMENLHJJIA { get; }
	public Transform BDKEINIFNFI { get; }
	public Transform HGNHAHKDJLP { get; }
	public Transform DHKPGNOFOGA { get; }
	public Transform NDEIBPKAAEK { get; }
	public Transform FBJODDNBLNN { get; }
	public uint CPDNLPAJAOG { get; }
	public bool GAHINBHCLAH { get; }
	public Player.MKEPIHCHMJF AOBEDFOLFIO { get; set; }
	public List<uint> ADOPOAICJIF { get; }
	public EJEADKJFAFG NEIBCFLIHMH { get; }
	public bool LJFLLFCPNIB { get; }
	public bool PCNPOOMHFLA { get; }
	private bool LEPGNPPGGLP { get; }
	public bool DMKOHLKJDPB { get; }
	private bool PKFJEKDHPPL { get; }
	public bool NNFNFNGFKLC { get; }
	private bool HDJJACJICNB { get; }
	public bool HJIGLBCDNJP { get; }
	public bool FHPCDDFCOKC { get; }
	public uint FLKBGJAEDFF { get; set; }
	public HMGPJFPFGNN FHKHEEBBICO { get; }
	public byte IGBJAOBDLPI { get; }
	public OAMOOFPNMCH CDHGFHMHELO { get; }
	public bool CNKGNDFKCIG { get; }
	public Transform JLDFALMPODA { get; }
	public bool BEKBBMPJLMB { get; }
	public MPMNEEGFDPD KGLHJONJOAD { get; }
	public float AIAIEBBBCKE { get; set; }
	public uint PMLIDOJHOAE { get; set; }
	public uint NFHLCACEKBE { get; }
	public UGCCustomPlayer MMGABHEMIOC { get; set; }
	public bool PLAGDBHAOBJ { get; set; }
	public bool CMBJPCMGJJJ { get; set; }
	public bool IGNIGDJNAKB { get; set; }
	public bool PDGGIDJFFHH { get; set; }
	public bool FHMAMOOIGEG { get; set; }
	public virtual UGCCameraConfigRepItem PIJIHGIINCK { get; set; }
	public virtual UGCBasicCameraEntity JHIDFOJCDMN { get; set; }
	public virtual int NMBFGPDBGJJ { get; }
	public virtual UGCFactionRepItem ACDAEHGNAOG { get; set; }
	public virtual UGCTeamRepItem HMBLBIAKGCP { get; set; }
	public bool NPAMJLGIKCO { get; }
	public bool NNMLEHADPEH { get; }
	public Player.FDPFGOFGNMI BFPNNJAKENF { get; }
	public Player.FDPFGOFGNMI MBCBNOMEECL { get; }
	public Player.FDPFGOFGNMI AIFICPEKMNL { get; }
	public Player.FDPFGOFGNMI JACHBCGOFBM { get; }
	public Player.FDPFGOFGNMI DIAOKFGGIAF { get; }
	public Player.FDPFGOFGNMI CKHCLILKAPB { get; }
	public Player.FDPFGOFGNMI FAPAMEIPEKP { get; }
	public Player.FDPFGOFGNMI BBILABJMOBA { get; }
	public Player.FDPFGOFGNMI PABFKMEFNGH { get; }
	public bool EANKAGIKKDA { get; }
	public IPRIDataPool CGIKBKNEFCF { get; }
	public UGCPlayerBridge CMAFKGDMDIM { get; set; }
	public UGCPlayerRepItem DPBCABNMGJJ { get; }
	public UGCPlayerBehaviorRepItem BIAPDJOPIKP { get; }
	protected MHHIFCNPGNC NGDFFJPMEBN { get; }
	public HashSet<uint> EGBBLEOGNBM { get; set; }
	private PLHPGKLDALK MKNPNIJBOLP { get; }
	public static int BBGDGMOLGBL { get; }
	public bool HCLMFMAEONO { get; }
	public bool PDIBFFOLDAD { get; set; }
	public LevelScout DIIEDDOLPJF { get; }
	public bool DOKHABOOJGD { get; }
	public LevelScout.DLELIGPICPB JJOHLOLNODM { get; }

	// Methods

	// RVA: 0x5ADA2CC Offset: 0x5ADA2CC VA: 0x5ADA2CC
	protected void KHONPBFEEMH() { }

	// RVA: 0x5ADA748 Offset: 0x5ADA748 VA: 0x5ADA748
	private void POAIEPJAGGG(UMAData BHALEMFNGJN) { }

	// RVA: 0x5ADA848 Offset: 0x5ADA848 VA: 0x5ADA848
	private void AOHMHOIJNDO(UMAData BHALEMFNGJN) { }

	// RVA: 0x5ADB37C Offset: 0x5ADB37C VA: 0x5ADB37C
	private void LCBJJKIPCON() { }

	[CompilerGenerated]
	// RVA: 0x5ADB670 Offset: 0x5ADB670 VA: 0x5ADB670
	public bool get_IsAbsorbByBlackHoleBuffActive() { }

	[CompilerGenerated]
	// RVA: 0x5ADB678 Offset: 0x5ADB678 VA: 0x5ADB678
	private void MBFJBKHODDJ(bool JMBIHKHIHFF) { }

	// RVA: 0x5ADB680 Offset: 0x5ADB680 VA: 0x5ADB680
	public void ClearBuffAction() { }

	// RVA: 0x5ADCC8C Offset: 0x5ADCC8C VA: 0x5ADCC8C
	public uint GetPlayerActCommonShowVisualEffectUIDByBuffDataID(uint LMNDIIGKCPM) { }

	// RVA: 0x5ADCD48 Offset: 0x5ADCD48 VA: 0x5ADCD48
	private void BBPDKLKAPCH(HLKIGNNDNJO NMGCFHBFFHM, uint AHDLLFBIBIG) { }

	// RVA: 0x5ADD22C Offset: 0x5ADD22C VA: 0x5ADD22C
	private void LNGJDMKOPJP(HLKIGNNDNJO NMGCFHBFFHM, uint AHDLLFBIBIG) { }

	// RVA: 0x5ADD764 Offset: 0x5ADD764 VA: 0x5ADD764
	public static bool ShouldShowInfiniteReserveAmmo(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5ADD9BC Offset: 0x5ADD9BC VA: 0x5ADD9BC
	public bool TryGetFirstActiveCustomVisualEffectContext(HLKIGNNDNJO PMBCAOFODCL, out LEKBHAIDCAL BPPOPBGNCAJ) { }

	// RVA: 0x5ADDCE8 Offset: 0x5ADDCE8 VA: 0x5ADDCE8
	public void ProcessSyncedBuffActionClientShowEffect(KELCEKAHCHM PMLGBLJEDBK) { }

	// RVA: 0x5ADE334 Offset: 0x5ADE334 VA: 0x5ADE334
	private void GCMODAENIOF(KELCEKAHCHM MHOINGDMEHF) { }

	// RVA: 0x5ADE96C Offset: 0x5ADE96C VA: 0x5ADE96C
	private LEKBHAIDCAL AMEPDMAMANI(ALBPABEFGCD OCKCJJOPDKL, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5ADF41C Offset: 0x5ADF41C VA: 0x5ADF41C
	private static bool JDJNAAENGMO(INLJBPFLJLE DPCLBBLJBKN, out LEKBHAIDCAL JJENEIGENNF) { }

	// RVA: 0x5ADECB8 Offset: 0x5ADECB8 VA: 0x5ADECB8
	private void MMALEIGNDPG(KELCEKAHCHM MHOINGDMEHF, INLJBPFLJLE DPCLBBLJBKN, LEKBHAIDCAL PNABGDGNPJE) { }

	// RVA: 0x5AE9438 Offset: 0x5AE9438 VA: 0x5AE9438
	private void ABDHGJHIDAH(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5AE26D0 Offset: 0x5AE26D0 VA: 0x5AE26D0
	private void FAHBDEPAEIC(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5ADFE84 Offset: 0x5ADFE84 VA: 0x5ADFE84
	private void HAGOADIBFKF(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE) { }

	// RVA: 0x5AE9738 Offset: 0x5AE9738 VA: 0x5AE9738
	public void ProcessSyncedBuffActionFunction(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF5A0C Offset: 0x5AF5A0C VA: 0x5AF5A0C
	public ResourceID GetIceWallCreatorExtraVfxResId() { }

	// RVA: 0x5AF3F20 Offset: 0x5AF3F20 VA: 0x5AF3F20
	private void AFOBFKABKHN(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DCBJPELPMOH) { }

	// RVA: 0x5AF5194 Offset: 0x5AF5194 VA: 0x5AF5194
	private void GBKBLNMADFB(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DCBJPELPMOH) { }

	// RVA: 0x5AF5A64 Offset: 0x5AF5A64 VA: 0x5AF5A64
	private bool NGCFDEJLLMM(DGJHNGMHEAG BHALEMFNGJN, float MMAIICIGCAN, float KLIJCJHKBJH, float EPMJKPEKKAH) { }

	// RVA: 0x5AF4F74 Offset: 0x5AF4F74 VA: 0x5AF4F74
	private void MIBCDPAKNKE(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF1F50 Offset: 0x5AF1F50 VA: 0x5AF1F50
	private void DNGLJONNHKM(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DCBJPELPMOH) { }

	// RVA: 0x5AEDDFC Offset: 0x5AEDDFC VA: 0x5AEDDFC
	private void GMANGHOLIGP(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AEDF8C Offset: 0x5AEDF8C VA: 0x5AEDF8C
	private void HHGHPBFLCII(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AEA734 Offset: 0x5AEA734 VA: 0x5AEA734
	private void FGFOGDLOMPE(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AEA1A8 Offset: 0x5AEA1A8 VA: 0x5AEA1A8
	public void ProcessPlayerGiveDeltaSpeedScaleAction(ulong OGHCEKNFEME, ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE FAFEAIOJGOO) { }

	// RVA: 0x5AEA3D0 Offset: 0x5AEA3D0 VA: 0x5AEA3D0
	private void EAPFMFBIPOO(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE FAFEAIOJGOO) { }

	// RVA: 0x5AF2E7C Offset: 0x5AF2E7C VA: 0x5AF2E7C
	private void OJBPFBDJCIL(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE FAFEAIOJGOO) { }

	// RVA: 0x5AF6AEC Offset: 0x5AF6AEC VA: 0x5AF6AEC
	private void DMKLLKLEHPH() { }

	// RVA: 0x5ADC5C0 Offset: 0x5ADC5C0 VA: 0x5ADC5C0
	private void EGEPHKGIPEJ() { }

	// RVA: 0x5AEA9C0 Offset: 0x5AEA9C0 VA: 0x5AEA9C0
	private void NCFEDJNAJPF(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AEABE8 Offset: 0x5AEABE8 VA: 0x5AEABE8
	private void FEHBADBGLOL(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AEAD10 Offset: 0x5AEAD10 VA: 0x5AEAD10
	private void KANOHCMBLDE(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE EADEGEMLDLN) { }

	// RVA: 0x5AEB318 Offset: 0x5AEB318 VA: 0x5AEB318
	private void OHPCOCAIBBC() { }

	// RVA: 0x5AEB450 Offset: 0x5AEB450 VA: 0x5AEB450
	private static void COIPFALBLPF(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AEB804 Offset: 0x5AEB804 VA: 0x5AEB804
	private void DEGANOMLMBG(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AEB974 Offset: 0x5AEB974 VA: 0x5AEB974
	private void DNPICGMPGGP(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AEBAA4 Offset: 0x5AEBAA4 VA: 0x5AEBAA4
	private void NKOJBBLJAIA(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AEBCA0 Offset: 0x5AEBCA0 VA: 0x5AEBCA0
	private void MABDHFJAGCG(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AEBD44 Offset: 0x5AEBD44 VA: 0x5AEBD44
	private void MBJKMEGMNAJ(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AEBE54 Offset: 0x5AEBE54 VA: 0x5AEBE54
	private void PIHFCGAPMEK(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AEC090 Offset: 0x5AEC090 VA: 0x5AEC090
	private void PJPLCKJLMFA(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AEC414 Offset: 0x5AEC414 VA: 0x5AEC414
	private void ALJPNENOAML(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DCBJPELPMOH) { }

	// RVA: 0x5AEC904 Offset: 0x5AEC904 VA: 0x5AEC904
	private void MNMIMAECFON(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AECAB4 Offset: 0x5AECAB4 VA: 0x5AECAB4
	private void ONBKBKGDPFP(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AED368 Offset: 0x5AED368 VA: 0x5AED368
	private void MJBKPLBKBKH(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AED538 Offset: 0x5AED538 VA: 0x5AED538
	private void ENGIKMOLDLD(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AED69C Offset: 0x5AED69C VA: 0x5AED69C
	private void DCHBHIFJHCP(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AEDBB4 Offset: 0x5AEDBB4 VA: 0x5AEDBB4
	private void MADGCBJNMAP(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AF5354 Offset: 0x5AF5354 VA: 0x5AF5354
	private void IHHGFIMPJGE(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DCBJPELPMOH) { }

	// RVA: 0x5AF57D8 Offset: 0x5AF57D8 VA: 0x5AF57D8
	private void LOMGJAEGBCN(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DCBJPELPMOH) { }

	// RVA: 0x5AEE0F8 Offset: 0x5AEE0F8 VA: 0x5AEE0F8
	private void DOFIIPKHBLO(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AEED54 Offset: 0x5AEED54 VA: 0x5AEED54
	private void OCFJGNPHEKL(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AF8348 Offset: 0x5AF8348 VA: 0x5AF8348
	private static bool AMBCNDMIJAJ(Vector3 HKMJJOPPEPB) { }

	// RVA: 0x5AF7EBC Offset: 0x5AF7EBC VA: 0x5AF7EBC
	private void LENNNFNJACD(INLJBPFLJLE DPCLBBLJBKN, IList<int> EBGOHEANIOK) { }

	// RVA: 0x5AEE480 Offset: 0x5AEE480 VA: 0x5AEE480
	private void DDNGDIFJICL(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AF89B8 Offset: 0x5AF89B8 VA: 0x5AF89B8
	private bool OKENOOEDJDO(uint HDBIHGGBNJH) { }

	// RVA: 0x5AEF2FC Offset: 0x5AEF2FC VA: 0x5AEF2FC
	private void GJGNAFKBOJH(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AEF42C Offset: 0x5AEF42C VA: 0x5AEF42C
	private void JEEIOOKJBNH(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AEF6B0 Offset: 0x5AEF6B0 VA: 0x5AEF6B0
	private void BNLAJDBEANI(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AEF97C Offset: 0x5AEF97C VA: 0x5AEF97C
	public void ProcessPlayerGiveIceWallMakerSpeedScaleAction(ulong OGHCEKNFEME, ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AEFA84 Offset: 0x5AEFA84 VA: 0x5AEFA84
	public void ProcessAddPlayerWeaponDamageScaleAction(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE FAFEAIOJGOO) { }

	// RVA: 0x5AF8E54 Offset: 0x5AF8E54 VA: 0x5AF8E54
	private HashSet<int> KANPDPMKGCC(string BFAJABBLANA) { }

	// RVA: 0x5AF02D0 Offset: 0x5AF02D0 VA: 0x5AF02D0
	public void ProcessAddPlayerDmgIncreaseRatioAction(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE FAFEAIOJGOO) { }

	// RVA: 0x5AF042C Offset: 0x5AF042C VA: 0x5AF042C
	public void ProcessAddPlayerBeDmgIncreaseRatioAction(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE FAFEAIOJGOO) { }

	// RVA: 0x5AF087C Offset: 0x5AF087C VA: 0x5AF087C
	public void ProcessPlayerModifyBeHealRatioAction(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE FAFEAIOJGOO) { }

	// RVA: 0x5AF8FF8 Offset: 0x5AF8FF8 VA: 0x5AF8FF8
	public bool CheckDamageFromWeapon(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5AF3884 Offset: 0x5AF3884 VA: 0x5AF3884
	private void ADPCHCMPNGA(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF3AC4 Offset: 0x5AF3AC4 VA: 0x5AF3AC4
	private void PAAPMMJMFFJ(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF907C Offset: 0x5AF907C VA: 0x5AF907C
	public Vector3 GetBuffWeaponModelScale() { }

	// RVA: 0x5AF4094 Offset: 0x5AF4094 VA: 0x5AF4094
	private void EBMFKHFJPIN(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF4234 Offset: 0x5AF4234 VA: 0x5AF4234
	private void GGDOPDIFCHF(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5ADE524 Offset: 0x5ADE524 VA: 0x5ADE524
	public void ApplyBuffWeaponRangeVfxScale() { }

	// RVA: 0x5AF9200 Offset: 0x5AF9200 VA: 0x5AF9200
	private void EHJKBMNCCIF() { }

	// RVA: 0x5AF934C Offset: 0x5AF934C VA: 0x5AF934C
	private void PJGBHOKDNOB() { }

	// RVA: 0x5AF96F4 Offset: 0x5AF96F4 VA: 0x5AF96F4
	private void AKNOAEJNPCN(GEvent OHBLNJKFHNE) { }

	// RVA: 0x5ADC958 Offset: 0x5ADC958 VA: 0x5ADC958
	private void GMDNBONKKCA() { }

	// RVA: 0x5AF90E0 Offset: 0x5AF90E0 VA: 0x5AF90E0
	private void FDGIMHCPEOA(Vector3 MIKKIMGJLHB) { }

	// RVA: 0x5AF44FC Offset: 0x5AF44FC VA: 0x5AF44FC
	private void EHKNKBENAAL(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF9E38 Offset: 0x5AF9E38 VA: 0x5AF9E38
	private void HLIOFGPNLOK(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AFA120 Offset: 0x5AFA120 VA: 0x5AFA120
	public void ReplayPendingAdminAbuseShapeDeforms() { }

	// RVA: 0x5AF465C Offset: 0x5AF465C VA: 0x5AF465C
	private void KGNNJFNGBEI(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AFBFB8 Offset: 0x5AFBFB8 VA: 0x5AFBFB8
	private void IIDIAKMAEFF(float MIKKIMGJLHB) { }

	// RVA: 0x5AF4AF4 Offset: 0x5AF4AF4 VA: 0x5AF4AF4
	private void ALLDIDLODNE(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF4D34 Offset: 0x5AF4D34 VA: 0x5AF4D34
	private void OKAIIBDGJGI(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF3D04 Offset: 0x5AF3D04 VA: 0x5AF3D04
	private void OFEPFAKMDKN(ODNNEPANGHC FPAKIKGFGFF, ODCGOPGCDFF HJJLHJIGJOG) { }

	// RVA: 0x5AF49AC Offset: 0x5AF49AC VA: 0x5AF49AC
	private void KJHPLMAGGHH(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AEFFE8 Offset: 0x5AEFFE8 VA: 0x5AEFFE8
	public void ProcessInfiniteIceWallAction(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AFC160 Offset: 0x5AFC160 VA: 0x5AFC160
	private void OPEADMCALMC(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AF09E0 Offset: 0x5AF09E0 VA: 0x5AF09E0
	private void CCFIABDEBJJ(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AF0C28 Offset: 0x5AF0C28 VA: 0x5AF0C28
	private void NKCEBKHLCIF(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AF0DE4 Offset: 0x5AF0DE4 VA: 0x5AF0DE4
	private bool EDAJDDIPNLB(ODNNEPANGHC FPAKIKGFGFF, ref SafeReference<uint> DNFEBACKLBA) { }

	// RVA: 0x5AF2128 Offset: 0x5AF2128 VA: 0x5AF2128
	public void ProcessBuffEcaEnableShowAirdropWeaponMark(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF235C Offset: 0x5AF235C VA: 0x5AF235C
	public void ProcessBuffEcaAirdropCaptureSpeedUp(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF25BC Offset: 0x5AF25BC VA: 0x5AF25BC
	public void ProcessBuffEcaEnableRevivePointStore(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF283C Offset: 0x5AF283C VA: 0x5AF283C
	public void ProcessBuffEcaBuffDelayDestroyLoadoutScanner(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF2948 Offset: 0x5AF2948 VA: 0x5AF2948
	public void ProcessBuffEcaBuffUpgradeTacticShop(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF2AB4 Offset: 0x5AF2AB4 VA: 0x5AF2AB4
	public void ProcessBuffEcaTeamScan(ODNNEPANGHC FPAKIKGFGFF) { }

	// RVA: 0x5AF2C08 Offset: 0x5AF2C08 VA: 0x5AF2C08
	public void ProcessBuffEcaTeamReviveCardDiscount(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AF315C Offset: 0x5AF315C VA: 0x5AF315C
	public void ProcessBuffEcaRangedPlayerVfx(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AF3580 Offset: 0x5AF3580 VA: 0x5AF3580
	public void ProcessBuffEcaRangedPlayerCanXRayMe(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AECCBC Offset: 0x5AECCBC VA: 0x5AECCBC
	private void GFKLFMICHJM(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE84FC Offset: 0x5AE84FC VA: 0x5AE84FC
	private void IONALACBHBP(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AFD274 Offset: 0x5AFD274 VA: 0x5AFD274
	private void MOCLEACDEOD(uint MABNMDCDBOG) { }

	// RVA: 0x5AFD450 Offset: 0x5AFD450 VA: 0x5AFD450
	private void EHNJAMMABEG() { }

	// RVA: 0x5ADC9FC Offset: 0x5ADC9FC VA: 0x5ADC9FC
	private void FEHPJIGOAPO() { }

	// RVA: 0x5AE29A4 Offset: 0x5AE29A4 VA: 0x5AE29A4
	private void JPCGOMLKAPJ(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AFD77C Offset: 0x5AFD77C VA: 0x5AFD77C
	private void KEMGGABLMML() { }

	// RVA: 0x5AFD810 Offset: 0x5AFD810 VA: 0x5AFD810
	private void BHANIDMOMNC() { }

	// RVA: 0x5AFDAD0 Offset: 0x5AFDAD0 VA: 0x5AFDAD0
	private void KJIBHKPNNHC(HLKIGNNDNJO NMGCFHBFFHM, uint MODLMMJHBFP) { }

	// RVA: 0x5AE0308 Offset: 0x5AE0308 VA: 0x5AE0308
	private void HGKKKKJOCCG(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE08E4 Offset: 0x5AE08E4 VA: 0x5AE08E4
	private void KODBIBMLFDE(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE0E48 Offset: 0x5AE0E48 VA: 0x5AE0E48
	private void GAPEEIBFJBO(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AFE230 Offset: 0x5AFE230 VA: 0x5AFE230
	private void LGHJBOMIJIK(float CJEKOBOLNBM, float LDHFGLFOBMC) { }

	// RVA: 0x5AFE5F4 Offset: 0x5AFE5F4 VA: 0x5AFE5F4
	private void NAIPOFEIDBJ() { }

	// RVA: 0x5ADC4E0 Offset: 0x5ADC4E0 VA: 0x5ADC4E0
	private void CDHHJFBOHNF() { }

	// RVA: 0x5AFE00C Offset: 0x5AFE00C VA: 0x5AFE00C
	private bool PLPEFHBKGMF(KELCEKAHCHM MHOINGDMEHF, INLJBPFLJLE DPCLBBLJBKN, out float CJEKOBOLNBM, out float LDHFGLFOBMC) { }

	// RVA: 0x5ADBC58 Offset: 0x5ADBC58 VA: 0x5ADBC58
	private void CIPGMAFJPMG() { }

	// RVA: 0x5AE1164 Offset: 0x5AE1164 VA: 0x5AE1164
	private void LCCPMHJMHPA(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5ADBD04 Offset: 0x5ADBD04 VA: 0x5ADBD04
	private void DICFBJEJKPJ() { }

	// RVA: 0x5AE19D4 Offset: 0x5AE19D4 VA: 0x5AE19D4
	private void ODPPIMKKEHN(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5ADBFC0 Offset: 0x5ADBFC0 VA: 0x5ADBFC0
	private void FKFOHKKEHHK() { }

	// RVA: 0x5AE2124 Offset: 0x5AE2124 VA: 0x5AE2124
	private void ADMEIKKMBDG(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AFE654 Offset: 0x5AFE654 VA: 0x5AFE654
	public Comparison<LBEGNBJCAOD> get_BuffECAKillNotificationComparer() { }

	// RVA: 0x5AFE7A0 Offset: 0x5AFE7A0 VA: 0x5AFE7A0
	public LBEGNBJCAOD GetBuffECAKillNotificationContext(bool IPEGICFOCBN) { }

	// RVA: 0x5AFE8B0 Offset: 0x5AFE8B0 VA: 0x5AFE8B0
	private List<LBEGNBJCAOD> LHJPKDBNODF() { }

	// RVA: 0x5AFE970 Offset: 0x5AFE970 VA: 0x5AFE970
	private List<LBEGNBJCAOD> PNPNAGHPCIK() { }

	// RVA: 0x5AFEA30 Offset: 0x5AFEA30 VA: 0x5AFEA30
	private List<LBEGNBJCAOD> EFMOOODJLDI() { }

	// RVA: 0x5AFEAF0 Offset: 0x5AFEAF0 VA: 0x5AFEAF0
	public void ClearBuffECABeKilledContext() { }

	// RVA: 0x5AE2304 Offset: 0x5AE2304 VA: 0x5AE2304
	private void HJJACCIPJIN(ALBPABEFGCD OCKCJJOPDKL, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN, bool IPEGICFOCBN) { }

	// RVA: 0x5AFED10 Offset: 0x5AFED10 VA: 0x5AFED10
	public Comparison<FOJDIENJPEP> get_BuffVFXOnTargetComparer() { }

	// RVA: 0x5AFEE54 Offset: 0x5AFEE54 VA: 0x5AFEE54
	private List<FOJDIENJPEP> IEJKACBJCKE() { }

	// RVA: 0x5AFEF14 Offset: 0x5AFEF14 VA: 0x5AFEF14
	public FOJDIENJPEP GetBuffECAKillVFXOnTargetContext() { }

	// RVA: 0x5AE24FC Offset: 0x5AE24FC VA: 0x5AE24FC
	private void NCFOLFCNCNO(ALBPABEFGCD OCKCJJOPDKL, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE2D84 Offset: 0x5AE2D84 VA: 0x5AE2D84
	private void ENDMPMEAAMG(KELCEKAHCHM MHOINGDMEHF) { }

	// RVA: 0x5AE2F34 Offset: 0x5AE2F34 VA: 0x5AE2F34
	private void IMBECPGENBC(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE7A28 Offset: 0x5AE7A28 VA: 0x5AE7A28
	private void GCCCHJENDJG(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE3910 Offset: 0x5AE3910 VA: 0x5AE3910
	private void JBGELDNBEGI(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE3F74 Offset: 0x5AE3F74 VA: 0x5AE3F74
	private void PJFALEGPMIB(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DCBJPELPMOH) { }

	// RVA: 0x5AE4188 Offset: 0x5AE4188 VA: 0x5AE4188
	private void CLCOJPOPNND(ALBPABEFGCD OCKCJJOPDKL, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DCBJPELPMOH) { }

	// RVA: 0x5AE3D0C Offset: 0x5AE3D0C VA: 0x5AE3D0C
	private void JELNHBAAPGE(ALBPABEFGCD OCKCJJOPDKL, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DCBJPELPMOH) { }

	// RVA: 0x5AE5848 Offset: 0x5AE5848 VA: 0x5AE5848
	private void DBDJKHMFPLH(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DCBJPELPMOH) { }

	// RVA: 0x5AE76F4 Offset: 0x5AE76F4 VA: 0x5AE76F4
	private void KJDKFBCCPDE(ALBPABEFGCD OCKCJJOPDKL, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DCBJPELPMOH) { }

	// RVA: 0x5AE4374 Offset: 0x5AE4374 VA: 0x5AE4374
	private void EHABJDCMIOJ(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE4678 Offset: 0x5AE4678 VA: 0x5AE4678
	private void KCAMELLHDOM(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE927C Offset: 0x5AE927C VA: 0x5AE927C
	private void LHLHGBDMABP(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE48D4 Offset: 0x5AE48D4 VA: 0x5AE48D4
	private void GIHFOOJLACB(KELCEKAHCHM MHOINGDMEHF) { }

	// RVA: 0x5AE4988 Offset: 0x5AE4988 VA: 0x5AE4988
	private void IDHELOMPIMP(KELCEKAHCHM MHOINGDMEHF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE4A50 Offset: 0x5AE4A50 VA: 0x5AE4A50
	private void LNBIMPNPNGA(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AFF3B0 Offset: 0x5AFF3B0 VA: 0x5AFF3B0
	private void OMHEKFACILF(bool JMBIHKHIHFF) { }

	// RVA: 0x5AFFDE0 Offset: 0x5AFFDE0 VA: 0x5AFFDE0
	public string GetBuffKingVisualSpriteName(uint LHFEFLMAIPM) { }

	// RVA: 0x5AFF6F4 Offset: 0x5AFF6F4 VA: 0x5AFF6F4
	public ResourceID GetBuffKingVisualHead() { }

	// RVA: 0x5AE4B80 Offset: 0x5AE4B80 VA: 0x5AE4B80
	private void NHFIIOCHIFN(EventID EEFPBHLJBCK) { }

	// RVA: 0x5AE4CB0 Offset: 0x5AE4CB0 VA: 0x5AE4CB0
	private void KHBPHHBIGOL(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE) { }

	// RVA: 0x5AE4E58 Offset: 0x5AE4E58 VA: 0x5AE4E58
	private void GCACCABEKKF(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE) { }

	// RVA: 0x5AE503C Offset: 0x5AE503C VA: 0x5AE503C
	private void IKEGBOOBBBA(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE5618 Offset: 0x5AE5618 VA: 0x5AE5618
	private void LFKMAIDALNK(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE5DBC Offset: 0x5AE5DBC VA: 0x5AE5DBC
	private void GKFGFHKIIFE(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE) { }

	// RVA: 0x5AFFF04 Offset: 0x5AFFF04 VA: 0x5AFFF04
	public bool HasPredictedEnemyHitGunTraceBuff(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5AFFF7C Offset: 0x5AFFF7C VA: 0x5AFFF7C
	private Player.IPHJJEBANLI BIOGJMNMBNJ(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5B002B0 Offset: 0x5B002B0 VA: 0x5B002B0
	public bool TryPlayPredictedEnemyHitGunTrace(LLKBKJNHFAO GFAPOPBAAMJ, Player CCPIDIPIAJB, Vector3 HNPNAPLEFIP, Vector3 ABHHHKIJLIM) { }

	// RVA: 0x5AE5BFC Offset: 0x5AE5BFC VA: 0x5AE5BFC
	private void DILPNGFALOO(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5B00918 Offset: 0x5B00918 VA: 0x5B00918
	public string GetDamageLabelIconForBuffECA(out uint IMFFHGFNHIK) { }

	// RVA: 0x5B00B20 Offset: 0x5B00B20 VA: 0x5B00B20
	public Color GetDamageLabelIconColorForBuffECA(uint IMFFHGFNHIK) { }

	// RVA: 0x5B00C04 Offset: 0x5B00C04 VA: 0x5B00C04
	public ResourceID GetSFXHitResIDForBuffECA(uint IMFFHGFNHIK) { }

	// RVA: 0x5B00CE4 Offset: 0x5B00CE4 VA: 0x5B00CE4
	public void ConsumeDamageLabelIconTimesForBuffECA(uint IMFFHGFNHIK) { }

	// RVA: 0x5B00D9C Offset: 0x5B00D9C VA: 0x5B00D9C
	public ResourceID GetFireBonusUIFXResIDForBuffECA() { }

	// RVA: 0x5AE60E4 Offset: 0x5AE60E4 VA: 0x5AE60E4
	private void AOKDABNJLHJ(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE731C Offset: 0x5AE731C VA: 0x5AE731C
	private void FCNIKKEOPBO(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE62D0 Offset: 0x5AE62D0 VA: 0x5AE62D0
	private void HIDGJHKDIJD(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5ADC2DC Offset: 0x5ADC2DC VA: 0x5ADC2DC
	private void IEEIEJOFAON() { }

	// RVA: 0x5B01008 Offset: 0x5B01008 VA: 0x5B01008
	private void NDJFFEFAKGE(EBEHNAGDPCA HKMMKMOFEBN, Player.FCKMILOGOFF BHALEMFNGJN) { }

	// RVA: 0x5B01260 Offset: 0x5B01260 VA: 0x5B01260
	private void NPGEANEMKEJ(ResourceID HCKFFONPIKD) { }

	// RVA: 0x5AE64CC Offset: 0x5AE64CC VA: 0x5AE64CC
	private void AECKHOFKFHM(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE) { }

	// RVA: 0x5AE698C Offset: 0x5AE698C VA: 0x5AE698C
	private void LAALCBALHKG(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5B01418 Offset: 0x5B01418 VA: 0x5B01418
	public bool HasBuffECAMaxStackLayer(uint AHDLLFBIBIG) { }

	// RVA: 0x5ADC06C Offset: 0x5ADC06C VA: 0x5ADC06C
	private void PIKFCKEBHMP() { }

	// RVA: 0x5AE7058 Offset: 0x5AE7058 VA: 0x5AE7058
	private void MJLOLNAJCMJ(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE) { }

	// RVA: 0x5B016AC Offset: 0x5B016AC VA: 0x5B016AC
	private void NDDLDGIPPBK(LCHMBAEGBAB JJENEIGENNF, Player.GJGFNGFMMAP BHALEMFNGJN) { }

	// RVA: 0x5AE879C Offset: 0x5AE879C VA: 0x5AE879C
	private void IDGNIELGJNN(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL CPJCFCKIJMC, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5B018DC Offset: 0x5B018DC VA: 0x5B018DC
	public bool InMaxHpChangeShowState() { }

	// RVA: 0x5AE8C64 Offset: 0x5AE8C64 VA: 0x5AE8C64
	private void CMPGHHINKDA(KELCEKAHCHM MHOINGDMEHF, JOAOILEMINH JJENEIGENNF) { }

	// RVA: 0x5B0193C Offset: 0x5B0193C VA: 0x5B0193C
	public bool InMaxHpReduceHudShowState() { }

	// RVA: 0x5B019D8 Offset: 0x5B019D8 VA: 0x5B019D8
	public float MaxHpReduceHudAnimationDuration() { }

	// RVA: 0x5B01BA8 Offset: 0x5B01BA8 VA: 0x5B01BA8
	private bool IHDHOAJNPLP() { }

	// RVA: 0x5B01C38 Offset: 0x5B01C38 VA: 0x5B01C38
	private bool NAELKAJBHFJ() { }

	// RVA: 0x5B01D14 Offset: 0x5B01D14 VA: 0x5B01D14
	public bool InMaxHpReduceShowState() { }

	// RVA: 0x5B01E94 Offset: 0x5B01E94 VA: 0x5B01E94
	public int MaxHpShowBaseValue() { }

	// RVA: 0x5B01F10 Offset: 0x5B01F10 VA: 0x5B01F10
	public int MaxHpShowValue() { }

	// RVA: 0x5B01F8C Offset: 0x5B01F8C VA: 0x5B01F8C
	private bool LKBBJMLOAAO() { }

	// RVA: 0x5AF9964 Offset: 0x5AF9964 VA: 0x5AF9964
	public void ApplyMaxHpReduceShowRatio(uint IMFFHGFNHIK, int MGAJPEOBKKJ, int ICKOFOEPGDE, bool MPBNMMKICGN) { }

	// RVA: 0x5AF9C64 Offset: 0x5AF9C64 VA: 0x5AF9C64
	public void ClearMaxHpReduceShowRatio(uint IMFFHGFNHIK) { }

	// RVA: 0x5ADC88C Offset: 0x5ADC88C VA: 0x5ADC88C
	private void BFDPJBDALHD() { }

	// RVA: 0x5AE8EA0 Offset: 0x5AE8EA0 VA: 0x5AE8EA0
	private void MLHHFIBPJNC(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE7E50 Offset: 0x5AE7E50 VA: 0x5AE7E50
	private void LACOHHKLCPC(KELCEKAHCHM MHOINGDMEHF, LEKBHAIDCAL PNABGDGNPJE, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AE6028 Offset: 0x5AE6028 VA: 0x5AE6028
	private void DPOCDABHLHA(KELCEKAHCHM MHOINGDMEHF) { }

	// RVA: 0x5B02204 Offset: 0x5B02204 VA: 0x5B02204
	private void BJONKIJMIOE(uint FELAIGMJCKP, bool ILKBNBPHLNP = false) { }

	// RVA: 0x5B023DC Offset: 0x5B023DC VA: 0x5B023DC
	private void JCCBLNLOABI(uint FELAIGMJCKP) { }

	// RVA: 0x5ADBAD0 Offset: 0x5ADBAD0 VA: 0x5ADBAD0
	private void BFHHCPBLNJC() { }

	// RVA: 0x5AF2468 Offset: 0x5AF2468 VA: 0x5AF2468
	private void HDLHHLOAHBO(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5B025CC Offset: 0x5B025CC VA: 0x5B025CC
	private void CGIIPKCDFPI(int AIBNPEIABGO, uint HJIHGBKKCFN, uint FFANGKLHDHL, bool OMLIEEKFMHC) { }

	// RVA: 0x5B02DD0 Offset: 0x5B02DD0 VA: 0x5B02DD0
	private void OEMHKFDCHEJ(uint HJIHGBKKCFN, bool OMLIEEKFMHC) { }

	// RVA: 0x5B051CC Offset: 0x5B051CC VA: 0x5B051CC
	public bool NeedTryPlayCarni25GPDanceEmote() { }

	// RVA: 0x5B04154 Offset: 0x5B04154 VA: 0x5B04154
	public void PlayCarni25GPDanceEmote() { }

	// RVA: 0x5B03284 Offset: 0x5B03284 VA: 0x5B03284
	public bool IsInCarni25GPDanceDebuff() { }

	// RVA: 0x5B04248 Offset: 0x5B04248 VA: 0x5B04248
	public bool IsInCarni25GPDanceBuff() { }

	// RVA: 0x5B06970 Offset: 0x5B06970 VA: 0x5B06970
	private bool OEAIILJMLKD() { }

	// RVA: 0x5B06AF0 Offset: 0x5B06AF0 VA: 0x5B06AF0
	public void ActionPantherTruck(uint PODNFIGOHML) { }

	[IteratorStateMachine]
	// RVA: 0x5B06F18 Offset: 0x5B06F18 VA: 0x5B06F18
	private IEnumerator LCCBCKJFBEB(uint PODNFIGOHML) { }

	// RVA: 0x5B06FDC Offset: 0x5B06FDC VA: 0x5B06FDC
	public void ChangeToGBFootBall(uint AIBNPEIABGO, uint LPFOFGOGOEL) { }

	// RVA: 0x5B07860 Offset: 0x5B07860 VA: 0x5B07860
	public void ChangeBackFromGBFootBall() { }

	// RVA: 0x5B07BEC Offset: 0x5B07BEC VA: 0x5B07BEC
	public bool CheckCanChangeGBFootBall() { }

	// RVA: 0x5B07EAC Offset: 0x5B07EAC VA: 0x5B07EAC Slot: 135
	public virtual void SendChangeToGBFootBall() { }

	// RVA: 0x5B07F68 Offset: 0x5B07F68 VA: 0x5B07F68 Slot: 136
	public virtual void SendCancelGBFootBall() { }

	// RVA: 0x5B08004 Offset: 0x5B08004 VA: 0x5B08004
	public void GBFootballTryHitIceWall(IceWall HCKKICDAFAH) { }

	// RVA: 0x5B08358 Offset: 0x5B08358 VA: 0x5B08358
	public void GBFootballTryHitFlyPlayer(Player EBJFCDMDKEM) { }

	// RVA: 0x5B08900 Offset: 0x5B08900 VA: 0x5B08900
	public bool get_IsInGulagReadyLeave() { }

	// RVA: 0x5B08958 Offset: 0x5B08958 VA: 0x5B08958
	public void set_IsInGulagReadyLeave(bool JMBIHKHIHFF) { }

	// RVA: 0x5B089B8 Offset: 0x5B089B8 VA: 0x5B089B8
	public bool get_IsInGulagBattle() { }

	// RVA: 0x5B08A10 Offset: 0x5B08A10 VA: 0x5B08A10
	public void set_IsInGulagBattle(bool JMBIHKHIHFF) { }

	// RVA: 0x5B08A70 Offset: 0x5B08A70 VA: 0x5B08A70
	public bool get_IsInGulagPendingRevive() { }

	// RVA: 0x5B08AC8 Offset: 0x5B08AC8 VA: 0x5B08AC8
	public void set_IsInGulagPendingRevive(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B08B98 Offset: 0x5B08B98 VA: 0x5B08B98
	public Vector3 get_GulagBattleScenePosition() { }

	[CompilerGenerated]
	// RVA: 0x5B08BA8 Offset: 0x5B08BA8 VA: 0x5B08BA8
	public void set_GulagBattleScenePosition(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x5B08BB8 Offset: 0x5B08BB8 VA: 0x5B08BB8
	public float get_LastKickFootballTime() { }

	// RVA: 0x5B08C18 Offset: 0x5B08C18 VA: 0x5B08C18
	public Player get_TargetCanBeKickPlayer() { }

	// RVA: 0x5B08C78 Offset: 0x5B08C78 VA: 0x5B08C78
	public Vector3 get_KickedPosition() { }

	// RVA: 0x5B08CE4 Offset: 0x5B08CE4 VA: 0x5B08CE4
	public void ClearKickBallData() { }

	// RVA: 0x5B08DA8 Offset: 0x5B08DA8 VA: 0x5B08DA8
	public void UpdateKickBallTarget(bool AJKBBLDAHEI = false) { }

	// RVA: 0x5B09A80 Offset: 0x5B09A80 VA: 0x5B09A80
	public bool CheckCanKickBall() { }

	// RVA: 0x5B0A05C Offset: 0x5B0A05C VA: 0x5B0A05C
	public void TryKickBall(float BBPCBKGLLGJ) { }

	// RVA: 0x5B0B710 Offset: 0x5B0B710 VA: 0x5B0B710
	public void KickBall(Player EBJFCDMDKEM, Vector3 GDODGDMMEME, float BBPCBKGLLGJ, bool PKHIGABHPNF) { }

	// RVA: 0x5B0B494 Offset: 0x5B0B494 VA: 0x5B0B494
	public void KickFootballAnim(Quaternion PKBAEGBAOEG, bool PFMGFEKEEHA) { }

	[IteratorStateMachine]
	// RVA: 0x5B0BC84 Offset: 0x5B0BC84 VA: 0x5B0BC84
	private IEnumerator AMMMJPBGDLO() { }

	[CompilerGenerated]
	// RVA: 0x5B0BD30 Offset: 0x5B0BD30 VA: 0x5B0BD30 Slot: 79
	public bool get_UsePhysicalCharacterController() { }

	[CompilerGenerated]
	// RVA: 0x5B0BD38 Offset: 0x5B0BD38 VA: 0x5B0BD38 Slot: 80
	public void set_UsePhysicalCharacterController(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B0BD40 Offset: 0x5B0BD40 VA: 0x5B0BD40 Slot: 81
	public PhysicalCCT get_PhysicalCCT() { }

	[CompilerGenerated]
	// RVA: 0x5B0BD48 Offset: 0x5B0BD48 VA: 0x5B0BD48
	protected void IOIHJFKGFAC(PhysicalCCT JMBIHKHIHFF) { }

	// RVA: 0x5B0BD54 Offset: 0x5B0BD54 VA: 0x5B0BD54
	public void UpdateKinematics_UsingPhysicalCCT(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B0D6A0 Offset: 0x5B0D6A0 VA: 0x5B0D6A0 Slot: 85
	private void COW.GamePlay.IPhysicalCharacter.BeforeCCTUpdate() { }

	// RVA: 0x5B0D714 Offset: 0x5B0D714 VA: 0x5B0D714 Slot: 86
	private void COW.GamePlay.IPhysicalCharacter.AfterCCTUpdate() { }

	// RVA: 0x5B100A8 Offset: 0x5B100A8 VA: 0x5B100A8 Slot: 87
	private void COW.GamePlay.IPhysicalCharacter.AfterUpdateGroundState() { }

	// RVA: 0x5B10104 Offset: 0x5B10104 VA: 0x5B10104 Slot: 88
	private Quaternion COW.GamePlay.IPhysicalCharacter.UpdateRotation(Quaternion EAOHJOILKFA, float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B106E8 Offset: 0x5B106E8 VA: 0x5B106E8 Slot: 89
	private Vector3 COW.GamePlay.IPhysicalCharacter.UpdateVelocity(Vector3 GBDJCEDCEEL, float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B10E90 Offset: 0x5B10E90 VA: 0x5B10E90 Slot: 92
	private void COW.GamePlay.IPhysicalCharacter.OnControllerColliderHit(ControllerColliderHit BPNJIGOPLNB) { }

	// RVA: 0x5B1120C Offset: 0x5B1120C VA: 0x5B1120C Slot: 90
	private void COW.GamePlay.IPhysicalCharacter.OnGroundHit(Collider ONDAHBAMEEP, Vector3 CJACMCDBMEM, Vector3 OLFGECFOMAM) { }

	// RVA: 0x5B112C4 Offset: 0x5B112C4 VA: 0x5B112C4 Slot: 91
	private void COW.GamePlay.IPhysicalCharacter.OnMovementHit(Collider ONDAHBAMEEP, Vector3 CJACMCDBMEM, Vector3 OLFGECFOMAM) { }

	// RVA: 0x5B1137C Offset: 0x5B1137C VA: 0x5B1137C Slot: 82
	private void COW.GamePlay.IPhysicalCharacter.APICCTMove(Vector3 LOJHEOEJBMD) { }

	// RVA: 0x5B11408 Offset: 0x5B11408 VA: 0x5B11408 Slot: 83
	private void COW.GamePlay.IPhysicalCharacter.APICCTTeleport(Vector3 DDJNJHKNOED) { }

	// RVA: 0x5B11494 Offset: 0x5B11494 VA: 0x5B11494 Slot: 84
	private void COW.GamePlay.IPhysicalCharacter.APICCTForward(Vector3 NDGLAHAGMGE) { }

	// RVA: 0x5B11520 Offset: 0x5B11520 VA: 0x5B11520 Slot: 137
	public virtual void OnSyncUGCPhysicalCCTProperty(long JOIAPKGLDKP, UGCSimpleValue PJNPMDCNNCA) { }

	// RVA: 0x5B11AE4 Offset: 0x5B11AE4 VA: 0x5B11AE4
	public bool get_EnableCCTCheck() { }

	// RVA: 0x5B11B44 Offset: 0x5B11B44 VA: 0x5B11B44
	private void INGKIJHDDDF(bool JMBIHKHIHFF) { }

	// RVA: 0x5B11BAC Offset: 0x5B11BAC VA: 0x5B11BAC
	public Player.OLONMBAMCBM get_CurSPVisualInfo() { }

	// RVA: 0x5B11C74 Offset: 0x5B11C74 VA: 0x5B11C74
	public void set_CurSPVisualInfo(Player.OLONMBAMCBM JMBIHKHIHFF) { }

	// RVA: 0x5B11CE4 Offset: 0x5B11CE4 VA: 0x5B11CE4
	public Vector3 get_CurFrameRotDeltaEulerAngles() { }

	// RVA: 0x5B11D50 Offset: 0x5B11D50 VA: 0x5B11D50
	public void SetDelayDestroyGoInfo(float DKONFKCJICJ, Action BHGFJPDDIAD) { }

	// RVA: 0x5B11E40 Offset: 0x5B11E40 VA: 0x5B11E40
	public void SetSPVisualType(Player.OLONMBAMCBM MKOLKMHOIFN) { }

	[IDTag(1)]
	// RVA: 0x5B11EE4 Offset: 0x5B11EE4 VA: 0x5B11EE4
	public static OKPIHDBPENE GetBuffBehaviorUpdateRes(NOLADGAOLHI BHALEMFNGJN) { }

	[IDTag(0)]
	// RVA: 0x5B11FC0 Offset: 0x5B11FC0 VA: 0x5B11FC0
	public static OKPIHDBPENE GetBuffBehaviorUpdateRes(HMGPJFPFGNN FOJGBPIKPAM, uint HCHJDDHACMF, uint ACBENPHCEGL, KKFIDAEHHBC PMEJGGPPDGM, float JLBEDNBBLOC) { }

	[CompilerGenerated]
	// RVA: 0x5B121EC Offset: 0x5B121EC VA: 0x5B121EC
	public bool get_IsAwayFromPreaparePhaseEndPos() { }

	[CompilerGenerated]
	// RVA: 0x5B121F4 Offset: 0x5B121F4 VA: 0x5B121F4
	protected void PJNABIIAHDM(bool JMBIHKHIHFF) { }

	// RVA: 0x5B121FC Offset: 0x5B121FC VA: 0x5B121FC
	public void SetIgnoreUserInputState(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B122E4 Offset: 0x5B122E4 VA: 0x5B122E4
	public float get_LastStartFireTime() { }

	[CompilerGenerated]
	// RVA: 0x5B122EC Offset: 0x5B122EC VA: 0x5B122EC
	public void set_LastStartFireTime(float JMBIHKHIHFF) { }

	// RVA: 0x5B122F4 Offset: 0x5B122F4 VA: 0x5B122F4
	public void SetIgnoreMoveInput(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1247C Offset: 0x5B1247C VA: 0x5B1247C
	public KOBFDPCGFND get_CurTeamGatherState() { }

	// RVA: 0x5B124D4 Offset: 0x5B124D4 VA: 0x5B124D4
	public void set_CurTeamGatherState(KOBFDPCGFND JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B12534 Offset: 0x5B12534 VA: 0x5B12534
	public bool get_IsTeamgatherRequesting() { }

	[CompilerGenerated]
	// RVA: 0x5B1253C Offset: 0x5B1253C VA: 0x5B1253C
	public void set_IsTeamgatherRequesting(bool JMBIHKHIHFF) { }

	// RVA: 0x5B12544 Offset: 0x5B12544 VA: 0x5B12544
	public bool get_IsAvatarHasEffect() { }

	// RVA: 0x5B125A4 Offset: 0x5B125A4 VA: 0x5B125A4
	public void set_IsAvatarHasEffect(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1260C Offset: 0x5B1260C VA: 0x5B1260C
	public List<Player.HHGFFNFHCGI> get_OwnedDebuffInfos() { }

	// RVA: 0x5B126DC Offset: 0x5B126DC VA: 0x5B126DC
	public void set_HasTriggerGrenadeOnHand(bool JMBIHKHIHFF) { }

	// RVA: 0x5B12A30 Offset: 0x5B12A30 VA: 0x5B12A30
	public bool get_HasTriggerGrenadeOnHand() { }

	// RVA: 0x5B12A90 Offset: 0x5B12A90 VA: 0x5B12A90
	public ODAOOGDOENO get_BooyahBountyData() { }

	// RVA: 0x5B12BC4 Offset: 0x5B12BC4 VA: 0x5B12BC4
	public void AddEPSurroundEffect(int HPNDPNOFMPL = 1, bool KEMFOCIIFDL = true) { }

	// RVA: 0x5B12EF8 Offset: 0x5B12EF8 VA: 0x5B12EF8
	public void SetAirShopBoughtData(uint OHADLMMBGKP, ushort HOPJLAIPEMP) { }

	// RVA: 0x5B12FFC Offset: 0x5B12FFC VA: 0x5B12FFC
	public ushort GetAirShopBoughtById(uint MGLNGCPFCNP) { }

	// RVA: 0x5B130B8 Offset: 0x5B130B8 VA: 0x5B130B8
	public void ClearAirShopBounght() { }

	[CompilerGenerated]
	// RVA: 0x5B1314C Offset: 0x5B1314C VA: 0x5B1314C
	public float get_LastHitFlyByEighthTrainTime() { }

	[CompilerGenerated]
	// RVA: 0x5B13154 Offset: 0x5B13154 VA: 0x5B13154
	public void set_LastHitFlyByEighthTrainTime(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B1315C Offset: 0x5B1315C VA: 0x5B1315C
	public BCEIECBLPEM get_HippoCrisisGameFinishedType() { }

	[CompilerGenerated]
	// RVA: 0x5B13164 Offset: 0x5B13164 VA: 0x5B13164
	public void set_HippoCrisisGameFinishedType(BCEIECBLPEM JMBIHKHIHFF) { }

	// RVA: 0x5B1316C Offset: 0x5B1316C VA: 0x5B1316C
	public CommonMeshEffect get_FinalShotGo() { }

	// RVA: 0x5B131C4 Offset: 0x5B131C4 VA: 0x5B131C4
	public void set_FinalShotGo(CommonMeshEffect JMBIHKHIHFF) { }

	// RVA: 0x5B1322C Offset: 0x5B1322C VA: 0x5B1322C
	public float get_FinalShotGoDelayDestoryTime() { }

	// RVA: 0x5B13284 Offset: 0x5B13284 VA: 0x5B13284
	public void set_FinalShotGoDelayDestoryTime(float JMBIHKHIHFF) { }

	// RVA: 0x5B132F0 Offset: 0x5B132F0 VA: 0x5B132F0
	public void UpdateAutoFLihtDamageEffect(bool EFOAPKBHKGO, HMGPJFPFGNN GGOKCHHKOFJ, uint KLDFOCAIFBA) { }

	// RVA: 0x5B13DC4 Offset: 0x5B13DC4 VA: 0x5B13DC4
	public bool GetInPartyShoot() { }

	// RVA: 0x5B13E24 Offset: 0x5B13E24 VA: 0x5B13E24
	public void SetInPartyShoot(bool GCDNEOOIDCF) { }

	// RVA: 0x5B13E84 Offset: 0x5B13E84 VA: 0x5B13E84
	public void SetPartyEffectShow(uint HPNDPNOFMPL = 0) { }

	// RVA: 0x5B13F70 Offset: 0x5B13F70 VA: 0x5B13F70
	public void InitMusicPartyEffect() { }

	// RVA: 0x5B14040 Offset: 0x5B14040 VA: 0x5B14040
	protected void BCOKHHJGPLB() { }

	// RVA: 0x5B1433C Offset: 0x5B1433C VA: 0x5B1433C
	public void SyncRevengeInfo(DCCKEPOIPJB EAGECFPGCCI) { }

	// RVA: 0x5B14474 Offset: 0x5B14474 VA: 0x5B14474
	public void SyncRevengersInfo(PFBKDDJBEJP EAGECFPGCCI) { }

	// RVA: 0x5B147B0 Offset: 0x5B147B0 VA: 0x5B147B0
	public void EnableCrossWindowEffect(bool JBIJFIGOFMH) { }

	// RVA: 0x5B14B68 Offset: 0x5B14B68 VA: 0x5B14B68
	public Transform GetRuntimeMainCameraTransform() { }

	// RVA: 0x5B14CCC Offset: 0x5B14CCC VA: 0x5B14CCC Slot: 62
	public override Vector3 GetAttackableCenterWS() { }

	// RVA: 0x5B153F0 Offset: 0x5B153F0 VA: 0x5B153F0 Slot: 63
	public override float GetAttackableRadius() { }

	// RVA: 0x5B15458 Offset: 0x5B15458 VA: 0x5B15458
	public uint GenerateLocalDamgeProjectileID() { }

	// RVA: 0x5B15580 Offset: 0x5B15580 VA: 0x5B15580
	public ulong get_UserID() { }

	// RVA: 0x5B155D8 Offset: 0x5B155D8 VA: 0x5B155D8
	protected void JHNHHFDMBOP(ulong JMBIHKHIHFF) { }

	// RVA: 0x5B15640 Offset: 0x5B15640 VA: 0x5B15640 Slot: 138
	public ulong GetShowUserID() { }

	// RVA: 0x5ADE424 Offset: 0x5ADE424 VA: 0x5ADE424 Slot: 100
	public HMGPJFPFGNN get_PlayerID() { }

	// RVA: 0x5B157C0 Offset: 0x5B157C0 VA: 0x5B157C0
	protected void GBPKPOMAMHB(HMGPJFPFGNN JMBIHKHIHFF) { }

	// RVA: 0x5B15854 Offset: 0x5B15854 VA: 0x5B15854
	public ulong get_ServiceGroupID() { }

	// RVA: 0x5B158AC Offset: 0x5B158AC VA: 0x5B158AC
	protected void HPLMLMHPHNO(ulong JMBIHKHIHFF) { }

	// RVA: 0x5B15914 Offset: 0x5B15914 VA: 0x5B15914
	public ulong get_TrackingPlayerServiceGroup() { }

	[CompilerGenerated]
	// RVA: 0x5B15994 Offset: 0x5B15994 VA: 0x5B15994
	public int get_TeamIndex() { }

	[CompilerGenerated]
	// RVA: 0x5B1599C Offset: 0x5B1599C VA: 0x5B1599C
	public void set_TeamIndex(int JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B159A4 Offset: 0x5B159A4 VA: 0x5B159A4
	protected void GDBDHLJJGIP(HMGPJFPFGNN JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B159BC Offset: 0x5B159BC VA: 0x5B159BC
	public HMGPJFPFGNN get_KillerPlayerID() { }

	[CompilerGenerated]
	// RVA: 0x5B159D4 Offset: 0x5B159D4 VA: 0x5B159D4
	public uint get_CustomRoomIndex() { }

	[CompilerGenerated]
	// RVA: 0x5B159DC Offset: 0x5B159DC VA: 0x5B159DC
	public void set_CustomRoomIndex(uint JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B159E4 Offset: 0x5B159E4 VA: 0x5B159E4
	public string get_GroupName() { }

	[CompilerGenerated]
	// RVA: 0x5B159EC Offset: 0x5B159EC VA: 0x5B159EC
	public void set_GroupName(string JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B159F8 Offset: 0x5B159F8 VA: 0x5B159F8
	public string get_GroupNameAbbr() { }

	[CompilerGenerated]
	// RVA: 0x5B15A00 Offset: 0x5B15A00 VA: 0x5B15A00
	public void set_GroupNameAbbr(string JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B15A0C Offset: 0x5B15A0C VA: 0x5B15A0C
	public uint get_GroupIcon() { }

	[CompilerGenerated]
	// RVA: 0x5B15A14 Offset: 0x5B15A14 VA: 0x5B15A14
	public void set_GroupIcon(uint JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B15A1C Offset: 0x5B15A1C VA: 0x5B15A1C
	public uint get_PartyGameCombo() { }

	[CompilerGenerated]
	// RVA: 0x5B15A24 Offset: 0x5B15A24 VA: 0x5B15A24
	public void set_PartyGameCombo(uint JMBIHKHIHFF) { }

	// RVA: 0x5B15A2C Offset: 0x5B15A2C VA: 0x5B15A2C
	public object get_SynInfo() { }

	// RVA: 0x5B15A84 Offset: 0x5B15A84 VA: 0x5B15A84
	protected void ACHPBGLHNKI(object JMBIHKHIHFF) { }

	// RVA: 0x5B15AF4 Offset: 0x5B15AF4 VA: 0x5B15AF4
	public string get_NickName() { }

	// RVA: 0x5B15B4C Offset: 0x5B15B4C VA: 0x5B15B4C
	protected void KELIBOOHBEI(string JMBIHKHIHFF) { }

	// RVA: 0x5B15BB4 Offset: 0x5B15BB4 VA: 0x5B15BB4
	public string get_FixedNickNameWithAlias() { }

	// RVA: 0x5B15710 Offset: 0x5B15710 VA: 0x5B15710
	public bool get_IsSamoAI() { }

	// RVA: 0x5B15D00 Offset: 0x5B15D00 VA: 0x5B15D00
	public void set_IsSamoAI(bool JMBIHKHIHFF) { }

	// RVA: 0x5B15768 Offset: 0x5B15768 VA: 0x5B15768
	public ulong get_SamoUserID() { }

	// RVA: 0x5B15D68 Offset: 0x5B15D68 VA: 0x5B15D68
	protected void MJCMFKKMDOK(ulong JMBIHKHIHFF) { }

	// RVA: 0x5B15DC8 Offset: 0x5B15DC8 VA: 0x5B15DC8
	public uint get_SamoAISwitch() { }

	// RVA: 0x5B15E28 Offset: 0x5B15E28 VA: 0x5B15E28
	public void set_SamoAISwitch(uint JMBIHKHIHFF) { }

	// RVA: 0x5B15E90 Offset: 0x5B15E90 VA: 0x5B15E90
	public List<AvatarSkillData> get_SamoSkillDatas() { }

	// RVA: 0x5B15F60 Offset: 0x5B15F60 VA: 0x5B15F60
	public void ReplaceSamoInfo(ulong DAIHBNJBKAA, string PNGAMBPAJKN) { }

	[CompilerGenerated]
	// RVA: 0x5B16428 Offset: 0x5B16428 VA: 0x5B16428
	public bool get_IsDoingAction() { }

	[CompilerGenerated]
	// RVA: 0x5B16430 Offset: 0x5B16430 VA: 0x5B16430
	public void set_IsDoingAction(bool JMBIHKHIHFF) { }

	// RVA: 0x5B06A98 Offset: 0x5B06A98 VA: 0x5B06A98
	public EPreparationTimerType get_DoingPrearationActionType() { }

	// RVA: 0x5B06E24 Offset: 0x5B06E24 VA: 0x5B06E24
	public void set_DoingPrearationActionType(EPreparationTimerType JMBIHKHIHFF) { }

	// RVA: 0x5B16438 Offset: 0x5B16438 VA: 0x5B16438
	public bool get_NeedRepairArmor() { }

	// RVA: 0x5B1662C Offset: 0x5B1662C VA: 0x5B1662C
	public bool get_HasVest() { }

	// RVA: 0x5B16734 Offset: 0x5B16734 VA: 0x5B16734
	public bool get_HasHelmet() { }

	// RVA: 0x5B1683C Offset: 0x5B1683C VA: 0x5B1683C
	public bool get_IsAvatarInitialized() { }

	// RVA: 0x5B1689C Offset: 0x5B1689C VA: 0x5B1689C
	protected void ENJBGMGLNLB(bool JMBIHKHIHFF) { }

	// RVA: 0x5B16904 Offset: 0x5B16904 VA: 0x5B16904
	public CharacterController get_CharacterController() { }

	// RVA: 0x5B1695C Offset: 0x5B1695C VA: 0x5B1695C
	public void set_IsReady(bool JMBIHKHIHFF) { }

	// RVA: 0x5B169BC Offset: 0x5B169BC VA: 0x5B169BC
	public bool get_IsReady() { }

	// RVA: 0x5B16A14 Offset: 0x5B16A14 VA: 0x5B16A14
	public void set_IsInShop(bool JMBIHKHIHFF) { }

	// RVA: 0x5B16A74 Offset: 0x5B16A74 VA: 0x5B16A74
	public bool get_IsInShop() { }

	// RVA: 0x5B16ACC Offset: 0x5B16ACC VA: 0x5B16ACC
	public void set_CurrentInGameShopID(uint JMBIHKHIHFF) { }

	// RVA: 0x5B16B2C Offset: 0x5B16B2C VA: 0x5B16B2C
	public uint get_CurrentInGameShopID() { }

	// RVA: 0x5B16B84 Offset: 0x5B16B84 VA: 0x5B16B84
	public void set_IsInPartyMusicShoot(bool JMBIHKHIHFF) { }

	// RVA: 0x5B16BE4 Offset: 0x5B16BE4 VA: 0x5B16BE4
	public bool get_IsInPartyMusicShoot() { }

	// RVA: 0x5B16C44 Offset: 0x5B16C44 VA: 0x5B16C44
	public void set_IsInPartySoloDance(bool JMBIHKHIHFF) { }

	// RVA: 0x5B16CAC Offset: 0x5B16CAC VA: 0x5B16CAC
	public bool get_IsInPartySoloDance() { }

	// RVA: 0x5B16D0C Offset: 0x5B16D0C VA: 0x5B16D0C
	public uint GenUniqueID() { }

	[CompilerGenerated]
	// RVA: 0x5B16D74 Offset: 0x5B16D74 VA: 0x5B16D74
	protected void NFBEEIIMCOC(uint JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B16D7C Offset: 0x5B16D7C VA: 0x5B16D7C
	public uint get_m_CuringWeaponID() { }

	// RVA: 0x5B16D84 Offset: 0x5B16D84 VA: 0x5B16D84
	public bool get_IsCuring() { }

	// RVA: 0x5B16DDC Offset: 0x5B16DDC VA: 0x5B16DDC
	public void set_IsCuring(bool JMBIHKHIHFF) { }

	// RVA: 0x5B16E44 Offset: 0x5B16E44 VA: 0x5B16E44
	public bool get_IsPlayingRescueActionCollection() { }

	[CompilerGenerated]
	// RVA: 0x5B16EA4 Offset: 0x5B16EA4 VA: 0x5B16EA4
	public bool get_IsPreparing() { }

	[CompilerGenerated]
	// RVA: 0x5B16EAC Offset: 0x5B16EAC VA: 0x5B16EAC
	protected void BBPNMDJPDAL(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B16EB4 Offset: 0x5B16EB4 VA: 0x5B16EB4
	public bool get_IsEating() { }

	[CompilerGenerated]
	// RVA: 0x5B16EBC Offset: 0x5B16EBC VA: 0x5B16EBC
	public void set_IsEating(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B16EC4 Offset: 0x5B16EC4 VA: 0x5B16EC4
	public bool get_IsRepairing() { }

	[CompilerGenerated]
	// RVA: 0x5B16ECC Offset: 0x5B16ECC VA: 0x5B16ECC
	public void set_IsRepairing(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B16ED4 Offset: 0x5B16ED4 VA: 0x5B16ED4
	public bool get_UseEpState() { }

	[CompilerGenerated]
	// RVA: 0x5B16EDC Offset: 0x5B16EDC VA: 0x5B16EDC
	public void set_UseEpState(bool JMBIHKHIHFF) { }

	// RVA: 0x5B16EE4 Offset: 0x5B16EE4 VA: 0x5B16EE4
	public bool get_IsGrenadeStart() { }

	// RVA: 0x5B1708C Offset: 0x5B1708C VA: 0x5B1708C
	public bool get_IsThrowingKnifeStart() { }

	[CompilerGenerated]
	// RVA: 0x5B171D4 Offset: 0x5B171D4 VA: 0x5B171D4
	public AvatarEffect.EPlayerLastKillState get_LastKillEffectState() { }

	[CompilerGenerated]
	// RVA: 0x5B171DC Offset: 0x5B171DC VA: 0x5B171DC
	public void set_LastKillEffectState(AvatarEffect.EPlayerLastKillState JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B171E4 Offset: 0x5B171E4 VA: 0x5B171E4
	public bool get_IsInDashBefore() { }

	[CompilerGenerated]
	// RVA: 0x5B171EC Offset: 0x5B171EC VA: 0x5B171EC
	public void set_IsInDashBefore(bool JMBIHKHIHFF) { }

	// RVA: 0x5B171F4 Offset: 0x5B171F4 VA: 0x5B171F4
	public bool get_KeepDashAfterFiring() { }

	// RVA: 0x5B1724C Offset: 0x5B1724C VA: 0x5B1724C
	public void set_KeepDashAfterFiring(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B172AC Offset: 0x5B172AC VA: 0x5B172AC
	public bool get_IsStopDashByWeaponFiring() { }

	[CompilerGenerated]
	// RVA: 0x5B172B4 Offset: 0x5B172B4 VA: 0x5B172B4
	public void set_IsStopDashByWeaponFiring(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B172BC Offset: 0x5B172BC VA: 0x5B172BC
	public uint get_BattleFlagID() { }

	[CompilerGenerated]
	// RVA: 0x5B172C4 Offset: 0x5B172C4 VA: 0x5B172C4
	public void set_BattleFlagID(uint JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B172CC Offset: 0x5B172CC VA: 0x5B172CC
	public string get_LockRegion() { }

	[CompilerGenerated]
	// RVA: 0x5B172D4 Offset: 0x5B172D4 VA: 0x5B172D4
	public void set_LockRegion(string JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B172E0 Offset: 0x5B172E0 VA: 0x5B172E0
	public bool get_DisableFriendSpectate() { }

	[CompilerGenerated]
	// RVA: 0x5B172E8 Offset: 0x5B172E8 VA: 0x5B172E8
	public void set_DisableFriendSpectate(bool JMBIHKHIHFF) { }

	// RVA: 0x5B172F0 Offset: 0x5B172F0 VA: 0x5B172F0
	private Queue<float> AMIPFHPNPDJ() { }

	[CompilerGenerated]
	// RVA: 0x5B173C0 Offset: 0x5B173C0 VA: 0x5B173C0
	public bool get_IsPlayingPCBooyahPresentationEmote() { }

	[CompilerGenerated]
	// RVA: 0x5B173C8 Offset: 0x5B173C8 VA: 0x5B173C8
	private void CFKBMIDIGMI(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B173D0 Offset: 0x5B173D0 VA: 0x5B173D0
	public EDuoEmoteStage get_CurDuoEmoteStage() { }

	[CompilerGenerated]
	// RVA: 0x5B173D8 Offset: 0x5B173D8 VA: 0x5B173D8
	private void IKGMKHPLMEF(EDuoEmoteStage JMBIHKHIHFF) { }

	// RVA: 0x5B173E0 Offset: 0x5B173E0 VA: 0x5B173E0
	public uint get_CurrentIdleEmotionID() { }

	// RVA: 0x5B17438 Offset: 0x5B17438 VA: 0x5B17438
	public uint get_CurrentEmotionID() { }

	// RVA: 0x5B17490 Offset: 0x5B17490 VA: 0x5B17490
	public bool get_IsFreezeEmote() { }

	// RVA: 0x5B174E8 Offset: 0x5B174E8 VA: 0x5B174E8
	public void set_CurrentEmotionEffIdx(uint JMBIHKHIHFF) { }

	// RVA: 0x5B17744 Offset: 0x5B17744 VA: 0x5B17744
	public uint get_CurrentEmotionEffIdx() { }

	[CompilerGenerated]
	// RVA: 0x5B1779C Offset: 0x5B1779C VA: 0x5B1779C
	public uint get_CooperateEmoteRandSeed() { }

	[CompilerGenerated]
	// RVA: 0x5B177A4 Offset: 0x5B177A4 VA: 0x5B177A4
	public void set_CooperateEmoteRandSeed(uint JMBIHKHIHFF) { }

	// RVA: 0x5B177AC Offset: 0x5B177AC VA: 0x5B177AC
	public void SetBooyahEmotionID(uint MGLNGCPFCNP) { }

	// RVA: 0x5B1780C Offset: 0x5B1780C VA: 0x5B1780C
	public void RequireFollowCameraRotationUpdateTracing() { }

	// RVA: 0x5B17874 Offset: 0x5B17874 VA: 0x5B17874
	public bool IsTracingFollowCameraRotationUpdate() { }

	// RVA: 0x5B178CC Offset: 0x5B178CC VA: 0x5B178CC
	public bool IsFollowCameraRotationUpdateTracingFinished() { }

	// RVA: 0x5B1792C Offset: 0x5B1792C VA: 0x5B1792C
	public void UpdateFollowCameraRotationUpdateTracing(bool NGHJECKCJIF, bool KCOHNKDOMCG) { }

	[CompilerGenerated]
	// RVA: 0x5B179F0 Offset: 0x5B179F0 VA: 0x5B179F0
	protected Quaternion ELOABJFOJJF() { }

	[CompilerGenerated]
	// RVA: 0x5B17A04 Offset: 0x5B17A04 VA: 0x5B17A04
	protected void KPPPLLDLFKM(Quaternion JMBIHKHIHFF) { }

	// RVA: 0x5B17A18 Offset: 0x5B17A18 VA: 0x5B17A18
	protected void FLPPMHHLIAE(Quaternion OKGMOEJNIAC) { }

	// RVA: 0x5B17C38 Offset: 0x5B17C38 VA: 0x5B17C38
	private Player.DCOMLFDLHPO FFCLJHJOBHJ() { }

	// RVA: 0x5B17D88 Offset: 0x5B17D88 VA: 0x5B17D88
	internal void GDGFKOIDHOD() { }

	// RVA: 0x5B17F0C Offset: 0x5B17F0C VA: 0x5B17F0C
	private void GCLGBEMPIEA() { }

	// RVA: 0x5B18080 Offset: 0x5B18080 VA: 0x5B18080
	internal void GCKFLBNCCPH(FDAJGPHKDCE PJEPCEEOPMK, Collider PKINKLNLCAM) { }

	// RVA: 0x5B1846C Offset: 0x5B1846C VA: 0x5B1846C
	internal static void LBIKFIPBIOC(FDAJGPHKDCE PJEPCEEOPMK) { }

	// RVA: 0x5B18600 Offset: 0x5B18600 VA: 0x5B18600
	internal void DPKIALCPOEI(FDAJGPHKDCE PJEPCEEOPMK) { }

	// RVA: 0x5B1873C Offset: 0x5B1873C VA: 0x5B1873C
	internal void OJJEKBDLKGJ() { }

	[CompilerGenerated]
	// RVA: 0x5B18848 Offset: 0x5B18848 VA: 0x5B18848
	protected Quaternion FFMAAGIDCKF() { }

	[CompilerGenerated]
	// RVA: 0x5B1885C Offset: 0x5B1885C VA: 0x5B1885C
	protected void AKHAHOGHFFD(Quaternion JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B18870 Offset: 0x5B18870 VA: 0x5B18870
	public bool get_FriendAuxEnabled() { }

	[CompilerGenerated]
	// RVA: 0x5B18878 Offset: 0x5B18878 VA: 0x5B18878
	private void HKJPAPIGKED(bool JMBIHKHIHFF) { }

	// RVA: 0x5B18880 Offset: 0x5B18880 VA: 0x5B18880
	public void set_IsAuxAiming(bool JMBIHKHIHFF) { }

	// RVA: 0x5B18F48 Offset: 0x5B18F48 VA: 0x5B18F48
	public bool get_IsAuxAiming() { }

	// RVA: 0x5B18FA0 Offset: 0x5B18FA0 VA: 0x5B18FA0
	public bool get_NeedLerpAuxAiming() { }

	// RVA: 0x5B18FF8 Offset: 0x5B18FF8 VA: 0x5B18FF8
	public void set_NeedLerpAuxAiming(bool JMBIHKHIHFF) { }

	// RVA: 0x5B19060 Offset: 0x5B19060 VA: 0x5B19060
	public bool get_IsInBlockViewTrigger() { }

	// RVA: 0x5B190EC Offset: 0x5B190EC VA: 0x5B190EC
	public HashSet<int> get_InBlockViewTriggerSet() { }

	// RVA: 0x5B191BC Offset: 0x5B191BC VA: 0x5B191BC
	public bool get_IsBanAimAssistState() { }

	// RVA: 0x5B192A0 Offset: 0x5B192A0 VA: 0x5B192A0
	public float get_CustomGravity() { }

	// RVA: 0x5B19480 Offset: 0x5B19480 VA: 0x5B19480
	public EAimAssist get_EAimAssit() { }

	// RVA: 0x5B195E0 Offset: 0x5B195E0 VA: 0x5B195E0
	public void SetEAimAssitMode(EAimAssist GDBOOPCFANI) { }

	// RVA: 0x5B19718 Offset: 0x5B19718 VA: 0x5B19718
	public LLKDKHNLKLC GetAimAssistOnSighting() { }

	// RVA: 0x5B197D4 Offset: 0x5B197D4 VA: 0x5B197D4
	public GBLBPEIBBFE GetSightCameraRot() { }

	// RVA: 0x5B03378 Offset: 0x5B03378 VA: 0x5B03378
	public bool get_IsDieing() { }

	// RVA: 0x5B19890 Offset: 0x5B19890 VA: 0x5B19890
	public bool get_IsKnockDownKeepForwardAsAiming() { }

	// RVA: 0x5B19988 Offset: 0x5B19988 VA: 0x5B19988
	public LCHKFEMNNCB GetResureStatus() { }

	// RVA: 0x5B199E0 Offset: 0x5B199E0 VA: 0x5B199E0
	public bool get_IsRescureing() { }

	// RVA: 0x5B19A40 Offset: 0x5B19A40 VA: 0x5B19A40
	public bool get_IsRescured() { }

	// RVA: 0x5B19AA0 Offset: 0x5B19AA0 VA: 0x5B19AA0
	public MGCLLPBFNCA GetUsingRescureZoneStatus() { }

	// RVA: 0x5B19AF8 Offset: 0x5B19AF8 VA: 0x5B19AF8
	public bool get_IsUsingRescureZone() { }

	// RVA: 0x5B19B58 Offset: 0x5B19B58 VA: 0x5B19B58
	public PNENKICOHND GetPacemakerStatusStatus() { }

	// RVA: 0x5B19BB8 Offset: 0x5B19BB8 VA: 0x5B19BB8
	public bool get_IsUsingPacemaker() { }

	// RVA: 0x5B19C18 Offset: 0x5B19C18 VA: 0x5B19C18
	public bool BeRescuedAndCanBeAssisted() { }

	// RVA: 0x5B19DDC Offset: 0x5B19DDC VA: 0x5B19DDC
	public FollowCamera get_MyFollowCamera() { }

	// RVA: 0x5B19F10 Offset: 0x5B19F10 VA: 0x5B19F10
	public void set_MyFollowCamera(FollowCamera JMBIHKHIHFF) { }

	// RVA: 0x5AF85D4 Offset: 0x5AF85D4 VA: 0x5AF85D4
	public Vector3 GetChestPos(bool BBCOLEDCJHD = false) { }

	// RVA: 0x5B1A104 Offset: 0x5B1A104 VA: 0x5B1A104 Slot: 139
	public virtual Transform RootTF() { }

	// RVA: 0x5B1A21C Offset: 0x5B1A21C VA: 0x5B1A21C
	public static bool IsBoneNode(GameObject APDNDLCPIGF) { }

	// RVA: 0x5B1A3A8 Offset: 0x5B1A3A8 VA: 0x5B1A3A8 Slot: 140
	public virtual Collider get_HeadCollider() { }

	// RVA: 0x5B1A614 Offset: 0x5B1A614 VA: 0x5B1A614
	public FKGMCMAFMLK get_PersistCounterManager() { }

	// RVA: 0x5B02574 Offset: 0x5B02574 VA: 0x5B02574
	public NewPlayerAnimationSystemComponent get_NewAnimComponent() { }

	// RVA: 0x5B1A66C Offset: 0x5B1A66C VA: 0x5B1A66C
	public AvatarManager get_AvatarMag() { }

	// RVA: 0x5B1A6C4 Offset: 0x5B1A6C4 VA: 0x5B1A6C4
	public IceWallMakerData get_CurIceWallMakerData() { }

	// RVA: 0x5B1A71C Offset: 0x5B1A71C VA: 0x5B1A71C
	public AvatarManager GetAvatarManager() { }

	// RVA: 0x5AF0D10 Offset: 0x5AF0D10 VA: 0x5AF0D10
	public PlayerAttributes get_Attributes() { }

	[CompilerGenerated]
	// RVA: 0x5B1AA44 Offset: 0x5B1AA44 VA: 0x5B1AA44
	public bool get_LoopPlayEmotion() { }

	[CompilerGenerated]
	// RVA: 0x5B1AA4C Offset: 0x5B1AA4C VA: 0x5B1AA4C
	public void set_LoopPlayEmotion(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B1AA54 Offset: 0x5B1AA54 VA: 0x5B1AA54
	public bool get_IsLoopingPlayEmotion() { }

	[CompilerGenerated]
	// RVA: 0x5B1AA5C Offset: 0x5B1AA5C VA: 0x5B1AA5C
	public void set_IsLoopingPlayEmotion(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1AA64 Offset: 0x5B1AA64 VA: 0x5B1AA64
	public Transform get_WeaponMountTF() { }

	// RVA: 0x5B1AB68 Offset: 0x5B1AB68 VA: 0x5B1AB68
	public Transform get_WeaponSecondaryMountTF() { }

	// RVA: 0x5B1AC74 Offset: 0x5B1AC74 VA: 0x5B1AC74
	public Transform get_LeftDummyWeaponMountTF() { }

	// RVA: 0x5B1B47C Offset: 0x5B1B47C VA: 0x5B1B47C
	public Transform get_RightHandTF() { }

	// RVA: 0x5B1B378 Offset: 0x5B1B378 VA: 0x5B1B378
	public Transform get_LeftHandTF() { }

	// RVA: 0x5B1B580 Offset: 0x5B1B580 VA: 0x5B1B580
	public Transform get_LeftForeArmTF() { }

	// RVA: 0x5B1B684 Offset: 0x5B1B684 VA: 0x5B1B684
	public Transform get_RightForeArmTF() { }

	// RVA: 0x5B1B788 Offset: 0x5B1B788 VA: 0x5B1B788
	public Transform get_LeftWeaponTF() { }

	// RVA: 0x5B1B88C Offset: 0x5B1B88C VA: 0x5B1B88C
	public NavMeshAgent get_NavMeshAgent() { }

	[CompilerGenerated]
	// RVA: 0x5B1B8EC Offset: 0x5B1B8EC VA: 0x5B1B8EC
	public NetworkPet get_Pet() { }

	[CompilerGenerated]
	// RVA: 0x5B1B8F4 Offset: 0x5B1B8F4 VA: 0x5B1B8F4
	public void set_Pet(NetworkPet JMBIHKHIHFF) { }

	// RVA: 0x5B1B900 Offset: 0x5B1B900 VA: 0x5B1B900
	public bool get_IsPetHiddenByLocalPlayer() { }

	// RVA: 0x5B1B958 Offset: 0x5B1B958 VA: 0x5B1B958
	public void set_IsPetHiddenByLocalPlayer(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1B9B8 Offset: 0x5B1B9B8 VA: 0x5B1B9B8
	public bool get_HaveDamageAdditionBuffForOni() { }

	// RVA: 0x5B1BA18 Offset: 0x5B1BA18 VA: 0x5B1BA18
	private void PPDBLAHOFBP(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B1BB08 Offset: 0x5B1BB08 VA: 0x5B1BB08
	public bool get_HaveOniQuest() { }

	[CompilerGenerated]
	// RVA: 0x5B1BB10 Offset: 0x5B1BB10 VA: 0x5B1BB10
	public void set_HaveOniQuest(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1BB18 Offset: 0x5B1BB18 VA: 0x5B1BB18
	public void set_HasEagleSkill(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1BC3C Offset: 0x5B1BC3C VA: 0x5B1BC3C
	public bool get_HasEagleSkill() { }

	[CompilerGenerated]
	// RVA: 0x5B1BC94 Offset: 0x5B1BC94 VA: 0x5B1BC94
	public void set_HasShowBountyBoxUnlockEffect(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B1BC9C Offset: 0x5B1BC9C VA: 0x5B1BC9C
	public bool get_HasShowBountyBoxUnlockEffect() { }

	[CompilerGenerated]
	// RVA: 0x5B1BCA4 Offset: 0x5B1BCA4 VA: 0x5B1BCA4
	public void set_IgnoreAimAssistType(uint JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B1BCAC Offset: 0x5B1BCAC VA: 0x5B1BCAC
	public uint get_IgnoreAimAssistType() { }

	// RVA: 0x5B1BCB4 Offset: 0x5B1BCB4 VA: 0x5B1BCB4
	public void set_LastStartJumpTime(float JMBIHKHIHFF) { }

	// RVA: 0x5B1BD28 Offset: 0x5B1BD28 VA: 0x5B1BD28
	public float get_LastStartJumpTime() { }

	// RVA: 0x5B1BD80 Offset: 0x5B1BD80 VA: 0x5B1BD80
	public void set_LastStartJumpPos(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x5B1BE18 Offset: 0x5B1BE18 VA: 0x5B1BE18
	public Vector3 get_LastStartJumpPos() { }

	// RVA: 0x5B1BE7C Offset: 0x5B1BE7C VA: 0x5B1BE7C
	public void ResetHitFlyGetUpSpeed() { }

	// RVA: 0x5B1BEE8 Offset: 0x5B1BEE8 VA: 0x5B1BEE8
	public void ResetHitFlyInfo() { }

	// RVA: 0x5B1BF54 Offset: 0x5B1BF54 VA: 0x5B1BF54
	public bool get_IsHitFlyByPumpkinBoss() { }

	// RVA: 0x5B1BFAC Offset: 0x5B1BFAC VA: 0x5B1BFAC
	public void NotifyPumpkinBossDamage() { }

	// RVA: 0x5B1C088 Offset: 0x5B1C088 VA: 0x5B1C088 Slot: 141
	public virtual bool get_IsRecoveringFromHitFly() { }

	// RVA: 0x5B1C17C Offset: 0x5B1C17C VA: 0x5B1C17C
	public bool get_InFallingState() { }

	// RVA: 0x5B1C1E8 Offset: 0x5B1C1E8 VA: 0x5B1C1E8
	public bool get_InParachutState() { }

	// RVA: 0x5B1C25C Offset: 0x5B1C25C VA: 0x5B1C25C
	public void ResetSwapWeaponTime() { }

	// RVA: 0x5B1C2C0 Offset: 0x5B1C2C0 VA: 0x5B1C2C0
	public bool get_InSwapWeaponCD() { }

	// RVA: 0x5B1C380 Offset: 0x5B1C380 VA: 0x5B1C380
	public bool get_WaitForForceSync() { }

	// RVA: 0x5B1C3E0 Offset: 0x5B1C3E0 VA: 0x5B1C3E0
	public void SetAimRotation(Quaternion OKGMOEJNIAC, bool NODDCEDMCOL = true) { }

	[CompilerGenerated]
	// RVA: 0x5B1C57C Offset: 0x5B1C57C VA: 0x5B1C57C
	public bool get_IsPrepareAttack() { }

	[CompilerGenerated]
	// RVA: 0x5B1C584 Offset: 0x5B1C584 VA: 0x5B1C584
	public void set_IsPrepareAttack(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1C58C Offset: 0x5B1C58C VA: 0x5B1C58C
	public Player.CEIIKFIIFHB get_CancelHudTarget() { }

	// RVA: 0x5B1C5EC Offset: 0x5B1C5EC VA: 0x5B1C5EC
	public void ReleaseCancelTargetExcept(Player.CEIIKFIIFHB AKABBNMIHHD) { }

	// RVA: 0x5B1C6C4 Offset: 0x5B1C6C4 VA: 0x5B1C6C4
	public Player.CEIIKFIIFHB GetCancelTarget() { }

	// RVA: 0x5B1C71C Offset: 0x5B1C71C VA: 0x5B1C71C
	private bool EENCCPLONIG(LKPCMJACNML PMKFHBDMDIE) { }

	[IDTag(0)]
	// RVA: 0x5B1C7CC Offset: 0x5B1C7CC VA: 0x5B1C7CC
	private bool KKFBJJANDCC(int HJDJFBHCNLJ, List<int> CCCENHGFICG) { }

	[IDTag(1)]
	// RVA: 0x5B1C934 Offset: 0x5B1C934 VA: 0x5B1C934
	private bool KKFBJJANDCC(PBJFPNMNEIK BMAAIPMCDNF) { }

	// RVA: 0x5B1CA3C Offset: 0x5B1CA3C VA: 0x5B1CA3C
	public void ExecutePendingGrenadeSwapWeapon() { }

	// RVA: 0x5B1CB84 Offset: 0x5B1CB84 VA: 0x5B1CB84
	public void ClearPendingGrenadeSwapWeapon() { }

	// RVA: 0x5B1CBE8 Offset: 0x5B1CBE8 VA: 0x5B1CBE8
	public void SetCancelTargetTriggered() { }

	// RVA: 0x5B1CD24 Offset: 0x5B1CD24 VA: 0x5B1CD24
	public void SetCancelTargetPressed(bool LJMBOHFBEAK, Player.CEIIKFIIFHB CCPIDIPIAJB) { }

	// RVA: 0x5B1CEEC Offset: 0x5B1CEEC VA: 0x5B1CEEC
	public EntityInfo get_CurTriggeredEntityInfo() { }

	// RVA: 0x5B1CF58 Offset: 0x5B1CF58 VA: 0x5B1CF58
	public Player.JILFIOFILDJ get_CurTriggerEntityInfoDetailed() { }

	// RVA: 0x5B1D014 Offset: 0x5B1D014 VA: 0x5B1D014
	public EntityInfo get_CurTriggeredPickUpEntityInfo() { }

	// RVA: 0x5B1D080 Offset: 0x5B1D080 VA: 0x5B1D080
	public bool get_IsInRoom() { }

	// RVA: 0x5B1D1CC Offset: 0x5B1D1CC VA: 0x5B1D1CC
	public bool get_IsInShoal() { }

	// RVA: 0x5B1D254 Offset: 0x5B1D254 VA: 0x5B1D254
	public bool get_IsInWater() { }

	// RVA: 0x5B1D2DC Offset: 0x5B1D2DC VA: 0x5B1D2DC
	public bool get_IsInClimbTrigger() { }

	// RVA: 0x5B1D364 Offset: 0x5B1D364 VA: 0x5B1D364
	public bool get_IsInBattleZone() { }

	// RVA: 0x5B1D528 Offset: 0x5B1D528 VA: 0x5B1D528
	public bool get_IsInShootingRange() { }

	// RVA: 0x5B1D58C Offset: 0x5B1D58C VA: 0x5B1D58C
	public bool get_IsInSocialZone() { }

	// RVA: 0x5B1D5F0 Offset: 0x5B1D5F0 VA: 0x5B1D5F0
	public bool get_IsInVideioRoom() { }

	// RVA: 0x5B1D65C Offset: 0x5B1D65C VA: 0x5B1D65C
	public bool get_IsInIceWallPractice() { }

	// RVA: 0x5B1D6C0 Offset: 0x5B1D6C0 VA: 0x5B1D6C0
	public bool get_IsInBoxingZone() { }

	// RVA: 0x5B1D724 Offset: 0x5B1D724 VA: 0x5B1D724
	public bool get_IsInZepplinZone() { }

	// RVA: 0x5B1D788 Offset: 0x5B1D788 VA: 0x5B1D788
	public bool get_IsInSkyFallingZone() { }

	// RVA: 0x5B1D7EC Offset: 0x5B1D7EC VA: 0x5B1D7EC
	public bool get_IsInGrenadePractice() { }

	// RVA: 0x5B1D850 Offset: 0x5B1D850 VA: 0x5B1D850
	public bool get_IsInBoybandBRoom() { }

	// RVA: 0x5B1D8BC Offset: 0x5B1D8BC VA: 0x5B1D8BC
	public bool get_IsInFootballField() { }

	// RVA: 0x5B1D920 Offset: 0x5B1D920 VA: 0x5B1D920
	public bool get_IsInRacingZone() { }

	// RVA: 0x5B1D98C Offset: 0x5B1D98C VA: 0x5B1D98C
	public void set_GrapplingHook(LevelGrapplingHook JMBIHKHIHFF) { }

	// RVA: 0x5B1D9F4 Offset: 0x5B1D9F4 VA: 0x5B1D9F4
	public LevelGrapplingHook get_GrapplingHook() { }

	// RVA: 0x5B1DA4C Offset: 0x5B1DA4C VA: 0x5B1DA4C
	public int get_CurrentRailStropIndex() { }

	// RVA: 0x5B1DAA4 Offset: 0x5B1DAA4 VA: 0x5B1DAA4
	public void set_CurrentRailStropIndex(int JMBIHKHIHFF) { }

	// RVA: 0x5B1DB0C Offset: 0x5B1DB0C VA: 0x5B1DB0C
	public float get_CurrentRailStropProgRate() { }

	// RVA: 0x5B1DB6C Offset: 0x5B1DB6C VA: 0x5B1DB6C
	public void set_CurrentRailStropProgRate(float JMBIHKHIHFF) { }

	// RVA: 0x5B1DBE0 Offset: 0x5B1DBE0 VA: 0x5B1DBE0
	public bool get_IsRailStropForwardDir() { }

	// RVA: 0x5B1DC38 Offset: 0x5B1DC38 VA: 0x5B1DC38
	public void set_IsRailStropForwardDir(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1DCA0 Offset: 0x5B1DCA0 VA: 0x5B1DCA0
	public void set_SwingSpider(LevelSwingSpider JMBIHKHIHFF) { }

	// RVA: 0x5B1DD08 Offset: 0x5B1DD08 VA: 0x5B1DD08
	public LevelSwingSpider get_SwingSpider() { }

	// RVA: 0x5B1DD60 Offset: 0x5B1DD60 VA: 0x5B1DD60
	public bool get_IsReallyDead() { }

	[CompilerGenerated]
	// RVA: 0x5B1DDE4 Offset: 0x5B1DDE4 VA: 0x5B1DDE4
	public bool get_IsPendingRevive() { }

	[CompilerGenerated]
	// RVA: 0x5B1DDEC Offset: 0x5B1DDEC VA: 0x5B1DDEC
	protected void KJDJFCGKBGI(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1DDF4 Offset: 0x5B1DDF4 VA: 0x5B1DDF4
	public void SetIsPendingRevive(bool HHEEPLBDBFB) { }

	[CompilerGenerated]
	// RVA: 0x5B1DE54 Offset: 0x5B1DE54 VA: 0x5B1DE54
	public bool get_HaveRevived() { }

	[CompilerGenerated]
	// RVA: 0x5B1DE5C Offset: 0x5B1DE5C VA: 0x5B1DE5C
	public void set_HaveRevived(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B1DE64 Offset: 0x5B1DE64 VA: 0x5B1DE64
	public bool get_HasShowPCReviveEffect() { }

	[CompilerGenerated]
	// RVA: 0x5B1DE6C Offset: 0x5B1DE6C VA: 0x5B1DE6C
	public void set_HasShowPCReviveEffect(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B1DE74 Offset: 0x5B1DE74 VA: 0x5B1DE74
	public bool get_IsInCutscene() { }

	[CompilerGenerated]
	// RVA: 0x5B1DE7C Offset: 0x5B1DE7C VA: 0x5B1DE7C
	public void set_IsInCutscene(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B1DE84 Offset: 0x5B1DE84 VA: 0x5B1DE84
	public bool get_IsOnlyAllowLeftAndRightInput() { }

	[CompilerGenerated]
	// RVA: 0x5B1DE8C Offset: 0x5B1DE8C VA: 0x5B1DE8C
	public void set_IsOnlyAllowLeftAndRightInput(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B1DE94 Offset: 0x5B1DE94 VA: 0x5B1DE94
	public bool get_InPhysicFreeze() { }

	[CompilerGenerated]
	// RVA: 0x5B1DE9C Offset: 0x5B1DE9C VA: 0x5B1DE9C
	public void set_InPhysicFreeze(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B1DEA4 Offset: 0x5B1DEA4 VA: 0x5B1DEA4
	public bool get_IsFixedUpdated() { }

	[CompilerGenerated]
	// RVA: 0x5B1DEAC Offset: 0x5B1DEAC VA: 0x5B1DEAC
	private void HGEGILCCPFH(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B1DEB4 Offset: 0x5B1DEB4 VA: 0x5B1DEB4
	public bool get_IsLag() { }

	[CompilerGenerated]
	// RVA: 0x5B1DEBC Offset: 0x5B1DEBC VA: 0x5B1DEBC
	public void set_IsLag(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1DEC4 Offset: 0x5B1DEC4 VA: 0x5B1DEC4
	public bool get_IsWeaponCombined() { }

	// RVA: 0x5B1DF24 Offset: 0x5B1DF24 VA: 0x5B1DF24
	public bool get_IsWeaponCombineLocked() { }

	[CompilerGenerated]
	// RVA: 0x5B1DF8C Offset: 0x5B1DF8C VA: 0x5B1DF8C
	public bool get_IsPauseAnim() { }

	[CompilerGenerated]
	// RVA: 0x5B1DF94 Offset: 0x5B1DF94 VA: 0x5B1DF94
	public void set_IsPauseAnim(bool JMBIHKHIHFF) { }

	// RVA: 0x5AF7D18 Offset: 0x5AF7D18 VA: 0x5AF7D18
	public bool get_IsDriver() { }

	// RVA: 0x5B1DF9C Offset: 0x5B1DF9C VA: 0x5B1DF9C
	public bool get_IsPassenger() { }

	[CompilerGenerated]
	// RVA: 0x5B1E0E8 Offset: 0x5B1E0E8 VA: 0x5B1E0E8
	public bool get_IsExchangingSeat() { }

	[CompilerGenerated]
	// RVA: 0x5B1E0F0 Offset: 0x5B1E0F0 VA: 0x5B1E0F0
	public void set_IsExchangingSeat(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1E0F8 Offset: 0x5B1E0F8 VA: 0x5B1E0F8 Slot: 102
	public Vehicle VehicleIAmIn() { }

	// RVA: 0x5B1E150 Offset: 0x5B1E150 VA: 0x5B1E150
	public bool UseBountyMotoVehicleFireController() { }

	// RVA: 0x5B1E31C Offset: 0x5B1E31C VA: 0x5B1E31C Slot: 103
	public bool IsPassengerInVehicleCanFire() { }

	// RVA: 0x5B1E52C Offset: 0x5B1E52C VA: 0x5B1E52C
	protected bool IPGLAHGGBCH() { }

	// RVA: 0x5B1E634 Offset: 0x5B1E634 VA: 0x5B1E634
	protected bool EHEGKHHKGLO() { }

	// RVA: 0x5B1E8E8 Offset: 0x5B1E8E8 VA: 0x5B1E8E8
	protected bool DNAHEHJENHF() { }

	// RVA: 0x5B1EA7C Offset: 0x5B1EA7C VA: 0x5B1EA7C
	public bool ShouldDisableAimAssistInVehicle() { }

	// RVA: 0x5B1EB74 Offset: 0x5B1EB74 VA: 0x5B1EB74
	public bool get_PlayerInBuildingArea() { }

	// RVA: 0x5B1EBD4 Offset: 0x5B1EBD4 VA: 0x5B1EBD4
	public void set_PlayerInBuildingArea(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1EC3C Offset: 0x5B1EC3C VA: 0x5B1EC3C
	public bool get_PlayerInMusicElement() { }

	// RVA: 0x5B1EC94 Offset: 0x5B1EC94 VA: 0x5B1EC94
	public void set_PlayerInMusicElement(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1ECFC Offset: 0x5B1ECFC VA: 0x5B1ECFC
	public bool get_VehicleChipEnable() { }

	// RVA: 0x5B1ED5C Offset: 0x5B1ED5C VA: 0x5B1ED5C
	public void set_VehicleChipEnable(bool JMBIHKHIHFF) { }

	// RVA: 0x5B1EDBC Offset: 0x5B1EDBC VA: 0x5B1EDBC
	public bool IsDriverInVehicleCanFire() { }

	// RVA: 0x5B1E724 Offset: 0x5B1E724 VA: 0x5B1E724 Slot: 104
	public bool IsVehicleSupportDriverWeaponFire() { }

	// RVA: 0x5B1EF6C Offset: 0x5B1EF6C VA: 0x5B1EF6C
	public bool IsInVechileCanWeaponFire() { }

	// RVA: 0x5B1F148 Offset: 0x5B1F148 VA: 0x5B1F148
	public LevelChair get_ChairIAmOn() { }

	// RVA: 0x5B1F1A0 Offset: 0x5B1F1A0 VA: 0x5B1F1A0
	public LevelSeesaw get_SeesawIAmOn() { }

	// RVA: 0x5B1F1F8 Offset: 0x5B1F1F8 VA: 0x5B1F1F8
	public int get_CurrentSeesawSeatIndex() { }

	// RVA: 0x5B1F250 Offset: 0x5B1F250 VA: 0x5B1F250
	public bool IsInSitting() { }

	// RVA: 0x5B09CAC Offset: 0x5B09CAC VA: 0x5B09CAC Slot: 107
	public bool IsInCatapult() { }

	// RVA: 0x5B1F350 Offset: 0x5B1F350 VA: 0x5B1F350 Slot: 142
	public virtual bool IsInBlackHoleAbsorb() { }

	// RVA: 0x5B09DAC Offset: 0x5B09DAC VA: 0x5B09DAC
	public bool IsInCannon() { }

	// RVA: 0x5B1F3A4 Offset: 0x5B1F3A4 VA: 0x5B1F3A4
	public bool CanUseCannon() { }

	// RVA: 0x5B1F404 Offset: 0x5B1F404 VA: 0x5B1F404
	public bool IsUseSpaceShield() { }

	// RVA: 0x5B1F5A8 Offset: 0x5B1F5A8 VA: 0x5B1F5A8
	public LevelCatapult GetCatapultIAmIn() { }

	// RVA: 0x5B1F600 Offset: 0x5B1F600 VA: 0x5B1F600
	public bool get_IsCatapultBlockingPreparation() { }

	// RVA: 0x5B1F7AC Offset: 0x5B1F7AC VA: 0x5B1F7AC
	public LevelCannon GetCannonIAmIn() { }

	// RVA: 0x5B1F804 Offset: 0x5B1F804 VA: 0x5B1F804
	public int get_InVehiclePose() { }

	// RVA: 0x5B1F900 Offset: 0x5B1F900 VA: 0x5B1F900
	public AnimationID get_InVehicleAnim() { }

	// RVA: 0x5B033D8 Offset: 0x5B033D8 VA: 0x5B033D8
	public bool get_IsParachuting() { }

	// RVA: 0x5B13C70 Offset: 0x5B13C70 VA: 0x5B13C70
	public Transform get_SpineBoneTransform() { }

	// RVA: 0x5AFD628 Offset: 0x5AFD628 VA: 0x5AFD628
	public Transform get_RootTransform() { }

	// RVA: 0x5B1FA30 Offset: 0x5B1FA30 VA: 0x5B1FA30
	public Transform get_BipTransform() { }

	// RVA: 0x5B1FB84 Offset: 0x5B1FB84 VA: 0x5B1FB84 Slot: 143
	public Transform get_BoneRootTransform() { }

	// RVA: 0x5AFEFF4 Offset: 0x5AFEFF4 VA: 0x5AFEFF4
	public Transform get_ShoulderBoneTransform() { }

	// RVA: 0x5B1FCD8 Offset: 0x5B1FCD8 VA: 0x5B1FCD8
	public Transform get_RightLegBoneTransform() { }

	// RVA: 0x5B1FE2C Offset: 0x5B1FE2C VA: 0x5B1FE2C
	public Transform get_HipsBoneTransform() { }

	// RVA: 0x5B1FF80 Offset: 0x5B1FF80 VA: 0x5B1FF80
	public Transform get_BipBoneTransform() { }

	// RVA: 0x5B200D4 Offset: 0x5B200D4 VA: 0x5B200D4
	public Transform get_HeadBoneTransform() { }

	// RVA: 0x5B20228 Offset: 0x5B20228 VA: 0x5B20228
	public Transform get_BoneLeftWeapon() { }

	// RVA: 0x5B03444 Offset: 0x5B03444 VA: 0x5B03444
	public bool get_IsSkyDiving() { }

	// RVA: 0x5B20384 Offset: 0x5B20384 VA: 0x5B20384
	public bool get_IsFastFalling() { }

	// RVA: 0x5B20420 Offset: 0x5B20420 VA: 0x5B20420
	public bool get_IsSlideOffFalling() { }

	// RVA: 0x5B03E74 Offset: 0x5B03E74 VA: 0x5B03E74
	public bool get_IsInSlideState() { }

	// RVA: 0x5B2055C Offset: 0x5B2055C VA: 0x5B2055C
	public bool get_IsSlideRunning() { }

	// RVA: 0x5B205C0 Offset: 0x5B205C0 VA: 0x5B205C0
	public bool get_IsSlideFalling() { }

	// RVA: 0x5B20624 Offset: 0x5B20624 VA: 0x5B20624
	public bool get_IsOnFerrisWheel() { }

	// RVA: 0x5B20690 Offset: 0x5B20690 VA: 0x5B20690
	public bool get_IsOnBoard() { }

	// RVA: 0x5B20800 Offset: 0x5B20800 VA: 0x5B20800
	public bool get_CanWholeBodyAttack() { }

	// RVA: 0x5B0F3B0 Offset: 0x5B0F3B0 VA: 0x5B0F3B0
	public bool get_IsWalkingState() { }

	// RVA: 0x5B20900 Offset: 0x5B20900 VA: 0x5B20900
	public bool get_IsWalking() { }

	// RVA: 0x5B20980 Offset: 0x5B20980 VA: 0x5B20980
	public bool get_IsPoseFallingHigh() { }

	// RVA: 0x5B19240 Offset: 0x5B19240 VA: 0x5B19240
	public bool get_IsJumpPadFalling() { }

	// RVA: 0x5B034B0 Offset: 0x5B034B0 VA: 0x5B034B0
	public bool get_IsFallingHigh() { }

	// RVA: 0x5B209E8 Offset: 0x5B209E8 VA: 0x5B209E8
	public bool get_IsFallingLow() { }

	// RVA: 0x5B20A48 Offset: 0x5B20A48 VA: 0x5B20A48
	public bool get_IsFallingStanding() { }

	// RVA: 0x5B20AA8 Offset: 0x5B20AA8 VA: 0x5B20AA8
	public bool get_IsSkyDashing() { }

	// RVA: 0x5B20B00 Offset: 0x5B20B00 VA: 0x5B20B00
	public void set_IsSkyDashing(bool JMBIHKHIHFF) { }

	// RVA: 0x5B07774 Offset: 0x5B07774 VA: 0x5B07774
	public bool get_IsDashing() { }

	// RVA: 0x5B20DB0 Offset: 0x5B20DB0 VA: 0x5B20DB0
	public bool get_IsPartyDance() { }

	[CompilerGenerated]
	// RVA: 0x5B20E10 Offset: 0x5B20E10 VA: 0x5B20E10
	public bool get_IsWearingCamouflage() { }

	[CompilerGenerated]
	// RVA: 0x5B20E18 Offset: 0x5B20E18 VA: 0x5B20E18
	public void set_IsWearingCamouflage(bool JMBIHKHIHFF) { }

	// RVA: 0x5B20E20 Offset: 0x5B20E20 VA: 0x5B20E20
	public bool get_IsInhalering() { }

	// RVA: 0x5B20E78 Offset: 0x5B20E78 VA: 0x5B20E78
	public bool get_IsInCanUseInhalerState() { }

	[CompilerGenerated]
	// RVA: 0x5B21204 Offset: 0x5B21204 VA: 0x5B21204
	public bool get_IsAdmin() { }

	[CompilerGenerated]
	// RVA: 0x5B2120C Offset: 0x5B2120C VA: 0x5B2120C
	protected void DDDALLELAGM(bool JMBIHKHIHFF) { }

	// RVA: 0x5B21214 Offset: 0x5B21214 VA: 0x5B21214 Slot: 70
	public override bool IsVisible() { }

	// RVA: 0x5B21278 Offset: 0x5B21278 VA: 0x5B21278
	public bool IsVisibleByFlag(uint GCDNEOOIDCF) { }

	// RVA: 0x5B212E4 Offset: 0x5B212E4 VA: 0x5B212E4
	public bool IsFPPVisible() { }

	// RVA: 0x5B21350 Offset: 0x5B21350 VA: 0x5B21350
	private uint CHHAAJMLFBH() { }

	// RVA: 0x5B213B4 Offset: 0x5B213B4 VA: 0x5B213B4
	public BitArrayBoolean CloneCurrentVisible() { }

	// RVA: 0x5B214E4 Offset: 0x5B214E4 VA: 0x5B214E4
	public bool IsOnlyFlagHidePlayer(uint GCDNEOOIDCF) { }

	// RVA: 0x5B21580 Offset: 0x5B21580 VA: 0x5B21580
	public List<GJGHHDOCGBM> get_Skills() { }

	// RVA: 0x5B215D8 Offset: 0x5B215D8 VA: 0x5B215D8
	public bool get_IsBotAgentDebug() { }

	// RVA: 0x5B2162C Offset: 0x5B2162C VA: 0x5B2162C
	public void set_IsBotAgentDebug(bool JMBIHKHIHFF) { }

	// RVA: 0x5B21694 Offset: 0x5B21694 VA: 0x5B21694
	public bool get_IsHangUpBotAgent() { }

	// RVA: 0x5B216EC Offset: 0x5B216EC VA: 0x5B216EC
	public void set_IsHangUpBotAgent(bool JMBIHKHIHFF) { }

	// RVA: 0x5B2174C Offset: 0x5B2174C VA: 0x5B2174C
	public bool IsOnlineBotAgent() { }

	// RVA: 0x5B21810 Offset: 0x5B21810 VA: 0x5B21810
	public CapsuleHuman get_CapsuleHuman() { }

	// RVA: 0x5B21870 Offset: 0x5B21870 VA: 0x5B21870
	public void SetSniperFireCollider(CapsuleCollider PKINKLNLCAM) { }

	// RVA: 0x5B21940 Offset: 0x5B21940 VA: 0x5B21940
	internal static void CHPMDAMBFJB(Collider PKINKLNLCAM) { }

	// RVA: 0x5B21A9C Offset: 0x5B21A9C VA: 0x5B21A9C
	public List<CapsuleCollider> get_FireColliders() { }

	// RVA: 0x5B21AFC Offset: 0x5B21AFC VA: 0x5B21AFC
	private void KLLJLABAOAH() { }

	// RVA: 0x5B21B58 Offset: 0x5B21B58 VA: 0x5B21B58
	private void GAHKAPAHEAH() { }

	// RVA: 0x5B21BB4 Offset: 0x5B21BB4 VA: 0x5B21BB4
	public LevelLockBountyVehicle get_LockBountyVehicleIAmIn() { }

	// RVA: 0x5B21C0C Offset: 0x5B21C0C VA: 0x5B21C0C
	public LevelTeamGatherPoint get_LevelTeamGatherPointIAmIn() { }

	// RVA: 0x5B21C64 Offset: 0x5B21C64 VA: 0x5B21C64
	public LevelBountyBox get_BountyBoxIAmIn() { }

	// RVA: 0x5B21CBC Offset: 0x5B21CBC VA: 0x5B21CBC
	public LevelWeRunBox get_LevelWeRunBoxIAmIn() { }

	// RVA: 0x5B21D1C Offset: 0x5B21D1C VA: 0x5B21D1C
	public LevelTriggerHumanTire get_CurrentHumanTireIAmIn() { }

	// RVA: 0x5B21DD0 Offset: 0x5B21DD0 VA: 0x5B21DD0
	public LMKOFLDAPDC get_GameMissionManager() { }

	// RVA: 0x5B21E28 Offset: 0x5B21E28 VA: 0x5B21E28
	public bool CanHumanTireJump() { }

	// RVA: 0x5B223A0 Offset: 0x5B223A0 VA: 0x5B223A0
	public static Player.COGAFBDFOMJ GetReasonFromRescueMethod(MNLACJJKGDP BNJHGGIFGFF) { }

	// RVA: 0x5B2241C Offset: 0x5B2241C VA: 0x5B2241C
	public Player.COGAFBDFOMJ get_PlayerRescureReason() { }

	// RVA: 0x5B2247C Offset: 0x5B2247C VA: 0x5B2247C
	public void set_PlayerRescureReason(Player.COGAFBDFOMJ JMBIHKHIHFF) { }

	// RVA: 0x5B224DC Offset: 0x5B224DC VA: 0x5B224DC Slot: 71
	public override bool IsStreamerVisible() { }

	// RVA: 0x5B225F4 Offset: 0x5B225F4 VA: 0x5B225F4
	public bool IsPartialVisible(uint GCDNEOOIDCF) { }

	// RVA: 0x5B22660 Offset: 0x5B22660 VA: 0x5B22660 Slot: 144
	public virtual BaseProfileInfo PlayerBaseProfile() { }

	// RVA: 0x5B226B8 Offset: 0x5B226B8 VA: 0x5B226B8 Slot: 145
	public virtual bool IsWatching() { }

	[CompilerGenerated]
	// RVA: 0x5B2270C Offset: 0x5B2270C VA: 0x5B2270C
	protected void NMOKDHEFJJE(uint JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B22714 Offset: 0x5B22714 VA: 0x5B22714
	public uint get_Role() { }

	[CompilerGenerated]
	// RVA: 0x5B2271C Offset: 0x5B2271C VA: 0x5B2271C
	protected void HAKJBFHKMNI(BadgeInfoInGame JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B22728 Offset: 0x5B22728 VA: 0x5B22728
	public BadgeInfoInGame get_BadgeInfoInGame() { }

	[CompilerGenerated]
	// RVA: 0x5B22730 Offset: 0x5B22730 VA: 0x5B22730
	protected void BFHAFMHCEHE(JIGDCKPCMFL JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B2273C Offset: 0x5B2273C VA: 0x5B2273C
	public JIGDCKPCMFL get_BrAuthInfo() { }

	[CompilerGenerated]
	// RVA: 0x5B22744 Offset: 0x5B22744 VA: 0x5B22744
	protected void OLADJFIEFDC(JIGDCKPCMFL JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B22750 Offset: 0x5B22750 VA: 0x5B22750
	public JIGDCKPCMFL get_TrAuthInfo() { }

	[CompilerGenerated]
	// RVA: 0x5B22758 Offset: 0x5B22758 VA: 0x5B22758
	protected void DEBCNPKBDPH(MBPKCJJNBOL JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B22764 Offset: 0x5B22764 VA: 0x5B22764
	public MBPKCJJNBOL get_TextChatSetting() { }

	[CompilerGenerated]
	// RVA: 0x5B2276C Offset: 0x5B2276C VA: 0x5B2276C
	protected void BMMDPMHNBGE(GFKLEBHDMNP JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5B22778 Offset: 0x5B22778 VA: 0x5B22778
	public GFKLEBHDMNP get_VoiceChatSetting() { }

	// RVA: 0x5B22780 Offset: 0x5B22780 VA: 0x5B22780
	public float get_TeleportDoorUseCDEndTime() { }

	// RVA: 0x5B227D8 Offset: 0x5B227D8 VA: 0x5B227D8
	public void set_TeleportDoorUseCDEndTime(float JMBIHKHIHFF) { }

	// RVA: 0x5B22844 Offset: 0x5B22844 VA: 0x5B22844
	public float get_TeleportDoorUseCD() { }

	// RVA: 0x5B2289C Offset: 0x5B2289C VA: 0x5B2289C
	public void set_TeleportDoorUseCD(float JMBIHKHIHFF) { }

	// RVA: 0x5B22908 Offset: 0x5B22908 VA: 0x5B22908
	public float get_IIVTeleportDoorUseCDEndTime() { }

	// RVA: 0x5B22960 Offset: 0x5B22960 VA: 0x5B22960
	public void set_IIVTeleportDoorUseCDEndTime(float JMBIHKHIHFF) { }

	// RVA: 0x5B229CC Offset: 0x5B229CC VA: 0x5B229CC
	public float get_IIVTeleportDoorLastUseTime() { }

	// RVA: 0x5B22A2C Offset: 0x5B22A2C VA: 0x5B22A2C
	public void set_IIVTeleportDoorLastUseTime(float JMBIHKHIHFF) { }

	// RVA: 0x5B22AA0 Offset: 0x5B22AA0 VA: 0x5B22AA0
	public bool get_CanUseDriftBottle() { }

	// RVA: 0x5B22AF8 Offset: 0x5B22AF8 VA: 0x5B22AF8
	public void set_CanUseDriftBottle(bool JMBIHKHIHFF) { }

	// RVA: 0x5B22B58 Offset: 0x5B22B58 VA: 0x5B22B58
	public bool get_SwitchToGrenadeBeforeFire() { }

	// RVA: -1 Offset: -1
	public static Player CreatePlayer<T>(Transform DNJDEBJMCGP, ulong DAIHBNJBKAA, ulong PEHKEMDHFLE, HMGPJFPFGNN FOJGBPIKPAM, bool PGEGJPOPKGE = false, object MHOINGDMEHF, bool IAAALLMOHII = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7987638 Offset: 0x7987638 VA: 0x7987638
	|-Player.CreatePlayer<object>
	*/

	// RVA: 0x5B22BB8 Offset: 0x5B22BB8 VA: 0x5B22BB8 Slot: 10
	public override void InitEntityInfo() { }

	// RVA: 0x5B22CE8 Offset: 0x5B22CE8 VA: 0x5B22CE8
	private void MCOEGEPBDNC(object[] BHALEMFNGJN) { }

	// RVA: 0x5B22E28 Offset: 0x5B22E28 VA: 0x5B22E28
	public void CreateCapsuleHuman() { }

	// RVA: 0x5B23024 Offset: 0x5B23024 VA: 0x5B23024 Slot: 21
	public override void OnReUse() { }

	// RVA: 0x5B232D8 Offset: 0x5B232D8 VA: 0x5B232D8 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x5B23538 Offset: 0x5B23538 VA: 0x5B23538
	public void BeforeRecyle() { }

	// RVA: 0x5B23D90 Offset: 0x5B23D90 VA: 0x5B23D90 Slot: 23
	public override void OnRecycleClearData() { }

	// RVA: 0x5B23DFC Offset: 0x5B23DFC VA: 0x5B23DFC
	public void ClearData() { }

	// RVA: 0x5B2C0BC Offset: 0x5B2C0BC VA: 0x5B2C0BC
	public void ClearDataExtra() { }

	// RVA: 0x5B2C56C Offset: 0x5B2C56C VA: 0x5B2C56C Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x5B2E6DC Offset: 0x5B2E6DC VA: 0x5B2E6DC Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x5B2F490 Offset: 0x5B2F490 VA: 0x5B2F490 Slot: 32
	public override void RecycleForInGameReload() { }

	[IteratorStateMachine]
	// RVA: 0x5B2FA80 Offset: 0x5B2FA80 VA: 0x5B2FA80
	protected IEnumerator MDPPMKHGDKK() { }

	// RVA: 0x5B2FB34 Offset: 0x5B2FB34 VA: 0x5B2FB34 Slot: 146
	public virtual void InitWhenAvatarReady() { }

	// RVA: 0x5B3001C Offset: 0x5B3001C VA: 0x5B3001C
	private void DJCJHEHALIG(Animator MDDDEDIPOHL) { }

	// RVA: 0x5B30458 Offset: 0x5B30458 VA: 0x5B30458
	private void AKJAEAGEEIE(UMAData BHALEMFNGJN) { }

	// RVA: 0x5B30320 Offset: 0x5B30320 VA: 0x5B30320
	private uint HIAIFCOLJAG(UMAData BHALEMFNGJN) { }

	// RVA: 0x5B30674 Offset: 0x5B30674 VA: 0x5B30674
	private void GPONAIEBKJD(UMAData BHALEMFNGJN) { }

	[CompilerGenerated]
	// RVA: 0x5B30860 Offset: 0x5B30860 VA: 0x5B30860
	public bool get_IsFemale() { }

	[CompilerGenerated]
	// RVA: 0x5B30868 Offset: 0x5B30868 VA: 0x5B30868
	public void set_IsFemale(bool JMBIHKHIHFF) { }

	// RVA: 0x5B30870 Offset: 0x5B30870 VA: 0x5B30870
	public void RefreshSocialLobbyAnimatorAvatar() { }

	[CompilerGenerated]
	// RVA: 0x5B30BB4 Offset: 0x5B30BB4 VA: 0x5B30BB4
	public byte get_ChangedFourSymbolsClothType() { }

	[CompilerGenerated]
	// RVA: 0x5B30BBC Offset: 0x5B30BBC VA: 0x5B30BBC
	public void set_ChangedFourSymbolsClothType(byte JMBIHKHIHFF) { }

	// RVA: 0x5B30BC4 Offset: 0x5B30BC4 VA: 0x5B30BC4
	public void EnableCharactorController(uint GCDNEOOIDCF, bool NKBOJPGJGDG) { }

	// RVA: 0x5B311B8 Offset: 0x5B311B8 VA: 0x5B311B8
	public void EnableSniperCollider(bool BGJFCEGFLIF) { }

	// RVA: 0x5B312C4 Offset: 0x5B312C4 VA: 0x5B312C4
	public void EnableCharactorCollider(bool BGJFCEGFLIF) { }

	// RVA: 0x5B316B8 Offset: 0x5B316B8 VA: 0x5B316B8
	private void FLBLJKKGLGI(int KPOPBJOJPNH) { }

	// RVA: 0x5B231D8 Offset: 0x5B231D8 VA: 0x5B231D8
	public void EnableCharactorAnimator(bool BGJFCEGFLIF) { }

	// RVA: 0x5B3179C Offset: 0x5B3179C VA: 0x5B3179C
	public void SetVisibleOnTrainingZoneChange(bool PKDCMPPAHPC) { }

	// RVA: 0x5B31828 Offset: 0x5B31828 VA: 0x5B31828
	public bool CheckPendingTriggerEmpty() { }

	// RVA: 0x5B318D8 Offset: 0x5B318D8 VA: 0x5B318D8
	private void NFMEALPFDCJ() { }

	// RVA: 0x5B319AC Offset: 0x5B319AC VA: 0x5B319AC
	private List<Player.JILFIOFILDJ> GGPHNLKLBDK(bool EFEHGEHDELE) { }

	// RVA: 0x5B2B054 Offset: 0x5B2B054 VA: 0x5B2B054
	private void DMMAHJMDFGL(bool NKJBGGDEANL) { }

	// RVA: 0x5B31D5C Offset: 0x5B31D5C VA: 0x5B31D5C Slot: 147
	public virtual void SetVisible(uint GCDNEOOIDCF, bool NKBOJPGJGDG) { }

	// RVA: 0x5B3554C Offset: 0x5B3554C VA: 0x5B3554C
	public void SetModelAndWeaponVisibleOnBoardState(bool CAPDFCKBDLH) { }

	// RVA: 0x5B355D0 Offset: 0x5B355D0 VA: 0x5B355D0
	public void AnimationHideForFlight() { }

	// RVA: 0x5B35748 Offset: 0x5B35748 VA: 0x5B35748
	public void AnimationShowForFlight() { }

	// RVA: 0x5B357C4 Offset: 0x5B357C4 VA: 0x5B357C4
	public bool IsOnlyCabinWaitingHide() { }

	// RVA: 0x5B35838 Offset: 0x5B35838 VA: 0x5B35838 Slot: 148
	public virtual void ClientSetOnBoard() { }

	// RVA: 0x5B358B4 Offset: 0x5B358B4 VA: 0x5B358B4
	public void SetVisibleOfCabinWaiting(bool PKDCMPPAHPC) { }

	// RVA: 0x5B35B8C Offset: 0x5B35B8C VA: 0x5B35B8C
	public bool GetVisibleOfCabinWaiting() { }

	// RVA: 0x5B35BF0 Offset: 0x5B35BF0 VA: 0x5B35BF0
	public void RefreshVehicleAnim() { }

	// RVA: 0x5B35D30 Offset: 0x5B35D30 VA: 0x5B35D30 Slot: 149
	protected virtual void COCLCJFAFND() { }

	// RVA: 0x5B165D4 Offset: 0x5B165D4 VA: 0x5B165D4
	public AACOHFNEAJJ GetInventoryManager() { }

	// RVA: 0x5AF9898 Offset: 0x5AF9898 VA: 0x5AF9898
	public LLKBKJNHFAO GetWeaponOnHand() { }

	// RVA: 0x5B35D8C Offset: 0x5B35D8C VA: 0x5B35D8C
	public void RefreshAllWeaponParams() { }

	// RVA: 0x5B35DF8 Offset: 0x5B35DF8 VA: 0x5B35DF8
	public void RefreshContinueHitTime(int HGBPHLJENII) { }

	// RVA: 0x5B35F9C Offset: 0x5B35F9C VA: 0x5B35F9C
	public void RecordCurrentGrandElectricDamage(uint PFLFKDEKGKC) { }

	// RVA: 0x5B36004 Offset: 0x5B36004 VA: 0x5B36004
	public void PlayerExitElectricZone() { }

	// RVA: 0x5B361EC Offset: 0x5B361EC VA: 0x5B361EC
	public uint get_LastElectricDamageRecord() { }

	// RVA: 0x5B3624C Offset: 0x5B3624C VA: 0x5B3624C
	public bool get_PlayerInElectricZone() { }

	// RVA: 0x5B362AC Offset: 0x5B362AC VA: 0x5B362AC
	public void RefrehPlayerInElectricZone(bool ANJIIHHGFFK) { }

	// RVA: 0x5B36330 Offset: 0x5B36330 VA: 0x5B36330
	public void ClearWeaponContinueHitTime(int HGBPHLJENII) { }

	// RVA: 0x5AF9498 Offset: 0x5AF9498 VA: 0x5AF9498
	public LLKBKJNHFAO GetActiveWeapon() { }

	// RVA: 0x5B365A4 Offset: 0x5B365A4 VA: 0x5B365A4 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x5B36690 Offset: 0x5B36690 VA: 0x5B36690
	public void InitCollider() { }

	// RVA: 0x5B36950 Offset: 0x5B36950 VA: 0x5B36950
	private void GINHLFJMJLH(Transform KJLGILHEHIB, Transform CCPIDIPIAJB, bool ALGJICOIMLH) { }

	// RVA: 0x5B36EF8 Offset: 0x5B36EF8 VA: 0x5B36EF8
	public void set_ParachuteResData(LEIDHOPHNBO JMBIHKHIHFF) { }

	// RVA: 0x5B36F68 Offset: 0x5B36F68 VA: 0x5B36F68
	public ResourceID get_ParachuteModleResId() { }

	// RVA: 0x5B370CC Offset: 0x5B370CC VA: 0x5B370CC
	public ResourceID get_ParachuteSkinResId() { }

	// RVA: 0x5B371FC Offset: 0x5B371FC VA: 0x5B371FC
	public ResourceID get_SkyboardModelResID() { }

	// RVA: 0x5B37254 Offset: 0x5B37254 VA: 0x5B37254
	public void set_SkyboardModelResID(ResourceID JMBIHKHIHFF) { }

	// RVA: 0x5B373E0 Offset: 0x5B373E0 VA: 0x5B373E0
	public ResourceID get_FlightModelResID() { }

	// RVA: 0x5B37438 Offset: 0x5B37438 VA: 0x5B37438
	public void set_FlightModelResID(ResourceID JMBIHKHIHFF) { }

	// RVA: 0x5B37498 Offset: 0x5B37498 VA: 0x5B37498
	public ResourceID get_FlightLandAnimResID() { }

	// RVA: 0x5B374F8 Offset: 0x5B374F8 VA: 0x5B374F8
	public void set_FlightLandAnimResID(ResourceID JMBIHKHIHFF) { }

	// RVA: 0x5B37558 Offset: 0x5B37558 VA: 0x5B37558
	public ResourceID get_FlightLandAnimEffectResID() { }

	// RVA: 0x5B375B8 Offset: 0x5B375B8 VA: 0x5B375B8
	public void set_FlightLandAnimEffectResID(ResourceID JMBIHKHIHFF) { }

	// RVA: 0x5B35AE0 Offset: 0x5B35AE0 VA: 0x5B35AE0
	public bool HaveTeamFlight() { }

	// RVA: 0x5B37750 Offset: 0x5B37750 VA: 0x5B37750 Slot: 150
	public virtual bool HaveFlight() { }

	// RVA: 0x5B379EC Offset: 0x5B379EC VA: 0x5B379EC
	public SkyboardData get_CurSkyboardData() { }

	// RVA: 0x5B37A44 Offset: 0x5B37A44 VA: 0x5B37A44
	public void set_CurSkyboardData(SkyboardData JMBIHKHIHFF) { }

	// RVA: 0x5B37AAC Offset: 0x5B37AAC VA: 0x5B37AAC
	public FlightData get_CurFlightData() { }

	// RVA: 0x5B37984 Offset: 0x5B37984 VA: 0x5B37984
	public void set_CurFlightData(FlightData JMBIHKHIHFF) { }

	// RVA: 0x5B37B04 Offset: 0x5B37B04 VA: 0x5B37B04
	public bool get_IsFlightAsParent() { }

	// RVA: 0x5B37BE0 Offset: 0x5B37BE0 VA: 0x5B37BE0
	public FlightData get_CurTeamFlightData() { }

	// RVA: 0x5B37C38 Offset: 0x5B37C38 VA: 0x5B37C38
	public void set_CurTeamFlightData(FlightData JMBIHKHIHFF) { }

	// RVA: 0x5B37CA0 Offset: 0x5B37CA0 VA: 0x5B37CA0
	public PlayerAudioComponent get_PlayerAudio() { }

	// RVA: 0x5B37DC0 Offset: 0x5B37DC0 VA: 0x5B37DC0
	public Parachute get_ParachuteMono() { }

	// RVA: 0x5B37E18 Offset: 0x5B37E18 VA: 0x5B37E18
	public bool get_EnableOptimizeParachuteV2() { }

	// RVA: 0x5B37E70 Offset: 0x5B37E70 VA: 0x5B37E70
	public Flight get_FlightMono() { }

	// RVA: 0x5B37EC8 Offset: 0x5B37EC8 VA: 0x5B37EC8
	public bool IsTeamFlightParachutingNeedSound() { }

	// RVA: 0x5B351D4 Offset: 0x5B351D4 VA: 0x5B351D4
	public bool IsTeamFlightParachuting() { }

	// RVA: 0x5B38094 Offset: 0x5B38094 VA: 0x5B38094
	protected Transform BGHMOOBGDFH() { }

	// RVA: 0x5B3841C Offset: 0x5B3841C VA: 0x5B3841C
	public Dictionary<int, ResourceID> get_HypeLevelToEffectRes() { }

	[CompilerGenerated]
	// RVA: 0x5B38610 Offset: 0x5B38610 VA: 0x5B38610
	public Player.PBCEEDHGGOF get_CachedNeedShowClothes() { }

	[CompilerGenerated]
	// RVA: 0x5B38618 Offset: 0x5B38618 VA: 0x5B38618
	public void set_CachedNeedShowClothes(Player.PBCEEDHGGOF JMBIHKHIHFF) { }

	// RVA: 0x5B38620 Offset: 0x5B38620 VA: 0x5B38620 Slot: 151
	public virtual void InitProperties(object EGEPLMNGINJ, bool DPHCPJEFIGD = true) { }

	// RVA: 0x5B38EA4 Offset: 0x5B38EA4 VA: 0x5B38EA4
	public void SwitchReadyState(Player.PPEBAKCDIGC HKFDKOHDDEG) { }

	// RVA: 0x5B38F04 Offset: 0x5B38F04 VA: 0x5B38F04
	public bool IsStateReady(Player.PPEBAKCDIGC HKFDKOHDDEG) { }

	// RVA: 0x5B38BA4 Offset: 0x5B38BA4 VA: 0x5B38BA4
	protected void LPGFMEEDOID() { }

	// RVA: 0x5B38F6C Offset: 0x5B38F6C VA: 0x5B38F6C Slot: 152
	protected virtual void EHCLBGLDGJC() { }

	// RVA: 0x5B39010 Offset: 0x5B39010 VA: 0x5B39010 Slot: 153
	protected virtual void BNADPKBHBPA() { }

	// RVA: 0x5B3C3E4 Offset: 0x5B3C3E4 VA: 0x5B3C3E4
	private void NHMGOELJDOE() { }

	// RVA: 0x5B3C888 Offset: 0x5B3C888 VA: 0x5B3C888 Slot: 154
	public virtual void UpdateShiledEffect() { }

	// RVA: 0x5B3CE60 Offset: 0x5B3CE60 VA: 0x5B3CE60
	public void ChangeAnimationSystemFormWaitingToBattle() { }

	// RVA: 0x5B3D044 Offset: 0x5B3D044 VA: 0x5B3D044
	public void ShowShieldAttackedEffect(Player FPEMDFLILAF) { }

	// RVA: 0x5B3C74C Offset: 0x5B3C74C VA: 0x5B3C74C
	private void LIKGDDCIPHJ() { }

	// RVA: 0x5B3BF8C Offset: 0x5B3BF8C VA: 0x5B3BF8C
	protected void OKEPBMOEOAO() { }

	// RVA: 0x5B1A774 Offset: 0x5B1A774 VA: 0x5B1A774
	protected void MCPHEALPJIH() { }

	[IDTag(1)]
	// RVA: 0x5B3D1A0 Offset: 0x5B3D1A0 VA: 0x5B3D1A0
	public static bool IsLocalPlayer(ulong DAIHBNJBKAA, HMGPJFPFGNN FOJGBPIKPAM, bool OKGBCIAEBMK = true) { }

	[IDTag(0)]
	// RVA: 0x5ADA6F0 Offset: 0x5ADA6F0 VA: 0x5ADA6F0 Slot: 155
	public bool IsLocalPlayer() { }

	// RVA: 0x5B3D34C Offset: 0x5B3D34C VA: 0x5B3D34C
	public bool ShouldWeaponCastShadow() { }

	// RVA: 0x5B3D498 Offset: 0x5B3D498 VA: 0x5B3D498
	public bool IsLocalObserver() { }

	// RVA: 0x5B3D580 Offset: 0x5B3D580 VA: 0x5B3D580
	public bool IsCanOpenKillCam() { }

	// RVA: 0x5B3D6FC Offset: 0x5B3D6FC VA: 0x5B3D6FC Slot: 156
	public virtual bool IsLocalTeammate(bool BHHIENDPNEC = false) { }

	// RVA: 0x5B3D9A4 Offset: 0x5B3D9A4 VA: 0x5B3D9A4
	public bool IsInLocalPlayerServiceGroup() { }

	// RVA: 0x5B3DB90 Offset: 0x5B3DB90 VA: 0x5B3DB90
	public bool ShowWeaponSkin() { }

	// RVA: 0x5B3DDEC Offset: 0x5B3DDEC VA: 0x5B3DDEC
	public bool ShowSkinInternal(SkinDataManager.SkinType NFGODEOKJDM) { }

	// RVA: 0x5B3DCEC Offset: 0x5B3DCEC VA: 0x5B3DCEC
	public bool ShowSkin(SkinDataManager.SkinType NFGODEOKJDM) { }

	// RVA: 0x5B33C3C Offset: 0x5B33C3C VA: 0x5B33C3C
	private bool FCALCEPJKFF() { }

	// RVA: 0x5B3E544 Offset: 0x5B3E544 VA: 0x5B3E544
	public bool ShouldHideWeaponSkinByStreamer() { }

	// RVA: 0x5B3E704 Offset: 0x5B3E704 VA: 0x5B3E704
	public void MarkWeaponSkinPending() { }

	// RVA: 0x5B3E768 Offset: 0x5B3E768 VA: 0x5B3E768
	public void MarkBackWeaponSkinPending() { }

	// RVA: 0x5B3E7C4 Offset: 0x5B3E7C4 VA: 0x5B3E7C4
	public static bool ShowSkinForQualityAndMemory() { }

	// RVA: 0x5B3E808 Offset: 0x5B3E808 VA: 0x5B3E808
	public bool ShowFistWeapon() { }

	// RVA: 0x5B3EAA0 Offset: 0x5B3EAA0 VA: 0x5B3EAA0
	public bool NeedFistCollectionSound(uint NDAIODNPLMB) { }

	// RVA: 0x5B3ECE0 Offset: 0x5B3ECE0 VA: 0x5B3ECE0
	public bool ShowHandWeaponEffect() { }

	// RVA: 0x5B3EB00 Offset: 0x5B3EB00 VA: 0x5B3EB00
	public bool ShowHandWeaponFireEffect() { }

	// RVA: 0x5B3EEC0 Offset: 0x5B3EEC0 VA: 0x5B3EEC0
	public bool ShowHandWeaponGunTraceEffect() { }

	// RVA: 0x5B3F0D4 Offset: 0x5B3F0D4 VA: 0x5B3F0D4
	public bool ShowHandWeaponReloadEffect() { }

	// RVA: 0x5B3F2E8 Offset: 0x5B3F2E8 VA: 0x5B3F2E8 Slot: 157
	public virtual uint GetWeaponRelatedFinalShotID() { }

	// RVA: 0x5B3F33C Offset: 0x5B3F33C VA: 0x5B3F33C Slot: 158
	public virtual uint GetWeaponRelatedPropertySkinID(uint DOFLFJHAKDA) { }

	// RVA: 0x5B3F398 Offset: 0x5B3F398 VA: 0x5B3F398
	public bool NeedWeaponSkinFireSound(uint NDAIODNPLMB) { }

	// RVA: 0x5B3F680 Offset: 0x5B3F680 VA: 0x5B3F680
	public bool NeedWeaponSkinSightReskin(uint NDAIODNPLMB) { }

	// RVA: 0x5B3F820 Offset: 0x5B3F820 VA: 0x5B3F820
	public bool ShowBackWeaponEffectByQualityAndTeammate() { }

	// RVA: 0x5B3FA00 Offset: 0x5B3FA00 VA: 0x5B3FA00
	public bool ShowClothEffect() { }

	[IDTag(0)]
	// RVA: 0x5B3FB3C Offset: 0x5B3FB3C VA: 0x5B3FB3C
	public static bool UseHighQualityAvatar(ulong DAIHBNJBKAA, HMGPJFPFGNN FOJGBPIKPAM, ulong PEHKEMDHFLE) { }

	[IDTag(1)]
	// RVA: 0x5B40050 Offset: 0x5B40050 VA: 0x5B40050
	public bool UseHighQualityAvatar() { }

	// RVA: 0x5AF7B8C Offset: 0x5AF7B8C VA: 0x5AF7B8C
	public bool IsLocalObservered() { }

	// RVA: 0x5B40164 Offset: 0x5B40164 VA: 0x5B40164
	public bool IsLocalTryingObservered() { }

	// RVA: 0x5B40360 Offset: 0x5B40360 VA: 0x5B40360
	public bool IsUserControlChanged() { }

	// RVA: 0x5B40424 Offset: 0x5B40424 VA: 0x5B40424 Slot: 99
	public GameObject GetGameObject() { }

	// RVA: 0x5B40480 Offset: 0x5B40480 VA: 0x5B40480
	public Vector3 GetTargetDirection() { }

	// RVA: 0x5B404E8 Offset: 0x5B404E8 VA: 0x5B404E8
	public Vector3 GetFallingDirection() { }

	// RVA: 0x5B40618 Offset: 0x5B40618 VA: 0x5B40618 Slot: 131
	public Vector3 GetVelocity() { }

	// RVA: 0x5B1C024 Offset: 0x5B1C024 VA: 0x5B1C024
	public Player.FMMPPDGAMIJ GetPhysXState() { }

	// RVA: 0x5B40680 Offset: 0x5B40680 VA: 0x5B40680
	public JKLBHBEFFAI GetPhysXPose() { }

	// RVA: 0x5AF7ACC Offset: 0x5AF7ACC VA: 0x5AF7ACC
	public bool IsCrouching() { }

	// RVA: 0x5B406E0 Offset: 0x5B406E0 VA: 0x5B406E0
	private void HLOCOJIMOLK() { }

	// RVA: 0x5B40CB0 Offset: 0x5B40CB0 VA: 0x5B40CB0
	private void LIBDKJODIOA() { }

	// RVA: 0x5B41054 Offset: 0x5B41054 VA: 0x5B41054 Slot: 159
	public virtual void Dead(int DOFLFJHAKDA, uint NDAIODNPLMB, HMGPJFPFGNN JMFBIBMAPGC, bool IFMANLDLCEO = false, bool HHEEPLBDBFB = false, bool MEOACEIELBP = false, bool DAHKBHAKEJI = false) { }

	// RVA: 0x5B45234 Offset: 0x5B45234 VA: 0x5B45234
	private void BKJMMLJHEEK(HMGPJFPFGNN FOLDMIKHLGO, bool IFMANLDLCEO, bool KPCPHKCNLMK, bool FNCCJOFIAHG, uint DOFLFJHAKDA) { }

	// RVA: 0x5B47930 Offset: 0x5B47930 VA: 0x5B47930
	public void HideLastKillModel(string EAEOFDEMINO) { }

	// RVA: 0x5B47ACC Offset: 0x5B47ACC VA: 0x5B47ACC
	private void LNFGKNFNNMM() { }

	// RVA: 0x5B47BA0 Offset: 0x5B47BA0 VA: 0x5B47BA0 Slot: 160
	public virtual void UpdateController(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B47D30 Offset: 0x5B47D30 VA: 0x5B47D30
	public void UpdateRightAxisAndDoRotation(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B47E10 Offset: 0x5B47E10 VA: 0x5B47E10
	public void UpdateBrightness() { }

	// RVA: 0x5B481D4 Offset: 0x5B481D4 VA: 0x5B481D4 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B4A464 Offset: 0x5B4A464 VA: 0x5B4A464
	private void LDNDKFOGJCP(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B494B4 Offset: 0x5B494B4 VA: 0x5B494B4
	public void ClearFlightVisibleShowState() { }

	// RVA: 0x5B4A648 Offset: 0x5B4A648 VA: 0x5B4A648
	private void IACDNBJBFLC() { }

	// RVA: 0x5B4B7C0 Offset: 0x5B4B7C0 VA: 0x5B4B7C0
	private void EABNCPNHHPF() { }

	// RVA: 0x5B49580 Offset: 0x5B49580 VA: 0x5B49580
	private void ONBKFIMCFII(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B4745C Offset: 0x5B4745C VA: 0x5B4745C
	private void ADBGGJODLNP() { }

	// RVA: 0x5B51374 Offset: 0x5B51374 VA: 0x5B51374
	protected void CLIOOMIIFNG() { }

	// RVA: 0x5B5166C Offset: 0x5B5166C VA: 0x5B5166C Slot: 161
	public virtual void OnPlayerBeTouch() { }

	// RVA: 0x5B51AE8 Offset: 0x5B51AE8 VA: 0x5B51AE8
	public void CapsuleHumanTriggerEnter(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B51EE4 Offset: 0x5B51EE4 VA: 0x5B51EE4
	private void MIOCMPODJIC() { }

	// RVA: 0x5B52108 Offset: 0x5B52108 VA: 0x5B52108
	public void CapsuleHumanTriggerStay(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B5241C Offset: 0x5B5241C VA: 0x5B5241C
	public void CapsuleHumanTriggerExit(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B52780 Offset: 0x5B52780 VA: 0x5B52780
	private bool FDBAFBAOJMC(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B52924 Offset: 0x5B52924 VA: 0x5B52924
	private bool MANHGNLBKLN(ref EntityInfo NIEAAMKJFDA) { }

	// RVA: 0x5B529BC Offset: 0x5B529BC VA: 0x5B529BC
	private bool HJPLECFEGMF(ref EntityInfo NIEAAMKJFDA) { }

	// RVA: 0x5B52A54 Offset: 0x5B52A54 VA: 0x5B52A54 Slot: 162
	public virtual void OnTriggerEnter(Collider IOKLCGOOKLO) { }

	[IDTag(1)]
	// RVA: 0x5B5BFBC Offset: 0x5B5BFBC VA: 0x5B5BFBC
	private void NPDBILCNEDP(bool BNJJNDDAHEH) { }

	[IDTag(0)]
	// RVA: 0x5B593A0 Offset: 0x5B593A0 VA: 0x5B593A0
	private void NPDBILCNEDP(bool BNJJNDDAHEH, EntityInfo NIEAAMKJFDA, Vector3 EJKFKKEPNPG, GameObject BACHJECMAIE, bool IILBGCHEFCI = false, bool PBEEBAHFMJG = false) { }

	// RVA: 0x5B5C224 Offset: 0x5B5C224 VA: 0x5B5C224
	private bool AJHIINONEAD(List<Player.JILFIOFILDJ> DJGJNJLHBGD, ref EntityInfo NIEAAMKJFDA) { }

	// RVA: 0x5B5C44C Offset: 0x5B5C44C VA: 0x5B5C44C
	private void BJODDJHFDDK(EntityInfo NIEAAMKJFDA) { }

	// RVA: 0x5B5C824 Offset: 0x5B5C824 VA: 0x5B5C824
	private void OMLIHLAPGAN(EntityInfo NIEAAMKJFDA) { }

	// RVA: 0x5B5C954 Offset: 0x5B5C954 VA: 0x5B5C954
	public void ClearCurInPickupTriggers() { }

	// RVA: 0x5B5C60C Offset: 0x5B5C60C VA: 0x5B5C60C
	private bool AHPDEFJCOOG(EntityInfo NIEAAMKJFDA) { }

	// RVA: 0x5B5CA78 Offset: 0x5B5CA78 VA: 0x5B5CA78
	public List<EntityInfo> GetCurInPickupTriggers() { }

	// RVA: 0x5B5CAD8 Offset: 0x5B5CAD8 VA: 0x5B5CAD8
	public bool IsCurPickupTrigger(EntityInfo NIEAAMKJFDA) { }

	// RVA: 0x5B5CC54 Offset: 0x5B5CC54 VA: 0x5B5CC54
	public void ForceExitMusicShooingZone() { }

	// RVA: 0x5B5D07C Offset: 0x5B5D07C VA: 0x5B5D07C Slot: 163
	public virtual void OnTriggerExit(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B65678 Offset: 0x5B65678 VA: 0x5B65678
	public void UpdateTriggerBtns() { }

	[IDTag(0)]
	// RVA: 0x5B66A4C Offset: 0x5B66A4C VA: 0x5B66A4C
	public void OnStayInSlider() { }

	[IDTag(1)]
	// RVA: 0x5B66D28 Offset: 0x5B66D28 VA: 0x5B66D28
	public void OnStayInSlider(Vector3 FOEEFOCNILC) { }

	// RVA: 0x5B66FEC Offset: 0x5B66FEC VA: 0x5B66FEC
	public void OnStayInHighPointPush(LevelHighPointPushTrigger.HLEALEPJHGD FOEEFOCNILC, Vector3 EODPILMLGHF, float FCBFONANPDH) { }

	// RVA: 0x5B67104 Offset: 0x5B67104 VA: 0x5B67104
	public bool InSlider() { }

	// RVA: 0x5B671B4 Offset: 0x5B671B4 VA: 0x5B671B4
	public bool InHighPointPush() { }

	// RVA: 0x5B57D08 Offset: 0x5B57D08 VA: 0x5B57D08
	protected void HPOPGJFJPME(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B62EB0 Offset: 0x5B62EB0 VA: 0x5B62EB0
	protected void CEONFBANBIE(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B67330 Offset: 0x5B67330 VA: 0x5B67330
	public LCNFDJLBFAD get_CurrrentTrainingMiniGameTriggerType() { }

	// RVA: 0x5B67390 Offset: 0x5B67390 VA: 0x5B67390
	public void set_CurrrentTrainingMiniGameTriggerType(LCNFDJLBFAD JMBIHKHIHFF) { }

	// RVA: 0x5B673F8 Offset: 0x5B673F8 VA: 0x5B673F8
	public GELGJDDLGMN get_CurrentServerMiniGameType() { }

	// RVA: 0x5B67450 Offset: 0x5B67450 VA: 0x5B67450
	public void set_CurrentServerMiniGameType(GELGJDDLGMN JMBIHKHIHFF) { }

	// RVA: 0x5B6725C Offset: 0x5B6725C VA: 0x5B6725C
	private void OPJLDPGDANJ() { }

	// RVA: 0x5B65470 Offset: 0x5B65470 VA: 0x5B65470
	private void PMJJLBNAGIE(bool PKIAPOMAGFI) { }

	// RVA: 0x5B663B8 Offset: 0x5B663B8 VA: 0x5B663B8
	private void MHPFEOLAIJJ(bool PKIAPOMAGFI) { }

	// RVA: 0x5B6775C Offset: 0x5B6775C VA: 0x5B6775C
	protected void IPBMAFDALJL(EntityInfo GOGGEMBEJLF, Vector3 EJKFKKEPNPG) { }

	// RVA: 0x5B67A64 Offset: 0x5B67A64 VA: 0x5B67A64
	protected void JLBGOJMLMBN(EntityInfo GOGGEMBEJLF, Vector3 EJKFKKEPNPG) { }

	// RVA: 0x5B4BEDC Offset: 0x5B4BEDC VA: 0x5B4BEDC
	protected void FLGBBCPDKDK(EntityInfo GOGGEMBEJLF, Vector3 EJKFKKEPNPG, GameObject BACHJECMAIE) { }

	// RVA: 0x5B4CC20 Offset: 0x5B4CC20 VA: 0x5B4CC20
	protected void HCLDLPBKIDL(EntityInfo GOGGEMBEJLF, Vector3 EJKFKKEPNPG, GameObject BACHJECMAIE) { }

	// RVA: 0x5B69CC8 Offset: 0x5B69CC8 VA: 0x5B69CC8
	public int GetCurInZoneId() { }

	// RVA: 0x5B6A11C Offset: 0x5B6A11C VA: 0x5B6A11C Slot: 164
	public virtual bool CanUseAmmoBox() { }

	// RVA: 0x5B6A2B8 Offset: 0x5B6A2B8 VA: 0x5B6A2B8
	public bool CanJoinPartyGame() { }

	// RVA: 0x5B6853C Offset: 0x5B6853C VA: 0x5B6853C
	private void PFDFJKBLNEC() { }

	// RVA: 0x5B6847C Offset: 0x5B6847C VA: 0x5B6847C
	private void PIIEHLMHPEJ() { }

	// RVA: 0x5B685FC Offset: 0x5B685FC VA: 0x5B685FC
	private void LAELMBJJGID() { }

	// RVA: 0x5B687CC Offset: 0x5B687CC VA: 0x5B687CC
	private void GAJPGNMLGBC() { }

	// RVA: 0x5B6888C Offset: 0x5B6888C VA: 0x5B6888C
	private void KCAHNIFOIMP() { }

	// RVA: 0x5B6894C Offset: 0x5B6894C VA: 0x5B6894C
	private void NANJFJIOOGA() { }

	// RVA: 0x5B68A0C Offset: 0x5B68A0C VA: 0x5B68A0C
	private void MLHLEIIIPLP() { }

	// RVA: 0x5B68ACC Offset: 0x5B68ACC VA: 0x5B68ACC
	private void JDDLPFALMPA() { }

	// RVA: 0x5B6A440 Offset: 0x5B6A440 VA: 0x5B6A440
	public bool IsInHayric() { }

	// RVA: 0x5B68B8C Offset: 0x5B68B8C VA: 0x5B68B8C
	private void HDOJDKFPKJE() { }

	// RVA: 0x5B64594 Offset: 0x5B64594 VA: 0x5B64594
	private void GCJCAKEODIE() { }

	// RVA: 0x5B68C94 Offset: 0x5B68C94 VA: 0x5B68C94
	private void PMHALDPLBDF(NIKCCCMBMHN COAEPCNOMMO) { }

	// RVA: 0x5B69714 Offset: 0x5B69714 VA: 0x5B69714
	private void EEOKGEFOMNP() { }

	// RVA: 0x5B67DC8 Offset: 0x5B67DC8 VA: 0x5B67DC8
	public void EnterActionTrigger(EHudActionType NFGODEOKJDM) { }

	// RVA: 0x5B6470C Offset: 0x5B6470C VA: 0x5B6470C
	public void ExitActionTrigger() { }

	// RVA: 0x5B6A798 Offset: 0x5B6A798 VA: 0x5B6A798
	private bool JANLKCIGOAM(bool JFDJDEJDMFP, out ClimbingTrigger GPMPIPIJMBG) { }

	// RVA: 0x5B6B074 Offset: 0x5B6B074 VA: 0x5B6B074
	private void CBOADEEPNEG() { }

	// RVA: 0x5B6BDD4 Offset: 0x5B6BDD4 VA: 0x5B6BDD4
	public bool CanPerformCrossOverClimb(bool MFPILCJHNMK) { }

	// RVA: 0x5B6D230 Offset: 0x5B6D230 VA: 0x5B6D230
	private void EKEAMOALDNC() { }

	// RVA: 0x5B6DBD4 Offset: 0x5B6DBD4 VA: 0x5B6DBD4
	private void NHFJEAPHLEF() { }

	// RVA: 0x5B6DCBC Offset: 0x5B6DCBC VA: 0x5B6DCBC
	private void CPKLECKBIKK(bool DICEDMJIDNJ) { }

	// RVA: 0x5B6841C Offset: 0x5B6841C VA: 0x5B6841C
	public void ExitVehicleTrigger() { }

	// RVA: 0x5B64234 Offset: 0x5B64234 VA: 0x5B64234
	private void FDBKNMLFLHH(DJPPHMNBDGN IKPONDBFMEN, uint KMCEKOCGLNJ) { }

	// RVA: 0x5B683C4 Offset: 0x5B683C4 VA: 0x5B683C4
	private void HCGBNOPMBDL() { }

	// RVA: 0x5B6667C Offset: 0x5B6667C VA: 0x5B6667C
	private void LLFPILBHLCD() { }

	// RVA: 0x5B6DFFC Offset: 0x5B6DFFC VA: 0x5B6DFFC
	private bool CJONGLMBCIC(Vehicle MABNHGFOHON) { }

	// RVA: 0x5B6E198 Offset: 0x5B6E198 VA: 0x5B6E198
	public void ClearLastEnterVehicleInfoWhenVehicleExplode(EntityInfo CADKKFNJLBF) { }

	// RVA: 0x5B6E260 Offset: 0x5B6E260 VA: 0x5B6E260 Slot: 165
	public virtual bool IsInTrigger() { }

	// RVA: 0x5B5BEDC Offset: 0x5B5BEDC VA: 0x5B5BEDC
	public bool IsInPickUpTrigger() { }

	// RVA: 0x5B6E3A0 Offset: 0x5B6E3A0 VA: 0x5B6E3A0
	public bool IsInEntityTriggerIncludingPending(uint LGOBEECKNAM, uint MENFBIMEKOE, uint DIJHCPACJMG) { }

	// RVA: 0x5B6E59C Offset: 0x5B6E59C VA: 0x5B6E59C
	public bool IsInTriggerIncludingPendingTrigger(EntityInfo NIEAAMKJFDA) { }

	// RVA: 0x5B6EA08 Offset: 0x5B6EA08 VA: 0x5B6EA08
	public Player.JILFIOFILDJ GetTriggerEntityInfoDetailed(EntityInfo NIEAAMKJFDA) { }

	// RVA: 0x5B5BD40 Offset: 0x5B5BD40 VA: 0x5B5BD40
	private bool JPKOELIHCAM(EntityInfo NIEAAMKJFDA) { }

	// RVA: 0x5B6EC5C Offset: 0x5B6EC5C VA: 0x5B6EC5C
	public void StopUsingItemOnHand() { }

	// RVA: 0x5AF7478 Offset: 0x5AF7478 VA: 0x5AF7478 Slot: 115
	public LGDPEFPFOBK GetItemOnHand() { }

	// RVA: 0x5B6ED2C Offset: 0x5B6ED2C VA: 0x5B6ED2C
	public bool HasThrowingKnifeBROnHand() { }

	// RVA: 0x5B6EE4C Offset: 0x5B6EE4C VA: 0x5B6EE4C
	public int GetThrowingKnifeLegMountCount() { }

	// RVA: 0x5B6EFAC Offset: 0x5B6EFAC VA: 0x5B6EFAC Slot: 116
	public LGDPEFPFOBK GetRealItemOnHand() { }

	// RVA: 0x5B22DD0 Offset: 0x5B22DD0 VA: 0x5B22DD0
	public UserControlHandler GetUserControlHandler() { }

	// RVA: 0x5B6F018 Offset: 0x5B6F018 VA: 0x5B6F018 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B6F2F0 Offset: 0x5B6F2F0 VA: 0x5B6F2F0
	public bool IsGrounded() { }

	// RVA: 0x5B6F358 Offset: 0x5B6F358 VA: 0x5B6F358 Slot: 166
	public virtual void UpdateAI(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B6F540 Offset: 0x5B6F540 VA: 0x5B6F540 Slot: 167
	public virtual void UpdateBehavior(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B70718 Offset: 0x5B70718 VA: 0x5B70718 Slot: 168
	public virtual void UpdateBehaviorOutOfControl(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B70810 Offset: 0x5B70810 VA: 0x5B70810 Slot: 169
	protected virtual void MCFGCFMMCJC() { }

	// RVA: 0x5B70CB8 Offset: 0x5B70CB8 VA: 0x5B70CB8 Slot: 170
	protected virtual void IFEMAAMFKPL() { }

	// RVA: 0x5B71AC4 Offset: 0x5B71AC4 VA: 0x5B71AC4
	protected void BDKLLMIHBCN(bool PMLKBPJMNMD = false) { }

	// RVA: 0x5B71C84 Offset: 0x5B71C84 VA: 0x5B71C84
	public void ForceStopEmotionForCabinWaiting() { }

	// RVA: 0x5B71B90 Offset: 0x5B71B90 VA: 0x5B71B90
	private void AOGPEPMAPMJ() { }

	// RVA: 0x5B72330 Offset: 0x5B72330 VA: 0x5B72330
	protected void JNCECPPPGIK() { }

	// RVA: 0x5B72564 Offset: 0x5B72564 VA: 0x5B72564 Slot: 171
	public virtual void UpdateKinematics(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B0D200 Offset: 0x5B0D200 VA: 0x5B0D200
	private void KLKLOINGGOA(bool AHNLMCHBODP, float JFNNEFJACOK) { }

	// RVA: 0x5B0BEB0 Offset: 0x5B0BEB0 VA: 0x5B0BEB0
	protected void JDDCDGLDMHI(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B0F004 Offset: 0x5B0F004 VA: 0x5B0F004
	public bool IsMoving() { }

	// RVA: 0x5B7F2D4 Offset: 0x5B7F2D4 VA: 0x5B7F2D4
	public bool IsHorizontalMoving() { }

	// RVA: 0x5B0EF8C Offset: 0x5B0EF8C VA: 0x5B0EF8C
	private void DHGAGFIEGKF(bool HDDABAALNHG) { }

	// RVA: 0x5B7F3F8 Offset: 0x5B7F3F8 VA: 0x5B7F3F8
	protected bool MJNOBPFKMMO(Vector3 ELLKLCFNPHN) { }

	// RVA: 0x5B7F950 Offset: 0x5B7F950 VA: 0x5B7F950
	private void LateUpdate() { }

	// RVA: 0x5B33D54 Offset: 0x5B33D54 VA: 0x5B33D54
	protected void NMIOMCOEFEP() { }

	// RVA: 0x5B81E44 Offset: 0x5B81E44 VA: 0x5B81E44
	private void OJHPBIEHNDP() { }

	// RVA: 0x5B7FED4 Offset: 0x5B7FED4 VA: 0x5B7FED4
	private void OHFDDBDPAGD() { }

	// RVA: 0x5B841AC Offset: 0x5B841AC VA: 0x5B841AC
	public bool get_SyncSkillIncreaseShootAndMoveSpeed() { }

	// RVA: 0x5B8420C Offset: 0x5B8420C VA: 0x5B8420C
	public void set_SyncSkillIncreaseShootAndMoveSpeed(bool JMBIHKHIHFF) { }

	// RVA: 0x5B84034 Offset: 0x5B84034 VA: 0x5B84034
	private void INNIAPFBOCC(bool ODFDOPMFIIE) { }

	// RVA: 0x5B83750 Offset: 0x5B83750 VA: 0x5B83750
	protected bool HEAEKFOPMGJ() { }

	// RVA: 0x5B84274 Offset: 0x5B84274 VA: 0x5B84274
	public bool LastInFrustum() { }

	// RVA: 0x5B838BC Offset: 0x5B838BC VA: 0x5B838BC
	protected void GDGEGEFKADE() { }

	// RVA: 0x5B8261C Offset: 0x5B8261C VA: 0x5B8261C
	protected void ELMHKPPOMIK() { }

	// RVA: 0x5B842CC Offset: 0x5B842CC VA: 0x5B842CC
	protected bool DBLMNPGCHOF(Transform BJPBPGKHIDC, bool LLGBOKOLAAL = false, float HOIJMHKMKND = 0, float DOLIEOGCGPE = 0, bool HMJLJIAKCPB = false) { }

	// RVA: 0x5B847F0 Offset: 0x5B847F0 VA: 0x5B847F0
	protected void OJINJNDIFAC(Transform BJPBPGKHIDC, float HOIJMHKMKND = 0, float DOLIEOGCGPE = 0, bool OJOPCGPCKOA = false) { }

	// RVA: 0x5B84C14 Offset: 0x5B84C14 VA: 0x5B84C14 Slot: 172
	protected virtual bool PBOBHNKLOEF() { }

	// RVA: 0x5B84C68 Offset: 0x5B84C68 VA: 0x5B84C68 Slot: 173
	public virtual bool InKnockRevivedSafeTime() { }

	// RVA: 0x5B84CC4 Offset: 0x5B84CC4 VA: 0x5B84CC4 Slot: 174
	protected virtual void DPEMFKEAHKP() { }

	// RVA: 0x5B84E64 Offset: 0x5B84E64 VA: 0x5B84E64
	private void FOKICAOBDPP(float JFNNEFJACOK, out bool NICBHOIDAFM, out float HFOECDDOPMP) { }

	// RVA: 0x5B85290 Offset: 0x5B85290 VA: 0x5B85290 Slot: 175
	public virtual void PostUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B89374 Offset: 0x5B89374 VA: 0x5B89374
	public void UpdateKnockdownIsInCamera() { }

	// RVA: 0x5B895C8 Offset: 0x5B895C8 VA: 0x5B895C8
	public void ShowPinKillerBtn(float MBOGKLOFECI) { }

	// RVA: 0x5B89938 Offset: 0x5B89938 VA: 0x5B89938 Slot: 176
	protected virtual void JIFEJAPPMCD() { }

	// RVA: 0x5B89994 Offset: 0x5B89994 VA: 0x5B89994
	public void ForceUpdateRotation() { }

	// RVA: 0x5B0C180 Offset: 0x5B0C180 VA: 0x5B0C180
	private void MJAMFLMPOMH(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B8CE28 Offset: 0x5B8CE28 VA: 0x5B8CE28
	private float DHPMBBIFKMM(Vector3 LNOIBEKPEJI, float ACGBBLNIPFJ) { }

	// RVA: 0x5B8D1F4 Offset: 0x5B8D1F4 VA: 0x5B8D1F4
	private float FEAGOBJGNKI(Vector3 LNOIBEKPEJI, float ACGBBLNIPFJ) { }

	[CompilerGenerated]
	// RVA: 0x5B8D49C Offset: 0x5B8D49C VA: 0x5B8D49C
	public bool get_ClearPoolOnLocalFirstLanding() { }

	[CompilerGenerated]
	// RVA: 0x5B8D4A4 Offset: 0x5B8D4A4 VA: 0x5B8D4A4
	public void set_ClearPoolOnLocalFirstLanding(bool JMBIHKHIHFF) { }

	// RVA: 0x5B8D4AC Offset: 0x5B8D4AC VA: 0x5B8D4AC Slot: 177
	public virtual void OnLandFinsish() { }

	// RVA: 0x5B8E3B0 Offset: 0x5B8E3B0 VA: 0x5B8E3B0 Slot: 178
	public virtual void OnFaithFallingLandFinsish() { }

	// RVA: 0x5B8E474 Offset: 0x5B8E474 VA: 0x5B8E474
	public void SetHayrickOrigin(LevelHayrickOrigin OJHNLJFNBNG) { }

	// RVA: 0x5B8E4E4 Offset: 0x5B8E4E4 VA: 0x5B8E4E4 Slot: 120
	public bool IsTargetFriend(FDAJGPHKDCE CCPIDIPIAJB) { }

	// RVA: 0x5B8E55C Offset: 0x5B8E55C VA: 0x5B8E55C Slot: 179
	protected virtual bool ELAPMPGCJJL(FDAJGPHKDCE CCPIDIPIAJB) { }

	// RVA: 0x5B09A1C Offset: 0x5B09A1C VA: 0x5B09A1C
	public Quaternion GetAimRotation() { }

	// RVA: 0x5B8EB88 Offset: 0x5B8EB88 VA: 0x5B8EB88
	public Quaternion GetAuxAimRotation() { }

	// RVA: 0x5B8EC40 Offset: 0x5B8EC40 VA: 0x5B8EC40
	public void ResetAuxAimRotation() { }

	// RVA: 0x5B8ECA0 Offset: 0x5B8ECA0 VA: 0x5B8ECA0
	public void OnGamePaused(bool HGNFKHDLEDF) { }

	// RVA: 0x5B8EDD4 Offset: 0x5B8EDD4 VA: 0x5B8EDD4 Slot: 180
	public virtual void PauseAnimator() { }

	// RVA: 0x5B099C4 Offset: 0x5B099C4 VA: 0x5B099C4
	public JNHPMNJDKEN get_LastAimingInfoFromWeapon() { }

	// RVA: 0x5B8EE9C Offset: 0x5B8EE9C VA: 0x5B8EE9C
	public JNHPMNJDKEN get_LastAuxAimingInfoFromWeapon() { }

	[CompilerGenerated]
	// RVA: 0x5B8EEFC Offset: 0x5B8EEFC VA: 0x5B8EEFC Slot: 117
	public FDAJGPHKDCE get_LastAimingTargetFromWeapon() { }

	[CompilerGenerated]
	// RVA: 0x5B8EF04 Offset: 0x5B8EF04 VA: 0x5B8EF04
	public void set_LastAimingTargetFromWeapon(FDAJGPHKDCE JMBIHKHIHFF) { }

	// RVA: 0x5B8EF10 Offset: 0x5B8EF10 VA: 0x5B8EF10 Slot: 118
	public bool HasHeuristicTarget() { }

	// RVA: 0x5B8F10C Offset: 0x5B8F10C VA: 0x5B8F10C Slot: 121
	public bool HeuristicTargetIsFriend() { }

	// RVA: 0x5B8F29C Offset: 0x5B8F29C VA: 0x5B8F29C Slot: 119
	public FDAJGPHKDCE GetHeuristicTarget() { }

	// RVA: 0x5B8F3E8 Offset: 0x5B8F3E8 VA: 0x5B8F3E8
	public float GetHeuristicTargetInfoScore() { }

	// RVA: 0x5AF9510 Offset: 0x5AF9510 VA: 0x5AF9510
	public Vector3 GetWeaponTraceStartPos() { }

	// RVA: 0x5B8F52C Offset: 0x5B8F52C VA: 0x5B8F52C
	public Vector3 get_AimStartPostion() { }

	// RVA: 0x5B8F9F0 Offset: 0x5B8F9F0 VA: 0x5B8F9F0
	public Vector3 get_VMEAimStartPostion() { }

	// RVA: 0x5B8FAD0 Offset: 0x5B8FAD0 VA: 0x5B8FAD0
	private static bool DJBOMKAOMLD(Player.EFCIAAAGKIN CPCDBPHDLAC, Player.EFCIAAAGKIN ALKCMAGBHAL) { }

	// RVA: 0x5B8FB34 Offset: 0x5B8FB34 VA: 0x5B8FB34 Slot: 181
	public virtual void UpdateAiming(float JGPEBEGNBGC, float JFNNEFJACOK, bool MGMDDPHBCOO = false) { }

	// RVA: 0x5B91958 Offset: 0x5B91958 VA: 0x5B91958
	private bool FDPOEIPGEEH() { }

	// RVA: 0x5B91AF8 Offset: 0x5B91AF8 VA: 0x5B91AF8
	public bool IsAmimingSelfGunShield(Collider ONDAHBAMEEP) { }

	// RVA: 0x5B91E10 Offset: 0x5B91E10 VA: 0x5B91E10
	public bool IsAimmingViewBlockTransparent(Collider ONDAHBAMEEP) { }

	// RVA: 0x5B91F7C Offset: 0x5B91F7C VA: 0x5B91F7C
	public bool IsAmimingSelfVehicleShield(Collider ONDAHBAMEEP) { }

	// RVA: 0x5B92190 Offset: 0x5B92190 VA: 0x5B92190
	public bool IsAmimingLevelSpaceShield(Collider ONDAHBAMEEP) { }

	[IDTag(1)]
	// RVA: 0x5B92280 Offset: 0x5B92280 VA: 0x5B92280 Slot: 68
	public override void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint HNIHHCIFGIP = 0) { }

	[IDTag(0)]
	// RVA: 0x5B923DC Offset: 0x5B923DC VA: 0x5B923DC Slot: 182
	public virtual int TakeDamage(int KINDDAJAODF, HMGPJFPFGNN JMFBIBMAPGC, AIKKFGIADLN FNIELMFKOPC, int BDKDICJPFBC = -1, Vector3 BFGLEBMFAEK, Vector3 LGBGNCDABPC, List<float> PFLNDMICGGL, EMCCNFPLHJJ NBCEFJNLMLL, uint HNIHHCIFGIP = 0) { }

	// RVA: 0x5B92530 Offset: 0x5B92530 VA: 0x5B92530
	protected int PJLPKPPFBMO(int KINDDAJAODF, HMGPJFPFGNN JMFBIBMAPGC, out int CEAMGMLHDPO, AIKKFGIADLN FNIELMFKOPC, int BDKDICJPFBC = -1, Vector3 BFGLEBMFAEK, Vector3 LGBGNCDABPC, List<float> PFLNDMICGGL, EMCCNFPLHJJ NBCEFJNLMLL, uint HNIHHCIFGIP = 0) { }

	// RVA: 0x5B94A38 Offset: 0x5B94A38 VA: 0x5B94A38
	private void EDBCEKNDHHC(Player.LJHFPAPOOIN HPDEEAFNDKH) { }

	[IteratorStateMachine]
	// RVA: 0x5B94E98 Offset: 0x5B94E98 VA: 0x5B94E98
	private IEnumerator HFCEEGBELPD(Player.LJHFPAPOOIN HPDEEAFNDKH, BaseGame NEKJJCNKBKC, EventDispatcher JCFIPKBPJKP) { }

	// RVA: 0x5B94CD8 Offset: 0x5B94CD8 VA: 0x5B94CD8
	private static Player.LJHFPAPOOIN OILGKFOFFBO(Player.LJHFPAPOOIN ABOIEBPGOPA) { }

	// RVA: 0x5B94F94 Offset: 0x5B94F94 VA: 0x5B94F94
	private static void EGGGGMEMBIG(Player.LJHFPAPOOIN HPDEEAFNDKH) { }

	// RVA: 0x5B94754 Offset: 0x5B94754 VA: 0x5B94754
	private void JHAFLEEMKJK(Player LNNELHKPJFC, HMGPJFPFGNN JMFBIBMAPGC) { }

	// RVA: 0x5B95094 Offset: 0x5B95094 VA: 0x5B95094
	private void BNBMOJJHBJM(bool GJIDMLGGGKF) { }

	// RVA: 0x5B954B4 Offset: 0x5B954B4 VA: 0x5B954B4
	public void Cache3pResInRange() { }

	// RVA: 0x5B95798 Offset: 0x5B95798 VA: 0x5B95798 Slot: 69
	public override void TakeHealing(OMGJELFMHJN MGNKIGDPOFJ, List<float> PFLNDMICGGL) { }

	// RVA: 0x5B95FC8 Offset: 0x5B95FC8 VA: 0x5B95FC8
	private static bool NCGMPOFDFBH(byte HKFDKOHDDEG) { }

	// RVA: 0x5B34B78 Offset: 0x5B34B78 VA: 0x5B34B78
	public void ShowFireInfoInMap(byte HKFDKOHDDEG) { }

	// RVA: 0x5B94390 Offset: 0x5B94390 VA: 0x5B94390
	public void PlaySpeedRoyalBGM(int BDKDICJPFBC) { }

	// RVA: 0x5B96148 Offset: 0x5B96148 VA: 0x5B96148 Slot: 183
	public virtual void PlayFireEffect(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5B964E0 Offset: 0x5B964E0 VA: 0x5B964E0 Slot: 184
	public virtual void PlayMeleeEnergyChargeAnimation(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5B96698 Offset: 0x5B96698 VA: 0x5B96698
	public void OnMeleeEnergyAttackRateChange(float LHLGBJPNHLI) { }

	// RVA: 0x5B465DC Offset: 0x5B465DC VA: 0x5B465DC
	public void ClearMeleeEnergyEffect() { }

	// RVA: 0x5B9674C Offset: 0x5B9674C VA: 0x5B9674C Slot: 185
	public virtual void PlayMeleeEnergyEndAnimation() { }

	// RVA: 0x5B967CC Offset: 0x5B967CC VA: 0x5B967CC Slot: 186
	public virtual void PlayMeleeEnergyAttackAnimation(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5B96854 Offset: 0x5B96854 VA: 0x5B96854 Slot: 187
	public virtual void PlayCureAnimation(bool MMIFKFMIBIK) { }

	// RVA: 0x5B96BB0 Offset: 0x5B96BB0 VA: 0x5B96BB0
	private void JFAAEOGOJME(bool MMIFKFMIBIK) { }

	// RVA: 0x5B96E3C Offset: 0x5B96E3C VA: 0x5B96E3C Slot: 188
	public virtual void PlayMushRoomAnimation(bool MMIFKFMIBIK) { }

	// RVA: 0x5B96ED0 Offset: 0x5B96ED0 VA: 0x5B96ED0 Slot: 189
	public virtual void PlayRepairingAnimation(bool MMIFKFMIBIK) { }

	// RVA: 0x5B96F64 Offset: 0x5B96F64 VA: 0x5B96F64 Slot: 190
	public virtual void PlaySummoningAnimation(bool MMIFKFMIBIK, float EAEOFDEMINO = 0) { }

	// RVA: 0x5B972AC Offset: 0x5B972AC VA: 0x5B972AC Slot: 191
	public virtual void PlayBombAnimation(bool MMIFKFMIBIK, bool NNKHOMDGMFN = true, float EICPFPKLMNN = 0) { }

	// RVA: 0x5B97D18 Offset: 0x5B97D18 VA: 0x5B97D18
	public void PlayADSTeleportAnimation() { }

	// RVA: 0x5B97FAC Offset: 0x5B97FAC VA: 0x5B97FAC
	public void ShowADSPortalEffect(bool EFOAPKBHKGO, Player.JJKJNDEMEAD EPAFLCAHJMH) { }

	// RVA: 0x5B98680 Offset: 0x5B98680 VA: 0x5B98680
	public void ShowADSBodyEffect(bool EFOAPKBHKGO) { }

	// RVA: 0x5B988B0 Offset: 0x5B988B0 VA: 0x5B988B0
	public void ShowADSWinBuffEffect(bool EFOAPKBHKGO) { }

	// RVA: 0x5B98268 Offset: 0x5B98268 VA: 0x5B98268
	private GameObject MEBGJAPJJFF(Player.JJKJNDEMEAD EPAFLCAHJMH) { }

	// RVA: 0x5B98BD0 Offset: 0x5B98BD0 VA: 0x5B98BD0
	private void DPPHNGNCFBD(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB, float OBIFJALCHCC) { }

	// RVA: 0x5B98D08 Offset: 0x5B98D08 VA: 0x5B98D08
	public void PlayUsePacemakerAnimation(bool MMIFKFMIBIK, uint CHKNJEHEIIM = 0) { }

	// RVA: 0x5B997D4 Offset: 0x5B997D4 VA: 0x5B997D4
	public void CreatePacemakerInAnim() { }

	// RVA: 0x5B46554 Offset: 0x5B46554 VA: 0x5B46554
	public void ClearPacemaker() { }

	// RVA: 0x5B70BA4 Offset: 0x5B70BA4 VA: 0x5B70BA4
	private void CLDIADMDPHL() { }

	// RVA: 0x5B999D0 Offset: 0x5B999D0 VA: 0x5B999D0
	public void PlaySelfRescureGetUpEffect() { }

	// RVA: 0x5B468D0 Offset: 0x5B468D0 VA: 0x5B468D0
	protected void IKCPHFJECBO() { }

	// RVA: 0x5B99B8C Offset: 0x5B99B8C VA: 0x5B99B8C
	protected void PCJPNNDBEBJ(MNLACJJKGDP BNJHGGIFGFF, float OBIFJALCHCC) { }

	// RVA: 0x5B99D54 Offset: 0x5B99D54 VA: 0x5B99D54
	public void SyncStopBeingRescued() { }

	// RVA: 0x5B99DF8 Offset: 0x5B99DF8 VA: 0x5B99DF8
	private void BLJKHIHGGNC() { }

	// RVA: 0x5B99F98 Offset: 0x5B99F98 VA: 0x5B99F98
	private void PEFAAFPAJHG() { }

	// RVA: 0x5B9A02C Offset: 0x5B9A02C VA: 0x5B9A02C
	public void PlayShootMusicTarget() { }

	// RVA: 0x5B4626C Offset: 0x5B4626C VA: 0x5B4626C
	public void ResetPlayerRescureReason() { }

	// RVA: 0x5B9A080 Offset: 0x5B9A080 VA: 0x5B9A080 Slot: 192
	public virtual void PlayPreparationAnimation(bool MMIFKFMIBIK, EPreparationTimerType NFGODEOKJDM) { }

	// RVA: 0x5B9A218 Offset: 0x5B9A218 VA: 0x5B9A218
	public void PlayRMDEatFoodAnimation(bool MMIFKFMIBIK, int FAHJDHPKIOD) { }

	// RVA: 0x5B718C8 Offset: 0x5B718C8 VA: 0x5B718C8
	public bool IsRMDEatingFood() { }

	// RVA: 0x5B71968 Offset: 0x5B71968 VA: 0x5B71968
	public bool IsOpenTreasureHunt() { }

	// RVA: 0x5B9A4D8 Offset: 0x5B9A4D8 VA: 0x5B9A4D8
	public void ShowFoodAndSpoon(bool MMIFKFMIBIK) { }

	// RVA: 0x5B9A868 Offset: 0x5B9A868 VA: 0x5B9A868
	private void LHJFEIEDILB(uint CPCIOAEIGEH, ResourceID IJNPKCNDFGJ, GameObject NKIMHOHELFB) { }

	// RVA: 0x5B9ABC0 Offset: 0x5B9ABC0 VA: 0x5B9ABC0
	public void PlayPEDAnimation(bool MMIFKFMIBIK) { }

	// RVA: 0x5B9B04C Offset: 0x5B9B04C VA: 0x5B9B04C Slot: 193
	public virtual void StartFiring(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5B9B2BC Offset: 0x5B9B2BC VA: 0x5B9B2BC Slot: 194
	public virtual void StartWholeBodyFiring(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5B9B52C Offset: 0x5B9B52C VA: 0x5B9B52C Slot: 195
	public virtual void StartWarmUp(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5B9B590 Offset: 0x5B9B590 VA: 0x5B9B590 Slot: 196
	public virtual void StopFire(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5B9B9C0 Offset: 0x5B9B9C0 VA: 0x5B9B9C0
	public void OnReloadingNoBullet(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5B9BA24 Offset: 0x5B9BA24 VA: 0x5B9BA24 Slot: 197
	public virtual void StopCharge(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5B9BA88 Offset: 0x5B9BA88 VA: 0x5B9BA88
	public List<NGCAMEHGOBO> GetOccupationContinueHitInfo() { }

	// RVA: 0x5B9BD84 Offset: 0x5B9BD84 VA: 0x5B9BD84 Slot: 198
	public virtual void OnExpansionAblityEnd() { }

	// RVA: 0x5B9BE00 Offset: 0x5B9BE00 VA: 0x5B9BE00 Slot: 199
	public virtual bool GetSightingState() { }

	// RVA: 0x5B9BF1C Offset: 0x5B9BF1C VA: 0x5B9BF1C
	public EKGCLNDJDMO GetWeaponSightingAttachmentData() { }

	// RVA: 0x5B9BF8C Offset: 0x5B9BF8C VA: 0x5B9BF8C Slot: 200
	public virtual bool IsSightingUIAvailable() { }

	// RVA: 0x5B9C0B8 Offset: 0x5B9C0B8 VA: 0x5B9C0B8
	public void OnAnimationVisibilityChanged(int KNAACMDDJFE) { }

	// RVA: 0x5B9C144 Offset: 0x5B9C144 VA: 0x5B9C144
	public void OnAnimEvent(PPOKFOPLHJI OADIMEDFCLO, object[] KNAACMDDJFE) { }

	// RVA: 0x5B9D840 Offset: 0x5B9D840 VA: 0x5B9D840
	private void IMABFOEIIIM() { }

	// RVA: 0x5B9DA24 Offset: 0x5B9DA24 VA: 0x5B9DA24
	private void EMIDHDKLKCD() { }

	// RVA: 0x5B9CF38 Offset: 0x5B9CF38 VA: 0x5B9CF38
	public void UpdateWeaponActiveOnProptertyVisiblityChange(bool GIMAMJJKGOK) { }

	// RVA: 0x5B9D4A0 Offset: 0x5B9D4A0 VA: 0x5B9D4A0
	private void DEAFEKIKDHD(bool PGHILIFKALF) { }

	// RVA: 0x5B9D760 Offset: 0x5B9D760 VA: 0x5B9D760
	public void OnChangeWeaponFinished() { }

	// RVA: 0x5B9D0F8 Offset: 0x5B9D0F8 VA: 0x5B9D0F8
	private void AIGGKGEIJOO(bool ECGKMBDFGKK) { }

	// RVA: 0x5B9DEB0 Offset: 0x5B9DEB0 VA: 0x5B9DEB0 Slot: 124
	public void OnSightingUIStateChange(bool GKPMLDBGCOG, float IOIFAOICKCN) { }

	[IDTag(0)]
	// RVA: 0x5B9E388 Offset: 0x5B9E388 VA: 0x5B9E388 Slot: 201
	public virtual void SwapWeapon(int LMOGCDDCMJH, bool HPFEILBCLDE = false, List<int> HEGPAPLIFDK) { }

	// RVA: 0x5B9EC6C Offset: 0x5B9EC6C VA: 0x5B9EC6C
	private bool NJJPFGCMKAJ(PBJFPNMNEIK POIALLFIPBN, LGDPEFPFOBK GEJJCKLJBDB) { }

	// RVA: 0x5AF74E4 Offset: 0x5AF74E4 VA: 0x5AF74E4
	public void AutoSwitchWeapon(bool HMICGIMLGCC = false, bool CFMDKDOOAJD = false) { }

	// RVA: 0x5B9EB58 Offset: 0x5B9EB58 VA: 0x5B9EB58
	private bool GCHAFNNAHNH() { }

	// RVA: 0x5B9EE8C Offset: 0x5B9EE8C VA: 0x5B9EE8C
	public bool IsOutOfControlIgnoringFollow() { }

	// RVA: 0x5B9EAEC Offset: 0x5B9EAEC VA: 0x5B9EAEC
	private bool JJBHPEPABAB() { }

	[IDTag(1)]
	// RVA: 0x5B9F19C Offset: 0x5B9F19C VA: 0x5B9F19C Slot: 202
	public virtual void SwapWeapon(PBJFPNMNEIK POIALLFIPBN, bool HPFEILBCLDE = false) { }

	// RVA: 0x5B9F7AC Offset: 0x5B9F7AC VA: 0x5B9F7AC
	private void MJEFHLCMIAA(PBJFPNMNEIK POIALLFIPBN) { }

	// RVA: 0x5B9F938 Offset: 0x5B9F938 VA: 0x5B9F938 Slot: 203
	public virtual void ReloadWeapon() { }

	// RVA: 0x5B9FB34 Offset: 0x5B9FB34 VA: 0x5B9FB34 Slot: 204
	public virtual void FullWeaponAmmo() { }

	// RVA: 0x5B9FB94 Offset: 0x5B9FB94 VA: 0x5B9FB94 Slot: 205
	public virtual void OnGrenadeStartFire() { }

	// RVA: 0x5B9FDE4 Offset: 0x5B9FDE4 VA: 0x5B9FDE4 Slot: 206
	public virtual void OnGrenadeEndFire() { }

	// RVA: 0x5B9FE64 Offset: 0x5B9FE64 VA: 0x5B9FE64 Slot: 207
	public virtual void OnIceWallStartFire() { }

	// RVA: 0x5B9FF24 Offset: 0x5B9FF24 VA: 0x5B9FF24 Slot: 208
	public virtual void OnThrowKnifeStartFire() { }

	// RVA: 0x5BA0044 Offset: 0x5BA0044 VA: 0x5BA0044 Slot: 209
	public virtual void OnThrowKnifeEndFire() { }

	// RVA: 0x5BA00C4 Offset: 0x5BA00C4 VA: 0x5BA00C4 Slot: 210
	public virtual void OnGrenadeQuitFire() { }

	// RVA: 0x5BA0140 Offset: 0x5BA0140 VA: 0x5BA0140 Slot: 211
	public virtual void OnBeginPutDown() { }

	// RVA: 0x5BA019C Offset: 0x5BA019C VA: 0x5BA019C Slot: 212
	public virtual void OnWeaponLift(bool EDLHFPBOENC = false) { }

	// RVA: 0x5BA0294 Offset: 0x5BA0294 VA: 0x5BA0294 Slot: 213
	public virtual void OnWeaponPutDown() { }

	// RVA: 0x5BA03D8 Offset: 0x5BA03D8 VA: 0x5BA03D8 Slot: 214
	public virtual void OnWeaponReloadImmediateStarted(float JBBDEGMNOLP, bool PKNNGEBJNDA = false) { }

	// RVA: 0x5BA0450 Offset: 0x5BA0450 VA: 0x5BA0450 Slot: 215
	public virtual void OnWeaponReloadImmediateFinished(bool PBAFOMKMEKF) { }

	// RVA: 0x5BA04AC Offset: 0x5BA04AC VA: 0x5BA04AC Slot: 216
	public virtual void OnWeaponReloadSpeedChanged(float PLIGAAJEHBO) { }

	// RVA: 0x5BA062C Offset: 0x5BA062C VA: 0x5BA062C Slot: 217
	public virtual void OnWeaponReloadStarted(float JBBDEGMNOLP, bool PKNNGEBJNDA = false) { }

	// RVA: 0x5BA0A20 Offset: 0x5BA0A20 VA: 0x5BA0A20 Slot: 218
	public virtual void OnWeaponReloadFinished(bool PBAFOMKMEKF) { }

	// RVA: 0x5BA0B38 Offset: 0x5BA0B38 VA: 0x5BA0B38
	public void OnWeaponReloadDone(bool MGMDDPHBCOO) { }

	// RVA: 0x5BA0C44 Offset: 0x5BA0C44 VA: 0x5BA0C44
	public void PlayReloadAnim(float JBBDEGMNOLP) { }

	// RVA: 0x5BA0CD8 Offset: 0x5BA0CD8 VA: 0x5BA0CD8
	public void PlaySegmentReloadLoopAnim(float JBBDEGMNOLP) { }

	// RVA: 0x5BA0D6C Offset: 0x5BA0D6C VA: 0x5BA0D6C
	public void PlaySegmentReloadEndAnim(float JBBDEGMNOLP) { }

	// RVA: 0x5BA0E00 Offset: 0x5BA0E00 VA: 0x5BA0E00
	public bool IsPlayingSegmentReloadAnim() { }

	// RVA: 0x5BA0E68 Offset: 0x5BA0E68 VA: 0x5BA0E68
	public bool IsPlayingSegmentReloadEndAnim() { }

	// RVA: 0x5BA0ED0 Offset: 0x5BA0ED0 VA: 0x5BA0ED0
	public void OnWeaponSegmentReloadDone(bool MGMDDPHBCOO) { }

	// RVA: 0x5BA10AC Offset: 0x5BA10AC VA: 0x5BA10AC
	public void OnWeaponSegmentReloadEnd(float PLIGAAJEHBO) { }

	// RVA: 0x5B053FC Offset: 0x5B053FC VA: 0x5B053FC
	public bool IsReloading() { }

	// RVA: 0x5BA11EC Offset: 0x5BA11EC VA: 0x5BA11EC
	public bool IsFireButtonHoldWhenReLoad() { }

	// RVA: 0x5BA131C Offset: 0x5BA131C VA: 0x5BA131C Slot: 219
	public virtual void OnRiflePullBoltStarted(float JBBDEGMNOLP) { }

	// RVA: 0x5BA13F4 Offset: 0x5BA13F4 VA: 0x5BA13F4 Slot: 220
	public virtual void OnRiflePullBoltFinished() { }

	// RVA: 0x5BA1450 Offset: 0x5BA1450 VA: 0x5BA1450 Slot: 221
	public virtual void OnSniperPullBoltStarted(float JBBDEGMNOLP) { }

	// RVA: 0x5BA1528 Offset: 0x5BA1528 VA: 0x5BA1528 Slot: 222
	public virtual void OnSniperPullBoltFinished() { }

	// RVA: 0x5BA1584 Offset: 0x5BA1584 VA: 0x5BA1584
	public void OnSniperPullBoltDone() { }

	// RVA: 0x5BA1600 Offset: 0x5BA1600 VA: 0x5BA1600
	public void PlayChangeWeaponSoundInternal() { }

	// RVA: 0x5B821E0 Offset: 0x5B821E0 VA: 0x5B821E0
	protected bool BADELDPOLPE() { }

	// RVA: 0x5BA1D10 Offset: 0x5BA1D10 VA: 0x5BA1D10
	public void StartJumpOffAirTransporter() { }

	// RVA: 0x5BA26E0 Offset: 0x5BA26E0 VA: 0x5BA26E0
	public void SetLobbySocialDisplayVisible(bool PKDCMPPAHPC) { }

	// RVA: 0x5BA275C Offset: 0x5BA275C VA: 0x5BA275C
	public void FinishOpeningForAdminAbuse() { }

	// RVA: 0x5BA35DC Offset: 0x5BA35DC VA: 0x5BA35DC
	private void MEPMFOBEHJG() { }

	[IteratorStateMachine]
	// RVA: 0x5BA3908 Offset: 0x5BA3908 VA: 0x5BA3908
	private IEnumerator NOIINHCJMBB() { }

	// RVA: 0x5BA39BC Offset: 0x5BA39BC VA: 0x5BA39BC
	private void HPMAAEFNJND() { }

	[IteratorStateMachine]
	// RVA: 0x5BA3A24 Offset: 0x5BA3A24 VA: 0x5BA3A24
	private IEnumerator NJCEGKPNALN() { }

	// RVA: 0x5BA3AD8 Offset: 0x5BA3AD8 VA: 0x5BA3AD8
	private void BFPHFDBMIFO(Animator GNCBNKPPDCI, FlightData BFHDAPFDCNC, PreviewTeamFlightView APKDHKMCGAC) { }

	// RVA: 0x5BA4B3C Offset: 0x5BA4B3C VA: 0x5BA4B3C
	private void EIFPGEHAFOK(PlayableDirector MMPNEADPIGF) { }

	// RVA: 0x5BA29AC Offset: 0x5BA29AC VA: 0x5BA29AC
	private void LEGHHNBAAHJ() { }

	// RVA: 0x5BA48BC Offset: 0x5BA48BC VA: 0x5BA48BC
	private void JPMBILKDLMB() { }

	// RVA: 0x5B29B74 Offset: 0x5B29B74 VA: 0x5B29B74
	private void JDKAGDIMEMB(bool OPMEMOLLJNA = true) { }

	// RVA: 0x5BA2AEC Offset: 0x5BA2AEC VA: 0x5BA2AEC
	private void LGEOKJANHJA(PreviewTeamFlightView APKDHKMCGAC, bool DNLCNLBKFFE = true, FlightData BFHDAPFDCNC) { }

	[IteratorStateMachine]
	// RVA: 0x5BA4C28 Offset: 0x5BA4C28 VA: 0x5BA4C28
	private IEnumerator AMFONJGEMEH(PreviewTeamFlightView APKDHKMCGAC, FlightData BFHDAPFDCNC) { }

	// RVA: 0x5BA3498 Offset: 0x5BA3498 VA: 0x5BA3498
	private void FJDOENJAHIO(bool OCGPBOOMGCP) { }

	// RVA: 0x5BA4D10 Offset: 0x5BA4D10 VA: 0x5BA4D10
	protected void BKBHOFHDMOJ(Player.FMMPPDGAMIJ ODAMNLLNGLC) { }

	// RVA: 0x5BA49DC Offset: 0x5BA49DC VA: 0x5BA49DC
	private void DHHJKEMAODM() { }

	// RVA: 0x5BA4E00 Offset: 0x5BA4E00 VA: 0x5BA4E00
	private void CBLLMODMCDL() { }

	[IteratorStateMachine]
	// RVA: 0x5BA5428 Offset: 0x5BA5428 VA: 0x5BA5428
	private IEnumerator HICJIHAMAJC() { }

	// RVA: 0x5BA32A4 Offset: 0x5BA32A4 VA: 0x5BA32A4
	private void KPAJPMGOOMK() { }

	// RVA: 0x5BA5734 Offset: 0x5BA5734 VA: 0x5BA5734
	protected void BFOHOIIMKOI() { }

	// RVA: 0x5BA54DC Offset: 0x5BA54DC VA: 0x5BA54DC
	public void PlayOnBoardTutorial() { }

	// RVA: 0x5BA6D00 Offset: 0x5BA6D00 VA: 0x5BA6D00
	protected void HEJODFACKBE() { }

	// RVA: 0x5BA7384 Offset: 0x5BA7384 VA: 0x5BA7384
	public void ProcessSkySpeedLeftEffect(uint IICPPMFCINO, ResourceID AEFCAKDKANM, GameObject DMPOJBAOBJF) { }

	// RVA: 0x5BA74B4 Offset: 0x5BA74B4 VA: 0x5BA74B4
	public void ProcessSkySpeedRightEffect(uint DOAOCPDNKIO, ResourceID HCBBNEJOIDO, GameObject CHFDHAAJEJF) { }

	// RVA: 0x5BA75E4 Offset: 0x5BA75E4 VA: 0x5BA75E4
	public void LogFlightAnimInfo(string CDNNPFGBNJO) { }

	// RVA: 0x5BA7BFC Offset: 0x5BA7BFC VA: 0x5BA7BFC
	public void EquipFlight() { }

	// RVA: 0x5B44F18 Offset: 0x5B44F18 VA: 0x5B44F18
	public void UnEquipFlight() { }

	// RVA: 0x5BA85B0 Offset: 0x5BA85B0 VA: 0x5BA85B0
	private void FKFDNHGCHPO() { }

	// RVA: 0x5BA90F4 Offset: 0x5BA90F4 VA: 0x5BA90F4 Slot: 223
	protected virtual void GJKEAOKNDMP() { }

	// RVA: 0x5BA9150 Offset: 0x5BA9150 VA: 0x5BA9150
	public bool IsDrivingFlight() { }

	// RVA: 0x5BA9204 Offset: 0x5BA9204 VA: 0x5BA9204
	private VisualEffectLoadMethod DBGCIOIALFK() { }

	// RVA: 0x5BA8368 Offset: 0x5BA8368 VA: 0x5BA8368
	private VisualEffectLoadMethod FPNKMFGOPOG() { }

	// RVA: 0x5BA8DE4 Offset: 0x5BA8DE4 VA: 0x5BA8DE4
	private bool KKNAJHDMMNN() { }

	// RVA: 0x5B2B564 Offset: 0x5B2B564 VA: 0x5B2B564
	private bool OMAGKOEKDFL() { }

	// RVA: 0x5BA9384 Offset: 0x5BA9384 VA: 0x5BA9384
	private bool DAOBKKDKHHF() { }

	// RVA: 0x5BA940C Offset: 0x5BA940C VA: 0x5BA940C
	protected void LHMNJIMKGBG() { }

	// RVA: 0x5BA9818 Offset: 0x5BA9818 VA: 0x5BA9818
	private void OPHMCJOPJLO() { }

	// RVA: 0x5BA992C Offset: 0x5BA992C VA: 0x5BA992C
	private void JAGFCAAAGJF(uint KBIIDBAKGBJ, ResourceID KMMCBGCILGG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5BAA784 Offset: 0x5BAA784 VA: 0x5BAA784
	public void PlayFlightLandAnimEffect() { }

	// RVA: 0x5BAAA44 Offset: 0x5BAAA44 VA: 0x5BAAA44
	private void IONLNBOKBNO(uint KBIIDBAKGBJ, ResourceID KMMCBGCILGG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5BAAB54 Offset: 0x5BAAB54 VA: 0x5BAAB54
	protected void ENLJHDFHGLL() { }

	// RVA: 0x5B44FDC Offset: 0x5B44FDC VA: 0x5B44FDC
	protected void CCJFLDPEJEE(bool OOGKMBEFKML = true) { }

	// RVA: 0x5BAABE4 Offset: 0x5BAABE4 VA: 0x5BAABE4
	private void OKKMKLEMNPL() { }

	// RVA: 0x5B2B6F8 Offset: 0x5B2B6F8 VA: 0x5B2B6F8
	protected void FCNEHMBBILL() { }

	// RVA: 0x5BAAD4C Offset: 0x5BAAD4C VA: 0x5BAAD4C
	public void StartSkyDiving() { }

	// RVA: 0x5BAC620 Offset: 0x5BAC620 VA: 0x5BAC620
	private void EJKGAKFNFKD() { }

	// RVA: 0x5B1BBCC Offset: 0x5B1BBCC VA: 0x5B1BBCC
	private void IAANLFNAMBJ() { }

	// RVA: 0x5BACAC4 Offset: 0x5BACAC4 VA: 0x5BACAC4
	public void TryRefreshNBEventEffect() { }

	// RVA: 0x5BABEA0 Offset: 0x5BABEA0 VA: 0x5BABEA0
	private void FPKHMHOPCPJ() { }

	// RVA: 0x5B2BA48 Offset: 0x5B2BA48 VA: 0x5B2BA48
	public void ClearSkyDivingVFX() { }

	// RVA: 0x5BA730C Offset: 0x5BA730C VA: 0x5BA730C
	public bool HasUseEagleSkill() { }

	// RVA: 0x5BACA4C Offset: 0x5BACA4C VA: 0x5BACA4C
	public bool HasOwnEagleSkill() { }

	// RVA: 0x5BAC6F0 Offset: 0x5BAC6F0 VA: 0x5BAC6F0
	private void JDEHMKLDKPC() { }

	// RVA: 0x5BAD2C4 Offset: 0x5BAD2C4 VA: 0x5BAD2C4
	private void DKMIGHLMDPM() { }

	// RVA: 0x5BAD4F4 Offset: 0x5BAD4F4 VA: 0x5BAD4F4
	public void StopParachuting(bool FLCAJFDNIFO = true) { }

	// RVA: 0x5BAEA20 Offset: 0x5BAEA20 VA: 0x5BAEA20
	private void ILLEIPMDKID() { }

	// RVA: 0x5BAED78 Offset: 0x5BAED78 VA: 0x5BAED78
	private void CELOPNHFLDO() { }

	// RVA: 0x5BAEFF0 Offset: 0x5BAEFF0 VA: 0x5BAEFF0
	private void ANHBAFGDAEC() { }

	// RVA: 0x5BAF264 Offset: 0x5BAF264 VA: 0x5BAF264
	protected void OPFDMMBBBBE() { }

	// RVA: 0x5BAA968 Offset: 0x5BAA968 VA: 0x5BAA968
	private bool FJHIHJGGIML() { }

	// RVA: 0x5BAF548 Offset: 0x5BAF548 VA: 0x5BAF548
	private void PEPMBNMCBHP() { }

	// RVA: 0x5BAFD08 Offset: 0x5BAFD08 VA: 0x5BAFD08
	private void BLCHPOHOHNB() { }

	// RVA: 0x5BB02F8 Offset: 0x5BB02F8 VA: 0x5BB02F8
	public void StartParachuting() { }

	// RVA: 0x5BB0F0C Offset: 0x5BB0F0C VA: 0x5BB0F0C
	private void CAANIMPDKJI(uint KBIIDBAKGBJ, ResourceID BPKHAGEHPGH, GameObject NKIMHOHELFB) { }

	// RVA: 0x5BB143C Offset: 0x5BB143C VA: 0x5BB143C
	private void OEBOIABPGOK(uint KBIIDBAKGBJ, ResourceID BPKHAGEHPGH) { }

	// RVA: 0x5BB1560 Offset: 0x5BB1560 VA: 0x5BB1560
	public void OnParachuteSkinResCallBack(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x5BB17D8 Offset: 0x5BB17D8 VA: 0x5BB17D8
	public void OnParachuteSkinResCallBackEmpty(uint EIECGJDANGA, bool CFCJDKADMHO, Object PPJNEMJPAPP) { }

	// RVA: 0x5BAFA30 Offset: 0x5BAFA30 VA: 0x5BAFA30
	private void PICCOEHFIDC() { }

	// RVA: 0x5BB1858 Offset: 0x5BB1858 VA: 0x5BB1858
	public void PlayHypeFireEffect(int MINBCDPBDAB, int GNGALAENHMB = -1) { }

	// RVA: 0x5BB1D34 Offset: 0x5BB1D34 VA: 0x5BB1D34
	private void CIGGNDBOBLL() { }

	// RVA: 0x5BB2070 Offset: 0x5BB2070 VA: 0x5BB2070
	protected void CAIEAFNKFIF(int GNGALAENHMB, int CJOCAGOJGOI) { }

	// RVA: 0x5BB24CC Offset: 0x5BB24CC VA: 0x5BB24CC Slot: 224
	public virtual void BeforeSwitchAnimController(bool AOJBOFPAFMA = false) { }

	// RVA: 0x5BB27A4 Offset: 0x5BB27A4 VA: 0x5BB27A4 Slot: 225
	public virtual void SwitchAnimController() { }

	// RVA: 0x5BB2E90 Offset: 0x5BB2E90 VA: 0x5BB2E90
	public void SetAsDriver() { }

	// RVA: 0x5BB2F14 Offset: 0x5BB2F14 VA: 0x5BB2F14 Slot: 226
	public virtual void PlayChangeVehicleSeatAnimation(bool IGHCENPBNFA) { }

	// RVA: 0x5BB2FF8 Offset: 0x5BB2FF8 VA: 0x5BB2FF8
	public void ShowBagPack() { }

	// RVA: 0x5BB3088 Offset: 0x5BB3088 VA: 0x5BB3088
	public void HideBagPack() { }

	// RVA: 0x5BB3128 Offset: 0x5BB3128 VA: 0x5BB3128 Slot: 227
	public virtual void OnSwitchWeaponSkin(uint OCIMBFGIHEH, uint MFAMNCJBDCE) { }

	// RVA: 0x5BB3198 Offset: 0x5BB3198 VA: 0x5BB3198 Slot: 228
	public virtual void OnWeaponAnimFireEffect(int BOOMHGHBPDL = 0) { }

	// RVA: 0x5BB3230 Offset: 0x5BB3230 VA: 0x5BB3230
	public void OnStartChangeWeapon(LLKBKJNHFAO HPAKKCNDGNG, float FNDLCCAMNKE = 1) { }

	// RVA: 0x5B88460 Offset: 0x5B88460 VA: 0x5B88460
	private void ADECOAKMOLF(float GNKGDMLLGOM, float MDDFLHGBIDI, LLKBKJNHFAO.GBPEONLBBOE KLBEMKEAHEK, float LDINMHOJOBI = -1, bool ADNOHFGGBLP = false) { }

	// RVA: 0x5BB3D00 Offset: 0x5BB3D00 VA: 0x5BB3D00 Slot: 229
	public virtual void ResizeSniperFireCollider(float GNKGDMLLGOM, float MDDFLHGBIDI, float LDINMHOJOBI = -1, bool ADNOHFGGBLP = false) { }

	// RVA: 0x5BB40EC Offset: 0x5BB40EC VA: 0x5BB40EC
	private void OKFFINAEDCH(ref float LBJBOKLGJLL, ref float BKJLHOJGJEO) { }

	// RVA: 0x5BB46C0 Offset: 0x5BB46C0 VA: 0x5BB46C0
	private float GJNEJHDJIPA() { }

	// RVA: 0x5B8F95C Offset: 0x5B8F95C VA: 0x5B8F95C
	private float MPPCBCMIILL(float LBJBOKLGJLL) { }

	// RVA: 0x5BB4790 Offset: 0x5BB4790 VA: 0x5BB4790
	private float BHHKKMNMHNC() { }

	// RVA: 0x5BB4460 Offset: 0x5BB4460 VA: 0x5BB4460
	private float JLIPBCIPFIJ(float GNKGDMLLGOM, float MDDFLHGBIDI, float LDINMHOJOBI) { }

	// RVA: 0x5BB48E8 Offset: 0x5BB48E8 VA: 0x5BB48E8
	public float GetAdminAbuseShapeLegPoseCoef() { }

	// RVA: 0x5AFA4E4 Offset: 0x5AFA4E4 VA: 0x5AFA4E4
	public PlayerAdminAbuseShapeComponent GetOrAddAdminAbuseShapeComponent() { }

	// RVA: 0x5AFA3FC Offset: 0x5AFA3FC VA: 0x5AFA3FC
	public bool IsAdminAbuseShapeAllowed() { }

	// RVA: 0x5B19F78 Offset: 0x5B19F78 VA: 0x5B19F78
	public bool IsInAdminAbuseShape() { }

	// RVA: 0x5BB4AD8 Offset: 0x5BB4AD8 VA: 0x5BB4AD8
	private float JDOGHFGCJIB() { }

	// RVA: 0x5BB41A0 Offset: 0x5BB41A0 VA: 0x5BB41A0
	public float GetAdminAbuseShapePoseLift() { }

	// RVA: 0x5BB4CA4 Offset: 0x5BB4CA4 VA: 0x5BB4CA4
	public Vector3 GetHudTopPosition() { }

	// RVA: 0x5BB4C28 Offset: 0x5BB4C28 VA: 0x5BB4C28
	public float GetAdminAbuseShapeBodyMul() { }

	// RVA: 0x5BB4FF4 Offset: 0x5BB4FF4 VA: 0x5BB4FF4
	public float GetAdminAbuseShapeArmBoneMul() { }

	// RVA: 0x5BB5094 Offset: 0x5BB5094 VA: 0x5BB5094
	public float GetAdminAbuseShapeCameraBackScale() { }

	// RVA: 0x5BB5168 Offset: 0x5BB5168 VA: 0x5BB5168
	public float GetAdminAbuseShapeCameraArmRightOffset() { }

	// RVA: 0x5BB5264 Offset: 0x5BB5264 VA: 0x5BB5264
	public void RequestAdminAbuseShapeHangSetup() { }

	// RVA: 0x5BB5394 Offset: 0x5BB5394 VA: 0x5BB5394
	private void EDKKJFHLCMB(UMAData BHALEMFNGJN) { }

	// RVA: 0x5BB5484 Offset: 0x5BB5484 VA: 0x5BB5484 Slot: 230
	public virtual void ResizeCapsuleCollider(float GNKGDMLLGOM, float MDDFLHGBIDI = -1, float EMIBAIDNPKJ = 0, float PBGFKDLHNBH = 0) { }

	// RVA: 0x5B07618 Offset: 0x5B07618 VA: 0x5B07618
	protected void PAIBJJNLAHC(bool OADIMEDFCLO) { }

	// RVA: 0x5B3B644 Offset: 0x5B3B644 VA: 0x5B3B644
	public void OnFireModeChanged(bool PKDHODADMLB) { }

	// RVA: 0x5BB5C3C Offset: 0x5BB5C3C VA: 0x5BB5C3C
	public void SetAimAssistIceWallParams(float CFHNPOPENCF, float ENDMHMIKAIC, Vector4 CLPGNLGGLMJ, Vector4 ILKHEKACLGD) { }

	// RVA: 0x5B44448 Offset: 0x5B44448 VA: 0x5B44448
	public void OnThrowSkillCrossHairFireBegin(bool LNPCFDCFBDP) { }

	// RVA: 0x5BB5D34 Offset: 0x5BB5D34 VA: 0x5BB5D34 Slot: 231
	public virtual Transform GetHeadTF() { }

	// RVA: 0x5BB5EE4 Offset: 0x5BB5EE4 VA: 0x5BB5EE4 Slot: 232
	public virtual Transform GetHipTF() { }

	// RVA: 0x5BB6094 Offset: 0x5BB6094 VA: 0x5BB6094 Slot: 233
	protected virtual Vector3 PGOACNHPOLI() { }

	// RVA: 0x5BB632C Offset: 0x5BB632C VA: 0x5BB632C Slot: 234
	public virtual Transform GetLeftAnkleTF() { }

	// RVA: 0x5BB6438 Offset: 0x5BB6438 VA: 0x5BB6438 Slot: 235
	public virtual Transform GetRightAnkleTF() { }

	// RVA: 0x5BB6544 Offset: 0x5BB6544 VA: 0x5BB6544 Slot: 236
	public virtual Transform GetLeftToeTF() { }

	// RVA: 0x5BB665C Offset: 0x5BB665C VA: 0x5BB665C Slot: 237
	public virtual Transform GetRightToeTF() { }

	// RVA: 0x5BB6774 Offset: 0x5BB6774 VA: 0x5BB6774 Slot: 238
	public virtual Vector3 GetCharacterControllerTopPosition() { }

	// RVA: 0x5B583EC Offset: 0x5B583EC VA: 0x5B583EC
	public float GetCharacterHeight() { }

	// RVA: 0x5BB6AA8 Offset: 0x5BB6AA8 VA: 0x5BB6AA8
	public float GetCharacterCenterY() { }

	// RVA: 0x5B91730 Offset: 0x5B91730 VA: 0x5B91730
	private FDAJGPHKDCE NHPPCNBLCNM(JNHPMNJDKEN LMLGPMJHGKK) { }

	// RVA: 0x5BB6B34 Offset: 0x5BB6B34 VA: 0x5BB6B34
	public int GetWeaponZoomAmplifier() { }

	// RVA: 0x5B89EE8 Offset: 0x5B89EE8 VA: 0x5B89EE8
	protected Vector3 KLNFIDCKAOO(float LHLGBJPNHLI = 1) { }

	// RVA: 0x5BB6D68 Offset: 0x5BB6D68 VA: 0x5BB6D68
	public float GetAimAssisYSensitivity(LLKBKJNHFAO HPAKKCNDGNG) { }

	// RVA: 0x5BB6CA0 Offset: 0x5BB6CA0 VA: 0x5BB6CA0
	public float GetAimAssistDampCoefficient(LLKBKJNHFAO HPAKKCNDGNG) { }

	// RVA: 0x5BB6F5C Offset: 0x5BB6F5C VA: 0x5BB6F5C Slot: 239
	public virtual bool RequestRescureTarget(HMGPJFPFGNN CCPIDIPIAJB) { }

	// RVA: 0x5BB737C Offset: 0x5BB737C VA: 0x5BB737C Slot: 240
	public virtual bool RequestStopResure() { }

	// RVA: 0x5BB7474 Offset: 0x5BB7474 VA: 0x5BB7474
	protected void HENCAKCIPAB() { }

	// RVA: 0x5BB7600 Offset: 0x5BB7600 VA: 0x5BB7600 Slot: 241
	public virtual void PlayRescueActionAnimation(bool MMIFKFMIBIK) { }

	// RVA: 0x5BB7C14 Offset: 0x5BB7C14 VA: 0x5BB7C14
	public bool CheckCanUseIIVTeleportDoor() { }

	// RVA: 0x5BB8040 Offset: 0x5BB8040 VA: 0x5BB8040
	public void RequestUseIIVTeleportDoor(uint KMCEKOCGLNJ) { }

	// RVA: 0x5BB8314 Offset: 0x5BB8314 VA: 0x5BB8314
	public void RequestUsePOIMission(uint MGLNGCPFCNP) { }

	// RVA: 0x5B68D68 Offset: 0x5B68D68 VA: 0x5B68D68
	public void RequestUseTeleportDoor(uint KMCEKOCGLNJ, bool JJCLJHEPLKK = false) { }

	// RVA: 0x5BB8704 Offset: 0x5BB8704 VA: 0x5BB8704
	private void IHFHMEGGCFO(LevelTeleportDoor OMPGOMDOBAJ, uint KMCEKOCGLNJ) { }

	// RVA: 0x5BB8A94 Offset: 0x5BB8A94 VA: 0x5BB8A94
	public bool get_IsFallingLand() { }

	// RVA: 0x5BB8400 Offset: 0x5BB8400 VA: 0x5BB8400
	public bool CheckCanUseTeleportDoor() { }

	// RVA: 0x5BB8B0C Offset: 0x5BB8B0C VA: 0x5BB8B0C
	public bool CheckCanUseFerrisWheel() { }

	// RVA: 0x5BB8E10 Offset: 0x5BB8E10 VA: 0x5BB8E10
	public bool CheckCanUnlockBountyVehicle() { }

	// RVA: 0x5BB91A4 Offset: 0x5BB91A4 VA: 0x5BB91A4
	public BaseLevelObject get_PrayingPlant() { }

	// RVA: 0x5BB91FC Offset: 0x5BB91FC VA: 0x5BB91FC Slot: 242
	public virtual void RequestPlayEmote4Plant(DJPPHMNBDGN IKPONDBFMEN, uint KMCEKOCGLNJ) { }

	// RVA: 0x5BB94D8 Offset: 0x5BB94D8 VA: 0x5BB94D8 Slot: 243
	public virtual void RequestStoreInWareHouse(uint KMCEKOCGLNJ) { }

	// RVA: 0x5BB953C Offset: 0x5BB953C VA: 0x5BB953C Slot: 244
	public virtual void RequestStopStoringInWarehouse() { }

	// RVA: 0x5BB9598 Offset: 0x5BB9598 VA: 0x5BB9598 Slot: 245
	public virtual void RequestOpenTreasury() { }

	// RVA: 0x5BB95F4 Offset: 0x5BB95F4 VA: 0x5BB95F4 Slot: 246
	public virtual void RequestOpenTimingTreasureBox() { }

	// RVA: 0x5BB9650 Offset: 0x5BB9650 VA: 0x5BB9650 Slot: 247
	public virtual void RequestHayrickJump() { }

	// RVA: 0x5BB96AC Offset: 0x5BB96AC VA: 0x5BB96AC Slot: 248
	public virtual void DoSquareDancingTriggerAction() { }

	// RVA: 0x5BB9C10 Offset: 0x5BB9C10 VA: 0x5BB9C10 Slot: 249
	public virtual void LocalStopSquareDancing() { }

	// RVA: 0x5BB9C7C Offset: 0x5BB9C7C VA: 0x5BB9C7C
	public void RequestRiftPassage(uint NCLBLNIABHL, bool PPAJFEMKPLK) { }

	// RVA: 0x5B69980 Offset: 0x5B69980 VA: 0x5B69980
	public void ActionEnergyDeviceBatteryAward(uint DEMMNLMENKK) { }

	// RVA: 0x5BB9DBC Offset: 0x5BB9DBC VA: 0x5BB9DBC
	public void ActionEnergyDeviceBattery(uint DEMMNLMENKK) { }

	[IteratorStateMachine]
	// RVA: 0x5BB9F70 Offset: 0x5BB9F70 VA: 0x5BB9F70
	private IEnumerator MOJBBNHIJJG(uint DEMMNLMENKK) { }

	// RVA: 0x5BBA03C Offset: 0x5BBA03C VA: 0x5BBA03C
	public void NBEatNoodle() { }

	[IteratorStateMachine]
	// RVA: 0x5BBA25C Offset: 0x5BBA25C VA: 0x5BBA25C
	private IEnumerator PDGKAOMLIJN() { }

	// RVA: 0x5BBA308 Offset: 0x5BBA308 VA: 0x5BBA308
	public void SeafoodEatCookie() { }

	[IteratorStateMachine]
	// RVA: 0x5BBA528 Offset: 0x5BBA528 VA: 0x5BBA528
	private IEnumerator BINAJOLGCJP() { }

	// RVA: 0x5BBA5D4 Offset: 0x5BBA5D4 VA: 0x5BBA5D4
	public void EatInfiniteCake(uint HIHOKLNGMEP) { }

	[IteratorStateMachine]
	// RVA: 0x5BBA778 Offset: 0x5BBA778 VA: 0x5BBA778
	private IEnumerator GGLECJIONPF(uint HIHOKLNGMEP) { }

	// RVA: 0x5BBA83C Offset: 0x5BBA83C VA: 0x5BBA83C
	public void ActionWinterLandDeer(uint GKCLJFKFBNC) { }

	[IteratorStateMachine]
	// RVA: 0x5BBA95C Offset: 0x5BBA95C VA: 0x5BBA95C
	private IEnumerator OOOAHJPNPOL(uint GKCLJFKFBNC) { }

	// RVA: 0x5BB99D8 Offset: 0x5BB99D8 VA: 0x5BB99D8
	public void LocalStartSquareDancing(uint DEKJCDHOMCE) { }

	// RVA: 0x5BBB5C0 Offset: 0x5BBB5C0 VA: 0x5BBB5C0 Slot: 250
	public virtual void RequestStopEmote4Plant() { }

	// RVA: 0x5BBB634 Offset: 0x5BBB634 VA: 0x5BBB634 Slot: 251
	public virtual void StopPlayEmotion() { }

	// RVA: 0x5BBB730 Offset: 0x5BBB730 VA: 0x5BBB730 Slot: 252
	public virtual void RequestSyncStopEmotion(bool KNDHGDOBHNI = false) { }

	// RVA: 0x5BBB814 Offset: 0x5BBB814 VA: 0x5BBB814 Slot: 253
	public virtual void StopEmote4Plant() { }

	// RVA: 0x5BBB8D8 Offset: 0x5BBB8D8 VA: 0x5BBB8D8
	public void RequestEnterMusicShootZone(uint MGLNGCPFCNP) { }

	// RVA: 0x5BBB9C4 Offset: 0x5BBB9C4 VA: 0x5BBB9C4
	public void RequestEnterSoloDance() { }

	// RVA: 0x5BBBD34 Offset: 0x5BBBD34 VA: 0x5BBBD34
	public void RequestSoloDanceReady() { }

	// RVA: 0x5BBBE04 Offset: 0x5BBBE04 VA: 0x5BBBE04
	public void RequestQuitSoloDance() { }

	// RVA: 0x5BBBED4 Offset: 0x5BBBED4 VA: 0x5BBBED4
	public void RequestInviteSoloDanceOpponent(bool HGLFAKEFIIP) { }

	// RVA: 0x5B5CEBC Offset: 0x5B5CEBC VA: 0x5B5CEBC
	public void RequestExitMusicShootZone(uint MGLNGCPFCNP, bool GCDNEOOIDCF = false) { }

	// RVA: 0x5BBC028 Offset: 0x5BBC028 VA: 0x5BBC028 Slot: 254
	public virtual void RequestOpenRangeShop(uint KMCEKOCGLNJ) { }

	// RVA: 0x5BBC4C0 Offset: 0x5BBC4C0 VA: 0x5BBC4C0 Slot: 255
	public virtual void RequestPray4EscortBoss(uint KMCEKOCGLNJ) { }

	// RVA: 0x5BBC7AC Offset: 0x5BBC7AC VA: 0x5BBC7AC Slot: 256
	public virtual void RequestStopPraying4EscortBoss() { }

	// RVA: 0x5BBC808 Offset: 0x5BBC808 VA: 0x5BBC808 Slot: 257
	public virtual void OnEscortBossStatusChanged() { }

	// RVA: 0x5BBCA20 Offset: 0x5BBCA20 VA: 0x5BBCA20 Slot: 258
	public virtual void RequestGetOnFerrisWheel() { }

	// RVA: 0x5BBCCB0 Offset: 0x5BBCCB0 VA: 0x5BBCCB0 Slot: 259
	public virtual void RequestUseTeamGatherPoint() { }

	// RVA: 0x5BBCEB4 Offset: 0x5BBCEB4 VA: 0x5BBCEB4 Slot: 260
	public virtual bool CheckCanUseTeamGatherPoint() { }

	// RVA: 0x5BBCFAC Offset: 0x5BBCFAC VA: 0x5BBCFAC Slot: 261
	public virtual bool CheckTeamGatherPointIAmInCanUse() { }

	// RVA: 0x5BBD20C Offset: 0x5BBD20C VA: 0x5BBD20C Slot: 262
	public virtual bool CheckTeamGatherCanUse(Vector3 NJBDGJICANG) { }

	// RVA: 0x5BBD928 Offset: 0x5BBD928 VA: 0x5BBD928 Slot: 263
	public virtual void RequestUnlockBountyVehicle() { }

	// RVA: 0x5BBDA28 Offset: 0x5BBDA28 VA: 0x5BBDA28 Slot: 264
	public virtual bool CheckCanOpenBountyBox() { }

	// RVA: 0x5BBDDE4 Offset: 0x5BBDDE4 VA: 0x5BBDDE4 Slot: 265
	public virtual bool CheckCanOpenWeRunBox() { }

	// RVA: 0x5BBDF08 Offset: 0x5BBDF08 VA: 0x5BBDF08 Slot: 266
	public virtual void RequestGetOffFerrisWheel() { }

	// RVA: 0x5BBE148 Offset: 0x5BBE148 VA: 0x5BBE148
	public void RequestEnterServerMiniGame(uint IHAOKNDMAPP) { }

	// RVA: 0x5BBE2B0 Offset: 0x5BBE2B0 VA: 0x5BBE2B0
	public void RequestGiveSnowball(uint JOOCDPMPJOC) { }

	// RVA: 0x5BBE4DC Offset: 0x5BBE4DC VA: 0x5BBE4DC
	public bool CanWeaponCombine(LLKBKJNHFAO IAIAJGABPAL) { }

	// RVA: 0x5BBE614 Offset: 0x5BBE614 VA: 0x5BBE614 Slot: 267
	public virtual void DoUpdateActionState(EAcationState GJNEDEBMCFP, EPreparationTimerType PNMDDDFOILN, float HJBOJPKAGEA, object[] CHAFNFPMHFL) { }

	[IDTag(1)]
	// RVA: 0x5BBE6E4 Offset: 0x5BBE6E4 VA: 0x5BBE6E4
	public void MountWeaponGameObject(LLKBKJNHFAO HPAKKCNDGNG, bool FCOONKDCELC) { }

	[IDTag(0)]
	// RVA: 0x5BBF0D4 Offset: 0x5BBF0D4 VA: 0x5BBF0D4
	public void MountWeaponGameObject(LLKBKJNHFAO HPAKKCNDGNG) { }

	// RVA: 0x5BBF6A4 Offset: 0x5BBF6A4 VA: 0x5BBF6A4
	public void SetQTEWeaponToTransform(LLKBKJNHFAO HPAKKCNDGNG, string IABOLBGKOJD) { }

	// RVA: 0x5B8C564 Offset: 0x5B8C564 VA: 0x5B8C564
	public bool IsFreeMove() { }

	// RVA: 0x5B05490 Offset: 0x5B05490 VA: 0x5B05490
	public bool IsFiring() { }

	// RVA: 0x5BBF9FC Offset: 0x5BBF9FC VA: 0x5BBF9FC
	public bool ShouldBlockDriverFireByBrakeTurn(bool GPGOIFHHMDI) { }

	// RVA: 0x5BBFB38 Offset: 0x5BBFB38 VA: 0x5BBFB38
	public void PreloadVehicleAnims(Vehicle MABNHGFOHON, bool IIOLGNFAHJA) { }

	// RVA: 0x5BBFCD8 Offset: 0x5BBFCD8 VA: 0x5BBFCD8
	private void GOONKIHFFCO(Vehicle LMMICKKKMFH) { }

	// RVA: 0x5BBFEEC Offset: 0x5BBFEEC VA: 0x5BBFEEC
	private void LIPMNJOGBEI() { }

	// RVA: 0x5BBFFD0 Offset: 0x5BBFFD0 VA: 0x5BBFFD0
	public void BlockFireOnGetOnVehicleReq() { }

	// RVA: 0x5BC00E0 Offset: 0x5BC00E0 VA: 0x5BC00E0
	public bool IsFireBlockedByGetOnVehicleReq() { }

	// RVA: 0x5BC01E0 Offset: 0x5BC01E0 VA: 0x5BC01E0
	public bool IsSightingBlockedByGetOnVehicleReq() { }

	// RVA: 0x5BC02C4 Offset: 0x5BC02C4 VA: 0x5BC02C4
	public bool IsSightingBlockedByMatchEnd() { }

	// RVA: 0x5BC03A4 Offset: 0x5BC03A4 VA: 0x5BC03A4
	public bool IsInExpansionAbility() { }

	// RVA: 0x5BC0440 Offset: 0x5BC0440 VA: 0x5BC0440
	public bool IsWeaponInAutoCharge() { }

	// RVA: 0x5B6B748 Offset: 0x5B6B748 VA: 0x5B6B748
	public bool IsHoldingFireForSingleShot() { }

	// RVA: 0x5BC04DC Offset: 0x5BC04DC VA: 0x5BC04DC
	public bool IsHoldingFireForUAV() { }

	// RVA: 0x5BC05AC Offset: 0x5BC05AC VA: 0x5BC05AC
	public bool IsSniperPullingBolt() { }

	// RVA: 0x5BC0638 Offset: 0x5BC0638 VA: 0x5BC0638
	public bool IsHiraishinOnHand() { }

	// RVA: 0x5BC0748 Offset: 0x5BC0748 VA: 0x5BC0748
	public LLKBKJNHFAO.EFGFICOOHDK GetWeaponType() { }

	// RVA: 0x5BC07FC Offset: 0x5BC07FC VA: 0x5BC07FC
	public int GetWeaponSubType() { }

	// RVA: 0x5BC08B0 Offset: 0x5BC08B0 VA: 0x5BC08B0
	public void ExitTriggers(bool NDDLBAOLAAA = true, bool EECDPNMJJLI = true) { }

	// RVA: 0x5B2E584 Offset: 0x5B2E584 VA: 0x5B2E584
	public void ExitPickupTriggers() { }

	// RVA: 0x5BC0BF0 Offset: 0x5BC0BF0 VA: 0x5BC0BF0 Slot: 268
	public virtual void OnGetOnFerrisWheel(LevelFerrisWheel NJIAEPFHHFD, byte DMDMMMPAEDA, byte FOICHBGKPHG) { }

	// RVA: 0x5BC0EDC Offset: 0x5BC0EDC VA: 0x5BC0EDC Slot: 269
	public virtual void OnGetOffFerrisWheel(byte DMDMMMPAEDA, byte FOICHBGKPHG) { }

	// RVA: 0x5BC1150 Offset: 0x5BC1150 VA: 0x5BC1150
	protected void PIIGCKMENKI() { }

	// RVA: 0x5BC1264 Offset: 0x5BC1264 VA: 0x5BC1264 Slot: 270
	public virtual void OnGetOnVehicle(Vehicle LMMICKKKMFH) { }

	// RVA: 0x5BC31B0 Offset: 0x5BC31B0 VA: 0x5BC31B0
	private bool OJGJDNLGJDM(Vector3 DDJNJHKNOED, Vehicle OLLGKHHKOIN, float MDDFLHGBIDI, float GNKGDMLLGOM, int IAFEKOKHCND) { }

	// RVA: 0x5BC35C8 Offset: 0x5BC35C8 VA: 0x5BC35C8
	public bool GetOffVehiclePosition(out Vector3 HBKICEFHOAN, Vehicle OFKLDBCHIEI) { }

	// RVA: 0x5BC4F00 Offset: 0x5BC4F00 VA: 0x5BC4F00
	public Vector3 GetOffChairPosition() { }

	// RVA: 0x5BC4FE8 Offset: 0x5BC4FE8 VA: 0x5BC4FE8
	private Vector3 EGEDIIPGMHC(Vector3 OCNLEDJNJAE) { }

	// RVA: 0x5BC541C Offset: 0x5BC541C VA: 0x5BC541C
	public void OnLeaderPosChange(float JFNNEFJACOK) { }

	// RVA: 0x5BC5508 Offset: 0x5BC5508 VA: 0x5BC5508 Slot: 271
	public virtual void OnGetOffVehicle() { }

	// RVA: 0x5BC65B4 Offset: 0x5BC65B4 VA: 0x5BC65B4
	public bool GetOnStropPrecheck() { }

	// RVA: 0x5BC69E4 Offset: 0x5BC69E4 VA: 0x5BC69E4 Slot: 272
	public virtual void OnGetOnStrop(LevelStrop OFNJCIDGMMA, float BDPKCGHJAJO, float EKDMOPFBCDG, bool OCKLCCHHPFK) { }

	// RVA: 0x5BC7BA8 Offset: 0x5BC7BA8 VA: 0x5BC7BA8
	private void FPPKPCGBCJN() { }

	// RVA: 0x5BC7CE4 Offset: 0x5BC7CE4 VA: 0x5BC7CE4
	private bool IENHCKJPFPJ() { }

	// RVA: 0x5BC7E28 Offset: 0x5BC7E28 VA: 0x5BC7E28
	public void OnStropRingGOCallBack(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject APDNDLCPIGF) { }

	// RVA: 0x5BC88C4 Offset: 0x5BC88C4 VA: 0x5BC88C4
	private void OFCBIAGJCAA(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject APDNDLCPIGF) { }

	// RVA: 0x5BC8A10 Offset: 0x5BC8A10 VA: 0x5BC8A10 Slot: 273
	public virtual void OnGetOffStrop(float LOIMKEBDAPB) { }

	// RVA: 0x5BC94E8 Offset: 0x5BC94E8 VA: 0x5BC94E8
	protected void OGPNBDDNABB() { }

	// RVA: 0x5BC95C4 Offset: 0x5BC95C4 VA: 0x5BC95C4
	public void SceneEditUpdateTransform() { }

	// RVA: 0x5BC9C78 Offset: 0x5BC9C78 VA: 0x5BC9C78
	public void SceneEditDisablePlayer() { }

	// RVA: 0x5BC9E20 Offset: 0x5BC9E20 VA: 0x5BC9E20
	public void SceneEditEnablePlayer() { }

	// RVA: 0x5BC9FCC Offset: 0x5BC9FCC VA: 0x5BC9FCC
	public void OnSceneEditPutDown() { }

	// RVA: 0x5BC78EC Offset: 0x5BC78EC VA: 0x5BC78EC
	private void KPLMBBNILKK() { }

	// RVA: 0x5BCA21C Offset: 0x5BCA21C VA: 0x5BCA21C Slot: 111
	public bool HasGrapplingHook() { }

	// RVA: 0x5BCA378 Offset: 0x5BCA378 VA: 0x5BCA378 Slot: 113
	public bool HasVMEHook() { }

	// RVA: 0x5B44D40 Offset: 0x5B44D40 VA: 0x5B44D40 Slot: 112
	public bool HasHook() { }

	// RVA: 0x5BCA4DC Offset: 0x5BCA4DC VA: 0x5BCA4DC Slot: 108
	public bool IsOnGrapplingHook() { }

	// RVA: 0x5B037A8 Offset: 0x5B037A8 VA: 0x5B037A8 Slot: 109
	public bool IsOnHook() { }

	// RVA: 0x5BCA554 Offset: 0x5BCA554 VA: 0x5BCA554 Slot: 110
	public bool IsOnVMEHook() { }

	// RVA: 0x5BCA5D4 Offset: 0x5BCA5D4 VA: 0x5BCA5D4
	public void OnGrapplingHookSpawned(LevelGrapplingHook HIBAOOKHDDP) { }

	// RVA: 0x5BCA65C Offset: 0x5BCA65C VA: 0x5BCA65C
	public void OnGrapplingHookHooked() { }

	[CompilerGenerated]
	// RVA: 0x5BCA6D0 Offset: 0x5BCA6D0 VA: 0x5BCA6D0
	public bool get_NeedGlideAfterHookLanding() { }

	[CompilerGenerated]
	// RVA: 0x5BCA6DC Offset: 0x5BCA6DC VA: 0x5BCA6DC
	public void set_NeedGlideAfterHookLanding(bool JMBIHKHIHFF) { }

	// RVA: 0x5B44E3C Offset: 0x5B44E3C VA: 0x5B44E3C
	public void OnGrapplingHookDestroyed() { }

	// RVA: 0x5B03820 Offset: 0x5B03820 VA: 0x5B03820
	public void GetOffGrapplingHook() { }

	// RVA: 0x5BCA6E8 Offset: 0x5BCA6E8 VA: 0x5BCA6E8
	public void OnGrapplingHookReEnter(Vector3 FBFNACCAKEP) { }

	// RVA: 0x5BCA81C Offset: 0x5BCA81C VA: 0x5BCA81C
	public void StartOnGrapplingHook() { }

	// RVA: 0x5BCB104 Offset: 0x5BCB104 VA: 0x5BCB104
	public void StopOnGrapplingHook() { }

	// RVA: 0x5BCAD50 Offset: 0x5BCAD50 VA: 0x5BCAD50
	public void AddGrapplingHookGunEfeect(bool MIGCJINAHIJ) { }

	// RVA: 0x5BCB59C Offset: 0x5BCB59C VA: 0x5BCB59C
	public bool HasSwingSpider() { }

	// RVA: 0x5B038AC Offset: 0x5B038AC VA: 0x5B038AC
	public bool IsOnSwing() { }

	// RVA: 0x5BCB698 Offset: 0x5BCB698 VA: 0x5BCB698
	public void OnSwingSpiderSpawned(LevelSwingSpider OKFPOJKMLGE) { }

	// RVA: 0x5BCB720 Offset: 0x5BCB720 VA: 0x5BCB720
	public void OnSwingSpiderAttached() { }

	// RVA: 0x5BCB794 Offset: 0x5BCB794 VA: 0x5BCB794
	public void OnSwingSpiderDestroyed() { }

	// RVA: 0x5B03924 Offset: 0x5B03924 VA: 0x5B03924
	public void GetOffSwingSpider(bool GOAFLLMOAGL = true) { }

	// RVA: 0x5BCB8D8 Offset: 0x5BCB8D8 VA: 0x5BCB8D8
	public void OnSwingSpiderReEnter(Vector3 FBFNACCAKEP) { }

	// RVA: 0x5BCBB88 Offset: 0x5BCBB88 VA: 0x5BCBB88
	public void StartOnSwingSpider() { }

	// RVA: 0x5BCC68C Offset: 0x5BCC68C VA: 0x5BCC68C
	public void StopOnSwingSpider() { }

	// RVA: 0x5BCC29C Offset: 0x5BCC29C VA: 0x5BCC29C
	public void AddSwingGunEffect(bool MIGCJINAHIJ) { }

	// RVA: 0x5BCCD60 Offset: 0x5BCCD60 VA: 0x5BCCD60
	public void OnStartSprint() { }

	// RVA: 0x5BCCE30 Offset: 0x5BCCE30 VA: 0x5BCCE30
	public void OnFinishSprint() { }

	// RVA: 0x5BCCF60 Offset: 0x5BCCF60 VA: 0x5BCCF60
	public void OnStartFaithJuming() { }

	// RVA: 0x5BCCFE4 Offset: 0x5BCCFE4 VA: 0x5BCCFE4
	public void StartFaithJumping() { }

	// RVA: 0x5BCD530 Offset: 0x5BCD530 VA: 0x5BCD530
	public void OnFaithJumpingLand() { }

	// RVA: 0x5BCD92C Offset: 0x5BCD92C VA: 0x5BCD92C
	public void StopFaithJumping() { }

	// RVA: 0x5BCDE48 Offset: 0x5BCDE48 VA: 0x5BCDE48 Slot: 130
	public void OnReusableObjectRecycled(ResourceID NDNMNKMLFIN, GameObject APLOHOJKLAG) { }

	// RVA: 0x5B345FC Offset: 0x5B345FC VA: 0x5B345FC
	private void DBBKOMLFNDN() { }

	// RVA: 0x5B3477C Offset: 0x5B3477C VA: 0x5B3477C
	private void DLFAGOLJDCH() { }

	// RVA: 0x5BCDFD0 Offset: 0x5BCDFD0 VA: 0x5BCDFD0
	public void StartJumpOffStrop(bool HGAKHBIEDCC) { }

	// RVA: 0x5BCE308 Offset: 0x5BCE308 VA: 0x5BCE308
	public void SwitchStrop() { }

	// RVA: 0x5BCE78C Offset: 0x5BCE78C VA: 0x5BCE78C
	public void StropDash() { }

	// RVA: 0x5BB8A28 Offset: 0x5BB8A28 VA: 0x5BB8A28
	public bool IsFalling() { }

	// RVA: 0x5B036F4 Offset: 0x5B036F4 VA: 0x5B036F4 Slot: 105
	public bool IsOnStrop() { }

	// RVA: 0x5B09EAC Offset: 0x5B09EAC VA: 0x5B09EAC
	public bool IsOnRailStrop() { }

	// RVA: 0x5B82134 Offset: 0x5B82134 VA: 0x5B82134
	public bool DisableFireOnStrop() { }

	// RVA: 0x5BCEA20 Offset: 0x5BCEA20 VA: 0x5BCEA20
	public bool IsAbleToSwitchStrop() { }

	// RVA: 0x5B20FA8 Offset: 0x5B20FA8 VA: 0x5B20FA8
	public bool IsStropState() { }

	// RVA: 0x5B10C0C Offset: 0x5B10C0C VA: 0x5B10C0C Slot: 106
	public bool IsOnChair() { }

	// RVA: 0x5B10CC0 Offset: 0x5B10CC0 VA: 0x5B10CC0
	public bool IsOnLevelSwing() { }

	// RVA: 0x5BCEB04 Offset: 0x5BCEB04 VA: 0x5BCEB04
	public void OnGetOnLevelSwing(LevelSwing LEEHJAGOLJB) { }

	// RVA: 0x5BCF038 Offset: 0x5BCF038 VA: 0x5BCF038 Slot: 274
	public virtual void OnGetOffLevelSwing(LevelSwing LEEHJAGOLJB) { }

	// RVA: 0x5B67F1C Offset: 0x5B67F1C VA: 0x5B67F1C
	protected void DHKCPILPIND(uint KMCEKOCGLNJ) { }

	// RVA: 0x5B63E88 Offset: 0x5B63E88 VA: 0x5B63E88
	protected void HMMHHFEAHPO(DJPPHMNBDGN IKPONDBFMEN, uint KMCEKOCGLNJ) { }

	// RVA: 0x5BCF4D8 Offset: 0x5BCF4D8 VA: 0x5BCF4D8
	public Vector3 GetOffLevelSwingPosition() { }

	// RVA: 0x5B10D74 Offset: 0x5B10D74 VA: 0x5B10D74
	public bool IsOnSeesaw() { }

	// RVA: 0x5BCF5C0 Offset: 0x5BCF5C0 VA: 0x5BCF5C0 Slot: 114
	public LevelStrop GetStropIAmOn() { }

	// RVA: 0x5B03640 Offset: 0x5B03640 VA: 0x5B03640 Slot: 101
	public bool IsInVehicle() { }

	// RVA: 0x5AF7E64 Offset: 0x5AF7E64 VA: 0x5AF7E64
	public Vehicle GetVehicleIAmIn() { }

	// RVA: 0x5B4B484 Offset: 0x5B4B484 VA: 0x5B4B484
	public bool IsInVehicleOrHelicopter() { }

	// RVA: 0x5B939A8 Offset: 0x5B939A8 VA: 0x5B939A8
	public Vehicle GetVehicleOrHelicopterIAmIn() { }

	// RVA: 0x5BCF620 Offset: 0x5BCF620 VA: 0x5BCF620
	public bool IsInHelicopter(bool BNCFLGMCOPJ) { }

	// RVA: 0x5BCF864 Offset: 0x5BCF864 VA: 0x5BCF864
	public void ApplyVechileControl(CIIDHGBAIPC CBIFFLFBINA, Vector3 MJONJCOOFDE) { }

	// RVA: 0x5BCFA94 Offset: 0x5BCFA94 VA: 0x5BCFA94 Slot: 98
	public List<Vector3> GetBoundingBoxList() { }

	// RVA: 0x5BCFE10 Offset: 0x5BCFE10 VA: 0x5BCFE10 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x5BCFF70 Offset: 0x5BCFF70 VA: 0x5BCFF70
	public void RegisterDynamicPVS() { }

	// RVA: 0x5BD0194 Offset: 0x5BD0194 VA: 0x5BD0194
	public void UnRegisterDynamicPVS() { }

	// RVA: 0x5BD02E0 Offset: 0x5BD02E0 VA: 0x5BD02E0
	private void PLCNKEPCMCH(bool PKDCMPPAHPC) { }

	// RVA: 0x5BD035C Offset: 0x5BD035C VA: 0x5BD035C Slot: 93
	public Vector3 GetCameraTrackableEntityPosition() { }

	// RVA: 0x5BD05D4 Offset: 0x5BD05D4 VA: 0x5BD05D4 Slot: 95
	public Quaternion GetCameraTrackableEntityAimRotation() { }

	// RVA: 0x5BD0664 Offset: 0x5BD0664 VA: 0x5BD0664 Slot: 275
	public virtual Vector3 GetCameraTrackableEntityTopPosition() { }

	// RVA: 0x5BD0B14 Offset: 0x5BD0B14 VA: 0x5BD0B14 Slot: 96
	public Transform GetCameraTrackableEntityTransfrom() { }

	// RVA: 0x5BD0C3C Offset: 0x5BD0C3C VA: 0x5BD0C3C Slot: 97
	public bool IsCameraTrackableEntityAlive() { }

	// RVA: 0x5BD0D80 Offset: 0x5BD0D80 VA: 0x5BD0D80 Slot: 276
	public virtual bool IsOutOfControl() { }

	// RVA: 0x5B8C500 Offset: 0x5B8C500 VA: 0x5B8C500
	public bool get_IsPassiveMoving() { }

	// RVA: 0x5BD0EBC Offset: 0x5BD0EBC VA: 0x5BD0EBC
	public bool get_IsCarrying() { }

	[CompilerGenerated]
	// RVA: 0x5BD0F94 Offset: 0x5BD0F94 VA: 0x5BD0F94
	public void set_AllowRotateIfOutOfControl(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5BD0FA0 Offset: 0x5BD0FA0 VA: 0x5BD0FA0
	public bool get_AllowRotateIfOutOfControl() { }

	[CompilerGenerated]
	// RVA: 0x5BD0FAC Offset: 0x5BD0FAC VA: 0x5BD0FAC
	public void set_AllowBuildingGunIfOutOfControl(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5BD0FB8 Offset: 0x5BD0FB8 VA: 0x5BD0FB8
	public bool get_AllowBuildingGunIfOutOfControl() { }

	// RVA: 0x5BD0FC4 Offset: 0x5BD0FC4 VA: 0x5BD0FC4 Slot: 277
	public virtual bool IsLocalPlayerOutOfControlNeedUpdataAimRotaion() { }

	// RVA: 0x5BD109C Offset: 0x5BD109C VA: 0x5BD109C Slot: 278
	public virtual bool NeedTickWhenDead() { }

	// RVA: 0x5BC60CC Offset: 0x5BC60CC VA: 0x5BC60CC
	public void SetDriverSteeringAngle(float PCECDOJFDCB) { }

	// RVA: 0x5BD1108 Offset: 0x5BD1108 VA: 0x5BD1108
	public void SetHasDriverForAim(float PCECDOJFDCB) { }

	// RVA: 0x5BD11B8 Offset: 0x5BD11B8 VA: 0x5BD11B8
	private ResourceID NPMJLAKHGCB() { }

	// RVA: 0x5BD1328 Offset: 0x5BD1328 VA: 0x5BD1328
	public bool HasCustomAnimation() { }

	// RVA: 0x5B71120 Offset: 0x5B71120 VA: 0x5B71120
	public bool get_IsPlayingCustomAnimation() { }

	// RVA: 0x5B9CD18 Offset: 0x5B9CD18 VA: 0x5B9CD18
	public bool get_IsPlayingFreezeCustomAnimation() { }

	// RVA: 0x5BD13DC Offset: 0x5BD13DC VA: 0x5BD13DC
	public bool get_IsPlayingWalk() { }

	// RVA: 0x5BD1484 Offset: 0x5BD1484 VA: 0x5BD1484
	public bool get_IsPlayingMedKit() { }

	// RVA: 0x5BD15B4 Offset: 0x5BD15B4 VA: 0x5BD15B4
	public bool get_IsSwimmingSurfChange() { }

	// RVA: 0x5B88904 Offset: 0x5B88904 VA: 0x5B88904
	public bool get_IsSwimmingDead() { }

	// RVA: 0x5BD16B0 Offset: 0x5BD16B0 VA: 0x5BD16B0 Slot: 279
	public virtual bool RequestPlayCustomAnimation() { }

	// RVA: 0x5BD1DFC Offset: 0x5BD1DFC VA: 0x5BD1DFC
	public void SpawnBattleFlagOnHand() { }

	// RVA: 0x5BD1FF0 Offset: 0x5BD1FF0 VA: 0x5BD1FF0
	protected void GBGDECLDLJJ() { }

	// RVA: 0x5B9CBF4 Offset: 0x5B9CBF4 VA: 0x5B9CBF4
	protected void OEJDDLPNPKC() { }

	// RVA: 0x5BD246C Offset: 0x5BD246C VA: 0x5BD246C
	protected Vector3 KODEBLDECJD() { }

	// RVA: 0x5BD2648 Offset: 0x5BD2648 VA: 0x5BD2648
	public GameObject GetBattleFlagOnGround() { }

	// RVA: 0x5BD26F0 Offset: 0x5BD26F0 VA: 0x5BD26F0
	public void ClearOnGroundBattleFlagRef() { }

	// RVA: 0x5BD27BC Offset: 0x5BD27BC VA: 0x5BD27BC
	public ResourceID GetBattleFlagResId() { }

	// RVA: 0x5BD281C Offset: 0x5BD281C VA: 0x5BD281C
	public void ChangedBattleFlagToGround() { }

	// RVA: 0x5BD2EC4 Offset: 0x5BD2EC4 VA: 0x5BD2EC4 Slot: 280
	public virtual bool RequestUseBattleFlag() { }

	// RVA: 0x5BCEDCC Offset: 0x5BCEDCC VA: 0x5BCEDCC
	protected void JLFOHGILNLN() { }

	// RVA: 0x5B9D1F8 Offset: 0x5B9D1F8 VA: 0x5B9D1F8
	private void AKCJOIEOCCL() { }

	// RVA: 0x5B9CDC8 Offset: 0x5B9CDC8 VA: 0x5B9CDC8
	public void StopAnimEfects(bool IACANODHMHE = false) { }

	// RVA: 0x5BD3628 Offset: 0x5BD3628 VA: 0x5BD3628
	public void ResetClothEffectEmoteShowMaskVisibility() { }

	// RVA: 0x5BD36F8 Offset: 0x5BD36F8 VA: 0x5BD36F8
	public uint GetNowPlayeAvatarId() { }

	// RVA: 0x5BD1948 Offset: 0x5BD1948 VA: 0x5BD1948
	public void PlayCustomAnimation(sbyte MKMFPEHLKJD = 0) { }

	// RVA: 0x5BD38B4 Offset: 0x5BD38B4 VA: 0x5BD38B4 Slot: 281
	public virtual bool RequestPlayEmotionAnimation(uint PODJHGGBHOB = 1, float JLOEJDIKKGO = 0, Action<bool> PKDILIFGKIM, bool PECFJLLCFEF = false, bool JFEIBDMAFEB = false, bool OKEJBLLODHN = false) { }

	// RVA: 0x5BD41DC Offset: 0x5BD41DC VA: 0x5BD41DC
	private static bool MMEABFFKCCB(uint PODJHGGBHOB) { }

	// RVA: 0x5BD3C68 Offset: 0x5BD3C68 VA: 0x5BD3C68
	public bool CheckCanPlayEmotion(uint PODJHGGBHOB) { }

	// RVA: 0x5BD43A8 Offset: 0x5BD43A8 VA: 0x5BD43A8 Slot: 282
	public virtual bool CanPlayEmotion(bool DOODNCHNCAK = false) { }

	// RVA: 0x5BD4714 Offset: 0x5BD4714 VA: 0x5BD4714
	public bool IsCanChange(bool EHLCFFAOLKN = false) { }

	// RVA: 0x5BD49E8 Offset: 0x5BD49E8 VA: 0x5BD49E8
	public void PlayTransformSound(ResourceID HJLKOPNDBLO) { }

	// RVA: 0x5B9A39C Offset: 0x5B9A39C VA: 0x5B9A39C
	public AnimationRuntimeHandle PlayAnimation(ResourceID JPICNBIKLEM, bool GKMPPLHFJCE = false, bool IMBOPABBACA = false, float HIGABCLNGNC = 0, bool MIEDBCEDIEL = false) { }

	// RVA: 0x5BD4ABC Offset: 0x5BD4ABC VA: 0x5BD4ABC
	public void SetAnimationSpeed(float KJFCIJHFHHM) { }

	// RVA: 0x5BD4B3C Offset: 0x5BD4B3C VA: 0x5BD4B3C
	public void UpdateBuffBehaivor(OKPIHDBPENE EAGECFPGCCI, LLKBKJNHFAO JMACJIIIGPL) { }

	// RVA: 0x5BDBEA8 Offset: 0x5BDBEA8 VA: 0x5BDBEA8
	private void AAOBIOLGMOM(float LOBPKEFPEKI) { }

	// RVA: 0x5BDC5F8 Offset: 0x5BDC5F8 VA: 0x5BDC5F8
	public void CancelPreparation() { }

	// RVA: 0x5AFC650 Offset: 0x5AFC650 VA: 0x5AFC650
	private void CLDDDJKAGKP(bool GKOPAIEKNAE, float FKPCPILOGBK, float HOFEEPCDPPC) { }

	// RVA: 0x5AFC924 Offset: 0x5AFC924 VA: 0x5AFC924
	private void KCEBHDCGNKG(bool GKOPAIEKNAE) { }

	[CompilerGenerated]
	// RVA: 0x5BDC77C Offset: 0x5BDC77C VA: 0x5BDC77C
	public float get_BanActiveSkillStartTime() { }

	[CompilerGenerated]
	// RVA: 0x5BDC784 Offset: 0x5BDC784 VA: 0x5BDC784
	private void PLGIFHHGGDJ(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5BDC78C Offset: 0x5BDC78C VA: 0x5BDC78C
	public float get_BanActiveSkillEndTime() { }

	[CompilerGenerated]
	// RVA: 0x5BDC794 Offset: 0x5BDC794 VA: 0x5BDC794
	private void BGOCFFCFIJN(float JMBIHKHIHFF) { }

	// RVA: 0x5B46BF0 Offset: 0x5B46BF0 VA: 0x5B46BF0
	private void BCHIPMGDECK(bool EFOAPKBHKGO) { }

	// RVA: 0x5B46DB8 Offset: 0x5B46DB8 VA: 0x5B46DB8
	public void ShowBooyahGuyBuffEffect(bool EFOAPKBHKGO) { }

	// RVA: 0x5BDC79C Offset: 0x5BDC79C VA: 0x5BDC79C
	private void GKJPKJIKEAC(UMAData BHALEMFNGJN) { }

	// RVA: 0x5B46F10 Offset: 0x5B46F10 VA: 0x5B46F10
	private void CKLBDDELEJL(bool EFOAPKBHKGO, bool HAGBFNCOHOG = true, bool MDJMDNMNPML = true, bool IFKHBPBMFBC = false) { }

	// RVA: 0x5BDB7F8 Offset: 0x5BDB7F8 VA: 0x5BDB7F8
	private void ACBELLDFDHH(bool NEDEPMJBDKE, bool PKIOPGDIDOP) { }

	// RVA: 0x5ADB03C Offset: 0x5ADB03C VA: 0x5ADB03C
	public void SwitchEffect(UMAData.EffectType FANFECIMMHF) { }

	// RVA: 0x5BDB45C Offset: 0x5BDB45C VA: 0x5BDB45C
	public void ShowSpeedUpEffect(bool EFOAPKBHKGO) { }

	// RVA: 0x5B9AD4C Offset: 0x5B9AD4C VA: 0x5B9AD4C
	private bool OMOHBKOBCBO(bool CDLFIHCINNJ) { }

	// RVA: 0x5B471F4 Offset: 0x5B471F4 VA: 0x5B471F4
	public void ShowEnergyStoneBuffEffect(bool EFOAPKBHKGO, ResourceID MLJDBBLAPNN) { }

	// RVA: 0x5BDB95C Offset: 0x5BDB95C VA: 0x5BDB95C
	private void CADDFHLMIGP(bool LECGLOKJGPI, EKPHLHBPONG KFOEJHAPMJO) { }

	// RVA: 0x5B05778 Offset: 0x5B05778 VA: 0x5B05778
	public void PlayEmotionAnimation(uint PODJHGGBHOB, float JLOEJDIKKGO = 0, uint KFAGOLOFOHJ = 0, EDuoEmoteStage GEDCLAPIHDE = 0, bool GLNLGGELMJF = true, Action<bool> PKDILIFGKIM, bool ABJBPPFGJAA = false, bool COIGOGLPMAE = false, uint NALIMKKIMOL = 0) { }

	// RVA: 0x5B17564 Offset: 0x5B17564 VA: 0x5B17564
	public void SetEmoteSoundWhenEmotionEffIdxChange() { }

	// RVA: 0x5BBAEB4 Offset: 0x5BBAEB4 VA: 0x5BBAEB4
	public bool LeadEmote(uint DEKJCDHOMCE, bool FBBEMIAJANH = false, bool PECFJLLCFEF = false) { }

	// RVA: 0x5BDD528 Offset: 0x5BDD528 VA: 0x5BDD528
	public bool IsPlayingDanceGroupEmote() { }

	// RVA: 0x5BDD5E8 Offset: 0x5BDD5E8 VA: 0x5BDD5E8
	public void InterruptDanceGroupEmote() { }

	// RVA: 0x5BDD6C4 Offset: 0x5BDD6C4 VA: 0x5BDD6C4
	public Collider GetHeadColliderForHitReport(Collider ONDAHBAMEEP) { }

	// RVA: 0x5BDCE98 Offset: 0x5BDCE98 VA: 0x5BDCE98
	private void HFADCOJMLNI() { }

	// RVA: 0x5BDD814 Offset: 0x5BDD814 VA: 0x5BDD814
	private void CIGKJHFGOFP(Player MEKEKFPNCEF, EmoteData NICMOIBDBEO, bool GCAHCMEAIGB) { }

	// RVA: 0x5BDDEC4 Offset: 0x5BDDEC4 VA: 0x5BDDEC4
	private static void DBGBBLFPKNG(string NOCAOHHJJOO) { }

	// RVA: 0x5BBAA28 Offset: 0x5BBAA28 VA: 0x5BBAA28
	public void FollowEmote(HMGPJFPFGNN GIEHEJHPHIE, bool FBBEMIAJANH = false, bool GCAHCMEAIGB = false) { }

	// RVA: 0x5BDE098 Offset: 0x5BDE098 VA: 0x5BDE098
	public uint GetPlayLeadEmoteTickCnt() { }

	// RVA: 0x5B58468 Offset: 0x5B58468 VA: 0x5B58468
	private void FHIHDPNHHLG(LevelDoor DGPEBPCEDJE) { }

	// RVA: 0x5B6651C Offset: 0x5B6651C VA: 0x5B6651C
	private void MAJKHIDDEJL(LevelDoor DGPEBPCEDJE) { }

	// RVA: 0x5B632D4 Offset: 0x5B632D4 VA: 0x5B632D4
	private void BGHGNBKOOPB(LevelDoor DGPEBPCEDJE) { }

	// RVA: 0x5BDE0F0 Offset: 0x5BDE0F0 VA: 0x5BDE0F0
	public void SetExternalWeapon(NMOIKEFPIIJ IAIAJGABPAL) { }

	// RVA: 0x5B96DDC Offset: 0x5B96DDC VA: 0x5B96DDC
	public GBFFIIGJEEJ GetCombinedWeapon() { }

	// RVA: 0x5BDE1D4 Offset: 0x5BDE1D4 VA: 0x5BDE1D4
	public bool CanCombineWeapon() { }

	// RVA: 0x5BDE23C Offset: 0x5BDE23C VA: 0x5BDE23C
	public bool get_IsWearingTeamGatherPointGun() { }

	// RVA: 0x5BDE368 Offset: 0x5BDE368 VA: 0x5BDE368
	public bool get_IsWearingJammer() { }

	// RVA: 0x5BDE490 Offset: 0x5BDE490 VA: 0x5BDE490
	public bool get_IsWearingTeleportDoor() { }

	// RVA: 0x5BDE5BC Offset: 0x5BDE5BC VA: 0x5BDE5BC
	public CheckBoxCrossHairTrigger get_TeleportDoorPlayerOverlapChecker() { }

	// RVA: 0x5BDE8E0 Offset: 0x5BDE8E0 VA: 0x5BDE8E0
	public bool get_HasAgainstEntities() { }

	// RVA: 0x5BDED74 Offset: 0x5BDED74 VA: 0x5BDED74
	public bool HasAgainstEntitesWithSpawnObjectCrossHair(SpawnObjectCrossHairTrigger APLOHOJKLAG) { }

	// RVA: 0x5BDF1E8 Offset: 0x5BDF1E8 VA: 0x5BDF1E8
	public void SetTeleportDoorPlayerOverlapCheckerActive(bool LECGLOKJGPI) { }

	// RVA: 0x5BDF2F4 Offset: 0x5BDF2F4 VA: 0x5BDF2F4 Slot: 283
	public virtual bool RequestUsingTeleportDoor() { }

	// RVA: 0x5BDF440 Offset: 0x5BDF440 VA: 0x5BDF440 Slot: 284
	public virtual bool RequestUsingTeamGatherPointGun() { }

	// RVA: 0x5B3B920 Offset: 0x5B3B920 VA: 0x5B3B920
	protected void MBGIDGLIKPF(int HPNDPNOFMPL) { }

	// RVA: 0x5B34548 Offset: 0x5B34548 VA: 0x5B34548
	protected GameObject DHOHNHJOGKE() { }

	// RVA: 0x5BDF58C Offset: 0x5BDF58C VA: 0x5BDF58C
	protected void FCDLKJAKFJD(int MDAPKEGMOFA) { }

	// RVA: 0x5BDFBD8 Offset: 0x5BDFBD8 VA: 0x5BDFBD8
	protected void JMPAPJEGNAO(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5B04E04 Offset: 0x5B04E04 VA: 0x5B04E04
	protected void OMFANAPOOBF(DCAEAOBDIDF.BPGMHMODOGB NADLIJPIIEO, int HPNDPNOFMPL) { }

	// RVA: 0x5BDFFC0 Offset: 0x5BDFFC0 VA: 0x5BDFFC0
	protected void LAAFCPGHJPN(int HPNDPNOFMPL) { }

	// RVA: 0x5BE0334 Offset: 0x5BE0334 VA: 0x5BE0334 Slot: 285
	public virtual void PlayBigHeadHypeEffect() { }

	// RVA: 0x5BE039C Offset: 0x5BE039C VA: 0x5BE039C
	private void ELLKMPDOBDD() { }

	// RVA: 0x5BE0674 Offset: 0x5BE0674 VA: 0x5BE0674 Slot: 286
	public virtual void PlayBigHeadLevelUpEffect() { }

	// RVA: 0x5BE0A38 Offset: 0x5BE0A38 VA: 0x5BE0A38
	public void PlaySwimmingSurfSound(bool APNGKOCEPNG) { }

	// RVA: 0x5BE0CFC Offset: 0x5BE0CFC VA: 0x5BE0CFC
	public void PlaySurfEffect(ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x5BE0E74 Offset: 0x5BE0E74 VA: 0x5BE0E74
	public void DelayEquipBoard() { }

	// RVA: 0x5B2B0D4 Offset: 0x5B2B0D4 VA: 0x5B2B0D4
	public void StopEquipBoardCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x5BE0EF4 Offset: 0x5BE0EF4 VA: 0x5BE0EF4
	private IEnumerator AOGLOAFOBHF() { }

	// RVA: 0x5BE0FA8 Offset: 0x5BE0FA8 VA: 0x5BE0FA8
	public void StartCheckBooyahEmote() { }

	// RVA: 0x5BE1610 Offset: 0x5BE1610 VA: 0x5BE1610
	private void CNLJFPBCAGD() { }

	// RVA: 0x5B40944 Offset: 0x5B40944 VA: 0x5B40944
	public void StopCheckBooyahEmote(bool HEKLGNLLFKF = true) { }

	[IteratorStateMachine]
	// RVA: 0x5BE1690 Offset: 0x5BE1690 VA: 0x5BE1690
	private IEnumerator CGGONODBHHM() { }

	// RVA: 0x5BE1590 Offset: 0x5BE1590 VA: 0x5BE1590
	private void KBMEJKAGPGP() { }

	[IteratorStateMachine]
	// RVA: 0x5BE1AC4 Offset: 0x5BE1AC4 VA: 0x5BE1AC4
	private IEnumerator JPAEKJONKJM() { }

	// RVA: 0x5BE1B78 Offset: 0x5BE1B78 VA: 0x5BE1B78 Slot: 287
	protected virtual bool KPCODCFLDHN() { }

	// RVA: 0x5BE1BD0 Offset: 0x5BE1BD0 VA: 0x5BE1BD0
	public void SetObservered(bool GCDNEOOIDCF) { }

	// RVA: 0x5BE2948 Offset: 0x5BE2948 VA: 0x5BE2948
	public int get_CurRedEnvelopeUsedCnt() { }

	// RVA: 0x5BE29A8 Offset: 0x5BE29A8 VA: 0x5BE29A8
	public void UsedRedEnvelope() { }

	// RVA: 0x5B58C50 Offset: 0x5B58C50 VA: 0x5B58C50
	public void OnEnterDamageZone(LevelDamageZone AABAFKLPLCK) { }

	// RVA: 0x5B63A84 Offset: 0x5B63A84 VA: 0x5B63A84
	public void OnExitDamageZone(LevelDamageZone AABAFKLPLCK) { }

	// RVA: 0x5BE2A48 Offset: 0x5BE2A48 VA: 0x5BE2A48 Slot: 129
	public Player get_TrackingPlayer() { }

	[CompilerGenerated]
	// RVA: 0x5BE2AA0 Offset: 0x5BE2AA0 VA: 0x5BE2AA0
	public bool get_CanBuyRevive() { }

	[CompilerGenerated]
	// RVA: 0x5BE2AAC Offset: 0x5BE2AAC VA: 0x5BE2AAC
	private void CANNPOECMJN(bool JMBIHKHIHFF) { }

	// RVA: 0x5BE2AB8 Offset: 0x5BE2AB8 VA: 0x5BE2AB8
	public int get_PlayerPendingReviveEndTimeMs() { }

	// RVA: 0x5BE2B18 Offset: 0x5BE2B18 VA: 0x5BE2B18
	public void StartPendingRevive(DGIEMILPNKF EAGECFPGCCI) { }

	// RVA: 0x5BE30E4 Offset: 0x5BE30E4 VA: 0x5BE30E4
	public bool CheckVisibleByDis(Vector3 DCJJHDGOEJK) { }

	// RVA: 0x5BE32B4 Offset: 0x5BE32B4 VA: 0x5BE32B4
	public void StopPendingRevive(bool DMNFBGCPDOG, Vector3 DCJJHDGOEJK) { }

	// RVA: 0x5BE3C88 Offset: 0x5BE3C88 VA: 0x5BE3C88
	public void ReviveInitState(Vector3 NAMFLEDCGNB, Quaternion OKGMOEJNIAC, Quaternion ELMKOPOFNLB, float AHJCBFEKBBC, uint ADLDDOCKMAM) { }

	// RVA: 0x5BE4D10 Offset: 0x5BE4D10 VA: 0x5BE4D10
	private void LFLGHFHCDOB() { }

	// RVA: 0x5B45AD0 Offset: 0x5B45AD0 VA: 0x5B45AD0
	protected void DEFAKFOHPBG() { }

	// RVA: 0x5BE4D98 Offset: 0x5BE4D98 VA: 0x5BE4D98
	protected void DCOEEINMIOC() { }

	// RVA: 0x5BE4F54 Offset: 0x5BE4F54 VA: 0x5BE4F54 Slot: 288
	public virtual void ReviveInitMotionState(Vector3 NAMFLEDCGNB, Quaternion OKGMOEJNIAC, Quaternion ELMKOPOFNLB, uint ADLDDOCKMAM) { }

	// RVA: 0x5BE4C6C Offset: 0x5BE4C6C VA: 0x5BE4C6C
	public void ReviveClearDamageZone() { }

	// RVA: 0x5BE5704 Offset: 0x5BE5704 VA: 0x5BE5704
	protected void ONPJDGCLDJL() { }

	// RVA: 0x5BE59F0 Offset: 0x5BE59F0 VA: 0x5BE59F0 Slot: 289
	protected virtual bool PBIENEHFMMA(LevelCatapult JHCHOPOGODC) { }

	// RVA: 0x5BE5A50 Offset: 0x5BE5A50 VA: 0x5BE5A50
	public void OnGetInCatapult(LevelCatapult JHCHOPOGODC) { }

	// RVA: 0x5BE64A0 Offset: 0x5BE64A0 VA: 0x5BE64A0
	public void OnCatapultModelReady(LevelCatapult PEAPENBLFDM) { }

	// RVA: 0x5BE67E0 Offset: 0x5BE67E0 VA: 0x5BE67E0 Slot: 290
	protected virtual void BKJCIMJEHLL() { }

	// RVA: 0x5BE6834 Offset: 0x5BE6834 VA: 0x5BE6834 Slot: 291
	protected virtual void AAEKMBDNMCA() { }

	// RVA: 0x5B33FD4 Offset: 0x5B33FD4 VA: 0x5B33FD4
	public void RefreshCatapultStandingPresentation() { }

	// RVA: 0x5BE6888 Offset: 0x5BE6888 VA: 0x5BE6888
	public void UnparentFromCatapultModel() { }

	// RVA: 0x5BE6900 Offset: 0x5BE6900 VA: 0x5BE6900
	public void OnCatapultForceSyncRotation(Quaternion OKGMOEJNIAC) { }

	// RVA: 0x5B4486C Offset: 0x5B4486C VA: 0x5B4486C
	public void OnGetOutCatapult(LevelCatapult JHCHOPOGODC) { }

	// RVA: 0x5BE6B4C Offset: 0x5BE6B4C VA: 0x5BE6B4C
	public void OnCatapultDestroyedWhileMounted(LevelCatapult PEAPENBLFDM) { }

	// RVA: 0x5BE6E1C Offset: 0x5BE6E1C VA: 0x5BE6E1C
	public void OnGetInCannon(LevelCannon DMBKJEMFPNC) { }

	// RVA: 0x5BE781C Offset: 0x5BE781C VA: 0x5BE781C
	public void TryClearTriggerEntity(uint KBIIDBAKGBJ) { }

	// RVA: 0x5BE7A14 Offset: 0x5BE7A14 VA: 0x5BE7A14
	public bool IsWholeBodyFiring() { }

	// RVA: 0x5BE7AF4 Offset: 0x5BE7AF4 VA: 0x5BE7AF4
	public bool IsInExpansionAbilityMeleeCharging() { }

	// RVA: 0x5BE7D74 Offset: 0x5BE7D74 VA: 0x5BE7D74
	public bool IsInExpansionAbilityMeleeAttack() { }

	// RVA: 0x5BE8034 Offset: 0x5BE8034 VA: 0x5BE8034
	public bool IsInExpansionAbilityMeleeAttackSlash() { }

	// RVA: 0x5BE82AC Offset: 0x5BE82AC VA: 0x5BE82AC
	public bool IsWholeBodyAttackMoving() { }

	// RVA: 0x5BE838C Offset: 0x5BE838C VA: 0x5BE838C
	public float WholeBodyFiringMoveSpeed() { }

	// RVA: 0x5BE8470 Offset: 0x5BE8470 VA: 0x5BE8470
	public float GetCurrentFireProgressRate() { }

	// RVA: 0x5BE8590 Offset: 0x5BE8590 VA: 0x5BE8590
	public void OnGetOutCannon(LevelCannon DMBKJEMFPNC) { }

	// RVA: 0x5BE8CC0 Offset: 0x5BE8CC0 VA: 0x5BE8CC0
	public void OnStartSkyFalling(Vector3 GILEFAHIINO, uint HKDHMCDHIJG) { }

	// RVA: 0x5BE8FC0 Offset: 0x5BE8FC0 VA: 0x5BE8FC0
	public void OnStartPlatformJumping(Vector3 GILEFAHIINO, uint HKDHMCDHIJG) { }

	// RVA: 0x5BE92D8 Offset: 0x5BE92D8 VA: 0x5BE92D8
	public void OnCatapultLaunch(LevelCatapult HMBPPPDKMEO) { }

	// RVA: 0x5BE9874 Offset: 0x5BE9874 VA: 0x5BE9874
	private void ICGFNMPEGBB() { }

	// RVA: 0x5BE9E44 Offset: 0x5BE9E44 VA: 0x5BE9E44 Slot: 292
	protected virtual void CELNHJNHHFF() { }

	// RVA: 0x5BE9E98 Offset: 0x5BE9E98 VA: 0x5BE9E98
	public void OnStopCatapultFalling() { }

	// RVA: 0x5B03510 Offset: 0x5B03510 VA: 0x5B03510
	public bool IsCatapultFalling() { }

	// RVA: 0x5BEA164 Offset: 0x5BEA164 VA: 0x5BEA164
	public void ShowCatapultFallingTailTraceLine() { }

	// RVA: 0x5BEA358 Offset: 0x5BEA358 VA: 0x5BEA358
	public void RemoveCatapultFallingTailTraceLine() { }

	// RVA: 0x5BEA484 Offset: 0x5BEA484 VA: 0x5BEA484
	public void PlayChangeClothEffect() { }

	// RVA: 0x5BE9B24 Offset: 0x5BE9B24 VA: 0x5BE9B24
	private void OIBNPNKLOAC() { }

	// RVA: 0x5BEA82C Offset: 0x5BEA82C VA: 0x5BEA82C
	private void HOPPAONPDHK() { }

	// RVA: 0x5ADB320 Offset: 0x5ADB320 VA: 0x5ADB320
	public bool get_IsGod() { }

	// RVA: 0x5BEA9B4 Offset: 0x5BEA9B4 VA: 0x5BEA9B4
	private void MIENJDLIFBK(bool JMBIHKHIHFF) { }

	// RVA: 0x5B2C278 Offset: 0x5B2C278 VA: 0x5B2C278
	public void OnGodStateCome(bool OFKMIOJDMMB, float NJLFAEOFBPA, bool LGIDLKNAOAK = false) { }

	// RVA: 0x5B88E08 Offset: 0x5B88E08 VA: 0x5B88E08
	private void LCHOMNACEFC() { }

	// RVA: 0x5BDA7D8 Offset: 0x5BDA7D8 VA: 0x5BDA7D8
	private void BLPKAEHGHOL(bool DOJLGPKOJJD = true) { }

	[IDTag(1)]
	// RVA: 0x5BEAB44 Offset: 0x5BEAB44 VA: 0x5BEAB44
	public GameObject PlayEffect(ResourceID FDFPKMCDEIL, string BLCMAGICAGH) { }

	[IDTag(0)]
	// RVA: 0x5BEAC98 Offset: 0x5BEAC98 VA: 0x5BEAC98
	public GameObject PlayEffect(ResourceID FDFPKMCDEIL, Transform CGBFKGHCDGL) { }

	// RVA: 0x5B93BC4 Offset: 0x5B93BC4 VA: 0x5B93BC4
	public void PlayEffectAsync(ResourceID FDFPKMCDEIL, Transform CGBFKGHCDGL, float GMMIPLCDLJE = 3) { }

	// RVA: 0x5BEB060 Offset: 0x5BEB060 VA: 0x5BEB060
	public void PlayHitSPEffect(HMGPJFPFGNN CKALLGKFNAO) { }

	// RVA: 0x5BEB5C0 Offset: 0x5BEB5C0 VA: 0x5BEB5C0
	private ResourceID EDBENHGMDMM(out bool AACGKOLAMMI) { }

	// RVA: 0x5BEB804 Offset: 0x5BEB804 VA: 0x5BEB804
	public ResourceID GetSFXSPHitResID() { }

	// RVA: 0x5BEB9FC Offset: 0x5BEB9FC VA: 0x5BEB9FC
	public void PlayCSBuffScanEnemyEffect() { }

	// RVA: 0x5BEBBFC Offset: 0x5BEBBFC VA: 0x5BEBBFC
	public LevelKnockDownShield GenerateKnockDownShield() { }

	// RVA: 0x5BEBF34 Offset: 0x5BEBF34 VA: 0x5BEBF34
	public void PlayDamageBlockEffect(Vector3 PAONNEFLAPG) { }

	// RVA: 0x5BEC1D4 Offset: 0x5BEC1D4 VA: 0x5BEC1D4
	private void BEBHELMPFFD(uint EIECGJDANGA, bool BDLCIABCFAM, Object APLOHOJKLAG) { }

	// RVA: 0x5BEC564 Offset: 0x5BEC564 VA: 0x5BEC564 Slot: 293
	public virtual void UpdatePendingReviveState(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5BEC640 Offset: 0x5BEC640 VA: 0x5BEC640 Slot: 294
	public virtual bool UpdateWaitToDestroyPlayer(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B67E9C Offset: 0x5B67E9C VA: 0x5B67E9C
	protected void AMPCKDFFHII(DJPPHMNBDGN IKPONDBFMEN, uint KMCEKOCGLNJ) { }

	// RVA: 0x5B63E08 Offset: 0x5B63E08 VA: 0x5B63E08
	protected void PGMGLOHBONC(DJPPHMNBDGN IKPONDBFMEN, uint KMCEKOCGLNJ) { }

	// RVA: 0x5BEC7C0 Offset: 0x5BEC7C0 VA: 0x5BEC7C0
	protected void HOKGEOCOBHI(DJPPHMNBDGN IKPONDBFMEN, uint KMCEKOCGLNJ, bool IBMGBFJHMAH) { }

	// RVA: 0x5BECA44 Offset: 0x5BECA44 VA: 0x5BECA44
	private void DEGPDIGJOAH(LevelChair PFFLJCJHJAE) { }

	// RVA: 0x5BECC4C Offset: 0x5BECC4C VA: 0x5BECC4C
	public void OnGetOnChair(LevelChair PFFLJCJHJAE) { }

	// RVA: 0x5BECE94 Offset: 0x5BECE94 VA: 0x5BECE94 Slot: 295
	public virtual void OnGetOffChair(LevelChair PFFLJCJHJAE) { }

	// RVA: 0x5B680E0 Offset: 0x5B680E0 VA: 0x5B680E0
	protected void DDPPHHHPGOF(DJPPHMNBDGN IKPONDBFMEN, uint KMCEKOCGLNJ) { }

	// RVA: 0x5B64050 Offset: 0x5B64050 VA: 0x5B64050
	protected void DNBOCNEMEAI(DJPPHMNBDGN IKPONDBFMEN, uint KMCEKOCGLNJ) { }

	// RVA: 0x5BED0C4 Offset: 0x5BED0C4 VA: 0x5BED0C4
	public void OnGetOnSeesaw(LevelSeesaw KOAEOLPHCKO, int KPEGLIGKHDC) { }

	// RVA: 0x5BED5B0 Offset: 0x5BED5B0 VA: 0x5BED5B0 Slot: 296
	public virtual void OnGetOffSeesaw(LevelSeesaw KOAEOLPHCKO) { }

	// RVA: 0x5BED440 Offset: 0x5BED440 VA: 0x5BED440
	private void OBPOEPOJKJE() { }

	// RVA: 0x5BED744 Offset: 0x5BED744 VA: 0x5BED744
	protected void JDFBPOOFICC(Player.OKGEDBJPAKE PACALFLMOPP) { }

	// RVA: 0x5BED7B8 Offset: 0x5BED7B8 VA: 0x5BED7B8
	protected bool OHMKKFPMAFM(Player.OKGEDBJPAKE PACALFLMOPP) { }

	// RVA: 0x5BED830 Offset: 0x5BED830 VA: 0x5BED830
	protected float LNHJPOOGDHJ(Player.OKGEDBJPAKE PACALFLMOPP) { }

	// RVA: 0x5BED8A4 Offset: 0x5BED8A4 VA: 0x5BED8A4
	protected float PEFBIAIIDMO(Player.OKGEDBJPAKE PACALFLMOPP) { }

	// RVA: 0x5B3BB38 Offset: 0x5B3BB38 VA: 0x5B3BB38
	protected void IJIHBPEGLDL() { }

	// RVA: 0x5BED91C Offset: 0x5BED91C VA: 0x5BED91C
	protected void BBBNGDFACHC() { }

	// RVA: 0x5BED9CC Offset: 0x5BED9CC VA: 0x5BED9CC
	public bool IsInNoHeadShotState() { }

	// RVA: 0x5B3BC48 Offset: 0x5B3BC48 VA: 0x5B3BC48
	private void JIHCJFKOFLB() { }

	// RVA: 0x5BEDA80 Offset: 0x5BEDA80 VA: 0x5BEDA80
	public void RefreshCrouchScatterState() { }

	// RVA: 0x5BEDB70 Offset: 0x5BEDB70 VA: 0x5BEDB70
	private bool NMKINDJKFAE() { }

	// RVA: 0x5BEDBD0 Offset: 0x5BEDBD0 VA: 0x5BEDBD0
	private bool MDEOBMDJJLA() { }

	// RVA: 0x5BEDE2C Offset: 0x5BEDE2C VA: 0x5BEDE2C
	private void CKJEGDIEIEA(ref Vector3 LNOIBEKPEJI, float JGPEBEGNBGC, float JFNNEFJACOK, bool LJGLFOJDCHA) { }

	// RVA: 0x5BEDF04 Offset: 0x5BEDF04 VA: 0x5BEDF04
	public void OnCronchToStandOrJump() { }

	// RVA: 0x5BEDFC0 Offset: 0x5BEDFC0 VA: 0x5BEDFC0
	public void OnLyingToCrouch() { }

	// RVA: 0x5BEE0D0 Offset: 0x5BEE0D0 VA: 0x5BEE0D0
	private bool OBOBINCOHAC() { }

	// RVA: 0x5B3BD48 Offset: 0x5B3BD48 VA: 0x5B3BD48
	private void EOEMPHGHLIN() { }

	// RVA: 0x5BEE15C Offset: 0x5BEE15C VA: 0x5BEE15C
	public void RefreshLyingScatterState() { }

	// RVA: 0x5BEE24C Offset: 0x5BEE24C VA: 0x5BEE24C
	private bool OBNEDDAFCMA() { }

	// RVA: 0x5BEE2AC Offset: 0x5BEE2AC VA: 0x5BEE2AC
	private void HHKLKPCPKKP(ref Vector3 LNOIBEKPEJI, float JGPEBEGNBGC, float JFNNEFJACOK, bool LJGLFOJDCHA) { }

	// RVA: 0x5BEE384 Offset: 0x5BEE384 VA: 0x5BEE384
	public bool GetMeshBounds(ref Bounds HPMGOJHDEFN) { }

	// RVA: 0x5BEE478 Offset: 0x5BEE478 VA: 0x5BEE478
	private void OOHJGHKMCOC() { }

	// RVA: 0x5BEE4D4 Offset: 0x5BEE4D4 VA: 0x5BEE4D4
	private void DBJMOLMEPMH() { }

	// RVA: 0x5BEE530 Offset: 0x5BEE530 VA: 0x5BEE530
	public void Set1PEffect() { }

	// RVA: 0x5BEE610 Offset: 0x5BEE610 VA: 0x5BEE610
	public void Set3PEffect() { }

	// RVA: 0x5BEE6F0 Offset: 0x5BEE6F0 VA: 0x5BEE6F0
	public void BombModeRemoveBomb() { }

	// RVA: 0x5B58EDC Offset: 0x5B58EDC VA: 0x5B58EDC
	private void OBJAGHGBEPP(LevelEmote GDPNMLBNPNK) { }

	// RVA: 0x5B6446C Offset: 0x5B6446C VA: 0x5B6446C
	private void HENDNKCOCID(LevelEmote GDPNMLBNPNK) { }

	// RVA: 0x5B9D324 Offset: 0x5B9D324 VA: 0x5B9D324
	private void JHBFKMKJECH() { }

	// RVA: 0x5B697D4 Offset: 0x5B697D4 VA: 0x5B697D4
	private void MJEKJFCPPIH(BaseLevelObject GJGEEFNGDPH) { }

	// RVA: 0x5B653B8 Offset: 0x5B653B8 VA: 0x5B653B8
	private void NPEJNBPPGEB() { }

	// RVA: 0x5BEEA90 Offset: 0x5BEEA90 VA: 0x5BEEA90 Slot: 297
	public virtual void ForceUpdateAnimatorUMAChangeCallBack(UMAData BHALEMFNGJN) { }

	// RVA: 0x5BEEC74 Offset: 0x5BEEC74 VA: 0x5BEEC74
	public void ForceUpdateAnimator() { }

	// RVA: 0x5BEED48 Offset: 0x5BEED48 VA: 0x5BEED48 Slot: 298
	public virtual void CatchAnimComponentPlayAnimID(AnimationID JPICNBIKLEM) { }

	// RVA: 0x5BEEE5C Offset: 0x5BEEE5C VA: 0x5BEEE5C Slot: 299
	public virtual bool IsIgonreWeaponFireControl() { }

	// RVA: 0x5BEEEB8 Offset: 0x5BEEEB8 VA: 0x5BEEEB8 Slot: 300
	public virtual Dictionary<int, int> GetGameControlMappingToSkillIndexMap() { }

	// RVA: 0x5BEEF18 Offset: 0x5BEEF18 VA: 0x5BEEF18 Slot: 301
	public virtual Dictionary<KeyCode, int> GetKeyCodeToSkillIndexMap() { }

	// RVA: 0x5BEEF78 Offset: 0x5BEEF78 VA: 0x5BEEF78 Slot: 302
	public virtual Dictionary<int, int> GetUGCActionMappingToSkillIndexMap() { }

	// RVA: 0x5BEEFD8 Offset: 0x5BEEFD8 VA: 0x5BEEFD8 Slot: 303
	public virtual bool IsOverrdieFastRunControl() { }

	// RVA: 0x5BEF034 Offset: 0x5BEF034 VA: 0x5BEF034
	public void StopUseCurInventoryOnHand() { }

	// RVA: 0x5B9E10C Offset: 0x5B9E10C VA: 0x5B9E10C
	public void SetAllPlayerThermalView(bool NKJBGGDEANL) { }

	// RVA: 0x5BEF194 Offset: 0x5BEF194 VA: 0x5BEF194
	private void MGEBFFOPOHG(Dictionary<HMGPJFPFGNN, Player> ENMPKNBCMAA, bool NKJBGGDEANL) { }

	// RVA: 0x5BEF760 Offset: 0x5BEF760 VA: 0x5BEF760
	public void SetThermalView() { }

	// RVA: 0x5B65358 Offset: 0x5B65358 VA: 0x5B65358
	public bool JudgeInAttack() { }

	// RVA: 0x5BEFC04 Offset: 0x5BEFC04 VA: 0x5BEFC04
	public bool JudgeInDefence() { }

	// RVA: 0x5BEFC6C Offset: 0x5BEFC6C VA: 0x5BEFC6C
	public void StartCrouching() { }

	// RVA: 0x5BF003C Offset: 0x5BF003C VA: 0x5BF003C
	public void StopCrouching() { }

	// RVA: 0x5B45E7C Offset: 0x5B45E7C VA: 0x5B45E7C
	private void GFJFMKNLKPA() { }

	// RVA: 0x5B31A20 Offset: 0x5B31A20 VA: 0x5B31A20
	private void BDNDOLBOKBE() { }

	// RVA: 0x5B22058 Offset: 0x5B22058 VA: 0x5B22058
	public void ClearHumanTireIAmIn(bool ANHMNNBNFCI, LevelTriggerHumanTire CHDOEFEGMMB) { }

	// RVA: 0x5BF01AC Offset: 0x5BF01AC VA: 0x5BF01AC Slot: 304
	public virtual bool IsIgnorePlayerAudioComponent() { }

	// RVA: 0x5BF0200 Offset: 0x5BF0200 VA: 0x5BF0200 Slot: 305
	public virtual bool IsIgnoreHighFalling() { }

	// RVA: 0x5BF025C Offset: 0x5BF025C VA: 0x5BF025C Slot: 306
	public virtual bool IsNeedAimAssists() { }

	// RVA: 0x5BF038C Offset: 0x5BF038C VA: 0x5BF038C
	private bool DLJEPNOCILD() { }

	// RVA: 0x5BF081C Offset: 0x5BF081C VA: 0x5BF081C Slot: 307
	public virtual BaseProfileInfo get_Profile() { }

	// RVA: 0x5BF0874 Offset: 0x5BF0874 VA: 0x5BF0874
	public void SyncTeleportDoorUseInfo(GKJKAHDGDJI EAGECFPGCCI) { }

	// RVA: 0x5BF0970 Offset: 0x5BF0970 VA: 0x5BF0970
	public void SyncDriftBottleUseState(bool MBFNDBHKHGC) { }

	// RVA: 0x5BF0C74 Offset: 0x5BF0C74 VA: 0x5BF0C74
	public void RecycleCurrentProp() { }

	// RVA: 0x5BF0CE8 Offset: 0x5BF0CE8 VA: 0x5BF0CE8
	public void ResetSimulationHP() { }

	// RVA: 0x5BF0DB0 Offset: 0x5BF0DB0 VA: 0x5BF0DB0
	public void SetForceMoveVelocity(Vector3 LMMICKKKMFH, uint CEJDCIDIEEM) { }

	// RVA: 0x5B7ECAC Offset: 0x5B7ECAC VA: 0x5B7ECAC
	public Vector3 GetForceMoveVelocity() { }

	// RVA: 0x5BF1004 Offset: 0x5BF1004 VA: 0x5BF1004
	public List<GJGHHDOCGBM> GetDynamicSkills() { }

	// RVA: 0x5B1F4C4 Offset: 0x5B1F4C4 VA: 0x5B1F4C4
	public bool IsActiveSkillTakingEffect(string BAFHGAEFHPM) { }

	// RVA: 0x5AFF148 Offset: 0x5AFF148 VA: 0x5AFF148
	public GJGHHDOCGBM GetSkillByType(string EEMKBMKGCBG) { }

	// RVA: 0x5BF128C Offset: 0x5BF128C VA: 0x5BF128C
	public GJGHHDOCGBM GetSkillById(uint GJOGDMHDPPD) { }

	// RVA: 0x5BF14DC Offset: 0x5BF14DC VA: 0x5BF14DC
	private Dictionary<GameObject, Transform> GCHOALBMFBF() { }

	// RVA: 0x5BF15BC Offset: 0x5BF15BC VA: 0x5BF15BC
	public void .ctor() { }

	// RVA: 0x5BF3D08 Offset: 0x5BF3D08 VA: 0x5BF3D08
	public void SyncVehicleHornAccordingToDistance(bool KKJBAFFKOCF, Transform ABJEPPNPNDP, Transform JPLPCKEMLMA, ref GameObject FKPCCLAGMEO, ResourceID HCKFFONPIKD) { }

	// RVA: 0x5B510FC Offset: 0x5B510FC VA: 0x5B510FC
	public void ClearHornPool() { }

	// RVA: 0x5BF47C0 Offset: 0x5BF47C0 VA: 0x5BF47C0 Slot: 308
	public virtual void ChangeFog(bool JMBIHKHIHFF) { }

	// RVA: 0x5BF481C Offset: 0x5BF481C VA: 0x5BF481C
	public void CheckAndTryGetoffAirTransporter() { }

	// RVA: 0x5BF48F8 Offset: 0x5BF48F8 VA: 0x5BF48F8
	public void PlayUseRescureZoneEffect(HIMFDLBLGNE ABACOFLJCGO) { }

	// RVA: 0x5B46758 Offset: 0x5B46758 VA: 0x5B46758
	public void ClearUseRescureZoneEffect() { }

	// RVA: 0x5BF4D6C Offset: 0x5BF4D6C VA: 0x5BF4D6C
	public void PlayUseRescureZoneSound(HIMFDLBLGNE ABACOFLJCGO) { }

	// RVA: 0x5B467C4 Offset: 0x5B467C4 VA: 0x5B467C4
	public void StopUseRescureZoneLoopSound() { }

	// RVA: 0x5BF51FC Offset: 0x5BF51FC VA: 0x5BF51FC
	public void PlayGetLevelIIVGPCursedEnergyEffect(Vector3 CELMEPEBGFM) { }

	// RVA: 0x5BF53D0 Offset: 0x5BF53D0 VA: 0x5BF53D0
	private void ACGBBMJMCPI(uint CPCIOAEIGEH, ResourceID IJNPKCNDFGJ, GameObject APDNDLCPIGF) { }

	// RVA: 0x5BF5534 Offset: 0x5BF5534 VA: 0x5BF5534
	public void PlayIIVFastFallingEffect() { }

	// RVA: 0x5BF5914 Offset: 0x5BF5914 VA: 0x5BF5914
	private bool KIGBCHLCONA() { }

	// RVA: 0x5BF5C5C Offset: 0x5BF5C5C VA: 0x5BF5C5C
	public void RefreshFastFallingBodyEffect(bool MNIGEDDCAIO) { }

	// RVA: 0x5BF6248 Offset: 0x5BF6248 VA: 0x5BF6248
	private void IFOKMPAINAE(uint KBIIDBAKGBJ, ResourceID BPKHAGEHPGH, GameObject NKIMHOHELFB) { }

	// RVA: 0x5BF6428 Offset: 0x5BF6428 VA: 0x5BF6428
	private void OEMDAOHAJHL(GameObject NKIMHOHELFB) { }

	// RVA: 0x5BF5F28 Offset: 0x5BF5F28 VA: 0x5BF5F28
	private void KCHOMECLAEF() { }

	// RVA: 0x5B4AFE4 Offset: 0x5B4AFE4 VA: 0x5B4AFE4
	private void GAFCFJOHALG() { }

	// RVA: 0x5BF6748 Offset: 0x5BF6748 VA: 0x5BF6748
	private void MFKDBCEBIGE(uint CPCIOAEIGEH, ResourceID IJNPKCNDFGJ, GameObject APDNDLCPIGF) { }

	// RVA: 0x5B2A130 Offset: 0x5B2A130 VA: 0x5B2A130
	public void StopIIVFastFallingEffect() { }

	// RVA: 0x5BF68E8 Offset: 0x5BF68E8 VA: 0x5BF68E8
	public void PlayIIVFastLandingEffect() { }

	// RVA: 0x5BF6C70 Offset: 0x5BF6C70 VA: 0x5BF6C70
	public int CalKnockDownRemainingTime() { }

	// RVA: 0x5BF6DAC Offset: 0x5BF6DAC VA: 0x5BF6DAC Slot: 66
	public override bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5BF7164 Offset: 0x5BF7164 VA: 0x5BF7164 Slot: 309
	public virtual void OnPlayerTriggerCheckPoint() { }

	[CompilerGenerated]
	// RVA: 0x5BF71B8 Offset: 0x5BF71B8 VA: 0x5BF71B8
	public bool get_IsOutlineInited() { }

	[CompilerGenerated]
	// RVA: 0x5BF71C4 Offset: 0x5BF71C4 VA: 0x5BF71C4
	private void BJAFLBJBFKB(bool JMBIHKHIHFF) { }

	// RVA: 0x5BF71D0 Offset: 0x5BF71D0 VA: 0x5BF71D0
	public void SetOutlineVisible(uint GCDNEOOIDCF, bool JBIJFIGOFMH) { }

	// RVA: 0x5BF742C Offset: 0x5BF742C VA: 0x5BF742C
	public void InitOutline(AvatarTrace CNDEFIPMFIA) { }

	// RVA: 0x5B45984 Offset: 0x5B45984 VA: 0x5B45984
	private void DJLKKLEOJLF(bool JILKEGILLDH) { }

	// RVA: 0x5BF74D4 Offset: 0x5BF74D4 VA: 0x5BF74D4
	private void NPKINNPOOGC(bool ANHPOHKAPLK) { }

	// RVA: 0x5BF7628 Offset: 0x5BF7628 VA: 0x5BF7628
	public void SetShader(string ALCJIEMHAAA, PLHPGKLDALK OEJDDIEFHAK, Shader EDNBNNDGFOK) { }

	// RVA: 0x5B2D3E4 Offset: 0x5B2D3E4 VA: 0x5B2D3E4
	public void RevertToDefaultShader() { }

	// RVA: 0x5BEAADC Offset: 0x5BEAADC VA: 0x5BEAADC
	public bool IsShaderApplying(string ALCJIEMHAAA) { }

	// RVA: 0x5BF9038 Offset: 0x5BF9038 VA: 0x5BF9038
	public void SetRenderQ(int EDENGPACDIB, bool IAMENMONCDO = false, bool PHKJMJNFNKA = false) { }

	// RVA: 0x5B2D240 Offset: 0x5B2D240 VA: 0x5B2D240
	public void RevertToDefaultRenderQ() { }

	// RVA: 0x5B95F50 Offset: 0x5B95F50 VA: 0x5B95F50
	public bool IsFullHP() { }

	// RVA: 0x5BF9820 Offset: 0x5BF9820 VA: 0x5BF9820
	public bool IsFullEP() { }

	// RVA: 0x5BF9AB0 Offset: 0x5BF9AB0 VA: 0x5BF9AB0
	public float GetCurEPRatio() { }

	// RVA: 0x5BC7ADC Offset: 0x5BC7ADC VA: 0x5BC7ADC
	public void set_GetOffStropCD(float JMBIHKHIHFF) { }

	// RVA: 0x5BC7B50 Offset: 0x5BC7B50 VA: 0x5BC7B50
	public float get_GetOffStropCD() { }

	// RVA: 0x5BC93C8 Offset: 0x5BC93C8 VA: 0x5BC93C8
	public void set_GetOnStropCD(float JMBIHKHIHFF) { }

	// RVA: 0x5BC9434 Offset: 0x5BC9434 VA: 0x5BC9434
	public float get_GetOnStropCD() { }

	// RVA: 0x5B598E0 Offset: 0x5B598E0 VA: 0x5B598E0
	protected void NCBBKENGBLO(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B647C4 Offset: 0x5B647C4 VA: 0x5B647C4
	protected void IBJJAIOMNLC(Collider IOKLCGOOKLO) { }

	// RVA: 0x5BC6174 Offset: 0x5BC6174 VA: 0x5BC6174
	public void ReTriggerLowGravityArea() { }

	// RVA: 0x5BF9B48 Offset: 0x5BF9B48 VA: 0x5BF9B48
	public bool get_m_IsInLowGravityArea() { }

	// RVA: 0x5BF9BD0 Offset: 0x5BF9BD0 VA: 0x5BF9BD0
	public List<uint> GetLowGravityAreasIAmIn() { }

	// RVA: 0x5BF9C28 Offset: 0x5BF9C28 VA: 0x5BF9C28
	public float get_RisingGravity() { }

	// RVA: 0x5BF9DC4 Offset: 0x5BF9DC4 VA: 0x5BF9DC4
	public float get_FallingGravity() { }

	// RVA: 0x5BF9F60 Offset: 0x5BF9F60 VA: 0x5BF9F60
	public float get_MaxJumpHeight() { }

	// RVA: 0x5BFA244 Offset: 0x5BFA244 VA: 0x5BFA244
	public void PlayVFXJumpInLowGravityArea() { }

	// RVA: 0x5BFA350 Offset: 0x5BFA350 VA: 0x5BFA350
	public void StopVFXInLowGravityArea() { }

	// RVA: 0x5BFA420 Offset: 0x5BFA420 VA: 0x5BFA420
	private void EBENHLOOGHF(ResourceID BPKHAGEHPGH, Transform DMNLKHIKMBH, ref GameObject OJKJFJCGJPP) { }

	// RVA: 0x5BFA5BC Offset: 0x5BFA5BC VA: 0x5BFA5BC
	private void JCPHMOLAPHI(ResourceID BPKHAGEHPGH, ref GameObject OJKJFJCGJPP) { }

	// RVA: 0x5BFA6E8 Offset: 0x5BFA6E8 VA: 0x5BFA6E8
	public bool StopRunSpeedUpSkill() { }

	// RVA: 0x5BFA808 Offset: 0x5BFA808 VA: 0x5BFA808
	public bool StopCityHeroBoySkill() { }

	// RVA: 0x5BFA928 Offset: 0x5BFA928 VA: 0x5BFA928
	public bool WithinRunLockFireFinishContinueShootInterval() { }

	// RVA: 0x5BFA9A8 Offset: 0x5BFA9A8 VA: 0x5BFA9A8
	public bool WithinInvincibleContinusShootInterval() { }

	// RVA: 0x5BFAA28 Offset: 0x5BFAA28 VA: 0x5BFAA28
	public void EnterWalking(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5BFAB10 Offset: 0x5BFAB10 VA: 0x5BFAB10
	public bool WithinEnterWalkingContinueShootInterval() { }

	// RVA: 0x5BFAB90 Offset: 0x5BFAB90 VA: 0x5BFAB90
	public void SavePreparePhaseEndPos() { }

	// RVA: 0x5BDBA54 Offset: 0x5BDBA54 VA: 0x5BDBA54
	private void ANDBIHDACNL(bool LECGLOKJGPI, EKPHLHBPONG KFOEJHAPMJO) { }

	// RVA: 0x5B492D8 Offset: 0x5B492D8 VA: 0x5B492D8
	private void BPHLOOJBLGC(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5BFAC40 Offset: 0x5BFAC40 VA: 0x5BFAC40
	public void InfectionOnPlayerBeAttacked() { }

	// RVA: 0x5BFAD70 Offset: 0x5BFAD70 VA: 0x5BFAD70
	public void PlayChangeToZombieVfx() { }

	// RVA: 0x5BFB030 Offset: 0x5BFB030 VA: 0x5BFB030
	public void SetInfectionDefaultVfx() { }

	// RVA: 0x5BFB39C Offset: 0x5BFB39C VA: 0x5BFB39C
	public void RefreshHippoCrisisReviveVFX() { }

	// RVA: 0x5BFB514 Offset: 0x5BFB514 VA: 0x5BFB514
	public void OnFinishedHippoCrisisGame() { }

	// RVA: 0x5BFB6C0 Offset: 0x5BFB6C0 VA: 0x5BFB6C0 Slot: 310
	public virtual bool IsCameraUseTargetBackOffset() { }

	// RVA: 0x5BFB718 Offset: 0x5BFB718 VA: 0x5BFB718 Slot: 311
	public virtual void OnEnterFlightChangeCamera() { }

	// RVA: 0x5BFB81C Offset: 0x5BFB81C VA: 0x5BFB81C Slot: 312
	public virtual void OnExitFlightChangeCamera() { }

	// RVA: 0x5BFB8E4 Offset: 0x5BFB8E4 VA: 0x5BFB8E4 Slot: 313
	public virtual bool IsNeedOfflineInitInventory() { }

	// RVA: 0x5BFB93C Offset: 0x5BFB93C VA: 0x5BFB93C Slot: 314
	public virtual bool IsInitNeedEquipSound() { }

	// RVA: 0x5BFB994 Offset: 0x5BFB994 VA: 0x5BFB994
	public void TapTheBeat() { }

	// RVA: 0x5BFBA98 Offset: 0x5BFBA98 VA: 0x5BFBA98
	public void RequestPlayPartyDance(uint DHOAGPPIFPJ, float OFCFNLLOCCI = 0, bool IBMLAAEJGPH = false) { }

	// RVA: 0x5BFBC64 Offset: 0x5BFBC64 VA: 0x5BFBC64
	private bool PHNIIIBOGBB() { }

	// RVA: 0x5BFBCC0 Offset: 0x5BFBCC0 VA: 0x5BFBCC0
	public void StartPartyGameSoloDanceBattling() { }

	// RVA: 0x5BFBD44 Offset: 0x5BFBD44 VA: 0x5BFBD44
	public void EndPartyGameSoloDanceBattling() { }

	// RVA: 0x5B71A68 Offset: 0x5B71A68 VA: 0x5B71A68
	public bool IsPlayingDuoEmote() { }

	// RVA: 0x5B717F8 Offset: 0x5B717F8 VA: 0x5B717F8
	public bool IsPlayingMoveEmote() { }

	// RVA: 0x5BFBDC4 Offset: 0x5BFBDC4 VA: 0x5BFBDC4
	public bool IsPlayingLeadEmote() { }

	// RVA: 0x5BFBE78 Offset: 0x5BFBE78 VA: 0x5BFBE78
	public void StartJumpPadFalling() { }

	// RVA: 0x5BFC00C Offset: 0x5BFC00C VA: 0x5BFC00C
	public void StopJumpPadFalling() { }

	// RVA: 0x5BFC200 Offset: 0x5BFC200 VA: 0x5BFC200
	public void OnStartFountainFallingDown() { }

	// RVA: 0x5BFC374 Offset: 0x5BFC374 VA: 0x5BFC374
	public void OnUseLevelInstrument() { }

	// RVA: 0x5BFC4A0 Offset: 0x5BFC4A0 VA: 0x5BFC4A0
	public void OnUseLevelWishingTree() { }

	// RVA: 0x5BFC5C4 Offset: 0x5BFC5C4 VA: 0x5BFC5C4
	public void UpdatePlayerSpotLight() { }

	// RVA: 0x5BFC65C Offset: 0x5BFC65C VA: 0x5BFC65C Slot: 76
	public override bool get_CanBeLockedByAimAssist() { }

	// RVA: 0x5BFCB30 Offset: 0x5BFCB30 VA: 0x5BFCB30
	public bool get_PickupItemDisabled() { }

	// RVA: 0x5BFCDCC Offset: 0x5BFCDCC VA: 0x5BFCDCC
	public bool get_DropItemDisabled() { }

	// RVA: 0x5BFCF24 Offset: 0x5BFCF24 VA: 0x5BFCF24
	public void ReStartUserController() { }

	// RVA: 0x5BFD0BC Offset: 0x5BFD0BC VA: 0x5BFD0BC Slot: 315
	public virtual void OnResetServerTime() { }

	// RVA: 0x5BFD198 Offset: 0x5BFD198 VA: 0x5BFD198 Slot: 77
	public override bool get_IsMovableEntity() { }

	// RVA: 0x5BFD1F8 Offset: 0x5BFD1F8 VA: 0x5BFD1F8
	public void SyncPlayerAvatar(AvatarManager.GPLKFKCPKLO BJLEBIHMEJD, bool FGODNMGHLAO) { }

	// RVA: 0x5B9E974 Offset: 0x5B9E974 VA: 0x5B9E974
	public bool EnableFallingSwapWeapon() { }

	// RVA: 0x5BDA45C Offset: 0x5BDA45C VA: 0x5BDA45C
	private void MEBNKBHLJMI(OKPIHDBPENE EAGECFPGCCI, bool JFAPAKFPEPP, EKPHLHBPONG LAPHCMIMNED) { }

	// RVA: 0x5BFD3C4 Offset: 0x5BFD3C4 VA: 0x5BFD3C4
	private void DPGAAOAMOJK(OKPIHDBPENE EAGECFPGCCI, bool JFAPAKFPEPP, CELBGDPMCDF AMCIIGMGKJB) { }

	// RVA: 0x5BFD508 Offset: 0x5BFD508 VA: 0x5BFD508
	private void BBAEJFGFNIN(OKPIHDBPENE EAGECFPGCCI, bool JFAPAKFPEPP, CELBGDPMCDF AMCIIGMGKJB) { }

	// RVA: 0x5BFD5B0 Offset: 0x5BFD5B0 VA: 0x5BFD5B0
	public bool HasActionCollection() { }

	// RVA: 0x5BFD690 Offset: 0x5BFD690 VA: 0x5BFD690
	public int get_CurrentUGCAnimationClipType() { }

	// RVA: 0x5B2BCF8 Offset: 0x5B2BCF8 VA: 0x5B2BCF8
	public void ClearUGCAniClipOverride() { }

	// RVA: 0x5BFD6F0 Offset: 0x5BFD6F0 VA: 0x5BFD6F0
	public Dictionary<string, AnimationClip> GetUGCAniClipOverride(bool HCNMBEKMJNK = false, int NFGODEOKJDM = -1) { }

	// RVA: 0x5BFD8D0 Offset: 0x5BFD8D0 VA: 0x5BFD8D0
	private void GHOIJKMKFOL() { }

	// RVA: 0x5BFDB4C Offset: 0x5BFDB4C VA: 0x5BFDB4C
	private void FGOIJJGLFDL(uint MGLNGCPFCNP, ref HashSet<ResourceID> MBMCCFJCFKI) { }

	// RVA: 0x5BFDE8C Offset: 0x5BFDE8C VA: 0x5BFDE8C
	private void KEAKBKJKJNN(string NBHIGLOADEJ, ref HashSet<ResourceID> MBMCCFJCFKI) { }

	[IDTag(1)]
	// RVA: 0x5BFE138 Offset: 0x5BFE138 VA: 0x5BFE138
	private ResourceID KNIFPKLFLJD(uint MGLNGCPFCNP) { }

	[IDTag(0)]
	// RVA: 0x5BFE3D0 Offset: 0x5BFE3D0 VA: 0x5BFE3D0
	private ResourceID KNIFPKLFLJD(CollectionActionData BHALEMFNGJN) { }

	// RVA: 0x5BFE2CC Offset: 0x5BFE2CC VA: 0x5BFE2CC
	private static bool JEFLOEJFGAH(uint MGLNGCPFCNP) { }

	// RVA: 0x5BFE9FC Offset: 0x5BFE9FC VA: 0x5BFE9FC
	private bool OEHKPHEPLAM() { }

	// RVA: 0x5BB7848 Offset: 0x5BB7848 VA: 0x5BB7848
	private bool BAJONNPELDP() { }

	// RVA: 0x5BFE078 Offset: 0x5BFE078 VA: 0x5BFE078
	private string KMHNOFBEPGD(CollectionActionData BHALEMFNGJN) { }

	// RVA: 0x5BFEBD4 Offset: 0x5BFEBD4 VA: 0x5BFEBD4
	public Dictionary<string, AnimationClip> GetActionCollection() { }

	// RVA: 0x5BFEE4C Offset: 0x5BFEE4C VA: 0x5BFEE4C
	private bool OAGJLIHGFDB(uint MGLNGCPFCNP, Dictionary<string, AnimationClip> DPOFPCPIHHM) { }

	// RVA: 0x5BFE62C Offset: 0x5BFE62C VA: 0x5BFE62C
	public static string GetAcitonCollectionResNameSuffix(LLKBKJNHFAO GFAPOPBAAMJ, byte HLCDGPCGCMB) { }

	// RVA: 0x5BFF2BC Offset: 0x5BFF2BC VA: 0x5BFF2BC
	public void PlayRescueActionSoundInternel(string BPKHAGEHPGH) { }

	// RVA: 0x5BB7B68 Offset: 0x5BB7B68 VA: 0x5BB7B68
	public void StopRescueActionSound() { }

	// RVA: 0x5BFF474 Offset: 0x5BFF474 VA: 0x5BFF474
	protected void DKBMNJPIGPF(HMGPJFPFGNN CFIBGDPNLHI) { }

	// RVA: 0x5B80714 Offset: 0x5B80714 VA: 0x5B80714
	private void BLOAJIIKFCC() { }

	// RVA: 0x5BFF8DC Offset: 0x5BFF8DC VA: 0x5BFF8DC
	public void PlayRescueActionCollectionEffectInternel(string BPKHAGEHPGH) { }

	// RVA: 0x5BFF67C Offset: 0x5BFF67C VA: 0x5BFF67C
	private uint LMOPGLJOIPM(ResourceID BPKHAGEHPGH, Transform DMNLKHIKMBH) { }

	// RVA: 0x5BFFAAC Offset: 0x5BFFAAC VA: 0x5BFFAAC
	public void RescueActionCollectionEffectEnd() { }

	// RVA: 0x5BFFB1C Offset: 0x5BFFB1C VA: 0x5BFFB1C
	private void PBOLEDFKIDF(uint FDFPKMCDEIL) { }

	// RVA: 0x5B2BDC4 Offset: 0x5B2BDC4 VA: 0x5B2BDC4
	public void DeleteRescueActionCollectionEffect() { }

	// RVA: 0x5BFF600 Offset: 0x5BFF600 VA: 0x5BFF600
	private void PHDINJJAANK(ref uint FDFPKMCDEIL) { }

	// RVA: 0x5BFFBAC Offset: 0x5BFFBAC VA: 0x5BFFBAC
	public void PlayCureActionCollectionEffectInternel(string BPKHAGEHPGH) { }

	// RVA: 0x5B96A88 Offset: 0x5B96A88 VA: 0x5B96A88
	public void CureActionCollectionEffectEnd() { }

	// RVA: 0x5B80530 Offset: 0x5B80530 VA: 0x5B80530
	public void DeleteCureActionCollectionEffect() { }

	// RVA: 0x5BFFFEC Offset: 0x5BFFFEC VA: 0x5BFFFEC
	public void TryClearInventoryMap3P() { }

	// RVA: 0x5C0007C Offset: 0x5C0007C VA: 0x5C0007C
	public void RemoveInventoryMap3PByDataID(uint OFHHJCMGMFN) { }

	// RVA: 0x5C0011C Offset: 0x5C0011C VA: 0x5C0011C
	public void TryAddInventoryMap3P(uint OFHHJCMGMFN, uint MDAPKEGMOFA) { }

	// RVA: 0x5C001C8 Offset: 0x5C001C8 VA: 0x5C001C8
	public ResourceID GetCureActionSoundRes() { }

	// RVA: 0x5C004D4 Offset: 0x5C004D4 VA: 0x5C004D4
	public void PlayCureActionSoundInternel() { }

	// RVA: 0x5B80634 Offset: 0x5B80634 VA: 0x5B80634
	public void StopCureActionSound() { }

	// RVA: 0x5C00654 Offset: 0x5C00654 VA: 0x5C00654 Slot: 316
	public virtual void DoEnterGameCache() { }

	// RVA: 0x5C00C70 Offset: 0x5C00C70 VA: 0x5C00C70 Slot: 317
	public virtual void DoEnterGameCache3P() { }

	// RVA: 0x5C00A40 Offset: 0x5C00A40 VA: 0x5C00A40
	private void LGAEPBNNINO() { }

	// RVA: 0x5C00EA4 Offset: 0x5C00EA4 VA: 0x5C00EA4
	public bool get_IsInRestrictedArea() { }

	// RVA: 0x5BDC0F0 Offset: 0x5BDC0F0 VA: 0x5BDC0F0
	public void AddBurnBuffCnt(int JMBIHKHIHFF) { }

	// RVA: 0x5B57A58 Offset: 0x5B57A58 VA: 0x5B57A58
	public void AddRestrictedAreaFlag() { }

	// RVA: 0x5B62C00 Offset: 0x5B62C00 VA: 0x5B62C00
	public void RemoveRestrictedAreaFlag() { }

	// RVA: 0x5C00F20 Offset: 0x5C00F20 VA: 0x5C00F20
	public void CleanupRestrictedAreaFlag() { }

	// RVA: 0x5ADE490 Offset: 0x5ADE490 VA: 0x5ADE490
	public EntityVisualEffectManager GetVisualEffectManager() { }

	// RVA: 0x5C00F80 Offset: 0x5C00F80 VA: 0x5C00F80
	public void SetVisualEffectUniqueID(Player.ADAHCNCLGOP MEJOOBMDCGJ, uint KBIIDBAKGBJ) { }

	// RVA: 0x5C01094 Offset: 0x5C01094 VA: 0x5C01094
	public uint GetVisualEffectUniqueID(Player.ADAHCNCLGOP MEJOOBMDCGJ) { }

	// RVA: 0x5C01174 Offset: 0x5C01174 VA: 0x5C01174
	public void CancelOrDetachEntityVisualEffect(Player.ADAHCNCLGOP LJODGNIEKLL) { }

	// RVA: 0x5B47544 Offset: 0x5B47544 VA: 0x5B47544 Slot: 132
	public string UGCEntityID() { }

	// RVA: 0x5C01320 Offset: 0x5C01320 VA: 0x5C01320 Slot: 133
	private string COW.GamePlay.IUGCBridgingEntity.UGCArchTypeID() { }

	// RVA: 0x5C013F4 Offset: 0x5C013F4 VA: 0x5C013F4 Slot: 134
	private bool COW.GamePlay.IUGCBridgingEntity.IsStatic() { }

	// RVA: 0x5C01450 Offset: 0x5C01450 VA: 0x5C01450
	public float GetSkillBuffWeaponScatterScale() { }

	// RVA: 0x5C016D0 Offset: 0x5C016D0 VA: 0x5C016D0
	public bool TreatAs1P() { }

	// RVA: 0x5C01870 Offset: 0x5C01870 VA: 0x5C01870 Slot: 318
	public virtual bool IsInHGEventTrigger() { }

	// RVA: 0x5C018CC Offset: 0x5C018CC VA: 0x5C018CC Slot: 319
	public virtual void TriggerHGEvent() { }

	// RVA: 0x5C01928 Offset: 0x5C01928 VA: 0x5C01928 Slot: 320
	public virtual bool IsInBloodmoonGPTotemMissionTrigger() { }

	// RVA: 0x5C01A34 Offset: 0x5C01A34 VA: 0x5C01A34 Slot: 321
	public virtual void TriggerBloodmoonGPTotemMission() { }

	// RVA: 0x5C01B44 Offset: 0x5C01B44 VA: 0x5C01B44
	private bool NLDEJHHMHII() { }

	// RVA: 0x5BC0AE0 Offset: 0x5BC0AE0 VA: 0x5BC0AE0
	public void CheckLowGravityAreaAccidentallyClear() { }

	// RVA: 0x5AF79EC Offset: 0x5AF79EC VA: 0x5AF79EC
	public CLFDDBIAOKA GetPlayerForceMoveManager() { }

	// RVA: 0x5C01C34 Offset: 0x5C01C34 VA: 0x5C01C34
	public bool IgnoreRunOrDashMaxSpeedLimit() { }

	// RVA: 0x5C01C90 Offset: 0x5C01C90 VA: 0x5C01C90
	private bool CEJNDPBPJMD() { }

	// RVA: 0x5C01D10 Offset: 0x5C01D10 VA: 0x5C01D10
	public void RegisterMoveEmoteFootstepShot(uint IIGKDBBIDPP) { }

	// RVA: 0x5C01D78 Offset: 0x5C01D78 VA: 0x5C01D78
	public void StopMoveEmoteFootstepShot() { }

	// RVA: 0x5B2D804 Offset: 0x5B2D804 VA: 0x5B2D804
	public void StopEmoteSound() { }

	// RVA: 0x5C01E0C Offset: 0x5C01E0C VA: 0x5C01E0C
	public void DeActiveWeaponStateMachineOnHand() { }

	// RVA: 0x5C01EA8 Offset: 0x5C01EA8 VA: 0x5C01EA8 Slot: 322
	public virtual void DoCacheAfterPlayerJoin() { }

	// RVA: 0x5C02358 Offset: 0x5C02358 VA: 0x5C02358
	public void OnWL26_GPDoCacheAfterPlayerJoin() { }

	// RVA: 0x5C028A0 Offset: 0x5C028A0 VA: 0x5C028A0
	private void GHMJKKGMPGJ() { }

	// RVA: 0x5C024A8 Offset: 0x5C024A8 VA: 0x5C024A8
	public void OnActivityBuildDoCacheAfterPlayerJoin() { }

	// RVA: 0x5C02A28 Offset: 0x5C02A28 VA: 0x5C02A28
	public void OnReconnect() { }

	// RVA: 0x5C02B90 Offset: 0x5C02B90 VA: 0x5C02B90
	public void OnChangeItemOnHand() { }

	// RVA: 0x5C02DC4 Offset: 0x5C02DC4 VA: 0x5C02DC4
	public bool CanLoadoutReinforceCSShop() { }

	// RVA: 0x5C02EF4 Offset: 0x5C02EF4 VA: 0x5C02EF4
	public int GetWishingCoinCount() { }

	// RVA: 0x5C02F94 Offset: 0x5C02F94 VA: 0x5C02F94
	public DKCPHCFCDBN GetLoadoutSupportManager() { }

	// RVA: 0x5C02FEC Offset: 0x5C02FEC VA: 0x5C02FEC
	public void OnSyncAllLoadoutSupportSlotStateModified(List<OCGJIBHDOOD> GHKCACHFHON, bool PHCAEHFMCML) { }

	// RVA: 0x5C03070 Offset: 0x5C03070 VA: 0x5C03070
	public void OnResponseModifyAllLoadoutSupportBuff(List<uint> PAIIIDDJKOF) { }

	// RVA: 0x5C030DC Offset: 0x5C030DC VA: 0x5C030DC
	public void ShowLoadoutSupportBeAddBuffEffect() { }

	// RVA: 0x5C0336C Offset: 0x5C0336C VA: 0x5C0336C
	public void SetEnterCubicMapFlag(bool GCDNEOOIDCF) { }

	// RVA: 0x5C033D8 Offset: 0x5C033D8 VA: 0x5C033D8
	public bool IsEnterCubicMap() { }

	// RVA: 0x5B5ABA4 Offset: 0x5B5ABA4 VA: 0x5B5ABA4
	public void OnEnterRevivePointBuffShop(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B64B24 Offset: 0x5B64B24 VA: 0x5B64B24
	public void OnExitRevivePointBuffShop(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B19CA8 Offset: 0x5B19CA8 VA: 0x5B19CA8
	public GKABEBBCMHH TryGetRescureStatusForBeAssisted() { }

	// RVA: 0x5C03434 Offset: 0x5C03434 VA: 0x5C03434
	public GKABEBBCMHH SyncAssistedDuringBeRescured(IJDMBKNCJEC EAGECFPGCCI) { }

	// RVA: 0x5C03680 Offset: 0x5C03680 VA: 0x5C03680
	public bool SyncAssistingRescuring(IJDMBKNCJEC EAGECFPGCCI, GKABEBBCMHH IHEDPNKAKML) { }

	// RVA: 0x5C0385C Offset: 0x5C0385C VA: 0x5C0385C Slot: 323
	public virtual bool RequestRescueAssistTarget(HMGPJFPFGNN CCPIDIPIAJB) { }

	// RVA: 0x5C03CD0 Offset: 0x5C03CD0 VA: 0x5C03CD0 Slot: 324
	public virtual bool RequestStopAssistingRescure() { }

	// RVA: 0x5C03F44 Offset: 0x5C03F44 VA: 0x5C03F44
	public bool InstantAnimSwitch() { }

	// RVA: 0x5C03FF8 Offset: 0x5C03FF8 VA: 0x5C03FF8
	public void SetInstantAnimSwitchFrame() { }

	// RVA: 0x5C040A4 Offset: 0x5C040A4 VA: 0x5C040A4
	protected Dictionary<byte, uint> JFKDEOCAOGB() { }

	// RVA: 0x5C04184 Offset: 0x5C04184 VA: 0x5C04184
	protected List<MHHNLEJBAJL> EPIPLKLLOGG() { }

	// RVA: 0x5C04264 Offset: 0x5C04264 VA: 0x5C04264
	public void SendFourSymbolSelectAttribute(byte HEAFHFBGPOF, uint KOGENNOBLDJ) { }

	// RVA: 0x5C045F8 Offset: 0x5C045F8 VA: 0x5C045F8
	public void UpdateFourSymbolPendingAttributes(List<MHHNLEJBAJL> BCNDFNIAOJE) { }

	// RVA: 0x5C04B88 Offset: 0x5C04B88 VA: 0x5C04B88
	public void UpdateFourSymbolsSelectedAttributes(List<KELOMIINEKP> EAGECFPGCCI) { }

	// RVA: 0x5C04D8C Offset: 0x5C04D8C VA: 0x5C04D8C
	public List<MHHNLEJBAJL> GetPlayerPendingSelectAttributes() { }

	// RVA: 0x5C04E4C Offset: 0x5C04E4C VA: 0x5C04E4C
	public Dictionary<byte, uint> GetPlayerSelectedAttributes() { }

	// RVA: 0x5C04518 Offset: 0x5C04518 VA: 0x5C04518
	public bool HasPendingAttribute() { }

	// RVA: 0x5C04F80 Offset: 0x5C04F80 VA: 0x5C04F80
	private HashSet<string> PNIJOAOALHJ() { }

	// RVA: 0x5C05060 Offset: 0x5C05060 VA: 0x5C05060
	private Dictionary<byte, Dictionary<byte, byte>> ANONPJNIDPA() { }

	// RVA: 0x5C05140 Offset: 0x5C05140 VA: 0x5C05140
	private Dictionary<byte, Dictionary<byte, byte>> GMEKABGFNHA() { }

	// RVA: 0x5C05220 Offset: 0x5C05220 VA: 0x5C05220
	public bool UpdateHEXBRBuildPendingCard(MDJOPPPKNHL BABEFNMBAFP) { }

	// RVA: 0x5C057D8 Offset: 0x5C057D8 VA: 0x5C057D8
	public void UpdateHEXBRBuildPendingCards(List<MDJOPPPKNHL> GNFIOOOCDDG, bool JKADBJJIJIL = true) { }

	// RVA: 0x5C05AD8 Offset: 0x5C05AD8 VA: 0x5C05AD8
	public void UpdateHEXBRBuildSelectedCards(List<MBBBHKBPICM> EAGECFPGCCI) { }

	// RVA: 0x5C05E38 Offset: 0x5C05E38 VA: 0x5C05E38
	public bool ShouldShowHEXBRBuildCardTag(uint IKHIDOPKBBE) { }

	// RVA: 0x5C05CD4 Offset: 0x5C05CD4 VA: 0x5C05CD4
	private void IHHBKEKKGFB(uint IKHIDOPKBBE) { }

	// RVA: 0x5C05FE4 Offset: 0x5C05FE4 VA: 0x5C05FE4
	public int get_HEXBRBuildHpAddValue() { }

	// RVA: 0x5C0603C Offset: 0x5C0603C VA: 0x5C0603C
	public int get_HEXBRBuildHpAddPct() { }

	// RVA: 0x5C06094 Offset: 0x5C06094 VA: 0x5C06094
	public int get_HEXBRBuildDmgAddValue() { }

	// RVA: 0x5C060EC Offset: 0x5C060EC VA: 0x5C060EC
	public int get_HEXBRBuildDmgAddPct() { }

	// RVA: 0x5C06144 Offset: 0x5C06144 VA: 0x5C06144
	public void UpdateHEXBRBuildStat(int LNECMOEHPLM, int IOAKHCCJPCK, int DFBKLOHPBFH, int PJHMHGBDHKD) { }

	// RVA: 0x5C054D0 Offset: 0x5C054D0 VA: 0x5C054D0
	private void OCPLGGFOACN(MDJOPPPKNHL BABEFNMBAFP) { }

	// RVA: 0x5C056F0 Offset: 0x5C056F0 VA: 0x5C056F0
	private void GHIIINPKNBJ() { }

	// RVA: 0x5C05318 Offset: 0x5C05318 VA: 0x5C05318
	private bool FNPHGKALHLO(MDJOPPPKNHL BABEFNMBAFP) { }

	// RVA: 0x5C06538 Offset: 0x5C06538 VA: 0x5C06538
	public void SendHEXBRBuildReroll(byte FAKPEGMAHMM, byte JFGBPLKHFKI) { }

	// RVA: 0x5C0664C Offset: 0x5C0664C VA: 0x5C0664C
	public void OnHEXBRBuildRerollResult(byte FAKPEGMAHMM, byte JFGBPLKHFKI, LMFAFCMAMKC CNHKMMFNBJG, byte NDMFDIGIPLL, byte EFIIIALIDNC) { }

	// RVA: 0x5C061E0 Offset: 0x5C061E0 VA: 0x5C061E0
	private void KNOCLNLACHH(byte FAKPEGMAHMM, List<byte> NDMFDIGIPLL) { }

	// RVA: 0x5C0696C Offset: 0x5C0696C VA: 0x5C0696C
	public byte GetHEXBRSlotRerollTimes(byte FAKPEGMAHMM, byte JFGBPLKHFKI) { }

	[IDTag(0)]
	// RVA: 0x5C063A8 Offset: 0x5C063A8 VA: 0x5C063A8
	private void HFCAINJICIA(byte FAKPEGMAHMM, int KHOCIGBMMOB, byte EFIIIALIDNC) { }

	[IDTag(1)]
	// RVA: 0x5C067F4 Offset: 0x5C067F4 VA: 0x5C067F4
	private void HFCAINJICIA(byte FAKPEGMAHMM, byte JFGBPLKHFKI, byte EFIIIALIDNC) { }

	// RVA: 0x5C06A90 Offset: 0x5C06A90 VA: 0x5C06A90
	public byte GetHEXBRSlotTotalRerollTimes(byte FAKPEGMAHMM, byte JFGBPLKHFKI) { }

	// RVA: 0x5C06BB4 Offset: 0x5C06BB4 VA: 0x5C06BB4
	public ushort get_HEXCSRound() { }

	[CompilerGenerated]
	// RVA: 0x5C06C0C Offset: 0x5C06C0C VA: 0x5C06C0C
	public bool get_HEXCSHasSelectedData() { }

	[CompilerGenerated]
	// RVA: 0x5C06C18 Offset: 0x5C06C18 VA: 0x5C06C18
	private void FGNGIDNIGNJ(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C06C24 Offset: 0x5C06C24 VA: 0x5C06C24
	public ushort get_HEXCSLevel() { }

	[CompilerGenerated]
	// RVA: 0x5C06C2C Offset: 0x5C06C2C VA: 0x5C06C2C
	private void CGCKOIHAMHC(ushort JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C06C34 Offset: 0x5C06C34 VA: 0x5C06C34
	public ushort get_HEXCSMaxBuildCount() { }

	[CompilerGenerated]
	// RVA: 0x5C06C3C Offset: 0x5C06C3C VA: 0x5C06C3C
	private void DLNELMLBJMO(ushort JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C06C44 Offset: 0x5C06C44 VA: 0x5C06C44
	public float get_HEXCSSelectEndTime() { }

	[CompilerGenerated]
	// RVA: 0x5C06C4C Offset: 0x5C06C4C VA: 0x5C06C4C
	private void CNALNCMLJKI(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C06C54 Offset: 0x5C06C54 VA: 0x5C06C54
	public float get_HEXCSShopEndTime() { }

	[CompilerGenerated]
	// RVA: 0x5C06C5C Offset: 0x5C06C5C VA: 0x5C06C5C
	private void PPDPIBNEGED(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C06C64 Offset: 0x5C06C64 VA: 0x5C06C64
	public bool get_HEXCSSelectionResolved() { }

	[CompilerGenerated]
	// RVA: 0x5C06C70 Offset: 0x5C06C70 VA: 0x5C06C70
	private void OGHHGIEPDNP(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C06C7C Offset: 0x5C06C7C VA: 0x5C06C7C
	public bool get_HEXCSHasState() { }

	[CompilerGenerated]
	// RVA: 0x5C06C88 Offset: 0x5C06C88 VA: 0x5C06C88
	private void EPGFDPJHHAH(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C06C94 Offset: 0x5C06C94 VA: 0x5C06C94
	public int get_HEXCSBuildHpAddValue() { }

	[CompilerGenerated]
	// RVA: 0x5C06C9C Offset: 0x5C06C9C VA: 0x5C06C9C
	private void NALOGAHFPDC(int JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C06CA4 Offset: 0x5C06CA4 VA: 0x5C06CA4
	public int get_HEXCSBuildHpAddPct() { }

	[CompilerGenerated]
	// RVA: 0x5C06CAC Offset: 0x5C06CAC VA: 0x5C06CAC
	private void OCNLIEEMJJN(int JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C06CB4 Offset: 0x5C06CB4 VA: 0x5C06CB4
	public int get_HEXCSBuildDmgAddValue() { }

	[CompilerGenerated]
	// RVA: 0x5C06CBC Offset: 0x5C06CBC VA: 0x5C06CBC
	private void EFOLLKFGCIK(int JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C06CC4 Offset: 0x5C06CC4 VA: 0x5C06CC4
	public int get_HEXCSBuildDmgAddPct() { }

	[CompilerGenerated]
	// RVA: 0x5C06CCC Offset: 0x5C06CCC VA: 0x5C06CCC
	private void HGLCNMJBKEP(int JMBIHKHIHFF) { }

	// RVA: 0x5C06CD4 Offset: 0x5C06CD4 VA: 0x5C06CD4
	public List<uint> GetHEXCSSelectedCards() { }

	// RVA: 0x5C06D2C Offset: 0x5C06D2C VA: 0x5C06D2C
	public void UpdateHEXCSBuildState(DKFECOLAMPE HKFDKOHDDEG, float AEPHFBKMKEK) { }

	// RVA: 0x5C07438 Offset: 0x5C07438 VA: 0x5C07438
	public void UpdateHEXCSBuildSelectedSync(NPGFGFIEJOE HKFDKOHDDEG) { }

	// RVA: 0x5C070C8 Offset: 0x5C070C8 VA: 0x5C070C8
	private void OIGHEAFDFMC(List<OEGGEFBGMNO> GPMPIPIJMBG) { }

	// RVA: 0x5C04EA4 Offset: 0x5C04EA4 VA: 0x5C04EA4
	public bool HasHEXCSBuildPending() { }

	// RVA: 0x5C07530 Offset: 0x5C07530 VA: 0x5C07530
	public bool ShouldShowHEXCSBuildCardTag(uint IKHIDOPKBBE) { }

	// RVA: 0x5C0793C Offset: 0x5C0793C VA: 0x5C0793C
	public byte GetHEXCSRerollTimes(byte BMAAIPMCDNF) { }

	// RVA: 0x5C07A14 Offset: 0x5C07A14 VA: 0x5C07A14
	public byte GetHEXCSTotalRerollTimes() { }

	// RVA: 0x5C07A70 Offset: 0x5C07A70 VA: 0x5C07A70
	public bool SendHEXCSBuildSelect(uint IKHIDOPKBBE) { }

	// RVA: 0x5C07C30 Offset: 0x5C07C30 VA: 0x5C07C30
	public void SendHEXCSBuildReroll(byte BMAAIPMCDNF) { }

	// RVA: 0x5B29E9C Offset: 0x5B29E9C VA: 0x5B29E9C
	private void HPDCFHLKMCH() { }

	// RVA: 0x5B8DEE0 Offset: 0x5B8DEE0 VA: 0x5B8DEE0
	public void ShowLandingTutorialAtTutorialBR() { }

	// RVA: 0x5C07EA8 Offset: 0x5C07EA8 VA: 0x5C07EA8
	public void ShowSkyDiveTutorialBR() { }

	// RVA: 0x5C07D88 Offset: 0x5C07D88 VA: 0x5C07D88
	private void COCGJPDGJFA(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x5C08050 Offset: 0x5C08050 VA: 0x5C08050
	public void TeleportBotAroundPlayerAtTutorialBR() { }

	// RVA: 0x5C08310 Offset: 0x5C08310 VA: 0x5C08310
	private void EOLLKKFJIPE(Vector3 NNCBMCJHMAN) { }

	// RVA: 0x5B89A44 Offset: 0x5B89A44 VA: 0x5B89A44
	public bool get_IsLockCameraRotationUpdate() { }

	[CompilerGenerated]
	// RVA: 0x5C0848C Offset: 0x5C0848C VA: 0x5C0848C
	public bool get_IsActSkillForwardFollowAimRot() { }

	[CompilerGenerated]
	// RVA: 0x5C08498 Offset: 0x5C08498 VA: 0x5C08498
	public void set_IsActSkillForwardFollowAimRot(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C084A4 Offset: 0x5C084A4 VA: 0x5C084A4
	public bool get_IsActSkillFowardFollowMoveDirection() { }

	[CompilerGenerated]
	// RVA: 0x5C084B0 Offset: 0x5C084B0 VA: 0x5C084B0
	public void set_IsActSkillFowardFollowMoveDirection(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C084BC Offset: 0x5C084BC VA: 0x5C084BC
	public bool get_IsActSkillLockJump() { }

	[CompilerGenerated]
	// RVA: 0x5C084C8 Offset: 0x5C084C8 VA: 0x5C084C8
	public void set_IsActSkillLockJump(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C084D4 Offset: 0x5C084D4 VA: 0x5C084D4
	public bool get_IsActSkillLockMove() { }

	[CompilerGenerated]
	// RVA: 0x5C084E0 Offset: 0x5C084E0 VA: 0x5C084E0
	public void set_IsActSkillLockMove(bool JMBIHKHIHFF) { }

	// RVA: 0x5C084EC Offset: 0x5C084EC VA: 0x5C084EC
	protected OPLHPMKNDGE MJKEMJODLFO(OPLHPMKNDGE KEEAKLCPJJG, GameObject MKMIJCJBEEB) { }

	// RVA: 0x5C08624 Offset: 0x5C08624 VA: 0x5C08624
	protected void LICOFICPOPJ() { }

	// RVA: 0x5C0878C Offset: 0x5C0878C VA: 0x5C0878C Slot: 325
	public virtual void OnActSkillFinished(NLLCNBMIGEC EEMKBMKGCBG) { }

	// RVA: 0x5B6FB50 Offset: 0x5B6FB50 VA: 0x5B6FB50
	protected void OFGABKJLHAG(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C087F0 Offset: 0x5C087F0 VA: 0x5C087F0 Slot: 326
	public virtual void CastSkillByIndex(int KPOPBJOJPNH, bool EHEFAJPOBDC = false) { }

	// RVA: 0x5C08968 Offset: 0x5C08968 VA: 0x5C08968
	public bool get_IsRunningActSkill() { }

	// RVA: 0x5C08A8C Offset: 0x5C08A8C VA: 0x5C08A8C
	public bool CheckActSkillCanCast(int KPOPBJOJPNH) { }

	// RVA: 0x5B29FB8 Offset: 0x5B29FB8 VA: 0x5B29FB8
	public void ResetActSkillPlayerLockState() { }

	// RVA: 0x5C08BA8 Offset: 0x5C08BA8 VA: 0x5C08BA8
	public void ClearSkillVfxEffect(Player.IHOAKJLCCHF EPAFLCAHJMH) { }

	// RVA: 0x5C08D8C Offset: 0x5C08D8C VA: 0x5C08D8C
	public bool GetIsDampingNoiseBySkill(int HGBPHLJENII, int JIIKLBFIMNE) { }

	// RVA: 0x5C08ED8 Offset: 0x5C08ED8 VA: 0x5C08ED8
	private void NMFDCIOLMMP() { }

	// RVA: 0x5C0937C Offset: 0x5C0937C VA: 0x5C0937C
	private void LEHNEIMCIDO(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x5C097E8 Offset: 0x5C097E8 VA: 0x5C097E8
	private void HKJBMJPOFCK() { }

	// RVA: 0x5B350A4 Offset: 0x5B350A4 VA: 0x5B350A4
	private void CJDPIBCHLGK() { }

	// RVA: 0x5C09948 Offset: 0x5C09948 VA: 0x5C09948
	private void DNCHGOACPGE() { }

	// RVA: 0x5C09DEC Offset: 0x5C09DEC VA: 0x5C09DEC
	private void DEFHFFPNDLF(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x5C08C2C Offset: 0x5C08C2C VA: 0x5C08C2C
	private void KNBOMEFBKLD() { }

	// RVA: 0x5B3513C Offset: 0x5B3513C VA: 0x5B3513C
	private void CPDLIIEBCBL() { }

	// RVA: 0x5C0A258 Offset: 0x5C0A258 VA: 0x5C0A258
	public void OnSanioSkillStateChange(JDCPPEDBDFA HKFDKOHDDEG, JDCPPEDBDFA EPFIBCFCEIM) { }

	// RVA: 0x5C0A724 Offset: 0x5C0A724 VA: 0x5C0A724
	public void CreateAddIceWallEffect(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x5C0A934 Offset: 0x5C0A934 VA: 0x5C0A934
	private void PJBBGEBPHKO(GameObject APDNDLCPIGF) { }

	[CompilerGenerated]
	// RVA: 0x5C0AA64 Offset: 0x5C0AA64 VA: 0x5C0AA64
	public PPHDIINADFA get_SuperJumpSkill() { }

	[CompilerGenerated]
	// RVA: 0x5C0AA6C Offset: 0x5C0AA6C VA: 0x5C0AA6C
	internal void OGPGCBMAIKM(PPHDIINADFA JMBIHKHIHFF) { }

	// RVA: 0x5B6F960 Offset: 0x5B6F960 VA: 0x5B6F960
	private JDGEPLPBDMC LHOOHJJHBHE(JDGEPLPBDMC GFGIDOPGHDG) { }

	// RVA: 0x5C0AA7C Offset: 0x5C0AA7C VA: 0x5C0AA7C
	public void SetSkillLockFireState(bool CPPCOLDPLHL) { }

	// RVA: 0x5C0AB10 Offset: 0x5C0AB10 VA: 0x5C0AB10
	public bool GetSkillLockFireState() { }

	// RVA: 0x5B34370 Offset: 0x5B34370 VA: 0x5B34370
	public bool IsTransformSkillTakingEffect() { }

	// RVA: 0x5C006C4 Offset: 0x5C006C4 VA: 0x5C006C4
	public void TryCacheSkillEffects() { }

	// RVA: 0x5B952A0 Offset: 0x5B952A0 VA: 0x5B952A0
	public void TryCacheSkillEffects3P(int HLFEDIDFMOA = -1) { }

	// RVA: 0x5B8E2AC Offset: 0x5B8E2AC VA: 0x5B8E2AC
	public OOADMBAGAPO GetActiveSkill(int KPOPBJOJPNH = 0, bool LFNPGOJDHBK = true) { }

	// RVA: 0x5C0AB74 Offset: 0x5C0AB74 VA: 0x5C0AB74
	public bool CanUseActiveSkillWhenHighFall(int KPOPBJOJPNH) { }

	// RVA: 0x5B13974 Offset: 0x5B13974 VA: 0x5B13974
	public List<OOADMBAGAPO> get_ActiveSkillList() { }

	// RVA: 0x5BE22D4 Offset: 0x5BE22D4 VA: 0x5BE22D4
	public OOADMBAGAPO GetActiveSkillByType(Type NFGODEOKJDM) { }

	// RVA: 0x5C0AC28 Offset: 0x5C0AC28 VA: 0x5C0AC28
	public bool HasSkill(string EEMKBMKGCBG) { }

	// RVA: 0x5C0AE54 Offset: 0x5C0AE54 VA: 0x5C0AE54
	public bool HasSkillSkin(string EEMKBMKGCBG) { }

	// RVA: 0x5B13A94 Offset: 0x5B13A94 VA: 0x5B13A94
	public ResourceID GetSkillSkinResourceId(Type EEMKBMKGCBG, int DALNPBBMDBL, ResourceID BEMHGGOGAAP) { }

	// RVA: 0x5C0B0A0 Offset: 0x5C0B0A0 VA: 0x5C0B0A0
	public GJGHHDOCGBM GetSkillOrAwakenSkilById(uint GJOGDMHDPPD) { }

	// RVA: 0x5C0B2D4 Offset: 0x5C0B2D4 VA: 0x5C0B2D4
	public OOADMBAGAPO GetActiveSkillById(uint GJOGDMHDPPD, bool OHIGCBNAMDH = true) { }

	// RVA: 0x5C08E74 Offset: 0x5C08E74 VA: 0x5C08E74
	public bool get_IsHideInMap() { }

	// RVA: 0x5C0B5A4 Offset: 0x5C0B5A4 VA: 0x5C0B5A4
	public void SyncActiveSkillStatus(IEKMKFANHJN EAGECFPGCCI) { }

	// RVA: 0x5C0B62C Offset: 0x5C0B62C VA: 0x5C0B62C
	public ResourceID MonkeyKingTransformResID() { }

	// RVA: 0x5C0B7E0 Offset: 0x5C0B7E0 VA: 0x5C0B7E0
	public void BloodPoolTransformAnimExit() { }

	// RVA: 0x5C0B944 Offset: 0x5C0B944 VA: 0x5C0B944
	public Transform GetSkillTransformerParent(Player.CKNKKGAGBII NFGODEOKJDM) { }

	// RVA: 0x5AF5CBC Offset: 0x5AF5CBC VA: 0x5AF5CBC
	public void PutOnTransformer(Player.CKNKKGAGBII MECJNEJBGND) { }

	// RVA: 0x5B1A058 Offset: 0x5B1A058 VA: 0x5B1A058
	public Vector3 GetSkillTransformerCenter() { }

	// RVA: 0x5AF67BC Offset: 0x5AF67BC VA: 0x5AF67BC
	public void TakeOffTransformer() { }

	// RVA: 0x5BEAA18 Offset: 0x5BEAA18 VA: 0x5BEAA18
	public bool IsInInvincibleTransform() { }

	// RVA: 0x5AF5C5C Offset: 0x5AF5C5C VA: 0x5AF5C5C
	public bool IsInSkillTransform() { }

	// RVA: 0x5B082F8 Offset: 0x5B082F8 VA: 0x5B082F8
	public bool IsInGBFootBallTransform() { }

	// RVA: 0x5B341A8 Offset: 0x5B341A8 VA: 0x5B341A8
	public void ChangeSkillTransformVisibiliy() { }

	// RVA: 0x5C0BE24 Offset: 0x5C0BE24 VA: 0x5C0BE24
	private bool DLDLKOCDGEG() { }

	// RVA: 0x5BF78C8 Offset: 0x5BF78C8 VA: 0x5BF78C8
	private void JHGEJACGKFJ(string ALCJIEMHAAA, PLHPGKLDALK OEJDDIEFHAK) { }

	// RVA: 0x5BF8950 Offset: 0x5BF8950 VA: 0x5BF8950
	private void MHGFPBAHGCE() { }

	// RVA: 0x5BF9258 Offset: 0x5BF9258 VA: 0x5BF9258
	private void PCAGFNBJJJJ(int EDENGPACDIB, bool IAMENMONCDO = false, bool PHKJMJNFNKA = false) { }

	// RVA: 0x5BF9644 Offset: 0x5BF9644 VA: 0x5BF9644
	private void LBHKJCIOFDK(bool DHAAFHOFGIB = true) { }

	// RVA: 0x5C0BC2C Offset: 0x5C0BC2C VA: 0x5C0BC2C
	public void SetVisibiliyByTransformer(bool POOILEMNPDH) { }

	// RVA: 0x5C0BFF4 Offset: 0x5C0BFF4 VA: 0x5C0BFF4
	public void UpdateSkillHideInMap(bool FLFHHLKEJJG) { }

	// RVA: 0x5C0C0D0 Offset: 0x5C0C0D0 VA: 0x5C0C0D0
	public void UpdateDetectiveSkillEffect(bool EFOAPKBHKGO) { }

	// RVA: 0x5C0C578 Offset: 0x5C0C578 VA: 0x5C0C578
	public void UpdateStrongMedicineEffect(bool EFOAPKBHKGO) { }

	// RVA: 0x5C0C884 Offset: 0x5C0C884 VA: 0x5C0C884
	public void PlayActiveSkillCameraAnim(ResourceID DHOAGPPIFPJ, float DKONFKCJICJ) { }

	// RVA: 0x5C0CDF4 Offset: 0x5C0CDF4 VA: 0x5C0CDF4
	public void ChangeCameraTypeFromActiveSkillToFollow() { }

	// RVA: 0x5C0CF44 Offset: 0x5C0CF44 VA: 0x5C0CF44
	public Transform GetActiveSkillCameraReferenceTransform() { }

	// RVA: 0x5C0D020 Offset: 0x5C0D020 VA: 0x5C0D020
	public bool IsAnyChargeSkillCharging() { }

	// RVA: 0x5C0D200 Offset: 0x5C0D200 VA: 0x5C0D200
	public int SetAdditiveEffect(Material OJFIGLEONID, Camera AIBFFBBDMFG, JDKPNDFPAPC IFDAMALPENG = 5, float OBGKCOPBFAK = -1, Action<int> BILBMMECGCE, CameraEvent CIGCLFODFNA = 17, Action<int> IOMOHCKGHBA, bool EFGNICKABOP = false) { }

	// RVA: 0x5C0E6E8 Offset: 0x5C0E6E8 VA: 0x5C0E6E8
	public void RemoveAdditiveEffect(int KPOPBJOJPNH) { }

	// RVA: 0x5C0EDB4 Offset: 0x5C0EDB4 VA: 0x5C0EDB4
	public void PauseAllEffects() { }

	// RVA: 0x5C0EE98 Offset: 0x5C0EE98 VA: 0x5C0EE98
	public void ResumeAllEffects() { }

	// RVA: 0x5B2D5C0 Offset: 0x5B2D5C0 VA: 0x5B2D5C0
	public void OnEffectDestory() { }

	// RVA: 0x5C0EFBC Offset: 0x5C0EFBC VA: 0x5C0EFBC
	private void APOAKFOAKIN() { }

	// RVA: 0x5C0F254 Offset: 0x5C0F254 VA: 0x5C0F254
	private void AFPJCBLANNH() { }

	// RVA: 0x5C0F538 Offset: 0x5C0F538 VA: 0x5C0F538
	private void BKANPEIGJFD() { }

	// RVA: 0x5B80CAC Offset: 0x5B80CAC VA: 0x5B80CAC
	public void OnEffectLateUpdate() { }

	// RVA: 0x5C0FA0C Offset: 0x5C0FA0C VA: 0x5C0FA0C
	private void POJEILDMEJE() { }

	// RVA: 0x5C0D938 Offset: 0x5C0D938 VA: 0x5C0D938
	private void KCBJFABHNEH() { }

	// RVA: 0x5C0FAC4 Offset: 0x5C0FAC4 VA: 0x5C0FAC4
	private void MBAKKNCEMCB(UMAData CCJAKHKDAGP) { }

	// RVA: 0x5C0FB30 Offset: 0x5C0FB30 VA: 0x5C0FB30
	private void DIABBAOBADP(UMAData CCJAKHKDAGP) { }

	// RVA: 0x5C0EBE4 Offset: 0x5C0EBE4 VA: 0x5C0EBE4
	private void LEDBPLLNBJF(int KPOPBJOJPNH) { }

	// RVA: 0x5C0FB9C Offset: 0x5C0FB9C VA: 0x5C0FB9C
	private void OIDEIBBJODI(CommandBuffer JILAAIGFBOF, Renderer JAFCJEHGOKI, Mesh MKPIAEOPGIJ, Material OJFIGLEONID, int KLNMMFDNDAE) { }

	// RVA: 0x5C0DD64 Offset: 0x5C0DD64 VA: 0x5C0DD64
	private void FJFPFEAPAGK(int KPOPBJOJPNH) { }

	// RVA: 0x5C0FD7C Offset: 0x5C0FD7C VA: 0x5C0FD7C
	private void LOJFFFKOKPJ(Dictionary<int, IngameAvatarClothEffectComponent.ClothEffectObject> DPOFPCPIHHM, CommandBuffer JILAAIGFBOF, Material OJFIGLEONID, int KLNMMFDNDAE) { }

	// RVA: 0x5C10120 Offset: 0x5C10120 VA: 0x5C10120
	public float GetAdminAbuseShapeHudHeadMul() { }

	// RVA: 0x5C101C0 Offset: 0x5C101C0 VA: 0x5C101C0
	public float GetHeadOverlayGap(float NHGIBOOKFKL) { }

	// RVA: 0x5C1024C Offset: 0x5C1024C VA: 0x5C1024C
	public Vector3 GetHeadOverlayAnchorPosition(float NHGIBOOKFKL) { }

	[CompilerGenerated]
	// RVA: 0x5C103F8 Offset: 0x5C103F8 VA: 0x5C103F8
	public bool get_IsFallingCanEnterSlide() { }

	[CompilerGenerated]
	// RVA: 0x5C10404 Offset: 0x5C10404 VA: 0x5C10404
	public void set_IsFallingCanEnterSlide(bool JMBIHKHIHFF) { }

	// RVA: 0x5C10410 Offset: 0x5C10410 VA: 0x5C10410
	private bool OJCELBOIIEF() { }

	// RVA: 0x5B57604 Offset: 0x5B57604 VA: 0x5B57604
	private void NKIHHBIBJAB(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B62848 Offset: 0x5B62848 VA: 0x5B62848
	private void IHAFPEALMPF(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B577BC Offset: 0x5B577BC VA: 0x5B577BC
	private void NHAKGMKMMFO(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B62A48 Offset: 0x5B62A48 VA: 0x5B62A48
	private void KCDDMIEFGGB(Collider IOKLCGOOKLO) { }

	// RVA: 0x5C10470 Offset: 0x5C10470 VA: 0x5C10470 Slot: 327
	public virtual void DoGetOnSlideTriggerActionInMid() { }

	// RVA: 0x5C109A0 Offset: 0x5C109A0 VA: 0x5C109A0 Slot: 328
	public virtual void DoGetOnSlideTriggerAction() { }

	// RVA: 0x5C10FCC Offset: 0x5C10FCC VA: 0x5C10FCC
	private void IMKHBBENPHJ(bool KBDMLGIDDKL) { }

	// RVA: 0x5C111A4 Offset: 0x5C111A4 VA: 0x5C111A4
	private bool JEOBDFCOMPM() { }

	// RVA: 0x5C113EC Offset: 0x5C113EC VA: 0x5C113EC
	private bool LNHMHIJGODE() { }

	// RVA: 0x5B6FC7C Offset: 0x5B6FC7C VA: 0x5B6FC7C
	private void EOOMMJANDEP() { }

	// RVA: 0x5B701A8 Offset: 0x5B701A8 VA: 0x5B701A8
	private void EPDAHPJEJJP() { }

	// RVA: 0x5C11960 Offset: 0x5C11960 VA: 0x5C11960
	private ArcGenerator FJBAHGFGBPP() { }

	// RVA: 0x5C11AB0 Offset: 0x5C11AB0 VA: 0x5C11AB0
	private CollisionFlags LHIFLDOJKAC(Vector3 IOPJJFMAOJO) { }

	// RVA: 0x5C11C68 Offset: 0x5C11C68 VA: 0x5C11C68
	private bool AFBGICPCCFG(CollisionFlags CMGCAJKJFNO, CollisionFlags FFCEJNPCPPB) { }

	// RVA: 0x5C11CE0 Offset: 0x5C11CE0 VA: 0x5C11CE0
	public ArcGenerator get_CurMoveOnArc() { }

	// RVA: 0x5C11D40 Offset: 0x5C11D40 VA: 0x5C11D40
	public BezierSlide get_CurBezierSlide() { }

	// RVA: 0x5C11DA0 Offset: 0x5C11DA0 VA: 0x5C11DA0
	public float get_BezierSlideMoveDisFromStart() { }

	// RVA: 0x5C11E00 Offset: 0x5C11E00 VA: 0x5C11E00
	private Vector3 NOBNNIIOMBJ() { }

	[CompilerGenerated]
	// RVA: 0x5C11E70 Offset: 0x5C11E70 VA: 0x5C11E70
	private Vector3 FFAICAKPDLN() { }

	[CompilerGenerated]
	// RVA: 0x5C11E80 Offset: 0x5C11E80 VA: 0x5C11E80
	private void ICPOFKDOHPH(Vector3 JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C11E90 Offset: 0x5C11E90 VA: 0x5C11E90
	private Vector3 IFONCFHHIKA() { }

	[CompilerGenerated]
	// RVA: 0x5C11EA0 Offset: 0x5C11EA0 VA: 0x5C11EA0
	private void JAHOKODDBKA(Vector3 JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C11EB0 Offset: 0x5C11EB0 VA: 0x5C11EB0
	private bool DDMBEJFKJOH() { }

	[CompilerGenerated]
	// RVA: 0x5C11EBC Offset: 0x5C11EBC VA: 0x5C11EBC
	private void MAMIKHHEHFP(bool JMBIHKHIHFF) { }

	// RVA: 0x5C11EC8 Offset: 0x5C11EC8 VA: 0x5C11EC8
	private AGDIHBBHIPH EBCOMCODJMA() { }

	// RVA: 0x5C11F94 Offset: 0x5C11F94 VA: 0x5C11F94
	private void GLGLNHPLCII(Vector3 NNFCJCFDNMJ, Vector3 JLLNLGOKJCG) { }

	// RVA: 0x5C12358 Offset: 0x5C12358 VA: 0x5C12358
	private void LHFFAJPELHN(Vector3 EJKBJBHFHBK) { }

	// RVA: 0x5C12484 Offset: 0x5C12484 VA: 0x5C12484
	private void CICJIHJOINP(Vector3 EJKBJBHFHBK, Vector3 DGLDLHKLENL, float JFNNEFJACOK, float FKAGFEABOHD) { }

	[IDTag(0)]
	// RVA: 0x5C12598 Offset: 0x5C12598 VA: 0x5C12598
	private void MNHCJEHJLBL(ArcGenerator IEJGKJHNBJH, Vector3 LNLJIBGJDAF, NALFEDHPECH ANFMHJNEHMK, bool KEFOJMAPIHG = false) { }

	[IDTag(1)]
	// RVA: 0x5C114F4 Offset: 0x5C114F4 VA: 0x5C114F4
	private void MNHCJEHJLBL(ArcGenerator IEJGKJHNBJH, Vector3 LNLJIBGJDAF, Vector3 OBMALDNKFHI) { }

	[IDTag(0)]
	// RVA: 0x5C10D48 Offset: 0x5C10D48 VA: 0x5C10D48
	private void BHDALJLHDLA(BezierSlide KGLIPNBJMDB, Vector3 FAHELHHGJMK, NALFEDHPECH ANFMHJNEHMK, float DLPEBANOIEC, bool JOHKOCGONIB = false) { }

	[IDTag(1)]
	// RVA: 0x5C11628 Offset: 0x5C11628 VA: 0x5C11628
	private void BHDALJLHDLA(BezierSlide KGLIPNBJMDB, Vector3 LNLJIBGJDAF, Vector3 OBMALDNKFHI, float DLPEBANOIEC) { }

	// RVA: 0x5C10894 Offset: 0x5C10894 VA: 0x5C10894
	private void LIDBIGGFGNO(BezierSlide KGLIPNBJMDB, Vector3 LNLJIBGJDAF, Vector3 OBMALDNKFHI, float DLPEBANOIEC) { }

	// RVA: 0x5C12794 Offset: 0x5C12794 VA: 0x5C12794
	private void BEIDJDAFJEM() { }

	// RVA: 0x5C12A84 Offset: 0x5C12A84 VA: 0x5C12A84
	private void GHEMABDNLHM() { }

	// RVA: 0x5C12D18 Offset: 0x5C12D18 VA: 0x5C12D18
	private float KEONLEHHBIP(float JFNNEFJACOK) { }

	// RVA: 0x5C130D4 Offset: 0x5C130D4 VA: 0x5C130D4
	private void BPAFFIIKCDH() { }

	// RVA: 0x5C12FB0 Offset: 0x5C12FB0 VA: 0x5C12FB0
	private void BJAAGCDGJNJ(Player.PPLLMJIMLLE NKJOEAFFPEM) { }

	// RVA: 0x5C1306C Offset: 0x5C1306C VA: 0x5C1306C
	private void GPJKGILINEP() { }

	// RVA: 0x5C122F8 Offset: 0x5C122F8 VA: 0x5C122F8
	public bool IsArcPathMoveDirClockwise() { }

	// RVA: 0x5C13710 Offset: 0x5C13710 VA: 0x5C13710
	private void NMHNIEPKLHI(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B7E600 Offset: 0x5B7E600 VA: 0x5B7E600
	private void IDKEPGGFGFP(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C149E8 Offset: 0x5C149E8 VA: 0x5C149E8
	private bool DPIPKPJKDFH(ArcGenerator AGMENCJBBJG, float JFADCIHPILL, float JFNNEFJACOK, float FKAGFEABOHD, bool FMDPKEMBJGE = false) { }

	// RVA: 0x5C13D8C Offset: 0x5C13D8C VA: 0x5C13D8C
	private bool NBIEKJKIEHB(BezierSlide KGLIPNBJMDB, float JFADCIHPILL, float JFNNEFJACOK, float FKAGFEABOHD, bool FMDPKEMBJGE = false) { }

	// RVA: 0x5B7E8A0 Offset: 0x5B7E8A0 VA: 0x5B7E8A0
	private void CFIDLNDMPBJ(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C144B4 Offset: 0x5C144B4 VA: 0x5C144B4
	private void HJHCJCOBFEP() { }

	// RVA: 0x5C1545C Offset: 0x5C1545C VA: 0x5C1545C
	private bool EFCCNBMPFBD(BezierSlide AGMENCJBBJG, float JFADCIHPILL, float JFNNEFJACOK, float FKAGFEABOHD) { }

	// RVA: 0x5C15B3C Offset: 0x5C15B3C VA: 0x5C15B3C
	private void ANELAAOMMCD() { }

	// RVA: 0x5C13D10 Offset: 0x5C13D10 VA: 0x5C13D10
	public void LocalFinishArcMove() { }

	// RVA: 0x5C15BB0 Offset: 0x5C15BB0 VA: 0x5C15BB0
	private void PAFIJIGBKJP() { }

	// RVA: 0x5C15D9C Offset: 0x5C15D9C VA: 0x5C15D9C
	private void GBGIJDNACHM() { }

	// RVA: 0x5C15E1C Offset: 0x5C15E1C VA: 0x5C15E1C
	public bool LocalCheckJumpToFinishArcMove() { }

	// RVA: 0x5C13C78 Offset: 0x5C13C78 VA: 0x5C13C78
	public void LocalMoveEndToFinishArcMove(Vector3 ILBGMILJKCB) { }

	// RVA: 0x5B03EE8 Offset: 0x5B03EE8 VA: 0x5B03EE8
	public void LocalGetOffSlide(Vector3 ILBGMILJKCB, bool EJMDADBFLLF = true) { }

	// RVA: 0x5C16140 Offset: 0x5C16140 VA: 0x5C16140
	public void LocalUseOffSlideBtn() { }

	// RVA: 0x5C165E0 Offset: 0x5C165E0 VA: 0x5C165E0
	public void LocalSwitchSlideMoveDir() { }

	// RVA: 0x5C16720 Offset: 0x5C16720 VA: 0x5C16720
	private void EPIKECHBDGM() { }

	// RVA: 0x5C1684C Offset: 0x5C1684C VA: 0x5C1684C
	private void PCMLDDLHJBB() { }

	// RVA: 0x5C16A98 Offset: 0x5C16A98 VA: 0x5C16A98
	private void KFLPFJDKNPN() { }

	// RVA: 0x5C13648 Offset: 0x5C13648 VA: 0x5C13648
	public void PlaySlideSpeedLowEffect() { }

	// RVA: 0x5C135A8 Offset: 0x5C135A8 VA: 0x5C135A8
	public void HideSlideSpeedLowEffect() { }

	// RVA: 0x5C16930 Offset: 0x5C16930 VA: 0x5C16930
	public void LocalPlaySlideSkateBoardEffect() { }

	// RVA: 0x5C134A4 Offset: 0x5C134A4 VA: 0x5C134A4
	public void ChangeSpeedUPState(bool KGEOEPIBGAK) { }

	// RVA: 0x5C13390 Offset: 0x5C13390 VA: 0x5C13390
	public void ChangeSpeedMaxState(bool PLLFPHNIAOI) { }

	// RVA: 0x5C16DFC Offset: 0x5C16DFC VA: 0x5C16DFC
	private void HPFJBAKPDGP() { }

	// RVA: 0x5C16F6C Offset: 0x5C16F6C VA: 0x5C16F6C
	private void ODBHKBONEIC() { }

	// RVA: 0x5C17080 Offset: 0x5C17080 VA: 0x5C17080
	private void LFHPFHFCCAC(bool EFOAPKBHKGO) { }

	// RVA: 0x5C16B58 Offset: 0x5C16B58 VA: 0x5C16B58
	private void MDCALMKMHLI(ResourceID BPKHAGEHPGH, Transform HJILECBGOBH) { }

	// RVA: 0x5C16D24 Offset: 0x5C16D24 VA: 0x5C16D24
	private void CHGOBCOJMGF(ResourceID BPKHAGEHPGH) { }

	// RVA: 0x5C17198 Offset: 0x5C17198 VA: 0x5C17198
	public void ClearSlidePlayerEffect() { }

	// RVA: 0x5C12C54 Offset: 0x5C12C54 VA: 0x5C12C54
	private void ANHECMFNBMG() { }

	// RVA: 0x5C15CD8 Offset: 0x5C15CD8 VA: 0x5C15CD8
	private void MHBEMBJCFMI() { }

	// RVA: 0x5C1478C Offset: 0x5C1478C VA: 0x5C1478C
	private void MLIPIKJGBLN() { }

	// RVA: 0x5C14930 Offset: 0x5C14930 VA: 0x5C14930
	private void IMIGHALIMLA() { }

	// RVA: 0x5C173E8 Offset: 0x5C173E8 VA: 0x5C173E8
	private void GLFDJKBPEJA() { }

	// RVA: 0x5B354CC Offset: 0x5B354CC VA: 0x5B354CC
	public void OnPlayerSlideVisibleChanged(bool PKDCMPPAHPC) { }

	// RVA: 0x5B46644 Offset: 0x5B46644 VA: 0x5B46644
	private void JIFGDJIBOCJ() { }

	// RVA: 0x5C1280C Offset: 0x5C1280C VA: 0x5C1280C
	private void NIOFNNBICKK(bool EFOAPKBHKGO) { }

	// RVA: 0x5B2A264 Offset: 0x5B2A264 VA: 0x5B2A264
	private void GIAEIHECMEA() { }

	// RVA: 0x5B3B99C Offset: 0x5B3B99C VA: 0x5B3B99C
	private void JEGPAMCOJMP() { }

	// RVA: 0x5B94618 Offset: 0x5B94618 VA: 0x5B94618
	public void PlayAssistantShot(ADBOJBDKONB OFMGKFJKMHN) { }

	[IDTag(0)]
	// RVA: 0x5B94690 Offset: 0x5B94690 VA: 0x5B94690
	public void ShowEventTriggerMark(BIFGGDCGIEN GFAOCOBNOCB) { }

	// RVA: 0x5B47738 Offset: 0x5B47738 VA: 0x5B47738
	public void ClearEventTriggerMark(BIFGGDCGIEN GFAOCOBNOCB) { }

	[IDTag(1)]
	// RVA: 0x5C1758C Offset: 0x5C1758C VA: 0x5C1758C
	public void ShowEventTriggerMark(BIFGGDCGIEN GFAOCOBNOCB, Vector3 DDJNJHKNOED) { }

	// RVA: 0x5C17650 Offset: 0x5C17650 VA: 0x5C17650
	public void FlashEventTriggerMark(BIFGGDCGIEN GFAOCOBNOCB) { }

	// RVA: 0x5C176C8 Offset: 0x5C176C8 VA: 0x5C176C8
	public void SendTeamParachutePOIChat(Vector3 FIHLDNJNNJJ) { }

	// RVA: 0x5C17778 Offset: 0x5C17778 VA: 0x5C17778
	public string GetTeamParachuteMarkPOI_ID(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x5C1785C Offset: 0x5C1785C VA: 0x5C1785C
	public void ShowAssistantMarkItem(IFACBAGHDAE JIPDMJFEHOD, uint NOHEGLFLEKF, string HIBJPNDELFJ, uint CGFMLLCHLMK, Vector3 DDJNJHKNOED, bool KLOBFJPLPDG = true) { }

	// RVA: 0x5C17A50 Offset: 0x5C17A50 VA: 0x5C17A50
	public void ChangeRemoveSelfMarkEntityTime(float JFNNEFJACOK) { }

	// RVA: 0x5C17AE0 Offset: 0x5C17AE0 VA: 0x5C17AE0
	public void ResetPosMarkRemoveDelayCall() { }

	// RVA: 0x5BE9D40 Offset: 0x5BE9D40 VA: 0x5BE9D40
	public void ShowAssistantMarkForMapMark(Vector3 DDJNJHKNOED, uint IKJNKONLHGM, uint IAGEEKEDKIC, bool ODNKMCBFGGA = true, bool KLOBFJPLPDG = true) { }

	// RVA: 0x5C17B4C Offset: 0x5C17B4C VA: 0x5C17B4C
	public EKNIICALKFA GetCachedMarkEntityRequestExParam() { }

	// RVA: 0x5C17C20 Offset: 0x5C17C20 VA: 0x5C17C20
	public void RequestMarkEntity(IFACBAGHDAE JIPDMJFEHOD, uint NOHEGLFLEKF, uint CGFMLLCHLMK, Vector3 DDJNJHKNOED, bool ODNKMCBFGGA = true, bool KLOBFJPLPDG = true, EKNIICALKFA PFDFJPEJLFL, bool EAPEIMANEMK = true, bool NPFBDFNHEFM = false) { }

	// RVA: 0x5C17D70 Offset: 0x5C17D70 VA: 0x5C17D70
	public void TryRemoveAssistantMark(IFACBAGHDAE JIPDMJFEHOD, uint NOHEGLFLEKF, uint CGFMLLCHLMK) { }

	// RVA: 0x5C17EE4 Offset: 0x5C17EE4 VA: 0x5C17EE4
	public bool CheckAssistantMarkId(IFACBAGHDAE JIPDMJFEHOD, uint NOHEGLFLEKF) { }

	// RVA: 0x5C17F80 Offset: 0x5C17F80 VA: 0x5C17F80
	public bool CheckAssistantMarkObjectId(IFACBAGHDAE JIPDMJFEHOD, uint NOHEGLFLEKF, uint CGFMLLCHLMK) { }

	// RVA: 0x5C18028 Offset: 0x5C18028 VA: 0x5C18028
	public bool CheckMarkItemInfo(IFACBAGHDAE JIPDMJFEHOD, uint NOHEGLFLEKF, uint CGFMLLCHLMK) { }

	// RVA: 0x5C180C8 Offset: 0x5C180C8 VA: 0x5C180C8
	public void ClearMarkItemCacheInfo() { }

	// RVA: 0x5C18134 Offset: 0x5C18134 VA: 0x5C18134
	public void RemoveAssistantMark(HMGPJFPFGNN MGLNGCPFCNP, IFACBAGHDAE JIPDMJFEHOD, uint NOHEGLFLEKF, uint CGFMLLCHLMK) { }

	[IDTag(0)]
	// RVA: 0x5C18210 Offset: 0x5C18210 VA: 0x5C18210
	public void RequestAssistantShot(ADBOJBDKONB CCPDHPAMCKG) { }

	[IDTag(1)]
	// RVA: 0x5C18290 Offset: 0x5C18290 VA: 0x5C18290
	public void RequestAssistantShot(ADBOJBDKONB CCPDHPAMCKG, BIFGGDCGIEN DNDEDAHDBKF) { }

	[IDTag(2)]
	// RVA: 0x5C1832C Offset: 0x5C1832C VA: 0x5C1832C
	public void RequestAssistantShot(ADBOJBDKONB CCPDHPAMCKG, BIFGGDCGIEN DNDEDAHDBKF, Vector3 GJNGBNPOJEG) { }

	// RVA: 0x5C1840C Offset: 0x5C1840C VA: 0x5C1840C
	private Player JLIIILAPFNF() { }

	// RVA: 0x5C184E0 Offset: 0x5C184E0 VA: 0x5C184E0
	private Quaternion HGJCFFHPCNJ() { }

	[IDTag(1)]
	// RVA: 0x5C187B8 Offset: 0x5C187B8 VA: 0x5C187B8
	public void RaycastCheckForItemMark(uint INOLKHCMLNA, ref BaseLevelObject APPMHAHFPBG, ref Vector3 MBPOJCNGHAP) { }

	[IDTag(0)]
	// RVA: 0x5C18F38 Offset: 0x5C18F38 VA: 0x5C18F38
	public void RaycastCheckForItemMark(uint INOLKHCMLNA, ref PBJNFPCLIJA APPMHAHFPBG, ref Vector3 MBPOJCNGHAP) { }

	[IDTag(0)]
	// RVA: 0x5C195A8 Offset: 0x5C195A8 VA: 0x5C195A8
	public void RaycastCheckForItemMarkWithScreenPos(uint INOLKHCMLNA, Vector3 KBCGOIADFAF, ref BaseLevelObject APPMHAHFPBG, ref Vector3 MBPOJCNGHAP) { }

	[IDTag(1)]
	// RVA: 0x5C19A68 Offset: 0x5C19A68 VA: 0x5C19A68
	public void RaycastCheckForItemMarkWithScreenPos(uint INOLKHCMLNA, Vector3 KBCGOIADFAF, ref PBJNFPCLIJA APPMHAHFPBG, ref Vector3 MBPOJCNGHAP) { }

	// RVA: 0x5C18D9C Offset: 0x5C18D9C VA: 0x5C18D9C
	private bool JFLLCOIJPCO() { }

	// RVA: 0x5C19EE0 Offset: 0x5C19EE0 VA: 0x5C19EE0
	public bool CheckContainerSame(uint MPIIELGIFEE) { }

	// RVA: 0x5C19F60 Offset: 0x5C19F60 VA: 0x5C19F60
	public float GetMarkItemLastUseTime() { }

	// RVA: 0x5B4B5B8 Offset: 0x5B4B5B8 VA: 0x5B4B5B8
	public bool IsVehicleWeaponCanFire() { }

	// RVA: 0x5C19FD8 Offset: 0x5C19FD8 VA: 0x5C19FD8
	public void ShowLocalTeammateKnockDownTriggerMark() { }

	// RVA: 0x5C1A0C4 Offset: 0x5C1A0C4 VA: 0x5C1A0C4
	public void RemoveCurrentPlayerMarkEntityShow() { }

	// RVA: 0x5C1A138 Offset: 0x5C1A138 VA: 0x5C1A138
	public bool CheckCanRecoverTeamGoalPin() { }

	// RVA: 0x5C1A1A4 Offset: 0x5C1A1A4 VA: 0x5C1A1A4
	public string GetPlayerNickName(ref bool FDACNEFCKPA) { }

	// RVA: 0x5C1A31C Offset: 0x5C1A31C VA: 0x5C1A31C
	public uint PlaySpecialCharacterVoice(ResourceID MGLNGCPFCNP) { }

	// RVA: 0x5BA1800 Offset: 0x5BA1800 VA: 0x5BA1800
	public GameObject PlayAshot(ResourceID MGLNGCPFCNP, bool ACKPKHJGMAJ = true, float MPILFDEDJMJ = 1, ResourceID OLOGEMJJAKN, bool MFLHHLBHNNK = false, EAudioEngineType OECKPODNOPI = 0, bool CBPOAGBGNEF = false, bool PLHELKDGBBB = false, int EAMCBMDMJNB = -1, bool IMBOPABBACA = false, bool BLHDMLFDDEL = false) { }

	// RVA: 0x5C1A71C Offset: 0x5C1A71C VA: 0x5C1A71C
	public uint PlayAshotWithPlayingID(ResourceID MGLNGCPFCNP, float MPILFDEDJMJ, bool CBPOAGBGNEF = false) { }

	// RVA: 0x5C1A640 Offset: 0x5C1A640 VA: 0x5C1A640
	private bool DNPPOCAJNPB() { }

	// RVA: 0x5C1AA04 Offset: 0x5C1AA04 VA: 0x5C1AA04
	public bool CanPlaySwimSound() { }

	// RVA: 0x5C1AACC Offset: 0x5C1AACC VA: 0x5C1AACC
	public bool IsSceneEditFreeCameraHiddenPlayer() { }

	// RVA: 0x5C1A510 Offset: 0x5C1A510 VA: 0x5C1A510
	private void IKEKFBALNNN(ref int EAMCBMDMJNB) { }

	// RVA: 0x5BA506C Offset: 0x5BA506C VA: 0x5BA506C
	public void PlayAirlineBackgroundSounds() { }

	// RVA: 0x5B43C0C Offset: 0x5B43C0C VA: 0x5B43C0C
	public void StopAirlineBackgroundSounds() { }

	// RVA: 0x5C1AC30 Offset: 0x5C1AC30 VA: 0x5C1AC30
	public void PlayAirlineEngineSound() { }

	// RVA: 0x5BA23A4 Offset: 0x5BA23A4 VA: 0x5BA23A4
	private void MPADNHKKHKO() { }

	// RVA: 0x5BAF0F8 Offset: 0x5BAF0F8 VA: 0x5BAF0F8
	private void CLIHPEAHGDG() { }

	// RVA: 0x5C1AF04 Offset: 0x5C1AF04 VA: 0x5C1AF04
	public void OnSkySurfingSpeedChanged(bool ANHIECPEDDN) { }

	// RVA: 0x5B20B7C Offset: 0x5B20B7C VA: 0x5B20B7C
	public void PlaySkyDashingSound() { }

	// RVA: 0x5BAEB08 Offset: 0x5BAEB08 VA: 0x5BAEB08
	public void PlaySkyDivingOnSound() { }

	// RVA: 0x5BAEDD8 Offset: 0x5BAEDD8 VA: 0x5BAEDD8
	private void INMNJKJHNNP() { }

	// RVA: 0x5C1B4B4 Offset: 0x5C1B4B4 VA: 0x5C1B4B4
	private void EJBNBJFDGNB(float KJFCIJHFHHM) { }

	// RVA: 0x5BB0DD4 Offset: 0x5BB0DD4 VA: 0x5BB0DD4
	private void CBJPHEHFCPK() { }

	// RVA: 0x5BB00D4 Offset: 0x5BB00D4 VA: 0x5BB00D4
	public void PlaySelfParachutingSound(bool LEBBBNJAFAB) { }

	// RVA: 0x5BAF900 Offset: 0x5BAF900 VA: 0x5BAF900
	public void PlayTeamParachutingSound() { }

	// RVA: 0x5C1B5A0 Offset: 0x5C1B5A0 VA: 0x5C1B5A0
	protected void KGHCEBAGMPK(float KJFCIJHFHHM) { }

	// RVA: 0x5BAE73C Offset: 0x5BAE73C VA: 0x5BAE73C
	private void NDJIPMCFKOE(bool IGKBLMELPKA) { }

	// RVA: 0x5BAE228 Offset: 0x5BAE228 VA: 0x5BAE228
	private bool HCAODNGJHAE() { }

	// RVA: 0x5C1B2B4 Offset: 0x5C1B2B4 VA: 0x5C1B2B4
	private void ILCHJMEMMJC(bool IKONOEHAFEO, bool GMPCJPFPIPC = false) { }

	// RVA: 0x5C1AFE4 Offset: 0x5C1AFE4 VA: 0x5C1AFE4
	private void LCFLIJLOKPK(bool JCKIKAHHPBD) { }

	// RVA: 0x5BAA230 Offset: 0x5BAA230 VA: 0x5BAA230
	private void FJCMAIGFLBK() { }

	// RVA: 0x5C1B6A8 Offset: 0x5C1B6A8 VA: 0x5C1B6A8
	private void KKKMANDFNGF() { }

	// RVA: 0x5BACF24 Offset: 0x5BACF24 VA: 0x5BACF24
	private bool BMMLIJLFBKO(out FlightData HNPDCHFPCOD) { }

	[IDTag(0)]
	// RVA: 0x5C1B8E8 Offset: 0x5C1B8E8 VA: 0x5C1B8E8
	private void GIGGODCHHFB(ResourceID IPDPHALMLEE) { }

	[IDTag(1)]
	// RVA: 0x5C1BA4C Offset: 0x5C1BA4C VA: 0x5C1BA4C
	private void GIGGODCHHFB(FlightData BFHDAPFDCNC) { }

	[IDTag(2)]
	// RVA: 0x5BA5360 Offset: 0x5BA5360 VA: 0x5BA5360
	private void GIGGODCHHFB() { }

	// RVA: 0x5BAD1F8 Offset: 0x5BAD1F8 VA: 0x5BAD1F8
	private void BIKHGPNGHFF(bool OOIPMPEKJNE) { }

	// RVA: 0x5C1AD88 Offset: 0x5C1AD88 VA: 0x5C1AD88
	private void MMOJKFNNNBO(ResourceID GAJKJDCJLJL) { }

	// RVA: 0x5B3BE48 Offset: 0x5B3BE48 VA: 0x5B3BE48
	private void IJOEMEKKLOH() { }

	// RVA: 0x5B2DEA8 Offset: 0x5B2DEA8 VA: 0x5B2DEA8
	private void NPLCDDPDIJL() { }

	// RVA: 0x5B2DD10 Offset: 0x5B2DD10 VA: 0x5B2DD10
	public void StopFlightBackgroundSounds(bool OOIPMPEKJNE, bool JFDKFNBMFFE = true) { }

	// RVA: 0x5B2B444 Offset: 0x5B2B444 VA: 0x5B2B444
	private void DOHBHAAGNEN(bool JFDKFNBMFFE = true) { }

	// RVA: 0x5BA67C8 Offset: 0x5BA67C8 VA: 0x5BA67C8
	private void EECAKPGEFHN() { }

	// RVA: 0x5B2DBA4 Offset: 0x5B2DBA4 VA: 0x5B2DBA4
	private void MHIBLJMOMMN() { }

	// RVA: 0x5C1BAC0 Offset: 0x5C1BAC0 VA: 0x5C1BAC0
	public void OnSpectatorTargetExit(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x5C1BC2C Offset: 0x5C1BC2C VA: 0x5C1BC2C
	public void OnSpectatorTargetEnter(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x5BE27A8 Offset: 0x5BE27A8 VA: 0x5BE27A8
	private void AKKNKPJJEIJ() { }

	// RVA: 0x5BDD424 Offset: 0x5BDD424 VA: 0x5BDD424
	private bool MGLJIJNPGGI(EmoteData LNFHMMNAAPL) { }

	// RVA: 0x5C1BD94 Offset: 0x5C1BD94 VA: 0x5C1BD94
	public void StartSearchWithReEnter() { }

	// RVA: 0x5C1C01C Offset: 0x5C1C01C VA: 0x5C1C01C
	public void StartSearch(MGJHHNGIBEI NFGODEOKJDM, bool CAEGAAADOBD = false) { }

	// RVA: 0x5C1C5DC Offset: 0x5C1C5DC VA: 0x5C1C5DC
	private bool EIMMBMCBFKI(MGJHHNGIBEI NFGODEOKJDM) { }

	// RVA: 0x5C1C760 Offset: 0x5C1C760 VA: 0x5C1C760
	public bool NeedCloseBySettingMode() { }

	// RVA: 0x5C1C830 Offset: 0x5C1C830 VA: 0x5C1C830
	private bool DDCKAHBFCDJ() { }

	// RVA: 0x5C1C914 Offset: 0x5C1C914 VA: 0x5C1C914
	public void OnSearchOnce() { }

	// RVA: 0x5C1DA68 Offset: 0x5C1DA68 VA: 0x5C1DA68
	private void EDLFPBBOILE() { }

	// RVA: 0x5C1D954 Offset: 0x5C1D954 VA: 0x5C1D954
	private bool AEKJIMAIPPM(int FGMDDBFIEHG, BJIJPAFGAEG FCDDPCCOCED) { }

	// RVA: 0x5C1D36C Offset: 0x5C1D36C VA: 0x5C1D36C
	private bool PFLADNDOJHN(uint BIMIIANNFND) { }

	// RVA: 0x5C1DA08 Offset: 0x5C1DA08 VA: 0x5C1DA08
	public void SetSkipOnceItemId(uint BIMIIANNFND) { }

	// RVA: 0x5C1D63C Offset: 0x5C1D63C VA: 0x5C1D63C
	private int JPDNBDHHMAL(EKGCLNDJDMO HLHGJNCNBHP, AutoSearchItemDataIDNum NADALCAILHF) { }

	// RVA: 0x5C1BF68 Offset: 0x5C1BF68 VA: 0x5C1BF68
	public void SetStopByPlayer(bool KCBAANKPPNN) { }

	// RVA: 0x5B43FDC Offset: 0x5B43FDC VA: 0x5B43FDC
	public void StopSearch(bool KCBAANKPPNN = false) { }

	// RVA: 0x5C1D3D8 Offset: 0x5C1D3D8 VA: 0x5C1D3D8
	private void NNHHJILPLJC(IEBLHLIIIDL LHFEFLMAIPM, uint BIMIIANNFND, Vector3 FEDBGNPNDHN, uint CHKNJEHEIIM, uint MPIIELGIFEE) { }

	// RVA: 0x5C1DE38 Offset: 0x5C1DE38 VA: 0x5C1DE38
	private void PDKJBCIOPGP(IEBLHLIIIDL LHFEFLMAIPM, uint BIMIIANNFND, Vector3 FEDBGNPNDHN, uint CHKNJEHEIIM, uint MPIIELGIFEE) { }

	// RVA: 0x5C1DFF0 Offset: 0x5C1DFF0 VA: 0x5C1DFF0
	public bool get_IsAutoSearching() { }

	[CompilerGenerated]
	// RVA: 0x5C1E058 Offset: 0x5C1E058 VA: 0x5C1E058
	public EAvatarModelIngameType get_AvatarTransformSourceModelType() { }

	[CompilerGenerated]
	// RVA: 0x5C1E060 Offset: 0x5C1E060 VA: 0x5C1E060
	private void JONHPMPGEAN(EAvatarModelIngameType JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C1E068 Offset: 0x5C1E068 VA: 0x5C1E068
	public EAvatarModelIngameType get_AvatarTransformTargetModelType() { }

	[CompilerGenerated]
	// RVA: 0x5C1E070 Offset: 0x5C1E070 VA: 0x5C1E070
	private void JCLHFILNNPJ(EAvatarModelIngameType JMBIHKHIHFF) { }

	// RVA: 0x5C1E078 Offset: 0x5C1E078 VA: 0x5C1E078
	public void MarkTransformTransition(EAvatarModelIngameType ABOIEBPGOPA, EAvatarModelIngameType CCPIDIPIAJB) { }

	// RVA: 0x5C1E0F0 Offset: 0x5C1E0F0 VA: 0x5C1E0F0
	public EAvatarModelIngameType get_AvatarModelType() { }

	// RVA: 0x5C1E148 Offset: 0x5C1E148 VA: 0x5C1E148
	public AvatarTransformData get_AvaterTransformingData() { }

	// RVA: 0x5C1E200 Offset: 0x5C1E200 VA: 0x5C1E200
	public bool get_AvatarTransformerRowIsFemale() { }

	// RVA: 0x5C1E2DC Offset: 0x5C1E2DC VA: 0x5C1E2DC
	public SkinnedMeshRenderer[] GetAvatarTransformRenderers() { }

	// RVA: 0x5C1E3B8 Offset: 0x5C1E3B8 VA: 0x5C1E3B8
	public void MakeTransformEffectVisible(bool GCDNEOOIDCF) { }

	[CompilerGenerated]
	// RVA: 0x5C1E4AC Offset: 0x5C1E4AC VA: 0x5C1E4AC
	public uint get_TransformerID() { }

	[CompilerGenerated]
	// RVA: 0x5C1E4B4 Offset: 0x5C1E4B4 VA: 0x5C1E4B4
	private void CEPPODONGKD(uint JMBIHKHIHFF) { }

	// RVA: 0x5B71618 Offset: 0x5B71618 VA: 0x5B71618
	public bool IsPlayingTransformAnim() { }

	// RVA: 0x5C1E4BC Offset: 0x5C1E4BC VA: 0x5C1E4BC
	public void MarkTransformAnimPlaying(ResourceID EGAHPBKFIEN) { }

	// RVA: 0x5C1E524 Offset: 0x5C1E524 VA: 0x5C1E524
	public void PlayTransformer(uint EHPFPGALJPM, Action<bool> PKDILIFGKIM, EAvatarModelIngameType EDPCPMOEDOO = 0) { }

	// RVA: 0x5C1E840 Offset: 0x5C1E840 VA: 0x5C1E840
	private void DHGENJKFBEN(Action<bool> PKDILIFGKIM) { }

	// RVA: 0x5C1EDE4 Offset: 0x5C1EDE4 VA: 0x5C1EDE4
	private void PMNIDEODHAF(Action<bool> PKDILIFGKIM) { }

	// RVA: 0x5C1F388 Offset: 0x5C1F388 VA: 0x5C1F388
	private void OFJFLDMAOAG(Action<bool> PKDILIFGKIM, EAvatarModelIngameType OLLIFILGCDJ = 1) { }

	// RVA: 0x5C1F900 Offset: 0x5C1F900 VA: 0x5C1F900
	private bool GOEGJGLNMBP() { }

	// RVA: 0x5C1FAD4 Offset: 0x5C1FAD4 VA: 0x5C1FAD4
	private void ACEDEHNOKFK(TransformData JPDPCHLPLKM, bool FBAPNBIODFJ) { }

	// RVA: 0x5C00954 Offset: 0x5C00954 VA: 0x5C00954
	public void TryCacheTransformCollection() { }

	// RVA: 0x5C00D78 Offset: 0x5C00D78 VA: 0x5C00D78
	public void TryCacheTransformCollection3P() { }

	// RVA: 0x5C20B68 Offset: 0x5C20B68 VA: 0x5C20B68 Slot: 329
	public virtual bool CanAvatarTransform() { }

	// RVA: 0x5C20BC0 Offset: 0x5C20BC0 VA: 0x5C20BC0
	public void TrySwitchToAvatarTransformer(uint DACLCHIKPMD, uint OFHPBINJCKI) { }

	// RVA: 0x5C21894 Offset: 0x5C21894 VA: 0x5C21894
	public void OnLoadAvatarTransfromerOver(GameObject BIDKJNLKBJB, bool AEGOOEDOGBM) { }

	// RVA: 0x5C213CC Offset: 0x5C213CC VA: 0x5C213CC
	private void HPIPDPCAIJL(AvatarTransformData BAEEFHFKOJL, ResourceID OCFCMKPKFDJ, GameObject BIDKJNLKBJB) { }

	// RVA: 0x5B236F0 Offset: 0x5B236F0 VA: 0x5B236F0
	public void QuitAvatarTransformer(bool LHGPOBFDHDN = false) { }

	// RVA: 0x5C22B10 Offset: 0x5C22B10 VA: 0x5C22B10
	public void RebindAnimStatusWhenUGCAvatarChanged() { }

	// RVA: 0x5C215EC Offset: 0x5C215EC VA: 0x5C215EC
	private void LAGLBBGIGBM(AvatarTransformData BAEEFHFKOJL, GameObject BIDKJNLKBJB) { }

	// RVA: 0x5C22800 Offset: 0x5C22800 VA: 0x5C22800
	private void HKMOMHNMKNP() { }

	// RVA: 0x5C228D0 Offset: 0x5C228D0 VA: 0x5C228D0
	public void RebindWeaponAnimController() { }

	// RVA: 0x5C21084 Offset: 0x5C21084 VA: 0x5C21084
	public bool canShowAvatarTransform(AvatarTransformData BHALEMFNGJN) { }

	// RVA: 0x5BEEB0C Offset: 0x5BEEB0C VA: 0x5BEEB0C
	private void OJBAGOODBNH() { }

	// RVA: 0x5C22D68 Offset: 0x5C22D68 VA: 0x5C22D68 Slot: 330
	public virtual void OnTransformerChanged(Transform GKLCKGBNGHN) { }

	// RVA: 0x5C22F0C Offset: 0x5C22F0C VA: 0x5C22F0C
	private void HLINDEMHKDI() { }

	// RVA: 0x5BB52BC Offset: 0x5BB52BC VA: 0x5BB52BC
	private void LLFLIBCIKCG() { }

	// RVA: 0x5C22AA4 Offset: 0x5C22AA4 VA: 0x5C22AA4
	private bool NIPIAGIAFMH() { }

	// RVA: 0x5BB4EA0 Offset: 0x5BB4EA0 VA: 0x5BB4EA0
	public bool IsInBigHeadScale() { }

	// RVA: 0x5C23430 Offset: 0x5C23430 VA: 0x5C23430
	public float GetBigHeadScale() { }

	// RVA: 0x5C23504 Offset: 0x5C23504 VA: 0x5C23504
	public bool ApplyBigHeadScalePreHangLateUpdate() { }

	// RVA: 0x5C23290 Offset: 0x5C23290 VA: 0x5C23290
	private PlayerBigHeadPreHangUpdater HOGNJMLDHNF() { }

	// RVA: 0x5C2361C Offset: 0x5C2361C VA: 0x5C2361C
	public void RegisterLocalPlayerBTFishTailCallback(Action<int> PKDILIFGKIM) { }

	// RVA: 0x5C23690 Offset: 0x5C23690 VA: 0x5C23690
	public void UnregisterBTFishTailCallback() { }

	// RVA: 0x5C236FC Offset: 0x5C236FC VA: 0x5C236FC
	public void RegisterLocalPlayerJSGPVengefulSoulTailCallback(Action<int> PKDILIFGKIM) { }

	// RVA: 0x5C23768 Offset: 0x5C23768 VA: 0x5C23768
	public void UnregisterJSGPVengefulSoulTailCallback() { }

	// RVA: 0x5B73630 Offset: 0x5B73630 VA: 0x5B73630
	public void UpdateLocalFishTail(bool PFIPDOMIBOO) { }

	// RVA: 0x5C237D4 Offset: 0x5C237D4 VA: 0x5C237D4
	public bool CanFishing() { }

	// RVA: 0x5BC6440 Offset: 0x5BC6440 VA: 0x5BC6440
	public void SetFishSlientTime() { }

	// RVA: 0x5C239D4 Offset: 0x5C239D4 VA: 0x5C239D4
	public bool InIsSimFishSlient() { }

	// RVA: 0x5BC64F8 Offset: 0x5BC64F8 VA: 0x5BC64F8
	public void SetVengefulSoulSlientTime() { }

	// RVA: 0x5C23A44 Offset: 0x5C23A44 VA: 0x5C23A44
	public bool InIsSimVengefulSoulSlient() { }

	// RVA: 0x5C23AAC Offset: 0x5C23AAC VA: 0x5C23AAC
	public void PlayBTFishingPoolAnimation(bool MMIFKFMIBIK, Vector3 ENGPMANLEAP) { }

	[IteratorStateMachine]
	// RVA: 0x5C23E90 Offset: 0x5C23E90 VA: 0x5C23E90
	private IEnumerator CCJIBGLDNCC(Vector3 ENGPMANLEAP) { }

	// RVA: 0x5C24118 Offset: 0x5C24118 VA: 0x5C24118
	public void PlayBTFishingPoolEndAnimation(uint IMIKJCMAEEJ, bool GABHPMEFCMB) { }

	// RVA: 0x5C24558 Offset: 0x5C24558 VA: 0x5C24558
	private void GBJIABIAMHN(uint IMIKJCMAEEJ) { }

	// RVA: 0x5C243FC Offset: 0x5C243FC VA: 0x5C243FC
	private void BNHONGOKFAC() { }

	// RVA: 0x5C249D8 Offset: 0x5C249D8 VA: 0x5C249D8
	private void FCLKALKGDDP(uint CPCIOAEIGEH, ResourceID IJNPKCNDFGJ, GameObject NKIMHOHELFB) { }

	// RVA: 0x5B720D0 Offset: 0x5B720D0 VA: 0x5B720D0
	private void JMIMBDLIOAA() { }

	// RVA: 0x5C24778 Offset: 0x5C24778 VA: 0x5C24778
	private void DCGKOFMAJOJ(bool EFOAPKBHKGO, uint IMIKJCMAEEJ) { }

	// RVA: 0x5C23F74 Offset: 0x5C23F74 VA: 0x5C23F74
	public void ShowFishingRods(bool EFOAPKBHKGO) { }

	// RVA: 0x5C24CC8 Offset: 0x5C24CC8 VA: 0x5C24CC8
	private void GJPAMBPCIMB(uint CPCIOAEIGEH, ResourceID IJNPKCNDFGJ, GameObject NKIMHOHELFB) { }

	// RVA: 0x5C24FB8 Offset: 0x5C24FB8 VA: 0x5C24FB8
	private void GENLBEADIMC(uint CPCIOAEIGEH, ResourceID IJNPKCNDFGJ, GameObject NKIMHOHELFB) { }

	// RVA: 0x5B719C8 Offset: 0x5B719C8 VA: 0x5B719C8
	public bool IsBTFishingPooling() { }

	// RVA: 0x5C25234 Offset: 0x5C25234 VA: 0x5C25234
	public void UpdateFishingRemaining(uint FKKOPLCLBHD, byte LFAJLCHLFLB) { }

	// RVA: 0x5C25314 Offset: 0x5C25314 VA: 0x5C25314
	public byte GetFishingRemaining(uint FKKOPLCLBHD) { }

	// RVA: 0x5C253E8 Offset: 0x5C253E8 VA: 0x5C253E8
	public void PlayBTBubbleAccelerateAnimation(bool MMIFKFMIBIK, Vector3 ENGPMANLEAP) { }

	[IteratorStateMachine]
	// RVA: 0x5C256BC Offset: 0x5C256BC VA: 0x5C256BC
	private IEnumerator EAOGDCDDMJE(Vector3 ENGPMANLEAP) { }

	// RVA: 0x5B721DC Offset: 0x5B721DC VA: 0x5B721DC
	public void PlayBubbleAccelerateEffect(bool EFOAPKBHKGO) { }

	// RVA: 0x5C257A0 Offset: 0x5C257A0 VA: 0x5C257A0
	private void KPPKFPNFBKN(float AFLOKFJINHC, float PJNPMDCNNCA) { }

	// RVA: 0x5C25880 Offset: 0x5C25880 VA: 0x5C25880
	public void OnLocalPlayerFinishedBubbleAccelerate() { }

	// RVA: 0x5C25970 Offset: 0x5C25970 VA: 0x5C25970
	public float GetBTBubbleCDTime() { }

	// RVA: 0x5C25A14 Offset: 0x5C25A14 VA: 0x5C25A14
	public float GetBTBubbleCDEndTime() { }

	// RVA: 0x5C25A74 Offset: 0x5C25A74 VA: 0x5C25A74
	public bool CheckCanAccelerateBubble() { }

	// RVA: 0x5C25B64 Offset: 0x5C25B64 VA: 0x5C25B64
	public void SetBTTeleportState(List<Vector3> AFBLPPIDLBP, float HOBIAEEIOPJ) { }

	// RVA: 0x5C25D88 Offset: 0x5C25D88 VA: 0x5C25D88
	public Vector3 GetTeleportVelocity(float DKONFKCJICJ) { }

	// RVA: 0x5C26020 Offset: 0x5C26020 VA: 0x5C26020
	public bool IsInBTTeleportPose() { }

	// RVA: 0x5B2BAC4 Offset: 0x5B2BAC4 VA: 0x5B2BAC4
	private void JFKLMLGGLLI() { }

	[IDTag(2)]
	// RVA: 0x5C260B4 Offset: 0x5C260B4 VA: 0x5C260B4 Slot: 29
	public override ITransformNode GetTransformNode(string AJMECPJJKMB) { }

	// RVA: 0x5C26128 Offset: 0x5C26128 VA: 0x5C26128
	public bool HasBoneNodeAdapter() { }

	[IDTag(1)]
	// RVA: 0x5B3C1B8 Offset: 0x5B3C1B8 VA: 0x5B3C1B8
	public void GetTransformNode(Dictionary<string, Action<Player.ADMNGLOGIDL>> EFJAFCHJHCE) { }

	[IDTag(0)]
	// RVA: 0x5B3C12C Offset: 0x5B3C12C VA: 0x5B3C12C
	public void GetTransformNode(List<string> CCBFLALBFCO, Dictionary<string, Player.ADMNGLOGIDL> FMIGLIIMPCH) { }

	[CompilerGenerated]
	// RVA: 0x5C26188 Offset: 0x5C26188 VA: 0x5C26188
	public PVEEnergyBallManager get_MyPVEEnergyBallManager() { }

	[CompilerGenerated]
	// RVA: 0x5C26190 Offset: 0x5C26190 VA: 0x5C26190
	public void set_MyPVEEnergyBallManager(PVEEnergyBallManager JMBIHKHIHFF) { }

	// RVA: 0x5BDACF4 Offset: 0x5BDACF4 VA: 0x5BDACF4
	private void GMJFJFAHIDI(OKPIHDBPENE EAGECFPGCCI, EKPHLHBPONG KFOEJHAPMJO) { }

	// RVA: 0x5BDAE9C Offset: 0x5BDAE9C VA: 0x5BDAE9C
	private void LCJDLOPLDMA(OKPIHDBPENE EAGECFPGCCI, EKPHLHBPONG KFOEJHAPMJO) { }

	// RVA: 0x5BDB054 Offset: 0x5BDB054 VA: 0x5BDB054
	private void BELGPONICAJ(OKPIHDBPENE EAGECFPGCCI, EKPHLHBPONG KFOEJHAPMJO) { }

	// RVA: 0x5BDB1D8 Offset: 0x5BDB1D8 VA: 0x5BDB1D8
	private void OCJKPOPLFFD(OKPIHDBPENE EAGECFPGCCI, EKPHLHBPONG KFOEJHAPMJO) { }

	// RVA: 0x5BDBB74 Offset: 0x5BDBB74 VA: 0x5BDBB74
	private void LLALGAKFJPI(OKPIHDBPENE EAGECFPGCCI, EKPHLHBPONG KFOEJHAPMJO) { }

	// RVA: 0x5C261A0 Offset: 0x5C261A0 VA: 0x5C261A0
	public Dictionary<uint, Player.JFGHMAMCHDI> TryGetActiveBuffs() { }

	// RVA: 0x5BE2240 Offset: 0x5BE2240 VA: 0x5BE2240
	public void ClearActiveBuffsCache() { }

	// RVA: 0x5BDA2A8 Offset: 0x5BDA2A8 VA: 0x5BDA2A8
	private void COBEEODKDNN(uint BGMKJILDAGD, byte HJEKCGFFEAF, float JLBEDNBBLOC) { }

	// RVA: 0x5B89150 Offset: 0x5B89150 VA: 0x5B89150
	private void JGGNJFNLGJO() { }

	// RVA: 0x5C26280 Offset: 0x5C26280 VA: 0x5C26280
	public void SyncOwnedDebuffInfo(List<FEEGBPACIOI> DDNHCJJIMDB) { }

	// RVA: 0x5BDC3E0 Offset: 0x5BDC3E0 VA: 0x5BDC3E0
	private void PGEAHHEEICO(OKPIHDBPENE EAGECFPGCCI) { }

	// RVA: 0x5BD9DBC Offset: 0x5BD9DBC VA: 0x5BD9DBC
	private void PMBLMHAOCLJ(EKPHLHBPONG KFOEJHAPMJO, OKPIHDBPENE EAGECFPGCCI) { }

	// RVA: 0x5C2697C Offset: 0x5C2697C VA: 0x5C2697C
	public Player get_CarriedByPlayer() { }

	// RVA: 0x5C269D4 Offset: 0x5C269D4 VA: 0x5C269D4
	public Player get_CarryingPlayer() { }

	// RVA: 0x5B3E9EC Offset: 0x5B3E9EC VA: 0x5B3E9EC
	public bool get_IsBeingCarried() { }

	// RVA: 0x5C26A34 Offset: 0x5C26A34 VA: 0x5C26A34
	public bool get_HasCarryTarget() { }

	// RVA: 0x5BFCCD4 Offset: 0x5BFCCD4 VA: 0x5BFCCD4
	public bool get_IsInCarryBattle() { }

	// RVA: 0x5C26AE8 Offset: 0x5C26AE8 VA: 0x5C26AE8
	public Player get_CarryBattlePartner() { }

	// RVA: 0x5B88320 Offset: 0x5B88320 VA: 0x5B88320
	private static float MKIIDEJPDOI() { }

	// RVA: 0x5B883C0 Offset: 0x5B883C0 VA: 0x5B883C0
	private static float ELPLOEBFMMH() { }

	// RVA: 0x5C26BB4 Offset: 0x5C26BB4 VA: 0x5C26BB4
	public void StartCarrying(Player EHJGNKKDPFE) { }

	// RVA: 0x5C27D94 Offset: 0x5C27D94 VA: 0x5C27D94
	public void StopCarrying() { }

	// RVA: 0x5C27CE4 Offset: 0x5C27CE4 VA: 0x5C27CE4
	private static void PDLFJOHKDIO() { }

	// RVA: 0x5C26FC4 Offset: 0x5C26FC4 VA: 0x5C26FC4
	public void ReleaseCarryBinding() { }

	// RVA: 0x5C27870 Offset: 0x5C27870 VA: 0x5C27870
	public void ApplyBeCarriedOutfit(bool MMGNONJLIEJ = false) { }

	// RVA: 0x5C28E90 Offset: 0x5C28E90 VA: 0x5C28E90
	public void ApplyBeCarriedOutfitForBuild() { }

	// RVA: 0x5C288B0 Offset: 0x5C288B0 VA: 0x5C288B0
	public void RestoreBeCarriedOutfit() { }

	// RVA: 0x5C28F60 Offset: 0x5C28F60 VA: 0x5C28F60
	public void MarkPendingSocialLobbyUpdateClothesRefresh() { }

	// RVA: 0x5C28FC8 Offset: 0x5C28FC8 VA: 0x5C28FC8
	public void MarkPendingSocialLobbySelectProfileRefresh(List<uint> KIGMACNCAFO) { }

	// RVA: 0x5C2903C Offset: 0x5C2903C VA: 0x5C2903C
	private void MGFCECFNFAN() { }

	// RVA: 0x5C28B80 Offset: 0x5C28B80 VA: 0x5C28B80
	private void IOLGLOPPBLG() { }

	// RVA: 0x5C27574 Offset: 0x5C27574 VA: 0x5C27574
	private void FHNKACOFPJB() { }

	// RVA: 0x5C290A4 Offset: 0x5C290A4 VA: 0x5C290A4
	private void JIJPFNJIDKJ(uint KBIIDBAKGBJ, ResourceID BPKHAGEHPGH, GameObject NKIMHOHELFB) { }

	// RVA: 0x5C28660 Offset: 0x5C28660 VA: 0x5C28660
	private void GCIGCFDJKIM() { }

	// RVA: 0x5C276E4 Offset: 0x5C276E4 VA: 0x5C276E4
	private void BIMOKLKJCIA() { }

	// RVA: 0x5C2883C Offset: 0x5C2883C VA: 0x5C2883C
	private void MHMFFEAAGCG() { }

	// RVA: 0x5C2921C Offset: 0x5C2921C VA: 0x5C2921C
	public void UpdateShoulderRideBattleAnim(bool MBNIKPJJEFL) { }

	// RVA: 0x5C29308 Offset: 0x5C29308 VA: 0x5C29308
	public void ReplayShoulderRideBattleAnim() { }

	// RVA: 0x5C293D8 Offset: 0x5C293D8 VA: 0x5C293D8
	public bool get_IsCarryMeleeIKActive() { }

	// RVA: 0x5C2943C Offset: 0x5C2943C VA: 0x5C2943C
	public float get_CarryMeleeIKYaw() { }

	// RVA: 0x5C2949C Offset: 0x5C2949C VA: 0x5C2949C
	public float ComputeCarryMeleeClampedYaw(float MOLNBCNCJJK) { }

	// RVA: 0x5C29808 Offset: 0x5C29808 VA: 0x5C29808
	public void StartCarryMeleeIK(float CIFOJIFOAMB) { }

	// RVA: 0x5C2988C Offset: 0x5C2988C VA: 0x5C2988C
	public void StopCarryMeleeIK() { }

	// RVA: 0x5B84B34 Offset: 0x5B84B34 VA: 0x5B84B34
	public void UpdateCarryMeleeIK(float JFNNEFJACOK) { }

	// RVA: 0x5C298F4 Offset: 0x5C298F4 VA: 0x5C298F4
	public Vector3 GetCarryMeleeAimDir() { }

	// RVA: 0x5C28A34 Offset: 0x5C28A34 VA: 0x5C28A34
	private void BBGKHOGPKLL() { }

	// RVA: 0x5C273B8 Offset: 0x5C273B8 VA: 0x5C273B8
	private Player.GHGGJEBFBGP LIADCLAFHKA(Player EHJGNKKDPFE) { }

	// RVA: 0x5B87EEC Offset: 0x5B87EEC VA: 0x5B87EEC
	public bool UpdateCarriedPosition(bool GIOEFOJMLMJ = true) { }

	// RVA: 0x5C29B08 Offset: 0x5C29B08 VA: 0x5C29B08
	public Quaternion GetBodyRotation() { }

	// RVA: 0x5C29C78 Offset: 0x5C29C78 VA: 0x5C29C78
	public bool CanCarryPlayer(Player CCPIDIPIAJB) { }

	// RVA: 0x5C2A0B8 Offset: 0x5C2A0B8 VA: 0x5C2A0B8
	public bool IsCarryBlockedByEmoteSuperEmote() { }

	// RVA: 0x5C2A398 Offset: 0x5C2A398 VA: 0x5C2A398
	private bool AKLDKINKFKL() { }

	// RVA: 0x5C2A414 Offset: 0x5C2A414 VA: 0x5C2A414
	public void SendCarryPlayerReq(uint NMGEHCDFLDE) { }

	// RVA: 0x5C2A500 Offset: 0x5C2A500 VA: 0x5C2A500
	public void SendReleaseCarryReq(bool CHGMPKEBFBF = false) { }

	// RVA: 0x5C2A5EC Offset: 0x5C2A5EC VA: 0x5C2A5EC
	public void SendCarryBattleHitReq(uint NMGEHCDFLDE) { }

	// RVA: 0x5C2AA88 Offset: 0x5C2AA88 VA: 0x5C2AA88
	public void OnCarryPlayerRes(KKOPHPLNPJF EAGECFPGCCI) { }

	// RVA: 0x5C2AF4C Offset: 0x5C2AF4C VA: 0x5C2AF4C
	public void ShowCarryFailTips() { }

	// RVA: 0x5C2B0C8 Offset: 0x5C2B0C8 VA: 0x5C2B0C8
	private static void MBHNCIMIMON(Player GNIEMPKEKNM, Player EHJGNKKDPFE) { }

	// RVA: 0x5C2B234 Offset: 0x5C2B234 VA: 0x5C2B234
	public void OnReleaseCarryRes(GDNPPJNEFAM EAGECFPGCCI) { }

	// RVA: 0x5C2B708 Offset: 0x5C2B708 VA: 0x5C2B708
	private static void MICMHLEDKPB(Player GNIEMPKEKNM, Player EHJGNKKDPFE) { }

	// RVA: 0x5C2BAD0 Offset: 0x5C2BAD0 VA: 0x5C2BAD0
	public void OnCarryBattleHitRes(FOEKJBKILAC EAGECFPGCCI) { }

	// RVA: 0x5B6DB20 Offset: 0x5B6DB20 VA: 0x5B6DB20
	public bool get_IsReadyToClimb() { }

	// RVA: 0x5B0570C Offset: 0x5B0570C VA: 0x5B0570C
	public bool get_IsInCrossOver() { }

	// RVA: 0x5B6D1D8 Offset: 0x5B6D1D8 VA: 0x5B6D1D8
	public ClimbingTrigger get_CurrentClimbTrigger() { }

	// RVA: 0x5C2BCE4 Offset: 0x5C2BCE4 VA: 0x5C2BCE4
	private static float LDNOBMOEACC() { }

	// RVA: 0x5C2BDBC Offset: 0x5C2BDBC VA: 0x5C2BDBC
	private float JIJAMJLPEBB() { }

	// RVA: 0x5C2BE74 Offset: 0x5C2BE74 VA: 0x5C2BE74
	private float GKOGFHGOOFO() { }

	// RVA: 0x5B2B15C Offset: 0x5B2B15C VA: 0x5B2B15C
	public List<Collider> get_PendingClimbTriggersDuringCrossOver() { }

	// RVA: 0x5C2BF24 Offset: 0x5C2BF24 VA: 0x5C2BF24
	public void set_LastJumpAscentCrossOverCommandTime(float JMBIHKHIHFF) { }

	// RVA: 0x5B6B6F0 Offset: 0x5B6B6F0 VA: 0x5B6B6F0
	public float get_LastJumpAscentCrossOverCommandTime() { }

	// RVA: 0x5C2BF98 Offset: 0x5C2BF98 VA: 0x5C2BF98
	public void set_LastJumpAscentCrossOverCommandForward(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x5C2C030 Offset: 0x5C2C030 VA: 0x5C2C030
	public Vector3 get_LastJumpAscentCrossOverCommandForward() { }

	// RVA: 0x5B6B5DC Offset: 0x5B6B5DC VA: 0x5B6B5DC
	public void ClearJumpAscentCrossOverCommand() { }

	// RVA: 0x5C2C094 Offset: 0x5C2C094 VA: 0x5C2C094
	public void SetJumpAscentCrossOverCommand(float KJAMGLPNOEK, Vector3 AMOBIOKPPPC, bool PLGADMCFKIA) { }

	// RVA: 0x5B6B690 Offset: 0x5B6B690 VA: 0x5B6B690
	public bool HasPendingJumpAscentCrossOverCommand() { }

	// RVA: 0x5C2C148 Offset: 0x5C2C148 VA: 0x5C2C148
	public bool NeedCheckJumpAscentCrossOverMoveInputAfterJump() { }

	// RVA: 0x5C2C344 Offset: 0x5C2C344 VA: 0x5C2C344
	public void RecordJumpAscentCrossOverMoveInputAfterJump() { }

	// RVA: 0x5B6C77C Offset: 0x5B6C77C VA: 0x5B6C77C
	private void JABEMHGBIMA() { }

	// RVA: 0x5B631F4 Offset: 0x5B631F4 VA: 0x5B631F4
	private void BLFHBFOIJJN(ClimbingTrigger OCLKACJHJOO) { }

	// RVA: 0x5B6BB94 Offset: 0x5B6BB94 VA: 0x5B6BB94
	private bool MHAIJIHGCFF(ClimbingTrigger OCLKACJHJOO, float NOHGAAIBKIE) { }

	// RVA: 0x5B6C5FC Offset: 0x5B6C5FC VA: 0x5B6C5FC
	private void OKMNJBIIFKN(ClimbingTrigger OCLKACJHJOO) { }

	// RVA: 0x5B6B7DC Offset: 0x5B6B7DC VA: 0x5B6B7DC
	private bool NLLDLCMHOND() { }

	// RVA: 0x5B6C834 Offset: 0x5B6C834 VA: 0x5B6C834
	public void RequestStartClimb(bool INNHJLOAEEM) { }

	// RVA: 0x5C2C3A8 Offset: 0x5C2C3A8 VA: 0x5C2C3A8
	private bool MDICBIDBHCM() { }

	// RVA: 0x5C2CA14 Offset: 0x5C2CA14 VA: 0x5C2CA14
	private float FOJKAIFDCNJ(Vector3 DMLBNNKLOLJ) { }

	// RVA: 0x5C2CBB4 Offset: 0x5C2CBB4 VA: 0x5C2CBB4
	private float FACJCMABOIL(Vector3 KOCNKKLMNIE, Vector3 EAADLGCPPFI, Vector3 GFDKKBBGLGN) { }

	// RVA: 0x5C2CCD0 Offset: 0x5C2CCD0 VA: 0x5C2CCD0
	private float MALOPCIOOBH(Vector3 KOCNKKLMNIE, Vector3 EAADLGCPPFI, Vector3 OCNLEDJNJAE) { }

	// RVA: 0x5C2CDC8 Offset: 0x5C2CDC8 VA: 0x5C2CDC8
	private float AGEMPPENDKJ(float PMLNGJIECLJ, float GFEMFBBCNFK, float PNBDPAJDMDL) { }

	// RVA: 0x5B89CC8 Offset: 0x5B89CC8 VA: 0x5B89CC8
	public void UpdateClimbCamera(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C2CE80 Offset: 0x5C2CE80 VA: 0x5C2CE80
	public void UpdateCrossOverJumpTimeAndFallTime(float IPBIHJKLFAO, float OFDMDAPBHMH) { }

	// RVA: 0x5B6DA28 Offset: 0x5B6DA28 VA: 0x5B6DA28
	public bool CheckPhysPose_Climb() { }

	// RVA: 0x5C2CFB0 Offset: 0x5C2CFB0 VA: 0x5C2CFB0
	private void HAKAKKJIPPP() { }

	// RVA: 0x5C2D0CC Offset: 0x5C2D0CC VA: 0x5C2D0CC
	private Vector2 INELIHJHHPK(float JGPEBEGNBGC) { }

	// RVA: 0x5C2D1F0 Offset: 0x5C2D1F0 VA: 0x5C2D1F0
	private Vector2 FMLPDNPEBED(float JGPEBEGNBGC) { }

	// RVA: 0x5C2D35C Offset: 0x5C2D35C VA: 0x5C2D35C
	public Vector2 GetCrossOverSpeed(float JGPEBEGNBGC) { }

	// RVA: 0x5C2D4E0 Offset: 0x5C2D4E0 VA: 0x5C2D4E0
	private bool EALMLAEHOCN(float JGPEBEGNBGC) { }

	// RVA: 0x5C2D588 Offset: 0x5C2D588 VA: 0x5C2D588
	public bool CanEarlyCancelCrossOverByFire() { }

	// RVA: 0x5C2DA44 Offset: 0x5C2DA44 VA: 0x5C2DA44
	private bool AIFGONICGDJ() { }

	// RVA: 0x5BC2C88 Offset: 0x5BC2C88 VA: 0x5BC2C88
	public void RequestEndClimb(bool AHNBCDCFBHJ = true) { }

	// RVA: 0x5C2E53C Offset: 0x5C2E53C VA: 0x5C2E53C
	private void HPMKCNPHLGP() { }

	// RVA: 0x5C2E6EC Offset: 0x5C2E6EC VA: 0x5C2E6EC
	private Dictionary<HMGPJFPFGNN, Player.MHFFDELDCJF> FMDLCKPPFNB() { }

	// RVA: 0x5C2E7CC Offset: 0x5C2E7CC VA: 0x5C2E7CC
	public Dictionary<HMGPJFPFGNN, Player.MHFFDELDCJF> GetCurCommonMarkInfos() { }

	// RVA: 0x5C2E82C Offset: 0x5C2E82C VA: 0x5C2E82C
	public void ClearCommonMark() { }

	// RVA: 0x5C2E964 Offset: 0x5C2E964 VA: 0x5C2E964
	public void RefreshCommonMark(IAFGMMOKPFN EAGECFPGCCI) { }

	// RVA: 0x5C302F4 Offset: 0x5C302F4 VA: 0x5C302F4
	public bool ClientMarkPlayer(HMGPJFPFGNN MNPCOFBHGPE, bool MIMBGMCCJLN, byte GFAOCOBNOCB) { }

	// RVA: 0x5C2FF8C Offset: 0x5C2FF8C VA: 0x5C2FF8C
	private void KCIMLADKGHJ(Dictionary<HMGPJFPFGNN, Player.NGCJJAIKDPN> FNIFICBDEIA) { }

	// RVA: 0x5C30D9C Offset: 0x5C30D9C VA: 0x5C30D9C
	private void PCLHEODLDBM(HMGPJFPFGNN FOJGBPIKPAM, ECCLLOPMKFF EPBJCOJAOGN) { }

	// RVA: 0x5C30BBC Offset: 0x5C30BBC VA: 0x5C30BBC
	private void IJGLADAGBFE(HMGPJFPFGNN FOJGBPIKPAM, ECCLLOPMKFF EPBJCOJAOGN) { }

	// RVA: 0x5C311DC Offset: 0x5C311DC VA: 0x5C311DC
	public bool IsMarkTarget(HMGPJFPFGNN BCHLIBDALKG) { }

	// RVA: 0x5AF7B2C Offset: 0x5AF7B2C VA: 0x5AF7B2C
	public bool get_IsCreep() { }

	// RVA: 0x5B05524 Offset: 0x5B05524 VA: 0x5B05524
	public bool get_IsDuringCreepSwitch() { }

	// RVA: 0x5C312B8 Offset: 0x5C312B8 VA: 0x5C312B8 Slot: 331
	public virtual bool RequestCreep() { }

	// RVA: 0x5C316D4 Offset: 0x5C316D4 VA: 0x5C316D4
	private bool PMMEMNLGOFK() { }

	// RVA: 0x5C3131C Offset: 0x5C3131C VA: 0x5C3131C
	private bool ONKKPNDLIFO(bool FOLCONINHJC) { }

	// RVA: 0x5C31738 Offset: 0x5C31738 VA: 0x5C31738 Slot: 332
	public virtual bool RequestUnCreep(JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5B0F678 Offset: 0x5B0F678 VA: 0x5B0F678
	protected void NIPEPKAGJJD() { }

	// RVA: 0x5C31A40 Offset: 0x5C31A40 VA: 0x5C31A40
	protected float KFBMABGFMGO() { }

	// RVA: 0x5C2C878 Offset: 0x5C2C878 VA: 0x5C2C878
	public void RequestUnSightIfNeed() { }

	// RVA: 0x5B035CC Offset: 0x5B035CC VA: 0x5B035CC
	public bool CanUncreep(float IDADBJFBJLP = 0) { }

	// RVA: 0x5C31E24 Offset: 0x5C31E24 VA: 0x5C31E24
	public bool CheckCeiling(float DIDNBCDENOI = 1000, float IDADBJFBJLP = 0) { }

	// RVA: 0x5C321D8 Offset: 0x5C321D8 VA: 0x5C321D8
	public bool CheckDamageHitHead(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C32244 Offset: 0x5C32244 VA: 0x5C32244
	public bool CanUseDamageReviseScaleLimitCount(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C32324 Offset: 0x5C32324 VA: 0x5C32324
	public bool CheckDamageConditionByHeight(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C32464 Offset: 0x5C32464 VA: 0x5C32464
	public bool CheckDamageConditionToMovingPlayer(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C32700 Offset: 0x5C32700 VA: 0x5C32700
	public bool CheckDamageConditionAfterHold(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C32790 Offset: 0x5C32790 VA: 0x5C32790
	public bool CheckDamageConditionAttackGreaterHP(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C32948 Offset: 0x5C32948 VA: 0x5C32948
	public bool CheckDamageConditionToLowHP(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C32AE8 Offset: 0x5C32AE8 VA: 0x5C32AE8
	public bool CheckPetSkillReduceDamageFromBack(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C32DB0 Offset: 0x5C32DB0 VA: 0x5C32DB0
	public bool CheckTakeDamageByKnife(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C32F44 Offset: 0x5C32F44 VA: 0x5C32F44
	public bool CheckTakeDamageFromFront(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C33308 Offset: 0x5C33308 VA: 0x5C33308
	public bool CheckDamageConditionToAIByMelee(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C33394 Offset: 0x5C33394 VA: 0x5C33394
	public bool CheckDamageConditionToAIByShoot(DGJHNGMHEAG BHALEMFNGJN) { }

	// RVA: 0x5C33440 Offset: 0x5C33440 VA: 0x5C33440
	public void EnableDashDustEffect(bool JBIJFIGOFMH) { }

	// RVA: 0x5C336D8 Offset: 0x5C336D8 VA: 0x5C336D8
	protected void IAFBNLKHCFE() { }

	// RVA: 0x5C33E3C Offset: 0x5C33E3C VA: 0x5C33E3C
	public void ResetDashEffectType() { }

	// RVA: 0x5C33EA0 Offset: 0x5C33EA0 VA: 0x5C33EA0
	public void SwitchDashEffectType(Player.LAHFFAEJGKP FBDDMDHFEAK) { }

	// RVA: 0x5C34068 Offset: 0x5C34068 VA: 0x5C34068
	public bool get_CanDoubleJump() { }

	// RVA: 0x5C34158 Offset: 0x5C34158 VA: 0x5C34158
	public bool get_IsWearingValidJumpShoes() { }

	// RVA: 0x5C341DC Offset: 0x5C341DC VA: 0x5C341DC
	private FPLJCJKAGLO JIGBELOAAKE() { }

	// RVA: 0x5C343AC Offset: 0x5C343AC VA: 0x5C343AC
	public void ShowDoubleJumpEffect() { }

	// RVA: 0x5C344F4 Offset: 0x5C344F4 VA: 0x5C344F4
	public void EndDoubleJumpEffect() { }

	// RVA: 0x5C3456C Offset: 0x5C3456C VA: 0x5C3456C
	public HAMEACEEJIG GetDoubleJumpData() { }

	[CompilerGenerated]
	// RVA: 0x5C345EC Offset: 0x5C345EC VA: 0x5C345EC
	public byte get_CSInfiniteEffectStatusFlag() { }

	[CompilerGenerated]
	// RVA: 0x5C345F8 Offset: 0x5C345F8 VA: 0x5C345F8
	public void set_CSInfiniteEffectStatusFlag(byte JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C34604 Offset: 0x5C34604 VA: 0x5C34604
	public bool get_IsFirstSmartInfiniteIceWall() { }

	[CompilerGenerated]
	// RVA: 0x5C34610 Offset: 0x5C34610 VA: 0x5C34610
	public void set_IsFirstSmartInfiniteIceWall(bool JMBIHKHIHFF) { }

	// RVA: 0x5C3461C Offset: 0x5C3461C VA: 0x5C3461C
	public void AddEighthInfiniteEffect(uint MGLNGCPFCNP, uint OBHJJOGODCP) { }

	// RVA: 0x5C34EB0 Offset: 0x5C34EB0 VA: 0x5C34EB0
	public void OnEightInfiniteEffectFlyEnd(uint MGLNGCPFCNP) { }

	// RVA: 0x5C35618 Offset: 0x5C35618 VA: 0x5C35618
	public void RemoveEighthInfiniteEffect(uint MGLNGCPFCNP) { }

	[IDTag(0)]
	// RVA: 0x5C34998 Offset: 0x5C34998 VA: 0x5C34998
	public bool HasEighthInfinteEffect(uint MGLNGCPFCNP) { }

	// RVA: 0x5C35DB0 Offset: 0x5C35DB0 VA: 0x5C35DB0
	public bool HasEighthInfinteEffectByType(uint NFGODEOKJDM) { }

	[IDTag(1)]
	// RVA: 0x5C35E60 Offset: 0x5C35E60 VA: 0x5C35E60
	public bool HasEighthInfinteEffect() { }

	// RVA: 0x5C35EF0 Offset: 0x5C35EF0 VA: 0x5C35EF0
	public EighthInfiniteEffectData GetFirstEighthInfiniteEffectData() { }

	// RVA: 0x5C36034 Offset: 0x5C36034 VA: 0x5C36034
	public uint GetFirstEighthInfiniteEffectActiveTime() { }

	// RVA: 0x5C34A38 Offset: 0x5C34A38 VA: 0x5C34A38
	private void IADOEIGLKBF() { }

	// RVA: 0x5C35130 Offset: 0x5C35130 VA: 0x5C35130
	private void JDAGAAIAPDB() { }

	// RVA: 0x5C358BC Offset: 0x5C358BC VA: 0x5C358BC
	private void HPIPOELHBCK() { }

	// RVA: 0x5C34B4C Offset: 0x5C34B4C VA: 0x5C34B4C
	private void BEPHJBNLPDC() { }

	// RVA: 0x5C35210 Offset: 0x5C35210 VA: 0x5C35210
	private void CNLNEIFMBCF() { }

	// RVA: 0x5C35998 Offset: 0x5C35998 VA: 0x5C35998
	private void HHJIDBCINOA() { }

	// RVA: 0x5C34C18 Offset: 0x5C34C18 VA: 0x5C34C18
	private void JBDGAMDAPHO(uint MGLNGCPFCNP) { }

	// RVA: 0x5C352C8 Offset: 0x5C352C8 VA: 0x5C352C8
	private void OJKKBDBDNNK(uint MGLNGCPFCNP) { }

	// RVA: 0x5C35A60 Offset: 0x5C35A60 VA: 0x5C35A60
	private void IINFFLHMJFH(uint MGLNGCPFCNP) { }

	// RVA: 0x5C34D64 Offset: 0x5C34D64 VA: 0x5C34D64
	private void LNIMFPBPDEE(uint MGLNGCPFCNP) { }

	// RVA: 0x5C35470 Offset: 0x5C35470 VA: 0x5C35470
	private void KHDDPJDLLCI(uint MGLNGCPFCNP) { }

	// RVA: 0x5C35C08 Offset: 0x5C35C08 VA: 0x5C35C08
	private void MDPBHDBKEJD(uint MGLNGCPFCNP) { }

	// RVA: 0x5C36170 Offset: 0x5C36170 VA: 0x5C36170
	public bool ValidAfterInfiniteIceWall() { }

	// RVA: 0x5AFC454 Offset: 0x5AFC454 VA: 0x5AFC454
	public void ShowPlayerEighthInfiniteItemEffect(HCCGMPEBCEE EPAFLCAHJMH) { }

	// RVA: 0x5AFC3D8 Offset: 0x5AFC3D8 VA: 0x5AFC3D8
	public void DestroyPlayerEighthInfiniteItemEffect() { }

	[CompilerGenerated]
	// RVA: 0x5C3623C Offset: 0x5C3623C VA: 0x5C3623C
	public Action<bool> get_EmotionFinishCallBack() { }

	[CompilerGenerated]
	// RVA: 0x5C36244 Offset: 0x5C36244 VA: 0x5C36244
	private void FNOLGHPCJGH(Action<bool> JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C36254 Offset: 0x5C36254 VA: 0x5C36254
	public uint get_LoopFreezeTimeoutDelayCallID() { }

	[CompilerGenerated]
	// RVA: 0x5C3625C Offset: 0x5C3625C VA: 0x5C3625C
	private void MEHPBAPILPG(uint JMBIHKHIHFF) { }

	// RVA: 0x5C36264 Offset: 0x5C36264 VA: 0x5C36264
	public bool get_IsPlayingEmoteWithCameraAnim() { }

	// RVA: 0x5C362C8 Offset: 0x5C362C8 VA: 0x5C362C8
	public void PlayEmote(uint DMENAADNEIB, Action<bool> PEGDGIKINFJ, float IINLPKFDLCN = 0) { }

	// RVA: 0x5C36690 Offset: 0x5C36690 VA: 0x5C36690
	private void INMEGOABCCP(uint DMENAADNEIB, Action<bool> PEGDGIKINFJ, float IINLPKFDLCN) { }

	// RVA: 0x5C36B18 Offset: 0x5C36B18 VA: 0x5C36B18
	private void AFMLALFKAPI(float EAEOFDEMINO) { }

	// RVA: 0x5C36C44 Offset: 0x5C36C44 VA: 0x5C36C44
	public void CancelDelayCallStopEmote() { }

	// RVA: 0x5C369D0 Offset: 0x5C369D0 VA: 0x5C369D0
	public bool DuoEmoteInvite(uint NIGFHEGHLIF, bool PECFJLLCFEF = false) { }

	// RVA: 0x5C3702C Offset: 0x5C3702C VA: 0x5C3702C
	public void DuoEmoteJoin(HMGPJFPFGNN BJLNBCBGJAM) { }

	// RVA: 0x5C3718C Offset: 0x5C3718C VA: 0x5C3718C
	public void DuoEmote3PInvite(uint NIGFHEGHLIF, Nullable<Vector3> NAMFLEDCGNB) { }

	// RVA: 0x5C37434 Offset: 0x5C37434 VA: 0x5C37434
	private void ILANBEMPMDB(uint NIGFHEGHLIF, Nullable<Vector3> NAMFLEDCGNB) { }

	// RVA: 0x5C377A4 Offset: 0x5C377A4 VA: 0x5C377A4
	private void LBGCPDPGMDP() { }

	// RVA: 0x5C379D4 Offset: 0x5C379D4 VA: 0x5C379D4
	public void HideCooperateEmoteInvitation() { }

	// RVA: 0x5C36CF8 Offset: 0x5C36CF8 VA: 0x5C36CF8
	private void IPMJOLBLDMN() { }

	// RVA: 0x5B2A498 Offset: 0x5B2A498 VA: 0x5B2A498
	public void HideDuoEmoteInvitation() { }

	// RVA: 0x5BDC820 Offset: 0x5BDC820 VA: 0x5BDC820
	private ResourceID EAJLMKIOBIN(EmoteData APKKCFDOLDD, EDuoEmoteStage CDNNPFGBNJO = 0) { }

	// RVA: 0x5AFA6B4 Offset: 0x5AFA6B4 VA: 0x5AFA6B4
	public void StopEmote(bool GDDJIHNEMKL = true, uint JBJIOPHPEKB = 0, bool NFLOKEJKJMJ = false) { }

	// RVA: 0x5C37C14 Offset: 0x5C37C14 VA: 0x5C37C14
	private void MKANOJCBNHA() { }

	// RVA: 0x5C37DA4 Offset: 0x5C37DA4 VA: 0x5C37DA4
	private bool ANHBKCNMPGI(EmoteData JJPGJKCCFPM) { }

	// RVA: 0x5C37EA0 Offset: 0x5C37EA0 VA: 0x5C37EA0
	private bool DAMLIBDFNOI(EmoteData NNECLBNJJLD) { }

	// RVA: 0x5C394E0 Offset: 0x5C394E0 VA: 0x5C394E0
	public void OnBEVCheckStateValidClearSuperEmote() { }

	// RVA: 0x5C3974C Offset: 0x5C3974C VA: 0x5C3974C
	public void SetCooperateEmoteColliderState(bool OCPFBBOBHFC) { }

	// RVA: 0x5C397BC Offset: 0x5C397BC VA: 0x5C397BC
	public void LeadCooperateEmote(uint DEKJCDHOMCE, uint NAPDFKHPNGC = 0) { }

	// RVA: 0x5C3998C Offset: 0x5C3998C VA: 0x5C3998C
	public void RegisterCooperateEmoteSurvant(HMGPJFPFGNN FOJGBPIKPAM, int DNFMKKPIIGK, uint DEKJCDHOMCE) { }

	// RVA: 0x5C39008 Offset: 0x5C39008 VA: 0x5C39008
	public void UnRegisterCooperateEmoteSurvant(HMGPJFPFGNN FOJGBPIKPAM, uint DEKJCDHOMCE) { }

	// RVA: 0x5C39BAC Offset: 0x5C39BAC VA: 0x5C39BAC
	private void AMGMDCLPEBO(uint DEKJCDHOMCE, uint NAPDFKHPNGC = 0) { }

	// RVA: 0x5C39EEC Offset: 0x5C39EEC VA: 0x5C39EEC
	private void FPOAJFMAFAO(bool HKFDKOHDDEG) { }

	// RVA: 0x5C39FD8 Offset: 0x5C39FD8 VA: 0x5C39FD8
	private void EJELNPNFKCO(int NIGFHEGHLIF) { }

	// RVA: 0x5C39DB8 Offset: 0x5C39DB8 VA: 0x5C39DB8
	public void SetAvatarUpdateWhenOffScreen(bool GCDNEOOIDCF) { }

	// RVA: 0x5C391E0 Offset: 0x5C391E0 VA: 0x5C391E0
	public void SetAvatarUpdateWhenOffScreenDefault() { }

	// RVA: 0x5C38B0C Offset: 0x5C38B0C VA: 0x5C38B0C
	public void StopSurvantCooperateEmote() { }

	// RVA: 0x5C3A128 Offset: 0x5C3A128 VA: 0x5C3A128
	public void JoinCooperateEmote(uint DEKJCDHOMCE, int DNFMKKPIIGK, HMGPJFPFGNN HBHGHCJBMHP) { }

	// RVA: 0x5C3A590 Offset: 0x5C3A590 VA: 0x5C3A590
	private void LFLEHNKNFEF(uint DEKJCDHOMCE, int DNFMKKPIIGK, HMGPJFPFGNN HBHGHCJBMHP) { }

	// RVA: 0x5C3A934 Offset: 0x5C3A934 VA: 0x5C3A934
	private float LOHDLKJHMID(Player GFMDIOJPJHH, uint DEKJCDHOMCE) { }

	// RVA: 0x5C3AE0C Offset: 0x5C3AE0C VA: 0x5C3AE0C
	private static AnimationClip HHHBEEFKKPP(ResourceID MGLNGCPFCNP) { }

	// RVA: 0x5C3AFA4 Offset: 0x5C3AFA4 VA: 0x5C3AFA4
	public void RequestJoinCooperateEmote(HMGPJFPFGNN GIEHEJHPHIE) { }

	// RVA: 0x5C3B10C Offset: 0x5C3B10C VA: 0x5C3B10C
	public void PlayEmoteCameraAnimation(ResourceID BLGFFDBDDEN) { }

	// RVA: 0x5BD32E0 Offset: 0x5BD32E0 VA: 0x5BD32E0
	public void StopEmoteCameraAnimation() { }

	// RVA: 0x5C3B618 Offset: 0x5C3B618 VA: 0x5C3B618
	public Transform GetEmoteCameraReferenceTransform() { }

	// RVA: 0x5C3B6F4 Offset: 0x5C3B6F4 VA: 0x5C3B6F4
	public Animator GetEmoteCameraAnimator() { }

	// RVA: 0x5BDD1A4 Offset: 0x5BDD1A4 VA: 0x5BDD1A4
	private void BFMOCLDGEAD(uint DMENAADNEIB) { }

	// RVA: 0x5BDD2F4 Offset: 0x5BDD2F4 VA: 0x5BDD2F4
	private void JBPGPGCMKJE() { }

	// RVA: 0x5C389DC Offset: 0x5C389DC VA: 0x5C389DC
	private void JJCBJIKGEMF() { }

	// RVA: 0x5C3B834 Offset: 0x5C3B834 VA: 0x5C3B834
	public void TryReDispatchCurrentEmoteJoinActionTrigger() { }

	// RVA: 0x5C3BB04 Offset: 0x5C3BB04 VA: 0x5C3BB04
	private bool GHFCHNMLMOI() { }

	// RVA: 0x5C3BDB8 Offset: 0x5C3BDB8 VA: 0x5C3BDB8
	public INKHPNMPFAH GetExecuteStatus() { }

	// RVA: 0x5B05594 Offset: 0x5B05594 VA: 0x5B05594
	public bool get_IsExecuting() { }

	// RVA: 0x5C3BE10 Offset: 0x5C3BE10 VA: 0x5C3BE10
	public LLKBKJNHFAO get_ExecutionWeapon() { }

	// RVA: 0x5C3BE70 Offset: 0x5C3BE70 VA: 0x5C3BE70
	public LJFBECKELBP get_ExecuteSkillData() { }

	// RVA: 0x5C3BED0 Offset: 0x5C3BED0 VA: 0x5C3BED0
	public bool get_HasExecutionKill() { }

	// RVA: 0x5C3BF34 Offset: 0x5C3BF34 VA: 0x5C3BF34
	public bool get_IsExecuted() { }

	// RVA: 0x5C3BFA0 Offset: 0x5C3BFA0 VA: 0x5C3BFA0
	public LJFBECKELBP GetExecutionSkillData(uint GJOGDMHDPPD) { }

	// RVA: 0x5C3C070 Offset: 0x5C3C070 VA: 0x5C3C070
	public void OnExecuteSkillEquipChanged(LLKBKJNHFAO ILFLOMKKLOF, bool JPGJABPMEEC) { }

	// RVA: 0x5C3C4A4 Offset: 0x5C3C4A4 VA: 0x5C3C4A4
	protected void OJAKCNBGPOO() { }

	// RVA: 0x5C3C908 Offset: 0x5C3C908 VA: 0x5C3C908
	public void SetAlwaysPlayExecutionSkillData() { }

	// RVA: 0x5C3CAD0 Offset: 0x5C3CAD0 VA: 0x5C3CAD0
	public bool IsValidToExecuteTarget(Player CCPIDIPIAJB, float LGKMLKOJPKJ = 1) { }

	// RVA: 0x5C3CF34 Offset: 0x5C3CF34 VA: 0x5C3CF34
	public bool IsValidToExecuteByPose() { }

	// RVA: 0x5C3D1B0 Offset: 0x5C3D1B0 VA: 0x5C3D1B0 Slot: 333
	public virtual bool RequestExecuteTarget(HMGPJFPFGNN CCPIDIPIAJB) { }

	// RVA: 0x5C3E108 Offset: 0x5C3E108 VA: 0x5C3E108
	public void OnExecuteKill(LNPGDCMEOOL DHOAGPPIFPJ) { }

	// RVA: 0x5C3E330 Offset: 0x5C3E330 VA: 0x5C3E330
	public void SetWeaponExecuteStatus(bool MMIFKFMIBIK) { }

	// RVA: 0x5C3E588 Offset: 0x5C3E588 VA: 0x5C3E588
	public float GetExecutionCameraFinishLerpTime() { }

	// RVA: 0x5C3E5F8 Offset: 0x5C3E5F8 VA: 0x5C3E5F8
	public void PlayExecuteAnimation() { }

	// RVA: 0x5C3EA08 Offset: 0x5C3EA08 VA: 0x5C3EA08
	public bool IsExecutionResReady(LJFBECKELBP BHALEMFNGJN) { }

	// RVA: 0x5C3F03C Offset: 0x5C3F03C VA: 0x5C3F03C
	private bool OHDNCGKOENP(ResourceID DHOAGPPIFPJ) { }

	// RVA: 0x5C3D588 Offset: 0x5C3D588 VA: 0x5C3D588
	public void OnExecuteStateChanged(bool MMIFKFMIBIK) { }

	// RVA: 0x5C3F480 Offset: 0x5C3F480 VA: 0x5C3F480
	private void JGKOICIDHIO() { }

	// RVA: 0x5C3FAEC Offset: 0x5C3FAEC VA: 0x5C3FAEC
	private void NAGEPNPHIAI(uint KBIIDBAKGBJ, ResourceID BPKHAGEHPGH, GameObject NKIMHOHELFB) { }

	// RVA: 0x5C3FF58 Offset: 0x5C3FF58 VA: 0x5C3FF58
	private static void JHJNEKJHIIP(GameObject NKIMHOHELFB, List<BoneNameRef> AAFAGLJMBEP, bool ODCFHKPJNLO = true) { }

	// RVA: 0x5C4026C Offset: 0x5C4026C VA: 0x5C4026C
	private void NDBNJAKDILA(uint KBIIDBAKGBJ, GameObject NKIMHOHELFB, List<BoneNameRef> AAFAGLJMBEP) { }

	// RVA: 0x5C40474 Offset: 0x5C40474 VA: 0x5C40474
	private void PMKEPLHEMKB(GameObject NKIMHOHELFB, List<BoneNameRef> AAFAGLJMBEP, bool PKDCMPPAHPC, ref bool HPMGOJHDEFN) { }

	// RVA: 0x5B342C0 Offset: 0x5B342C0 VA: 0x5B342C0
	private void LKCNNPCCLIK() { }

	// RVA: 0x5C3F2F8 Offset: 0x5C3F2F8 VA: 0x5C3F2F8
	private void PBLJOBHFJIA(bool FPEMDFLILAF) { }

	// RVA: 0x5B2A5D4 Offset: 0x5B2A5D4 VA: 0x5B2A5D4
	private void EJPKPLGPNCC() { }

	// RVA: 0x5C3F664 Offset: 0x5C3F664 VA: 0x5C3F664
	protected bool JHJKKGEFGBI(HMGPJFPFGNN MLEMDLEGAFG) { }

	// RVA: 0x5C406DC Offset: 0x5C406DC VA: 0x5C406DC
	public Player GetExecutor() { }

	// RVA: 0x5C3F140 Offset: 0x5C3F140 VA: 0x5C3F140
	private bool FJIOMACGCEH() { }

	// RVA: 0x5C4073C Offset: 0x5C4073C VA: 0x5C4073C
	public void OnBeingExecutedStateChanged(bool MMIFKFMIBIK) { }

	// RVA: 0x5C41898 Offset: 0x5C41898 VA: 0x5C41898
	private ResourceID HAPPLFJEADL() { }

	// RVA: 0x5C41960 Offset: 0x5C41960 VA: 0x5C41960
	private bool CBOJLIJLLDP() { }

	// RVA: 0x5C40AE8 Offset: 0x5C40AE8 VA: 0x5C40AE8
	private void CNMEOJCIOFN() { }

	// RVA: 0x5C41B58 Offset: 0x5C41B58 VA: 0x5C41B58
	private void EIKCDJJKJFO() { }

	// RVA: 0x5B2A79C Offset: 0x5B2A79C VA: 0x5B2A79C
	private void KBOPGCPIJCN() { }

	// RVA: 0x5C417B0 Offset: 0x5C417B0 VA: 0x5C417B0
	private void JBBDLBKEIAH() { }

	// RVA: 0x5C41E58 Offset: 0x5C41E58 VA: 0x5C41E58 Slot: 334
	public virtual bool RequestStopExecute() { }

	// RVA: 0x5B44298 Offset: 0x5B44298 VA: 0x5B44298
	public void StopExecuteLocalInternal() { }

	// RVA: 0x5C41F18 Offset: 0x5C41F18 VA: 0x5C41F18
	public void ChangeExecutionCameToFollow(bool FPOFNNGNDAO = false) { }

	// RVA: 0x5C3F814 Offset: 0x5C3F814 VA: 0x5C3F814
	public static void ChangeCameTypeFromExecutionSkillToFollow(Player CCPIDIPIAJB, bool FPOFNNGNDAO = false) { }

	// RVA: 0x5C3E064 Offset: 0x5C3E064 VA: 0x5C3E064
	public void OnStartExecutionSkill() { }

	// RVA: 0x5C41FD8 Offset: 0x5C41FD8 VA: 0x5C41FD8
	public void PlayUIHudEffect() { }

	// RVA: 0x5C40CFC Offset: 0x5C40CFC VA: 0x5C40CFC
	private void PPMHBKFCJAO(LJFBECKELBP JLJAOFOHGJB, ref Transform FPBLPOKPEFD, Transform LEHNEMMIFLA, bool BAFLCJGOBCA, bool BCMHGKBMKJI) { }

	// RVA: 0x5B2A644 Offset: 0x5B2A644 VA: 0x5B2A644
	private void HGFIHNIKJDJ() { }

	// RVA: 0x5C42180 Offset: 0x5C42180 VA: 0x5C42180
	public Transform GetCameraReferenceTransform() { }

	// RVA: 0x5B06DC4 Offset: 0x5B06DC4 VA: 0x5B06DC4
	public bool get_IsFastRunning() { }

	[CompilerGenerated]
	// RVA: 0x5C4225C Offset: 0x5C4225C VA: 0x5C4225C
	public bool get_DashByMovingJoystick() { }

	[CompilerGenerated]
	// RVA: 0x5C42268 Offset: 0x5C42268 VA: 0x5C42268
	public void set_DashByMovingJoystick(bool JMBIHKHIHFF) { }

	// RVA: 0x5B10E28 Offset: 0x5B10E28 VA: 0x5B10E28
	public bool get_IsDuringFastRunSwitching() { }

	// RVA: 0x5C42274 Offset: 0x5C42274 VA: 0x5C42274
	public bool CheckCanRequestFastRun() { }

	// RVA: 0x5C42668 Offset: 0x5C42668 VA: 0x5C42668 Slot: 335
	public virtual bool RequestFastRun() { }

	// RVA: 0x5C43184 Offset: 0x5C43184 VA: 0x5C43184
	public void RequestStopFastRunReadyToPlayCustomAnim() { }

	// RVA: 0x5C432C0 Offset: 0x5C432C0 VA: 0x5C432C0 Slot: 336
	public virtual bool RequestStopFastRun(bool IACANODHMHE = false) { }

	// RVA: 0x5C4372C Offset: 0x5C4372C VA: 0x5C4372C
	public bool get_IsInFlightRoam() { }

	// RVA: 0x5C43798 Offset: 0x5C43798 VA: 0x5C43798
	public bool get_IsInFlightRoamDash() { }

	// RVA: 0x5C4382C Offset: 0x5C4382C VA: 0x5C4382C
	public bool get_IsFlightRoamRushEnd() { }

	[CompilerGenerated]
	// RVA: 0x5C438C0 Offset: 0x5C438C0 VA: 0x5C438C0
	public void set_IsInFlightForbiddenTrigger(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C438CC Offset: 0x5C438CC VA: 0x5C438CC
	public bool get_IsInFlightForbiddenTrigger() { }

	// RVA: 0x5C438D8 Offset: 0x5C438D8 VA: 0x5C438D8 Slot: 337
	public virtual void RequestChangeFlightRoamState(bool IHAAGFNFDPF) { }

	// RVA: 0x5C439C4 Offset: 0x5C439C4 VA: 0x5C439C4 Slot: 338
	public virtual void SetFlightRoam(bool JBIJFIGOFMH) { }

	// RVA: 0x5C43E94 Offset: 0x5C43E94 VA: 0x5C43E94 Slot: 339
	public virtual bool CanFlightRoam() { }

	// RVA: 0x5C43FAC Offset: 0x5C43FAC VA: 0x5C43FAC
	public void UpdateFlightRoamData(NBFIGIKJGOF EAGECFPGCCI) { }

	// RVA: 0x5C43E20 Offset: 0x5C43E20 VA: 0x5C43E20
	public ABHKOFHDAHM GetFlightRoamData() { }

	// RVA: 0x5BC948C Offset: 0x5BC948C VA: 0x5BC948C
	public bool get_isOnFloatingLand() { }

	// RVA: 0x5C44038 Offset: 0x5C44038 VA: 0x5C44038
	public byte get_floatingLandColorIndex() { }

	// RVA: 0x5C44094 Offset: 0x5C44094 VA: 0x5C44094
	public bool get_isWaitJoinFloatingLand() { }

	// RVA: 0x5C440F8 Offset: 0x5C440F8 VA: 0x5C440F8
	public int get_waitFloatingLandTime() { }

	// RVA: 0x5C44158 Offset: 0x5C44158 VA: 0x5C44158
	public void OnJoinFloatingLand(byte FAKOAIIIDMI) { }

	// RVA: 0x5C443B4 Offset: 0x5C443B4 VA: 0x5C443B4
	public void OnLeaveFloatingLand() { }

	// RVA: 0x5C44550 Offset: 0x5C44550 VA: 0x5C44550
	public void OnSuccessOnFloatingLand() { }

	// RVA: 0x5C447D8 Offset: 0x5C447D8 VA: 0x5C447D8
	public void OnWaitJoinFloatingLand(int DNABCNBGLLP) { }

	// RVA: 0x5C44900 Offset: 0x5C44900 VA: 0x5C44900
	public void OnLeaveWaitFloatingLand() { }

	// RVA: 0x5C44A0C Offset: 0x5C44A0C VA: 0x5C44A0C
	public void FaceSafeZoneCenter() { }

	// RVA: 0x5C44C34 Offset: 0x5C44C34 VA: 0x5C44C34
	public FKPEAAGBOAH get_FoldWingItemWearing() { }

	// RVA: 0x5C44C94 Offset: 0x5C44C94 VA: 0x5C44C94
	public void set_FoldWingItemWearing(FKPEAAGBOAH JMBIHKHIHFF) { }

	// RVA: 0x5C44E3C Offset: 0x5C44E3C VA: 0x5C44E3C
	public bool get_HasSnowOwl() { }

	// RVA: 0x5C44FAC Offset: 0x5C44FAC VA: 0x5C44FAC
	public bool get_IsWearingFoldWing() { }

	// RVA: 0x5BFCA34 Offset: 0x5BFCA34 VA: 0x5BFCA34
	public FoldWingConfigData get_FoldWingData() { }

	// RVA: 0x5C45028 Offset: 0x5C45028 VA: 0x5C45028
	public bool IsShowingFoldWingModel() { }

	// RVA: 0x5BFC90C Offset: 0x5BFC90C VA: 0x5BFC90C
	public bool IsFoldWingGliding() { }

	// RVA: 0x5BFC9A0 Offset: 0x5BFC9A0 VA: 0x5BFC9A0
	public bool IsFoldWingGlideFalling() { }

	// RVA: 0x5C450DC Offset: 0x5C450DC VA: 0x5C450DC
	private bool BHDGPHABEHJ() { }

	// RVA: 0x5C45248 Offset: 0x5C45248 VA: 0x5C45248
	public bool get_IsReadyToGlide() { }

	// RVA: 0x5C452C8 Offset: 0x5C452C8 VA: 0x5C452C8
	public void set_IsReadyToGlide(bool JMBIHKHIHFF) { }

	// RVA: 0x5C45464 Offset: 0x5C45464 VA: 0x5C45464 Slot: 340
	public virtual bool RequestStopFoldWing() { }

	// RVA: 0x5C454E8 Offset: 0x5C454E8 VA: 0x5C454E8
	private void JHKEFMGCJHN() { }

	// RVA: 0x5C45A84 Offset: 0x5C45A84 VA: 0x5C45A84
	private void PJPJCBAMJKF(uint KBIIDBAKGBJ, ResourceID BPKHAGEHPGH, GameObject NKIMHOHELFB) { }

	// RVA: 0x5B2E09C Offset: 0x5B2E09C VA: 0x5B2E09C
	private void BHDMJDCMGLE() { }

	// RVA: 0x5C45C48 Offset: 0x5C45C48 VA: 0x5C45C48
	private void PGFNILFJIPH(ResourceID HJLKOPNDBLO) { }

	// RVA: 0x5B2E234 Offset: 0x5B2E234 VA: 0x5B2E234
	private void GLBLEKMDENA(bool EAFHPNNIGKF) { }

	// RVA: 0x5C45D60 Offset: 0x5C45D60 VA: 0x5C45D60
	private bool OODFMHGCPCN() { }

	// RVA: 0x5C45FD4 Offset: 0x5C45FD4 VA: 0x5C45FD4
	protected void EBMIKHBCJBB(bool AHOPPEMGDOG) { }

	// RVA: 0x5C4681C Offset: 0x5C4681C VA: 0x5C4681C
	private void DBJGMMACNAP() { }

	[IDTag(1)]
	// RVA: 0x5C46154 Offset: 0x5C46154 VA: 0x5C46154
	public void ShowFoldWingModel() { }

	[IDTag(0)]
	// RVA: 0x5C46914 Offset: 0x5C46914 VA: 0x5C46914
	public void ShowFoldWingModel(FKPEAAGBOAH CDGBOGOPNGN) { }

	// RVA: 0x5C45810 Offset: 0x5C45810 VA: 0x5C45810
	public bool TryGetSnowOwlFlightAnimation(out AnimationID EACFPDMKJBL, out float JLOEJDIKKGO) { }

	// RVA: 0x5C462C4 Offset: 0x5C462C4 VA: 0x5C462C4
	public bool PlaySnowOwlFlightAnimation() { }

	// RVA: 0x5B732C0 Offset: 0x5B732C0 VA: 0x5B732C0
	private void OFKBMHLBFGD(string CDNNPFGBNJO) { }

	// RVA: 0x5B81DE8 Offset: 0x5B81DE8 VA: 0x5B81DE8
	private void HHILLLNGMKL() { }

	// RVA: 0x5C47400 Offset: 0x5C47400 VA: 0x5C47400
	public void HideFoldWingModel() { }

	// RVA: 0x5C476B8 Offset: 0x5C476B8 VA: 0x5C476B8
	public void OnStopGliding() { }

	// RVA: 0x5C48064 Offset: 0x5C48064 VA: 0x5C48064
	public void OnStartGliding() { }

	// RVA: 0x5BD4180 Offset: 0x5BD4180 VA: 0x5BD4180
	internal bool FLOHHBLPIIN() { }

	// RVA: 0x5C48C5C Offset: 0x5C48C5C VA: 0x5C48C5C
	public static uint get_DefaultFollowMoveEmoteID() { }

	// RVA: 0x5C48D4C Offset: 0x5C48D4C VA: 0x5C48D4C
	public static bool IsPaidFollowMoveEmote(uint HBPOJMNDCDH) { }

	// RVA: 0x5C48E44 Offset: 0x5C48E44 VA: 0x5C48E44
	private uint NLKKMIGKCAB() { }

	// RVA: 0x5C48EDC Offset: 0x5C48EDC VA: 0x5C48EDC
	private uint BPJMOCHOCAE(uint CNJHMCPPIIG) { }

	// RVA: 0x5BD3B48 Offset: 0x5BD3B48 VA: 0x5BD3B48
	private uint PCIBIINFONB(uint BHKFJAJCLPG) { }

	// RVA: 0x5C49040 Offset: 0x5C49040 VA: 0x5C49040
	private uint OPFCJANFJNP(uint BHKFJAJCLPG, uint OJBPFEPEMFG) { }

	// RVA: 0x5C49170 Offset: 0x5C49170 VA: 0x5C49170
	protected bool FGLPAHIECFA(uint BHKFJAJCLPG) { }

	// RVA: 0x5C49730 Offset: 0x5C49730 VA: 0x5C49730
	public HMGPJFPFGNN get_FollowEmoteTeamID() { }

	// RVA: 0x5C4979C Offset: 0x5C4979C VA: 0x5C4979C
	public HMGPJFPFGNN get_FollowEmoteLeaderID() { }

	// RVA: 0x5C4980C Offset: 0x5C4980C VA: 0x5C4980C
	private bool EHOPNLHMKJM(uint NIGFHEGHLIF) { }

	// RVA: 0x5C498DC Offset: 0x5C498DC VA: 0x5C498DC
	public static bool IsFollowMoveEmoteSkinBypassScene() { }

	// RVA: 0x5C499F4 Offset: 0x5C499F4 VA: 0x5C499F4
	public bool CanShowEmoteSkin(uint NIGFHEGHLIF) { }

	// RVA: 0x5C49AE0 Offset: 0x5C49AE0 VA: 0x5C49AE0
	public EBLOHCPPINK get_FollowMode() { }

	// RVA: 0x5C49B38 Offset: 0x5C49B38 VA: 0x5C49B38
	private EBLOHCPPINK KLDJMLACNNK() { }

	// RVA: 0x5C49D54 Offset: 0x5C49D54 VA: 0x5C49D54
	private bool FGMBKEJGNMP(HMGPJFPFGNN GEHHBKABPIH) { }

	// RVA: 0x5C4A144 Offset: 0x5C4A144 VA: 0x5C4A144
	internal bool FBKOCFNHEGD(HMGPJFPFGNN GEHHBKABPIH) { }

	// RVA: 0x5B9FCB8 Offset: 0x5B9FCB8 VA: 0x5B9FCB8
	public bool get_IsFollowing() { }

	// RVA: 0x5C4A4C8 Offset: 0x5C4A4C8 VA: 0x5C4A4C8
	public bool get_IsFollowEmoteActiveLeader() { }

	// RVA: 0x5C4A550 Offset: 0x5C4A550 VA: 0x5C4A550
	public bool get_ShouldShowFollowEmoteDriverEntryAfterBreak() { }

	// RVA: 0x5C4A5B4 Offset: 0x5C4A5B4 VA: 0x5C4A5B4
	public bool get_ShouldSuppressFollowEmoteFirstFollowBubble() { }

	// RVA: 0x5C4A618 Offset: 0x5C4A618 VA: 0x5C4A618
	public bool CanBeFollowEmoteTarget() { }

	// RVA: 0x5C4A7E0 Offset: 0x5C4A7E0 VA: 0x5C4A7E0
	private bool PJNNDCNCCMB() { }

	// RVA: 0x5C4A8BC Offset: 0x5C4A8BC VA: 0x5C4A8BC
	private bool CKGMNEEGNAC() { }

	// RVA: 0x5C4AA84 Offset: 0x5C4AA84 VA: 0x5C4AA84
	internal void DIABMFPJHAN() { }

	// RVA: 0x5BDCE14 Offset: 0x5BDCE14 VA: 0x5BDCE14
	private void LDLGHBPGLPC() { }

	// RVA: 0x5C4AADC Offset: 0x5C4AADC VA: 0x5C4AADC
	private void HNDDFCILIKD() { }

	// RVA: 0x5C4AD20 Offset: 0x5C4AD20 VA: 0x5C4AD20
	private void PCDPAAPOFLF() { }

	// RVA: 0x5B590B8 Offset: 0x5B590B8 VA: 0x5B590B8
	private bool KPNHABMIAPH(Player CCPIDIPIAJB) { }

	// RVA: 0x5C4B06C Offset: 0x5C4B06C VA: 0x5C4B06C
	public bool TryRequestJoinFollowMoveEmote(HMGPJFPFGNN CFIBGDPNLHI) { }

	// RVA: 0x5C4B964 Offset: 0x5C4B964 VA: 0x5C4B964
	private bool EPBDOBONEAI() { }

	// RVA: 0x5C4B9BC Offset: 0x5C4B9BC VA: 0x5C4B9BC
	public bool IsFollowMoveBecomeLeaderBlockedState() { }

	// RVA: 0x5C4BB40 Offset: 0x5C4BB40 VA: 0x5C4BB40
	private bool HNIOJAAFCNL() { }

	// RVA: 0x5C4BD28 Offset: 0x5C4BD28 VA: 0x5C4BD28
	private void JPMBEJELGKG() { }

	// RVA: 0x5B71E24 Offset: 0x5B71E24 VA: 0x5B71E24
	public bool IsInFollowEmoteState() { }

	// RVA: 0x5BD3A98 Offset: 0x5BD3A98 VA: 0x5BD3A98
	public bool IsFollowEmotePassenger() { }

	// RVA: 0x5C4BE00 Offset: 0x5C4BE00 VA: 0x5C4BE00
	public bool IsOutOfControlBlockingPickup() { }

	// RVA: 0x5B9ED9C Offset: 0x5B9ED9C VA: 0x5B9ED9C
	public bool HasPredictedExitFollowLocally() { }

	// RVA: 0x5C4BEC0 Offset: 0x5C4BEC0 VA: 0x5C4BEC0
	public bool ShouldPreservePredictedFollowExitPose() { }

	// RVA: 0x5B59630 Offset: 0x5B59630 VA: 0x5B59630
	public bool CanShowEmoteJoinHudAction() { }

	// RVA: 0x5B6698C Offset: 0x5B6698C VA: 0x5B6698C
	public bool CanShowFerrisWheelHudAction() { }

	// RVA: 0x5B58FC4 Offset: 0x5B58FC4 VA: 0x5B58FC4
	public bool CanShowFollowMoveEmoteJoinHudAction() { }

	// RVA: 0x5C4C1B0 Offset: 0x5C4C1B0 VA: 0x5C4C1B0
	public bool CanShowFollowMoveEmoteJoinHudActionForTarget(uint ALHLOGHNGIC) { }

	// RVA: 0x5C4C2F0 Offset: 0x5C4C2F0 VA: 0x5C4C2F0
	private void NDDCADFAKIF() { }

	// RVA: 0x5C4C608 Offset: 0x5C4C608 VA: 0x5C4C608
	public bool IsFollowEmoteLeaderPlayingPaidMoveEmote() { }

	// RVA: 0x5C4C8B0 Offset: 0x5C4C8B0 VA: 0x5C4C8B0
	public bool IsFollowEmoteButtonBlocked(bool EEPFKAAMOCF = false) { }

	// RVA: 0x5C4CA88 Offset: 0x5C4CA88 VA: 0x5C4CA88
	public bool CanRequestFollowEmoteDriver(bool EEPFKAAMOCF = true) { }

	// RVA: 0x5C4CB68 Offset: 0x5C4CB68 VA: 0x5C4CB68
	public bool TryRequestFollowEmoteDriver() { }

	// RVA: 0x5C4D088 Offset: 0x5C4D088 VA: 0x5C4D088
	public bool TryRequestFollowEmoteDriverByFollowMoveButton() { }

	// RVA: 0x5C4D224 Offset: 0x5C4D224 VA: 0x5C4D224
	public bool TryRequestFollowEmoteDriverByEmotionItem(uint HBPOJMNDCDH) { }

	// RVA: 0x5C4CD14 Offset: 0x5C4CD14 VA: 0x5C4CD14
	private void NKAPEKOHAHN() { }

	[IDTag(1)]
	// RVA: 0x5C4D5B8 Offset: 0x5C4D5B8 VA: 0x5C4D5B8
	public void SetFollowTarget(HMGPJFPFGNN CCPIDIPIAJB) { }

	[IDTag(0)]
	// RVA: 0x5C4D6B0 Offset: 0x5C4D6B0 VA: 0x5C4D6B0
	public void SetFollowTarget(HMGPJFPFGNN CCPIDIPIAJB, HMGPJFPFGNN MEKEKFPNCEF) { }

	// RVA: 0x5C4D8B8 Offset: 0x5C4D8B8 VA: 0x5C4D8B8
	public void SetFollowEmoteActiveLeaderFlag(bool JCJICEOADFH) { }

	// RVA: 0x5C4D95C Offset: 0x5C4D95C VA: 0x5C4D95C
	public void SetFollowMode(EBLOHCPPINK MCKPAINKNPJ, bool KFICMEEBAKJ = false) { }

	// RVA: 0x5C3878C Offset: 0x5C3878C VA: 0x5C3878C
	public void RequestCancelFollow(bool PBPMODFFPHD = false) { }

	// RVA: 0x5C4E1D4 Offset: 0x5C4E1D4 VA: 0x5C4E1D4
	private void NPOGMHBAMCE(CIHPKKHNGCH JNHAGFAKJPF) { }

	// RVA: 0x5C4E0F0 Offset: 0x5C4E0F0 VA: 0x5C4E0F0
	private bool BIHEJFHFDKE(CIHPKKHNGCH JNHAGFAKJPF) { }

	// RVA: 0x5C4E2A8 Offset: 0x5C4E2A8 VA: 0x5C4E2A8
	private CIHPKKHNGCH LIPBPBPDEEH() { }

	// RVA: 0x5B9FD1C Offset: 0x5B9FD1C VA: 0x5B9FD1C
	public void TryReportLeaderFollowEmoteActionInterrupt(CIHPKKHNGCH JNHAGFAKJPF = 15) { }

	// RVA: 0x5C4E544 Offset: 0x5C4E544 VA: 0x5C4E544
	public void CancelFollowEmoteByOperationInput(bool LAJLMBHAOAK = true) { }

	// RVA: 0x5C4E72C Offset: 0x5C4E72C VA: 0x5C4E72C
	public void PredictExitFollowLocally() { }

	// RVA: 0x5C4EA34 Offset: 0x5C4EA34 VA: 0x5C4EA34
	public bool TryPredictExitFollowToPose(JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5C4EBDC Offset: 0x5C4EBDC VA: 0x5C4EBDC
	public bool get_IsFollowJumpPoseLocked() { }

	// RVA: 0x5C4ECA8 Offset: 0x5C4ECA8 VA: 0x5C4ECA8
	public bool TryConsumeFollowPoseInput(JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5C4EDC8 Offset: 0x5C4EDC8 VA: 0x5C4EDC8
	public void RequestFollowJump() { }

	// RVA: 0x5C4BF7C Offset: 0x5C4BF7C VA: 0x5C4BF7C
	private bool OPAALOLMFGI() { }

	// RVA: 0x5C4EF4C Offset: 0x5C4EF4C VA: 0x5C4EF4C
	public void InterruptFollowMoveEmoteOnTeleport() { }

	// RVA: 0x5B71ED8 Offset: 0x5B71ED8 VA: 0x5B71ED8
	public void CancelFollow(bool PBPMODFFPHD = false) { }

	// RVA: 0x5C4EFF8 Offset: 0x5C4EFF8 VA: 0x5C4EFF8
	private void ALDMFEKCPDH(bool PBPMODFFPHD = false) { }

	// RVA: 0x5C4F694 Offset: 0x5C4F694 VA: 0x5C4F694
	private void FGAMECIMHMJ(bool GICAGAMIGBC, bool PBPMODFFPHD) { }

	// RVA: 0x5C4DC90 Offset: 0x5C4DC90 VA: 0x5C4DC90
	private void BIPBIFJPHFO(EBLOHCPPINK GDEBNELPPMG, bool JCJICEOADFH) { }

	// RVA: 0x5C4FB00 Offset: 0x5C4FB00 VA: 0x5C4FB00
	private void GCMNIHMFLIM() { }

	// RVA: 0x5B9E884 Offset: 0x5B9E884 VA: 0x5B9E884
	public void TryCancelFollowEmoteForOperationInput() { }

	// RVA: 0x5C4FBA8 Offset: 0x5C4FBA8 VA: 0x5C4FBA8
	public void InterruptFollowEmoteOnIceWallRelease() { }

	// RVA: 0x5C4FCC8 Offset: 0x5C4FCC8 VA: 0x5C4FCC8
	public void LeaveFollowAndStopEmoteOnStealthEnter() { }

	// RVA: 0x5B96330 Offset: 0x5B96330 VA: 0x5B96330
	public void InterruptFollowEmoteOnLeaderFire(LLKBKJNHFAO KLICAHOKIPO) { }

	// RVA: 0x5C4FDF0 Offset: 0x5C4FDF0 VA: 0x5C4FDF0
	internal static bool PDJPOGIGALB(LLKBKJNHFAO KLICAHOKIPO) { }

	// RVA: 0x5C4FEA8 Offset: 0x5C4FEA8 VA: 0x5C4FEA8
	public bool TryLeaveFollowMoveEmoteForSightToggle(LGDPEFPFOBK GEJJCKLJBDB, JDGEPLPBDMC GFGIDOPGHDG) { }

	// RVA: 0x5C5004C Offset: 0x5C5004C VA: 0x5C5004C
	public bool TryLeaveFollowMoveEmoteForFire(JDGEPLPBDMC GFGIDOPGHDG) { }

	// RVA: 0x5C4D474 Offset: 0x5C4D474 VA: 0x5C4D474
	public bool RequestDisbandFollowTeamAsLeader() { }

	// RVA: 0x5C4E664 Offset: 0x5C4E664 VA: 0x5C4E664
	public bool RequestStopFollowLeaderEmoteKeepQueue() { }

	// RVA: 0x5C501E4 Offset: 0x5C501E4 VA: 0x5C501E4
	public void ApplyServerFollowMoveEmoteStop() { }

	// RVA: 0x5C4CD74 Offset: 0x5C4CD74 VA: 0x5C4CD74
	public void RequestPlayFollowDriverEmote(uint HBPOJMNDCDH = 0, bool LKFOJNAHPFI = false) { }

	// RVA: 0x5C504E0 Offset: 0x5C504E0 VA: 0x5C504E0
	private bool PGKAMDIICNE() { }

	// RVA: 0x5C4AE5C Offset: 0x5C4AE5C VA: 0x5C4AE5C
	private void FDOJNJPDBPK() { }

	// RVA: 0x5C50178 Offset: 0x5C50178 VA: 0x5C50178
	private void LEFCAAODHCK() { }

	// RVA: 0x5C50788 Offset: 0x5C50788 VA: 0x5C50788
	private bool KPPJIMANAMP() { }

	// RVA: 0x5C50638 Offset: 0x5C50638 VA: 0x5C50638
	private bool BFOHBCAKMPI() { }

	// RVA: 0x5C506B8 Offset: 0x5C506B8 VA: 0x5C506B8
	private bool CHCOMIKBGJD() { }

	// RVA: 0x5C509F0 Offset: 0x5C509F0 VA: 0x5C509F0
	private bool KGIBNEHLEIK() { }

	// RVA: 0x5C4A9CC Offset: 0x5C4A9CC VA: 0x5C4A9CC
	private bool FJJFHFHADDE() { }

	// RVA: 0x5C50878 Offset: 0x5C50878 VA: 0x5C50878
	private bool CFOKFFIDKLB() { }

	// RVA: 0x5C50B18 Offset: 0x5C50B18 VA: 0x5C50B18
	private bool INKBJJHKEJL() { }

	// RVA: 0x5C4DE98 Offset: 0x5C4DE98 VA: 0x5C4DE98
	private void LEOAHDDBKOP() { }

	// RVA: 0x5C4F964 Offset: 0x5C4F964 VA: 0x5C4F964
	private static void DKKKMFGFOEH(HMGPJFPFGNN ALHLOGHNGIC) { }

	// RVA: 0x5C50B98 Offset: 0x5C50B98 VA: 0x5C50B98
	internal static void HAICHHPGDPA(HMGPJFPFGNN ALHLOGHNGIC) { }

	// RVA: 0x5C50320 Offset: 0x5C50320 VA: 0x5C50320
	private void FPOIEACJJFP() { }

	// RVA: 0x5C50C74 Offset: 0x5C50C74 VA: 0x5C50C74
	private bool DPJPEIKDKEF(HMGPJFPFGNN CFIBGDPNLHI, out string CIBAJFNNCND) { }

	// RVA: 0x5C51554 Offset: 0x5C51554 VA: 0x5C51554
	public bool CanRequestJoinOtherFollowEmote(HMGPJFPFGNN CFIBGDPNLHI, bool CAEGAAADOBD = false) { }

	// RVA: 0x5C4B3F0 Offset: 0x5C4B3F0 VA: 0x5C4B3F0
	public void RequestJoinOtherFollowEmote(uint DCHNCGFFOFM) { }

	// RVA: 0x5C516F4 Offset: 0x5C516F4 VA: 0x5C516F4
	private bool GCMCMFCDCBL() { }

	// RVA: 0x5C517E4 Offset: 0x5C517E4 VA: 0x5C517E4
	public void EnsureCabinVisibleForFollowEmote() { }

	// RVA: 0x5C518F8 Offset: 0x5C518F8 VA: 0x5C518F8
	private Player MMKKIHFBKGA() { }

	// RVA: 0x5C51A68 Offset: 0x5C51A68 VA: 0x5C51A68
	private bool LCBKIIAJPDA(uint GCNEOBLDBEE, Player ABOIEBPGOPA, out float JLOEJDIKKGO) { }

	// RVA: 0x5BDC940 Offset: 0x5BDC940 VA: 0x5BDC940
	private float OIBHCHIHOEP(uint GCNEOBLDBEE) { }

	// RVA: 0x5C51DE8 Offset: 0x5C51DE8 VA: 0x5C51DE8
	private void DICAPIOCCIC() { }

	// RVA: 0x5C37B10 Offset: 0x5C37B10 VA: 0x5C37B10
	private void KKCMBDOEECI() { }

	// RVA: 0x5BDC9CC Offset: 0x5BDC9CC VA: 0x5BDC9CC
	private void GBIFCKKPFBI(uint DEKJCDHOMCE, ResourceID CJJCFJPPEHE, float JLOEJDIKKGO) { }

	// RVA: 0x5C522F8 Offset: 0x5C522F8 VA: 0x5C522F8
	public void ReplayMoveEmoteForPoseChange() { }

	// RVA: 0x5C527B8 Offset: 0x5C527B8 VA: 0x5C527B8
	private void PPBNHILDEPL() { }

	// RVA: 0x5C37F34 Offset: 0x5C37F34 VA: 0x5C37F34
	private void NDLPHKNMLOE() { }

	// RVA: 0x5C52404 Offset: 0x5C52404 VA: 0x5C52404
	private bool GENPBPGEOJO(uint HBPOJMNDCDH, bool CMINIBEAGMB = false) { }

	// RVA: 0x5C51EBC Offset: 0x5C51EBC VA: 0x5C51EBC
	private bool BHHLDLGKDDH(float JLOEJDIKKGO) { }

	// RVA: 0x5C528B4 Offset: 0x5C528B4 VA: 0x5C528B4
	private void BHIAAJFKPCK(uint HBPOJMNDCDH) { }

	// RVA: 0x5C529FC Offset: 0x5C529FC VA: 0x5C529FC
	private bool NKPDPINDNNO(uint CGDPCDLMMNE) { }

	// RVA: 0x5C52B70 Offset: 0x5C52B70 VA: 0x5C52B70
	private void JCCBHNILELP(uint HBPOJMNDCDH, int HHCIIONKMIC, bool LFAHLDOJJAB, uint FFDBPLHHLMK = 0) { }

	// RVA: 0x5BD3054 Offset: 0x5BD3054 VA: 0x5BD3054
	internal bool DIGEMABPCBO() { }

	// RVA: 0x5C492B8 Offset: 0x5C492B8 VA: 0x5C492B8
	public void PlayFollowMoveEmote(uint KEKDMJBGJNA = 0, int HHCIIONKMIC = -1, bool AHPCFBBMODN = true, Player KHJBOLAOENH) { }

	// RVA: 0x5C52EC4 Offset: 0x5C52EC4 VA: 0x5C52EC4
	private void BPFGEIEHGII(uint HBPOJMNDCDH, int HHCIIONKMIC, bool AHPCFBBMODN, uint FFDBPLHHLMK) { }

	// RVA: 0x5C53070 Offset: 0x5C53070 VA: 0x5C53070
	public void PlayFollowEmoteSound() { }

	// RVA: 0x5C53214 Offset: 0x5C53214 VA: 0x5C53214
	public void UpdateFollowEmoteSound() { }

	// RVA: 0x5B71FEC Offset: 0x5B71FEC VA: 0x5B71FEC
	public void StopFollowEmoteSound() { }

	// RVA: 0x5C3802C Offset: 0x5C3802C VA: 0x5C3802C
	public void ChangeFollowEmoteCamera(bool FEAKNICFIJP) { }

	// RVA: 0x5C4E820 Offset: 0x5C4E820 VA: 0x5C4E820
	public void StopAnimPlay(bool GDDJIHNEMKL = false, bool NFLOKEJKJMJ = false) { }

	// RVA: 0x5C538D0 Offset: 0x5C538D0 VA: 0x5C538D0
	private void INFABONJJOM() { }

	// RVA: 0x5B7121C Offset: 0x5B7121C VA: 0x5B7121C
	public bool CheckFollowEmoteInterrupt() { }

	// RVA: 0x5C53AFC Offset: 0x5C53AFC VA: 0x5C53AFC
	public void InterruptFollowEmoteOnMovePlatformTouch() { }

	// RVA: 0x5C53820 Offset: 0x5C53820 VA: 0x5C53820
	internal bool NLPMEGDKEJI() { }

	// RVA: 0x5C53BAC Offset: 0x5C53BAC VA: 0x5C53BAC
	private bool HKHKGMIMHMH() { }

	[IDTag(1)]
	// RVA: 0x5BE643C Offset: 0x5BE643C VA: 0x5BE643C
	public void InterruptFollowEmoteOnSpecialLocomotionEntry() { }

	[IDTag(0)]
	// RVA: 0x5BC2758 Offset: 0x5BC2758 VA: 0x5BC2758
	public void InterruptFollowEmoteOnSpecialLocomotionEntry(CIHPKKHNGCH JNHAGFAKJPF) { }

	// RVA: 0x5B491E4 Offset: 0x5B491E4 VA: 0x5B491E4
	private void OHBHGCABHGN() { }

	// RVA: 0x5C53D1C Offset: 0x5C53D1C VA: 0x5C53D1C
	private void HJMOBNLFCBO() { }

	// RVA: 0x5C53E04 Offset: 0x5C53E04 VA: 0x5C53E04
	internal bool NBFMDJFBJFB(OMPOJBBGNGE EAGECFPGCCI, out HMGPJFPFGNN CPLLFPJFFMB) { }

	// RVA: 0x5C550B8 Offset: 0x5C550B8 VA: 0x5C550B8
	internal void PBHPNEKMDGD() { }

	// RVA: 0x5C54250 Offset: 0x5C54250 VA: 0x5C54250
	private void PPAEEEAFLKK(OMPOJBBGNGE EAGECFPGCCI) { }

	// RVA: 0x5C54500 Offset: 0x5C54500 VA: 0x5C54500
	private bool AEFBILNFOMD(OMPOJBBGNGE EAGECFPGCCI, out HMGPJFPFGNN IACKGILLKLN) { }

	// RVA: 0x5C54BA8 Offset: 0x5C54BA8 VA: 0x5C54BA8
	private void NJAMMIICBIO(OMPOJBBGNGE EAGECFPGCCI) { }

	// RVA: 0x5C551CC Offset: 0x5C551CC VA: 0x5C551CC
	private void FAAKDFBADPE(Player MEKEKFPNCEF) { }

	// RVA: 0x5C5550C Offset: 0x5C5550C VA: 0x5C5550C
	private bool BMDOLIMHKBK(HMGPJFPFGNN IACKGILLKLN, HMGPJFPFGNN GEHHBKABPIH, int MLEFOEAPCJC) { }

	// RVA: 0x5C52DB8 Offset: 0x5C52DB8 VA: 0x5C52DB8
	private uint IDAKHANAELL() { }

	// RVA: 0x5C557A8 Offset: 0x5C557A8 VA: 0x5C557A8
	private void IDHLHHFAPHH(uint KNLCPOHBCGB) { }

	[IteratorStateMachine]
	// RVA: 0x5C55B78 Offset: 0x5C55B78 VA: 0x5C55B78
	private IEnumerator NJKGHMKDAPN() { }

	// RVA: 0x5C55964 Offset: 0x5C55964 VA: 0x5C55964
	private void MGPCBKMNGMF(uint KNLCPOHBCGB) { }

	// RVA: 0x5C55C24 Offset: 0x5C55C24 VA: 0x5C55C24
	private void NBNHPMLGGCL(uint KNLCPOHBCGB, Player KHJBOLAOENH) { }

	// RVA: 0x5C55E24 Offset: 0x5C55E24 VA: 0x5C55E24
	private bool EJMEOGBKHDK(uint DMIEAEBGMJK) { }

	// RVA: 0x5C55F54 Offset: 0x5C55F54 VA: 0x5C55F54
	private bool PCOLEBJGCEE(uint KNLCPOHBCGB) { }

	// RVA: 0x5C55328 Offset: 0x5C55328 VA: 0x5C55328
	private void OPGIDIJGOMO(HMGPJFPFGNN IACKGILLKLN, HMGPJFPFGNN GEHHBKABPIH, int MLEFOEAPCJC) { }

	// RVA: 0x5C54710 Offset: 0x5C54710 VA: 0x5C54710
	private void ACGBGOKODFB(HMGPJFPFGNN IACKGILLKLN, HMGPJFPFGNN GEHHBKABPIH, uint NIGFHEGHLIF, int MLEFOEAPCJC) { }

	// RVA: 0x5C50264 Offset: 0x5C50264 VA: 0x5C50264
	private void JBGEBKCEBAM() { }

	// RVA: 0x5C502C4 Offset: 0x5C502C4 VA: 0x5C502C4
	private void MNDNFBBDOHD() { }

	// RVA: 0x5C563CC Offset: 0x5C563CC VA: 0x5C563CC
	private void PCDEJDMLNFC(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5C56B2C Offset: 0x5C56B2C VA: 0x5C56B2C
	private void KJEHLOEOIGD() { }

	// RVA: 0x5C49CE4 Offset: 0x5C49CE4 VA: 0x5C49CE4
	private static EBLOHCPPINK LLOENILBIEI(ulong FIADCCLOOML) { }

	// RVA: 0x5C4A064 Offset: 0x5C4A064 VA: 0x5C4A064
	private static HMGPJFPFGNN BJOJGELNBEJ(ulong FIADCCLOOML) { }

	// RVA: 0x5C56560 Offset: 0x5C56560 VA: 0x5C56560
	private static bool IGDNGFEPGOA(ulong FIADCCLOOML) { }

	// RVA: 0x5C565C0 Offset: 0x5C565C0 VA: 0x5C565C0
	private void FKLCNFHJGGE(EBLOHCPPINK MCKPAINKNPJ, HMGPJFPFGNN GEHHBKABPIH, bool IIDDHPEIHKE) { }

	// RVA: 0x5C56CB8 Offset: 0x5C56CB8 VA: 0x5C56CB8
	public Football get_CurFootball() { }

	// RVA: 0x5BB6A50 Offset: 0x5BB6A50 VA: 0x5BB6A50
	public float get_FootballRadius() { }

	// RVA: 0x5B15384 Offset: 0x5B15384 VA: 0x5B15384
	public bool get_IsFootball() { }

	// RVA: 0x5C56D18 Offset: 0x5C56D18 VA: 0x5C56D18
	public void ChangeFootballVerticalSpeed(float HJDJFBHCNLJ) { }

	// RVA: 0x5C56D94 Offset: 0x5C56D94 VA: 0x5C56D94
	private bool OBKNBGOMCMH() { }

	// RVA: 0x5B7A06C Offset: 0x5B7A06C VA: 0x5B7A06C
	private void DACCNEGKDGP(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C57100 Offset: 0x5C57100 VA: 0x5C57100
	public bool IsFootballGrounded() { }

	// RVA: 0x5C572CC Offset: 0x5C572CC VA: 0x5C572CC Slot: 341
	protected virtual void IOOPBODEJGM(Vector3 IIGECNCGHNM) { }

	// RVA: 0x5C57580 Offset: 0x5C57580 VA: 0x5C57580 Slot: 342
	protected virtual void HODJLFFGGBJ(Vector3 IIGECNCGHNM) { }

	// RVA: 0x5C57030 Offset: 0x5C57030 VA: 0x5C57030
	protected void CDMKECDEEDN() { }

	// RVA: 0x5C578E8 Offset: 0x5C578E8 VA: 0x5C578E8 Slot: 343
	protected virtual void LKOBNBOGEBM(float FJEMKCPDAEH) { }

	// RVA: 0x5B40BA8 Offset: 0x5B40BA8 VA: 0x5B40BA8
	public void DelFootBall() { }

	// RVA: 0x5C57AA4 Offset: 0x5C57AA4 VA: 0x5C57AA4 Slot: 344
	protected virtual ResourceID CDCOHJGDKFH() { }

	// RVA: 0x5C57BCC Offset: 0x5C57BCC VA: 0x5C57BCC Slot: 345
	protected virtual void JEPONJNMNNM() { }

	// RVA: 0x5C57C20 Offset: 0x5C57C20 VA: 0x5C57C20 Slot: 346
	protected virtual void HDFLIAKAOGG(LevelTriggerFootball OCLKACJHJOO, bool IAMENMONCDO = false) { }

	// RVA: 0x5C59410 Offset: 0x5C59410 VA: 0x5C59410
	private void CHNDGGPFPMH() { }

	// RVA: 0x5C5953C Offset: 0x5C5953C VA: 0x5C5953C Slot: 347
	protected virtual void FJILIIGPCOK() { }

	// RVA: 0x5C5A078 Offset: 0x5C5A078 VA: 0x5C5A078
	protected void OGCEKCCLPBB() { }

	// RVA: 0x5C5A0F4 Offset: 0x5C5A0F4 VA: 0x5C5A0F4
	public void StopFootball() { }

	// RVA: 0x5B34938 Offset: 0x5B34938 VA: 0x5B34938
	public void SetVisibleForFootball(bool NKBOJPGJGDG) { }

	// RVA: 0x5C5938C Offset: 0x5C5938C VA: 0x5C5938C
	private void HECDHOAMIFJ(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x5C5A160 Offset: 0x5C5A160 VA: 0x5C5A160
	public void OnFootballGoals() { }

	// RVA: 0x5C5A294 Offset: 0x5C5A294 VA: 0x5C5A294
	public void ResetPlayerWardrobeForFootball() { }

	// RVA: 0x5C5A378 Offset: 0x5C5A378 VA: 0x5C5A378
	public void UpdatePlayerWardrobe(uint HPNDPNOFMPL) { }

	// RVA: 0x5C5A6FC Offset: 0x5C5A6FC VA: 0x5C5A6FC Slot: 348
	public virtual float GetFootballAdjustAccForward() { }

	// RVA: 0x5C5A7A8 Offset: 0x5C5A7A8 VA: 0x5C5A7A8 Slot: 349
	public virtual float GetFootballAdjustAccRight() { }

	// RVA: 0x5C5A854 Offset: 0x5C5A854 VA: 0x5C5A854 Slot: 350
	public virtual float GetFootballFadeVelocityXZScale() { }

	// RVA: 0x5C5A900 Offset: 0x5C5A900 VA: 0x5C5A900
	public FootstepMaterial get_FootstepMaterial() { }

	// RVA: 0x5C5AA64 Offset: 0x5C5AA64 VA: 0x5C5AA64
	public void OnFootstepTriggerEnter(Collider IOKLCGOOKLO) { }

	// RVA: 0x5C5ABB0 Offset: 0x5C5ABB0 VA: 0x5C5ABB0
	public void OnFootstepTriggerExit(Collider IOKLCGOOKLO) { }

	// RVA: 0x5C5AC6C Offset: 0x5C5AC6C VA: 0x5C5AC6C
	public bool CanPlayFPPAccurateFireAnim() { }

	// RVA: 0x5C5AD48 Offset: 0x5C5AD48 VA: 0x5C5AD48
	public bool IsFPPControllerMode() { }

	// RVA: 0x5C5AEB8 Offset: 0x5C5AEB8 VA: 0x5C5AEB8
	private bool MPEAOGLAOHM() { }

	// RVA: 0x5C5AF74 Offset: 0x5C5AF74 VA: 0x5C5AF74
	public void UpdateFPPFiringTime(float KBPBPLDHBCA, float JFNNEFJACOK) { }

	// RVA: 0x5C5B374 Offset: 0x5C5B374 VA: 0x5C5B374
	public void UpdateFPPWeaponVibrateRotation(float JFNNEFJACOK) { }

	// RVA: 0x5C5B864 Offset: 0x5C5B864 VA: 0x5C5B864
	private Transform KOOHBCFFNND(Transform DMNLKHIKMBH) { }

	// RVA: 0x5C5B9C4 Offset: 0x5C5B9C4 VA: 0x5C5B9C4
	public void ChangeToFirstPersonMode() { }

	// RVA: 0x5C5CA08 Offset: 0x5C5CA08 VA: 0x5C5CA08
	public void ChangeToThirdPersonControllerMode() { }

	// RVA: 0x5C5CA70 Offset: 0x5C5CA70 VA: 0x5C5CA70
	public void ChangeToThirdPersonMode() { }

	// RVA: 0x5C5D544 Offset: 0x5C5D544 VA: 0x5C5D544
	public void UGCChangeToThirdPersonModel() { }

	// RVA: 0x5C5D830 Offset: 0x5C5D830 VA: 0x5C5D830
	public float GetDashSpeedForFPPMode() { }

	// RVA: 0x5BB6DE0 Offset: 0x5BB6DE0 VA: 0x5BB6DE0
	public float GetFPPFiringDampRadio() { }

	// RVA: 0x5C5D98C Offset: 0x5C5D98C VA: 0x5C5D98C
	public float GetMoveSpeedForFPPMode() { }

	// RVA: 0x5C5B5E0 Offset: 0x5C5B5E0 VA: 0x5C5B5E0
	public LDCDDKOPNDE GetMoveAxisDirection() { }

	// RVA: 0x5C5DB80 Offset: 0x5C5DB80 VA: 0x5C5DB80
	public Vector3 GetFPPIceWallRealPos(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x5B34150 Offset: 0x5B34150 VA: 0x5B34150
	public Player_FPPModel get_PlayerFPPModel() { }

	// RVA: 0x5B21488 Offset: 0x5B21488 VA: 0x5B21488
	public bool get_IsFPPMode() { }

	// RVA: 0x5C5BEF4 Offset: 0x5C5BEF4 VA: 0x5C5BEF4
	public void SwitchToFPPModel() { }

	// RVA: 0x5C5CF20 Offset: 0x5C5CF20 VA: 0x5C5CF20
	public void SwitchToDefault() { }

	// RVA: 0x5C5DD64 Offset: 0x5C5DD64 VA: 0x5C5DD64
	public void AddPlayerFPPModel() { }

	// RVA: 0x5C5E2E0 Offset: 0x5C5E2E0 VA: 0x5C5E2E0 Slot: 351
	public virtual void SwitchIKTarget() { }

	// RVA: 0x5C5E464 Offset: 0x5C5E464 VA: 0x5C5E464 Slot: 352
	public virtual void SetConstantFireLimit() { }

	// RVA: 0x5C5E57C Offset: 0x5C5E57C VA: 0x5C5E57C
	public void UpdateMountWeapon() { }

	// RVA: 0x5C5E788 Offset: 0x5C5E788 VA: 0x5C5E788
	public void SetIKWeight(float IFKFOMIDCDA) { }

	// RVA: 0x5C5E87C Offset: 0x5C5E87C VA: 0x5C5E87C
	public float GetIKWeight() { }

	// RVA: 0x5BBEB74 Offset: 0x5BBEB74 VA: 0x5BBEB74
	public void MountFPPWeaponGameObject(LLKBKJNHFAO HPAKKCNDGNG) { }

	// RVA: 0x5B9DBA8 Offset: 0x5B9DBA8 VA: 0x5B9DBA8
	public void OnUGCInhalerVisiblityChange(bool PGHILIFKALF) { }

	// RVA: 0x5C5E958 Offset: 0x5C5E958 VA: 0x5C5E958
	public void PlayUGCInspectorAnim() { }

	// RVA: 0x5BDA540 Offset: 0x5BDA540 VA: 0x5BDA540
	private void GILEJOIHOLE() { }

	// RVA: 0x5C5EC94 Offset: 0x5C5EC94 VA: 0x5C5EC94
	public void PlayFPPLowHpSound() { }

	// RVA: 0x5B43E88 Offset: 0x5B43E88 VA: 0x5B43E88
	private void EGLJMMEFCBM() { }

	// RVA: 0x5C5E18C Offset: 0x5C5E18C VA: 0x5C5E18C
	public void UpdateFPPPlayerOffset() { }

	// RVA: 0x5B8881C Offset: 0x5B8881C VA: 0x5B8881C
	private void MNMJMJPBBPC() { }

	// RVA: 0x5B8864C Offset: 0x5B8864C VA: 0x5B8864C
	private void ALIJKGIPNLC() { }

	// RVA: 0x5B88734 Offset: 0x5B88734 VA: 0x5B88734
	private void MPICJIDEKDG() { }

	// RVA: 0x5C5EF34 Offset: 0x5C5EF34 VA: 0x5C5EF34
	public void SetKingScanVFX(float HJBOJPKAGEA) { }

	// RVA: 0x5B474CC Offset: 0x5B474CC VA: 0x5B474CC
	public void CloseKingScanVFX() { }

	// RVA: 0x5AFF808 Offset: 0x5AFF808 VA: 0x5AFF808
	public void ShowKingClown(ResourceID BPKHAGEHPGH) { }

	// RVA: 0x5C5F224 Offset: 0x5C5F224 VA: 0x5C5F224
	public void ShowAngelNDemonVfx(byte OFIBLDBCBOI) { }

	// RVA: 0x5C5F668 Offset: 0x5C5F668 VA: 0x5C5F668
	public bool IsWantedPlayer(HMGPJFPFGNN LFAPFFBCNIB) { }

	// RVA: 0x5C5F9BC Offset: 0x5C5F9BC VA: 0x5C5F9BC
	private bool IKCLLHBJJJA() { }

	[IDTag(0)]
	// RVA: 0x5C5FAA4 Offset: 0x5C5FAA4 VA: 0x5C5FAA4
	public bool HasHealingBulletSkill(int HGBPHLJENII, int NIFCGHMALGL) { }

	[IDTag(1)]
	// RVA: 0x5B95DB8 Offset: 0x5B95DB8 VA: 0x5B95DB8
	public bool HasHealingBulletSkill(JLKLCBKGBAO EICBEHJBLLC) { }

	// RVA: 0x5C5FB48 Offset: 0x5C5FB48 VA: 0x5C5FB48
	private void KBHEMOHEHPF(bool GIKMLBGOPLM, uint DBGFGAMEKOA, float JGPEBEGNBGC) { }

	// RVA: 0x5C5FC10 Offset: 0x5C5FC10 VA: 0x5C5FC10
	private bool ADKHCAKGJPJ(float JGPEBEGNBGC) { }

	// RVA: 0x5C5FCE8 Offset: 0x5C5FCE8 VA: 0x5C5FCE8
	private void BLMBOCNJFFL() { }

	// RVA: 0x5C5FD50 Offset: 0x5C5FD50 VA: 0x5C5FD50
	private void LFGPMGAOPMH(LLKBKJNHFAO HPAKKCNDGNG, float COPAOBCFEGG, bool HEGLOODIAAB, ref float CLELPLDOFFI, ref float CKLBMKNBBBJ) { }

	[CompilerGenerated]
	// RVA: 0x5C60030 Offset: 0x5C60030 VA: 0x5C60030
	public LevelDWShield get_CurLevelDWShield() { }

	[CompilerGenerated]
	// RVA: 0x5C60038 Offset: 0x5C60038 VA: 0x5C60038
	public void set_CurLevelDWShield(LevelDWShield JMBIHKHIHFF) { }

	// RVA: 0x5B29D94 Offset: 0x5B29D94 VA: 0x5B29D94
	public void ResetHighFrameParam() { }

	// RVA: 0x5B73B40 Offset: 0x5B73B40 VA: 0x5B73B40
	public bool NeedRunHighFrame() { }

	// RVA: 0x5BE55B8 Offset: 0x5BE55B8 VA: 0x5BE55B8
	public void SkipHighFrameWhileForceSync() { }

	// RVA: 0x5C2DCE4 Offset: 0x5C2DCE4 VA: 0x5C2DCE4
	public void SkipHighFrameRotate() { }

	// RVA: 0x5C600F4 Offset: 0x5C600F4 VA: 0x5C600F4
	public bool IsHighFrameUpdatePosition() { }

	// RVA: 0x5C601A0 Offset: 0x5C601A0 VA: 0x5C601A0
	public void SkipFallingLandCheck() { }

	// RVA: 0x5B7331C Offset: 0x5B7331C VA: 0x5B7331C
	public void ResetHighFrameFlags() { }

	// RVA: 0x5B48A10 Offset: 0x5B48A10 VA: 0x5B48A10
	private void OMDFEPMGPEM(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C60298 Offset: 0x5C60298 VA: 0x5C60298
	private void IBJJFDMMODJ(float HAPMPBLEAJC) { }

	// RVA: 0x5C612D4 Offset: 0x5C612D4 VA: 0x5C612D4
	private void PNECNNNNDFB(Vector3 PNEJHAAPLDF) { }

	// RVA: 0x5C604EC Offset: 0x5C604EC VA: 0x5C604EC
	private void DENKGJMCBBA() { }

	// RVA: 0x5B8AC14 Offset: 0x5B8AC14 VA: 0x5B8AC14
	private void BJBCOCDJBON(float JGPEBEGNBGC, float JFNNEFJACOK, bool LJGLFOJDCHA, ref Quaternion JEOAGNPFKGB, ref Vector3 LNOIBEKPEJI, ref bool MFNMJABFPNL) { }

	// RVA: 0x5C629D8 Offset: 0x5C629D8 VA: 0x5C629D8
	public Quaternion UpdateFollowEmoteCameraRotationWithInput(Quaternion KIGHAHKLIFD) { }

	// RVA: 0x5C622D8 Offset: 0x5C622D8 VA: 0x5C622D8
	private bool CFGIHPBBENK() { }

	// RVA: 0x5C62564 Offset: 0x5C62564 VA: 0x5C62564
	private void JLPNFGNOANH(float JGPEBEGNBGC, float JFNNEFJACOK, ref Quaternion JEOAGNPFKGB) { }

	// RVA: 0x5C62C78 Offset: 0x5C62C78 VA: 0x5C62C78
	public bool TryGetHorseAutoDriveSteerByAim(float JGPEBEGNBGC, out float MAHPPOBNBNC) { }

	// RVA: 0x5B8C7B8 Offset: 0x5B8C7B8 VA: 0x5B8C7B8
	private void NIEAPFHGIIA(Vector3 GIOJIJIAJOI) { }

	// RVA: 0x5C60550 Offset: 0x5C60550 VA: 0x5C60550
	private void CGCDGBINJMN(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C60BF8 Offset: 0x5C60BF8 VA: 0x5C60BF8
	public void UpdateClimbCameraHighFrame(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C60C8C Offset: 0x5C60C8C VA: 0x5C60C8C
	private void JPDGDHMMKLP(float JFNNEFJACOK) { }

	// RVA: 0x5C636D4 Offset: 0x5C636D4 VA: 0x5C636D4
	private bool LFBMNPIMFJE() { }

	// RVA: 0x5C637F0 Offset: 0x5C637F0 VA: 0x5C637F0
	public void UpdateIceWallMakerProcess(ushort JMBIHKHIHFF) { }

	// RVA: 0x5C63958 Offset: 0x5C63958 VA: 0x5C63958
	public void UpdateIceWallMakerExp(ushort PJNPMDCNNCA) { }

	// RVA: 0x5C63A30 Offset: 0x5C63A30 VA: 0x5C63A30
	private void KOGDIFBCDLH(int PJNPMDCNNCA) { }

	// RVA: 0x5B8905C Offset: 0x5B8905C VA: 0x5B8905C
	private void GBBNGEFEDDK() { }

	// RVA: 0x5C63EFC Offset: 0x5C63EFC VA: 0x5C63EFC
	private bool ABEMBNJNLIM() { }

	// RVA: 0x5C641E4 Offset: 0x5C641E4 VA: 0x5C641E4
	private void MNBBIKJAHFA(float AFOMHPHOFDP) { }

	// RVA: 0x5C63E5C Offset: 0x5C63E5C VA: 0x5C63E5C
	private float MMDPLFPNPHF() { }

	// RVA: 0x5C63868 Offset: 0x5C63868 VA: 0x5C63868
	private void KEBNACODECF(int PJNPMDCNNCA, bool IAMENMONCDO = true) { }

	// RVA: 0x5C64344 Offset: 0x5C64344 VA: 0x5C64344
	private bool DCIKGGGCCKP() { }

	// RVA: 0x5C644DC Offset: 0x5C644DC VA: 0x5C644DC
	public void OnIceWallCountChange(int MDAPKEGMOFA) { }

	// RVA: 0x5C6453C Offset: 0x5C6453C VA: 0x5C6453C
	public int get_IceWallMakerProcess() { }

	// RVA: 0x5C645B4 Offset: 0x5C645B4 VA: 0x5C645B4
	public int get_IceWallMakerExp() { }

	// RVA: 0x5C64614 Offset: 0x5C64614 VA: 0x5C64614
	public int get_NewIceWallCount() { }

	// RVA: 0x5C64674 Offset: 0x5C64674 VA: 0x5C64674
	public float get_IceWallMakerChargeMaxModify() { }

	// RVA: 0x5C646D8 Offset: 0x5C646D8 VA: 0x5C646D8
	public void SetUGCIceWallMakerChargeMaxModify(float JMBIHKHIHFF) { }

	// RVA: 0x5C6447C Offset: 0x5C6447C VA: 0x5C6447C
	public uint IceWallLimitedCount() { }

	// RVA: 0x5C643F0 Offset: 0x5C643F0 VA: 0x5C643F0
	private float IIONBDFCKEC() { }

	// RVA: 0x5C6478C Offset: 0x5C6478C VA: 0x5C6478C
	public int GetIceWallFillRemainSeconds() { }

	// RVA: 0x5C648EC Offset: 0x5C648EC VA: 0x5C648EC
	public void SyncIceWallMakerParams(byte MDAPKEGMOFA, ushort KJFCIJHFHHM) { }

	// RVA: 0x5C64974 Offset: 0x5C64974 VA: 0x5C64974
	public void OnIceWallColliderActivated(LevelIceWall HCKKICDAFAH) { }

	// RVA: 0x5C65DB0 Offset: 0x5C65DB0 VA: 0x5C65DB0
	public void OnIceWallColliderRemoved(uint EDGLKCILOPK) { }

	// RVA: 0x5C2DD5C Offset: 0x5C2DD5C VA: 0x5C2DD5C
	public CollisionFlags MoveCharacterControllerWithIceWallGuard(Vector3 IAOGMNJELPC) { }

	// RVA: 0x5C672AC Offset: 0x5C672AC VA: 0x5C672AC
	private void IEGNCHNDBBP(Vector3 DDJNJHKNOED) { }

	// RVA: 0x5C671A0 Offset: 0x5C671A0 VA: 0x5C671A0
	private int FMFOKPMJAJP(Vector3 AHDOFIDALII) { }

	// RVA: 0x5C673D8 Offset: 0x5C673D8 VA: 0x5C673D8
	private bool MPKGLGKPPJD(Player.ADEKJJOBDJK BEPGICKNDCO, ref Player.DLKANKDOOGB GAFEEAKIPGG) { }

	// RVA: 0x5C66368 Offset: 0x5C66368 VA: 0x5C66368
	private bool MPDDNEFHDHG(ref Player.DLKANKDOOGB GAFEEAKIPGG) { }

	// RVA: 0x5C664D8 Offset: 0x5C664D8 VA: 0x5C664D8
	private static bool IAENMDJBFCC(Vector3 LKJPJMBBFNP) { }

	// RVA: 0x5C66B70 Offset: 0x5C66B70 VA: 0x5C66B70
	private bool EGMBCFLGLBJ(Vector3 DDJNJHKNOED, out bool PAKOIGBBKLD) { }

	// RVA: 0x5C670A8 Offset: 0x5C670A8 VA: 0x5C670A8
	private void LOJJEDADLFO(Vector3 DDJNJHKNOED, bool PAKOIGBBKLD) { }

	// RVA: 0x5C661CC Offset: 0x5C661CC VA: 0x5C661CC
	private void LPFIGDCFKPD() { }

	// RVA: 0x5C669F0 Offset: 0x5C669F0 VA: 0x5C669F0
	private bool OPPNLLFGCPN(ref Player.DLKANKDOOGB GAFEEAKIPGG) { }

	// RVA: 0x5C66CE4 Offset: 0x5C66CE4 VA: 0x5C66CE4
	private bool KIHMKICKLCN(Vector3 IPEIHOPGCMG, Vector3 EJNOAAFPGDF, ref Player.DLKANKDOOGB JBIOPKNHHFI, bool MHBKKDGHAMJ, ref Player.DLKANKDOOGB DBLMBJLHKFP) { }

	// RVA: 0x5C665AC Offset: 0x5C665AC VA: 0x5C665AC
	private void CKINCIJHMGB(Vector3 DDJNJHKNOED, bool HJBPJBHHIHJ) { }

	// RVA: 0x5C66228 Offset: 0x5C66228 VA: 0x5C66228
	private void JBPGMOPGDID(int NBDEAPNDDAL) { }

	// RVA: 0x5C65B7C Offset: 0x5C65B7C VA: 0x5C65B7C
	private static int BPKIGAOBLFI() { }

	// RVA: 0x5C6642C Offset: 0x5C6642C VA: 0x5C6642C
	private void CALDDMICEDI() { }

	// RVA: 0x5C65E3C Offset: 0x5C65E3C VA: 0x5C65E3C
	private void PHIGCFAJDFD(int BMAAIPMCDNF) { }

	// RVA: 0x5C65D04 Offset: 0x5C65D04 VA: 0x5C65D04
	private void PLMLFNGNOGN() { }

	// RVA: 0x5C6687C Offset: 0x5C6687C VA: 0x5C6687C
	private Player.DLKANKDOOGB IMHEDBCCLMH(Vector3 DDJNJHKNOED) { }

	// RVA: 0x5C651A8 Offset: 0x5C651A8 VA: 0x5C651A8
	private Player.DLKANKDOOGB HHJHFPEOCEO(Vector3 DDJNJHKNOED) { }

	// RVA: 0x5C679C8 Offset: 0x5C679C8 VA: 0x5C679C8
	private void CMDGJCEINKL() { }

	// RVA: 0x5C67794 Offset: 0x5C67794 VA: 0x5C67794
	private static bool JGEEBCHGBFN(Collider PKINKLNLCAM, Vector3 KNCNKGNCNMF, Vector3 NOLPLNLHCEB, float FNFFHOJHKOD) { }

	// RVA: 0x5C6531C Offset: 0x5C6531C VA: 0x5C6531C
	private static bool HGHFLLPBPEC(Collider PKINKLNLCAM, Vector3 KNCNKGNCNMF, Vector3 NOLPLNLHCEB, float FNFFHOJHKOD) { }

	// RVA: 0x5C67C1C Offset: 0x5C67C1C VA: 0x5C67C1C
	private static bool KPFOANJCEOM(Collider PKINKLNLCAM, Vector3 KNCNKGNCNMF, Vector3 NOLPLNLHCEB, float FNFFHOJHKOD, out Vector3 LJBHKBJGCGM) { }

	// RVA: 0x5C678C4 Offset: 0x5C678C4 VA: 0x5C678C4
	private static bool FEMCKLFHIBH(Player.ADEKJJOBDJK BEPGICKNDCO) { }

	// RVA: 0x5C65498 Offset: 0x5C65498 VA: 0x5C65498
	private static Collider[] IOIJCCAGFDJ(Collider[] NBFGOIHFKEO, int ONEAGNAJAHM) { }

	// RVA: 0x5B2CEC0 Offset: 0x5B2CEC0 VA: 0x5B2CEC0
	private void PNMHKPDNKBD() { }

	// RVA: 0x5B73814 Offset: 0x5B73814 VA: 0x5B73814
	protected void BIGEGEDNGKO() { }

	// RVA: 0x5C6572C Offset: 0x5C6572C VA: 0x5C6572C
	private void OHINNKPDGGK() { }

	// RVA: 0x5C65984 Offset: 0x5C65984 VA: 0x5C65984
	private int MDEMMHFCMFB(uint EDGLKCILOPK) { }

	// RVA: 0x5C65A3C Offset: 0x5C65A3C VA: 0x5C65A3C
	private int FFBNOOOEKAP() { }

	// RVA: 0x5C65AD0 Offset: 0x5C65AD0 VA: 0x5C65AD0
	private int FHLKFBAHBFP() { }

	// RVA: 0x5C67530 Offset: 0x5C67530 VA: 0x5C67530
	private bool NMNFKKHIDNM(Collider PKINKLNLCAM) { }

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	// RVA: 0x5C67DEC Offset: 0x5C67DEC VA: 0x5C67DEC
	internal static void BOAMODDBBNH(string CJIGFHICPDH, object[] AFKEGFJEKNN) { }

	// RVA: 0x5C67F1C Offset: 0x5C67F1C VA: 0x5C67F1C
	public void ClearAutoHitEnemyMarkTarget(string MKAGLAHMEAL = "unspecified") { }

	// RVA: 0x5C68038 Offset: 0x5C68038 VA: 0x5C68038
	public void BindAutoHitEnemyMarkTarget(HMGPJFPFGNN CFIBGDPNLHI) { }

	// RVA: 0x5C682C4 Offset: 0x5C682C4 VA: 0x5C682C4
	internal void GGKLBMICDCE() { }

	// RVA: 0x5C684E0 Offset: 0x5C684E0 VA: 0x5C684E0
	internal void CMCAFEDGPNP(HGLGCJPLLHH LBIACHBMLAA) { }

	// RVA: 0x5C68588 Offset: 0x5C68588 VA: 0x5C68588
	internal void OPPEIEHCEDL(HGLGCJPLLHH LBIACHBMLAA) { }

	// RVA: 0x5B31510 Offset: 0x5B31510 VA: 0x5B31510
	private void MPMPDKNLJFJ() { }

	// RVA: 0x5B2A318 Offset: 0x5B2A318 VA: 0x5B2A318
	private void PMAAEOFEKBP() { }

	// RVA: 0x5C6860C Offset: 0x5C6860C VA: 0x5C6860C
	public Player GetItemMarkParachuteLandingPlayer() { }

	// RVA: 0x5C688D4 Offset: 0x5C688D4 VA: 0x5C688D4
	public bool TryRemoveOwnAssistantMark(IFACBAGHDAE JIPDMJFEHOD, uint NOHEGLFLEKF, uint CGFMLLCHLMK) { }

	// RVA: 0x5C68248 Offset: 0x5C68248 VA: 0x5C68248
	public bool HasOwnPointMark(uint NOHEGLFLEKF) { }

	// RVA: 0x5C68A7C Offset: 0x5C68A7C VA: 0x5C68A7C
	public void OnCabinWaitingEndForItemMark() { }

	// RVA: 0x5C68AE8 Offset: 0x5C68AE8 VA: 0x5C68AE8
	public bool IsItemMarkInFlightPhase() { }

	// RVA: 0x5C68BF4 Offset: 0x5C68BF4 VA: 0x5C68BF4
	private bool EGLMDIJKGJH() { }

	[IDTag(1)]
	// RVA: 0x5C68DB0 Offset: 0x5C68DB0 VA: 0x5C68DB0
	public bool TryRequestMarkEntity(IFACBAGHDAE JIPDMJFEHOD, uint NOHEGLFLEKF, uint CGFMLLCHLMK, Vector3 DDJNJHKNOED, out bool OHHNOPPJJOF, bool ODNKMCBFGGA = true, bool KLOBFJPLPDG = true, EKNIICALKFA PFDFJPEJLFL, bool EAPEIMANEMK = true, bool NPFBDFNHEFM = false) { }

	[IDTag(0)]
	// RVA: 0x5C68ED8 Offset: 0x5C68ED8 VA: 0x5C68ED8
	public bool TryRequestMarkEntity(IFACBAGHDAE JIPDMJFEHOD, uint NOHEGLFLEKF, uint CGFMLLCHLMK, Vector3 DDJNJHKNOED, out bool OHHNOPPJJOF, out bool MOENFBAINIC, bool ODNKMCBFGGA = true, bool KLOBFJPLPDG = true, EKNIICALKFA PFDFJPEJLFL, bool EAPEIMANEMK = true, bool NPFBDFNHEFM = false) { }

	[IDTag(1)]
	// RVA: 0x5C69038 Offset: 0x5C69038 VA: 0x5C69038
	public bool TryRaycastCheckForItemMark(uint INOLKHCMLNA, ref BaseLevelObject APPMHAHFPBG, ref Vector3 MBPOJCNGHAP) { }

	[IDTag(0)]
	// RVA: 0x5C69370 Offset: 0x5C69370 VA: 0x5C69370
	public bool TryRaycastCheckForItemMark(uint INOLKHCMLNA, ref PBJNFPCLIJA APPMHAHFPBG, ref Vector3 MBPOJCNGHAP) { }

	[IDTag(2)]
	// RVA: 0x5C696A8 Offset: 0x5C696A8 VA: 0x5C696A8
	public bool TryRaycastCheckForItemMarkWithScreenPos(uint INOLKHCMLNA, Vector3 KBCGOIADFAF, ref BaseLevelObject APPMHAHFPBG, ref Vector3 MBPOJCNGHAP) { }

	[IDTag(0)]
	// RVA: 0x5C69198 Offset: 0x5C69198 VA: 0x5C69198
	private bool CJACDILIHLL(uint INOLKHCMLNA, Vector3 KBCGOIADFAF, ref BaseLevelObject APPMHAHFPBG, ref Vector3 MBPOJCNGHAP, out bool AEAKLOFDCAF) { }

	[IDTag(1)]
	// RVA: 0x5C69AE4 Offset: 0x5C69AE4 VA: 0x5C69AE4
	public bool TryRaycastCheckForItemMarkWithScreenPos(uint INOLKHCMLNA, Vector3 KBCGOIADFAF, ref PBJNFPCLIJA APPMHAHFPBG, ref Vector3 MBPOJCNGHAP) { }

	[IDTag(0)]
	// RVA: 0x5C69BC8 Offset: 0x5C69BC8 VA: 0x5C69BC8
	public bool TryRaycastCheckForItemMarkWithScreenPos(uint INOLKHCMLNA, Vector3 KBCGOIADFAF, bool NACIADBPHGJ, ref BaseLevelObject ODIKKOBEOHP, ref PBJNFPCLIJA AHMIECEICLA, ref Vector3 MBPOJCNGHAP, out bool AEAKLOFDCAF) { }

	[IDTag(1)]
	// RVA: 0x5C694D0 Offset: 0x5C694D0 VA: 0x5C694D0
	private bool CJACDILIHLL(uint INOLKHCMLNA, Vector3 KBCGOIADFAF, ref PBJNFPCLIJA APPMHAHFPBG, ref Vector3 MBPOJCNGHAP, out bool AEAKLOFDCAF) { }

	// RVA: 0x5C6978C Offset: 0x5C6978C VA: 0x5C6978C
	private bool BOGDPDEFADD(uint INOLKHCMLNA, Vector3 JJOEDJDGBGH, float BKGJFNMBHMO, out Player.MPHEGMEDPAI NNKKOEJFKCJ) { }

	// RVA: 0x5C698A0 Offset: 0x5C698A0 VA: 0x5C698A0
	private void FCCCLONINHI(Player.MPHEGMEDPAI NNKKOEJFKCJ, ref BaseLevelObject CCPIDIPIAJB, ref Vector3 DDJNJHKNOED, out bool AEAKLOFDCAF) { }

	// RVA: 0x5C6A3EC Offset: 0x5C6A3EC VA: 0x5C6A3EC
	private void OKIDNJNBBGI(Player.MPHEGMEDPAI NNKKOEJFKCJ, ref PBJNFPCLIJA CCPIDIPIAJB, ref Vector3 DDJNJHKNOED, out bool AEAKLOFDCAF) { }

	// RVA: 0x5C6ABA4 Offset: 0x5C6ABA4 VA: 0x5C6ABA4
	private bool GJJMKPHDHNM(Vector3 JJOEDJDGBGH, out Ray FEAHNKHDAOF) { }

	// RVA: 0x5C6AE00 Offset: 0x5C6AE00 VA: 0x5C6AE00
	private bool DFHCNCFEIGP(Ray FEAHNKHDAOF, float BKGJFNMBHMO, uint INOLKHCMLNA, out RaycastHit KCJGMNKAEMA) { }

	// RVA: 0x5C6BAA4 Offset: 0x5C6BAA4 VA: 0x5C6BAA4
	private bool BHCFCIMIMII(Collider PKINKLNLCAM) { }

	// RVA: 0x5C6AB18 Offset: 0x5C6AB18 VA: 0x5C6AB18
	public void ResetItemMarkAutoSnap() { }

	// RVA: 0x5C6BBC0 Offset: 0x5C6BBC0 VA: 0x5C6BBC0
	public Player GetItemMarkSnappedEnemy() { }

	// RVA: 0x5C6BC18 Offset: 0x5C6BC18 VA: 0x5C6BC18
	public static ODCBFLLAEKD GetItemMarkEnemyPointType(Player KNGJNFIOGDP) { }

	// RVA: 0x5C6BE00 Offset: 0x5C6BE00 VA: 0x5C6BE00
	private bool KIDJEAFCPDI(Player EMBNFCOHEIG, Player LNNELHKPJFC) { }

	// RVA: 0x5C6C08C Offset: 0x5C6C08C VA: 0x5C6C08C
	public bool IsItemMarkEnemyPreviewResultValid(uint INOLKHCMLNA, Vector3 JJOEDJDGBGH, Player KNGJNFIOGDP) { }

	// RVA: 0x5C6B438 Offset: 0x5C6B438 VA: 0x5C6B438
	private static BaseLevelObject DCJIDIIHCAM(Collider PKINKLNLCAM) { }

	// RVA: 0x5C6C410 Offset: 0x5C6C410 VA: 0x5C6C410
	private bool MJMOHPMNMNE(uint INOLKHCMLNA, Vector3 JJOEDJDGBGH, BaseLevelObject OIOFEBGKHEA, PBJNFPCLIJA NEDJPCIIMNG) { }

	// RVA: 0x5C6C710 Offset: 0x5C6C710 VA: 0x5C6C710
	public bool IsItemMarkAutoSnapTarget(BaseLevelObject OIOFEBGKHEA, PBJNFPCLIJA NEDJPCIIMNG) { }

	// RVA: 0x5C6C86C Offset: 0x5C6C86C VA: 0x5C6C86C
	public bool IsItemMarkPreviewResultValid(uint INOLKHCMLNA, Vector3 JJOEDJDGBGH, Vector3 MBPOJCNGHAP, BaseLevelObject OIOFEBGKHEA, PBJNFPCLIJA NEDJPCIIMNG, DJPPHMNBDGN KIKDNGMNGOF, uint LMNKMMFJEMN, bool OKOOPCLHDIM, bool NCPCNJBOKHO) { }

	// RVA: 0x5C6D144 Offset: 0x5C6D144 VA: 0x5C6D144
	public bool IsItemMarkSpecialTarget(DJPPHMNBDGN KIKDNGMNGOF) { }

	// RVA: 0x5C6D1BC Offset: 0x5C6D1BC VA: 0x5C6D1BC
	private int OKKJHGMDAKI(DJPPHMNBDGN KIKDNGMNGOF) { }

	// RVA: 0x5C6A690 Offset: 0x5C6A690 VA: 0x5C6A690
	private static bool DHJNJCBNIKD(Camera EJEOIJHHHGE, Vector3 CABHIFKGMCO) { }

	// RVA: 0x5C6D2E4 Offset: 0x5C6D2E4 VA: 0x5C6D2E4
	private static bool ALBJLFJMJBB(Vector3 JCEPNHDDLMG) { }

	// RVA: 0x5C6D39C Offset: 0x5C6D39C VA: 0x5C6D39C
	private bool JIMDGOFHBBA(BaseLevelObject EMBNFCOHEIG) { }

	// RVA: 0x5C6D56C Offset: 0x5C6D56C VA: 0x5C6D56C
	private bool ILBIANNHPCD(PBJNFPCLIJA EMBNFCOHEIG) { }

	// RVA: 0x5C6D704 Offset: 0x5C6D704 VA: 0x5C6D704
	private static float NGICAFEAIFO(ref Player.NMODMHBLNCH NNKKOEJFKCJ, Vector3 NFMGOMILCBB, out float NNMBFBKILKN) { }

	// RVA: 0x5C6D83C Offset: 0x5C6D83C VA: 0x5C6D83C
	private static bool IHNIELPGCBH(ref Player.NHNPBDJMBEC KLNFPGNKHGG, int IFDAMALPENG, float JBLMHCPDOHE, float NNMBFBKILKN, bool LKBJKEPNLPM) { }

	// RVA: 0x5C6D990 Offset: 0x5C6D990 VA: 0x5C6D990
	private static bool LBGNLOPKKFL(ref Player.NMODMHBLNCH NNKKOEJFKCJ, Vector3 EJAIEPIEOFG, bool LKBJKEPNLPM) { }

	// RVA: 0x5C6DAD4 Offset: 0x5C6DAD4 VA: 0x5C6DAD4
	private bool OGFOGAPLHIB(ref Player.NMODMHBLNCH NNKKOEJFKCJ, Vector3 EJAIEPIEOFG, Player KNGJNFIOGDP, BaseLevelObject OIOFEBGKHEA, PBJNFPCLIJA NEDJPCIIMNG) { }

	// RVA: 0x5C6E02C Offset: 0x5C6E02C VA: 0x5C6E02C
	private bool EPMFLOJEPCF(ref Player.NMODMHBLNCH NNKKOEJFKCJ, Vector3 BIMPCNMEBAF, BaseLevelObject OIOFEBGKHEA, PBJNFPCLIJA NEDJPCIIMNG) { }

	// RVA: 0x5C6E3EC Offset: 0x5C6E3EC VA: 0x5C6E3EC
	private static Vector3 CMKNICCCGMI(Player KNGJNFIOGDP) { }

	// RVA: 0x5C6E668 Offset: 0x5C6E668 VA: 0x5C6E668
	private static float MIKDCKHDLJA(Player KNGJNFIOGDP, Vector3 EJAIEPIEOFG, ref Player.NMODMHBLNCH NNKKOEJFKCJ, out float NNMBFBKILKN) { }

	// RVA: 0x5C6E888 Offset: 0x5C6E888 VA: 0x5C6E888
	private bool EJNJCIDBCNI(ref Player.NMODMHBLNCH NNKKOEJFKCJ, Vector3 EJAIEPIEOFG, Player KNGJNFIOGDP) { }

	// RVA: 0x5C6E9FC Offset: 0x5C6E9FC VA: 0x5C6E9FC
	private static Vector3 IKMOPKGNBCI(Camera EJEOIJHHHGE, Vector2 ADNCIMDFAEL, Vector3 PEPEEBKDHDJ, Vector3 JBIJFIGOFMH, out float HIIBDFLFKIG) { }

	// RVA: 0x5C6ED48 Offset: 0x5C6ED48 VA: 0x5C6ED48
	private static Vector3 EIIMAAPIHJK(Player KNGJNFIOGDP, Camera EJEOIJHHHGE, Vector3 JJOEDJDGBGH) { }

	// RVA: 0x5C6EF60 Offset: 0x5C6EF60 VA: 0x5C6EF60
	private static Vector3 FMKGGDCLCHL(Collider PKINKLNLCAM, Ray FEAHNKHDAOF) { }

	// RVA: 0x5C6F328 Offset: 0x5C6F328 VA: 0x5C6F328
	private bool EKFKFOLOAMB(ref Player.NMODMHBLNCH NNKKOEJFKCJ, Collider PKINKLNLCAM, Ray FEAHNKHDAOF, RaycastHit BPNJIGOPLNB, bool PGCFGDOFEFD, out Vector3 HDFECLCGFFN) { }

	// RVA: 0x5C6F0A0 Offset: 0x5C6F0A0 VA: 0x5C6F0A0
	private static Vector3 KMFJINBNFHF(Collider PKINKLNLCAM, Vector3 JIIAKCLDNHE) { }

	// RVA: 0x5C6F76C Offset: 0x5C6F76C VA: 0x5C6F76C
	private void IODCAIKCOKL(Player KNGJNFIOGDP, Player LNNELHKPJFC, ref Player.NMODMHBLNCH NNKKOEJFKCJ, bool CMAMJOHDMKO, Vector3 EJAIEPIEOFG, ref Player.NHNPBDJMBEC KLNFPGNKHGG) { }

	// RVA: 0x5C6F9EC Offset: 0x5C6F9EC VA: 0x5C6F9EC
	private void DPAPCKDFMPB(BaseLevelObject EMBNFCOHEIG, ref Player.NMODMHBLNCH NNKKOEJFKCJ, bool CMAMJOHDMKO, Vector3 EJAIEPIEOFG, bool JNBLCBMEEEH, ref Player.NHNPBDJMBEC KLNFPGNKHGG) { }

	// RVA: 0x5C6FDA4 Offset: 0x5C6FDA4 VA: 0x5C6FDA4
	private void HMIMAAFMONI(PBJNFPCLIJA EMBNFCOHEIG, ref Player.NMODMHBLNCH NNKKOEJFKCJ, bool CMAMJOHDMKO, Vector3 EJAIEPIEOFG, bool JNBLCBMEEEH, ref Player.NHNPBDJMBEC KLNFPGNKHGG) { }

	// RVA: 0x5C70128 Offset: 0x5C70128 VA: 0x5C70128
	private static bool KELEGFPAALE(Collider PKINKLNLCAM, Player.BLABECAAFFO CPPADHGBCEG) { }

	// RVA: 0x5C6BA18 Offset: 0x5C6BA18 VA: 0x5C6BA18
	private static DJPPHMNBDGN EJPFLGPONBP(Player.BLABECAAFFO CPPADHGBCEG) { }

	// RVA: 0x5C6B5A0 Offset: 0x5C6B5A0 VA: 0x5C6B5A0
	private Player.BLABECAAFFO KONMAPNOBAN(Collider PKINKLNLCAM) { }

	// RVA: 0x5C70324 Offset: 0x5C70324 VA: 0x5C70324
	private void BOMHICHDJJG(Player KNGJNFIOGDP, BaseLevelObject OIOFEBGKHEA, PBJNFPCLIJA NEDJPCIIMNG, bool CMAMJOHDMKO, Vector3 EJAIEPIEOFG, bool JNBLCBMEEEH) { }

	// RVA: 0x5C70658 Offset: 0x5C70658 VA: 0x5C70658
	private Player.NHNPBDJMBEC ANALILNANEA(Player LNNELHKPJFC, ref Player.NMODMHBLNCH NNKKOEJFKCJ) { }

	// RVA: 0x5C708E4 Offset: 0x5C708E4 VA: 0x5C708E4
	private void IEMLGOCIAFI(Collider PKINKLNLCAM, bool NIOOGKPCPBL, bool CMAMJOHDMKO, Vector3 EJAIEPIEOFG) { }

	// RVA: 0x5C6C2EC Offset: 0x5C6C2EC VA: 0x5C6C2EC
	private bool HKAHNGBENDO(uint INOLKHCMLNA, Vector3 JJOEDJDGBGH, bool NIOOGKPCPBL, float BKGJFNMBHMO, BaseLevelObject BLEOFANNOIE, PBJNFPCLIJA MJBEHGLMNFP, out Player DGIEKEPNCKE, out BaseLevelObject JBONFJLFALA, out PBJNFPCLIJA MKDIMINJIBB) { }

	// RVA: 0x5C70B5C Offset: 0x5C70B5C VA: 0x5C70B5C
	private bool EJALCOKKDFF(uint INOLKHCMLNA, Vector3 JJOEDJDGBGH, bool NIOOGKPCPBL, float BKGJFNMBHMO, BaseLevelObject BLEOFANNOIE, PBJNFPCLIJA MJBEHGLMNFP, out Player DGIEKEPNCKE, out BaseLevelObject JBONFJLFALA, out PBJNFPCLIJA MKDIMINJIBB, bool OMHKBLKJBHD, Player.MPHEGMEDPAI NGLLCEHDEGK) { }

	// RVA: 0x5C6A7F8 Offset: 0x5C6A7F8 VA: 0x5C6A7F8
	private void KJNMLMIIGPM(uint INOLKHCMLNA, Vector3 JJOEDJDGBGH, bool NIOOGKPCPBL, float BKGJFNMBHMO, ref BaseLevelObject ODIKKOBEOHP, ref PBJNFPCLIJA AHMIECEICLA, ref Vector3 MBPOJCNGHAP, ref bool AEAKLOFDCAF, Player.MPHEGMEDPAI NGLLCEHDEGK) { }

	// RVA: 0x5C6CEBC Offset: 0x5C6CEBC VA: 0x5C6CEBC
	private bool JOLBLMJEKKG(uint INOLKHCMLNA, Vector3 JJOEDJDGBGH, BaseLevelObject OIOFEBGKHEA, PBJNFPCLIJA NEDJPCIIMNG, bool OKOOPCLHDIM) { }

	// RVA: 0x5C718DC Offset: 0x5C718DC VA: 0x5C718DC
	internal OONPOOBGJNF CLAALMBPPHJ(Vector3 JCEPNHDDLMG, uint INOLKHCMLNA, bool JMJCNEBPHFL, uint DCHEEEIPICI, uint EABIKOLLMDJ) { }

	// RVA: 0x5C72100 Offset: 0x5C72100 VA: 0x5C72100
	internal OONPOOBGJNF NNDHLEEOMPH(Vector3 JCEPNHDDLMG, uint INOLKHCMLNA, bool JMJCNEBPHFL) { }

	// RVA: 0x5C72884 Offset: 0x5C72884 VA: 0x5C72884
	private static void EMBDHJAHDCP(ref OONPOOBGJNF CNHKMMFNBJG) { }

	// RVA: 0x5C71C6C Offset: 0x5C71C6C VA: 0x5C71C6C
	internal bool ANGPAKIIIPK(OONPOOBGJNF CNHKMMFNBJG) { }

	// RVA: 0x5C72978 Offset: 0x5C72978 VA: 0x5C72978
	internal OONPOOBGJNF CMOEMJNFFCD(OONPOOBGJNF PMFLIAAJBAH, Vector3 JCEPNHDDLMG, uint INOLKHCMLNA) { }

	// RVA: 0x5B88D38 Offset: 0x5B88D38 VA: 0x5B88D38
	public bool get_IsWearingJetFly() { }

	// RVA: 0x5BB3C94 Offset: 0x5BB3C94 VA: 0x5BB3C94
	public bool get_IsInJetFly() { }

	// RVA: 0x5C42C9C Offset: 0x5C42C9C VA: 0x5C42C9C
	public bool get_IsInJetFlyDash() { }

	// RVA: 0x5C42E70 Offset: 0x5C42E70 VA: 0x5C42E70
	public bool get_IsReadyToAdjust() { }

	// RVA: 0x5C72D7C Offset: 0x5C72D7C VA: 0x5C72D7C
	public HAPMOBIHENP get_CurrentJetPackData() { }

	// RVA: 0x5C72DD4 Offset: 0x5C72DD4 VA: 0x5C72DD4 Slot: 353
	public virtual bool RequestStartJetFly() { }

	// RVA: 0x5C7307C Offset: 0x5C7307C VA: 0x5C7307C Slot: 354
	public virtual bool RequestStopJetFly() { }

	// RVA: 0x5C7310C Offset: 0x5C7310C VA: 0x5C7310C
	public void ShowJetFlyEffect() { }

	// RVA: 0x5C73214 Offset: 0x5C73214 VA: 0x5C73214
	public void EndJetFlyEffect() { }

	// RVA: 0x5C7331C Offset: 0x5C7331C VA: 0x5C7331C
	public void PlayJetFlyFlyingSound(ResourceID KMDCMHFGNEI) { }

	// RVA: 0x5C735B8 Offset: 0x5C735B8 VA: 0x5C735B8
	public bool get_IsWearingMVE() { }

	// RVA: 0x5C736C8 Offset: 0x5C736C8 VA: 0x5C736C8
	public JNHPMNJDKEN get_AimingInfoForVEM() { }

	// RVA: 0x5C73728 Offset: 0x5C73728 VA: 0x5C73728 Slot: 355
	public virtual bool RequestUsingVEM() { }

	// RVA: 0x5C73E04 Offset: 0x5C73E04 VA: 0x5C73E04
	public bool get_IsJSGhostMode() { }

	// RVA: 0x5C73E8C Offset: 0x5C73E8C VA: 0x5C73E8C
	public BBGDNKOJHBG get_JSGhostKind() { }

	// RVA: 0x5C73EEC Offset: 0x5C73EEC VA: 0x5C73EEC
	public LevelObjectJSGhost get_JSGhostObject() { }

	// RVA: 0x5C73F44 Offset: 0x5C73F44 VA: 0x5C73F44
	public bool IsInAnyJSGhost() { }

	// RVA: 0x5B47CD0 Offset: 0x5B47CD0 VA: 0x5B47CD0
	public bool IsDeadJSGhost() { }

	// RVA: 0x5C73FAC Offset: 0x5C73FAC VA: 0x5C73FAC
	public bool TryGetDeadJSGhostPosition(out Vector3 NAMFLEDCGNB) { }

	// RVA: 0x5C74128 Offset: 0x5C74128 VA: 0x5C74128
	public bool TryGetDeadJSGhostForward(out Vector3 NDGLAHAGMGE) { }

	// RVA: 0x5C1863C Offset: 0x5C1863C VA: 0x5C1863C
	public bool TryGetDeadJSGhostAimRotation(out Quaternion JEOAGNPFKGB) { }

	// RVA: 0x5C742AC Offset: 0x5C742AC VA: 0x5C742AC
	public bool IsDeadJSGhostSprinting() { }

	// RVA: 0x5B6B57C Offset: 0x5B6B57C VA: 0x5B6B57C
	public bool IsAliveJSGhost() { }

	// RVA: 0x5C74364 Offset: 0x5C74364 VA: 0x5C74364
	public OPKDDPLAMAK get_AliveJSGhostConfig() { }

	// RVA: 0x5C743C4 Offset: 0x5C743C4 VA: 0x5C743C4
	private void PDCBPIPJPKJ(BBGDNKOJHBG FFIFGDLFLMA) { }

	// RVA: 0x5C7462C Offset: 0x5C7462C VA: 0x5C7462C
	public void SetDeadJSGhostMode(bool MGKHAMJDENJ) { }

	// RVA: 0x5C7469C Offset: 0x5C7469C VA: 0x5C7469C
	public void EnterDeadJSGhostMode(LevelObjectJSGhost OMCMFCOIGJL) { }

	// RVA: 0x5C75238 Offset: 0x5C75238 VA: 0x5C75238
	public void ExitDeadJSGhostMode() { }

	// RVA: 0x5C7592C Offset: 0x5C7592C VA: 0x5C7592C
	public bool CheckCanEnterDeadJSGhost() { }

	// RVA: 0x5C75A7C Offset: 0x5C75A7C VA: 0x5C75A7C Slot: 356
	public virtual void SendEnterDeadJSGhost(KONAPAAGEBE MKAGLAHMEAL = 7) { }

	// RVA: 0x5C75ADC Offset: 0x5C75ADC VA: 0x5C75ADC Slot: 357
	public virtual void SendExitDeadJSGhost(HMGPJFPFGNN LCDCIBDHDJO) { }

	// RVA: 0x5C75BD0 Offset: 0x5C75BD0 VA: 0x5C75BD0 Slot: 358
	public virtual void SendJSGhostEncourageBubble(bool HGAKHBIEDCC) { }

	// RVA: 0x5C75C9C Offset: 0x5C75C9C VA: 0x5C75C9C Slot: 359
	public virtual void SendJSGhostFollowClick() { }

	// RVA: 0x5C74B68 Offset: 0x5C74B68 VA: 0x5C74B68
	public void BindJSGhostObject(LevelObjectJSGhost OMCMFCOIGJL) { }

	// RVA: 0x5C75D68 Offset: 0x5C75D68 VA: 0x5C75D68
	internal void IACIMIMKLBI(float JGPEBEGNBGC, float JFNNEFJACOK, JDGEPLPBDMC GFGIDOPGHDG) { }

	// RVA: 0x5C76DF4 Offset: 0x5C76DF4 VA: 0x5C76DF4
	private bool GNGEHBAFJAG() { }

	// RVA: 0x5C767E8 Offset: 0x5C767E8 VA: 0x5C767E8
	private bool DKHJFBINFNA(JDGEPLPBDMC GFGIDOPGHDG) { }

	// RVA: 0x5C76F18 Offset: 0x5C76F18 VA: 0x5C76F18
	private static bool PLOLGBMNHMI(JDGEPLPBDMC GFGIDOPGHDG) { }

	// RVA: 0x5C761E0 Offset: 0x5C761E0 VA: 0x5C761E0
	private static bool NOMFMLLGCDM(JDGEPLPBDMC GFGIDOPGHDG) { }

	// RVA: 0x5C76718 Offset: 0x5C76718 VA: 0x5C76718
	private void PHMKKEEPFCM() { }

	// RVA: 0x5C74C5C Offset: 0x5C74C5C VA: 0x5C74C5C
	private void BLEFMOBGNFJ(bool IACANODHMHE = false) { }

	// RVA: 0x5C76980 Offset: 0x5C76980 VA: 0x5C76980
	private float FKEMLALLMBL() { }

	// RVA: 0x5C76AC8 Offset: 0x5C76AC8 VA: 0x5C76AC8
	private float DBDHGMBFJNK() { }

	// RVA: 0x5C76C10 Offset: 0x5C76C10 VA: 0x5C76C10
	private float EGNOBPOHBHD() { }

	// RVA: 0x5C76D8C Offset: 0x5C76D8C VA: 0x5C76D8C
	private float GGFCDCDJLFG() { }

	// RVA: 0x5C765EC Offset: 0x5C765EC VA: 0x5C765EC
	internal void CCNNANHADPH() { }

	// RVA: 0x5C7576C Offset: 0x5C7576C VA: 0x5C7576C
	private void COLJJBHPEIP() { }

	// RVA: 0x5C74CE8 Offset: 0x5C74CE8 VA: 0x5C74CE8
	private void NILCDPDAEGL(bool INOHKLIHHNK) { }

	// RVA: 0x5C77008 Offset: 0x5C77008 VA: 0x5C77008
	internal void AOHEGBEDHAE(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C77314 Offset: 0x5C77314 VA: 0x5C77314
	private void LKIBDJCFCFD(float JGPEBEGNBGC) { }

	// RVA: 0x5C774D0 Offset: 0x5C774D0 VA: 0x5C774D0
	private void GDFPHAGEHOG(string HJLKOPNDBLO, PGFEINDPGEC.PBAGLEPECIO IFDAMALPENG) { }

	// RVA: 0x5C77090 Offset: 0x5C77090 VA: 0x5C77090
	private void NDCJMDKDBIG() { }

	// RVA: 0x5C75510 Offset: 0x5C75510 VA: 0x5C75510
	private void CFJOEMFIOLD() { }

	// RVA: 0x5C775D8 Offset: 0x5C775D8 VA: 0x5C775D8
	private bool GNKNEHIPAGD(out float NNMBFBKILKN, out HMGPJFPFGNN HNFLGAONNHE) { }

	// RVA: 0x5C77FD4 Offset: 0x5C77FD4 VA: 0x5C77FD4
	private void OCNCHCNIILL(HMGPJFPFGNN CCPIDIPIAJB) { }

	// RVA: 0x5C77AE0 Offset: 0x5C77AE0 VA: 0x5C77AE0
	private void BAFEPMDCNEK(float COAEPCNOMMO) { }

	// RVA: 0x5C781E4 Offset: 0x5C781E4 VA: 0x5C781E4
	private void IKDPEHCMLJE(bool EFOAPKBHKGO) { }

	// RVA: 0x5C760C4 Offset: 0x5C760C4 VA: 0x5C760C4
	public bool IsDeadJSGhostFollowing() { }

	// RVA: 0x5C7832C Offset: 0x5C7832C VA: 0x5C7832C
	public HMGPJFPFGNN get_DeadJSGhostFollowTargetID() { }

	// RVA: 0x5C74F6C Offset: 0x5C74F6C VA: 0x5C74F6C
	public bool TryFollowDeadJSGhostTarget(HMGPJFPFGNN CCPIDIPIAJB) { }

	// RVA: 0x5C78528 Offset: 0x5C78528 VA: 0x5C78528
	public void ToggleOrSwitchDeadJSGhostFollow() { }

	// RVA: 0x5C78788 Offset: 0x5C78788 VA: 0x5C78788
	public bool CanSwitchFollowDeadJSGhostTeammate() { }

	// RVA: 0x5C78654 Offset: 0x5C78654 VA: 0x5C78654
	public void StartFollowDeadJSGhostTeammate() { }

	// RVA: 0x5C764A8 Offset: 0x5C764A8 VA: 0x5C764A8
	public void SwitchNextFollowDeadJSGhostTeammate() { }

	// RVA: 0x5C755D4 Offset: 0x5C755D4 VA: 0x5C755D4
	public void StopFollowDeadJSGhostTeammate() { }

	// RVA: 0x5C7839C Offset: 0x5C7839C VA: 0x5C7839C
	private void IBNGBHDDMBA(HMGPJFPFGNN CCPIDIPIAJB) { }

	// RVA: 0x5C793C0 Offset: 0x5C793C0 VA: 0x5C793C0
	private void CDHKMGMHMJB() { }

	// RVA: 0x5C78CBC Offset: 0x5C78CBC VA: 0x5C78CBC
	private HMGPJFPFGNN DFGJHOIECAL(HMGPJFPFGNN FDCDDBCEDBC) { }

	// RVA: 0x5C762D4 Offset: 0x5C762D4 VA: 0x5C762D4
	private bool HDENEJNMNHJ(HMGPJFPFGNN CCPIDIPIAJB) { }

	// RVA: 0x5C794B8 Offset: 0x5C794B8 VA: 0x5C794B8
	public Transform AcquireDeadJSGhostFollowSlot(uint AOONPDHBFHA) { }

	// RVA: 0x5C79910 Offset: 0x5C79910 VA: 0x5C79910
	public int GetDeadJSGhostFollowSlot(uint AOONPDHBFHA) { }

	// RVA: 0x5C79A28 Offset: 0x5C79A28 VA: 0x5C79A28
	public void ReleaseDeadJSGhostFollowSlot(uint AOONPDHBFHA) { }

	// RVA: 0x5C79AC8 Offset: 0x5C79AC8 VA: 0x5C79AC8
	public bool IsDeadJSGhostFollowMateModelHidden() { }

	// RVA: 0x5C79B24 Offset: 0x5C79B24 VA: 0x5C79B24
	public void HideDeadJSGhostFollowMateModel() { }

	// RVA: 0x5C7A038 Offset: 0x5C7A038 VA: 0x5C7A038
	public void HideDeadJSGhostFollowMateModelWhileFiring() { }

	// RVA: 0x5C7A0E8 Offset: 0x5C7A0E8 VA: 0x5C7A0E8
	public void StopHideDeadJSGhostFollowMateModelWhileFiring() { }

	// RVA: 0x5C79EAC Offset: 0x5C79EAC VA: 0x5C79EAC
	private void GAINCJBJPID() { }

	// RVA: 0x5C7A1B0 Offset: 0x5C7A1B0 VA: 0x5C7A1B0
	private void OFHGFELFFLH() { }

	// RVA: 0x5C79CD0 Offset: 0x5C79CD0 VA: 0x5C79CD0
	private void LHDFLHOMHMC() { }

	// RVA: 0x5C7A284 Offset: 0x5C7A284 VA: 0x5C7A284
	private void MAOIKIMIBDG() { }

	// RVA: 0x5B2D158 Offset: 0x5B2D158 VA: 0x5B2D158
	public void ResetDeadJSGhostFollowState() { }

	// RVA: 0x5C79648 Offset: 0x5C79648 VA: 0x5C79648
	private void KCLMKGDLKHJ() { }

	// RVA: 0x5B889AC Offset: 0x5B889AC VA: 0x5B889AC
	private void JCPEKFGGCKK() { }

	// RVA: 0x5C7A34C Offset: 0x5C7A34C VA: 0x5C7A34C
	private Vector3 FNEALKFCFNF(int KPOPBJOJPNH) { }

	// RVA: 0x5C7A7F0 Offset: 0x5C7A7F0 VA: 0x5C7A7F0 Slot: 360
	public virtual void SendEnterAliveJSGhost() { }

	// RVA: 0x5C7AF24 Offset: 0x5C7AF24 VA: 0x5C7AF24 Slot: 361
	public virtual void SendExitAliveJSGhost() { }

	// RVA: 0x5C7A8A8 Offset: 0x5C7A8A8 VA: 0x5C7A8A8
	public bool CheckCanEnterAliveJSGhost() { }

	// RVA: 0x5C7ABC4 Offset: 0x5C7ABC4 VA: 0x5C7ABC4
	public void EnterAliveJSGhost(uint HJIEEDCHBJI) { }

	// RVA: 0x5C7AFC8 Offset: 0x5C7AFC8 VA: 0x5C7AFC8
	public void ExitAliveJSGhost() { }

	// RVA: 0x5C7B464 Offset: 0x5C7B464 VA: 0x5C7B464
	private void KKBNDJJELEF() { }

	// RVA: 0x5B48FC8 Offset: 0x5B48FC8 VA: 0x5B48FC8
	public void UpdateAliveJSGhostAnim() { }

	// RVA: 0x5C7BF4C Offset: 0x5C7BF4C VA: 0x5C7BF4C
	public void PlayAliveJSGhostCapture() { }

	// RVA: 0x5C7C3BC Offset: 0x5C7C3BC VA: 0x5C7C3BC
	public void StopAliveJSGhostCapture() { }

	// RVA: 0x5C7C48C Offset: 0x5C7C48C VA: 0x5C7C48C
	public void CancelAliveJSGhostCapture() { }

	// RVA: 0x5C7BDD0 Offset: 0x5C7BDD0 VA: 0x5C7BDD0
	private void DDJLGMEOJGC() { }

	// RVA: 0x5C7BB38 Offset: 0x5C7BB38 VA: 0x5C7BB38
	private void DFAIIFGPNFF() { }

	// RVA: 0x5C7C540 Offset: 0x5C7C540 VA: 0x5C7C540
	public void RefreshAliveJSGhostModelPresentation() { }

	// RVA: 0x5C7B258 Offset: 0x5C7B258 VA: 0x5C7B258
	private void HFEEDMBCFLI() { }

	// RVA: 0x5C7B9F0 Offset: 0x5C7B9F0 VA: 0x5C7B9F0
	private void OKIOMLGMFJL(bool BONGLBIBOLL) { }

	[CompilerGenerated]
	// RVA: 0x5C7C700 Offset: 0x5C7C700 VA: 0x5C7C700
	public void add_SnowOwlFlightStateChanged(Action<Player.DPOJFHJMAPD> JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C7C7C0 Offset: 0x5C7C7C0 VA: 0x5C7C7C0
	public void remove_SnowOwlFlightStateChanged(Action<Player.DPOJFHJMAPD> JMBIHKHIHFF) { }

	// RVA: 0x5C7C880 Offset: 0x5C7C880 VA: 0x5C7C880
	protected bool JMAKBECMINF() { }

	// RVA: 0x5C48BF8 Offset: 0x5C48BF8 VA: 0x5C48BF8
	protected void KDHFGHIDPLC() { }

	// RVA: 0x5C7C8F8 Offset: 0x5C7C8F8 VA: 0x5C7C8F8
	private float PDNPJCOPELA(float JFNNEFJACOK) { }

	// RVA: 0x5C7D074 Offset: 0x5C7D074 VA: 0x5C7D074
	private void PAPAPMBHPCD(float JFNNEFJACOK) { }

	// RVA: 0x5C7D368 Offset: 0x5C7D368 VA: 0x5C7D368
	private Vector3 DKOJLLEJMIP(Vector3 MBLJOKHDJAJ, float JFNNEFJACOK, bool PKJKPEEIMDE) { }

	// RVA: 0x5C7D91C Offset: 0x5C7D91C VA: 0x5C7D91C
	private void EKGPDGIPKLJ(Vector3 CBJBFMEPADG, float JFNNEFJACOK) { }

	// RVA: 0x5B5A40C Offset: 0x5B5A40C VA: 0x5B5A40C
	private void LPGONCJIDPA(LevelAirVortex KEHKBHICCEN) { }

	// RVA: 0x5C7DA7C Offset: 0x5C7DA7C VA: 0x5C7DA7C
	private void FBEMJHINMPN(LevelAirVortex KEHKBHICCEN) { }

	// RVA: 0x5C7DF60 Offset: 0x5C7DF60 VA: 0x5C7DF60
	protected void NDHGMMJFNLP() { }

	// RVA: 0x5C7DC48 Offset: 0x5C7DC48 VA: 0x5C7DC48
	private void LKJJCPJKPHP() { }

	// RVA: 0x5C7E358 Offset: 0x5C7E358 VA: 0x5C7E358
	private float JMOPIBMPNDA() { }

	// RVA: 0x5C7DEFC Offset: 0x5C7DEFC VA: 0x5C7DEFC
	private bool EECEMNFHHID() { }

	// RVA: 0x5C7E3E0 Offset: 0x5C7E3E0 VA: 0x5C7E3E0
	private float PJCAIDJHJLO(float HJACAMBCMNO, float PDDJPFGAKKE, float JPMECFKOEHG, float OGCAOHIHJOF, float JFNNEFJACOK, out bool APKOCOKCHOE) { }

	// RVA: 0x5C7E570 Offset: 0x5C7E570 VA: 0x5C7E570
	public bool IsAirVortexGlidingRising() { }

	// RVA: 0x5C51370 Offset: 0x5C51370 VA: 0x5C51370
	public bool IsAirVortexGliding() { }

	// RVA: 0x5C47CF4 Offset: 0x5C47CF4 VA: 0x5C47CF4
	private void GNACJBJJLHE(bool JMBIHKHIHFF) { }

	// RVA: 0x5C7E608 Offset: 0x5C7E608 VA: 0x5C7E608
	public bool TryStartAirVortexGlidingBoost() { }

	// RVA: 0x5C7D850 Offset: 0x5C7D850 VA: 0x5C7D850
	public float GetAirVortexGlidingBoostScale() { }

	// RVA: 0x5C7E8F8 Offset: 0x5C7E8F8 VA: 0x5C7E8F8
	public void HandleAirVortexGlidingBoostResponse(uint JMFMCEPLGOM, bool HMEIHEOKNPL) { }

	// RVA: 0x5C7EAB8 Offset: 0x5C7EAB8 VA: 0x5C7EAB8
	public float GetAirVortexGlidingBoostLiftSpeed() { }

	// RVA: 0x5C7E80C Offset: 0x5C7E80C VA: 0x5C7E80C
	public bool IsAirVortexGlidingBoostEnabled() { }

	// RVA: 0x5C7EBB4 Offset: 0x5C7EBB4 VA: 0x5C7EBB4
	public float GetAirVortexGlidingBoostCooldownDuration() { }

	// RVA: 0x5C7EC58 Offset: 0x5C7EC58 VA: 0x5C7EC58
	public float GetAirVortexGlidingBoostCooldownRemaining() { }

	// RVA: 0x5C7ED1C Offset: 0x5C7ED1C VA: 0x5C7ED1C
	public float GetAirVortexGlidingBoostActiveRemaining() { }

	// RVA: 0x5C7EDE0 Offset: 0x5C7EDE0 VA: 0x5C7EDE0
	public float GetAirVortexGlidingBoostDuration() { }

	// RVA: 0x5C5130C Offset: 0x5C5130C VA: 0x5C5130C
	public bool IsAirVortexAutoGliding() { }

	// RVA: 0x5C513D4 Offset: 0x5C513D4 VA: 0x5C513D4
	public bool IsAirVortexLiftOrSnowOwlFlight() { }

	// RVA: 0x5C7EE84 Offset: 0x5C7EE84 VA: 0x5C7EE84
	private void MBFGHNMCOOJ() { }

	// RVA: 0x5C7EF64 Offset: 0x5C7EF64 VA: 0x5C7EF64
	public bool IsSnowOwlReleaseActionVisible() { }

	// RVA: 0x5C7EFD8 Offset: 0x5C7EFD8 VA: 0x5C7EFD8
	private void KBEHIACADOC() { }

	// RVA: 0x5C47E20 Offset: 0x5C47E20 VA: 0x5C47E20
	public void StopAirVortexGlidingRise() { }

	// RVA: 0x5C47E80 Offset: 0x5C47E80 VA: 0x5C47E80
	public void StopAirVortexGlidingBoost() { }

	// RVA: 0x5C7DDE4 Offset: 0x5C7DDE4 VA: 0x5C7DDE4
	private void HFMNJPJGEAC() { }

	// RVA: 0x5C7F118 Offset: 0x5C7F118 VA: 0x5C7F118
	public void StartAirVortexGlide() { }

	// RVA: 0x5C7F240 Offset: 0x5C7F240 VA: 0x5C7F240
	private bool EPCNNBGJJCH() { }

	// RVA: 0x5C7F46C Offset: 0x5C7F46C VA: 0x5C7F46C
	private bool HPJIFOCGFAD() { }

	// RVA: 0x5B2101C Offset: 0x5B2101C VA: 0x5B2101C
	public bool IsSnowOwlFlightGliding() { }

	// RVA: 0x5B21158 Offset: 0x5B21158 VA: 0x5B21158
	public bool IsSnowOwlExhaustedGliding() { }

	// RVA: 0x5C7F4F4 Offset: 0x5C7F4F4 VA: 0x5C7F4F4
	private void FMFPCOHAEEO() { }

	// RVA: 0x5C7F62C Offset: 0x5C7F62C VA: 0x5C7F62C
	public float GetBeAimAssistRangeScale(bool HFGAMIFFOBO) { }

	// RVA: 0x5B210E0 Offset: 0x5B210E0 VA: 0x5B210E0
	public bool IsSnowOwlRolling() { }

	// RVA: 0x5C7F6FC Offset: 0x5C7F6FC VA: 0x5C7F6FC
	public FoldWingConfigData get_SnowOwlConfigData() { }

	// RVA: 0x5C7F7C4 Offset: 0x5C7F7C4 VA: 0x5C7F7C4
	private bool OFAOBANNKGI(out float CBCAEODFFIB) { }

	// RVA: 0x5C47290 Offset: 0x5C47290 VA: 0x5C47290
	private bool PHJBMBAAKOD(out float HJBOJPKAGEA) { }

	// RVA: 0x5C7F888 Offset: 0x5C7F888 VA: 0x5C7F888
	private bool BFGJBLCCALB(out float HJACAMBCMNO) { }

	// RVA: 0x5C7FAFC Offset: 0x5C7FAFC VA: 0x5C7FAFC
	private bool AIEIEJEOJGL() { }

	// RVA: 0x5C7FDC8 Offset: 0x5C7FDC8 VA: 0x5C7FDC8
	private bool GCAKJKGHLOC(Collider PKINKLNLCAM) { }

	// RVA: 0x5C7FE68 Offset: 0x5C7FE68 VA: 0x5C7FE68
	private void NLHPBPFMKEC(float HJACAMBCMNO) { }

	// RVA: 0x5C7FF3C Offset: 0x5C7FF3C VA: 0x5C7FF3C
	private void GFELGCJJNDL(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5C80258 Offset: 0x5C80258 VA: 0x5C80258
	private void ABBDCEACHLO(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5C80304 Offset: 0x5C80304 VA: 0x5C80304
	private void OFMOALEMDJE() { }

	// RVA: 0x5C80528 Offset: 0x5C80528 VA: 0x5C80528
	public void PlaySnowOwlStaminaFullVfx() { }

	// RVA: 0x5C80634 Offset: 0x5C80634 VA: 0x5C80634
	private void GLLPBOBGJLK(uint OADJDKCKAJC) { }

	// RVA: 0x5C80708 Offset: 0x5C80708 VA: 0x5C80708
	public bool RequestSnowOwlRoll() { }

	// RVA: 0x5C810B4 Offset: 0x5C810B4 VA: 0x5C810B4
	public bool RequestSnowOwlRelease() { }

	// RVA: 0x5C80A58 Offset: 0x5C80A58 VA: 0x5C80A58
	private bool DNMPGFHOFPN(MEPAJJEHKCF CBIFFLFBINA, float EOIJAFFIPBC = 0) { }

	// RVA: 0x5C81624 Offset: 0x5C81624 VA: 0x5C81624
	public void OnSnowOwlGlide(AGNMFOFCGCE EAGECFPGCCI) { }

	// RVA: 0x5C81904 Offset: 0x5C81904 VA: 0x5C81904
	private void IDBCLBJOKMG(POLIJMFCFCH HKFDKOHDDEG, bool MPPGBHAKJBI) { }

	// RVA: 0x5B88110 Offset: 0x5B88110 VA: 0x5B88110
	public void UpdateSnowOwlFlightClient(float JFNNEFJACOK) { }

	// RVA: 0x5C47EE8 Offset: 0x5C47EE8 VA: 0x5C47EE8
	public void ResetSnowOwlFlightClient() { }

	// RVA: 0x5C82348 Offset: 0x5C82348 VA: 0x5C82348
	private void BDCKFJCLFKC(POLIJMFCFCH HKFDKOHDDEG) { }

	// RVA: 0x5C80BF8 Offset: 0x5C80BF8 VA: 0x5C80BF8
	private void FDGCKNHACOO() { }

	// RVA: 0x5C82AD0 Offset: 0x5C82AD0 VA: 0x5C82AD0
	private void NEAHNOBLPLI(float JFNNEFJACOK) { }

	// RVA: 0x5C82708 Offset: 0x5C82708 VA: 0x5C82708
	private void MNGNKKDNBJF(float JFNNEFJACOK) { }

	// RVA: 0x5C82D40 Offset: 0x5C82D40 VA: 0x5C82D40
	private void GCOOALIJNIL(float NELGJPNJMOD, float CBCAEODFFIB, out Vector3 DOHAAOEOIIO, out bool OAJKKDIOBJM) { }

	// RVA: 0x5C8148C Offset: 0x5C8148C VA: 0x5C8148C
	private void LCAGNGCNAFO(bool GEGIAEPHJHH, bool APLBPENFMLO) { }

	// RVA: 0x5C80940 Offset: 0x5C80940 VA: 0x5C80940
	private void OCOLLPJEPMO(OADPKMKOKEB MKAGLAHMEAL) { }

	// RVA: 0x5C82F18 Offset: 0x5C82F18 VA: 0x5C82F18
	private void LGEABBJDHHD(float EPECAJIDFMG, float BIMNBPDIDFC) { }

	// RVA: 0x5C47350 Offset: 0x5C47350 VA: 0x5C47350
	private uint LLMBLHOOAIG() { }

	// RVA: 0x5C809AC Offset: 0x5C809AC VA: 0x5C809AC
	private uint FLJPOKOHKEJ() { }

	// RVA: 0x5C82FA0 Offset: 0x5C82FA0 VA: 0x5C82FA0
	public Player.DPOJFHJMAPD GetSnowOwlFlightViewState() { }

	// RVA: 0x5C7F3A8 Offset: 0x5C7F3A8 VA: 0x5C7F3A8
	private void PJBDNGPLEEN() { }

	// RVA: 0x5C83360 Offset: 0x5C83360 VA: 0x5C83360
	public bool IsUseReinforceAnvil() { }

	// RVA: 0x5C833C0 Offset: 0x5C833C0 VA: 0x5C833C0
	public bool CheckNeedRefreshReinforcedAnviUI(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x5C8370C Offset: 0x5C8370C VA: 0x5C8370C
	private void JOLJEDEJBEP(uint EPECAJIDFMG, uint BIMNBPDIDFC) { }

	// RVA: 0x5C83E28 Offset: 0x5C83E28 VA: 0x5C83E28
	private void PDFBAJDEKKG(bool EPECAJIDFMG, bool BIMNBPDIDFC) { }

	// RVA: 0x5C83BE0 Offset: 0x5C83BE0 VA: 0x5C83BE0
	private void AFLBPDLIDIE(bool NKJBGGDEANL) { }

	// RVA: 0x5C84014 Offset: 0x5C84014 VA: 0x5C84014
	public uint get_MapThrowerId() { }

	// RVA: 0x5C8406C Offset: 0x5C8406C VA: 0x5C8406C
	public JKPEGOAABAN get_MapThrowerUseEntry() { }

	// RVA: 0x5C840C4 Offset: 0x5C840C4 VA: 0x5C840C4
	public void set_MapThrowerUseEntry(JKPEGOAABAN JMBIHKHIHFF) { }

	// RVA: 0x5C8412C Offset: 0x5C8412C VA: 0x5C8412C
	public bool get_IsMapThrowerItemNeedAutoPin() { }

	// RVA: 0x5C84188 Offset: 0x5C84188 VA: 0x5C84188
	private void DLKINEKLNHA(bool JMBIHKHIHFF) { }

	// RVA: 0x5C841EC Offset: 0x5C841EC VA: 0x5C841EC
	public void ReqPlaceMapThrowerItem(Vector3 NAMFLEDCGNB, uint EMIPLODILLD, uint JEKIGENABPG, bool OLHDHILGEDD, JKPEGOAABAN NHABPJDNICC, KOFMIDBNEHJ AIPEHNAANGK) { }

	// RVA: 0x5C42600 Offset: 0x5C42600 VA: 0x5C42600
	public bool IsUseMapThrower() { }

	// RVA: 0x5C843A0 Offset: 0x5C843A0 VA: 0x5C843A0
	private void NDHFHGEJEBM(uint EPECAJIDFMG, uint BIMNBPDIDFC) { }

	// RVA: 0x5C84670 Offset: 0x5C84670 VA: 0x5C84670
	private void FINLNDIBJDP(bool NKJBGGDEANL) { }

	// RVA: 0x5B0F310 Offset: 0x5B0F310 VA: 0x5B0F310
	public bool get_IsPreparationUsingMapThrower() { }

	// RVA: 0x5C84964 Offset: 0x5C84964 VA: 0x5C84964
	public bool IsUseTeamBuffSupporter() { }

	// RVA: 0x5C849CC Offset: 0x5C849CC VA: 0x5C849CC
	private void FMBMOFNENKN(uint EPECAJIDFMG, uint BIMNBPDIDFC) { }

	// RVA: 0x5C84F40 Offset: 0x5C84F40 VA: 0x5C84F40
	private void CCFCNMPFLLL(bool NKJBGGDEANL) { }

	// RVA: 0x5C851C0 Offset: 0x5C851C0 VA: 0x5C851C0
	private bool LMIJDEFLAHL() { }

	// RVA: 0x5C85338 Offset: 0x5C85338 VA: 0x5C85338
	public void TryRecoverTeamBuffSupporterPanel() { }

	// RVA: 0x5C85580 Offset: 0x5C85580 VA: 0x5C85580
	public void OnTeamBuffSupporterUseEndSent() { }

	// RVA: 0x5B473E8 Offset: 0x5B473E8 VA: 0x5B473E8
	private void HACFOBBKAAM() { }

	// RVA: 0x5B2D058 Offset: 0x5B2D058 VA: 0x5B2D058
	private void EPGGGBJKBJC() { }

	// RVA: 0x5C8567C Offset: 0x5C8567C VA: 0x5C8567C
	public IOLFNNCNHNJ get_LobbySocialAreaZoneType() { }

	// RVA: 0x5C856D4 Offset: 0x5C856D4 VA: 0x5C856D4
	public int get_LobbySocialAreaZoneIndex() { }

	// RVA: 0x5C8572C Offset: 0x5C8572C VA: 0x5C8572C
	public bool get_IsInLobbySocialAreaZone() { }

	// RVA: 0x5C85794 Offset: 0x5C85794 VA: 0x5C85794
	public bool EnterLobbySocialAreaZone(SubgameLobbyLWZoneType DEMFIABLJCE) { }

	// RVA: 0x5C85950 Offset: 0x5C85950 VA: 0x5C85950
	public bool ExitLobbySocialAreaZone(IOLFNNCNHNJ IJFKEPCOFFO) { }

	// RVA: 0x5C85AD8 Offset: 0x5C85AD8 VA: 0x5C85AD8
	private bool LCNGKOHEHIM(out IOLFNNCNHNJ IJFKEPCOFFO) { }

	// RVA: 0x5C85CA0 Offset: 0x5C85CA0 VA: 0x5C85CA0
	public bool HasActiveQueueZone() { }

	// RVA: 0x5C85D2C Offset: 0x5C85D2C VA: 0x5C85D2C
	private int MMCKOPMPMHF(IOLFNNCNHNJ IJFKEPCOFFO) { }

	// RVA: 0x5C85DE8 Offset: 0x5C85DE8 VA: 0x5C85DE8
	public bool get_IsInLobbyLWQueue() { }

	// RVA: 0x5C85E44 Offset: 0x5C85E44 VA: 0x5C85E44
	public bool get_IsLobbyLWDefender() { }

	// RVA: 0x5C2A2E4 Offset: 0x5C2A2E4 VA: 0x5C2A2E4
	public bool get_IsLobbyLWSubGameParticipant() { }

	// RVA: 0x5C85EA0 Offset: 0x5C85EA0 VA: 0x5C85EA0
	public void set_IsLobbyLWSubGameParticipant(bool JMBIHKHIHFF) { }

	// RVA: 0x5C2A280 Offset: 0x5C2A280 VA: 0x5C2A280
	public bool get_IsLobbyLWSpectating() { }

	// RVA: 0x5C85F04 Offset: 0x5C85F04 VA: 0x5C85F04
	public void set_IsLobbyLWSpectating(bool JMBIHKHIHFF) { }

	// RVA: 0x5C28A98 Offset: 0x5C28A98 VA: 0x5C28A98
	public void MarkLobbyLWSignUpBlockStateReleaseTime() { }

	// RVA: 0x5C85F68 Offset: 0x5C85F68 VA: 0x5C85F68
	public bool IsLobbyLWSignUpBlockedAfterStateRelease() { }

	// RVA: 0x5C860C4 Offset: 0x5C860C4 VA: 0x5C860C4
	public void SetLobbyLWQueueState(byte CHBLHJODJHO, byte DPANLAHNLEO, bool EMKHBPKJJKJ) { }

	// RVA: 0x5C862FC Offset: 0x5C862FC VA: 0x5C862FC
	public void ClearLobbyLWQueueState() { }

	// RVA: 0x5C86364 Offset: 0x5C86364 VA: 0x5C86364
	public void SendLobbyLWLeaveQueue(bool PFPNDEFJAKP = false) { }

	// RVA: 0x5B519B4 Offset: 0x5B519B4 VA: 0x5B519B4
	private void BHDFEHJKMKF() { }

	// RVA: 0x5C8645C Offset: 0x5C8645C VA: 0x5C8645C
	public bool get_IsInDancePoolArea() { }

	// RVA: 0x5B5AF48 Offset: 0x5B5AF48 VA: 0x5B5AF48
	public void OnEnterDancePoolArea(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B64E54 Offset: 0x5B64E54 VA: 0x5B64E54
	public void OnExitDancePoolArea(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B5B2CC Offset: 0x5B5B2CC VA: 0x5B5B2CC
	public void OnEnterCarryArea(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B65228 Offset: 0x5B65228 VA: 0x5B65228
	public void OnExitCarryArea(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B5B06C Offset: 0x5B5B06C VA: 0x5B5B06C
	public void OnEnterDancePoolDJTrigger(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B64FC8 Offset: 0x5B64FC8 VA: 0x5B64FC8
	public void OnExitDancePoolDJTrigger(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B5B19C Offset: 0x5B5B19C VA: 0x5B5B19C
	public void OnEnterLobbyLWInteractTrigger(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B650F8 Offset: 0x5B650F8 VA: 0x5B650F8
	public void OnExitLobbyLWInteractTrigger(Collider IOKLCGOOKLO) { }

	// RVA: 0x5C37BB8 Offset: 0x5C37BB8 VA: 0x5C37BB8
	public bool get_IsDancePoolPlaying() { }

	// RVA: 0x5C864C0 Offset: 0x5C864C0 VA: 0x5C864C0
	public uint get_DancePoolLeaderEmoteID() { }

	// RVA: 0x5C86520 Offset: 0x5C86520 VA: 0x5C86520
	public uint get_DancePoolLeaderID() { }

	// RVA: 0x5C86580 Offset: 0x5C86580 VA: 0x5C86580
	public uint get_DancePoolStartTick() { }

	// RVA: 0x5C865E0 Offset: 0x5C865E0 VA: 0x5C865E0
	public bool get_IsDancePoolLeader() { }

	// RVA: 0x5C86724 Offset: 0x5C86724 VA: 0x5C86724
	public void SendDancePoolStartReq(uint HNLAMHOJIEJ, uint ONAFOCGOLCO = 0) { }

	// RVA: 0x5C388D0 Offset: 0x5C388D0 VA: 0x5C388D0
	public void SendDancePoolStopReq() { }

	// RVA: 0x5C869F0 Offset: 0x5C869F0 VA: 0x5C869F0
	public void OnDancePoolStart(uint HNLAMHOJIEJ, uint ONAFOCGOLCO, uint NKBICBOOGOC) { }

	// RVA: 0x5C878F0 Offset: 0x5C878F0 VA: 0x5C878F0
	public void OnDancePoolSync(uint HNLAMHOJIEJ, uint ONAFOCGOLCO, uint NKBICBOOGOC) { }

	// RVA: 0x5C86DC0 Offset: 0x5C86DC0 VA: 0x5C86DC0
	private uint LPCICFMCBHF(uint HNLAMHOJIEJ, uint ONAFOCGOLCO) { }

	// RVA: 0x5C87094 Offset: 0x5C87094 VA: 0x5C87094
	private void DDJFGDNILIN(uint HNLAMHOJIEJ, uint ONAFOCGOLCO, uint NKBICBOOGOC) { }

	// RVA: 0x5C87FF8 Offset: 0x5C87FF8 VA: 0x5C87FF8
	public void OnDancePoolStop() { }

	// RVA: 0x5C88094 Offset: 0x5C88094 VA: 0x5C88094
	public void ClearDancePoolState() { }

	// RVA: 0x5B2A030 Offset: 0x5B2A030 VA: 0x5B2A030
	public void CleanupDancePool() { }

	// RVA: 0x5C882A8 Offset: 0x5C882A8 VA: 0x5C882A8
	public void JoinDancePool(HMGPJFPFGNN ACMENOEODGF) { }

	// RVA: 0x5C884A8 Offset: 0x5C884A8 VA: 0x5C884A8
	public void OnDancePoolStateSync(uint HNLAMHOJIEJ, uint ONAFOCGOLCO, uint NKBICBOOGOC) { }

	// RVA: 0x5C871E0 Offset: 0x5C871E0 VA: 0x5C871E0
	private void LIEJNADHHOL(uint GGADACIIGMO, uint HNLAMHOJIEJ, uint ONAFOCGOLCO, uint NKBICBOOGOC) { }

	// RVA: 0x5C879F4 Offset: 0x5C879F4 VA: 0x5C879F4
	private void EMFMFMFPEJO(uint GGADACIIGMO, uint HNLAMHOJIEJ, uint ONAFOCGOLCO, uint NKBICBOOGOC) { }

	// RVA: 0x5B4B150 Offset: 0x5B4B150 VA: 0x5B4B150
	public void UpdateDancePool() { }

	// RVA: 0x5C88618 Offset: 0x5C88618 VA: 0x5C88618
	private float LDHICINKHLL(uint GGADACIIGMO, bool MBKMIFEKEJO, uint GIEHEJHPHIE, uint FFGNNLDMBFN) { }

	// RVA: 0x5C88F60 Offset: 0x5C88F60 VA: 0x5C88F60
	private float OPPIIEKIOHK(uint GGADACIIGMO, uint FFGNNLDMBFN) { }

	// RVA: 0x5C88A38 Offset: 0x5C88A38 VA: 0x5C88A38
	private void DIGLHOKKNHF(int NIGFHEGHLIF) { }

	// RVA: 0x5C88B88 Offset: 0x5C88B88 VA: 0x5C88B88
	private void HOLDIEHDLLE() { }

	// RVA: 0x5C881A8 Offset: 0x5C881A8 VA: 0x5C881A8
	private void ACJFCKMKAGE() { }

	// RVA: 0x5C88D74 Offset: 0x5C88D74 VA: 0x5C88D74
	private void PNMPPJPJPIB() { }

	// RVA: 0x5C88228 Offset: 0x5C88228 VA: 0x5C88228
	private void MLLDKHAFGHH() { }

	// RVA: 0x5B34484 Offset: 0x5B34484 VA: 0x5B34484
	public void SetDancePoolEffectActive(bool LECGLOKJGPI) { }

	// RVA: 0x5C893A4 Offset: 0x5C893A4 VA: 0x5C893A4
	private float EONOGPHMEGA(uint NIGFHEGHLIF) { }

	// RVA: 0x5B5AD28 Offset: 0x5B5AD28 VA: 0x5B5AD28
	public void OnEnterSubgameLobbyLW(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B64CA8 Offset: 0x5B64CA8 VA: 0x5B64CA8
	public void OnExitSubgameLobbyLW(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B0F1D8 Offset: 0x5B0F1D8 VA: 0x5B0F1D8
	public bool get_CanMedkitOnMove() { }

	// RVA: 0x5C895E4 Offset: 0x5C895E4 VA: 0x5C895E4
	public bool get_CanPEDOnMove() { }

	// RVA: 0x5B0F138 Offset: 0x5B0F138 VA: 0x5B0F138
	public bool get_IsUsingMedKit() { }

	// RVA: 0x5B0F41C Offset: 0x5B0F41C VA: 0x5B0F41C
	public bool get_IsUsingPED() { }

	// RVA: 0x5C89670 Offset: 0x5C89670 VA: 0x5C89670
	public bool DisableUseConsumableDuringMoving() { }

	// RVA: 0x5C8985C Offset: 0x5C8985C VA: 0x5C8985C
	public void set_CurrentArrestTarget(Player JMBIHKHIHFF) { }

	// RVA: 0x5C898C8 Offset: 0x5C898C8 VA: 0x5C898C8
	public Player get_CurrentArrestTarget() { }

	// RVA: 0x5C89928 Offset: 0x5C89928 VA: 0x5C89928
	public float get_LastDoArrestTime() { }

	// RVA: 0x5C89988 Offset: 0x5C89988 VA: 0x5C89988
	public void set_LastDoArrestTime(float JMBIHKHIHFF) { }

	// RVA: 0x5C899FC Offset: 0x5C899FC VA: 0x5C899FC
	public float get_DoArrestNeedTime() { }

	// RVA: 0x5C89C24 Offset: 0x5C89C24 VA: 0x5C89C24
	public float get_LastCallWeaponTime() { }

	// RVA: 0x5C89C84 Offset: 0x5C89C84 VA: 0x5C89C84
	public void set_LastCallWeaponTime(float JMBIHKHIHFF) { }

	// RVA: 0x5C89CF8 Offset: 0x5C89CF8 VA: 0x5C89CF8
	public float get_CallWeaponNeedTime() { }

	// RVA: 0x5C89F20 Offset: 0x5C89F20 VA: 0x5C89F20
	public float get_LastCallVehicleTime() { }

	// RVA: 0x5C89F80 Offset: 0x5C89F80 VA: 0x5C89F80
	public void set_LastCallVehicleTime(float JMBIHKHIHFF) { }

	// RVA: 0x5C89FF4 Offset: 0x5C89FF4 VA: 0x5C89FF4
	public float get_CallVehicleNeedTime() { }

	// RVA: 0x5C8A21C Offset: 0x5C8A21C VA: 0x5C8A21C
	public float get_LastCallFlightTime() { }

	// RVA: 0x5C8A27C Offset: 0x5C8A27C VA: 0x5C8A27C
	public void set_LastCallFlightTime(float JMBIHKHIHFF) { }

	// RVA: 0x5C8A2F0 Offset: 0x5C8A2F0 VA: 0x5C8A2F0
	public float get_CallFlightNeedTime() { }

	// RVA: 0x5C8A518 Offset: 0x5C8A518 VA: 0x5C8A518
	public bool get_IsInMetropolisNeutral() { }

	// RVA: 0x5C8A574 Offset: 0x5C8A574 VA: 0x5C8A574
	public bool get_IsInMetropolisPrison() { }

	// RVA: 0x5C8A5D8 Offset: 0x5C8A5D8 VA: 0x5C8A5D8
	public void ChangeMetropolisClothes(List<uint> HILIINJKINN, bool MCKKOPBFPHO = false) { }

	// RVA: 0x5C392F8 Offset: 0x5C392F8 VA: 0x5C392F8
	public void SendMetropolisAddBuffMsg() { }

	// RVA: 0x5C8A828 Offset: 0x5C8A828 VA: 0x5C8A828
	public FCLIMEBAODL get_MetroMissionMgr() { }

	// RVA: 0x5C8A880 Offset: 0x5C8A880 VA: 0x5C8A880
	public void UpdateMetropolisMissionList(List<GEGDNKFAMEE> PIHAGDCPLKM) { }

	// RVA: 0x5C8AA74 Offset: 0x5C8AA74 VA: 0x5C8AA74
	public void OnPlayerMetropolisZoneTypeChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5C8AB84 Offset: 0x5C8AB84 VA: 0x5C8AB84
	private void DOFMAFOCFPB(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5C8B084 Offset: 0x5C8B084 VA: 0x5C8B084
	private void OHBOPLJKIPH(uint EMCDJDBDDNA, uint PDEJOFHOHCM) { }

	// RVA: 0x5BD4290 Offset: 0x5BD4290 VA: 0x5BD4290
	public bool get_IsInNetherWorld() { }

	// RVA: 0x5C8B5E0 Offset: 0x5C8B5E0 VA: 0x5C8B5E0
	private void PIOIJFFFBJF(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5B2B2B4 Offset: 0x5B2B2B4 VA: 0x5B2B2B4
	private void FANLABJGFLP(bool EAFHPNNIGKF) { }

	// RVA: 0x5B674B8 Offset: 0x5B674B8 VA: 0x5B674B8
	private bool CHJJLICIOOH(EntityInfo NIEAAMKJFDA) { }

	// RVA: 0x5B6D860 Offset: 0x5B6D860 VA: 0x5B6D860
	private void JLCFBENCIII() { }

	// RVA: 0x5BE9C6C Offset: 0x5BE9C6C VA: 0x5BE9C6C
	private void HOPAEAKJLBH() { }

	// RVA: 0x5C8B728 Offset: 0x5C8B728 VA: 0x5C8B728
	private void DOOHHCKCLCH() { }

	// RVA: 0x5B2B1B4 Offset: 0x5B2B1B4 VA: 0x5B2B1B4
	private void JIBCNEHBPJA(bool NEMMJBBPALN = false) { }

	// RVA: 0x5B0E02C Offset: 0x5B0E02C VA: 0x5B0E02C
	private void BMLOOOKHCAG() { }

	// RVA: 0x5C8BB50 Offset: 0x5C8BB50 VA: 0x5C8BB50
	private void DIMAJOGLGND(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5BFD288 Offset: 0x5BFD288 VA: 0x5BFD288
	public bool get_IsNipCatapultFlying() { }

	// RVA: 0x5C8BEE0 Offset: 0x5C8BEE0 VA: 0x5C8BEE0
	private void FKIIKEEDDCL(float JFNNEFJACOK) { }

	// RVA: 0x5C8C5E8 Offset: 0x5C8C5E8 VA: 0x5C8C5E8
	public LevelNipCatapult GetNipCatapultIAmIn() { }

	// RVA: 0x5C8C640 Offset: 0x5C8C640 VA: 0x5C8C640
	public void EnterNipCatapult(LevelNipCatapult AMBGHKALAMB) { }

	// RVA: 0x5C8CCB4 Offset: 0x5C8CCB4 VA: 0x5C8CCB4
	public void ResetNipCatapultRotation(Quaternion PKBAEGBAOEG) { }

	// RVA: 0x5C8CFE0 Offset: 0x5C8CFE0 VA: 0x5C8CFE0
	private void JDFLPKJOAAK() { }

	// RVA: 0x5C8CE04 Offset: 0x5C8CE04 VA: 0x5C8CE04
	private void NIJLJAKACFG(Quaternion PKBAEGBAOEG) { }

	// RVA: 0x5B89AA0 Offset: 0x5B89AA0 VA: 0x5B89AA0
	private void ANLIHDHPCJP() { }

	// RVA: 0x5C63134 Offset: 0x5C63134 VA: 0x5C63134
	private void KOBBDJCHAKE() { }

	// RVA: 0x5C8D064 Offset: 0x5C8D064 VA: 0x5C8D064
	public void LeaveNipCatapult(LevelNipCatapult AMBGHKALAMB, bool BGKFPJNLCJP, bool MOIJIOAIFGG) { }

	// RVA: 0x5B09910 Offset: 0x5B09910 VA: 0x5B09910
	public bool IsInMovePlatform() { }

	// RVA: 0x5B91660 Offset: 0x5B91660 VA: 0x5B91660
	public uint get_FootMovePlatfromID() { }

	// RVA: 0x5C8D898 Offset: 0x5C8D898 VA: 0x5C8D898
	public Vector3 get_OffsetPositionToMovePlatform() { }

	// RVA: 0x5C8D904 Offset: 0x5C8D904 VA: 0x5C8D904
	public void TryAddPlatformToPendingList(LevelMovePlatform BIIOBHGCFCJ) { }

	// RVA: 0x5C8DAFC Offset: 0x5C8DAFC VA: 0x5C8DAFC
	public void TryClearPendingPlatformList() { }

	// RVA: 0x5C8DBA4 Offset: 0x5C8DBA4 VA: 0x5C8DBA4
	public void TryRemovePlatformInPendingList(LevelMovePlatform BIIOBHGCFCJ) { }

	// RVA: 0x5C8DC54 Offset: 0x5C8DC54 VA: 0x5C8DC54
	public LevelMovePlatform TryGetPlatformInPendingList(int KPOPBJOJPNH) { }

	// RVA: 0x5C8DD20 Offset: 0x5C8DD20 VA: 0x5C8DD20
	public void KeepLocalPositionAndDirectionWhenMovePlatformMove(uint NCDDKNLPCIA) { }

	// RVA: 0x5C8DE28 Offset: 0x5C8DE28 VA: 0x5C8DE28
	private bool EHNKAJCALFG() { }

	// RVA: 0x5B585A4 Offset: 0x5B585A4 VA: 0x5B585A4
	protected void MLGLMFINHKJ(LevelMovePlatform PFEHNBLICNI) { }

	// RVA: 0x5C8E590 Offset: 0x5C8E590 VA: 0x5C8E590
	public void TryRefreshDirOnPlatform() { }

	// RVA: 0x5C8E354 Offset: 0x5C8E354 VA: 0x5C8E354
	protected void GEOLBELMKML() { }

	// RVA: 0x5C8E644 Offset: 0x5C8E644 VA: 0x5C8E644
	protected void EDFELFEOMIJ() { }

	// RVA: 0x5C8E7FC Offset: 0x5C8E7FC VA: 0x5C8E7FC
	public void ForceEnterMovePlatform(LevelMovePlatform BIIOBHGCFCJ) { }

	// RVA: 0x5BC28AC Offset: 0x5BC28AC VA: 0x5BC28AC
	public void ForceExitMovePlatform() { }

	// RVA: 0x5C8E1B4 Offset: 0x5C8E1B4 VA: 0x5C8E1B4
	public bool get_IsOnZeppelin() { }

	// RVA: 0x5B46390 Offset: 0x5B46390 VA: 0x5B46390
	public bool get_IsOnWLGP25Island() { }

	// RVA: 0x5C8EB14 Offset: 0x5C8EB14 VA: 0x5C8EB14
	protected bool KPDEKEADLBA() { }

	// RVA: 0x5B633F8 Offset: 0x5B633F8 VA: 0x5B633F8
	public void OnExitMovePlatform(LevelMovePlatform PFEHNBLICNI) { }

	// RVA: 0x5B73C4C Offset: 0x5B73C4C VA: 0x5B73C4C
	private void MFHNNOFPCDO(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B6F144 Offset: 0x5B6F144 VA: 0x5B6F144
	private void IPHCHNLKLOP(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B73E40 Offset: 0x5B73E40 VA: 0x5B73E40
	private void JDMOIOPKPDK(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B773BC Offset: 0x5B773BC VA: 0x5B773BC
	private void AJGJGCDJHKI(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B8C678 Offset: 0x5B8C678 VA: 0x5B8C678
	private void OLJJBEHJFDP(Vector3 HGHHNLPIDFD) { }

	// RVA: 0x5B462C4 Offset: 0x5B462C4 VA: 0x5B462C4
	public void GetOffMovePlatForm() { }

	// RVA: 0x5BE4748 Offset: 0x5BE4748 VA: 0x5BE4748
	public void CheckEnterMotionPlatformOnRevive(float AKKBFNJBBGH) { }

	// RVA: 0x5C8EC64 Offset: 0x5C8EC64 VA: 0x5C8EC64
	private void BJGAGDCDJNP(uint EPECAJIDFMG, uint BIMNBPDIDFC) { }

	// RVA: 0x5C8F0A8 Offset: 0x5C8F0A8 VA: 0x5C8F0A8
	private void FMFIIIHAPBD(bool NKJBGGDEANL) { }

	// RVA: 0x5C8F3E0 Offset: 0x5C8F3E0 VA: 0x5C8F3E0
	private void KOAKMDCOMNO(bool EPECAJIDFMG, bool BIMNBPDIDFC) { }

	// RVA: 0x5C8F4C0 Offset: 0x5C8F4C0 VA: 0x5C8F4C0
	public bool IsUsePersonalShop() { }

	// RVA: 0x5B2E004 Offset: 0x5B2E004 VA: 0x5B2E004
	private void LHLGOIEIFMK() { }

	[CompilerGenerated]
	// RVA: 0x5C8F520 Offset: 0x5C8F520 VA: 0x5C8F520
	public bool get_IsSkillJumping() { }

	[CompilerGenerated]
	// RVA: 0x5C8F52C Offset: 0x5C8F52C VA: 0x5C8F52C
	private void GFJNFFNHMFC(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C8F538 Offset: 0x5C8F538 VA: 0x5C8F538
	public bool get_SkillJumpParity() { }

	[CompilerGenerated]
	// RVA: 0x5C8F544 Offset: 0x5C8F544 VA: 0x5C8F544
	private void JINILECNGHI(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C8F550 Offset: 0x5C8F550 VA: 0x5C8F550
	public float get_SkillJumpHorizontalSpeed() { }

	[CompilerGenerated]
	// RVA: 0x5C8F558 Offset: 0x5C8F558 VA: 0x5C8F558
	private void BLHKAHENKKH(float JMBIHKHIHFF) { }

	// RVA: 0x5C8F560 Offset: 0x5C8F560 VA: 0x5C8F560
	public bool get_HasSkillJumpFlag() { }

	// RVA: 0x5C8F5E8 Offset: 0x5C8F5E8 VA: 0x5C8F5E8
	public void BeginSkillJump(float CBCAEODFFIB) { }

	// RVA: 0x5B2B3E4 Offset: 0x5B2B3E4 VA: 0x5B2B3E4
	public void ClearSkillJump() { }

	// RVA: 0x5C8F674 Offset: 0x5C8F674 VA: 0x5C8F674
	internal void MFNBBMEPHNB() { }

	// RVA: 0x5AF69C0 Offset: 0x5AF69C0 VA: 0x5AF69C0
	private void KODOAODPPLK(float INFIEKFHMAG, float ALIKHFBGEHE) { }

	// RVA: 0x5C8F6F8 Offset: 0x5C8F6F8 VA: 0x5C8F6F8
	private void MKHOMNCDNOM() { }

	// RVA: 0x5B2048C Offset: 0x5B2048C VA: 0x5B2048C
	public Player.DLELIGPICPB get_MyPhsXData() { }

	// RVA: 0x5C8F830 Offset: 0x5C8F830 VA: 0x5C8F830
	protected float OPLJLNBCEEK() { }

	// RVA: 0x5C8F954 Offset: 0x5C8F954 VA: 0x5C8F954
	protected float PLDEKDEMNEC() { }

	// RVA: 0x5BC2810 Offset: 0x5BC2810 VA: 0x5BC2810
	public void ForceStopWalking() { }

	// RVA: 0x5C8FA40 Offset: 0x5C8FA40 VA: 0x5C8FA40
	public float GetCurrentDashSpeed() { }

	// RVA: 0x5C42F04 Offset: 0x5C42F04 VA: 0x5C42F04
	public void StartDashSpeedLerp(bool ANNJBKHAAHO) { }

	// RVA: 0x5C8FBFC Offset: 0x5C8FBFC VA: 0x5C8FBFC
	public void RefreshDashSpeedLerpValueWhenSpeedChaned() { }

	// RVA: 0x5C435CC Offset: 0x5C435CC VA: 0x5C435CC
	public void StopDashSpeedLerp(bool OOGKMBEFKML) { }

	// RVA: 0x5C8FCA4 Offset: 0x5C8FCA4 VA: 0x5C8FCA4
	public void ClearDashLerp() { }

	// RVA: 0x5C8FD0C Offset: 0x5C8FD0C VA: 0x5C8FD0C
	private void AFBECLOOFAL() { }

	// RVA: 0x5C8FB38 Offset: 0x5C8FB38 VA: 0x5C8FB38
	private bool EODHDAINOOP() { }

	// RVA: 0x5C8FDD4 Offset: 0x5C8FDD4 VA: 0x5C8FDD4
	private Vector3 EHCPMNKGNGK(Vector3 MAHJMLIPLPB, float JFNNEFJACOK) { }

	// RVA: 0x5C90148 Offset: 0x5C90148 VA: 0x5C90148
	private Vector3 FOGDMKKGDPK(Vector3 EODPILMLGHF, Vector3 MAHJMLIPLPB, float JFNNEFJACOK) { }

	// RVA: 0x5C904C4 Offset: 0x5C904C4 VA: 0x5C904C4 Slot: 362
	protected virtual void AEMFFDAOIBA(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C615D8 Offset: 0x5C615D8 VA: 0x5C615D8
	private bool EIKPKHJPEJN() { }

	// RVA: 0x5C938D0 Offset: 0x5C938D0 VA: 0x5C938D0
	private void AAONLBLPION(bool AEAKLOFDCAF, Vector3 IAEIEIFLOKG, float MHBJPGIEICE) { }

	// RVA: 0x5C61A00 Offset: 0x5C61A00 VA: 0x5C61A00
	private void JFECEHEONPE() { }

	// RVA: 0x5C60048 Offset: 0x5C60048 VA: 0x5C60048
	private void HOJCFCFECIG() { }

	// RVA: 0x5C9303C Offset: 0x5C9303C VA: 0x5C9303C
	private bool OPAMILBLIIG(Vector3 PNEJHAAPLDF, out bool MOLMNIFELAP) { }

	// RVA: 0x5C61AC0 Offset: 0x5C61AC0 VA: 0x5C61AC0
	private bool MEECMIDPOKE(Vector3 PNEJHAAPLDF, bool KGBJOIIMIAB, out float DHNKCEHIKPE, out Vector3 IAEIEIFLOKG, out float MHBJPGIEICE, out bool AEAKLOFDCAF) { }

	// RVA: 0x5C61714 Offset: 0x5C61714 VA: 0x5C61714
	private Player.JOAGNBOJAEG KABLCIKNDFL(Vector3 PNEJHAAPLDF, Vector3 IAEIEIFLOKG, float MHBJPGIEICE, float KHOPBDFHFBG, out float DHNKCEHIKPE) { }

	// RVA: 0x5C93FD4 Offset: 0x5C93FD4 VA: 0x5C93FD4
	private float DFAJGGGOEGM(float MHBJPGIEICE, float KHOPBDFHFBG) { }

	// RVA: 0x5C93BEC Offset: 0x5C93BEC VA: 0x5C93BEC
	private Player.JOAGNBOJAEG LHBHEFKFJGM(Vector3 BGAILENMDAO, Vector3 IAEIEIFLOKG, float MHBJPGIEICE, float KHOPBDFHFBG, out float DHNKCEHIKPE) { }

	// RVA: 0x5C93B40 Offset: 0x5C93B40 VA: 0x5C93B40
	private bool GKGCONIDGLH(int FFFNPOFAJIF) { }

	// RVA: 0x5C939F4 Offset: 0x5C939F4 VA: 0x5C939F4
	private bool CLNPPKIPIIO() { }

	// RVA: 0x5C940C4 Offset: 0x5C940C4 VA: 0x5C940C4
	public Vector3 get_CenterOffset() { }

	// RVA: 0x5C14E64 Offset: 0x5C14E64 VA: 0x5C14E64
	private bool FLHNGMNONPD(Vector3 DDJNJHKNOED, Vector3 ENGPMANLEAP, float NNMBFBKILKN, int BGLEFMGFAFB, out RaycastHit MGNCDLKKALN, QueryTriggerInteraction FLCKEANKCLG = 0) { }

	// RVA: 0x5C941C0 Offset: 0x5C941C0 VA: 0x5C941C0
	private void CGMNICCKDKO(Vector3 DDJNJHKNOED, out Vector3 BNLEGAMMCDJ, out Vector3 EJHJAPCGLIB, out float MDDFLHGBIDI) { }

	// RVA: 0x5C943D4 Offset: 0x5C943D4 VA: 0x5C943D4
	private bool ODCPBHAKJOE(Vector3 DDJNJHKNOED) { }

	// RVA: 0x5C9457C Offset: 0x5C9457C VA: 0x5C9457C
	private bool DGKCIPEIOBO(Vector3 IPEIHOPGCMG, Vector3 EJNOAAFPGDF) { }

	// RVA: 0x5C947E0 Offset: 0x5C947E0 VA: 0x5C947E0
	private bool NAPJCMCDCOD(Vector3 IPEIHOPGCMG, Vector3 EJNOAAFPGDF) { }

	// RVA: 0x5C93338 Offset: 0x5C93338 VA: 0x5C93338
	private bool LOEEIOFGLKL(Vector3 AIPELBIMJGM, Vector3 IPGGFNPPJNF) { }

	// RVA: 0x5C94AC8 Offset: 0x5C94AC8 VA: 0x5C94AC8
	private bool PMGFKGGIIII(Vector3 AIPELBIMJGM, Vector3 IPGGFNPPJNF) { }

	// RVA: 0x5C95098 Offset: 0x5C95098 VA: 0x5C95098
	private bool CJODPNCLFIP(Vector3 AIPELBIMJGM, Vector3 IPGGFNPPJNF) { }

	// RVA: 0x5B0E130 Offset: 0x5B0E130 VA: 0x5B0E130
	public void UpdateFallingPose(bool OLKLHBAJKJF) { }

	// RVA: 0x5B78CE4 Offset: 0x5B78CE4 VA: 0x5B78CE4
	private void GNBBMJNFGDE(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C959C8 Offset: 0x5C959C8 VA: 0x5C959C8
	public bool get_EnableAccelerationOnFalling() { }

	[CompilerGenerated]
	// RVA: 0x5C95B20 Offset: 0x5C95B20 VA: 0x5C95B20
	public bool get_FirstFastRunningFall() { }

	[CompilerGenerated]
	// RVA: 0x5C95B2C Offset: 0x5C95B2C VA: 0x5C95B2C
	public void set_FirstFastRunningFall(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5C95B38 Offset: 0x5C95B38 VA: 0x5C95B38
	public bool get_FirstRunningFall() { }

	[CompilerGenerated]
	// RVA: 0x5C95B44 Offset: 0x5C95B44 VA: 0x5C95B44
	public void set_FirstRunningFall(bool JMBIHKHIHFF) { }

	// RVA: 0x5B73FEC Offset: 0x5B73FEC VA: 0x5B73FEC
	private void KFGBIPKFCOD(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C96004 Offset: 0x5C96004 VA: 0x5C96004
	private void KKECMPEMGIH() { }

	// RVA: 0x5C958E8 Offset: 0x5C958E8 VA: 0x5C958E8
	private bool HLHPMAJMPDM() { }

	// RVA: 0x5C962E8 Offset: 0x5C962E8 VA: 0x5C962E8
	public void CheckNeedFakeHeight() { }

	// RVA: 0x5C95D18 Offset: 0x5C95D18 VA: 0x5C95D18
	private void LNMLINOLGGG() { }

	// RVA: 0x5C965F8 Offset: 0x5C965F8 VA: 0x5C965F8
	private void HNBANDKNEKN(bool FCMHHCIPIKF) { }

	// RVA: 0x5B75E50 Offset: 0x5B75E50 VA: 0x5B75E50
	private void OPCFMECCGOM(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B75CA4 Offset: 0x5B75CA4 VA: 0x5B75CA4
	private void BOCFNPGOMEL(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B76F00 Offset: 0x5B76F00 VA: 0x5B76F00
	private void AABIPOMGLGA(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B79780 Offset: 0x5B79780 VA: 0x5B79780
	protected void IFFIGPLBNEG(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C97298 Offset: 0x5C97298 VA: 0x5C97298
	protected void MOPAEPBIJAO(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B7DF9C Offset: 0x5B7DF9C VA: 0x5B7DF9C
	private void EALBHLAKJHC(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B7C67C Offset: 0x5B7C67C VA: 0x5B7C67C
	private void KLABEMDPKKO(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B7CFDC Offset: 0x5B7CFDC VA: 0x5B7CFDC
	private void BPPLOPDCAFK(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B0BFB8 Offset: 0x5B0BFB8 VA: 0x5B0BFB8
	private void OBBAPFLEEKB(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B7B63C Offset: 0x5B7B63C VA: 0x5B7B63C
	private void NLGKAEAHFDC(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C97B28 Offset: 0x5C97B28 VA: 0x5C97B28 Slot: 363
	protected virtual void CFCMGGOILOJ(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B7BA94 Offset: 0x5B7BA94 VA: 0x5B7BA94
	private void MLDPIEDNDAD(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B7EA3C Offset: 0x5B7EA3C VA: 0x5B7EA3C
	private void HHNJMIBIBBE(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C98060 Offset: 0x5C98060 VA: 0x5C98060
	public void SimOnFerrisWheel(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5C980D8 Offset: 0x5C980D8 VA: 0x5C980D8
	public bool CanOpenParachuting(float JGPEBEGNBGC) { }

	// RVA: 0x5C98200 Offset: 0x5C98200 VA: 0x5C98200
	public void EnableSpeedLineEffect(bool GCDNEOOIDCF) { }

	// RVA: 0x5B77568 Offset: 0x5B77568 VA: 0x5B77568
	private void LBCINOCOFJC(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5B57EE4 Offset: 0x5B57EE4 VA: 0x5B57EE4
	private void PHBCJIJOIOE(LevelTriggerFountain HBKCNACGHEB) { }

	// RVA: 0x5C96E24 Offset: 0x5C96E24 VA: 0x5C96E24
	public void PostParachutingTransformChange(Transform AGKEFFCFDLL, float JFNNEFJACOK) { }

	// RVA: 0x5C96BEC Offset: 0x5C96BEC VA: 0x5C96BEC
	private bool AGACCDGKBNN(Vector3 KIEMACCNKFO, Vector3 GLAPJEIHLPJ, float KMMCEBPMHOI, uint INOLKHCMLNA) { }

	// RVA: 0x5C98364 Offset: 0x5C98364 VA: 0x5C98364
	protected void EAOOPEMIHKP() { }

	// RVA: 0x5C98ADC Offset: 0x5C98ADC VA: 0x5C98ADC Slot: 364
	public virtual bool IsJumpCanMove() { }

	// RVA: 0x5B59BE0 Offset: 0x5B59BE0 VA: 0x5B59BE0
	private void PIDFHIINBHN(LevelJumpPad FDJIDAHPAFC) { }

	// RVA: 0x5B93E38 Offset: 0x5B93E38 VA: 0x5B93E38
	public int get_CurHP() { }

	// RVA: 0x5B44758 Offset: 0x5B44758 VA: 0x5B44758
	public void set_CurHP(int JMBIHKHIHFF) { }

	// RVA: 0x5AF5B4C Offset: 0x5AF5B4C VA: 0x5AF5B4C
	public int get_MaxHP() { }

	// RVA: 0x5C98B30 Offset: 0x5C98B30 VA: 0x5C98B30
	public void set_MaxHP(int JMBIHKHIHFF) { }

	// RVA: 0x5C98C4C Offset: 0x5C98C4C VA: 0x5C98C4C
	public uint get_SamoAIDramaID() { }

	// RVA: 0x5B01DB4 Offset: 0x5B01DB4 VA: 0x5B01DB4
	public int get_OriginalMaxHP() { }

	// RVA: 0x5C98D60 Offset: 0x5C98D60 VA: 0x5C98D60
	public int get_RemainingCapacity() { }

	// RVA: 0x5BF9890 Offset: 0x5BF9890 VA: 0x5BF9890
	public int get_CurEP() { }

	// RVA: 0x5C98E78 Offset: 0x5C98E78 VA: 0x5C98E78
	public void set_CurEP(int JMBIHKHIHFF) { }

	// RVA: 0x5B3CD4C Offset: 0x5B3CD4C VA: 0x5B3CD4C
	public int get_CurAP() { }

	// RVA: 0x5C98F94 Offset: 0x5C98F94 VA: 0x5C98F94
	public void set_CurAP(int JMBIHKHIHFF) { }

	// RVA: 0x5C990B0 Offset: 0x5C990B0 VA: 0x5C990B0
	public int get_MaxAP() { }

	// RVA: 0x5B93F48 Offset: 0x5B93F48 VA: 0x5B93F48
	public int get_CurTempSP() { }

	// RVA: 0x5B94058 Offset: 0x5B94058 VA: 0x5B94058
	public void set_CurTempSP(int JMBIHKHIHFF) { }

	// RVA: 0x5C991C4 Offset: 0x5C991C4 VA: 0x5C991C4
	public int get_MaxTempSP() { }

	// RVA: 0x5C992DC Offset: 0x5C992DC VA: 0x5C992DC
	public void set_MaxTempSP(int JMBIHKHIHFF) { }

	// RVA: 0x5B9416C Offset: 0x5B9416C VA: 0x5B9416C
	public int get_CurPermSP() { }

	// RVA: 0x5B9427C Offset: 0x5B9427C VA: 0x5B9427C
	public void set_CurPermSP(int JMBIHKHIHFF) { }

	// RVA: 0x5C993F8 Offset: 0x5C993F8 VA: 0x5C993F8
	public bool get_IsRMDEatFull() { }

	// RVA: 0x5C99514 Offset: 0x5C99514 VA: 0x5C99514
	public uint get_SlideGroup() { }

	// RVA: 0x5C99628 Offset: 0x5C99628 VA: 0x5C99628
	public int get_MaxPermSP() { }

	// RVA: 0x5C99738 Offset: 0x5C99738 VA: 0x5C99738
	public void set_MaxPermSP(int JMBIHKHIHFF) { }

	// RVA: 0x5BACCA0 Offset: 0x5BACCA0 VA: 0x5BACCA0
	public int get_HaveRevivedCount() { }

	// RVA: 0x5C99854 Offset: 0x5C99854 VA: 0x5C99854
	public int get_AutoSelfReviveUsedTimes() { }

	// RVA: 0x5C99970 Offset: 0x5C99970 VA: 0x5C99970
	public int get_AutoSelfReviveRemainingTimes() { }

	// RVA: 0x5C99A84 Offset: 0x5C99A84 VA: 0x5C99A84
	public bool get_HasFinishedFirstSkyDiving() { }

	// RVA: 0x5C99B90 Offset: 0x5C99B90 VA: 0x5C99B90
	private void DDCINJBLPMB(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5B9EF50 Offset: 0x5B9EF50 VA: 0x5B9EF50
	public bool IsInSkydivingState() { }

	// RVA: 0x5B9F088 Offset: 0x5B9F088 VA: 0x5B9F088
	public bool CanSwapWeaponInSkydiving() { }

	// RVA: 0x5C99C90 Offset: 0x5C99C90 VA: 0x5C99C90
	public int get_RevivalOthersCount() { }

	// RVA: 0x5C6BCF4 Offset: 0x5C6BCF4 VA: 0x5C6BCF4
	public bool get_IsKnockDownFromPRI() { }

	// RVA: 0x5C99DA0 Offset: 0x5C99DA0 VA: 0x5C99DA0
	public int get_ResurrectTeammateCount() { }

	// RVA: 0x5C99EB0 Offset: 0x5C99EB0 VA: 0x5C99EB0
	public uint get_SoloRevivePointCnt() { }

	// RVA: 0x5C99FC4 Offset: 0x5C99FC4 VA: 0x5C99FC4
	public bool get_UsingRevivePoint() { }

	// RVA: 0x5C9A0E4 Offset: 0x5C9A0E4 VA: 0x5C9A0E4
	public uint get_UsingReivePointID() { }

	// RVA: 0x5C9A1F0 Offset: 0x5C9A1F0 VA: 0x5C9A1F0
	public int get_CurRebornLife() { }

	// RVA: 0x5C577C8 Offset: 0x5C577C8 VA: 0x5C577C8
	public float get_CurFootballRadius() { }

	// RVA: 0x5C9A314 Offset: 0x5C9A314 VA: 0x5C9A314
	public int get_CurrentDeathCount() { }

	// RVA: 0x5BF99A0 Offset: 0x5BF99A0 VA: 0x5BF99A0
	public int get_MaxEP() { }

	// RVA: 0x5C9A42C Offset: 0x5C9A42C VA: 0x5C9A42C
	public void set_MaxEP(int JMBIHKHIHFF) { }

	// RVA: 0x5C9A548 Offset: 0x5C9A548 VA: 0x5C9A548
	public int get_CurCoin() { }

	// RVA: 0x5C9A654 Offset: 0x5C9A654 VA: 0x5C9A654
	public int get_CoinEarnedCurRound() { }

	// RVA: 0x5C9A76C Offset: 0x5C9A76C VA: 0x5C9A76C
	public int get_CoinCostCurRound() { }

	// RVA: 0x5C9A884 Offset: 0x5C9A884 VA: 0x5C9A884
	public uint get_CurCSShopReinforceToken() { }

	// RVA: 0x5B96030 Offset: 0x5B96030 VA: 0x5B96030
	public bool get_InWarningZone() { }

	// RVA: 0x5C9A990 Offset: 0x5C9A990 VA: 0x5C9A990
	public int get_FactionId() { }

	// RVA: 0x5BFAF20 Offset: 0x5BFAF20 VA: 0x5BFAF20
	public int get_Identity() { }

	// RVA: 0x5C9AAA0 Offset: 0x5C9AAA0 VA: 0x5C9AAA0
	public float get_UGCWeaponDamageRate() { }

	// RVA: 0x5C9ABB4 Offset: 0x5C9ABB4 VA: 0x5C9ABB4
	public int get_ODFactionId() { }

	// RVA: 0x5C9ACC4 Offset: 0x5C9ACC4 VA: 0x5C9ACC4
	public PNCFBPGPEPL get_Status() { }

	// RVA: 0x5C9ADDC Offset: 0x5C9ADDC VA: 0x5C9ADDC
	public int get_OBCount() { }

	// RVA: 0x5C9AEF8 Offset: 0x5C9AEF8 VA: 0x5C9AEF8
	public bool get_HasTeammateOB() { }

	// RVA: 0x5C9B01C Offset: 0x5C9B01C VA: 0x5C9B01C
	public bool get_HasAdminOB() { }

	// RVA: 0x5C9B138 Offset: 0x5C9B138 VA: 0x5C9B138
	public int get_FriendOBCount() { }

	// RVA: 0x5C9B250 Offset: 0x5C9B250 VA: 0x5C9B250
	public int get_StreamerOBCount() { }

	// RVA: 0x5C9B368 Offset: 0x5C9B368 VA: 0x5C9B368
	public int get_KillEnemyToAddSpKillCount() { }

	// RVA: 0x5C9B480 Offset: 0x5C9B480 VA: 0x5C9B480
	public byte get_LikeCount() { }

	// RVA: 0x5C9B58C Offset: 0x5C9B58C VA: 0x5C9B58C
	public EMKNPFMCLNB GetStartFireState() { }

	// RVA: 0x5B686BC Offset: 0x5B686BC VA: 0x5B686BC
	public int get_CurHype() { }

	// RVA: 0x5BCDEC0 Offset: 0x5BCDEC0 VA: 0x5BCDEC0
	public int get_CurHypeLevel() { }

	// RVA: 0x5C9B5EC Offset: 0x5C9B5EC VA: 0x5C9B5EC
	public uint get_CurEpicClothLevel() { }

	// RVA: 0x5C9B6F8 Offset: 0x5C9B6F8 VA: 0x5C9B6F8
	public bool IsDragonTaskPlayer() { }

	// RVA: 0x5C9B754 Offset: 0x5C9B754 VA: 0x5C9B754
	public bool CanSkipragonTask() { }

	[CompilerGenerated]
	// RVA: 0x5C9B7D4 Offset: 0x5C9B7D4 VA: 0x5C9B7D4
	public bool get_StillChallengeWhenCanSkipDragonTask() { }

	[CompilerGenerated]
	// RVA: 0x5C9B7E0 Offset: 0x5C9B7E0 VA: 0x5C9B7E0
	public void set_StillChallengeWhenCanSkipDragonTask(bool JMBIHKHIHFF) { }

	// RVA: 0x5C9B7EC Offset: 0x5C9B7EC VA: 0x5C9B7EC
	public int get_MaxHype() { }

	// RVA: 0x5BB1C24 Offset: 0x5BB1C24 VA: 0x5BB1C24
	public int get_MaxHypeLevel() { }

	// RVA: 0x5C9B8FC Offset: 0x5C9B8FC VA: 0x5C9B8FC
	public int get_Score() { }

	// RVA: 0x5C9BA08 Offset: 0x5C9BA08 VA: 0x5C9BA08
	public bool get_LinkActivityFinished() { }

	// RVA: 0x5B1D3C8 Offset: 0x5B1D3C8 VA: 0x5B1D3C8
	public int get_CurrentTrainingZoneType() { }

	// RVA: 0x5C9BB28 Offset: 0x5C9BB28 VA: 0x5C9BB28
	public uint get_TrainingGameQueueIndex() { }

	// RVA: 0x5C9BC40 Offset: 0x5C9BC40 VA: 0x5C9BC40
	public int get_SelectedEquipSetIndex() { }

	// RVA: 0x5C9BD58 Offset: 0x5C9BD58 VA: 0x5C9BD58
	public uint get_AndrewSkillEffectCount() { }

	// RVA: 0x5B95E40 Offset: 0x5B95E40 VA: 0x5B95E40
	public int get_HealGunTreatmentDecrease() { }

	// RVA: 0x5C9BE6C Offset: 0x5C9BE6C VA: 0x5C9BE6C
	public uint get_TrainingTokenGainLeft() { }

	// RVA: 0x5C9BECC Offset: 0x5C9BECC VA: 0x5C9BECC
	public bool get_IsInTrap() { }

	// RVA: 0x5C9C02C Offset: 0x5C9C02C VA: 0x5C9C02C
	public int get_StropDashCDEndTime() { }

	// RVA: 0x5C9C140 Offset: 0x5C9C140 VA: 0x5C9C140
	public uint get_MatchStartBuffDataId() { }

	// RVA: 0x5C9C254 Offset: 0x5C9C254 VA: 0x5C9C254
	public uint get_MatchShopBuffDataId() { }

	// RVA: 0x5C9C368 Offset: 0x5C9C368 VA: 0x5C9C368
	public byte get_ScanEnemyCount() { }

	// RVA: 0x5C9C474 Offset: 0x5C9C474 VA: 0x5C9C474
	public bool get_IsJammerBlocking() { }

	// RVA: 0x5C9C588 Offset: 0x5C9C588 VA: 0x5C9C588
	public void OnJammerBlockingChanged(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5C9C664 Offset: 0x5C9C664 VA: 0x5C9C664
	private void DDCHEDDPDDF(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5C9C804 Offset: 0x5C9C804 VA: 0x5C9C804
	public byte get_BlackHoleAbsorbPhase() { }

	// RVA: 0x5C9C910 Offset: 0x5C9C910 VA: 0x5C9C910
	public int get_BlackHoleAbsorbCDEndTimeMs() { }

	// RVA: 0x5C9CA1C Offset: 0x5C9CA1C VA: 0x5C9CA1C
	public byte get_DetectiveScanStage() { }

	// RVA: 0x5C9CB30 Offset: 0x5C9CB30 VA: 0x5C9CB30
	public int get_PLAYER_INGAME_SHOP_TOKEN() { }

	// RVA: 0x5C9CC3C Offset: 0x5C9CC3C VA: 0x5C9CC3C
	public uint get_BRShopTokenGunTeamHitProgress() { }

	// RVA: 0x5C9CD48 Offset: 0x5C9CD48 VA: 0x5C9CD48
	public int get_BeHurtExpendEpMax() { }

	// RVA: 0x5B51548 Offset: 0x5B51548 VA: 0x5B51548
	public float get_BeHurtExpendEpValue() { }

	// RVA: 0x5C9CE5C Offset: 0x5C9CE5C VA: 0x5C9CE5C
	public bool GetSkillRemoteRescueCanUse() { }

	// RVA: 0x5C9CF70 Offset: 0x5C9CF70 VA: 0x5C9CF70
	public uint get_CurLeftFreeAutoReviveNum() { }

	// RVA: 0x5C9CFD0 Offset: 0x5C9CFD0 VA: 0x5C9CFD0
	public uint get_CurMaxFreeAutoReviveNum() { }

	// RVA: 0x5C9D030 Offset: 0x5C9D030 VA: 0x5C9D030 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x5C9D090 Offset: 0x5C9D090 VA: 0x5C9D090 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x5CA67DC Offset: 0x5CA67DC VA: 0x5CA67DC
	public float get_GraffitiSanctuaryEnergy() { }

	// RVA: 0x5CA68F0 Offset: 0x5CA68F0 VA: 0x5CA68F0
	public float get_GraffitiSanctuaryMaxEnergy() { }

	// RVA: 0x5CA6A04 Offset: 0x5CA6A04 VA: 0x5CA6A04
	public uint get_CSAbilityPointCurLevel() { }

	// RVA: 0x5CA6B18 Offset: 0x5CA6B18 VA: 0x5CA6B18
	public int get_CSAbilityPoint() { }

	// RVA: 0x5CA6C24 Offset: 0x5CA6C24 VA: 0x5CA6C24
	public float get_BRRatingNum() { }

	// RVA: 0x5CA6D30 Offset: 0x5CA6D30 VA: 0x5CA6D30
	public uint get_SkillMightyEnergy() { }

	// RVA: 0x5CA6E50 Offset: 0x5CA6E50 VA: 0x5CA6E50
	public bool get_IsSkillMightyEnergyActive() { }

	// RVA: 0x5CA6F68 Offset: 0x5CA6F68 VA: 0x5CA6F68
	public int get_SkillMightyMaxEnergy() { }

	// RVA: 0x5CA7024 Offset: 0x5CA7024 VA: 0x5CA7024
	public float get_SkillMightyEnergyRatio() { }

	// RVA: 0x5CA70C0 Offset: 0x5CA70C0 VA: 0x5CA70C0
	public bool get_IsSkillMightyEnergyFull() { }

	// RVA: 0x5CA7158 Offset: 0x5CA7158 VA: 0x5CA7158
	public byte get_UpgradeLevel() { }

	// RVA: 0x5CA7274 Offset: 0x5CA7274 VA: 0x5CA7274
	public byte get_CurLevelNeedGen() { }

	// RVA: 0x5CA7390 Offset: 0x5CA7390 VA: 0x5CA7390
	public byte get_UpgradeGemCnt() { }

	// RVA: 0x5CA74A4 Offset: 0x5CA74A4 VA: 0x5CA74A4
	private void LNAMAECFFND(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CA75E0 Offset: 0x5CA75E0 VA: 0x5CA75E0
	private void DCKCKDIEBFH(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CA7718 Offset: 0x5CA7718 VA: 0x5CA7718
	private void OJOIGEJLHPA(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x5CA7854 Offset: 0x5CA7854 VA: 0x5CA7854
	private void ONFLAIABAJF(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CA7938 Offset: 0x5CA7938 VA: 0x5CA7938
	private void AMLAPCBJGKI(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5B6F850 Offset: 0x5B6F850 VA: 0x5B6F850
	public JDCPPEDBDFA get_PlayerSkillImmortalityState() { }

	// RVA: 0x5CA7A74 Offset: 0x5CA7A74 VA: 0x5CA7A74
	private void JBLFANDAENE(byte EPECAJIDFMG, byte BIMNBPDIDFC) { }

	// RVA: 0x5CA7AF8 Offset: 0x5CA7AF8 VA: 0x5CA7AF8
	public int get_IceWallMakerLevel() { }

	// RVA: 0x5CA7C08 Offset: 0x5CA7C08 VA: 0x5CA7C08
	public bool get_IsInBattle() { }

	// RVA: 0x5CA7D14 Offset: 0x5CA7D14 VA: 0x5CA7D14
	public byte get_BeingRescuredState() { }

	// RVA: 0x5CA7E20 Offset: 0x5CA7E20 VA: 0x5CA7E20
	public bool get_IsBeingRescued() { }

	// RVA: 0x5CA7F40 Offset: 0x5CA7F40 VA: 0x5CA7F40
	private void NCMLHCEMEKF(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CA808C Offset: 0x5CA808C VA: 0x5CA808C
	private void IPAEMJHHNCF(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CA828C Offset: 0x5CA828C VA: 0x5CA828C
	private void CBHCMMPPEGO(uint EPECAJIDFMG, uint BIMNBPDIDFC) { }

	// RVA: 0x5CA8308 Offset: 0x5CA8308 VA: 0x5CA8308
	private void NLANCGNFALD(sbyte EPECAJIDFMG, sbyte BIMNBPDIDFC) { }

	// RVA: 0x5CA8380 Offset: 0x5CA8380 VA: 0x5CA8380
	private void NEHAODDIMAG(float EPECAJIDFMG, float BIMNBPDIDFC) { }

	// RVA: 0x5CA8418 Offset: 0x5CA8418 VA: 0x5CA8418
	private void EIIGMJGIDAK(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CA8494 Offset: 0x5CA8494 VA: 0x5CA8494
	private void BIFBKGEBIHG(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CA8624 Offset: 0x5CA8624 VA: 0x5CA8624
	private void GOKCKDCNBDN(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5B4B090 Offset: 0x5B4B090 VA: 0x5B4B090
	private void LLPKJKLDDMC() { }

	// RVA: 0x5CA8FC0 Offset: 0x5CA8FC0 VA: 0x5CA8FC0
	private void KMHHAIGNIBG() { }

	// RVA: 0x5CA9284 Offset: 0x5CA9284 VA: 0x5CA9284
	private bool IKMOGIGDFMB(uint DEKJCDHOMCE) { }

	// RVA: 0x5CA93AC Offset: 0x5CA93AC VA: 0x5CA93AC
	private bool EBJKPKOMHDO() { }

	// RVA: 0x5B29B00 Offset: 0x5B29B00 VA: 0x5B29B00
	private void NPKPEAIAKAI() { }

	// RVA: 0x5CA8784 Offset: 0x5CA8784 VA: 0x5CA8784
	private void ENEBHDIGPKG(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CA9CC0 Offset: 0x5CA9CC0 VA: 0x5CA9CC0
	public uint get_CurLeadEmoteID() { }

	// RVA: 0x5BDDF8C Offset: 0x5BDDF8C VA: 0x5BDDF8C
	public uint get_CurLeadEmoteSimTick() { }

	// RVA: 0x5CA95E4 Offset: 0x5CA95E4 VA: 0x5CA95E4
	private void DNJLDPAIALN(uint AJAHHMODHCP) { }

	// RVA: 0x5C56024 Offset: 0x5C56024 VA: 0x5C56024
	private void GPCCGAJJDEH(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CA9DCC Offset: 0x5CA9DCC VA: 0x5CA9DCC
	private void PCDMFJEOJDL(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CAA094 Offset: 0x5CAA094 VA: 0x5CAA094 Slot: 35
	protected override void OnPRIInitialized() { }

	// RVA: 0x5CAA488 Offset: 0x5CAA488 VA: 0x5CAA488 Slot: 365
	protected virtual void EHJICFDDCDN(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CAA9E4 Offset: 0x5CAA9E4 VA: 0x5CAA9E4 Slot: 366
	protected virtual void ILENAGJMFDG(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CAABE0 Offset: 0x5CAABE0 VA: 0x5CAABE0 Slot: 367
	protected virtual void NEOHOPLPPGI(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CAAD4C Offset: 0x5CAAD4C VA: 0x5CAAD4C Slot: 368
	protected virtual void DOONONEGGGO(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CAAE14 Offset: 0x5CAAE14 VA: 0x5CAAE14 Slot: 369
	protected virtual void COAPMCNKKAI(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5C73CEC Offset: 0x5C73CEC VA: 0x5C73CEC
	public uint get_CurVMEBullet() { }

	// RVA: 0x5CAAE8C Offset: 0x5CAAE8C VA: 0x5CAAE8C
	public float get_CurVMEEnergy() { }

	// RVA: 0x5CAAFB4 Offset: 0x5CAAFB4 VA: 0x5CAAFB4
	protected void CDNLGAPMEAN(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CAB02C Offset: 0x5CAB02C VA: 0x5CAB02C
	protected void JOIBPCPOPML(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CAB284 Offset: 0x5CAB284 VA: 0x5CAB284
	protected void LCKIPAMGIJC(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CAB488 Offset: 0x5CAB488 VA: 0x5CAB488
	protected void IIANIDMAHED(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CAB68C Offset: 0x5CAB68C VA: 0x5CAB68C
	protected void OONEBBEEEJO(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CAB890 Offset: 0x5CAB890 VA: 0x5CAB890
	protected void JPIGJNGABCF(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CABA54 Offset: 0x5CABA54 VA: 0x5CABA54
	protected void CBFILMLBAON(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CABB78 Offset: 0x5CABB78 VA: 0x5CABB78 Slot: 370
	protected virtual void JOMEKPMECHO(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CABCB8 Offset: 0x5CABCB8 VA: 0x5CABCB8
	protected void EKCKLKINJNM(sbyte AFLOKFJINHC, sbyte PJNPMDCNNCA) { }

	// RVA: 0x5CABD44 Offset: 0x5CABD44 VA: 0x5CABD44
	protected void DOKJILLDKMG(sbyte AFLOKFJINHC, sbyte PJNPMDCNNCA) { }

	// RVA: 0x5CABDD0 Offset: 0x5CABDD0 VA: 0x5CABDD0
	protected void FDGHEKIDPGA(sbyte AFLOKFJINHC, sbyte PJNPMDCNNCA) { }

	// RVA: 0x5CABE5C Offset: 0x5CABE5C VA: 0x5CABE5C Slot: 371
	protected virtual void NMAOJIFFCHK(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CAC7F0 Offset: 0x5CAC7F0 VA: 0x5CAC7F0 Slot: 372
	protected virtual void LIJGJGCOCCF(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CAC9A4 Offset: 0x5CAC9A4 VA: 0x5CAC9A4 Slot: 373
	protected virtual void KHEBLAOPGOH(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5CAD2AC Offset: 0x5CAD2AC VA: 0x5CAD2AC
	protected void OKIHIELCNNA(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CAD4B4 Offset: 0x5CAD4B4 VA: 0x5CAD4B4
	protected void MFLOJNGLMHJ(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CAD79C Offset: 0x5CAD79C VA: 0x5CAD79C Slot: 374
	protected virtual void CJENJIIHDDP(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5CADADC Offset: 0x5CADADC VA: 0x5CADADC
	protected void HAFMAEFCMFE(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CADBBC Offset: 0x5CADBBC VA: 0x5CADBBC
	private void IGKGEMMIJDK(ulong IGMIAAENHCM, ulong FENNCEJEGAB) { }

	// RVA: 0x5CADD90 Offset: 0x5CADD90 VA: 0x5CADD90
	private void LGDHHPIBIIL(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CAE078 Offset: 0x5CAE078 VA: 0x5CAE078
	private void FBGMHGKFIAO(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CAE1A4 Offset: 0x5CAE1A4 VA: 0x5CAE1A4
	private void HDOIHLMGPEE(uint EPECAJIDFMG, uint BIMNBPDIDFC) { }

	// RVA: 0x5CAE32C Offset: 0x5CAE32C VA: 0x5CAE32C
	private void HGJOKCFKMMN(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5CAE558 Offset: 0x5CAE558 VA: 0x5CAE558
	private void DJBHDKCBJPG(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5C3FA68 Offset: 0x5C3FA68 VA: 0x5C3FA68
	public void StopBeingExecuted() { }

	// RVA: 0x5C3D098 Offset: 0x5C3D098 VA: 0x5C3D098
	public bool IsBeingExecuted() { }

	// RVA: 0x5CAE5D0 Offset: 0x5CAE5D0 VA: 0x5CAE5D0
	public void set_ReconnectCombineFlag(bool JMBIHKHIHFF) { }

	// RVA: 0x5CAE634 Offset: 0x5CAE634 VA: 0x5CAE634
	private void MFMKAFGEEIO(bool GGMMAIPONDI, bool PNHKAMAMCDM) { }

	// RVA: 0x5CAE800 Offset: 0x5CAE800 VA: 0x5CAE800
	private void BLGIDOKDFAE(bool GGMMAIPONDI, bool PNHKAMAMCDM) { }

	// RVA: 0x5CAE8EC Offset: 0x5CAE8EC VA: 0x5CAE8EC
	private void LJHKGIPNHPB(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CAEC54 Offset: 0x5CAEC54 VA: 0x5CAEC54
	private void JMBDLNOLILE(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CAEDD8 Offset: 0x5CAEDD8 VA: 0x5CAEDD8
	public void StopSighting() { }

	// RVA: 0x5CAA2F0 Offset: 0x5CAA2F0 VA: 0x5CAA2F0
	public int GetKillCount() { }

	// RVA: 0x5BF070C Offset: 0x5BF070C VA: 0x5BF070C
	public int GetDeathCount() { }

	// RVA: 0x5CAEEF0 Offset: 0x5CAEEF0 VA: 0x5CAEEF0
	public int GetMaxKillStacks() { }

	// RVA: 0x5CAF008 Offset: 0x5CAF008 VA: 0x5CAF008 Slot: 375
	public virtual byte GetFootballGameTeamID() { }

	// RVA: 0x5CAF05C Offset: 0x5CAF05C VA: 0x5CAF05C Slot: 376
	public virtual int GetFootballGameScore() { }

	// RVA: 0x5CAF0B8 Offset: 0x5CAF0B8 VA: 0x5CAF0B8 Slot: 377
	public virtual int GetFootballGameAssist() { }

	// RVA: 0x5CAF114 Offset: 0x5CAF114 VA: 0x5CAF114
	public void OnKillCountChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CAF66C Offset: 0x5CAF66C VA: 0x5CAF66C
	public void OnPlayerDeadCountChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CAFAFC Offset: 0x5CAFAFC VA: 0x5CAFAFC
	public void OnPlayerAssistCountChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CAFE7C Offset: 0x5CAFE7C VA: 0x5CAFE7C
	public void OnPlayerTotalDamageChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB0260 Offset: 0x5CB0260 VA: 0x5CB0260
	public void OnPlayerCurCSShopReinforceChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB044C Offset: 0x5CB044C VA: 0x5CB044C
	public void OnPlayerCurCoinChanged(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	[IteratorStateMachine]
	// RVA: 0x5CB09E0 Offset: 0x5CB09E0 VA: 0x5CB09E0
	protected IEnumerator CICFNDEGOFB(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x5CB0AB4 Offset: 0x5CB0AB4 VA: 0x5CB0AB4
	public void OnPlayerEarnedCoinChanged(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CB0DBC Offset: 0x5CB0DBC VA: 0x5CB0DBC
	public void OnPlayerFactionIDChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB1500 Offset: 0x5CB1500 VA: 0x5CB1500
	public void OnPlayerSyncMatchStartBuff(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB1658 Offset: 0x5CB1658 VA: 0x5CB1658
	public void OnScanEnemyCntChange(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB18E0 Offset: 0x5CB18E0 VA: 0x5CB18E0
	public void OnDetectiveScanStageChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB16E4 Offset: 0x5CB16E4 VA: 0x5CB16E4
	private void EMIJDFNCGJI(byte OEKLNNLELIL, byte CDNNPFGBNJO) { }

	// RVA: 0x5CB1AEC Offset: 0x5CB1AEC VA: 0x5CB1AEC
	private void IJMOHLGAOKP(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x5CB1EA4 Offset: 0x5CB1EA4 VA: 0x5CB1EA4
	private void MOFNJCNADPI(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB23E8 Offset: 0x5CB23E8 VA: 0x5CB23E8
	public void OnPlayerIdentityChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB2A44 Offset: 0x5CB2A44 VA: 0x5CB2A44
	public void OnPlayerODFactionChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB2DEC Offset: 0x5CB2DEC VA: 0x5CB2DEC
	public uint GetPVEKillCount() { }

	// RVA: 0x5CB2F00 Offset: 0x5CB2F00 VA: 0x5CB2F00
	public void OnPlayerPVEKillCountChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB30BC Offset: 0x5CB30BC VA: 0x5CB30BC
	public uint GetSelfReviveCount() { }

	// RVA: 0x5CB31D4 Offset: 0x5CB31D4 VA: 0x5CB31D4
	protected void GCEMOEGLINI(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB3360 Offset: 0x5CB3360 VA: 0x5CB3360
	protected void LFEMPNAELHG(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CB3480 Offset: 0x5CB3480 VA: 0x5CB3480
	protected void COMMIPLMLPH(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CB35D8 Offset: 0x5CB35D8 VA: 0x5CB35D8
	public void OnPlayerThrowKnifePhaseChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB36B8 Offset: 0x5CB36B8 VA: 0x5CB36B8
	public void OnPlayerMaxHypeChanged(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CB37F4 Offset: 0x5CB37F4 VA: 0x5CB37F4
	public void OnPLayerMaxHypeLevelChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB3930 Offset: 0x5CB3930 VA: 0x5CB3930
	public void OnPlayerCurHypeChanged(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CB3A70 Offset: 0x5CB3A70 VA: 0x5CB3A70
	public void OnSkillMightyEnergyChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CAA400 Offset: 0x5CAA400 VA: 0x5CAA400
	private void BCHLBCLIHGA() { }

	// RVA: 0x5CB3AF4 Offset: 0x5CB3AF4 VA: 0x5CB3AF4
	private void DJCOJDBHKFL(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB3C30 Offset: 0x5CB3C30 VA: 0x5CB3C30
	public void OnEscortTimeChanged(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CB3DBC Offset: 0x5CB3DBC VA: 0x5CB3DBC
	public void OnPlayerHypeLevelChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB47DC Offset: 0x5CB47DC VA: 0x5CB47DC
	public void OnPlayerTrainingGameQueueInfoChange(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB4930 Offset: 0x5CB4930 VA: 0x5CB4930
	public void OnPlayerTrainingZoneTypeIamInChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB4EBC Offset: 0x5CB4EBC VA: 0x5CB4EBC Slot: 378
	protected virtual void MCBBNLMFECP() { }

	// RVA: 0x5CB4F18 Offset: 0x5CB4F18 VA: 0x5CB4F18 Slot: 379
	protected virtual void CBGPCHECKKP(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB55A4 Offset: 0x5CB55A4 VA: 0x5CB55A4 Slot: 380
	protected virtual void MDGPGNCBPCH(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB5684 Offset: 0x5CB5684 VA: 0x5CB5684
	private void IABIBDHNBLD(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB5818 Offset: 0x5CB5818 VA: 0x5CB5818
	public int get_AssistCount() { }

	// RVA: 0x5CB5928 Offset: 0x5CB5928 VA: 0x5CB5928
	public uint get_TotalCaseDamage() { }

	// RVA: 0x5CB5A34 Offset: 0x5CB5A34 VA: 0x5CB5A34
	public uint get_EscortTime() { }

	// RVA: 0x5CB5B4C Offset: 0x5CB5B4C VA: 0x5CB5B4C
	private void HLIHENFNJMB(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5B1E964 Offset: 0x5B1E964 VA: 0x5B1E964
	public EMKNPFMCLNB Get3PFiringStateFromPRI() { }

	// RVA: 0x5CB5DE4 Offset: 0x5CB5DE4 VA: 0x5CB5DE4
	public bool get_IsFiringFromPRI() { }

	// RVA: 0x5B0F4BC Offset: 0x5B0F4BC VA: 0x5B0F4BC
	public bool get_IsSighting() { }

	// RVA: 0x5CB5F04 Offset: 0x5CB5F04 VA: 0x5CB5F04
	public void set_IsSighting(bool JMBIHKHIHFF) { }

	// RVA: 0x5CB6058 Offset: 0x5CB6058 VA: 0x5CB6058
	private void ILKILPFJLJI(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB6230 Offset: 0x5CB6230 VA: 0x5CB6230
	private void KMGKBNNLNOI(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB6400 Offset: 0x5CB6400 VA: 0x5CB6400
	private void MACJLPLDDJB(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB656C Offset: 0x5CB656C VA: 0x5CB656C
	private void PFAIODJNOHE(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB6818 Offset: 0x5CB6818 VA: 0x5CB6818
	private void AGKGEGPDPEL(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB6984 Offset: 0x5CB6984 VA: 0x5CB6984
	private void FIHDCBFHLAH(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB6B98 Offset: 0x5CB6B98 VA: 0x5CB6B98
	private void ABCCOELOFKD(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CB6C10 Offset: 0x5CB6C10 VA: 0x5CB6C10
	private void KNKKOMBGKOO(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CB6D38 Offset: 0x5CB6D38 VA: 0x5CB6D38
	private void NKPKCLJLCDN(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5CB71A8 Offset: 0x5CB71A8 VA: 0x5CB71A8
	private void KJJBAEEAJEK(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5CB76B8 Offset: 0x5CB76B8 VA: 0x5CB76B8
	public bool ShowHandWeaponHitEffect() { }

	// RVA: 0x5CB7898 Offset: 0x5CB7898 VA: 0x5CB7898
	public void PlayHurt(ResourceID BGNMMDBAAAO, int BDKDICJPFBC = -10000) { }

	// RVA: 0x5B29CC8 Offset: 0x5B29CC8 VA: 0x5B29CC8
	private void NCDJIDCFCNP() { }

	// RVA: 0x5CB7EE4 Offset: 0x5CB7EE4 VA: 0x5CB7EE4
	private void PPGCIOGKDON(uint KBIIDBAKGBJ) { }

	// RVA: 0x5CB7F78 Offset: 0x5CB7F78 VA: 0x5CB7F78
	private void GCOIHDBGJPN(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CB83B0 Offset: 0x5CB83B0 VA: 0x5CB83B0
	private void PNDMLPOCCMN(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CB8210 Offset: 0x5CB8210 VA: 0x5CB8210
	private void FGPAMGDGADL(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CB84C8 Offset: 0x5CB84C8 VA: 0x5CB84C8
	public void PlayHeal() { }

	// RVA: 0x5CB86DC Offset: 0x5CB86DC VA: 0x5CB86DC
	private void NGLMLDPBBMM(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CB893C Offset: 0x5CB893C VA: 0x5CB893C
	public void OnPlayerInRoomChanged(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CB89B4 Offset: 0x5CB89B4 VA: 0x5CB89B4
	public void OnPlayerTrainingTokenChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB8CE8 Offset: 0x5CB8CE8 VA: 0x5CB8CE8
	public void OnPlayerMiniGameEffectChanged(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CB8D84 Offset: 0x5CB8D84 VA: 0x5CB8D84
	public void OnPlayerAmuseLevelChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB8E08 Offset: 0x5CB8E08 VA: 0x5CB8E08
	public void OnHEXBRHeadScaleChanged(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CB8E94 Offset: 0x5CB8E94 VA: 0x5CB8E94
	public List<uint> MysteryBoxQualityList() { }

	// RVA: 0x5CB8F74 Offset: 0x5CB8F74 VA: 0x5CB8F74
	public void OnPlayerMysteryBoxQualityChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB9244 Offset: 0x5CB9244 VA: 0x5CB9244
	public void OnPlayerPickedBountyContract(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CB93CC Offset: 0x5CB93CC VA: 0x5CB93CC
	public void OnPlayerPickedMissionBountyContract(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5CB9804 Offset: 0x5CB9804 VA: 0x5CB9804
	public void OnPlayerAndrewSkillEffectCountChange(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CB99F0 Offset: 0x5CB99F0 VA: 0x5CB99F0
	private void KILFPIJIIPA(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CB9C28 Offset: 0x5CB9C28 VA: 0x5CB9C28 Slot: 381
	protected virtual void IPABMIEOHLC(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x5CB9CA0 Offset: 0x5CB9CA0 VA: 0x5CB9CA0
	public float get_PlayerArmorReduceDamageIncrement() { }

	// RVA: 0x5CB9DB4 Offset: 0x5CB9DB4 VA: 0x5CB9DB4
	public int get_LastCheckPointID() { }

	// RVA: 0x5CB9EC8 Offset: 0x5CB9EC8 VA: 0x5CB9EC8
	public int get_NextCheckPointID() { }

	// RVA: 0x5CB9FDC Offset: 0x5CB9FDC VA: 0x5CB9FDC
	private void KJFABEKCELG(bool EPECAJIDFMG, bool BIMNBPDIDFC) { }

	// RVA: 0x5CBA15C Offset: 0x5CBA15C VA: 0x5CBA15C
	private void LBPJHPMINNG(bool EPECAJIDFMG, bool BIMNBPDIDFC) { }

	// RVA: 0x5CBA2E8 Offset: 0x5CBA2E8 VA: 0x5CBA2E8
	private void KJKBGHLPHLO(bool EPECAJIDFMG, bool BIMNBPDIDFC) { }

	// RVA: 0x5CBA360 Offset: 0x5CBA360 VA: 0x5CBA360
	public bool get_HasVaultKey() { }

	// RVA: 0x5CBA46C Offset: 0x5CBA46C VA: 0x5CBA46C
	public bool get_HasWLGP25WishCoin() { }

	// RVA: 0x5CBA580 Offset: 0x5CBA580 VA: 0x5CBA580
	private void IDCHJKHHCDP(bool EPECAJIDFMG, bool BIMNBPDIDFC) { }

	// RVA: 0x5CBA744 Offset: 0x5CBA744 VA: 0x5CBA744
	private void MGMBNHIFADH(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject BMAFOCPIJEJ) { }

	// RVA: 0x5CBA930 Offset: 0x5CBA930 VA: 0x5CBA930
	internal void MIJGOEEBMMD(PlayerLagHint JCHLMIJEDCP) { }

	// RVA: 0x5C22B94 Offset: 0x5C22B94 VA: 0x5C22B94
	private void ALGKDLCJENH(uint ONBOHKJBJMI, uint OFHPBINJCKI) { }

	// RVA: 0x5CBA9C0 Offset: 0x5CBA9C0 VA: 0x5CBA9C0
	private void KPGLKKLDODF(ulong EPECAJIDFMG, ulong BIMNBPDIDFC) { }

	// RVA: 0x5CBAB94 Offset: 0x5CBAB94 VA: 0x5CBAB94
	private void IJHOEPHJFPO(float EPECAJIDFMG, float BIMNBPDIDFC) { }

	// RVA: 0x5CBAD08 Offset: 0x5CBAD08 VA: 0x5CBAD08
	private void CNIELALMJMA(float EPECAJIDFMG, float BIMNBPDIDFC) { }

	// RVA: 0x5CBADA0 Offset: 0x5CBADA0 VA: 0x5CBADA0
	private void GGBOPEKAGGM(float EPECAJIDFMG, float BIMNBPDIDFC) { }

	// RVA: 0x5CBAEB4 Offset: 0x5CBAEB4 VA: 0x5CBAEB4
	private void NMKNBGJOKJM(byte EPECAJIDFMG, byte BIMNBPDIDFC) { }

	// RVA: 0x5CBAF98 Offset: 0x5CBAF98 VA: 0x5CBAF98
	public bool get_IsEnergyStoneBoxOwner() { }

	[CompilerGenerated]
	// RVA: 0x5CBB004 Offset: 0x5CBB004 VA: 0x5CBB004
	public byte get_EnergyStoneTeamIndex() { }

	[CompilerGenerated]
	// RVA: 0x5CBB010 Offset: 0x5CBB010 VA: 0x5CBB010
	public void set_EnergyStoneTeamIndex(byte JMBIHKHIHFF) { }

	// RVA: 0x5CBB01C Offset: 0x5CBB01C VA: 0x5CBB01C
	private void BEJMKKENKLA(byte EPECAJIDFMG, byte BIMNBPDIDFC) { }

	// RVA: 0x5CBB1A8 Offset: 0x5CBB1A8 VA: 0x5CBB1A8
	private void FEMJINKKHID(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CBB270 Offset: 0x5CBB270 VA: 0x5CBB270
	private void EJBCONLAPAI(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5CBB3C0 Offset: 0x5CBB3C0 VA: 0x5CBB3C0
	private void MALHMNOFICE(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CBB480 Offset: 0x5CBB480 VA: 0x5CBB480
	public byte get_AutoRevivalState() { }

	// RVA: 0x5CBB594 Offset: 0x5CBB594 VA: 0x5CBB594
	public void OnPlayerCurCapacityChange(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CBB6B4 Offset: 0x5CBB6B4 VA: 0x5CBB6B4
	public void OnPlayerExtraCapacityChange(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CBB76C Offset: 0x5CBB76C VA: 0x5CBB76C
	public void OnPlayerMaxCapacityChange(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CBB894 Offset: 0x5CBB894 VA: 0x5CBB894
	private void KPKCCCJCLLK(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CBBA80 Offset: 0x5CBBA80 VA: 0x5CBBA80
	private void NPJHANCEPLI() { }

	// RVA: 0x5CBBBC0 Offset: 0x5CBBBC0 VA: 0x5CBBBC0
	private void CMCNCJLACPO(uint PJNPMDCNNCA) { }

	// RVA: 0x5CBBD24 Offset: 0x5CBBD24 VA: 0x5CBBD24
	private void ENPBOHOHEEL(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBBFD0 Offset: 0x5CBBFD0 VA: 0x5CBBFD0
	private void NKNCKAKBABM(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBC178 Offset: 0x5CBC178 VA: 0x5CBC178
	private void FJMNAHELIOD(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CBC320 Offset: 0x5CBC320 VA: 0x5CBC320
	private void JHDDCAFDJOI(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBC4C8 Offset: 0x5CBC4C8 VA: 0x5CBC4C8
	private void JDPMLOKOKBC(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBC670 Offset: 0x5CBC670 VA: 0x5CBC670
	private void DPOOCPPGGFO(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBC818 Offset: 0x5CBC818 VA: 0x5CBC818
	private void KIJFBLPPCLJ(float AFLOKFJINHC, float PJNPMDCNNCA) { }

	// RVA: 0x5CBC9C0 Offset: 0x5CBC9C0 VA: 0x5CBC9C0
	private void BIJCGMMGAEN(float AFLOKFJINHC, float PJNPMDCNNCA) { }

	// RVA: 0x5CBCCCC Offset: 0x5CBCCCC VA: 0x5CBCCCC
	private void BINMBDEHILP(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CBCE74 Offset: 0x5CBCE74 VA: 0x5CBCE74
	public int get_CurMetroArrestCount() { }

	// RVA: 0x5CBCF88 Offset: 0x5CBCF88 VA: 0x5CBCF88
	public void OnPlayerMetroArrestChanged(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x5CBD0B4 Offset: 0x5CBD0B4 VA: 0x5CBD0B4
	public void OnSpecialCSBattleLevel_LevelChange(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBD220 Offset: 0x5CBD220 VA: 0x5CBD220
	public void OnSpecialCSBattleLevel_ExpChange(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CBD38C Offset: 0x5CBD38C VA: 0x5CBD38C
	public byte get_BattleLevelPlayerLevel() { }

	// RVA: 0x5CBD498 Offset: 0x5CBD498 VA: 0x5CBD498
	public ushort get_BattleLevelPlayerExp() { }

	// RVA: 0x5CBD5A4 Offset: 0x5CBD5A4 VA: 0x5CBD5A4
	public void OnBattleStyleLevelChange(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBD78C Offset: 0x5CBD78C VA: 0x5CBD78C
	public void OnBattleStyleExpChange(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5BA66BC Offset: 0x5BA66BC VA: 0x5BA66BC
	public byte get_PlayerFFWSFlag() { }

	// RVA: 0x5CBD95C Offset: 0x5CBD95C VA: 0x5CBD95C
	private void DPCBOHKMECO(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBDB10 Offset: 0x5CBDB10 VA: 0x5CBDB10
	public byte get_PlayerFFWSCSOppoTeamFlag() { }

	// RVA: 0x5CBDC1C Offset: 0x5CBDC1C VA: 0x5CBDC1C
	private void CADMMPABBII(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBDDD4 Offset: 0x5CBDDD4 VA: 0x5CBDDD4
	public bool get_HaveBoughtInPersonalShop() { }

	// RVA: 0x5C5F118 Offset: 0x5C5F118 VA: 0x5C5F118
	public bool get_IsGameGlobalMissionKing() { }

	// RVA: 0x5CBDEE8 Offset: 0x5CBDEE8 VA: 0x5CBDEE8
	public void OnGameGlobalMissionKingChanged(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CBE270 Offset: 0x5CBE270 VA: 0x5CBE270
	public void OnPlayerIsRescuredStateChanged(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBE708 Offset: 0x5CBE708 VA: 0x5CBE708
	private void MBMAGIAMNML(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBE88C Offset: 0x5CBE88C VA: 0x5CBE88C
	public byte get_PersonaState() { }

	// RVA: 0x5CBE9A0 Offset: 0x5CBE9A0 VA: 0x5CBE9A0
	public byte get_BattleStylePlayerLevel() { }

	// RVA: 0x5CBEAAC Offset: 0x5CBEAAC VA: 0x5CBEAAC
	public ushort get_BattleStylePlayerExp() { }

	// RVA: 0x5CBEBB8 Offset: 0x5CBEBB8 VA: 0x5CBEBB8
	public byte get_AngelNDemonIdentity() { }

	// RVA: 0x5CBECC4 Offset: 0x5CBECC4 VA: 0x5CBECC4
	private void FJJGBMOCNAP(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5C5ADAC Offset: 0x5C5ADAC VA: 0x5C5ADAC
	public byte get_ControllerMode() { }

	// RVA: 0x5CBED5C Offset: 0x5CBED5C VA: 0x5CBED5C
	private void DACFBKIHIFH(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBEE50 Offset: 0x5CBEE50 VA: 0x5CBEE50
	private void FPMDHFOHBEE(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CBF118 Offset: 0x5CBF118 VA: 0x5CBF118
	private void CEJLBKAFBPO(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x5CBF76C Offset: 0x5CBF76C VA: 0x5CBF76C
	private void HOHPDLDAOMH(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5BB9094 Offset: 0x5BB9094 VA: 0x5BB9094
	public uint get_BooyahBountyCoin() { }

	// RVA: 0x5CBF874 Offset: 0x5CBF874 VA: 0x5CBF874
	private void EPKLENLBJLP(ulong EPECAJIDFMG, ulong BIMNBPDIDFC) { }

	// RVA: 0x5CBFAEC Offset: 0x5CBFAEC VA: 0x5CBFAEC
	public byte get_Naru2CampBuffState() { }

	// RVA: 0x5CBFBF8 Offset: 0x5CBFBF8 VA: 0x5CBFBF8
	private void PFLEMIMKNIP(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CBFE90 Offset: 0x5CBFE90 VA: 0x5CBFE90
	public uint get_IIVGPCursedEnergyNum() { }

	// RVA: 0x5BEAA78 Offset: 0x5BEAA78 VA: 0x5BEAA78
	public bool IsOnIIVFloatingLand() { }

	// RVA: 0x5CBFFA4 Offset: 0x5CBFFA4 VA: 0x5CBFFA4
	public int get_IIVJoinFloatingLandTimeMs() { }

	// RVA: 0x5CC00B0 Offset: 0x5CC00B0 VA: 0x5CC00B0
	public uint get_IIVGPCurSkill() { }

	// RVA: 0x5CC01C4 Offset: 0x5CC01C4 VA: 0x5CC01C4
	public uint get_IIVCursedEnergyCost() { }

	// RVA: 0x5BAE914 Offset: 0x5BAE914 VA: 0x5BAE914
	public bool get_IIVFastFallingRevive() { }

	// RVA: 0x5CC02D8 Offset: 0x5CC02D8 VA: 0x5CC02D8
	public uint get_IIVTemplePlayerCount() { }

	// RVA: 0x5CC03E4 Offset: 0x5CC03E4 VA: 0x5CC03E4
	public uint get_IIVTempleDamage() { }

	// RVA: 0x5CC04F0 Offset: 0x5CC04F0 VA: 0x5CC04F0
	private void PANEDCLCEGC(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC062C Offset: 0x5CC062C VA: 0x5CC062C
	private void OPHLMDOFLND(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC07D0 Offset: 0x5CC07D0 VA: 0x5CC07D0
	private void JJABPONMKGL(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC0904 Offset: 0x5CC0904 VA: 0x5CC0904
	private void LNAOCECDPOO(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC0A38 Offset: 0x5CC0A38 VA: 0x5CC0A38
	private void MMJFHGDBKGB(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC0B6C Offset: 0x5CC0B6C VA: 0x5CC0B6C
	private void JMFKDECJJEI(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CC0CB0 Offset: 0x5CC0CB0 VA: 0x5CC0CB0
	private void NMCICINAJOL(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x5CC0EA8 Offset: 0x5CC0EA8 VA: 0x5CC0EA8
	private void AMHLDMKNLIL(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x5CC105C Offset: 0x5CC105C VA: 0x5CC105C
	public void OnEnterIIVEgg(byte JDOPEEHDGCO) { }

	// RVA: 0x5CC12F4 Offset: 0x5CC12F4 VA: 0x5CC12F4
	private void CLFHJKPMMDJ(byte PJNPMDCNNCA) { }

	// RVA: 0x5CC1730 Offset: 0x5CC1730 VA: 0x5CC1730
	private void DPLEGKAJJKH(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CC18E0 Offset: 0x5CC18E0 VA: 0x5CC18E0
	private void GNNCPKLLLJC(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CC1A90 Offset: 0x5CC1A90 VA: 0x5CC1A90
	private void DKBJBBEKIMM() { }

	// RVA: 0x5CC1C04 Offset: 0x5CC1C04 VA: 0x5CC1C04
	private void LMMHDFODKOM() { }

	// RVA: 0x5CC1D78 Offset: 0x5CC1D78 VA: 0x5CC1D78
	public uint get_POIMissionId() { }

	// RVA: 0x5CC1E84 Offset: 0x5CC1E84 VA: 0x5CC1E84
	private void LHMPMJOJCII(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC1EFC Offset: 0x5CC1EFC VA: 0x5CC1EFC
	public uint get_OccupyingPointID() { }

	// RVA: 0x5CC2010 Offset: 0x5CC2010 VA: 0x5CC2010
	private void KAEMGMJLPPJ(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC2088 Offset: 0x5CC2088 VA: 0x5CC2088
	public uint get_CSRefreshShopRefreshCount() { }

	// RVA: 0x5CC2194 Offset: 0x5CC2194 VA: 0x5CC2194
	private void BLNJOBCMHGG(uint EPECAJIDFMG, uint BIMNBPDIDFC) { }

	// RVA: 0x5CC242C Offset: 0x5CC242C VA: 0x5CC242C
	public ulong GetIceWallModuelStartTime() { }

	// RVA: 0x5CC2540 Offset: 0x5CC2540 VA: 0x5CC2540
	private void IOOGOMAGBFJ(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5CC2678 Offset: 0x5CC2678 VA: 0x5CC2678
	private void IPBKBPNAJKN(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CC28EC Offset: 0x5CC28EC VA: 0x5CC28EC
	private void HFPFEHHDHFK(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CC2A20 Offset: 0x5CC2A20 VA: 0x5CC2A20
	private void CLDNCLAJODM(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	[IteratorStateMachine]
	// RVA: 0x5CC2BB4 Offset: 0x5CC2BB4 VA: 0x5CC2BB4
	private IEnumerator CHGLFBPDGGN() { }

	// RVA: 0x5CC2C68 Offset: 0x5CC2C68 VA: 0x5CC2C68
	private void BKLKJDCMABO(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5CC2E10 Offset: 0x5CC2E10 VA: 0x5CC2E10
	private void EBBEBDLBOBN(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CC2F34 Offset: 0x5CC2F34 VA: 0x5CC2F34
	public bool get_IsSeafoodGainGateBuff() { }

	// RVA: 0x5CC3040 Offset: 0x5CC3040 VA: 0x5CC3040
	private void LCHFMGPLOOO(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5CC376C Offset: 0x5CC376C VA: 0x5CC376C
	private void PIAELDLBMLP(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CC388C Offset: 0x5CC388C VA: 0x5CC388C
	public ulong get_GetReviveZoneIndex() { }

	// RVA: 0x5BBDCD8 Offset: 0x5BBDCD8 VA: 0x5BBDCD8
	public bool get_HasGetBountyBoxShopItem() { }

	// RVA: 0x5B596C8 Offset: 0x5B596C8 VA: 0x5B596C8
	public bool get_NBEatedNoodle() { }

	// RVA: 0x5B597D4 Offset: 0x5B597D4 VA: 0x5B597D4
	public bool get_SeaFoodEatedCookie() { }

	// RVA: 0x5CC39A0 Offset: 0x5CC39A0 VA: 0x5CC39A0
	public int get_CSTeamSpawnPointIndex() { }

	// RVA: 0x5CC3AAC Offset: 0x5CC3AAC VA: 0x5CC3AAC
	public void OnSnowmanModeSnowBallSpeedUpChange(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x5C56EC0 Offset: 0x5C56EC0 VA: 0x5C56EC0
	public bool IsSnowmanModeSnowBallSpeedUp() { }

	// RVA: 0x5CC3D7C Offset: 0x5CC3D7C VA: 0x5CC3D7C
	public void OnWeRunRetreatTimeChanged(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5CC40F4 Offset: 0x5CC40F4 VA: 0x5CC40F4
	public void UpdateRetreatViewWhileObChanged() { }

	// RVA: 0x5CC42BC Offset: 0x5CC42BC VA: 0x5CC42BC
	public void OnCurSafeBoxMaxCapacityChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC43FC Offset: 0x5CC43FC VA: 0x5CC43FC
	public void OnSafeBoxCapacityChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC453C Offset: 0x5CC453C VA: 0x5CC453C
	public void OnBringIntoInvPriceChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC45B4 Offset: 0x5CC45B4 VA: 0x5CC45B4
	public void OnPlayerNextTimeCanUseActiveSkill(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC462C Offset: 0x5CC462C VA: 0x5CC462C
	public void OnPlayerHippoCrisisMissionTokenChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC4708 Offset: 0x5CC4708 VA: 0x5CC4708
	public uint GetPlayerHippoCrisisMissionToken() { }

	// RVA: 0x5CC481C Offset: 0x5CC481C VA: 0x5CC481C
	public uint PlayerNextTimeCanUseActiveSkill() { }

	// RVA: 0x5CC4928 Offset: 0x5CC4928 VA: 0x5CC4928
	public void OnSlideGroup(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC4BB4 Offset: 0x5CC4BB4 VA: 0x5CC4BB4
	public uint get_HippoCrisisBringIntoInvPrice() { }

	// RVA: 0x5CC4CC8 Offset: 0x5CC4CC8 VA: 0x5CC4CC8
	public bool get_CanNotBeBuyRevive() { }

	[CompilerGenerated]
	// RVA: 0x5CC4D24 Offset: 0x5CC4D24 VA: 0x5CC4D24
	public bool get_IsOnEighthLand() { }

	[CompilerGenerated]
	// RVA: 0x5CC4D30 Offset: 0x5CC4D30 VA: 0x5CC4D30
	public void set_IsOnEighthLand(bool JMBIHKHIHFF) { }

	// RVA: 0x5CC4D3C Offset: 0x5CC4D3C VA: 0x5CC4D3C
	public bool get_IsInEighthStation() { }

	// RVA: 0x5CC4E5C Offset: 0x5CC4E5C VA: 0x5CC4E5C
	public bool get_IsInLikeIIV1v1BattleScene() { }

	// RVA: 0x5B3D6A0 Offset: 0x5B3D6A0 VA: 0x5B3D6A0
	public bool get_IsInIIV1v1Battle() { }

	// RVA: 0x5CC4F3C Offset: 0x5CC4F3C VA: 0x5CC4F3C
	public void set_IsInIIV1v1Battle(bool JMBIHKHIHFF) { }

	// RVA: 0x5CC5044 Offset: 0x5CC5044 VA: 0x5CC5044
	public int get_InIIV1v1BattleSceneUID() { }

	// RVA: 0x5CC509C Offset: 0x5CC509C VA: 0x5CC509C
	public void set_InIIV1v1BattleSceneUID(int JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5CC50FC Offset: 0x5CC50FC VA: 0x5CC50FC
	public Vector3 get_IIV1v1BattleScenePosition() { }

	[CompilerGenerated]
	// RVA: 0x5CC510C Offset: 0x5CC510C VA: 0x5CC510C
	public void set_IIV1v1BattleScenePosition(Vector3 JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5CC511C Offset: 0x5CC511C VA: 0x5CC511C
	public Vector3 get_IIV1v1HolePosition() { }

	[CompilerGenerated]
	// RVA: 0x5CC512C Offset: 0x5CC512C VA: 0x5CC512C
	public void set_IIV1v1HolePosition(Vector3 JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5CC513C Offset: 0x5CC513C VA: 0x5CC513C
	public Vector3 get_IIV1v1HoleForward() { }

	[CompilerGenerated]
	// RVA: 0x5CC514C Offset: 0x5CC514C VA: 0x5CC514C
	public void set_IIV1v1HoleForward(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x5C4BC14 Offset: 0x5C4BC14 VA: 0x5C4BC14
	public bool get_IsForceMoving() { }

	// RVA: 0x5CC515C Offset: 0x5CC515C VA: 0x5CC515C
	public void OnEighthTeamInfoIconChange(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC52E4 Offset: 0x5CC52E4 VA: 0x5CC52E4
	public void OnIIV1v1BattleSceneChangeProcessOutline() { }

	// RVA: 0x5CC5834 Offset: 0x5CC5834 VA: 0x5CC5834
	public void TryTurnOnIIV1v1Outline() { }

	// RVA: 0x5CC5988 Offset: 0x5CC5988 VA: 0x5CC5988
	public void TryTurnOffIIV1v1Outline() { }

	// RVA: 0x5CC59F8 Offset: 0x5CC59F8 VA: 0x5CC59F8
	private Material LBNNOABCCMM() { }

	// RVA: 0x5CC5BA4 Offset: 0x5CC5BA4 VA: 0x5CC5BA4
	private void GJBHOGIGPGC(Material OJFIGLEONID, Color JDPIDLHGDGB) { }

	// RVA: 0x5CC5CFC Offset: 0x5CC5CFC VA: 0x5CC5CFC
	public void OnAllInvPriceChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC5D74 Offset: 0x5CC5D74 VA: 0x5CC5D74
	public uint get_HippoCrisisAllInvPrice() { }

	// RVA: 0x5CC5E88 Offset: 0x5CC5E88 VA: 0x5CC5E88
	public void OnHippoCrisisInComeScoreChanged(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC5FF8 Offset: 0x5CC5FF8 VA: 0x5CC5FF8
	public uint get_HippoCrisisInComeScore() { }

	// RVA: 0x5CC610C Offset: 0x5CC610C VA: 0x5CC610C
	public int get_HippoCrisisMaxReviveCount() { }

	// RVA: 0x5CC6224 Offset: 0x5CC6224 VA: 0x5CC6224
	private void NEDNNOBJOEM(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC636C Offset: 0x5CC636C VA: 0x5CC636C
	public uint get_CurrentUsingTechBuildPoint() { }

	// RVA: 0x5CC6480 Offset: 0x5CC6480 VA: 0x5CC6480
	private void EGNMAKEICAA(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC65C4 Offset: 0x5CC65C4 VA: 0x5CC65C4
	private void BMLHGOEDLNE(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC67BC Offset: 0x5CC67BC VA: 0x5CC67BC
	public void SetFireStatePRIData(byte JMBIHKHIHFF) { }

	// RVA: 0x5CC68D0 Offset: 0x5CC68D0 VA: 0x5CC68D0
	public void SetSightingPRIData(uint JMBIHKHIHFF) { }

	// RVA: 0x5CC69E4 Offset: 0x5CC69E4 VA: 0x5CC69E4
	private void CMJMHKOINMH(float AFLOKFJINHC, float PJNPMDCNNCA) { }

	// RVA: 0x5CC6A60 Offset: 0x5CC6A60 VA: 0x5CC6A60
	private void LJLMHMDMLHB(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5CC6ADC Offset: 0x5CC6ADC VA: 0x5CC6ADC
	public float get_NextUseTeamGatherPointTime() { }

	// RVA: 0x5CC6BF0 Offset: 0x5CC6BF0 VA: 0x5CC6BF0
	private void JBBCDFOPECK(float AFLOKFJINHC, float PJNPMDCNNCA) { }

	// RVA: 0x5CC6C68 Offset: 0x5CC6C68 VA: 0x5CC6C68
	private void JLHOGEDPOJI(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x5CC6E0C Offset: 0x5CC6E0C VA: 0x5CC6E0C
	private void DHDCIIOAFBG(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CC72B0 Offset: 0x5CC72B0 VA: 0x5CC72B0
	public bool IsPlayerUnderWater() { }

	// RVA: 0x5CC73C4 Offset: 0x5CC73C4 VA: 0x5CC73C4
	private void GNJAPAOFFJM(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CC74A4 Offset: 0x5CC74A4 VA: 0x5CC74A4
	private void IJPEBIGBKFM(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CC7620 Offset: 0x5CC7620 VA: 0x5CC7620
	private void FMHHMPKGHCF(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x5CC779C Offset: 0x5CC779C VA: 0x5CC779C
	public bool get_CanPlayerChangeLoadout() { }

	// RVA: 0x5CC78B0 Offset: 0x5CC78B0 VA: 0x5CC78B0
	public bool get_IsPlayerIsChangingSkill() { }

	// RVA: 0x5CC79C4 Offset: 0x5CC79C4 VA: 0x5CC79C4
	public bool get_IsPlayerIsChangingLoadout() { }

	// RVA: 0x5BBD86C Offset: 0x5BBD86C VA: 0x5BBD86C
	public bool IsInUseTeamGatherPointCD() { }

	// RVA: 0x5CC7AD8 Offset: 0x5CC7AD8 VA: 0x5CC7AD8
	public uint get_LandingFightProtectionInfo() { }

	// RVA: 0x5CC7BF0 Offset: 0x5CC7BF0 VA: 0x5CC7BF0
	public bool get_LandingFightHasFirstLanded() { }

	// RVA: 0x5CC7CFC Offset: 0x5CC7CFC VA: 0x5CC7CFC
	private void MFCKEPPPLKA(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5C751BC Offset: 0x5C751BC VA: 0x5C751BC
	public void RefreshLandingFightProtectionInfoDispatch() { }

	// RVA: 0x5CC8300 Offset: 0x5CC8300 VA: 0x5CC8300
	public Player.GJADLKKNMAA HandleLandingFightProtectionInfoChange(HMGPJFPFGNN FOJGBPIKPAM, uint PJNPMDCNNCA) { }

	// RVA: 0x5B3C610 Offset: 0x5B3C610 VA: 0x5B3C610
	protected void PALDAJLBFAK() { }

	// RVA: 0x5B2ADFC Offset: 0x5B2ADFC VA: 0x5B2ADFC
	protected void GOBLALNAAEC() { }

	// RVA: 0x5C6361C Offset: 0x5C6361C VA: 0x5C6361C
	public float get_LockMoveSpeedDecay() { }

	// RVA: 0x5CC8428 Offset: 0x5CC8428 VA: 0x5CC8428 Slot: 125
	public bool IsLockFire() { }

	// RVA: 0x5CC84E8 Offset: 0x5CC84E8 VA: 0x5CC84E8 Slot: 126
	public bool IsShowLockFireUI() { }

	// RVA: 0x5CC85A8 Offset: 0x5CC85A8 VA: 0x5CC85A8 Slot: 127
	public float GetLockFireFinishProgress() { }

	// RVA: 0x5CC8610 Offset: 0x5CC8610 VA: 0x5CC8610
	public bool ShouldShowLockFireUI() { }

	// RVA: 0x5CC86D0 Offset: 0x5CC86D0 VA: 0x5CC86D0
	public bool CanFireByCurrentState() { }

	// RVA: 0x5AF7284 Offset: 0x5AF7284 VA: 0x5AF7284
	public void SetLockSlot(PBJFPNMNEIK BMAAIPMCDNF, uint MABNMDCDBOG, bool JKPNKCCDFAC) { }

	// RVA: 0x5CC8B08 Offset: 0x5CC8B08 VA: 0x5CC8B08
	public bool IsGrenadeBtnLocked(PBJFPNMNEIK BMAAIPMCDNF) { }

	[CompilerGenerated]
	// RVA: 0x5CC8C34 Offset: 0x5CC8C34 VA: 0x5CC8C34
	public bool get_IsInSAPFlyJumping() { }

	[CompilerGenerated]
	// RVA: 0x5CC8C40 Offset: 0x5CC8C40 VA: 0x5CC8C40
	public void set_IsInSAPFlyJumping(bool JMBIHKHIHFF) { }

	// RVA: 0x5CC8C4C Offset: 0x5CC8C4C VA: 0x5CC8C4C
	public void StartSAPJumpBeforeGlid() { }

	// RVA: 0x5C957E8 Offset: 0x5C957E8 VA: 0x5C957E8
	public void StartSAPGlid() { }

	// RVA: 0x5CC8EFC Offset: 0x5CC8EFC VA: 0x5CC8EFC Slot: 382
	public virtual bool get_IsServerAuthorizedPhysXStateSwitchPending() { }

	// RVA: 0x5CC8F50 Offset: 0x5CC8F50 VA: 0x5CC8F50 Slot: 383
	public virtual bool IsApplyingServerAuthorizedPhysXStateSwitch() { }

	// RVA: 0x5CC8FB0 Offset: 0x5CC8FB0 VA: 0x5CC8FB0
	public void SwitchPhysXStateByServerAuthorizedCascade(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5CC910C Offset: 0x5CC910C VA: 0x5CC910C Slot: 384
	protected virtual void ODDFILGOKAG(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5CC917C Offset: 0x5CC917C VA: 0x5CC917C Slot: 385
	protected virtual void ELJGELMKLBA(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5CC91EC Offset: 0x5CC91EC VA: 0x5CC91EC Slot: 386
	public virtual bool ShouldUseServerAuthorizedPhysXStateSwitch(Player.FMMPPDGAMIJ KJHADHAICOH, Player.FMMPPDGAMIJ LHIINGCGCMI, DNLGMAHPACG MKAGLAHMEAL) { }

	// RVA: 0x5CC926C Offset: 0x5CC926C VA: 0x5CC926C Slot: 387
	public virtual void RequestOrSwitchPhysXState(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA, DNLGMAHPACG MKAGLAHMEAL) { }

	// RVA: 0x5CC9304 Offset: 0x5CC9304 VA: 0x5CC9304 Slot: 388
	public virtual bool ShouldIgnoreSyncedPhysXState(Player.FMMPPDGAMIJ LADAKFINDGC, JKLBHBEFFAI BCDDPLNEMAF, uint FIGKJOMKBJL) { }

	// RVA: 0x5CC937C Offset: 0x5CC937C VA: 0x5CC937C Slot: 389
	protected virtual void PLEPGAOOFIG() { }

	// RVA: 0x5CC93D8 Offset: 0x5CC93D8 VA: 0x5CC93D8
	public float get_SFRoleplayCanChangeRoleTime() { }

	// RVA: 0x5CC9430 Offset: 0x5CC9430 VA: 0x5CC9430
	public void set_SFRoleplayCanChangeRoleTime(float JMBIHKHIHFF) { }

	// RVA: 0x5CC949C Offset: 0x5CC949C VA: 0x5CC949C
	public uint get_SFRoleplayCurrentRoleID() { }

	// RVA: 0x5CC94F4 Offset: 0x5CC94F4 VA: 0x5CC94F4
	public void set_SFRoleplayCurrentRoleID(uint JMBIHKHIHFF) { }

	// RVA: 0x5CC9854 Offset: 0x5CC9854 VA: 0x5CC9854
	public bool get_IsTracking() { }

	// RVA: 0x5CC98B0 Offset: 0x5CC98B0 VA: 0x5CC98B0
	public void set_IsTracking(bool JMBIHKHIHFF) { }

	// RVA: 0x5B2D9B0 Offset: 0x5B2D9B0 VA: 0x5B2D9B0
	private void NBLLBLKFIBL() { }

	// RVA: 0x5CC99A4 Offset: 0x5CC99A4 VA: 0x5CC99A4
	public void ShowRoleVFX() { }

	// RVA: 0x5CC9BE8 Offset: 0x5CC9BE8 VA: 0x5CC9BE8
	public void ShowRoleUIFX() { }

	// RVA: 0x5CC9EE8 Offset: 0x5CC9EE8 VA: 0x5CC9EE8
	private void MBFPNPHCHJI(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CCA088 Offset: 0x5CCA088 VA: 0x5CCA088
	public void PlayRoleSound() { }

	// RVA: 0x5CC9ADC Offset: 0x5CC9ADC VA: 0x5CC9ADC
	public Transform GetChangeRoleVFXTrans() { }

	// RVA: 0x5CCA1E8 Offset: 0x5CCA1E8 VA: 0x5CCA1E8
	public void OnTrackerTargetUpdate(HMGPJFPFGNN CFIBGDPNLHI) { }

	// RVA: 0x5CCAB08 Offset: 0x5CCAB08 VA: 0x5CCAB08
	public void OnTrackerTargetUpdateShowHeartVFX() { }

	// RVA: 0x5B46964 Offset: 0x5B46964 VA: 0x5B46964
	public void ClearTracker(bool JGJDKAPENPC = false) { }

	// RVA: 0x5CAC320 Offset: 0x5CAC320 VA: 0x5CAC320
	public void ShowBeTrackedTips(bool NAHIHBEMKHO = false) { }

	// RVA: 0x5CCAC60 Offset: 0x5CCAC60 VA: 0x5CCAC60
	private void BEOBPKLJLNF(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CCAE70 Offset: 0x5CCAE70 VA: 0x5CCAE70
	private void ADINCMIIKJB(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CCB028 Offset: 0x5CCB028 VA: 0x5CCB028
	public uint get_CurrentSFRoleplayEnergy() { }

	// RVA: 0x5AF1748 Offset: 0x5AF1748 VA: 0x5AF1748
	private void DHANKLNJEGP(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AF0F14 Offset: 0x5AF0F14 VA: 0x5AF0F14
	private void BIBMIFMOGKP(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5CC9558 Offset: 0x5CC9558 VA: 0x5CC9558
	private void CHBKEOAAJLE() { }

	// RVA: 0x5CCB134 Offset: 0x5CCB134 VA: 0x5CCB134
	private void GPIAKDBHNKA(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x5AF17F8 Offset: 0x5AF17F8 VA: 0x5AF17F8
	private void EMMDPBEPLMF(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5AF1C80 Offset: 0x5AF1C80 VA: 0x5AF1C80
	private void GPBHMPEKHJJ(ODNNEPANGHC FPAKIKGFGFF, INLJBPFLJLE DPCLBBLJBKN) { }

	// RVA: 0x5CCB2A4 Offset: 0x5CCB2A4 VA: 0x5CCB2A4
	public void PlayUseGhostVFX(Vector3 DDJNJHKNOED) { }

	// RVA: 0x5B4A7AC Offset: 0x5B4A7AC VA: 0x5B4A7AC
	private void GBNPAJPMAAN() { }

	// RVA: 0x5CCB518 Offset: 0x5CCB518 VA: 0x5CCB518
	private void GJOEIFNBBGN(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CCB7B4 Offset: 0x5CCB7B4 VA: 0x5CCB7B4
	private void PMMIDGFGJNC() { }

	// RVA: 0x5CCBA44 Offset: 0x5CCBA44 VA: 0x5CCBA44
	public void OnBeReaper(int OLGBEDIAPNF, HMGPJFPFGNN IJLCPBIBMAI) { }

	// RVA: 0x5CCBBF4 Offset: 0x5CCBBF4 VA: 0x5CCBBF4
	public int GetBeReaperReaminTime() { }

	// RVA: 0x5B476DC Offset: 0x5B476DC VA: 0x5B476DC
	public bool IsBeReapering() { }

	// RVA: 0x5B477B0 Offset: 0x5B477B0 VA: 0x5B477B0
	public void ClearBeReaper() { }

	// RVA: 0x5B49F10 Offset: 0x5B49F10 VA: 0x5B49F10
	private void OKFPJJAKPGP() { }

	// RVA: 0x5AFCD54 Offset: 0x5AFCD54 VA: 0x5AFCD54
	private void HHJMLOHAIGL(NCFIHJABFMD OGEFIEMPOKF) { }

	// RVA: 0x5B43CDC Offset: 0x5B43CDC VA: 0x5B43CDC
	private void EGHEJNNHEBN() { }

	// RVA: 0x5AFCF6C Offset: 0x5AFCF6C VA: 0x5AFCF6C
	private void IDGKIKEOIAF(uint MABNMDCDBOG) { }

	// RVA: 0x5AEFCE4 Offset: 0x5AEFCE4 VA: 0x5AEFCE4
	private void EACHGHPPNFI(ODNNEPANGHC DKEBKBBOKPJ) { }

	// RVA: 0x5CCBD4C Offset: 0x5CCBD4C VA: 0x5CCBD4C
	public void SetGraffitiProtectionSource(uint DBLBJLPLMIH, bool LECGLOKJGPI) { }

	// RVA: 0x5ADB90C Offset: 0x5ADB90C VA: 0x5ADB90C
	private void JBMCMLCNKOO() { }

	// RVA: 0x5CCBF54 Offset: 0x5CCBF54 VA: 0x5CCBF54
	private List<uint> BHFGLLFBMEC() { }

	// RVA: 0x5CCC03C Offset: 0x5CCC03C VA: 0x5CCC03C
	public uint AttachLinkPlayerEffect(ResourceID PFOMAKFPBLA, HMGPJFPFGNN EPJHPAAGLKA, uint JENOOJNNHFM = 0, ManagedVisualInstanceHolder.OnManagedInstanceAttached FCPONCJLMDH, ResourceManager.LoadPriority BHMINGIHOAP = 1) { }

	// RVA: 0x5CCC354 Offset: 0x5CCC354 VA: 0x5CCC354
	private void OFNPNFIDFLE(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CCC4B4 Offset: 0x5CCC4B4 VA: 0x5CCC4B4
	public void DetachLinkPlayerEffect(ref uint MABNMDCDBOG) { }

	// RVA: 0x5B45C8C Offset: 0x5B45C8C VA: 0x5B45C8C
	public void ClearAllLinkEffect() { }

	// RVA: 0x5B80FD8 Offset: 0x5B80FD8 VA: 0x5B80FD8
	protected void BJLNIFMKIMP() { }

	// RVA: 0x5CCC5BC Offset: 0x5CCC5BC VA: 0x5CCC5BC
	private Vector3 NHLJCPHDLHK() { }

	// RVA: 0x5C2A1F0 Offset: 0x5C2A1F0 VA: 0x5C2A1F0
	public bool get_IsWearingSkateboard() { }

	// RVA: 0x5B18EDC Offset: 0x5B18EDC VA: 0x5B18EDC
	public bool get_IsSkateboarding() { }

	// RVA: 0x5B88C78 Offset: 0x5B88C78 VA: 0x5B88C78
	public bool get_IsSkateboardDashing() { }

	// RVA: 0x5B88CD8 Offset: 0x5B88CD8 VA: 0x5B88CD8
	public bool get_IsSkateboardJumping() { }

	// RVA: 0x5CCC724 Offset: 0x5CCC724 VA: 0x5CCC724
	public VehicleDriverCameraTarget get_SkateBoardCameraTarget() { }

	// RVA: 0x5CCC77C Offset: 0x5CCC77C VA: 0x5CCC77C
	public Vector3 GetSyncStatePos() { }

	[CompilerGenerated]
	// RVA: 0x5CCC9AC Offset: 0x5CCC9AC VA: 0x5CCC9AC
	protected NAALCLJBNEO CMGNJPACFDM() { }

	[CompilerGenerated]
	// RVA: 0x5CCC9B4 Offset: 0x5CCC9B4 VA: 0x5CCC9B4
	protected void GBOODBOLPHI(NAALCLJBNEO JMBIHKHIHFF) { }

	// RVA: 0x5CCC9C4 Offset: 0x5CCC9C4 VA: 0x5CCC9C4
	public bool IsUGCSkateBoarding() { }

	// RVA: 0x5CCCA24 Offset: 0x5CCCA24 VA: 0x5CCCA24
	protected bool BCGDGPPNAII() { }

	// RVA: 0x5CCCB90 Offset: 0x5CCCB90 VA: 0x5CCCB90
	public void InitSkateboardCd(float BFLDOHINDIG, float OKDMCNNODOI) { }

	// RVA: 0x5CCCC70 Offset: 0x5CCCC70 VA: 0x5CCCC70
	private void CKJLHBCLNHG() { }

	// RVA: 0x5CCCE40 Offset: 0x5CCCE40 VA: 0x5CCCE40
	public float GetSkateboardCdSecs() { }

	// RVA: 0x5CCCEF0 Offset: 0x5CCCEF0 VA: 0x5CCCEF0
	public float GetSkateboardRemainingCdSecs() { }

	// RVA: 0x5CCCFA4 Offset: 0x5CCCFA4 VA: 0x5CCCFA4
	private void FMEIKGPBFMB() { }

	// RVA: 0x5CCD044 Offset: 0x5CCD044 VA: 0x5CCD044
	public void RequestStartSkateboarding() { }

	// RVA: 0x5CCD4E0 Offset: 0x5CCD4E0 VA: 0x5CCD4E0
	private bool HDAGKPEGLME() { }

	[IDTag(1)]
	// RVA: 0x5CCDF2C Offset: 0x5CCDF2C VA: 0x5CCDF2C
	public void RequestStopSkateboarding() { }

	[IDTag(0)]
	// RVA: 0x5C8E068 Offset: 0x5C8E068 VA: 0x5C8E068
	public void RequestStopSkateboarding(PDPLLGLKEFB MKAGLAHMEAL) { }

	// RVA: 0x5CCDD70 Offset: 0x5CCDD70 VA: 0x5CCDD70
	public void OnGetOnSkateboard(PDPLLGLKEFB MKAGLAHMEAL) { }

	// RVA: 0x5CCDF88 Offset: 0x5CCDF88 VA: 0x5CCDF88
	public void OnGetOffSkateboard(PDPLLGLKEFB MKAGLAHMEAL) { }

	// RVA: 0x5CCE2B8 Offset: 0x5CCE2B8 VA: 0x5CCE2B8 Slot: 390
	protected virtual void BBFFAJPFGBJ() { }

	// RVA: 0x5CCFA98 Offset: 0x5CCFA98 VA: 0x5CCFA98 Slot: 391
	protected virtual void CICDLMFKKGC() { }

	// RVA: 0x5CCE7EC Offset: 0x5CCE7EC VA: 0x5CCE7EC
	private void OCEHGDEJJGA() { }

	// RVA: 0x5CCFD50 Offset: 0x5CCFD50 VA: 0x5CCFD50
	private void DLCMOPGFBEL() { }

	[IDTag(1)]
	// RVA: 0x5CCF248 Offset: 0x5CCF248 VA: 0x5CCF248
	protected void EMAHCKLBLOD(bool NKJBGGDEANL) { }

	[IDTag(0)]
	// RVA: 0x5CCFFCC Offset: 0x5CCFFCC VA: 0x5CCFFCC
	protected void EMAHCKLBLOD(bool NKJBGGDEANL, bool BGBODBGGBEL) { }

	// RVA: 0x5CD10CC Offset: 0x5CD10CC VA: 0x5CD10CC
	private void EOMPIOFMMBM(GameObject APDNDLCPIGF) { }

	// RVA: 0x5CD0C70 Offset: 0x5CD0C70 VA: 0x5CD0C70
	public void UpdateSkateboardVisibilityByUGC() { }

	// RVA: 0x5CD1304 Offset: 0x5CD1304 VA: 0x5CD1304
	protected void DLJKJDLLGJO() { }

	// RVA: 0x5CD0E68 Offset: 0x5CD0E68 VA: 0x5CD0E68
	private void LLCMBPPPNEG() { }

	// RVA: 0x5CD0FBC Offset: 0x5CD0FBC VA: 0x5CD0FBC
	private void PDCGNIIHEJC() { }

	// RVA: 0x5CD0860 Offset: 0x5CD0860 VA: 0x5CD0860
	private static bool LJNMAKLOFJI(GameObject APDNDLCPIGF, bool NKJBGGDEANL) { }

	// RVA: 0x5CCE5B0 Offset: 0x5CCE5B0 VA: 0x5CCE5B0
	public void EnableCapsuleCollider(bool NKJBGGDEANL) { }

	// RVA: 0x5CCE6EC Offset: 0x5CCE6EC VA: 0x5CCE6EC
	protected void JBOFKHHHNCM(bool OFHPDJDEDPB) { }

	// RVA: 0x5CCEEA8 Offset: 0x5CCEEA8 VA: 0x5CCEEA8
	protected void BEBFMLFNLFC() { }

	// RVA: 0x5CCF028 Offset: 0x5CCF028 VA: 0x5CCF028
	public void SetupSkateboardCamera() { }

	// RVA: 0x5CD1530 Offset: 0x5CD1530 VA: 0x5CD1530
	public bool CanSkateboardJump() { }

	// RVA: 0x5CD1700 Offset: 0x5CD1700 VA: 0x5CD1700
	public void RequestSkateboardJump() { }

	// RVA: 0x5CD198C Offset: 0x5CD198C VA: 0x5CD198C
	public void OnSkateboardJump() { }

	// RVA: 0x5CD1AFC Offset: 0x5CD1AFC VA: 0x5CD1AFC
	private void OHNJGDEINEF() { }

	// RVA: 0x5CD1CB8 Offset: 0x5CD1CB8 VA: 0x5CD1CB8
	private void OLIDNDKMBAI() { }

	// RVA: 0x5CD1DBC Offset: 0x5CD1DBC VA: 0x5CD1DBC
	public float GetSkateboardJumpCdSecs() { }

	// RVA: 0x5CD1E6C Offset: 0x5CD1E6C VA: 0x5CD1E6C
	public float GetSkateboardJumpRemainingCdSecs() { }

	// RVA: 0x5CD1F20 Offset: 0x5CD1F20 VA: 0x5CD1F20
	public bool CanSkateboardDash() { }

	// RVA: 0x5CD2030 Offset: 0x5CD2030 VA: 0x5CD2030
	public void RequestSkateboardDash() { }

	// RVA: 0x5CD233C Offset: 0x5CD233C VA: 0x5CD233C
	public void OnStateboardDash() { }

	// RVA: 0x5CD191C Offset: 0x5CD191C VA: 0x5CD191C
	private void CMLLECKGCHN() { }

	// RVA: 0x5CD245C Offset: 0x5CD245C VA: 0x5CD245C
	private void LPFPHNPCCDF() { }

	// RVA: 0x5CD225C Offset: 0x5CD225C VA: 0x5CD225C
	private void EAIPCCABDNP() { }

	// RVA: 0x5CD258C Offset: 0x5CD258C VA: 0x5CD258C
	public float GetSkateboardDashRemainingCdSecs() { }

	// RVA: 0x5CD2640 Offset: 0x5CD2640 VA: 0x5CD2640
	public float GetSkateboardDashCdSecs() { }

	// RVA: 0x5CD26F0 Offset: 0x5CD26F0 VA: 0x5CD26F0
	private bool NBLENCAAIIB() { }

	// RVA: 0x5CD27AC Offset: 0x5CD27AC VA: 0x5CD27AC Slot: 392
	protected virtual void DLNIGPLPGDJ(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5CD2924 Offset: 0x5CD2924 VA: 0x5CD2924
	protected void JDJJFKGBNOP(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5CD3184 Offset: 0x5CD3184 VA: 0x5CD3184
	private bool MCLGOMOIDDC() { }

	// RVA: 0x5CD33AC Offset: 0x5CD33AC VA: 0x5CD33AC
	private bool CCBPLKMOCPJ() { }

	// RVA: 0x5CD35D0 Offset: 0x5CD35D0 VA: 0x5CD35D0 Slot: 393
	protected virtual void BJEDFALGOBE() { }

	// RVA: 0x5CD38A0 Offset: 0x5CD38A0 VA: 0x5CD38A0
	protected void BNFDEBOMKAF() { }

	// RVA: 0x5CD30C8 Offset: 0x5CD30C8 VA: 0x5CD30C8
	protected void MDGMJEPNCJK(out bool DBNIPGHEGMF, out bool HNEIKJLDJOO) { }

	// RVA: 0x5CCD3D8 Offset: 0x5CCD3D8 VA: 0x5CCD3D8
	private void JHMBMPHPBPK() { }

	// RVA: 0x5CCD45C Offset: 0x5CCD45C VA: 0x5CCD45C
	private void NDPMALNLCLN() { }

	// RVA: 0x5CCDCE4 Offset: 0x5CCDCE4 VA: 0x5CCDCE4
	private void JBGFNBAGHEN() { }

	// RVA: 0x5CD21D0 Offset: 0x5CD21D0 VA: 0x5CD21D0
	private void MFKDGHDNHNO() { }

	// RVA: 0x5CD1674 Offset: 0x5CD1674 VA: 0x5CD1674
	private void FCFGJJBMKDC() { }

	// RVA: 0x5CCE234 Offset: 0x5CCE234 VA: 0x5CCE234
	private void IKGGPNBNGIL() { }

	// RVA: 0x5CB8B7C Offset: 0x5CB8B7C VA: 0x5CB8B7C
	private void CHIAJLOEEAG(string GFHPKLKJEJJ) { }

	// RVA: 0x5CD39E8 Offset: 0x5CD39E8 VA: 0x5CD39E8
	public void UpdateSkateboardControllerByUGC() { }

	// RVA: 0x5CD3B20 Offset: 0x5CD3B20 VA: 0x5CD3B20
	public void ResetParachuteInfoLog() { }

	// RVA: 0x5BACDB0 Offset: 0x5BACDB0 VA: 0x5BACDB0
	public bool get_IsSkySurfing() { }

	// RVA: 0x5CD3B88 Offset: 0x5CD3B88 VA: 0x5CD3B88
	public bool get_IsDuringSkySurfingSwitch() { }

	// RVA: 0x5CD3C50 Offset: 0x5CD3C50 VA: 0x5CD3C50
	public bool get_IsDuringSkyDivingSwitch() { }

	// RVA: 0x5CD3D18 Offset: 0x5CD3D18 VA: 0x5CD3D18 Slot: 394
	public virtual bool RequestSkySurfing() { }

	// RVA: 0x5CD3ECC Offset: 0x5CD3ECC VA: 0x5CD3ECC Slot: 395
	public virtual bool RequestFastFalling() { }

	// RVA: 0x5CD4064 Offset: 0x5CD4064 VA: 0x5CD4064 Slot: 396
	public virtual bool RequestSkyDiving() { }

	[CompilerGenerated]
	// RVA: 0x5CD4154 Offset: 0x5CD4154 VA: 0x5CD4154
	public bool get_IsInSnowSlideRotatePlayer() { }

	[CompilerGenerated]
	// RVA: 0x5CD4160 Offset: 0x5CD4160 VA: 0x5CD4160
	public void set_IsInSnowSlideRotatePlayer(bool JMBIHKHIHFF) { }

	// RVA: 0x5CD416C Offset: 0x5CD416C VA: 0x5CD416C
	public bool get_IsInSnowSlideWay() { }

	// RVA: 0x5B35344 Offset: 0x5B35344 VA: 0x5B35344
	public bool get_IsInSnowSlide() { }

	// RVA: 0x5CD41CC Offset: 0x5CD41CC VA: 0x5CD41CC
	public GDODLOEFMDO get_SnowSlideReason() { }

	// RVA: 0x5CD42E0 Offset: 0x5CD42E0 VA: 0x5CD42E0
	public bool get_IsInSnowSlideStandardState() { }

	// RVA: 0x5CD436C Offset: 0x5CD436C VA: 0x5CD436C
	public bool get_IsInSnowSlideLowSpeedMode() { }

	// RVA: 0x5CD4478 Offset: 0x5CD4478 VA: 0x5CD4478
	public bool get_IsInSnowSlideWithoutSurfboard() { }

	[CompilerGenerated]
	// RVA: 0x5CD44F4 Offset: 0x5CD44F4 VA: 0x5CD44F4
	public float get_LastSnowSlideGrabTime() { }

	[CompilerGenerated]
	// RVA: 0x5CD44FC Offset: 0x5CD44FC VA: 0x5CD44FC
	public void set_LastSnowSlideGrabTime(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5CD4504 Offset: 0x5CD4504 VA: 0x5CD4504
	public bool get_IsAutoRotating() { }

	[CompilerGenerated]
	// RVA: 0x5CD4510 Offset: 0x5CD4510 VA: 0x5CD4510
	public void set_IsAutoRotating(bool JMBIHKHIHFF) { }

	// RVA: 0x5CD451C Offset: 0x5CD451C VA: 0x5CD451C
	public void InitSnowSlideGetOnCd() { }

	// RVA: 0x5CD4618 Offset: 0x5CD4618 VA: 0x5CD4618
	public float GetSnowSlideGetOnCdSecs() { }

	// RVA: 0x5CD46C0 Offset: 0x5CD46C0 VA: 0x5CD46C0
	public float GetSnowSlideGetOnRemainingCdSecs() { }

	// RVA: 0x5CD476C Offset: 0x5CD476C VA: 0x5CD476C
	public void RefreshSnowSlideGetOnCd() { }

	// RVA: 0x5CD481C Offset: 0x5CD481C VA: 0x5CD481C
	public bool IsInSnowSlideGrab() { }

	// RVA: 0x5CD48D0 Offset: 0x5CD48D0 VA: 0x5CD48D0
	public bool CanSnowSlideGrab() { }

	// RVA: 0x5CD4E80 Offset: 0x5CD4E80 VA: 0x5CD4E80
	public bool IsPlayerInSnowSlideDash() { }

	// RVA: 0x5CD4D0C Offset: 0x5CD4D0C VA: 0x5CD4D0C
	public AAPPGBAPJEA GetSnowSlideEquipment() { }

	// RVA: 0x5CD4F64 Offset: 0x5CD4F64 VA: 0x5CD4F64
	public bool IsEquippedSnowSlideInventory(MLCCIBBAOAN EEGOBJGKNKP = 95) { }

	// RVA: 0x5CD5064 Offset: 0x5CD5064 VA: 0x5CD5064
	private bool PNCDLADKMDB() { }

	// RVA: 0x5CD5134 Offset: 0x5CD5134 VA: 0x5CD5134
	private bool CJKNOJCDKFB() { }

	// RVA: 0x5CD51A4 Offset: 0x5CD51A4 VA: 0x5CD51A4
	public bool CanSnowSlideSpeedTakeEffect() { }

	// RVA: 0x5B9DAB4 Offset: 0x5B9DAB4 VA: 0x5B9DAB4
	public void SetSnowSlideSurfBoardVisible(bool JBIJFIGOFMH) { }

	// RVA: 0x5CD526C Offset: 0x5CD526C VA: 0x5CD526C
	public void LocalStopSnowSlideGrab() { }

	// RVA: 0x5CD53EC Offset: 0x5CD53EC VA: 0x5CD53EC
	public void LocalStartSnowSlideGrab() { }

	// RVA: 0x5CD5518 Offset: 0x5CD5518 VA: 0x5CD5518
	protected void EKCEHEHMIKL() { }

	// RVA: 0x5CD58A4 Offset: 0x5CD58A4 VA: 0x5CD58A4
	private bool NFANPIMHKLE() { }

	// RVA: 0x5CD5AA0 Offset: 0x5CD5AA0 VA: 0x5CD5AA0
	private void FPFCGDLJIAE(uint KBIIDBAKGBJ, ResourceID KMMCBGCILGG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5CD593C Offset: 0x5CD593C VA: 0x5CD593C
	private void LLPMDKNOEGB() { }

	// RVA: 0x5CC3828 Offset: 0x5CC3828 VA: 0x5CC3828
	public void SwitchSnowSlideLowSpeedMode(bool JBIJFIGOFMH) { }

	// RVA: 0x5CC30C4 Offset: 0x5CC30C4 VA: 0x5CC30C4
	public void SwitchSnowSlideState(bool JCDGEHEOMNG) { }

	// RVA: 0x5CD61BC Offset: 0x5CD61BC VA: 0x5CD61BC
	public void RequestSnowSlideAction(GDODLOEFMDO EINMOIAEIEC = 0) { }

	// RVA: 0x5CD6470 Offset: 0x5CD6470 VA: 0x5CD6470
	private bool KJBJHINDIFI(GDODLOEFMDO EINMOIAEIEC = 0) { }

	// RVA: 0x5CD67E4 Offset: 0x5CD67E4 VA: 0x5CD67E4
	public bool CheckCanGetOnSnowSlide() { }

	// RVA: 0x5CD62AC Offset: 0x5CD62AC VA: 0x5CD62AC
	private void MJFHLAKEAEK() { }

	// RVA: 0x5C43014 Offset: 0x5C43014 VA: 0x5C43014
	private void IILNBAILIPD() { }

	// RVA: 0x5B2B8B4 Offset: 0x5B2B8B4 VA: 0x5B2B8B4
	protected void AEIOKCBMLJN() { }

	// RVA: 0x5CD69B8 Offset: 0x5CD69B8 VA: 0x5CD69B8
	public bool CanSnowSlideAutoRotate() { }

	// RVA: 0x5CD6A94 Offset: 0x5CD6A94 VA: 0x5CD6A94
	public void StartAutoRotate() { }

	// RVA: 0x5CD6CCC Offset: 0x5CD6CCC VA: 0x5CD6CCC
	public void ResetAutoRotateTimer() { }

	// RVA: 0x5CD5388 Offset: 0x5CD5388 VA: 0x5CD5388
	public void StopAutoRotate() { }

	// RVA: 0x5CD6D40 Offset: 0x5CD6D40 VA: 0x5CD6D40
	public void UpdateAutoRotateTimer() { }

	// RVA: 0x5C96068 Offset: 0x5C96068 VA: 0x5C96068
	public void SnowSlideGrabRotate() { }

	// RVA: 0x5CD6E04 Offset: 0x5CD6E04 VA: 0x5CD6E04
	public void UpdateSnowSlideRototeEffect(bool LJFKLAFPHBF) { }

	// RVA: 0x5CD727C Offset: 0x5CD727C VA: 0x5CD727C
	private uint CMHNLOMHBAD(bool LJFKLAFPHBF) { }

	// RVA: 0x5CD5EEC Offset: 0x5CD5EEC VA: 0x5CD5EEC
	public void StopSnowSlideRotateEffect() { }

	// RVA: 0x5CD71A8 Offset: 0x5CD71A8 VA: 0x5CD71A8
	private void CPNEGEGGPBH() { }

	// RVA: 0x5CD72E4 Offset: 0x5CD72E4 VA: 0x5CD72E4
	public void OnGrabFinishedCircleSyncResult(uint CACBJAHFGGB) { }

	// RVA: 0x5B4A9A8 Offset: 0x5B4A9A8 VA: 0x5B4A9A8
	public void UpdateSnowSlideMoveEffect() { }

	// RVA: 0x5CD7474 Offset: 0x5CD7474 VA: 0x5CD7474
	private bool BMEKPHAEFNF() { }

	// RVA: 0x5C0BF5C Offset: 0x5C0BF5C VA: 0x5C0BF5C
	public void SnowSlideOnTransformSkillTakeEffect() { }

	// RVA: 0x5CD7570 Offset: 0x5CD7570 VA: 0x5CD7570
	public void UpdateSnowSlideTurnEffect(float NGIDOGAOBPK, float KJFCIJHFHHM) { }

	// RVA: 0x5CD7C28 Offset: 0x5CD7C28 VA: 0x5CD7C28
	private uint KOKEDKIKJOG(float NGIDOGAOBPK, float KJFCIJHFHHM) { }

	// RVA: 0x5CD5E2C Offset: 0x5CD5E2C VA: 0x5CD5E2C
	public void StopSnowSlideTurnEffect() { }

	// RVA: 0x5CD5D6C Offset: 0x5CD5D6C VA: 0x5CD5D6C
	public void StopSnowSlideSpeedEffect() { }

	// RVA: 0x5CD7740 Offset: 0x5CD7740 VA: 0x5CD7740
	public void UpdateSnowSlideSpeedEffect(float KJFCIJHFHHM) { }

	// RVA: 0x5CD7D7C Offset: 0x5CD7D7C VA: 0x5CD7D7C
	private uint LFEIECBHENK(float KJFCIJHFHHM) { }

	// RVA: 0x5CD7004 Offset: 0x5CD7004 VA: 0x5CD7004
	private void FOPGACEOICO() { }

	// RVA: 0x5CD7ED0 Offset: 0x5CD7ED0 VA: 0x5CD7ED0
	private Vector3 LDKELEOIBFO() { }

	// RVA: 0x5CD79D8 Offset: 0x5CD79D8 VA: 0x5CD79D8
	private void AJIJAPGBDHA(float KJFCIJHFHHM) { }

	// RVA: 0x5CD5B38 Offset: 0x5CD5B38 VA: 0x5CD5B38
	private void JMAJKNIPAKH() { }

	// RVA: 0x5CD814C Offset: 0x5CD814C VA: 0x5CD814C
	private ResourceID AHEOKJOMEIH() { }

	// RVA: 0x5CD5FB4 Offset: 0x5CD5FB4 VA: 0x5CD5FB4
	private void HOIAFHGJMPE() { }

	// RVA: 0x5B3545C Offset: 0x5B3545C VA: 0x5B3545C
	public void OnPlayerSnowSlideVisibleChanged(bool JBIJFIGOFMH) { }

	// RVA: 0x5CD8270 Offset: 0x5CD8270 VA: 0x5CD8270
	public bool TryAutoJumpOnSnowSlideWay() { }

	// RVA: 0x5CD8D64 Offset: 0x5CD8D64 VA: 0x5CD8D64
	public bool JumpOnSnowSlideWayToDash() { }

	// RVA: 0x5CD84AC Offset: 0x5CD84AC VA: 0x5CD84AC
	private float NOMJIINIENE() { }

	// RVA: 0x5CD883C Offset: 0x5CD883C VA: 0x5CD883C
	private void ALICJFOCIPO(float CFMEKBACDGM) { }

	// RVA: 0x5CD8F90 Offset: 0x5CD8F90 VA: 0x5CD8F90
	private void CMJECNMHFNB() { }

	// RVA: 0x5B5A910 Offset: 0x5B5A910 VA: 0x5B5A910
	public void OnEnterSnowSlideWay(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B64A68 Offset: 0x5B64A68 VA: 0x5B64A68
	public void OnExitSnowSlideWay(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B5AB00 Offset: 0x5B5AB00 VA: 0x5B5AB00
	public void OnEnterSnowSlideWayAutoJumpTrigger(Collider IOKLCGOOKLO) { }

	// RVA: 0x5CD6084 Offset: 0x5CD6084 VA: 0x5CD6084
	private void OMHAMAGKFII() { }

	// RVA: 0x5CD90BC Offset: 0x5CD90BC VA: 0x5CD90BC
	public Transform get_LegBoneLeft() { }

	// RVA: 0x5CD9228 Offset: 0x5CD9228 VA: 0x5CD9228
	public Transform get_LegBoneRight() { }

	// RVA: 0x5CD9394 Offset: 0x5CD9394 VA: 0x5CD9394
	public Transform get_ArmBoneLeft() { }

	// RVA: 0x5CD9500 Offset: 0x5CD9500 VA: 0x5CD9500
	public Transform get_ArmBoneRight() { }

	// RVA: 0x5CD966C Offset: 0x5CD966C VA: 0x5CD966C
	public Transform get_FootBoneLeft() { }

	// RVA: 0x5CD97D8 Offset: 0x5CD97D8 VA: 0x5CD97D8
	public Transform get_FootBoneRight() { }

	// RVA: 0x5CD9944 Offset: 0x5CD9944 VA: 0x5CD9944
	public Transform get_HandBoneLeft() { }

	// RVA: 0x5CD9AB0 Offset: 0x5CD9AB0 VA: 0x5CD9AB0
	public Transform get_HandBoneRight() { }

	// RVA: 0x5CD9C1C Offset: 0x5CD9C1C VA: 0x5CD9C1C
	public Transform get_NeckBone() { }

	// RVA: 0x5CD9D88 Offset: 0x5CD9D88 VA: 0x5CD9D88
	public uint get_SocialLobbyDeformLateMask() { }

	// RVA: 0x5B88C18 Offset: 0x5B88C18 VA: 0x5B88C18
	public bool IsInLobbySocialDeform() { }

	// RVA: 0x5CD9DE0 Offset: 0x5CD9DE0 VA: 0x5CD9DE0
	public bool IsInScaleUpDeform() { }

	// RVA: 0x5CD9FA8 Offset: 0x5CD9FA8 VA: 0x5CD9FA8
	public bool IsInScaleDownDeform() { }

	// RVA: 0x5CDA080 Offset: 0x5CDA080 VA: 0x5CDA080
	public bool IsInLegDeform() { }

	// RVA: 0x5BB5898 Offset: 0x5BB5898 VA: 0x5BB5898
	private void NIFAMICMLLB(ref float LBJBOKLGJLL, ref float BKJLHOJGJEO) { }

	// RVA: 0x5CDA158 Offset: 0x5CDA158 VA: 0x5CDA158
	public bool IsHeadScaleUp(uint IOPNOGCMKBP) { }

	// RVA: 0x5CDA1C0 Offset: 0x5CDA1C0 VA: 0x5CDA1C0
	public bool IsHeadScaleDown(uint IOPNOGCMKBP) { }

	// RVA: 0x5CDA228 Offset: 0x5CDA228 VA: 0x5CDA228
	public bool IsFootScaleUp(uint IOPNOGCMKBP) { }

	// RVA: 0x5CDA288 Offset: 0x5CDA288 VA: 0x5CDA288
	public bool IsFootScaleDown(uint IOPNOGCMKBP) { }

	// RVA: 0x5CD9E78 Offset: 0x5CD9E78 VA: 0x5CD9E78
	public bool IsSlotInDeform(uint IOPNOGCMKBP, LobbySocialPropType BMAAIPMCDNF) { }

	// RVA: 0x5CDA2E8 Offset: 0x5CDA2E8 VA: 0x5CDA2E8
	private float GBGPBMNOFCF(LobbySocialPropType BMAAIPMCDNF) { }

	// RVA: 0x5CDA528 Offset: 0x5CDA528 VA: 0x5CDA528
	private float JDHNKNJFPPG(LobbySocialPropType BMAAIPMCDNF) { }

	// RVA: 0x5CDA660 Offset: 0x5CDA660 VA: 0x5CDA660
	private float FOILAMOPIGL(LobbySocialPropType BMAAIPMCDNF) { }

	// RVA: 0x5CDA6EC Offset: 0x5CDA6EC VA: 0x5CDA6EC
	private void MMGGFEIKLFL(Vector3 AILKHDJJCLF) { }

	// RVA: 0x5CDA878 Offset: 0x5CDA878 VA: 0x5CDA878
	public void BeginSocialLobbyPrivilegeDeform(uint IOPNOGCMKBP) { }

	// RVA: 0x5C39420 Offset: 0x5C39420 VA: 0x5C39420
	public void ClearSocialLobbyPrivilegeDeformVisual() { }

	// RVA: 0x5CDB4A4 Offset: 0x5CDB4A4 VA: 0x5CDB4A4
	private void NGMGHKKPMPI() { }

	// RVA: 0x5C22A08 Offset: 0x5C22A08 VA: 0x5C22A08
	private void HOOGBDGNPEO() { }

	// RVA: 0x5B307B0 Offset: 0x5B307B0 VA: 0x5B307B0
	public void RequestBigHeadOrSocialLobbyDeformHangSetupAfterAvatarChanged() { }

	// RVA: 0x5CDB57C Offset: 0x5CDB57C VA: 0x5CDB57C
	private PlayerSocialLobbyDeformPreHangUpdater JDENEIIPLKE() { }

	// RVA: 0x5CDB2CC Offset: 0x5CDB2CC VA: 0x5CDB2CC
	public void PlaySocialLobbyDeformEffect() { }

	// RVA: 0x5B2A1E4 Offset: 0x5B2A1E4 VA: 0x5B2A1E4
	private void AMPGDLJMKOM() { }

	// RVA: 0x5CDA914 Offset: 0x5CDA914 VA: 0x5CDA914
	private void DLGMMNICPMN(uint DNNIGDPNNBN = 0) { }

	// RVA: 0x5B042D0 Offset: 0x5B042D0 VA: 0x5B042D0
	public void ApplySocialLobbyPrivilegeDeformLateUpdate() { }

	// RVA: 0x5CDB87C Offset: 0x5CDB87C VA: 0x5CDB87C
	private void LGAAHOEIAOC() { }

	// RVA: 0x5CDB71C Offset: 0x5CDB71C VA: 0x5CDB71C
	private void PMEOEBHPCEA() { }

	// RVA: 0x5CDB9E4 Offset: 0x5CDB9E4 VA: 0x5CDB9E4
	private float PHIJIEKDMCJ() { }

	// RVA: 0x5B29C0C Offset: 0x5B29C0C VA: 0x5B29C0C
	private void HGJJEHOLMDG() { }

	// RVA: 0x5CDBD64 Offset: 0x5CDBD64 VA: 0x5CDBD64
	private static bool IPODLDIOJBI() { }

	// RVA: 0x5CDBE80 Offset: 0x5CDBE80 VA: 0x5CDBE80
	private bool ENEHMLAIDMA() { }

	// RVA: 0x5CDC0C8 Offset: 0x5CDC0C8 VA: 0x5CDC0C8
	private bool JGLDNOOBGGO() { }

	// RVA: 0x5B81644 Offset: 0x5B81644 VA: 0x5B81644
	public void UpdateSprintMeleeSpinePitchCompensation() { }

	// RVA: 0x5B94958 Offset: 0x5B94958 VA: 0x5B94958
	public static string GetDamageIconName(int BDKDICJPFBC, EMCCNFPLHJJ OLGJADJAJGH) { }

	// RVA: 0x5CDC2AC Offset: 0x5CDC2AC VA: 0x5CDC2AC
	private static string KGFJBDGCKNP(int BDKDICJPFBC, EMCCNFPLHJJ OLGJADJAJGH) { }

	// RVA: 0x5B99778 Offset: 0x5B99778 VA: 0x5B99778
	public bool get_IsIceFestivalKnockDownCustomize() { }

	// RVA: 0x5CDC3D0 Offset: 0x5CDC3D0 VA: 0x5CDC3D0
	public void SetIceFestivalKnockDownCustomize(bool JMBIHKHIHFF) { }

	// RVA: 0x5CDC434 Offset: 0x5CDC434 VA: 0x5CDC434
	protected bool GPJIJNPIMNA(int BDKDICJPFBC) { }

	// RVA: 0x5CDC508 Offset: 0x5CDC508 VA: 0x5CDC508
	public void ApplyIceFestivalKnockDownMaterial(bool KJMGCGHMENL) { }

	// RVA: 0x5CDC870 Offset: 0x5CDC870 VA: 0x5CDC870
	public void ClearIceFestivalKnockDownMaterial() { }

	// RVA: 0x5CDCA24 Offset: 0x5CDCA24 VA: 0x5CDCA24
	public void PlayIceFestivalKnockDownFreezeSound() { }

	// RVA: 0x5CDCBA0 Offset: 0x5CDCBA0 VA: 0x5CDCBA0
	public void PlayIceFestivalKnockDownBreakEffect() { }

	// RVA: 0x5CDCE7C Offset: 0x5CDCE7C VA: 0x5CDCE7C
	public void PlayKnockDownAnim(bool PMLKBPJMNMD = false) { }

	// RVA: 0x5CDCFE0 Offset: 0x5CDCFE0 VA: 0x5CDCFE0
	public ResourceID GetIceFestivalKnockDownCustomizeAnimResourceID() { }

	// RVA: 0x5CDD110 Offset: 0x5CDD110 VA: 0x5CDD110
	public void PlayKnockDownCustomizeEffect(ResourceID JKJFHAMGFIL) { }

	// RVA: 0x5CDD30C Offset: 0x5CDD30C VA: 0x5CDD30C
	public Player.MKEPIHCHMJF get_UGCPlayerState() { }

	// RVA: 0x5CDD36C Offset: 0x5CDD36C VA: 0x5CDD36C
	public void set_UGCPlayerState(Player.MKEPIHCHMJF JMBIHKHIHFF) { }

	// RVA: 0x5CDD3D4 Offset: 0x5CDD3D4 VA: 0x5CDD3D4 Slot: 397
	protected virtual void IKHIHBKDKEJ() { }

	// RVA: 0x5B3C22C Offset: 0x5B3C22C VA: 0x5B3C22C
	public void InitStatus(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5CDDAAC Offset: 0x5CDDAAC VA: 0x5CDDAAC
	private bool MEKKHDBGNOF(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5CDDD50 Offset: 0x5CDDD50 VA: 0x5CDDD50 Slot: 398
	public virtual void SwitchPhysXState(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA = 0) { }

	// RVA: 0x5CDE8D8 Offset: 0x5CDE8D8 VA: 0x5CDE8D8
	protected void OKKGNIOEMGA(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG, Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5B189F8 Offset: 0x5B189F8 VA: 0x5B189F8
	public void CheckAuxAimStatusChanged() { }

	// RVA: 0x5B445C8 Offset: 0x5B445C8 VA: 0x5B445C8
	private void COANOINMGKL(bool ELMNIDHCBOM) { }

	// RVA: 0x5CDEDF8 Offset: 0x5CDEDF8 VA: 0x5CDEDF8
	private void GFAIBKNKNNG(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG, Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5CDF250 Offset: 0x5CDF250 VA: 0x5CDF250 Slot: 399
	public virtual void SwitchPhysXPose(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5CDF2EC Offset: 0x5CDF2EC VA: 0x5CDF2EC
	public void ResumeFootPrintsByPlayerStatus() { }

	// RVA: 0x5CDF424 Offset: 0x5CDF424 VA: 0x5CDF424
	public void PauseFootPrintsByPlayerStatus() { }

	// RVA: 0x5CDF55C Offset: 0x5CDF55C VA: 0x5CDF55C Slot: 400
	public virtual IPetsPawnAnimPlayer GetPetsPawnAnimPlayer() { }

	// RVA: 0x5CDF5BC Offset: 0x5CDF5BC VA: 0x5CDF5BC
	public List<uint> get_StealthRestrictedSlots() { }

	// RVA: 0x5CDF7C4 Offset: 0x5CDF7C4 VA: 0x5CDF7C4
	public void SetStealth(bool OFHPDJDEDPB, FKBFKHAEDMB OGEFIEMPOKF) { }

	// RVA: 0x5B4A3CC Offset: 0x5B4A3CC VA: 0x5B4A3CC
	protected void FLOBGPJNGGL() { }

	// RVA: 0x5CDFE70 Offset: 0x5CDFE70 VA: 0x5CDFE70
	private void DFPEHADELIO() { }

	// RVA: 0x5CE027C Offset: 0x5CE027C VA: 0x5CE027C
	private void ENJHDIJBIEP() { }

	// RVA: 0x5CE0324 Offset: 0x5CE0324 VA: 0x5CE0324
	private void ADFADIBJIJN() { }

	// RVA: 0x5CE107C Offset: 0x5CE107C VA: 0x5CE107C
	private void OGDKCIFNFIB() { }

	// RVA: 0x5CE11B4 Offset: 0x5CE11B4 VA: 0x5CE11B4
	private void HJJKEBAAKCO() { }

	// RVA: 0x5CE0DE4 Offset: 0x5CE0DE4 VA: 0x5CE0DE4
	private bool JFNFHDLEPDD() { }

	// RVA: 0x5B1AF90 Offset: 0x5B1AF90 VA: 0x5B1AF90
	private void AJOEGIOACFJ(Transform HBCLCIILEIP, bool FPAHCIECCPN = false) { }

	// RVA: 0x5CE12EC Offset: 0x5CE12EC VA: 0x5CE12EC
	private void NMFNGMNCJCJ() { }

	// RVA: 0x5CE0B30 Offset: 0x5CE0B30 VA: 0x5CE0B30
	private void HOKMINIBHFD() { }

	// RVA: 0x5C227A8 Offset: 0x5C227A8 VA: 0x5C227A8
	private void GOFFKPMEMDH() { }

	// RVA: 0x5B2BF04 Offset: 0x5B2BF04 VA: 0x5B2BF04
	private void MOLGGMGOCOC() { }

	// RVA: 0x5B09FC8 Offset: 0x5B09FC8 VA: 0x5B09FC8
	public bool IsInStealth() { }

	// RVA: 0x5C3097C Offset: 0x5C3097C VA: 0x5C3097C Slot: 128
	public bool IsReallyInStealth() { }

	// RVA: 0x5BF04F0 Offset: 0x5BF04F0 VA: 0x5BF04F0
	public bool CanBeAimAssistByStealth() { }

	// RVA: 0x5CE152C Offset: 0x5CE152C VA: 0x5CE152C
	public bool IsReallyInStealthByUID(MJNDMCPKJPA HBMJGAOFGLB) { }

	// RVA: 0x5CE16A4 Offset: 0x5CE16A4 VA: 0x5CE16A4
	public void SendHighlightInStealth() { }

	// RVA: 0x5C2A340 Offset: 0x5C2A340 VA: 0x5C2A340
	public EJEADKJFAFG get_CurrentSuperEmoteStatus() { }

	// RVA: 0x5BE13E4 Offset: 0x5BE13E4 VA: 0x5BE13E4
	private bool BGOOALGAGOA() { }

	// RVA: 0x5CE189C Offset: 0x5CE189C VA: 0x5CE189C Slot: 401
	public virtual bool RequestPlayBooyahSuperEmote(uint BPEFAEBOLAE) { }

	// RVA: 0x5CE2F40 Offset: 0x5CE2F40 VA: 0x5CE2F40
	public void OnRequestPlayBooyahSuperEmoteRes(DGLEHNKHGAB EAGECFPGCCI) { }

	// RVA: 0x5CE32B4 Offset: 0x5CE32B4 VA: 0x5CE32B4
	private void BFPGKJABCPF(HMGPJFPFGNN MLEMDLEGAFG, uint BPEFAEBOLAE) { }

	// RVA: 0x5CE33EC Offset: 0x5CE33EC VA: 0x5CE33EC Slot: 402
	public virtual bool RequestPlaySuperEmote(uint BPEFAEBOLAE) { }

	// RVA: 0x5CE3550 Offset: 0x5CE3550 VA: 0x5CE3550
	public void OnRequestPlaySuperEmoteRes1P(DGLEHNKHGAB EAGECFPGCCI) { }

	// RVA: 0x5CE3DF0 Offset: 0x5CE3DF0 VA: 0x5CE3DF0
	public void OnRequestPlaySuperEmoteRes3P(DGLEHNKHGAB EAGECFPGCCI) { }

	// RVA: 0x5CE43AC Offset: 0x5CE43AC VA: 0x5CE43AC
	private bool JKAFGJDBIKN() { }

	// RVA: 0x5CE4A58 Offset: 0x5CE4A58 VA: 0x5CE4A58
	private static void AAJGNDDCJLH(HMGPJFPFGNN MLEMDLEGAFG) { }

	// RVA: 0x5CE4660 Offset: 0x5CE4660 VA: 0x5CE4660
	private void LDOMDPILLHF(HMGPJFPFGNN MLEMDLEGAFG, uint BPEFAEBOLAE) { }

	// RVA: 0x5CE50D8 Offset: 0x5CE50D8 VA: 0x5CE50D8 Slot: 403
	public virtual bool RequestPlaySuperEmoteInteractiveAnimation(uint BPEFAEBOLAE, Player IFGKCEHGDAA) { }

	// RVA: 0x5CE5464 Offset: 0x5CE5464 VA: 0x5CE5464
	private void OCICNHHMOGH(Player IFGKCEHGDAA, uint DEKJCDHOMCE) { }

	// RVA: 0x5CE5758 Offset: 0x5CE5758 VA: 0x5CE5758
	public void OnRequestPlaySuperEmoteInteractiveAnimationRes(DGLEHNKHGAB EAGECFPGCCI) { }

	// RVA: 0x5CE5C88 Offset: 0x5CE5C88 VA: 0x5CE5C88
	private void GMFFEHKPMGM(uint DEKJCDHOMCE, HMGPJFPFGNN MLEMDLEGAFG, HMGPJFPFGNN KDNMPMIDMML) { }

	// RVA: 0x5CE1BE8 Offset: 0x5CE1BE8 VA: 0x5CE1BE8
	public bool BeforePlaySuperEmoteCheck(bool KMJEINJDBMK = true) { }

	// RVA: 0x5B2A954 Offset: 0x5B2A954 VA: 0x5B2A954
	private void BLJLLKEKBLP() { }

	// RVA: 0x5CE1F78 Offset: 0x5CE1F78 VA: 0x5CE1F78
	private void ELOEMPMIDFB() { }

	// RVA: 0x5CE5FF8 Offset: 0x5CE5FF8 VA: 0x5CE5FF8
	public void StopSuperEmoteFakeLikeForRealLike() { }

	// RVA: 0x5CE6214 Offset: 0x5CE6214 VA: 0x5CE6214
	private void MMEGPLKKHIH() { }

	// RVA: 0x5CE60C0 Offset: 0x5CE60C0 VA: 0x5CE60C0
	private void DKEIFJFBLBA() { }

	// RVA: 0x5CE5F98 Offset: 0x5CE5F98 VA: 0x5CE5F98
	private void JPOOAKNKLOK() { }

	// RVA: 0x5CE631C Offset: 0x5CE631C VA: 0x5CE631C
	public void OnCabinWaitingEndClearSuperEmoteStatus(HashSet<ResourceID> IKKGEGEGDLN, HashSet<ResourceID> IJCJLLJKFBL) { }

	// RVA: 0x5CE779C Offset: 0x5CE779C VA: 0x5CE779C
	public void GetCameraViewPitchLimitsForFreeCamera(out float CLELPLDOFFI, out float CKLBMKNBBBJ) { }

	// RVA: 0x5CE7960 Offset: 0x5CE7960 VA: 0x5CE7960
	public Vector2 ConvertSuperEmoteTouchDeltaToRotationDelta(Vector2 DDFLEGMOAKN) { }

	// RVA: 0x5CE298C Offset: 0x5CE298C VA: 0x5CE298C
	private void PPFBLJMLMBD() { }

	// RVA: 0x5BE1744 Offset: 0x5BE1744 VA: 0x5BE1744
	private void FIHAPIDCLAF(uint BPEFAEBOLAE) { }

	// RVA: 0x5C5333C Offset: 0x5C5333C VA: 0x5C5333C
	private Quaternion LPBDBBGCDMD(Quaternion OKGMOEJNIAC) { }

	// RVA: 0x5CE7B18 Offset: 0x5CE7B18 VA: 0x5CE7B18
	public Transform GetSuperEmoteCameraReferenceTransform() { }

	// RVA: 0x5CE7BF4 Offset: 0x5CE7BF4 VA: 0x5CE7BF4
	public Animator GetSuperEmoteCameraAnimator() { }

	// RVA: 0x5CE7CD0 Offset: 0x5CE7CD0 VA: 0x5CE7CD0
	public void ResetUserControl() { }

	// RVA: 0x5CE3BE8 Offset: 0x5CE3BE8 VA: 0x5CE3BE8
	private void JDLBFAEAFFB() { }

	// RVA: 0x5CE2258 Offset: 0x5CE2258 VA: 0x5CE2258
	private void JBKJJEMACKB() { }

	// RVA: 0x5CE4F54 Offset: 0x5CE4F54 VA: 0x5CE4F54
	private void KMJDOGBBGIN() { }

	// RVA: 0x5CE7D4C Offset: 0x5CE7D4C VA: 0x5CE7D4C
	private void KDBEIJPHILJ() { }

	// RVA: 0x5CE8224 Offset: 0x5CE8224 VA: 0x5CE8224
	private void FBLGFOFBLKN() { }

	// RVA: 0x5CE2408 Offset: 0x5CE2408 VA: 0x5CE2408
	private void LHLGHBFLKJN() { }

	// RVA: 0x5B2AAA0 Offset: 0x5B2AAA0 VA: 0x5B2AAA0
	private void PKMMKHONLGC() { }

	// RVA: 0x5CE4C0C Offset: 0x5CE4C0C VA: 0x5CE4C0C
	private void IHLAPDCIFDJ() { }

	// RVA: 0x5B2D91C Offset: 0x5B2D91C VA: 0x5B2D91C
	public void ClearSuperEmoteSound3P() { }

	// RVA: 0x5CE3A70 Offset: 0x5CE3A70 VA: 0x5CE3A70
	private void NFEGPCNPFNO(uint COHHGJLOJBF = 0, uint MCDPKMKIMGO = 0, uint HIDKNOFNEMJ = 0) { }

	// RVA: 0x5B0330C Offset: 0x5B0330C VA: 0x5B0330C
	public bool get_IsSwimming() { }

	// RVA: 0x5BB3BF0 Offset: 0x5BB3BF0 VA: 0x5BB3BF0
	public bool get_CantSwimmingFire() { }

	// RVA: 0x5C95968 Offset: 0x5C95968 VA: 0x5C95968
	private bool HMMAHOPEHDB() { }

	// RVA: 0x5B51E60 Offset: 0x5B51E60 VA: 0x5B51E60
	public bool get_IsSwimDash() { }

	// RVA: 0x5CE8578 Offset: 0x5CE8578 VA: 0x5CE8578
	private bool ALGAGEOGELD() { }

	// RVA: 0x5B4512C Offset: 0x5B4512C VA: 0x5B4512C
	public bool get_IsSwimSurf() { }

	// RVA: 0x5CE85D8 Offset: 0x5CE85D8 VA: 0x5CE85D8
	private bool FEPEPJAIAGH() { }

	// RVA: 0x5B451B0 Offset: 0x5B451B0 VA: 0x5B451B0
	public bool get_IsSwimSurfDash() { }

	// RVA: 0x5B0F5D4 Offset: 0x5B0F5D4 VA: 0x5B0F5D4
	public bool get_CantSwimmingUsePED() { }

	[CompilerGenerated]
	// RVA: 0x5CE8638 Offset: 0x5CE8638 VA: 0x5CE8638
	public uint get_WaterNoSwimForceSyncTickCount() { }

	[CompilerGenerated]
	// RVA: 0x5CE8640 Offset: 0x5CE8640 VA: 0x5CE8640
	public void set_WaterNoSwimForceSyncTickCount(uint JMBIHKHIHFF) { }

	// RVA: 0x5CE8648 Offset: 0x5CE8648 VA: 0x5CE8648 Slot: 404
	public virtual bool RequestStartSwimmingSurfing() { }

	// RVA: 0x5CE86C8 Offset: 0x5CE86C8 VA: 0x5CE86C8 Slot: 405
	public virtual bool RequestStartSwimmingSurfDash() { }

	// RVA: 0x5CE8748 Offset: 0x5CE8748 VA: 0x5CE8748 Slot: 406
	public virtual bool RequestStopSwimmingSurfing(bool LEKNPFJKGNH = false) { }

	// RVA: 0x5CE87E4 Offset: 0x5CE87E4 VA: 0x5CE87E4 Slot: 407
	public virtual bool RequestStartSwimming() { }

	// RVA: 0x5CE8B28 Offset: 0x5CE8B28 VA: 0x5CE8B28 Slot: 408
	public virtual bool RequestStopSwimming() { }

	// RVA: 0x5C68868 Offset: 0x5C68868 VA: 0x5C68868
	public HMGPJFPFGNN get_ParachuteFollowTargetID() { }

	// RVA: 0x5CE8CB4 Offset: 0x5CE8CB4 VA: 0x5CE8CB4
	public byte get_TeamParachuteIndex() { }

	// RVA: 0x5BABE48 Offset: 0x5BABE48 VA: 0x5BABE48
	public OAMOOFPNMCH get_CurParachuteMode() { }

	// RVA: 0x5C07FB0 Offset: 0x5C07FB0 VA: 0x5C07FB0
	public bool get_IsNotFollowParachuteMode() { }

	// RVA: 0x5CE8D10 Offset: 0x5CE8D10 VA: 0x5CE8D10
	public Transform get_ParachutingRootTF() { }

	[IDTag(0)]
	// RVA: 0x5CE8EEC Offset: 0x5CE8EEC VA: 0x5CE8EEC
	public void InitTeamParachuteInfo(object MHOINGDMEHF) { }

	[IDTag(1)]
	// RVA: 0x5CE9C84 Offset: 0x5CE9C84 VA: 0x5CE9C84
	public void InitTeamParachuteInfo(byte KPOPBJOJPNH, uint GIEHEJHPHIE, uint LOJBMMKPGGK) { }

	// RVA: 0x5CE9D8C Offset: 0x5CE9D8C VA: 0x5CE9D8C Slot: 409
	protected virtual void NLJPAPIANHC() { }

	// RVA: 0x5CE9DE0 Offset: 0x5CE9DE0 VA: 0x5CE9DE0
	private void MPHMPJFMGNJ(uint IFKJCGOMLAD, uint DGIKEAOMKDK) { }

	// RVA: 0x5CEA0F0 Offset: 0x5CEA0F0 VA: 0x5CEA0F0
	private void LJDHOAFJIEA() { }

	// RVA: 0x5CEA998 Offset: 0x5CEA998 VA: 0x5CEA998
	private void EJDPMJACKLB(bool NAHOGEDDFIK = true) { }

	// RVA: 0x5CEB378 Offset: 0x5CEB378 VA: 0x5CEB378
	private void HGPHHDCFNOI(OAMOOFPNMCH GDEBNELPPMG, HMGPJFPFGNN INLEECFACLI) { }

	// RVA: 0x5CEBC08 Offset: 0x5CEBC08 VA: 0x5CEBC08
	private void JEKGPLPLCGH(OAMOOFPNMCH GDEBNELPPMG, HMGPJFPFGNN INLEECFACLI) { }

	// RVA: 0x5CEB1B4 Offset: 0x5CEB1B4 VA: 0x5CEB1B4
	private void NMCAOPJLOOP(bool HOGLMFENAOM) { }

	// RVA: 0x5CEC5FC Offset: 0x5CEC5FC VA: 0x5CEC5FC
	public bool IsRestoreOnBoardAfterLeaveTeamFlight() { }

	// RVA: 0x5CEC658 Offset: 0x5CEC658 VA: 0x5CEC658
	private bool GFFGJEFFDLB() { }

	// RVA: 0x5CEC7E0 Offset: 0x5CEC7E0 VA: 0x5CEC7E0
	private void DLAGAIEDHCB() { }

	// RVA: 0x5CEC9A4 Offset: 0x5CEC9A4 VA: 0x5CEC9A4
	public void SetOnBoardDefaultSkyDivingPresentation() { }

	// RVA: 0x5CECB40 Offset: 0x5CECB40 VA: 0x5CECB40
	public void RestoreFrameTeamFlightOnBoardAnim() { }

	// RVA: 0x5CECD14 Offset: 0x5CECD14 VA: 0x5CECD14
	private void HODNHBGMIFJ() { }

	// RVA: 0x5BAA548 Offset: 0x5BAA548 VA: 0x5BAA548
	public void TryRebindTeamParachuteAfterTeamFlightExit() { }

	// RVA: 0x5CECE94 Offset: 0x5CECE94 VA: 0x5CECE94
	public void ResetTeamParachuteFollowSimState(string MKAGLAHMEAL) { }

	// RVA: 0x5CEBE60 Offset: 0x5CEBE60 VA: 0x5CEBE60
	private void KHBAMOFLDLP() { }

	// RVA: 0x5CEB600 Offset: 0x5CEB600 VA: 0x5CEB600
	private void BJNIBFGCFBG() { }

	// RVA: 0x5CED0B4 Offset: 0x5CED0B4 VA: 0x5CED0B4
	private void PDIONPOLHKK() { }

	// RVA: 0x5B2ACD4 Offset: 0x5B2ACD4 VA: 0x5B2ACD4
	private void HMBLKNKIPKF() { }

	// RVA: 0x5BAA30C Offset: 0x5BAA30C VA: 0x5BAA30C
	private void IANLHCIHPGF() { }

	// RVA: 0x5CED34C Offset: 0x5CED34C VA: 0x5CED34C Slot: 410
	protected virtual bool CIDMLOKMLCP() { }

	// RVA: 0x5CED3A0 Offset: 0x5CED3A0 VA: 0x5CED3A0
	private bool EJHLCHODLDF(byte MCDHPIFBKMK) { }

	// RVA: 0x5CED4F0 Offset: 0x5CED4F0 VA: 0x5CED4F0 Slot: 411
	protected virtual bool GJAFMEBFIPA() { }

	[IDTag(1)]
	// RVA: 0x5CED584 Offset: 0x5CED584 VA: 0x5CED584
	private bool PKNLGONDJND() { }

	[IDTag(0)]
	// RVA: 0x5CED678 Offset: 0x5CED678 VA: 0x5CED678
	protected bool PKNLGONDJND(Vector3 DDJNJHKNOED) { }

	// RVA: 0x5CED7E4 Offset: 0x5CED7E4 VA: 0x5CED7E4
	private void MPBPOGHBFKO() { }

	// RVA: 0x5CEDBC8 Offset: 0x5CEDBC8 VA: 0x5CEDBC8
	public bool IsSharedTeamFlightState() { }

	// RVA: 0x5C982B4 Offset: 0x5C982B4 VA: 0x5C982B4
	public bool HasSharedTeamFlightRelation() { }

	// RVA: 0x5CEDC2C Offset: 0x5CEDC2C VA: 0x5CEDC2C
	public bool HasPersonalTeamFlightPresentation() { }

	// RVA: 0x5B37F94 Offset: 0x5B37F94 VA: 0x5B37F94
	public bool IsTeamFlightPresentationActive() { }

	// RVA: 0x5CEDCA0 Offset: 0x5CEDCA0 VA: 0x5CEDCA0
	private bool IDGNIGOJFAM() { }

	// RVA: 0x5CEDE08 Offset: 0x5CEDE08 VA: 0x5CEDE08
	private void PEPEOHAFHFL() { }

	// RVA: 0x5CEE24C Offset: 0x5CEE24C VA: 0x5CEE24C
	private void LNCJBPCDDIC() { }

	// RVA: 0x5CE996C Offset: 0x5CE996C VA: 0x5CE996C
	private void NOBMLLINPBE(INDIHBDAAGN IMKNIGAOPOK) { }

	// RVA: 0x5CEE2AC Offset: 0x5CEE2AC VA: 0x5CEE2AC
	private bool NJNFMKNPJCO(INDIHBDAAGN IMKNIGAOPOK) { }

	// RVA: 0x5CEE33C Offset: 0x5CEE33C VA: 0x5CEE33C
	private bool NJECDOABCKL() { }

	// RVA: 0x5CEE3B4 Offset: 0x5CEE3B4 VA: 0x5CEE3B4
	private bool BNPELFPHLNP(INDIHBDAAGN IMKNIGAOPOK) { }

	// RVA: 0x5CE9308 Offset: 0x5CE9308 VA: 0x5CE9308
	private bool GMHOCJNANNF(INDIHBDAAGN IMKNIGAOPOK) { }

	// RVA: 0x5CEE4C0 Offset: 0x5CEE4C0 VA: 0x5CEE4C0
	protected void OMEEELLHCBG(INDIHBDAAGN IMKNIGAOPOK) { }

	// RVA: 0x5CEE884 Offset: 0x5CEE884 VA: 0x5CEE884
	private void GDGEAKGEMIK() { }

	// RVA: 0x5CEEB28 Offset: 0x5CEEB28 VA: 0x5CEEB28
	private void BDJHEPPMLKD(HMGPJFPFGNN EEIBMMCBICO) { }

	// RVA: 0x5BAB8B4 Offset: 0x5BAB8B4 VA: 0x5BAB8B4
	private void ENOFDFFOEHB() { }

	// RVA: 0x5CEECEC Offset: 0x5CEECEC VA: 0x5CEECEC
	public void SetTeamFlight(uint LOJBMMKPGGK, byte HKFDKOHDDEG, uint IFKJCGOMLAD = 0, uint DGIKEAOMKDK = 0, bool BOEALMJNCPL = false) { }

	// RVA: 0x5B2F848 Offset: 0x5B2F848 VA: 0x5B2F848
	private void LOFKECHBCGF() { }

	// RVA: 0x5CEFFF8 Offset: 0x5CEFFF8 VA: 0x5CEFFF8
	private void JJJPBBODLII() { }

	// RVA: 0x5CE9810 Offset: 0x5CE9810 VA: 0x5CE9810
	public void SetTeamParachuteLeaderID(HMGPJFPFGNN GIEHEJHPHIE) { }

	// RVA: 0x5CF00BC Offset: 0x5CF00BC VA: 0x5CF00BC
	private void PGFIFFHCPCB(HMGPJFPFGNN INLEECFACLI) { }

	// RVA: 0x5CF0D58 Offset: 0x5CF0D58 VA: 0x5CF0D58
	public void OnBecomeFree() { }

	// RVA: 0x5CF103C Offset: 0x5CF103C VA: 0x5CF103C
	public void OnBecomeLeader() { }

	// RVA: 0x5CF12B4 Offset: 0x5CF12B4 VA: 0x5CF12B4
	public void OnBecomeFollower() { }

	// RVA: 0x5C96818 Offset: 0x5C96818 VA: 0x5C96818
	private void CPPOLMHJAED(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5CF1654 Offset: 0x5CF1654 VA: 0x5CF1654
	private bool OKKANMFKMON() { }

	// RVA: 0x5CF1778 Offset: 0x5CF1778 VA: 0x5CF1778
	private bool BOGMNEPGPPK(Vector3 KIEMACCNKFO, Vector3 MGKHONPDKDN) { }

	// RVA: 0x5CF0F94 Offset: 0x5CF0F94 VA: 0x5CF0F94
	private void ONLIEPFNHHE() { }

	// RVA: 0x5CF1AE8 Offset: 0x5CF1AE8 VA: 0x5CF1AE8
	public void OnRequestTeamParachuteLeader(uint FOJGBPIKPAM) { }

	// RVA: 0x5C97190 Offset: 0x5C97190 VA: 0x5C97190
	public bool get_IsPlayerCanJumpIfOnBoard() { }

	// RVA: 0x5CF19D0 Offset: 0x5CF19D0 VA: 0x5CF19D0
	public void ClientForceBecomeFreeMode() { }

	// RVA: 0x5CF1CE4 Offset: 0x5CF1CE4 VA: 0x5CF1CE4
	public void ResetClientTeamParachuteState() { }

	// RVA: 0x5CF1BB8 Offset: 0x5CF1BB8 VA: 0x5CF1BB8
	public void NotifyServerParachuteFree(bool DHGHIHHDGGK = false) { }

	// RVA: 0x5CF1D60 Offset: 0x5CF1D60 VA: 0x5CF1D60
	public void NotifyServerTransferLeader(HMGPJFPFGNN GIEHEJHPHIE) { }

	// RVA: 0x5CF1F84 Offset: 0x5CF1F84 VA: 0x5CF1F84
	public void NotifyServerFollowLeader() { }

	// RVA: 0x5CF212C Offset: 0x5CF212C VA: 0x5CF212C
	public void OnServerTransferLeaderFail() { }

	// RVA: 0x5CF21F8 Offset: 0x5CF21F8 VA: 0x5CF21F8
	public void OnServerFollowLeaderFail() { }

	// RVA: 0x5BACE68 Offset: 0x5BACE68 VA: 0x5BACE68
	public void ShowParachuteActionBtn() { }

	// RVA: 0x5BA65B0 Offset: 0x5BA65B0 VA: 0x5BA65B0
	public bool IsFollowTeamFlight() { }

	// RVA: 0x5CF2394 Offset: 0x5CF2394 VA: 0x5CF2394
	public bool TryGetTeamFlightMapForward(out Vector3 NDGLAHAGMGE) { }

	// RVA: 0x5BAC5B8 Offset: 0x5BAC5B8 VA: 0x5BAC5B8
	public void ResetTeamFlightAnim() { }

	// RVA: 0x5CF2590 Offset: 0x5CF2590 VA: 0x5CF2590
	public AnimationID GetTeamFlightAnim() { }

	// RVA: 0x5B37618 Offset: 0x5B37618 VA: 0x5B37618
	public uint GetTeamFlightId() { }

	// RVA: 0x5CF2788 Offset: 0x5CF2788 VA: 0x5CF2788
	public uint GetSharedTeamFlightId() { }

	// RVA: 0x5CF27E0 Offset: 0x5CF27E0 VA: 0x5CF27E0
	public bool IsSingleTeamFlight() { }

	// RVA: 0x5CF287C Offset: 0x5CF287C VA: 0x5CF287C
	public PreviewTeamFlightView GetPersonalTeamFlight() { }

	// RVA: 0x5CF28D4 Offset: 0x5CF28D4 VA: 0x5CF28D4
	public void SetTeamFlightOwner(uint NDPMINADMGC) { }

	// RVA: 0x5CF2950 Offset: 0x5CF2950 VA: 0x5CF2950
	public void MarkTeamFlightOffBoardWorldPositionForBind(Vector3 CABHIFKGMCO) { }

	// RVA: 0x5CF29F4 Offset: 0x5CF29F4 VA: 0x5CF29F4
	public bool TryConsumeTeamFlightOffBoardWorldPositionForBind(out Vector3 CABHIFKGMCO) { }

	// RVA: 0x5CE94D4 Offset: 0x5CE94D4 VA: 0x5CE94D4
	public void SetTeamFlightSeatIndex(uint KPEGLIGKHDC, bool EFCCKHOFGBA = true) { }

	// RVA: 0x5BA6608 Offset: 0x5BA6608 VA: 0x5BA6608
	public int GetTeamFlightSeatIndex() { }

	// RVA: 0x5CF2C0C Offset: 0x5CF2C0C VA: 0x5CF2C0C
	public int GetSharedTeamFlightSeatIndex() { }

	// RVA: 0x5CF2CE4 Offset: 0x5CF2CE4 VA: 0x5CF2CE4
	public void RequestGetOffTeamFlight() { }

	// RVA: 0x5CF2DD8 Offset: 0x5CF2DD8 VA: 0x5CF2DD8
	public bool IsTeamFlightOwner() { }

	// RVA: 0x5B352E0 Offset: 0x5B352E0 VA: 0x5B352E0
	public bool IsTeamFlightDriver() { }

	// RVA: 0x5CF2F14 Offset: 0x5CF2F14 VA: 0x5CF2F14
	public Player GetTeamFlightOwner() { }

	// RVA: 0x5BAC05C Offset: 0x5BAC05C VA: 0x5BAC05C
	public void EquipTeamFlight(bool EEGIJCGIOCA = false) { }

	// RVA: 0x5BA64DC Offset: 0x5BA64DC VA: 0x5BA64DC
	public bool IsMultiSeatTeamFlightMove() { }

	// RVA: 0x5CEB584 Offset: 0x5CEB584 VA: 0x5CEB584
	private bool MDMGMICBICO() { }

	// RVA: 0x5BA4184 Offset: 0x5BA4184 VA: 0x5BA4184
	public bool TrySyncTeamFlightMoveAnimFromView() { }

	// RVA: 0x5CF387C Offset: 0x5CF387C VA: 0x5CF387C
	private void OPNMNLEPEFD(string MKAGLAHMEAL) { }

	// RVA: 0x5CF3BDC Offset: 0x5CF3BDC VA: 0x5CF3BDC
	private bool DMNBDAOLOPN(float ECKKHIAFHOO, float JLOEJDIKKGO) { }

	// RVA: 0x5CF4330 Offset: 0x5CF4330 VA: 0x5CF4330
	private void MGPEADKJCJB(AnimationID JPICNBIKLEM, float JLOEJDIKKGO) { }

	// RVA: 0x5CF4768 Offset: 0x5CF4768 VA: 0x5CF4768
	private static bool DDECBJGGPKO(float JLOEJDIKKGO) { }

	// RVA: 0x5CF46AC Offset: 0x5CF46AC VA: 0x5CF46AC
	private static float HBBGHNFJGCM(float JLOEJDIKKGO) { }

	// RVA: 0x5CF4260 Offset: 0x5CF4260 VA: 0x5CF4260
	private static float NGGOKPODFNG(float JLOEJDIKKGO) { }

	// RVA: 0x5CF3448 Offset: 0x5CF3448 VA: 0x5CF3448
	private void NBCDALOPFEG() { }

	// RVA: 0x5CEAAD4 Offset: 0x5CEAAD4 VA: 0x5CEAAD4
	public bool HasTeamFlightAnimController() { }

	// RVA: 0x5CECFA4 Offset: 0x5CECFA4 VA: 0x5CECFA4
	public bool IsRealTeamFlight() { }

	// RVA: 0x5B4503C Offset: 0x5B4503C VA: 0x5B4503C
	public void UnEquipTeamFlight() { }

	// RVA: 0x5CF47C4 Offset: 0x5CF47C4 VA: 0x5CF47C4
	private bool PJPKNALMCCJ() { }

	// RVA: 0x5CEB078 Offset: 0x5CEB078 VA: 0x5CEB078
	private bool EDDENKLAPIA() { }

	// RVA: 0x5CEAB88 Offset: 0x5CEAB88 VA: 0x5CEAB88
	private void OOOHMAIPMMD() { }

	// RVA: 0x5CF4A64 Offset: 0x5CF4A64 VA: 0x5CF4A64
	private bool LKEPLHIBPJM() { }

	// RVA: 0x5CEF9B4 Offset: 0x5CEF9B4 VA: 0x5CEF9B4
	private bool KILEJLEJDOJ() { }

	// RVA: 0x5CEFA48 Offset: 0x5CEFA48 VA: 0x5CEFA48
	private void HKOOIDMHKDM(bool IAMENMONCDO, string MKAGLAHMEAL) { }

	// RVA: 0x5CEC330 Offset: 0x5CEC330 VA: 0x5CEC330
	private void MEIAODCGHLN(bool HOGLMFENAOM) { }

	// RVA: 0x5BA88E8 Offset: 0x5BA88E8 VA: 0x5BA88E8
	public void SetParent(Transform DMNLKHIKMBH) { }

	// RVA: 0x5BAE394 Offset: 0x5BAE394 VA: 0x5BAE394
	public void ReInitTeamFlight(bool LIFFCLBJANM = false) { }

	// RVA: 0x5CF4B68 Offset: 0x5CF4B68 VA: 0x5CF4B68
	public void ExitTeamflightUnfollowPlayer(bool AOBIPGKFBAC) { }

	// RVA: 0x5CB1F80 Offset: 0x5CB1F80 VA: 0x5CB1F80
	private void BFFDNMDPKNN() { }

	// RVA: 0x5CB22F4 Offset: 0x5CB22F4 VA: 0x5CB22F4
	public void UpdateTokenGunProgressUI(uint EOMNLFOGJEC) { }

	// RVA: 0x5B2E4A0 Offset: 0x5B2E4A0 VA: 0x5B2E4A0
	private void LDEMFKJEHMJ() { }

	// RVA: 0x5CF4F80 Offset: 0x5CF4F80 VA: 0x5CF4F80
	public void PlayTokenGunGrantExplodeVFX() { }

	// RVA: 0x5BEF708 Offset: 0x5BEF708 VA: 0x5BEF708
	public MPMNEEGFDPD get_TransformPawn() { }

	// RVA: 0x5CF50B4 Offset: 0x5CF50B4 VA: 0x5CF50B4 Slot: 412
	public virtual void RequestTransform(ResourceID DIINECFGLLP, GameObject APDNDLCPIGF) { }

	[IDTag(1)]
	// RVA: 0x5CF5138 Offset: 0x5CF5138 VA: 0x5CF5138
	public void EnterTransform(ResourceID DIINECFGLLP, GameObject APDNDLCPIGF) { }

	[IDTag(0)]
	// RVA: 0x5CF52C0 Offset: 0x5CF52C0 VA: 0x5CF52C0
	public void EnterTransform(GameObject LJKOKKODPDG) { }

	// RVA: 0x5CF5654 Offset: 0x5CF5654 VA: 0x5CF5654 Slot: 413
	protected virtual void ANONGIFGINO(MPMNEEGFDPD CPMMJMGNNDF) { }

	// RVA: 0x5CF57F8 Offset: 0x5CF57F8 VA: 0x5CF57F8 Slot: 414
	protected virtual void OHMGJHBJDLC(MPMNEEGFDPD CPMMJMGNNDF) { }

	// RVA: 0x5CF585C Offset: 0x5CF585C VA: 0x5CF585C Slot: 415
	public virtual void RequestExitTransform() { }

	// RVA: 0x5CF58BC Offset: 0x5CF58BC VA: 0x5CF58BC
	public void ExitTransform() { }

	// RVA: 0x5CF5A1C Offset: 0x5CF5A1C VA: 0x5CF5A1C Slot: 416
	protected virtual void EBKPGFAGFNP() { }

	// RVA: 0x5CF55C4 Offset: 0x5CF55C4 VA: 0x5CF55C4
	public void SetOrgModelVisible(bool CAPDFCKBDLH) { }

	// RVA: 0x5CF5A78 Offset: 0x5CF5A78 VA: 0x5CF5A78
	public void UpdateTransparency(float JGPEBEGNBGC) { }

	// RVA: 0x5CF64A0 Offset: 0x5CF64A0 VA: 0x5CF64A0
	private Material KHHEBOLGKHN() { }

	// RVA: 0x5CF6304 Offset: 0x5CF6304 VA: 0x5CF6304
	private void INIIPGGEJGD(bool KKLPFGGLKFG) { }

	// RVA: 0x5CF68FC Offset: 0x5CF68FC VA: 0x5CF68FC
	private string BHNMGPAFHKE(string AJMECPJJKMB) { }

	// RVA: 0x5CF69F8 Offset: 0x5CF69F8 VA: 0x5CF69F8
	private string MEOMPDLPDIM(string AJMECPJJKMB) { }

	// RVA: 0x5CF665C Offset: 0x5CF665C VA: 0x5CF665C
	private void HIEADGILMHN(float CDEOGLHBDLJ) { }

	// RVA: 0x5CF6738 Offset: 0x5CF6738 VA: 0x5CF6738
	private void CFCEBBNDIDM() { }

	// RVA: 0x5CF6B40 Offset: 0x5CF6B40 VA: 0x5CF6B40
	public void ClearTransprancy() { }

	[CompilerGenerated]
	// RVA: 0x5CF6C24 Offset: 0x5CF6C24 VA: 0x5CF6C24
	public float get_LastAstrolGateTeleportTime() { }

	[CompilerGenerated]
	// RVA: 0x5CF6C2C Offset: 0x5CF6C2C VA: 0x5CF6C2C
	public void set_LastAstrolGateTeleportTime(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5CF6C34 Offset: 0x5CF6C34 VA: 0x5CF6C34
	public uint get_AstrolGateTeleportCount() { }

	[CompilerGenerated]
	// RVA: 0x5CF6C3C Offset: 0x5CF6C3C VA: 0x5CF6C3C
	public void set_AstrolGateTeleportCount(uint JMBIHKHIHFF) { }

	// RVA: 0x5B5B8B0 Offset: 0x5B5B8B0 VA: 0x5B5B8B0
	private void JGMENBNFEGH(Collider IOKLCGOOKLO) { }

	// RVA: 0x5B69AAC Offset: 0x5B69AAC VA: 0x5B69AAC
	private void IAOHONGEBBL() { }

	// RVA: 0x5B5B3FC Offset: 0x5B5B3FC VA: 0x5B5B3FC
	public bool CheckCanOpenTreasureHuntUnderTreasury(Collider IOKLCGOOKLO) { }

	// RVA: 0x5CF6C44 Offset: 0x5CF6C44 VA: 0x5CF6C44
	public uint get_TreasurehuntUnderTreasuryId() { }

	// RVA: 0x5CF6C9C Offset: 0x5CF6C9C VA: 0x5CF6C9C
	public void OpenTreasureHunt(EPreparationTimerType NFGODEOKJDM, uint MGLNGCPFCNP) { }

	// RVA: 0x5B2DB00 Offset: 0x5B2DB00 VA: 0x5B2DB00
	public void StopOpenTreasureHuntTask(bool JEGJJCPKJEK) { }

	// RVA: 0x5CF6F64 Offset: 0x5CF6F64 VA: 0x5CF6F64
	public void StopOpenTreasureHuntTaskByCancel(uint MGLNGCPFCNP) { }

	// RVA: 0x5CF6FF8 Offset: 0x5CF6FF8 VA: 0x5CF6FF8
	private bool CMGKGDGCEAE(EPreparationTimerType NFGODEOKJDM, uint MGLNGCPFCNP, uint NNGFFGLGNFF) { }

	[IteratorStateMachine]
	// RVA: 0x5CF6E80 Offset: 0x5CF6E80 VA: 0x5CF6E80
	private IEnumerator AAJKCEIPEAI(EPreparationTimerType NFGODEOKJDM, uint MGLNGCPFCNP, uint NNGFFGLGNFF) { }

	// RVA: 0x5CF72F8 Offset: 0x5CF72F8 VA: 0x5CF72F8
	public void ShowAstrolGateTeleportUIFX(ResourceID MPAFDDHBBPP) { }

	// RVA: 0x5C01F20 Offset: 0x5C01F20 VA: 0x5C01F20
	public void OnTreasureHuntDoCacheAfterPlayerJoin() { }

	// RVA: 0x5CF7438 Offset: 0x5CF7438 VA: 0x5CF7438
	public void RefreshUGCWeaponSound(int MMFKBJDMOJB, string DDFJEBKKFDF, bool IDPNDALKKAL = false, LLKBKJNHFAO KJEPKDBFGMB) { }

	// RVA: 0x5CF8074 Offset: 0x5CF8074 VA: 0x5CF8074
	public bool TryPlayUGCWeaponSound(int MMFKBJDMOJB, string DDFJEBKKFDF, float MPILFDEDJMJ, bool IDPNDALKKAL = false, LLKBKJNHFAO KJEPKDBFGMB) { }

	// RVA: 0x5B9B8C0 Offset: 0x5B9B8C0 VA: 0x5B9B8C0
	public void StopUGCWeaponLoopSound(int MMFKBJDMOJB, LLKBKJNHFAO KJEPKDBFGMB) { }

	// RVA: 0x5CF770C Offset: 0x5CF770C VA: 0x5CF770C
	private void OFHAIGDCHLN(Player.CNMAFBMHCEE JJENEIGENNF) { }

	// RVA: 0x5CF7BB0 Offset: 0x5CF7BB0 VA: 0x5CF7BB0
	private bool LDJCLKJOMKK(int MMFKBJDMOJB, Player.CNMAFBMHCEE JJENEIGENNF) { }

	// RVA: 0x5CF8760 Offset: 0x5CF8760 VA: 0x5CF8760
	private void PPIMJEMHONP(int MMFKBJDMOJB, Player.CNMAFBMHCEE JJENEIGENNF, UGCGameObjectManager BKNJIHFDGGI) { }

	// RVA: 0x5CF84C8 Offset: 0x5CF84C8 VA: 0x5CF84C8
	private void BDBLNODFGBD(int MMFKBJDMOJB, GameObject NFCGLCAAPME) { }

	// RVA: 0x5CF7938 Offset: 0x5CF7938 VA: 0x5CF7938
	private void EGFPJPIKKAC(Player.CNMAFBMHCEE JJENEIGENNF) { }

	// RVA: 0x5B2F028 Offset: 0x5B2F028 VA: 0x5B2F028
	private void MLKFFNHBDGI() { }

	[CompilerGenerated]
	// RVA: 0x5CF88F4 Offset: 0x5CF88F4 VA: 0x5CF88F4
	public UGCCustomPlayer get_BindedCustomPlayer() { }

	[CompilerGenerated]
	// RVA: 0x5CF88FC Offset: 0x5CF88FC VA: 0x5CF88FC
	public void set_BindedCustomPlayer(UGCCustomPlayer JMBIHKHIHFF) { }

	// RVA: 0x5B6CFD8 Offset: 0x5B6CFD8 VA: 0x5B6CFD8
	public bool IsUGCMorphed() { }

	// RVA: 0x5B3D43C Offset: 0x5B3D43C VA: 0x5B3D43C
	public bool IsUGCHideShadow() { }

	// RVA: 0x5CF890C Offset: 0x5CF890C VA: 0x5CF890C
	public void SetUGCFPSCameraSpecialState(bool EPHJNFKDJEA) { }

	[CompilerGenerated]
	// RVA: 0x5CF8970 Offset: 0x5CF8970 VA: 0x5CF8970
	public bool get_IsUGCKeepForwardAsAim() { }

	[CompilerGenerated]
	// RVA: 0x5CF897C Offset: 0x5CF897C VA: 0x5CF897C
	public void set_IsUGCKeepForwardAsAim(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5CF8988 Offset: 0x5CF8988 VA: 0x5CF8988
	public bool get_IsUGCKeepTwoSideForward() { }

	[CompilerGenerated]
	// RVA: 0x5CF8994 Offset: 0x5CF8994 VA: 0x5CF8994
	public void set_IsUGCKeepTwoSideForward(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5CF89A0 Offset: 0x5CF89A0 VA: 0x5CF89A0
	public bool get_IsUGCAllDirAnim() { }

	[CompilerGenerated]
	// RVA: 0x5CF89AC Offset: 0x5CF89AC VA: 0x5CF89AC
	public void set_IsUGCAllDirAnim(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5CF89B8 Offset: 0x5CF89B8 VA: 0x5CF89B8
	public bool get_IsUGCDisableFastRun() { }

	[CompilerGenerated]
	// RVA: 0x5CF89C4 Offset: 0x5CF89C4 VA: 0x5CF89C4
	public void set_IsUGCDisableFastRun(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5CF89D0 Offset: 0x5CF89D0 VA: 0x5CF89D0
	public bool get_IsUGCDisableSighting() { }

	[CompilerGenerated]
	// RVA: 0x5CF89DC Offset: 0x5CF89DC VA: 0x5CF89DC
	public void set_IsUGCDisableSighting(bool JMBIHKHIHFF) { }

	// RVA: 0x5CF89E8 Offset: 0x5CF89E8 VA: 0x5CF89E8
	private bool JBBGPDCEPGM(Collider PKINKLNLCAM) { }

	// RVA: 0x5CF8BC4 Offset: 0x5CF8BC4 VA: 0x5CF8BC4 Slot: 417
	protected virtual void BFPDPLDLKED(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5CF8C34 Offset: 0x5CF8C34 VA: 0x5CF8C34 Slot: 418
	public virtual UGCCameraConfigRepItem get_CurrentCameraConfig() { }

	// RVA: 0x5CF8C8C Offset: 0x5CF8C8C VA: 0x5CF8C8C Slot: 419
	protected virtual void JPOLDDCOOOG(UGCCameraConfigRepItem JMBIHKHIHFF) { }

	// RVA: 0x5CF8CF0 Offset: 0x5CF8CF0 VA: 0x5CF8CF0 Slot: 420
	public virtual UGCBasicCameraEntity get_CurrentUGCCamera() { }

	// RVA: 0x5CF8D48 Offset: 0x5CF8D48 VA: 0x5CF8D48 Slot: 421
	protected virtual void GKFENCGOAEH(UGCBasicCameraEntity JMBIHKHIHFF) { }

	// RVA: 0x5CF8DAC Offset: 0x5CF8DAC VA: 0x5CF8DAC Slot: 422
	public virtual int get_UGCFactionIndex() { }

	// RVA: 0x5CF8E04 Offset: 0x5CF8E04 VA: 0x5CF8E04 Slot: 423
	public virtual UGCFactionRepItem get_UGCFactionEntity() { }

	// RVA: 0x5CF8E5C Offset: 0x5CF8E5C VA: 0x5CF8E5C Slot: 424
	protected virtual void ENEGOLFKOHH(UGCFactionRepItem JMBIHKHIHFF) { }

	// RVA: 0x5CF8EC0 Offset: 0x5CF8EC0 VA: 0x5CF8EC0 Slot: 425
	public virtual UGCTeamRepItem get_UGCTeamEntity() { }

	// RVA: 0x5CF8F18 Offset: 0x5CF8F18 VA: 0x5CF8F18 Slot: 426
	protected virtual void GHMHLCGDJII(UGCTeamRepItem JMBIHKHIHFF) { }

	// RVA: 0x5CF8F7C Offset: 0x5CF8F7C VA: 0x5CF8F7C Slot: 427
	protected virtual bool HBDBGHABLIK() { }

	// RVA: 0x5CF8FD4 Offset: 0x5CF8FD4 VA: 0x5CF8FD4
	public bool get_IsVoiceMute() { }

	// RVA: 0x5CF90D8 Offset: 0x5CF90D8 VA: 0x5CF90D8
	public bool get_IsQuickChatMute() { }

	// RVA: 0x5CC8A14 Offset: 0x5CC8A14 VA: 0x5CC8A14
	public Player.FDPFGOFGNMI get_AttackStatus() { }

	// RVA: 0x5C956FC Offset: 0x5C956FC VA: 0x5C956FC
	public Player.FDPFGOFGNMI get_JumpStatus() { }

	// RVA: 0x5B0EE4C Offset: 0x5B0EE4C VA: 0x5B0EE4C
	public Player.FDPFGOFGNMI get_MovementStatus() { }

	// RVA: 0x5C42D30 Offset: 0x5C42D30 VA: 0x5C42D30
	public Player.FDPFGOFGNMI get_SprintStatus() { }

	// RVA: 0x5B6D098 Offset: 0x5B6D098 VA: 0x5B6D098
	public Player.FDPFGOFGNMI get_ClimbStatus() { }

	// RVA: 0x5CF9240 Offset: 0x5CF9240 VA: 0x5CF9240
	public void SetClimbButtonStatus(bool JMBIHKHIHFF) { }

	// RVA: 0x5CF92A4 Offset: 0x5CF92A4 VA: 0x5CF92A4
	public bool GetClimbButtonStatus() { }

	// RVA: 0x5CF93CC Offset: 0x5CF93CC VA: 0x5CF93CC
	public Player.FDPFGOFGNMI get_DriveStatus() { }

	// RVA: 0x5CF9514 Offset: 0x5CF9514 VA: 0x5CF9514
	public Player.FDPFGOFGNMI get_GetOnDrive() { }

	// RVA: 0x5CF965C Offset: 0x5CF965C VA: 0x5CF965C
	public Player.FDPFGOFGNMI get_GetOffDrive() { }

	// RVA: 0x5CF979C Offset: 0x5CF979C VA: 0x5CF979C
	public Player.FDPFGOFGNMI get_OpVehicle() { }

	// RVA: 0x5CF98E4 Offset: 0x5CF98E4 VA: 0x5CF98E4
	public bool get_ShowDamageNum() { }

	// RVA: 0x5CF99E0 Offset: 0x5CF99E0 VA: 0x5CF99E0
	public void SetPlayerHighlight(bool EPHJNFKDJEA) { }

	// RVA: 0x5CF9CA4 Offset: 0x5CF9CA4 VA: 0x5CF9CA4
	public int GetBagSkinID() { }

	// RVA: 0x5CF9D90 Offset: 0x5CF9D90 VA: 0x5CF9D90
	public void UGCStartParachute(IIDEKDPFNEP HBNALAIODHF) { }

	// RVA: 0x5BAE1C4 Offset: 0x5BAE1C4 VA: 0x5BAE1C4
	public bool IsUGCParachuting() { }

	// RVA: 0x5CF9E9C Offset: 0x5CF9E9C VA: 0x5CF9E9C
	protected void AJAAHPGILGF(int JMBIHKHIHFF) { }

	// RVA: 0x5CF9F7C Offset: 0x5CF9F7C VA: 0x5CF9F7C Slot: 428
	public virtual bool ShouldHideSkins4UGC(string IMKADPMNIAO) { }

	// RVA: 0x5CF9FE0 Offset: 0x5CF9FE0 VA: 0x5CF9FE0 Slot: 429
	public virtual void UpdateWeaponSkinsMapping4UGC(List<uint> GAOLOJLOHCI) { }

	// RVA: 0x5CFA044 Offset: 0x5CFA044 VA: 0x5CFA044 Slot: 430
	public virtual SortedList<uint, uint> GetWeaponSkinIDs4UGC() { }

	// RVA: 0x5CFA0A4 Offset: 0x5CFA0A4 VA: 0x5CFA0A4 Slot: 431
	public virtual uint GetWeaponOriginalSkinID4UGC(uint DOFLFJHAKDA) { }

	// RVA: 0x5CFA108 Offset: 0x5CFA108 VA: 0x5CFA108 Slot: 432
	public virtual uint GetWeaponPropertySkinID4UGC(uint DOFLFJHAKDA) { }

	// RVA: 0x5CFA16C Offset: 0x5CFA16C VA: 0x5CFA16C Slot: 433
	public virtual uint GetWeaponBuffSkinID4UGC(uint DOFLFJHAKDA) { }

	// RVA: 0x5CFA1D0 Offset: 0x5CFA1D0 VA: 0x5CFA1D0 Slot: 434
	public virtual void UpdateVehicleSkinMap4UGC(List<uint> OGGOAKAIHPC) { }

	// RVA: 0x5CFA234 Offset: 0x5CFA234 VA: 0x5CFA234
	public IPRIDataPool get_PRIDataPool() { }

	[CompilerGenerated]
	// RVA: 0x5CFA294 Offset: 0x5CFA294 VA: 0x5CFA294
	public UGCPlayerBridge get_UGCBridge() { }

	[CompilerGenerated]
	// RVA: 0x5CFA29C Offset: 0x5CFA29C VA: 0x5CFA29C
	public void set_UGCBridge(UGCPlayerBridge JMBIHKHIHFF) { }

	// RVA: 0x5B19414 Offset: 0x5B19414 VA: 0x5B19414
	public UGCPlayerRepItem get_PlayerCmpt() { }

	// RVA: 0x5CF91D4 Offset: 0x5CF91D4 VA: 0x5CF91D4
	public UGCPlayerBehaviorRepItem get_PlayerBehaviorCmpt() { }

	// RVA: 0x5CFA2AC Offset: 0x5CFA2AC VA: 0x5CFA2AC
	public float GetUGCFallingAngularSpeedScale() { }

	// RVA: 0x5CFA3A0 Offset: 0x5CFA3A0 VA: 0x5CFA3A0
	public float GetUGCRunAngularSpeedScale() { }

	// RVA: 0x5CFA494 Offset: 0x5CFA494 VA: 0x5CFA494
	public float GetUGCCrouchAngularSpeedScale() { }

	// RVA: 0x5CFA588 Offset: 0x5CFA588 VA: 0x5CFA588
	public float GetUGCCrawlAngularSpeedScale() { }

	// RVA: 0x5CFA67C Offset: 0x5CFA67C VA: 0x5CFA67C
	public float GetUGCKnockDownAngularSpeedScale() { }

	// RVA: 0x5C6335C Offset: 0x5C6335C VA: 0x5C6335C
	public float GetScaledFreeMoveAngularSpeedStand() { }

	// RVA: 0x5C6340C Offset: 0x5C6340C VA: 0x5C6340C
	public float GetScaledFreeMoveAngularSpeedCrouch() { }

	// RVA: 0x5C634BC Offset: 0x5C634BC VA: 0x5C634BC
	public float GetScaledFreeMoveAngularSpeedCreep() { }

	// RVA: 0x5C6356C Offset: 0x5C6356C VA: 0x5C6356C
	public float GetScaledFreeMoveAngularSpeedKnockDown() { }

	// RVA: 0x5C95B50 Offset: 0x5C95B50 VA: 0x5C95B50
	public float GetScaledAccelerationOnFalling() { }

	// RVA: 0x5BB6BE8 Offset: 0x5BB6BE8 VA: 0x5BB6BE8
	public float GetUGCCameraSensitivity() { }

	// RVA: 0x5B3B73C Offset: 0x5B3B73C VA: 0x5B3B73C
	private void AAHHEOHPHCJ() { }

	// RVA: 0x5B10EFC Offset: 0x5B10EFC VA: 0x5B10EFC
	private void JJLFLKGOGIJ(ControllerColliderHit BPNJIGOPLNB) { }

	// RVA: 0x5CFA770 Offset: 0x5CFA770 VA: 0x5CFA770
	private bool KJDPFONNDMA(Collider KBAJGJLADBA, string CAEGNHLLECN, out string FOJAMHHANAA) { }

	// RVA: 0x5B7ED10 Offset: 0x5B7ED10 VA: 0x5B7ED10
	private void GLOGBGPPAJJ() { }

	// RVA: 0x5CFA980 Offset: 0x5CFA980 VA: 0x5CFA980
	private void HAFHABPJNAF(string CAEGNHLLECN) { }

	// RVA: 0x5CFAE78 Offset: 0x5CFAE78 VA: 0x5CFAE78
	private void OLGHCIEKKFK(out Vector3 HHBDADPKFNC, out Vector3 BIKFLDMHIOO, out float BIGBIOMFMFP) { }

	// RVA: 0x5B2A850 Offset: 0x5B2A850 VA: 0x5B2A850
	private void HFICCJONHNB() { }

	// RVA: 0x5CFB044 Offset: 0x5CFB044 VA: 0x5CFB044
	private void CCALLENAHML() { }

	// RVA: 0x5CFB638 Offset: 0x5CFB638 VA: 0x5CFB638
	public void ResetTransformerForUGCWardrobe() { }

	// RVA: 0x5AF8A1C Offset: 0x5AF8A1C VA: 0x5AF8A1C
	protected MHHIFCNPGNC DOKHBLDFLIM() { }

	[CompilerGenerated]
	// RVA: 0x5CFB704 Offset: 0x5CFB704 VA: 0x5CFB704
	public HashSet<uint> get_m_XRayFlushedPlayerIds() { }

	[CompilerGenerated]
	// RVA: 0x5CFB70C Offset: 0x5CFB70C VA: 0x5CFB70C
	protected void INKIFAKHCOD(HashSet<uint> JMBIHKHIHFF) { }

	// RVA: 0x5CFB71C Offset: 0x5CFB71C VA: 0x5CFB71C
	private PLHPGKLDALK PIFBBMMOKEN() { }

	// RVA: 0x5CFB9AC Offset: 0x5CFB9AC VA: 0x5CFB9AC
	public static int get_XRayMaxResult() { }

	// RVA: 0x5B47664 Offset: 0x5B47664 VA: 0x5B47664
	public bool get_EnableXRay() { }

	// RVA: 0x5AF8AE8 Offset: 0x5AF8AE8 VA: 0x5AF8AE8
	public void SetXRay(bool OFHPDJDEDPB, Player.BBHNGGPAEMD OGEFIEMPOKF) { }

	// RVA: 0x5BE24C8 Offset: 0x5BE24C8 VA: 0x5BE24C8
	public void ChangeXRayObserver(bool FHDODPJONAO = true) { }

	// RVA: 0x5CFBE38 Offset: 0x5CFBE38 VA: 0x5CFBE38
	private void EIGLMAHAFON() { }

	// RVA: 0x5B2AD30 Offset: 0x5B2AD30 VA: 0x5B2AD30
	private void CIPBPEONMCO() { }

	// RVA: 0x5CFC560 Offset: 0x5CFC560 VA: 0x5CFC560
	public Player.BBHNGGPAEMD GetXRayController(uint FPLPLAHNIGN) { }

	// RVA: 0x5CFBAF4 Offset: 0x5CFBAF4 VA: 0x5CFBAF4
	private void KIGOECPOCJB(Player.BBHNGGPAEMD OGEFIEMPOKF) { }

	// RVA: 0x5CFBC7C Offset: 0x5CFBC7C VA: 0x5CFBC7C
	private void MEHJGBGMKHC(Player.BBHNGGPAEMD OGEFIEMPOKF) { }

	// RVA: 0x5CFC61C Offset: 0x5CFC61C VA: 0x5CFC61C
	public float GetXRayAlphaScale(uint FPLPLAHNIGN) { }

	// RVA: 0x5CFC79C Offset: 0x5CFC79C VA: 0x5CFC79C
	public float GetLastXRayAlphaScale(uint FPLPLAHNIGN) { }

	// RVA: 0x5CFC884 Offset: 0x5CFC884 VA: 0x5CFC884
	public void SetLastXRayAlphaScale(uint FPLPLAHNIGN, float DIDMGBILJGO) { }

	// RVA: 0x5CFC99C Offset: 0x5CFC99C VA: 0x5CFC99C
	public float GetXRayMixedAlphaScale(Player JHHLKBAABON) { }

	// RVA: 0x5CFCC98 Offset: 0x5CFCC98 VA: 0x5CFCC98
	public float GetLastXRayMixedAlphaScale(Player JHHLKBAABON) { }

	// RVA: 0x5CFCF0C Offset: 0x5CFCF0C VA: 0x5CFCF0C
	public void SetLastXRayMixedAlphaScale(Player JHHLKBAABON, float DIDMGBILJGO) { }

	// RVA: 0x5CFD0DC Offset: 0x5CFD0DC VA: 0x5CFD0DC
	private void NPNOPKAAFAB() { }

	// RVA: 0x5CFC154 Offset: 0x5CFC154 VA: 0x5CFC154
	private void ELMMPFGBLOB() { }

	// RVA: 0x5CFD80C Offset: 0x5CFD80C VA: 0x5CFD80C
	private void FHCPAFAGDOH(Player JHHLKBAABON, bool APGCPBELPPK = false) { }

	// RVA: 0x5CFDB44 Offset: 0x5CFDB44 VA: 0x5CFDB44
	private void DOGLNNMHFDP() { }

	// RVA: 0x5CFDD00 Offset: 0x5CFDD00 VA: 0x5CFDD00
	private void NANPMMEBIKN() { }

	// RVA: 0x5CFE6A8 Offset: 0x5CFE6A8 VA: 0x5CFE6A8
	private void LLFOFKPOLHI() { }

	// RVA: 0x5CFE9CC Offset: 0x5CFE9CC VA: 0x5CFE9CC
	private void GELIIBJGLPO() { }

	// RVA: 0x5CFEBE0 Offset: 0x5CFEBE0 VA: 0x5CFEBE0
	private void PGLLHOCIIKL() { }

	// RVA: 0x5CFF614 Offset: 0x5CFF614 VA: 0x5CFF614
	private void BGIHGMMCOFK() { }

	// RVA: 0x5CFF958 Offset: 0x5CFF958 VA: 0x5CFF958
	private bool EOCKGNBIPDC(HMGPJFPFGNN MLEMDLEGAFG) { }

	// RVA: 0x5CFFDA8 Offset: 0x5CFFDA8 VA: 0x5CFFDA8
	private static bool EFMJCPBPAMC(Collider ONDAHBAMEEP) { }

	// RVA: 0x5CFFF6C Offset: 0x5CFFF6C VA: 0x5CFFF6C
	private void BADILPDNMCJ() { }

	// RVA: 0x5CFD380 Offset: 0x5CFD380 VA: 0x5CFD380
	private void ICCAOIAAAGC(Player EBJFCDMDKEM, Player.IMBMLBIIPOD DIKNIFGENPE, bool LGDGPCBGJLH = false) { }

	// RVA: 0x5B49D90 Offset: 0x5B49D90 VA: 0x5B49D90
	private void DPDPEIIENAG() { }

	// RVA: 0x5B498C0 Offset: 0x5B498C0 VA: 0x5B498C0
	private void AMJNBIIKGBC() { }

	// RVA: 0x5AFD07C Offset: 0x5AFD07C VA: 0x5AFD07C
	private void LKJIHOFFICP(bool KHGJNDPNGAN) { }

	// RVA: 0x5D00788 Offset: 0x5D00788 VA: 0x5D00788
	public bool get_IsKisameSharkEnabled() { }

	// RVA: 0x5D007EC Offset: 0x5D007EC VA: 0x5D007EC
	public void set_IsKisameSharkEnabled(bool JMBIHKHIHFF) { }

	// RVA: 0x5D00968 Offset: 0x5D00968 VA: 0x5D00968
	private void CMJHBOCBOFC(string PNHNGAOHOOE) { }

	// RVA: 0x5D009C4 Offset: 0x5D009C4 VA: 0x5D009C4
	private void CPKDPADHKDC() { }

	// RVA: 0x5D00A18 Offset: 0x5D00A18 VA: 0x5D00A18
	public void PlayChargeSkillAnimWholeBody(ResourceID JPICNBIKLEM, bool MIEDBCEDIEL = false, float HIGABCLNGNC = 0) { }

	// RVA: 0x5D00E00 Offset: 0x5D00E00 VA: 0x5D00E00
	public void PlayChargeSkillAnimUpper(ResourceID JPICNBIKLEM, bool MIEDBCEDIEL = false) { }

	// RVA: 0x5D01028 Offset: 0x5D01028 VA: 0x5D01028
	public void StopChargeSkillAnim() { }

	// RVA: 0x5D00C64 Offset: 0x5D00C64 VA: 0x5D00C64
	public void ResetCustomAnim() { }

	// RVA: 0x5C185E4 Offset: 0x5C185E4 VA: 0x5C185E4
	public LevelScout get_BindedScout() { }

	// RVA: 0x5D010BC Offset: 0x5D010BC VA: 0x5D010BC
	public void BindScout(LevelScout FJEEPGDMHBK) { }

	// RVA: 0x5D01388 Offset: 0x5D01388 VA: 0x5D01388
	public void UnBindScout(LevelScout FJEEPGDMHBK) { }

	// RVA: 0x5B73870 Offset: 0x5B73870 VA: 0x5B73870
	public bool get_IsScoutDriving() { }

	// RVA: 0x5B3C7BC Offset: 0x5B3C7BC VA: 0x5B3C7BC
	public LevelScout.DLELIGPICPB get_PhysXDataScout() { }

	// RVA: 0x5D01614 Offset: 0x5D01614 VA: 0x5D01614
	private void LFMJMEKBDKP(bool MGBIPGLEHKJ) { }

	// RVA: 0x5B73924 Offset: 0x5B73924 VA: 0x5B73924
	private void OPBAAFAAOFJ(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5D017A4 Offset: 0x5D017A4 VA: 0x5D017A4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x5D0362C Offset: 0x5D0362C VA: 0x5D0362C
	private void LJJPCBPCNJP(uint MFANCNBJCBI, ResourceID BOMNLMGAFPG, GameObject ICMKONNLLCI) { }

	[CompilerGenerated]
	// RVA: 0x5D03810 Offset: 0x5D03810 VA: 0x5D03810
	private void JMLAAGLKMHH() { }

	[CompilerGenerated]
	// RVA: 0x5D0384C Offset: 0x5D0384C VA: 0x5D0384C
	private void KHOJKBNHLIC() { }

	[CompilerGenerated]
	// RVA: 0x5D038E0 Offset: 0x5D038E0 VA: 0x5D038E0
	private void MPLHKPEBMKA() { }

	[CompilerGenerated]
	// RVA: 0x5D03930 Offset: 0x5D03930 VA: 0x5D03930
	private void LPMOKNCHHNP() { }

	[CompilerGenerated]
	// RVA: 0x5D03A38 Offset: 0x5D03A38 VA: 0x5D03A38
	private void LKBODJLLFCF() { }

	[CompilerGenerated]
	// RVA: 0x5D03A40 Offset: 0x5D03A40 VA: 0x5D03A40
	private void KHJOBGIPNOF() { }

	[CompilerGenerated]
	// RVA: 0x5D03A50 Offset: 0x5D03A50 VA: 0x5D03A50
	private void PAENPLOLCMG(uint KBIIDBAKGBJ, ResourceID KMMCBGCILGG) { }

	[CompilerGenerated]
	// RVA: 0x5D03BA4 Offset: 0x5D03BA4 VA: 0x5D03BA4
	private void KCOGHBEGBIO() { }

	[CompilerGenerated]
	// RVA: 0x5D03C08 Offset: 0x5D03C08 VA: 0x5D03C08
	private void NHIBKLNCPKA() { }

	[CompilerGenerated]
	// RVA: 0x5D03C64 Offset: 0x5D03C64 VA: 0x5D03C64
	private void PDCBGIEAIDC(bool IMAAJFMLAEK) { }

	[CompilerGenerated]
	// RVA: 0x5D03D04 Offset: 0x5D03D04 VA: 0x5D03D04
	private void JCDPIDBEFIL(bool FMFMFMFIAEO) { }

	[CompilerGenerated]
	// RVA: 0x5D03DA8 Offset: 0x5D03DA8 VA: 0x5D03DA8
	private bool NJFDBFGDAJH(CSVBaseData ELODGGGIDLK) { }

	[CompilerGenerated]
	// RVA: 0x5D03E44 Offset: 0x5D03E44 VA: 0x5D03E44
	private void BEACOHKBGEG(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	[CompilerGenerated]
	// RVA: 0x5D03F9C Offset: 0x5D03F9C VA: 0x5D03F9C
	private void OEHFJNIEPLP(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	[CompilerGenerated]
	// RVA: 0x5D040F4 Offset: 0x5D040F4 VA: 0x5D040F4
	private void LAJJAKJJEFC() { }

	[CompilerGenerated]
	// RVA: 0x5D041DC Offset: 0x5D041DC VA: 0x5D041DC
	private void DALDICMJIKA() { }

	[CompilerGenerated]
	// RVA: 0x5D04290 Offset: 0x5D04290 VA: 0x5D04290
	private void INKPFBCGOKK(uint CJIHFICCNHM, ResourceID BOMNLMGAFPG, GameObject DPNPLBPPFLE) { }

	[CompilerGenerated]
	// RVA: 0x5D04364 Offset: 0x5D04364 VA: 0x5D04364
	private void JPKOHKPFBIG() { }

	[CompilerGenerated]
	// RVA: 0x5D043D4 Offset: 0x5D043D4 VA: 0x5D043D4
	private void ABANBKGOHHK() { }

	[CompilerGenerated]
	// RVA: 0x5D0448C Offset: 0x5D0448C VA: 0x5D0448C
	private void GOFGLJJIKCJ() { }

	[CompilerGenerated]
	// RVA: 0x5D04490 Offset: 0x5D04490 VA: 0x5D04490
	private void GKAELJMHDJO() { }

	[CompilerGenerated]
	// RVA: 0x5D044E0 Offset: 0x5D044E0 VA: 0x5D044E0
	private void NOEAEELIACL() { }

	[CompilerGenerated]
	// RVA: 0x5D044E8 Offset: 0x5D044E8 VA: 0x5D044E8
	private void DNOAOJIJDFC(uint MNNEJHNGGAH, bool NMIDIEOBGPJ, Object DHOAGPPIFPJ) { }

	[CompilerGenerated]
	// RVA: 0x5D04700 Offset: 0x5D04700 VA: 0x5D04700
	private void HAHMMLOALOA() { }

	[CompilerGenerated]
	// RVA: 0x5D0479C Offset: 0x5D0479C VA: 0x5D0479C
	private void BBLLHILHMLL() { }

	[CompilerGenerated]
	// RVA: 0x5D0482C Offset: 0x5D0482C VA: 0x5D0482C
	private void LDDKOELKKNJ() { }

	[CompilerGenerated]
	// RVA: 0x5D04830 Offset: 0x5D04830 VA: 0x5D04830
	private void LKEBOPEHLPH() { }

	[CompilerGenerated]
	// RVA: 0x5D04834 Offset: 0x5D04834 VA: 0x5D04834
	private void MBADHFACDBE() { }

	[CompilerGenerated]
	// RVA: 0x5D04858 Offset: 0x5D04858 VA: 0x5D04858
	private void NEKCFPGJMDC() { }

	[CompilerGenerated]
	// RVA: 0x5D0485C Offset: 0x5D0485C VA: 0x5D0485C
	private void LPINECAJCLN() { }

	[CompilerGenerated]
	// RVA: 0x5D04860 Offset: 0x5D04860 VA: 0x5D04860
	private void ANHEOFFLMOE() { }

	[CompilerGenerated]
	// RVA: 0x5D04864 Offset: 0x5D04864 VA: 0x5D04864
	private void HEDFEEIDLLA() { }

	// RVA: 0x5D048F8 Offset: 0x5D048F8 VA: 0x5D048F8
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x5D04900 Offset: 0x5D04900 VA: 0x5D04900
	public Vector3 <>iFixBaseProxy_GetAttackableCenterWS() { }

	// RVA: 0x5D04908 Offset: 0x5D04908 VA: 0x5D04908
	public float <>iFixBaseProxy_GetAttackableRadius() { }

	// RVA: 0x5D04910 Offset: 0x5D04910 VA: 0x5D04910
	public bool <>iFixBaseProxy_IsVisible() { }

	// RVA: 0x5D04918 Offset: 0x5D04918 VA: 0x5D04918
	public bool <>iFixBaseProxy_IsStreamerVisible() { }

	// RVA: 0x5D04920 Offset: 0x5D04920 VA: 0x5D04920
	public void <>iFixBaseProxy_InitEntityInfo() { }

	// RVA: 0x5D04928 Offset: 0x5D04928 VA: 0x5D04928
	public void <>iFixBaseProxy_OnReUse() { }

	// RVA: 0x5D04930 Offset: 0x5D04930 VA: 0x5D04930
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x5D04938 Offset: 0x5D04938 VA: 0x5D04938
	public void <>iFixBaseProxy_OnRecycleClearData() { }

	// RVA: 0x5D04940 Offset: 0x5D04940 VA: 0x5D04940
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x5D04948 Offset: 0x5D04948 VA: 0x5D04948
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x5D04950 Offset: 0x5D04950 VA: 0x5D04950
	public void <>iFixBaseProxy_RecycleForInGameReload() { }

	// RVA: 0x5D04958 Offset: 0x5D04958 VA: 0x5D04958
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x5D04960 Offset: 0x5D04960 VA: 0x5D04960
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x5D04968 Offset: 0x5D04968 VA: 0x5D04968
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x5D04970 Offset: 0x5D04970 VA: 0x5D04970
	public void <>iFixBaseProxy_TakeDamage(AIKKFGIADLN P0, EMCCNFPLHJJ P1, List<float> P2, uint P3) { }

	// RVA: 0x5D04978 Offset: 0x5D04978 VA: 0x5D04978
	public void <>iFixBaseProxy_TakeHealing(OMGJELFMHJN P0, List<float> P1) { }

	// RVA: 0x5D04980 Offset: 0x5D04980 VA: 0x5D04980
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x5D04988 Offset: 0x5D04988 VA: 0x5D04988
	public bool <>iFixBaseProxy_CanAssitByWeapon(Player P0, LLKBKJNHFAO P1) { }

	// RVA: 0x5D04990 Offset: 0x5D04990 VA: 0x5D04990
	public bool <>iFixBaseProxy_get_CanBeLockedByAimAssist() { }

	// RVA: 0x5D04998 Offset: 0x5D04998 VA: 0x5D04998
	public bool <>iFixBaseProxy_get_IsMovableEntity() { }

	// RVA: 0x5D049A0 Offset: 0x5D049A0 VA: 0x5D049A0
	public ITransformNode <>iFixBaseProxy_GetTransformNode(string P0) { }

	// RVA: 0x5D049A8 Offset: 0x5D049A8 VA: 0x5D049A8
	public void <>iFixBaseProxy_OnPRIInitialized() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ANIKAFJJJMK // TypeDefIndex: 33889
{

	// Fields
	public float KMEOHEOCDIM; // 0x10
	public uint CPCMNMPLDGE; // 0x14
	public PlayerAttributes.LMFODJALCBJ BIMPGNHOFHJ; // 0x18
	public float PCLDFMKONFA; // 0x1C

	// Methods

	// RVA: 0x5D04A14 Offset: 0x5D04A14 VA: 0x5D04A14
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class AddPlayerBeDmgIncreaseRatioParams // TypeDefIndex: 33890
{

	// Fields
	public bool disable_when_passive_skill_banned; // 0x10

	// Methods

	// RVA: 0x5D04A1C Offset: 0x5D04A1C VA: 0x5D04A1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GEKNAHLNEBH // TypeDefIndex: 33891
{

	// Fields
	public float NNLFGNNBPAE; // 0x10
	public float GPKBPDIANBA; // 0x14
	public int LPGIJFKAGNF; // 0x18

	// Methods

	// RVA: 0x5D04A24 Offset: 0x5D04A24 VA: 0x5D04A24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PCBFKJMEMIG // TypeDefIndex: 33892
{

	// Fields
	public float IPGKLOEHELH; // 0x10
	public float BJJDPEMFHLH; // 0x14
	public float ODPADLFHFIA; // 0x18
	public float CGEMLDKBCNK; // 0x1C
	public float CMAKHBCGGBI; // 0x20
	public float LPNFDAOJKIN; // 0x24
	public float KCGONEFOPBF; // 0x28

	// Methods

	// RVA: 0x5D04A2C Offset: 0x5D04A2C VA: 0x5D04A2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class SkillCdReductionClientParams // TypeDefIndex: 33893
{

	// Fields
	public string icon; // 0x10

	// Methods

	// RVA: 0x5D04A34 Offset: 0x5D04A34 VA: 0x5D04A34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class GDBNHCNEEJE : IDisposable // TypeDefIndex: 33895
{

	// Fields
	private readonly Player APHCKJEAOHA; // 0x10
	private readonly ResourceID IIKJKIFHAKK; // 0x18
	private readonly string IKLMOIGEGFP; // 0x20
	private readonly HMGPJFPFGNN GPOGODDDPGL; // 0x28
	private readonly bool BNHNFHEEIPM; // 0x40
	private uint CALBGPNHJPJ; // 0x44
	private bool BGGMAHBCLJC; // 0x48
	private bool KBMDFKFDEEH; // 0x49
	private GameObject OJELMKNACPN; // 0x50

	// Methods

	// RVA: 0x5D04A3C Offset: 0x5D04A3C VA: 0x5D04A3C
	public void .ctor(Player CPPADHGBCEG, ResourceID BPKHAGEHPGH, string BLCMAGICAGH, List<int> EBGOHEANIOK) { }

	// RVA: 0x5D04B58 Offset: 0x5D04B58 VA: 0x5D04B58
	public void BKFDBJJFOAC() { }

	// RVA: 0x5D04E40 Offset: 0x5D04E40 VA: 0x5D04E40
	private void HADILPHFCBH() { }

	// RVA: 0x5D05238 Offset: 0x5D05238 VA: 0x5D05238 Slot: 4
	public void Dispose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class CPBHKLLGPME // TypeDefIndex: 33894
{

	// Fields
	public Player.GDBNHCNEEJE GNOIJAKDDPN; // 0x10
	public EntityVisualEffectManager EENJLLGIBFL; // 0x18

	// Methods

	// RVA: 0x5D04E38 Offset: 0x5D04E38 VA: 0x5D04E38
	public void .ctor() { }

	// RVA: 0x5D052D4 Offset: 0x5D052D4 VA: 0x5D052D4
	internal void IFNFMEODNED(uint KBIIDBAKGBJ, ResourceID BPKHAGEHPGH, GameObject NKIMHOHELFB) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class IPHJJEBANLI // TypeDefIndex: 33896
{

	// Fields
	public FDCGDOLKKLG IPMHJAACANI; // 0x10
	public bool DDNJGCLGALB; // 0x18

	// Methods

	// RVA: 0x5D0534C Offset: 0x5D0534C VA: 0x5D0534C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FCKMILOGOFF // TypeDefIndex: 33897
{

	// Fields
	public int HIDMHBKGBEH; // 0x10
	public uint GAFMLBCCNOC; // 0x14
	public ResourceID FGGHPNKHEKF; // 0x18

	// Methods

	// RVA: 0x5D05354 Offset: 0x5D05354 VA: 0x5D05354
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EKEDADOLANC // TypeDefIndex: 33898
{

	// Fields
	public int HIDMHBKGBEH; // 0x10
	public uint JJKHJDBKNJE; // 0x14

	// Methods

	// RVA: 0x5D053C8 Offset: 0x5D053C8 VA: 0x5D053C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GJGFNGFMMAP // TypeDefIndex: 33899
{

	// Fields
	public int HIDMHBKGBEH; // 0x10
	public int PDPHAMOLKGG; // 0x14
	public uint GAFMLBCCNOC; // 0x18

	// Methods

	// RVA: 0x5D053D0 Offset: 0x5D053D0 VA: 0x5D053D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PNFEIFFLAML // TypeDefIndex: 33900
{

	// Fields
	public int NHBCKIJBDJM; // 0x10
	public int DFMJIFLKJAJ; // 0x14
	public bool JAGAFGPJPHI; // 0x18

	// Methods

	// RVA: 0x5D053D8 Offset: 0x5D053D8 VA: 0x5D053D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class FHINCLNDNLD // TypeDefIndex: 33901
{

	// Fields
	private HMGPJFPFGNN FOJGBPIKPAM; // 0x10
	private float GFOGPPLNHCH; // 0x28

	// Methods

	// RVA: 0x5D053E0 Offset: 0x5D053E0 VA: 0x5D053E0
	public void .ctor(HMGPJFPFGNN MGLNGCPFCNP, float HJBOJPKAGEA, bool PKDCMPPAHPC = false) { }

	// RVA: 0x5D05484 Offset: 0x5D05484 VA: 0x5D05484
	public void IDCDCKHOPKC(float HJBOJPKAGEA) { }

	// RVA: 0x5D0553C Offset: 0x5D0553C VA: 0x5D0553C
	public HMGPJFPFGNN LKKLGJODMME() { }

	// RVA: 0x5D055B0 Offset: 0x5D055B0 VA: 0x5D055B0
	public bool JHMFJEFEFFP() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PEEAPHEFEGD : GEvent // TypeDefIndex: 33902
{

	// Fields
	public HMGPJFPFGNN OFLDPDCLHEC; // 0x10
	public Vector3 ELCLBJLHACI; // 0x28
	public bool JKOCCGPNFLH; // 0x34
	public bool GCMNOIMOAHN; // 0x35

	// Methods

	// RVA: 0x5D0566C Offset: 0x5D0566C VA: 0x5D0566C
	public void ABHCFALJGHO(HMGPJFPFGNN EBJFCDMDKEM, Vector3 NAMFLEDCGNB, bool LDILMALAKOH, bool ILKHKCKCIOF = false) { }

	// RVA: 0x5D0573C Offset: 0x5D0573C VA: 0x5D0573C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MNHMDDLNBME : GEvent // TypeDefIndex: 33903
{

	// Fields
	public bool NBMLIGIKONH; // 0x10
	public HMGPJFPFGNN OFLDPDCLHEC; // 0x18
	public ushort DFKOJAAFIGE; // 0x30
	public ushort BGNFEECNAAG; // 0x32

	// Methods

	// RVA: 0x5D05744 Offset: 0x5D05744 VA: 0x5D05744
	public void ABHCFALJGHO(bool CHLGBMDGPBB, HMGPJFPFGNN EBJFCDMDKEM, ushort APILFEKPGLL, ushort LIPNEKMPCEF) { }

	// RVA: 0x5D0580C Offset: 0x5D0580C VA: 0x5D0580C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum IHBFIPOLCDC // TypeDefIndex: 33904
{

	// Fields
	public int value__; // 0x0
	public const Player.IHBFIPOLCDC ESPType_None = 0;
	public const Player.IHBFIPOLCDC ESPType_Cur_Temp = 1;
	public const Player.IHBFIPOLCDC ESPType_Max_Temp = 2;
	public const Player.IHBFIPOLCDC ESpType_Cur_Perm = 3;
	public const Player.IHBFIPOLCDC ESpType_Max_Perm = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MMMLMCNDFDO : GEvent // TypeDefIndex: 33905
{

	// Fields
	public Player.IHBFIPOLCDC CKINDOGIGFP; // 0x10
	public HMGPJFPFGNN OFLDPDCLHEC; // 0x18
	public uint DFKOJAAFIGE; // 0x30
	public uint BGNFEECNAAG; // 0x34

	// Methods

	// RVA: 0x5D05814 Offset: 0x5D05814 VA: 0x5D05814
	public void ABHCFALJGHO(Player.IHBFIPOLCDC NFGODEOKJDM, HMGPJFPFGNN EBJFCDMDKEM, uint APILFEKPGLL, uint LIPNEKMPCEF) { }

	// RVA: 0x5D058E0 Offset: 0x5D058E0 VA: 0x5D058E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FANJCCEMMAH : GEvent // TypeDefIndex: 33906
{

	// Fields
	public bool HIEOMNJDAPB; // 0x10
	public HMGPJFPFGNN OFLDPDCLHEC; // 0x18

	// Methods

	// RVA: 0x5D058E8 Offset: 0x5D058E8 VA: 0x5D058E8
	public GEvent ABHCFALJGHO(bool DNMPGFGBJIO, HMGPJFPFGNN EBJFCDMDKEM) { }

	// RVA: 0x5D05998 Offset: 0x5D05998 VA: 0x5D05998
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NPBHAGEDMLL : GEvent // TypeDefIndex: 33907
{

	// Fields
	public HMGPJFPFGNN BMJBBFONPIH; // 0x10
	public int PPIODBLHIAL; // 0x28
	public int GOBABFNFNOP; // 0x2C

	// Methods

	// RVA: 0x5D059A0 Offset: 0x5D059A0 VA: 0x5D059A0
	public GEvent ABHCFALJGHO(HMGPJFPFGNN MLEMDLEGAFG, int BNIFEHECCJP, int KJDBLMNHBBF) { }

	// RVA: 0x5D05A50 Offset: 0x5D05A50 VA: 0x5D05A50
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IFOHMGLFMCJ : GEvent // TypeDefIndex: 33908
{

	// Fields
	public uint HMGPJFPFGNN; // 0x10
	public List<uint> HEMDJCLIKLJ; // 0x18
	public float IGOINIOODNP; // 0x20

	// Methods

	// RVA: 0x5D05A58 Offset: 0x5D05A58 VA: 0x5D05A58
	public GEvent ABHCFALJGHO(uint MLEMDLEGAFG, List<uint> MPHJBOBIECN, float MCKPOFKKADD) { }

	// RVA: 0x5D05AF8 Offset: 0x5D05AF8 VA: 0x5D05AF8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HKBMFHCMBKN : GEvent // TypeDefIndex: 33909
{

	// Fields
	public IEBLHLIIIDL BFKOLFNOFHF; // 0x10
	public uint HLCMDGNLHGG; // 0x14
	public Vector3 MAJDFGCKBKD; // 0x18
	public uint NCFGILFAGEA; // 0x24
	public uint DDDIMPJJPAE; // 0x28

	// Methods

	// RVA: 0x5D05B00 Offset: 0x5D05B00 VA: 0x5D05B00
	public void ABHCFALJGHO(IEBLHLIIIDL DCCJNGLBDCG, uint BFLGDMDPLCA, Vector3 DJJIKEJCNJG, uint OEOINLLJIOL, uint CPOGAAMIBCD) { }

	// RVA: 0x5D05BCC Offset: 0x5D05BCC VA: 0x5D05BCC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ABDFGGBFAOA : GEvent // TypeDefIndex: 33910
{

	// Fields
	public bool JHBHIFGPDLN; // 0x10
	public Vector3 HIGNHIDPBCN; // 0x14

	// Methods

	// RVA: 0x5D05BD4 Offset: 0x5D05BD4 VA: 0x5D05BD4
	public void ABHCFALJGHO(bool DCCJNGLBDCG, Vector3 BFLGDMDPLCA) { }

	// RVA: 0x5D05C6C Offset: 0x5D05C6C VA: 0x5D05C6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GNIDMOIIDOP : GEvent // TypeDefIndex: 33911
{

	// Fields
	public HMGPJFPFGNN BPBNJEOHEDH; // 0x10
	public string FDHCOEANPAF; // 0x28
	public float OALLAKMIODD; // 0x30
	public uint NFDHPMGHOJO; // 0x34
	public bool PJMJPIHHNMC; // 0x38

	// Methods

	// RVA: 0x5D05C74 Offset: 0x5D05C74 VA: 0x5D05C74
	public void ABHCFALJGHO(HMGPJFPFGNN FOJGBPIKPAM, string EEMKBMKGCBG, float LEJJMGBDOGF, uint PFACHJNODHK, bool EOICBNCAJJH) { }

	// RVA: 0x5D05D48 Offset: 0x5D05D48 VA: 0x5D05D48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GJADLKKNMAA : GEvent // TypeDefIndex: 33912
{

	// Fields
	public HMGPJFPFGNN GGHDHGKCBAP; // 0x10
	public bool DFFJANONACB; // 0x28
	public int FINIANOIIIG; // 0x2C
	public bool NPPNIELBFDK; // 0x30
	public bool BNFOIDPLIBK; // 0x31
	public bool NCHCIAIOMME; // 0x32
	public bool FENLLICHEGL; // 0x33
	public bool KMFGDOHLGBG; // 0x34

	// Methods

	// RVA: 0x5D05D50 Offset: 0x5D05D50 VA: 0x5D05D50
	public void ABHCFALJGHO(HMGPJFPFGNN MLEMDLEGAFG, bool JLPOIKEJNKL, int BCELPPEAKAJ, bool JDLAKFNLLCI, bool IOBBHNGFCFA, bool BFOHDGBJJDP, bool MKJMBBPJAJO, bool KIPMALOHLKN) { }

	// RVA: 0x5D05E4C Offset: 0x5D05E4C VA: 0x5D05E4C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class KLIGIIDNIFG : GEvent // TypeDefIndex: 33913
{

	// Fields
	public HMGPJFPFGNN BPBNJEOHEDH; // 0x10
	public ILFBBIKLKNJ FDHCOEANPAF; // 0x28
	public float OALLAKMIODD; // 0x2C
	public uint NFDHPMGHOJO; // 0x30

	// Methods

	// RVA: 0x5D05E54 Offset: 0x5D05E54 VA: 0x5D05E54
	public void ABHCFALJGHO(HMGPJFPFGNN FOJGBPIKPAM, ILFBBIKLKNJ EEMKBMKGCBG, float LEJJMGBDOGF = 0, uint PFACHJNODHK = 0) { }

	// RVA: 0x5D05F1C Offset: 0x5D05F1C VA: 0x5D05F1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BGPHLFDNCBG : GEvent // TypeDefIndex: 33914
{

	// Fields
	public string OFBPPLEFJKI; // 0x10
	public bool FEEMMKLBHLM; // 0x18
	public HMGPJFPFGNN BPBNJEOHEDH; // 0x20
	public float JCHMOAGPCDI; // 0x38

	// Methods

	// RVA: 0x5D05F24 Offset: 0x5D05F24 VA: 0x5D05F24
	public void ABHCFALJGHO(string EEMKBMKGCBG, bool MKCDGCKLJPK, uint HEMMGKMEMIJ, float FFFPLAILEIG = 0) { }

	// RVA: 0x5D0603C Offset: 0x5D0603C VA: 0x5D0603C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IEMHAKOMAJJ : GEvent // TypeDefIndex: 33915
{

	// Fields
	public HMGPJFPFGNN BPBNJEOHEDH; // 0x10
	public ILFBBIKLKNJ FDHCOEANPAF; // 0x28
	public bool FEEMMKLBHLM; // 0x2C
	public float JCHMOAGPCDI; // 0x30

	// Methods

	// RVA: 0x5D06044 Offset: 0x5D06044 VA: 0x5D06044
	public void ABHCFALJGHO(HMGPJFPFGNN HEMMGKMEMIJ, ILFBBIKLKNJ EEMKBMKGCBG, bool MKCDGCKLJPK, float FFFPLAILEIG = 0) { }

	// RVA: 0x5D0610C Offset: 0x5D0610C VA: 0x5D0610C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CNFBGMLAIBF : GEvent // TypeDefIndex: 33916
{

	// Fields
	public string FDHCOEANPAF; // 0x10
	public bool HIDCBNPNGJP; // 0x18
	public ESkillHudBrightStyle GOAAIBPGFBC; // 0x1C
	public float JCHMOAGPCDI; // 0x20
	public uint KIEPADDCKEP; // 0x24

	// Methods

	// RVA: 0x5D06114 Offset: 0x5D06114 VA: 0x5D06114
	public void ABHCFALJGHO(string EEMKBMKGCBG, bool ODFDOPMFIIE, ESkillHudBrightStyle PDBJICHJFEG = 0, float FFFPLAILEIG = 0, uint NACKPHIHNNN = 0) { }

	// RVA: 0x5D061D4 Offset: 0x5D061D4 VA: 0x5D061D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IDJFPBHDBHA : GEvent // TypeDefIndex: 33917
{

	// Fields
	public ILFBBIKLKNJ FDHCOEANPAF; // 0x10
	public bool HIDCBNPNGJP; // 0x14
	public float JCHMOAGPCDI; // 0x18
	public uint KIEPADDCKEP; // 0x1C

	// Methods

	// RVA: 0x5D061DC Offset: 0x5D061DC VA: 0x5D061DC
	public void ABHCFALJGHO(ILFBBIKLKNJ EEMKBMKGCBG, bool ODFDOPMFIIE, float FFFPLAILEIG = 0, uint NACKPHIHNNN = 0) { }

	// RVA: 0x5D06278 Offset: 0x5D06278 VA: 0x5D06278
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EMJGIBCJLOF : GEvent // TypeDefIndex: 33918
{

	// Fields
	public string FDHCOEANPAF; // 0x10
	public bool HIDCBNPNGJP; // 0x18
	public float OALLAKMIODD; // 0x1C
	public uint NFDHPMGHOJO; // 0x20

	// Methods

	// RVA: 0x5D06280 Offset: 0x5D06280 VA: 0x5D06280
	public void ABHCFALJGHO(string EEMKBMKGCBG, bool ODFDOPMFIIE, float LEJJMGBDOGF, uint PFACHJNODHK) { }

	// RVA: 0x5D06330 Offset: 0x5D06330 VA: 0x5D06330
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LDKKKGOJCMB : GEvent // TypeDefIndex: 33919
{

	// Fields
	public ILFBBIKLKNJ FDHCOEANPAF; // 0x10
	public bool HIDCBNPNGJP; // 0x14
	public float OALLAKMIODD; // 0x18
	public uint NFDHPMGHOJO; // 0x1C

	// Methods

	// RVA: 0x5D06338 Offset: 0x5D06338 VA: 0x5D06338
	public void ABHCFALJGHO(ILFBBIKLKNJ EEMKBMKGCBG, bool ODFDOPMFIIE, float LEJJMGBDOGF, uint PFACHJNODHK) { }

	// RVA: 0x5D063D4 Offset: 0x5D063D4 VA: 0x5D063D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AOABLHIIKFC : GEvent // TypeDefIndex: 33920
{

	// Fields
	public string FDHCOEANPAF; // 0x10

	// Methods

	// RVA: 0x5D063DC Offset: 0x5D063DC VA: 0x5D063DC
	public void ABHCFALJGHO(string EEMKBMKGCBG) { }

	// RVA: 0x5D06444 Offset: 0x5D06444 VA: 0x5D06444
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FNMPCKBJAAG : GEvent // TypeDefIndex: 33921
{

	// Fields
	public ILFBBIKLKNJ FDHCOEANPAF; // 0x10

	// Methods

	// RVA: 0x5D0644C Offset: 0x5D0644C VA: 0x5D0644C
	public void ABHCFALJGHO(ILFBBIKLKNJ EEMKBMKGCBG) { }

	// RVA: 0x5D064AC Offset: 0x5D064AC VA: 0x5D064AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MKOKPCMGJHK : GEvent // TypeDefIndex: 33922
{

	// Fields
	public ILFBBIKLKNJ FDHCOEANPAF; // 0x10
	public string MMPGCFPAGHI; // 0x18

	// Methods

	// RVA: 0x5D064B4 Offset: 0x5D064B4 VA: 0x5D064B4
	public void ABHCFALJGHO(ILFBBIKLKNJ EEMKBMKGCBG, string FIDFAKJDFDK) { }

	// RVA: 0x5D0653C Offset: 0x5D0653C VA: 0x5D0653C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LJHFPAPOOIN : GEvent // TypeDefIndex: 33923
{

	// Fields
	public HMGPJFPFGNN CFDGBLKKCII; // 0x10
	public HMGPJFPFGNN ODCOMAONOPG; // 0x28
	public int FMCPDPBOMOD; // 0x40
	public FIDHDOHBNGM FEBMGCAAGKD; // 0x44
	public int PNHGNFHCCKC; // 0x48
	public bool ACDHLEHNLMN; // 0x4C
	public MAHEPLMGPFC PMKNIKMICEI; // 0x50
	public bool ADOMANOOOOP; // 0x54
	public int BKFIJBPPBBO; // 0x58
	public bool HJMFINJJMKG; // 0x5C
	public bool PEOEEBKJMDB; // 0x5D
	public int IOALJPLIODP; // 0x60
	public bool CPKAMCAIKBJ; // 0x64
	public bool KGCIBJPOLDF; // 0x65
	public string MPEHFFOGNAC; // 0x68
	public bool CPCMDKBHONK; // 0x70
	public Vector3 HCPNLAHCGAB; // 0x74

	// Methods

	// RVA: 0x5D06544 Offset: 0x5D06544 VA: 0x5D06544
	public void ABHCFALJGHO(HMGPJFPFGNN DCCJNGLBDCG, HMGPJFPFGNN BFLGDMDPLCA, int DJJIKEJCNJG, FIDHDOHBNGM OEOINLLJIOL, int CPOGAAMIBCD, bool ICHJJIEOEBG, MAHEPLMGPFC ONKJJIKMOFM, bool PLNPDDDNPCF, int LOFABNHLNNL, bool GJLBKKFLLCN, bool PKDFPEPFPBA = false, int FELCENINGPA = 0, string OCAJGLCDDNI = "", bool CLLCMPFJJMO = false, Vector3 ABHHHKIJLIM) { }

	// RVA: 0x5D066F8 Offset: 0x5D066F8 VA: 0x5D066F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AHOBOJNHDEB : GEvent // TypeDefIndex: 33924
{

	// Fields
	public NBFBKCMPMOB EALDFDMNELC; // 0x10
	public EPickupListOp BDDJMGLFMOK; // 0x18

	// Methods

	// RVA: 0x5D06700 Offset: 0x5D06700 VA: 0x5D06700
	public void ABHCFALJGHO(NBFBKCMPMOB DNJDEBJMCGP, EPickupListOp DBFPOOKDDIN) { }

	// RVA: 0x5D06784 Offset: 0x5D06784 VA: 0x5D06784
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DHABMIBMENJ : GEvent // TypeDefIndex: 33925
{

	// Fields
	public LevelContainer EALDFDMNELC; // 0x10
	public EPickupListOp BDDJMGLFMOK; // 0x18

	// Methods

	// RVA: 0x5D0678C Offset: 0x5D0678C VA: 0x5D0678C
	public void ABHCFALJGHO(LevelContainer DNJDEBJMCGP, EPickupListOp DBFPOOKDDIN) { }

	// RVA: 0x5D06810 Offset: 0x5D06810 VA: 0x5D06810
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DOODOOJMPCC : GEvent // TypeDefIndex: 33926
{

	// Fields
	public EPreparationTimerType NOFLLONIGHD; // 0x10
	public bool CAKOGIAMCPE; // 0x14
	public bool ELNBBOCKJPJ; // 0x15
	public bool DMKGPFIIDGE; // 0x16
	public bool FILEABMIILH; // 0x17
	public EPreparationTimerCancelType GAOAFDDFHDG; // 0x18
	public uint KBAFJGHONHF; // 0x1C

	// Methods

	// RVA: 0x5D06818 Offset: 0x5D06818 VA: 0x5D06818
	public GEvent ABHCFALJGHO(EPreparationTimerType JJENEIGENNF = 0, bool MKMFPEHLKJD = true, bool APEACPCBJCJ = false, bool GFDAEHEIBFD = true, bool ANPEFALLBEN = true, EPreparationTimerCancelType GFFOFGOOHCH = 0, uint NCDJCIOBBOG = 0) { }

	// RVA: 0x5D068DC Offset: 0x5D068DC VA: 0x5D068DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DALIFDIADGG // TypeDefIndex: 33927
{

	// Fields
	public int value__; // 0x0
	public const Player.DALIFDIADGG EHitArmorType_None = 0;
	public const Player.DALIFDIADGG EHitArmorType_Helmet = 1;
	public const Player.DALIFDIADGG EHitArmorType_Armor = 2;
	public const Player.DALIFDIADGG EHitArmorType_Shield = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OEJDEAOGEGF : GEvent // TypeDefIndex: 33928
{

	// Fields
	public Player.DALIFDIADGG BACLOENHAGG; // 0x10
	public int JFIFCJIBKFJ; // 0x14

	// Methods

	// RVA: 0x5D068E4 Offset: 0x5D068E4 VA: 0x5D068E4
	public void ABHCFALJGHO(Player.DALIFDIADGG BACLOENHAGG, int JFIFCJIBKFJ) { }

	// RVA: 0x5D06958 Offset: 0x5D06958 VA: 0x5D06958
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HGMJFCMJAGC : GEvent // TypeDefIndex: 33929
{

	// Fields
	public HMGPJFPFGNN BPBNJEOHEDH; // 0x10

	// Methods

	// RVA: 0x5D06960 Offset: 0x5D06960 VA: 0x5D06960
	public void ABHCFALJGHO(HMGPJFPFGNN HEMMGKMEMIJ) { }

	// RVA: 0x5D069EC Offset: 0x5D069EC VA: 0x5D069EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EDNCHBCACFE : GEvent // TypeDefIndex: 33930
{

	// Fields
	public HMGPJFPFGNN BPBNJEOHEDH; // 0x10
	public bool MKDIAJLIDNI; // 0x28

	// Methods

	// RVA: 0x5D069F4 Offset: 0x5D069F4 VA: 0x5D069F4
	public void ABHCFALJGHO(HMGPJFPFGNN HEMMGKMEMIJ, bool GCDNEOOIDCF) { }

	// RVA: 0x5D06A98 Offset: 0x5D06A98 VA: 0x5D06A98
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ICDHPFKEDKO : GEvent // TypeDefIndex: 33931
{

	// Fields
	public HMGPJFPFGNN NOJLKIDFJHH; // 0x10
	public HMGPJFPFGNN HOINMLNBGAF; // 0x28
	public int IMGOMCLKOJI; // 0x40

	// Methods

	// RVA: 0x5D06AA0 Offset: 0x5D06AA0 VA: 0x5D06AA0
	public void ABHCFALJGHO(HMGPJFPFGNN IJLCPBIBMAI, HMGPJFPFGNN AEAMEIMNODB, int BDKDICJPFBC) { }

	// RVA: 0x5D06B6C Offset: 0x5D06B6C VA: 0x5D06B6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PONHGFMOCNL : GEvent // TypeDefIndex: 33932
{

	// Fields
	public HMGPJFPFGNN BPBNJEOHEDH; // 0x10
	public uint LEEJBCACLEB; // 0x28

	// Methods

	// RVA: 0x5D06B74 Offset: 0x5D06B74 VA: 0x5D06B74
	public void ABHCFALJGHO(HMGPJFPFGNN HEMMGKMEMIJ, uint EKJLFBOKKGF) { }

	// RVA: 0x5D06C18 Offset: 0x5D06C18 VA: 0x5D06C18
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CMGFOIMCBHN : GEvent // TypeDefIndex: 33933
{

	// Fields
	public HMGPJFPFGNN BPBNJEOHEDH; // 0x10
	public HMGPJFPFGNN IAOOMJCCGIK; // 0x28
	public uint LEEJBCACLEB; // 0x40
	public bool BNBPLKILCEH; // 0x44

	// Methods

	// RVA: 0x5D06C20 Offset: 0x5D06C20 VA: 0x5D06C20
	public void ABHCFALJGHO(HMGPJFPFGNN HEMMGKMEMIJ, HMGPJFPFGNN CKALLGKFNAO, bool LPIIBDBIMOJ, uint EKJLFBOKKGF) { }

	// RVA: 0x5D06D04 Offset: 0x5D06D04 VA: 0x5D06D04
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PNMKAFJOPBC : GEvent, IEventContext // TypeDefIndex: 33934
{

	// Fields
	public HMGPJFPFGNN BPBNJEOHEDH; // 0x10
	public byte KCDPNLONHKO; // 0x28
	public int NGPHEHLDOJK; // 0x2C
	public byte LELMDNLJPBK; // 0x30
	public uint JGFNNDOAHAA; // 0x34
	public byte MMAFPHLAAND; // 0x38
	public List<FFHIKBLJNPL> LHPPGJKPLIF; // 0x40

	// Methods

	// RVA: 0x5D06D0C Offset: 0x5D06D0C VA: 0x5D06D0C
	public void ABHCFALJGHO(HMGPJFPFGNN LFAPFFBCNIB, byte BADMLMELKKM, int PCLGENAKHKD, byte CJCGBMFIPBP, uint EGHPAGPMEBJ, byte BCFDDOCIPMP, List<FFHIKBLJNPL> MEHCJIHBKAL) { }

	// RVA: 0x5D06E08 Offset: 0x5D06E08 VA: 0x5D06E08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OLONMBAMCBM // TypeDefIndex: 33935
{

	// Fields
	public UIHudPlayerSPItem.ESPVisualType IIHFLLHCLAH; // 0x10
	public Color EIHBOIHIOHD; // 0x14
	public string KKBCFPCKJGM; // 0x28
	public Color KECNLGACJPF; // 0x30
	public string APACEOMGELB; // 0x40
	public string DOCCIKECFNI; // 0x48
	public string IEGPIGMANFN; // 0x50

	// Methods

	// RVA: 0x5D06E10 Offset: 0x5D06E10 VA: 0x5D06E10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FMMPPDGAMIJ // TypeDefIndex: 33936
{

	// Fields
	public int value__; // 0x0
	public const Player.FMMPPDGAMIJ Walking = 0;
	public const Player.FMMPPDGAMIJ Falling = 1;
	public const Player.FMMPPDGAMIJ Parachuting = 2;
	public const Player.FMMPPDGAMIJ OnBoard = 3;
	public const Player.FMMPPDGAMIJ SkyDiving = 4;
	public const Player.FMMPPDGAMIJ HitFly = 5;
	public const Player.FMMPPDGAMIJ Swimming = 6;
	public const Player.FMMPPDGAMIJ OnStrop = 7;
	public const Player.FMMPPDGAMIJ Football = 8;
	public const Player.FMMPPDGAMIJ JetFly = 9;
	public const Player.FMMPPDGAMIJ Gliding = 10;
	public const Player.FMMPPDGAMIJ OnGrapplingHook = 11;
	public const Player.FMMPPDGAMIJ Skateboarding = 12;
	public const Player.FMMPPDGAMIJ OnFerrisWheel = 13;
	public const Player.FMMPPDGAMIJ FlightRoam = 14;
	public const Player.FMMPPDGAMIJ FaithJumping = 15;
	public const Player.FMMPPDGAMIJ Swing = 16;
	public const Player.FMMPPDGAMIJ Sprint = 17;
	public const Player.FMMPPDGAMIJ SlideRunning = 18;
	public const Player.FMMPPDGAMIJ SlideFalling = 19;
	public const Player.FMMPPDGAMIJ PassiveMoving = 20;
	public const Player.FMMPPDGAMIJ Max = 21;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PPEBAKCDIGC // TypeDefIndex: 33937
{

	// Fields
	public int value__; // 0x0
	public const Player.PPEBAKCDIGC None = 0;
	public const Player.PPEBAKCDIGC EnterFastRun = 1;
	public const Player.PPEBAKCDIGC FastRun = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum JDDIJKJAPEM // TypeDefIndex: 33938
{

	// Fields
	public int value__; // 0x0
	public const Player.JDDIJKJAPEM None = 0;
	public const Player.JDDIJKJAPEM Attack = 1;
	public const Player.JDDIJKJAPEM Defense = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct DCOMLFDLHPO // TypeDefIndex: 33939
{

	// Fields
	public Vector3 CHFLKOLNPAH; // 0x0
	public Vector3 LJFJLCDJBLA; // 0xC
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CEIIKFIIFHB // TypeDefIndex: 33940
{

	// Fields
	public int value__; // 0x0
	public const Player.CEIIKFIIFHB None = 0;
	public const Player.CEIIKFIIFHB ThrowingWeapon = 1;
	public const Player.CEIIKFIIFHB ActiveSkill = 2;
	public const Player.CEIIKFIIFHB TeleportToKnockDown = 3;
	public const Player.CEIIKFIIFHB KickFootball = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BJIMBEGFOKP // TypeDefIndex: 33941
{

	// Fields
	public int value__; // 0x0
	public const Player.BJIMBEGFOKP None = 0;
	public const Player.BJIMBEGFOKP Delta = 1;
	public const Player.BJIMBEGFOKP Slot = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class JILFIOFILDJ // TypeDefIndex: 33942
{

	// Fields
	public EntityInfo EPLBKELJMIC; // 0x10
	public Vector3 IKOHJMDFNJO; // 0x28
	public GameObject BEAJEFKJLFI; // 0x38
	public bool NGNBLCPPFDE; // 0x40
	public bool ABHHDCGFPAE; // 0x41

	// Methods

	// RVA: 0x5D06E18 Offset: 0x5D06E18 VA: 0x5D06E18 Slot: 3
	public override string ToString() { }

	// RVA: 0x5D06F2C Offset: 0x5D06F2C VA: 0x5D06F2C
	public void .ctor() { }

	// RVA: 0x5D06F34 Offset: 0x5D06F34 VA: 0x5D06F34
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum COGAFBDFOMJ // TypeDefIndex: 33943
{

	// Fields
	public int value__; // 0x0
	public const Player.COGAFBDFOMJ NONE = 0;
	public const Player.COGAFBDFOMJ TeammateRescure = 1;
	public const Player.COGAFBDFOMJ SelfRescure = 2;
	public const Player.COGAFBDFOMJ UseRescureZone = 3;
	public const Player.COGAFBDFOMJ RemoteRescue = 4;
	public const Player.COGAFBDFOMJ RescueOwnerBuffECA = 5;
	public const Player.COGAFBDFOMJ HealRobot = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PBCEEDHGGOF // TypeDefIndex: 33944
{

	// Fields
	public int value__; // 0x0
	public const Player.PBCEEDHGGOF NotSet = 0;
	public const Player.PBCEEDHGGOF Show = 1;
	public const Player.PBCEEDHGGOF Hide = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EFCIAAAGKIN // TypeDefIndex: 33945
{

	// Fields
	public int value__; // 0x0
	public const Player.EFCIAAAGKIN Flag_None = 0;
	public const Player.EFCIAAAGKIN Flag_1 = 1;
	public const Player.EFCIAAAGKIN Flag_2 = 2;
	public const Player.EFCIAAAGKIN Flag_3 = 4;
	public const Player.EFCIAAAGKIN Flag_4 = 8;
	public const Player.EFCIAAAGKIN Flag_5 = 16;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum JJKJNDEMEAD // TypeDefIndex: 33946
{

	// Fields
	public int value__; // 0x0
	public const Player.JJKJNDEMEAD None = 0;
	public const Player.JJKJNDEMEAD Opened = 1;
	public const Player.JJKJNDEMEAD Closed = 2;
	public const Player.JJKJNDEMEAD Openning = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OKGEDBJPAKE // TypeDefIndex: 33947
{

	// Fields
	public float IFPBPMCONIK; // 0x10
	protected float FLACELHMIHO; // 0x14

	// Properties
	public bool CAPNFCEPMGG { get; }

	// Methods

	// RVA: 0x5D06F3C Offset: 0x5D06F3C VA: 0x5D06F3C
	public void IJOKHMNAODL() { }

	// RVA: 0x5D06FCC Offset: 0x5D06FCC VA: 0x5D06FCC
	public void LNKMCMHOJJG() { }

	// RVA: 0x5D07034 Offset: 0x5D07034 VA: 0x5D07034
	public void CNDFBEIKLPH() { }

	// RVA: 0x5D07094 Offset: 0x5D07094 VA: 0x5D07094
	public bool CEBANGGDHBE() { }

	// RVA: 0x5D07108 Offset: 0x5D07108 VA: 0x5D07108
	public float EGMNCHFFKIH() { }

	// RVA: 0x5D07184 Offset: 0x5D07184 VA: 0x5D07184
	public void IAFAMPDGNDJ(float PCECDOJFDCB) { }

	// RVA: 0x5D071FC Offset: 0x5D071FC VA: 0x5D071FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class IONIBEJBKKI // TypeDefIndex: 33948
{

	// Fields
	public BoneNameRef NJHFJFLONEJ; // 0x10
	public Transform PFBJBHLFOBM; // 0x18
	public Vector3 NCFPCBBCKPC; // 0x20
	public Quaternion FDOGEBEKMNC; // 0x2C
	public Vector3 PJNKKCDOHAH; // 0x3C
	public bool EALICOGJAJK; // 0x48

	// Methods

	// RVA: 0x5D07204 Offset: 0x5D07204 VA: 0x5D07204
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HLHMPLEGLDG // TypeDefIndex: 33949
{

	// Fields
	public byte value__; // 0x0
	public const Player.HLHMPLEGLDG Fist = 0;
	public const Player.HLHMPLEGLDG Rifle = 1;
	public const Player.HLHMPLEGLDG Melle = 2;
	public const Player.HLHMPLEGLDG TwoHand = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ADAHCNCLGOP // TypeDefIndex: 33950
{

	// Fields
	public int value__; // 0x0
	public const Player.ADAHCNCLGOP weapon_on_hand_effect = 0;
	public const Player.ADAHCNCLGOP weapon1_on_back_effect = 1;
	public const Player.ADAHCNCLGOP weapon2_on_back_effect = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum IPMFDHKJHMH // TypeDefIndex: 33951
{

	// Fields
	public int value__; // 0x0
	public const Player.IPMFDHKJHMH Defalut = 0;
	public const Player.IPMFDHKJHMH On = 1;
	public const Player.IPMFDHKJHMH Off = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BPIPJHNGBCD : MulticastDelegate // TypeDefIndex: 33952
{

	// Methods

	// RVA: 0x5D072A8 Offset: 0x5D072A8 VA: 0x5D072A8
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x5D0734C Offset: 0x5D0734C VA: 0x5D0734C Slot: 13
	public virtual bool Invoke(float JGPEBEGNBGC, float JFNNEFJACOK);

	// RVA: 0x5D07360 Offset: 0x5D07360 VA: 0x5D07360 Slot: 14
	public virtual IAsyncResult BeginInvoke(float JGPEBEGNBGC, float JFNNEFJACOK, AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x5D0742C Offset: 0x5D0742C VA: 0x5D0742C Slot: 15
	public virtual bool EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum IHOAKJLCCHF // TypeDefIndex: 33953
{

	// Fields
	public int value__; // 0x0
	public const Player.IHOAKJLCCHF SkillNoiseDampingAndBleed = 0;
	public const Player.IHOAKJLCCHF SkillImmortality = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CKNKKGAGBII // TypeDefIndex: 33954
{

	// Fields
	public int value__; // 0x0
	public const Player.CKNKKGAGBII None = 0;
	public const Player.CKNKKGAGBII MonkeyTransform = 1;
	public const Player.CKNKKGAGBII BloodPoolTransform = 2;
	public const Player.CKNKKGAGBII GBFootBall = 3;
	public const Player.CKNKKGAGBII MonkeyTransform_NoCollectionSkin = 4;
	public const Player.CKNKKGAGBII InvincibleTransform = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OLGANGPPNLA // TypeDefIndex: 33955
{

	// Fields
	public Material EBBPDONAHCG; // 0x10
	public CommandBuffer FIDMEBPIMBF; // 0x18
	public Camera BJFAMDMLLFO; // 0x20
	public JDKPNDFPAPC GPNBPDDBPFE; // 0x28
	public CameraEvent EPJFBPNFEHJ; // 0x2C
	public float PABIAABPEIG; // 0x30
	public float OJOBACEALGA; // 0x34
	public Action<int> OFOOEBAJMBD; // 0x38
	public Action<int> HANIOCKBGIO; // 0x40
	public bool ADJPNNOJHAF; // 0x48
	public bool IJJGPEPHBHG; // 0x49

	// Methods

	// RVA: 0x5D07458 Offset: 0x5D07458 VA: 0x5D07458
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class KMBMJJFPDGD : Player.DHOPOCELBFA // TypeDefIndex: 33956
{

	// Methods

	// RVA: 0x5D07460 Offset: 0x5D07460 VA: 0x5D07460
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D074C8 Offset: 0x5D074C8 VA: 0x5D074C8 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D07528 Offset: 0x5D07528 VA: 0x5D07528 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D07688 Offset: 0x5D07688 VA: 0x5D07688 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D077F8 Offset: 0x5D077F8 VA: 0x5D077F8 Slot: 8
	protected override void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D079E0 Offset: 0x5D079E0 VA: 0x5D079E0
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D07A3C Offset: 0x5D07A3C VA: 0x5D07A3C
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D07A98 Offset: 0x5D07A98 VA: 0x5D07A98
	public void <>iFixBaseProxy_AGDMMLIBOHE(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FANGACKLLON : Player.DHOPOCELBFA // TypeDefIndex: 33957
{

	// Methods

	// RVA: 0x5D07B08 Offset: 0x5D07B08 VA: 0x5D07B08
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D07B3C Offset: 0x5D07B3C VA: 0x5D07B3C Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D07B9C Offset: 0x5D07B9C VA: 0x5D07B9C Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D07C98 Offset: 0x5D07C98 VA: 0x5D07C98 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D07DAC Offset: 0x5D07DAC VA: 0x5D07DAC Slot: 8
	protected override void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D07EDC Offset: 0x5D07EDC VA: 0x5D07EDC
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D07F38 Offset: 0x5D07F38 VA: 0x5D07F38
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D07F94 Offset: 0x5D07F94 VA: 0x5D07F94
	public void <>iFixBaseProxy_AGDMMLIBOHE(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum HNHAGOANOBB // TypeDefIndex: 33958
{

	// Fields
	public int value__; // 0x0
	public const Player.HNHAGOANOBB None = 0;
	public const Player.HNHAGOANOBB SpeedLow = 1;
	public const Player.HNHAGOANOBB SpeedUp = 2;
	public const Player.HNHAGOANOBB SpeedMax = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PPLLMJIMLLE // TypeDefIndex: 33959
{

	// Fields
	public int value__; // 0x0
	public const Player.PPLLMJIMLLE None = 0;
	public const Player.PPLLMJIMLLE AccUp = 1;
	public const Player.PPLLMJIMLLE AccDown = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AvatarTransformer : MonoBehaviour // TypeDefIndex: 33960
{

	// Fields
	public GameObject root; // 0x20
	public bool playerRawIsFemale; // 0x28
	public AvatarEffect rawAvateaEffect; // 0x30
	public PlayerAudioComponent rawAudioComponent; // 0x38
	public AvatarTransformData transformData; // 0x40
	private Renderer[] FJACJKDAFAH; // 0x48
	private Animator[] AMPJKMCNPPB; // 0x50
	private SkinnedMeshRenderer[] JBBNJNHOGEC; // 0x58
	private ParticleSystemRenderer[] LGPMMDFEBFK; // 0x60
	private MeshRenderer[] CEMMCMMMFHN; // 0x68
	public ResourceID modelResId; // 0x70
	public Player owner; // 0x78
	private BigHeadComponent HCJLFIBKMMA; // 0x80
	private string INBCKKKALDJ; // 0x88
	private Dictionary<int, PLHPGKLDALK> FEMFENJLGAF; // 0x90
	private Nullable<int> HDHNLIBPODA; // 0x98
	private Dictionary<int, int> CHILPJDPFPF; // 0xA0
	private int NPFLIOHNAIH; // 0xA8
	private bool GFLJPAIIHKP; // 0xAC
	private MeshRenderer[] DBOMBLOJIAC; // 0xB0
	private bool KPBIKDOEMFM; // 0xB8

	// Properties
	private int LGKODLJLKOK { get; }

	// Methods

	// RVA: 0x5D08004 Offset: 0x5D08004 VA: 0x5D08004
	private int EJPJACGDEGC() { }

	// RVA: 0x5D080A4 Offset: 0x5D080A4 VA: 0x5D080A4
	private void OBBAMAGBMBA() { }

	// RVA: -1 Offset: -1
	private T[] NJCBMNPEDOF<T>(T[] FMPONCEJKEL, T[] NKJDPIEDPGD) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7A02150 Offset: 0x7A02150 VA: 0x7A02150
	|-Player.AvatarTransformer.NJCBMNPEDOF<object>
	|
	|-RVA: 0x7A02254 Offset: 0x7A02254 VA: 0x7A02254
	|-Player.AvatarTransformer.NJCBMNPEDOF<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5D081DC Offset: 0x5D081DC VA: 0x5D081DC
	public void AttachDynamicEffect(GameObject ADNLAKBPELK, bool PKDCMPPAHPC) { }

	// RVA: 0x5D08834 Offset: 0x5D08834 VA: 0x5D08834
	public void SetVisible(bool JMBIHKHIHFF) { }

	// RVA: 0x5D08C10 Offset: 0x5D08C10 VA: 0x5D08C10
	public void Clear() { }

	// RVA: 0x5D08D68 Offset: 0x5D08D68 VA: 0x5D08D68
	public Vector3 GetLocalPosition() { }

	// RVA: 0x5D08DD4 Offset: 0x5D08DD4 VA: 0x5D08DD4
	public void ResetLocalPosition() { }

	// RVA: 0x5D08E84 Offset: 0x5D08E84 VA: 0x5D08E84
	public void SetLocalPosition(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x5D08F2C Offset: 0x5D08F2C VA: 0x5D08F2C
	public void UpdateBigHeadScale(float JMBIHKHIHFF) { }

	// RVA: 0x5D09058 Offset: 0x5D09058 VA: 0x5D09058
	public void SetBigHeadNeckRevertScaleMult(Vector3 GDOHHAPGICF) { }

	// RVA: 0x5D0916C Offset: 0x5D0916C VA: 0x5D0916C
	public void SwitchEffect(UMAData.EffectType MIGLAKFDFPP) { }

	// RVA: 0x5D09260 Offset: 0x5D09260 VA: 0x5D09260
	public void SetShader(string ALCJIEMHAAA, PLHPGKLDALK OEJDDIEFHAK, Shader EDNBNNDGFOK) { }

	// RVA: 0x5D0A4C0 Offset: 0x5D0A4C0 VA: 0x5D0A4C0
	public void RevertToDefaultShader() { }

	// RVA: 0x5D0ABA4 Offset: 0x5D0ABA4 VA: 0x5D0ABA4
	public void SetRenderQ(int EDENGPACDIB, bool IAMENMONCDO = false, bool PHKJMJNFNKA = false) { }

	// RVA: 0x5D0A2E4 Offset: 0x5D0A2E4 VA: 0x5D0A2E4
	public void RevertToDefaultRenderQ(bool DHAAFHOFGIB = true) { }

	// RVA: 0x5D0AF88 Offset: 0x5D0AF88 VA: 0x5D0AF88
	public SkinnedMeshRenderer[] GetRenderer() { }

	// RVA: 0x5D0AFE0 Offset: 0x5D0AFE0 VA: 0x5D0AFE0
	public void MakeAllTransformEffectVisible(bool GCDNEOOIDCF) { }

	// RVA: 0x5D0B228 Offset: 0x5D0B228 VA: 0x5D0B228
	public bool IsFirstRendererEnabled() { }

	// RVA: 0x5D0B3B4 Offset: 0x5D0B3B4 VA: 0x5D0B3B4
	public void SetThermalView(bool NKJBGGDEANL) { }

	// RVA: 0x5D0B8C4 Offset: 0x5D0B8C4 VA: 0x5D0B8C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ADMNGLOGIDL : ITransformNode // TypeDefIndex: 33961
{

	// Fields
	[CompilerGenerated]
	private Transform <HPPOGHMAJMN>k__BackingField; // 0x10
	private List<Transform> IMHLELEJFHA; // 0x18

	// Properties
	public Transform CPJIBNMJADJ { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5D0B8D8 Offset: 0x5D0B8D8 VA: 0x5D0B8D8 Slot: 4
	public Transform get_transform() { }

	[CompilerGenerated]
	// RVA: 0x5D0B8E0 Offset: 0x5D0B8E0 VA: 0x5D0B8E0
	public void CEINMPPELOI(Transform JMBIHKHIHFF) { }

	// RVA: 0x5D0B8E8 Offset: 0x5D0B8E8 VA: 0x5D0B8E8
	public void CPNKGCMDJOD(bool LECGLOKJGPI) { }

	// RVA: 0x5D0B9E4 Offset: 0x5D0B9E4 VA: 0x5D0B9E4
	public void CDFNMHCIPBD() { }

	// RVA: 0x5D0BC28 Offset: 0x5D0BC28 VA: 0x5D0BC28
	public void EOBJIAJJLNL(Transform HDADBNFAALP) { }

	// RVA: 0x5D0C07C Offset: 0x5D0C07C VA: 0x5D0C07C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class JOACEPLLDFP // TypeDefIndex: 33962
{

	// Fields
	private static List<string> KJMJFMOBGHI; // 0x0
	private static List<Transform> POKKJEGJBJM; // 0x8
	private Dictionary<string, Player.ADMNGLOGIDL> OBLMHDPLIMA; // 0x10
	private Transform OCJJBCMJDIM; // 0x18
	private Player.ADMNGLOGIDL DEHOFGMFAJG; // 0x20
	private bool KIOGOMHMANL; // 0x28

	// Methods

	// RVA: 0x5D0C084 Offset: 0x5D0C084 VA: 0x5D0C084
	public void BNADPKBHBPA(Transform LPBMCDHLCGI) { }

	[IDTag(0)]
	// RVA: 0x5D0C1A4 Offset: 0x5D0C1A4 VA: 0x5D0C1A4
	public Player.ADMNGLOGIDL FMMPBNALGJA(string LICGKLIPMHI) { }

	[IDTag(2)]
	// RVA: 0x5D0C394 Offset: 0x5D0C394 VA: 0x5D0C394
	public void FMMPBNALGJA(Dictionary<string, Action<Player.ADMNGLOGIDL>> EFJAFCHJHCE) { }

	[IDTag(1)]
	// RVA: 0x5D0CA30 Offset: 0x5D0CA30 VA: 0x5D0CA30
	public void FMMPBNALGJA(List<string> CCBFLALBFCO, Dictionary<string, Player.ADMNGLOGIDL> OJBANHJHAIN) { }

	// RVA: 0x5D0D2B0 Offset: 0x5D0D2B0 VA: 0x5D0D2B0
	public void HBBANGHAGCP(Transform DKJAJJCLMFL) { }

	// RVA: 0x5D0D580 Offset: 0x5D0D580 VA: 0x5D0D580
	public void EJFNIFBFMHI() { }

	// RVA: 0x5D0D770 Offset: 0x5D0D770 VA: 0x5D0D770
	public void IFEFAPHHDOP(GameObject APLOHOJKLAG) { }

	// RVA: 0x5D0D93C Offset: 0x5D0D93C VA: 0x5D0D93C
	public void .ctor() { }

	// RVA: 0x5D0D9C8 Offset: 0x5D0D9C8 VA: 0x5D0D9C8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HHGFFNFHCGI : ObjectPoolCallbackBase, IComparable<Player.HHGFFNFHCGI> // TypeDefIndex: 33963
{

	// Fields
	public ulong JBJBFPFOOKB; // 0x18
	public OCCCKFDGNDJ LCIBBNINHNN; // 0x20
	public uint BAMLGNHLNHO; // 0x24
	public uint DALLEDDDDMG; // 0x28
	public uint DDIEDDIDIHP; // 0x2C
	public uint DGPDIMAJHHB; // 0x30
	public int OJCBAPACJKE; // 0x34

	// Methods

	[IDTag(0)]
	// RVA: 0x5D0DAB4 Offset: 0x5D0DAB4 VA: 0x5D0DAB4
	public void MANEIKEJNKF(FEEGBPACIOI OEHGJJBEMJM) { }

	[IDTag(1)]
	// RVA: 0x5D0DB38 Offset: 0x5D0DB38 VA: 0x5D0DB38
	public void MANEIKEJNKF(PIPCPNCPOKF LBPHOBGPKPL) { }

	// RVA: 0x5D0DC20 Offset: 0x5D0DC20 VA: 0x5D0DC20 Slot: 10
	public int CompareTo(Player.HHGFFNFHCGI IOKLCGOOKLO) { }

	// RVA: 0x5D0DCC8 Offset: 0x5D0DCC8 VA: 0x5D0DCC8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class JFGHMAMCHDI // TypeDefIndex: 33964
{

	// Fields
	public uint CPAFELBAPIP; // 0x10
	public byte IKDDELAJIDK; // 0x14
	public float HOOBBPIDBHE; // 0x18

	// Methods

	// RVA: 0x5D0DCD0 Offset: 0x5D0DCD0 VA: 0x5D0DCD0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum FPDHGNAKIKE // TypeDefIndex: 33965
{

	// Fields
	public int value__; // 0x0
	public const Player.FPDHGNAKIKE None = 0;
	public const Player.FPDHGNAKIKE UpdateClothes = 1;
	public const Player.FPDHGNAKIKE SelectProfile = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct GHGGJEBFBGP // TypeDefIndex: 33966
{

	// Fields
	public Vector3 CJNKIPAHKKB; // 0x0
	public Vector3 MPIFDJNGENE; // 0xC
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MHFFDELDCJF // TypeDefIndex: 33967
{

	// Fields
	public HMGPJFPFGNN PEEGLGBJOFI; // 0x10
	public byte CCLECPMBCOK; // 0x28
	public uint KBIHENFLBNB; // 0x2C
	public uint FHNDLHINMFG; // 0x30
	public uint BGFJDPDCCHK; // 0x34

	// Methods

	// RVA: 0x5D0DCD8 Offset: 0x5D0DCD8 VA: 0x5D0DCD8
	public bool NANIOLJCOIF(int GFAOCOBNOCB) { }

	// RVA: 0x5D0DD48 Offset: 0x5D0DD48 VA: 0x5D0DD48
	public bool OIOPOGNKIEH(uint GCDNEOOIDCF) { }

	// RVA: 0x5D0DDB8 Offset: 0x5D0DDB8 VA: 0x5D0DDB8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NGCJJAIKDPN // TypeDefIndex: 33968
{

	// Fields
	public uint LAHBJINHBBD; // 0x10
	public uint PHDHMCALOLL; // 0x14

	// Methods

	// RVA: 0x5D0DDC0 Offset: 0x5D0DDC0 VA: 0x5D0DDC0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LAHFFAEJGKP // TypeDefIndex: 33969
{

	// Fields
	public int value__; // 0x0
	public const Player.LAHFFAEJGKP DUST = 0;
	public const Player.LAHFFAEJGKP GRASS = 1;
	public const Player.LAHFFAEJGKP LENGTH = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ODCGCNANDBJ // TypeDefIndex: 33970
{

	// Fields
	public int value__; // 0x0
	public const Player.ODCGCNANDBJ Show = 0;
	public const Player.ODCGCNANDBJ Hide = 1;
	public const Player.ODCGCNANDBJ Fall = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum GDOBNCPLKIB // TypeDefIndex: 33971
{

	// Fields
	public int value__; // 0x0
	public const Player.GDOBNCPLKIB NotPrepared = 0;
	public const Player.GDOBNCPLKIB NoAttach = 1;
	public const Player.GDOBNCPLKIB ValidAttach = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class ADEKJJOBDJK // TypeDefIndex: 33972
{

	// Fields
	public bool DIAILJHHCFJ; // 0x10
	public uint BGNAIOBDNFO; // 0x14
	public Collider[] LCPAKNMHENB; // 0x18
	public int JHPDJHAJHBP; // 0x20
	public int AMEBHELDFII; // 0x24
	public bool FMLMHJAJCCG; // 0x28
	public bool EIJKPJCOMKO; // 0x29

	// Methods

	// RVA: 0x5D0DDC8 Offset: 0x5D0DDC8 VA: 0x5D0DDC8
	public void ABHCFALJGHO() { }

	// RVA: 0x5D0DE3C Offset: 0x5D0DE3C VA: 0x5D0DE3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct DLKANKDOOGB // TypeDefIndex: 33973
{

	// Fields
	public Vector3 NNELEMLFHGE; // 0x0
	public Vector3 PHNCGIDKMKC; // 0xC
	public float INAPOCPHCOK; // 0x18
	public float JKCPCICLCMM; // 0x1C
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct MPHEGMEDPAI // TypeDefIndex: 33974
{

	// Fields
	public Ray KDBKPJAKDOM; // 0x0
	public RaycastHit PHLIENFAIJC; // 0x18
	public float IBKDAKGBCHC; // 0x44
	public bool DICFILJHHHD; // 0x48
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct NMODMHBLNCH // TypeDefIndex: 33975
{

	// Fields
	public Ray EPJHDJPBMKI; // 0x0
	public Camera BJFAMDMLLFO; // 0x18
	public uint GGKNGJLKIOH; // 0x20
	public float LFEPHKHPDGO; // 0x24
	public bool DCBLFLKELBI; // 0x28
	public float ONLGDAMHLEB; // 0x2C
	public float MKNIEMNIOFI; // 0x30
	public float ABEEHCJJCPN; // 0x34
	public float HGBONCPNGCI; // 0x38
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct NHNPBDJMBEC // TypeDefIndex: 33976
{

	// Fields
	public bool FLHLMLNKKLC; // 0x0
	public bool ILBBFJMIGPG; // 0x1
	public Player FPAAKPPLDID; // 0x8
	public BaseLevelObject HHAGEODBBNN; // 0x10
	public PBJNFPCLIJA BBLKENCIKHF; // 0x18
	public int GPNBPDDBPFE; // 0x20
	public float OMBHCFBLKEP; // 0x24
	public float IKPHKDEOIGF; // 0x28
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class BLABECAAFFO // TypeDefIndex: 33977
{

	// Fields
	public Player HOJBNACNALK; // 0x10
	public bool DDCFABDFPOH; // 0x18
	public BaseLevelObject CAOBKLBECFC; // 0x20
	public bool DJHIJABNBNB; // 0x28
	public bool PALKBMDONKP; // 0x29
	public string IINEOJHAEMH; // 0x30
	public int DPDDKJAFBNK; // 0x38
	public Transform ILBFNGAAAGC; // 0x40
	public bool FECFGIHGLJH; // 0x48
	public bool OANFKKIFGJM; // 0x49
	public DJPPHMNBDGN PDEHKMOMEGJ; // 0x4C

	// Methods

	// RVA: 0x5D0DF48 Offset: 0x5D0DF48 VA: 0x5D0DF48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct MHCOMBHKKMK // TypeDefIndex: 33978
{

	// Fields
	public Player FPAAKPPLDID; // 0x0
	public BaseLevelObject JCIHCBIOEBB; // 0x8
	public PBJNFPCLIJA NMBOKJPAJBP; // 0x10
	public Vector3 DPPLIJEEMEG; // 0x18
	public bool BLCCFOKPOMI; // 0x24
	public bool KOPKEFFLAPF; // 0x25
	public int GPNBPDDBPFE; // 0x28
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DPOJFHJMAPD // TypeDefIndex: 33979
{

	// Fields
	public bool JHEGPPACINE; // 0x10
	public bool GEPNEEGPBFO; // 0x11
	public float ONHDMFLKJHA; // 0x14
	public float NFPIHJPPLKE; // 0x18
	public bool DJKHACGNKPH; // 0x1C
	public float NMDJALJLLKG; // 0x20
	public float MLHCCALLIEM; // 0x24
	public bool INBHAHDBFLC; // 0x28
	public bool BBGGPJDNFML; // 0x29
	public OADPKMKOKEB JMFBDMFJCKI; // 0x2C

	// Methods

	// RVA: 0x5D0DF8C Offset: 0x5D0DF8C VA: 0x5D0DF8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DLELIGPICPB // TypeDefIndex: 33980
{

	// Fields
	private Player APHCKJEAOHA; // 0x10
	private Player.FMMPPDGAMIJ MDKEIFMGKIA; // 0x18
	[CompilerGenerated]
	private Player.DHOPOCELBFA <LHMHGMPCPPA>k__BackingField; // 0x20
	public Vector3 HGIAMANHDKA; // 0x28
	public Vector3 JDIAPJPCDDJ; // 0x34
	public float FKILBDDEPCG; // 0x40
	public float MHAEDLIJFOC; // 0x44
	public Vector3 CIIBADFCFHN; // 0x48
	public Vector3 JIBLKOEOAFG; // 0x54
	public Vector3 BDKGMEGEGAF; // 0x60

	// Properties
	public Player.DHOPOCELBFA BBKLPMHEHKK { get; set; }
	public Player.FMMPPDGAMIJ DHOPOCELBFA { get; }
	public JKLBHBEFFAI NIDOABONPDG { get; }
	public float BMOIBOJOCFG { get; set; }
	public float OENDGEHEHIB { get; set; }
	public bool EMPGMFELODH { get; }
	public bool LPPAENCAHNL { get; }
	public bool PLMCBHIGFEC { get; }
	public bool HMEKMBKLMCI { get; }
	public bool DMKOHLKJDPB { get; }
	public bool DBECPOGADNH { get; }
	public bool ADMDPEKFLMF { get; }
	public bool DMKDKJHPFBB { get; }
	public bool DOCLLOEPMEK { get; }
	public bool LDBDPKJLEMF { get; }
	public bool MNMFBAEHDMB { get; }
	public bool IAOHNMAMDEP { get; }
	public bool IDDBBBDKKIE { get; }
	public bool MNNJECCNOBC { get; }
	public bool DKLACILENHO { get; }
	public bool GAMAOGNCJFL { get; }
	public bool NNFNFNGFKLC { get; }
	public bool HJIGLBCDNJP { get; }
	public bool LOEGPFBEMHE { get; }
	public bool AOHKFLAABIH { get; }
	public bool ACGBHMACAGL { get; }
	public bool DAIBFGHCGDN { get; }
	public bool LBFIKJGEMKK { get; }
	public bool NDOOGIGMOKB { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5D0DF94 Offset: 0x5D0DF94 VA: 0x5D0DF94
	public Player.DHOPOCELBFA OANCMGMKICC() { }

	[CompilerGenerated]
	// RVA: 0x5D0DF9C Offset: 0x5D0DF9C VA: 0x5D0DF9C
	private void MIGLMLNKJME(Player.DHOPOCELBFA JMBIHKHIHFF) { }

	// RVA: 0x5D0DFA4 Offset: 0x5D0DFA4 VA: 0x5D0DFA4
	public Player.FMMPPDGAMIJ OAEABOHGKNE() { }

	// RVA: 0x5D0E098 Offset: 0x5D0E098 VA: 0x5D0E098
	public JKLBHBEFFAI AJCKNDFGDIH() { }

	// RVA: 0x5D0E180 Offset: 0x5D0E180 VA: 0x5D0E180
	public float PNGPDLELNKD() { }

	// RVA: 0x5D0E1D8 Offset: 0x5D0E1D8 VA: 0x5D0E1D8
	public void HNAGPMMDKGJ(float JMBIHKHIHFF) { }

	// RVA: 0x5D0E244 Offset: 0x5D0E244 VA: 0x5D0E244
	public float BAOMCCFPFDE() { }

	// RVA: 0x5D0E29C Offset: 0x5D0E29C VA: 0x5D0E29C
	public void PEGGECOIHHN(float JMBIHKHIHFF) { }

	// RVA: 0x5D0E308 Offset: 0x5D0E308 VA: 0x5D0E308
	public bool FNOCCOLJJJE() { }

	// RVA: 0x5D0E3AC Offset: 0x5D0E3AC VA: 0x5D0E3AC
	public bool JKDNALFNNMN() { }

	// RVA: 0x5D0E42C Offset: 0x5D0E42C VA: 0x5D0E42C
	public bool FHAGHMKNOLO() { }

	// RVA: 0x5D0E4DC Offset: 0x5D0E4DC VA: 0x5D0E4DC
	public bool JGCNANHPHIO() { }

	// RVA: 0x5D0E55C Offset: 0x5D0E55C VA: 0x5D0E55C
	public bool FIAOBDNHKBF() { }

	// RVA: 0x5D0E5E0 Offset: 0x5D0E5E0 VA: 0x5D0E5E0
	public bool BPJLKDJAPEF() { }

	// RVA: 0x5D0E704 Offset: 0x5D0E704 VA: 0x5D0E704
	public bool DADAHNPAKCM() { }

	// RVA: 0x5D0E788 Offset: 0x5D0E788 VA: 0x5D0E788
	public bool DLJOJFAFJNG() { }

	// RVA: 0x5D0E814 Offset: 0x5D0E814 VA: 0x5D0E814
	public bool IIEPCJECNHB() { }

	// RVA: 0x5D0E8A0 Offset: 0x5D0E8A0 VA: 0x5D0E8A0
	public bool IPPFLNIOOFH() { }

	// RVA: 0x5D0E924 Offset: 0x5D0E924 VA: 0x5D0E924
	public bool LJPDPNFFNBP() { }

	// RVA: 0x5D0E9FC Offset: 0x5D0E9FC VA: 0x5D0E9FC
	public bool AIPGNFCMBJE() { }

	// RVA: 0x5D0EA80 Offset: 0x5D0EA80 VA: 0x5D0EA80
	public bool NNANIMOGIEP() { }

	// RVA: 0x5D0EB04 Offset: 0x5D0EB04 VA: 0x5D0EB04
	public bool EMPKKLLOJDA() { }

	// RVA: 0x5D0EB88 Offset: 0x5D0EB88 VA: 0x5D0EB88
	public bool KFGAJMOAMPI() { }

	// RVA: 0x5D0EC0C Offset: 0x5D0EC0C VA: 0x5D0EC0C
	public bool FMLELPLLHOO() { }

	// RVA: 0x5D0EC8C Offset: 0x5D0EC8C VA: 0x5D0EC8C
	public bool AHNDKOIFFEJ() { }

	// RVA: 0x5D0ED10 Offset: 0x5D0ED10 VA: 0x5D0ED10
	public bool FCOGMOHJDHC() { }

	// RVA: 0x5D0ED94 Offset: 0x5D0ED94 VA: 0x5D0ED94
	public bool INILEADJIBK() { }

	// RVA: 0x5D0EDF8 Offset: 0x5D0EDF8 VA: 0x5D0EDF8
	public bool ABDBPEBMPEI() { }

	// RVA: 0x5D0EE5C Offset: 0x5D0EE5C VA: 0x5D0EE5C
	public bool PGEIOPNPCIJ() { }

	// RVA: 0x5D0EEE0 Offset: 0x5D0EEE0 VA: 0x5D0EEE0
	public bool CIIAEPGENLN() { }

	// RVA: 0x5D0EF84 Offset: 0x5D0EF84 VA: 0x5D0EF84
	public bool DDDILCGODBP() { }

	// RVA: 0x5D0F004 Offset: 0x5D0F004 VA: 0x5D0F004
	public bool HCMLPHBAGKD() { }

	// RVA: 0x5D0F068 Offset: 0x5D0F068 VA: 0x5D0F068
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D0F1D0 Offset: 0x5D0F1D0 VA: 0x5D0F1D0
	public void DFNKHLHKJDO(Player.DHOPOCELBFA MIGJDKNOKIF) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum JOAGNBOJAEG // TypeDefIndex: 33981
{

	// Fields
	public int value__; // 0x0
	public const Player.JOAGNBOJAEG NotApplicable = 0;
	public const Player.JOAGNBOJAEG SurfaceMismatch = 1;
	public const Player.JOAGNBOJAEG Valid = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BFBENBCOOEB // TypeDefIndex: 33982
{

	// Fields
	public int value__; // 0x0
	public const Player.BFBENBCOOEB BUFF_DOT = 1;
	public const Player.BFBENBCOOEB BUFF_SKIN = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HMLDBIELBHL // TypeDefIndex: 33983
{

	// Fields
	protected BitArrayBoolean EHCNFCJJGNJ; // 0x10
	private HashSet<uint> KJHNEBIMHOH; // 0x18
	private Action KPJOCIAILIL; // 0x20
	private Action DGJCGJMAFAO; // 0x28

	// Methods

	// RVA: 0x5D0F2F4 Offset: 0x5D0F2F4 VA: 0x5D0F2F4 Slot: 4
	public virtual void IOHEBJIHNHB() { }

	// RVA: 0x5D0F38C Offset: 0x5D0F38C VA: 0x5D0F38C
	public void EEPFILNNJAL(Action MGLJKIMEDPL) { }

	// RVA: 0x5D0F3FC Offset: 0x5D0F3FC VA: 0x5D0F3FC
	public static bool BFPOOEPICCJ(Player.HMLDBIELBHL EIBNDNKFOLI) { }

	// RVA: 0x5D0F4BC Offset: 0x5D0F4BC VA: 0x5D0F4BC Slot: 5
	public virtual void NLLDFKKIABL(uint MKAGLAHMEAL) { }

	// RVA: 0x5D0F628 Offset: 0x5D0F628 VA: 0x5D0F628 Slot: 6
	public virtual void IOCAMJHLKBI(uint MKAGLAHMEAL) { }

	// RVA: 0x5D0F784 Offset: 0x5D0F784 VA: 0x5D0F784
	public void GGIKJIGAOCN(bool JKPNKCCDFAC, uint MKAGLAHMEAL) { }

	// RVA: 0x5D0F834 Offset: 0x5D0F834 VA: 0x5D0F834
	public void JNHJFPFADAH(uint MABNMDCDBOG) { }

	// RVA: 0x5D0F9E0 Offset: 0x5D0F9E0 VA: 0x5D0F9E0
	public void NCDEFKLPLKH(uint MABNMDCDBOG) { }

	// RVA: 0x5D0FB3C Offset: 0x5D0FB3C VA: 0x5D0FB3C
	public void FPPNOPDHCDK(bool JKPNKCCDFAC, uint MABNMDCDBOG) { }

	// RVA: 0x5D0FBC8 Offset: 0x5D0FBC8 VA: 0x5D0FBC8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LIOMFGFMCIA // TypeDefIndex: 33984
{

	// Fields
	public int value__; // 0x0
	public const Player.LIOMFGFMCIA CityHeroBoy = 0;
	public const Player.LIOMFGFMCIA RaSenSRK = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AOMPGLODGIH // TypeDefIndex: 33985
{

	// Fields
	public int value__; // 0x0
	public const Player.AOMPGLODGIH InValid = 0;
	public const Player.AOMPGLODGIH NBDash = 1;
	public const Player.AOMPGLODGIH NBSplit = 2;
	public const Player.AOMPGLODGIH CityHeroBoy = 3;
	public const Player.AOMPGLODGIH Scout = 4;
	public const Player.AOMPGLODGIH Naru2NBGPPainUniversalPull = 5;
	public const Player.AOMPGLODGIH IIV_GP_PURPLE_Ball = 6;
	public const Player.AOMPGLODGIH IIV_GP_Boxing = 7;
	public const Player.AOMPGLODGIH IIV_GP_1v1 = 8;
	public const Player.AOMPGLODGIH NB1RE_GP_Defence = 9;
	public const Player.AOMPGLODGIH JSGhost = 10;
	public const Player.AOMPGLODGIH InvincibleTransform = 11;
	public const Player.AOMPGLODGIH RaSenSRK = 12;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum JNNEFELIEEO // TypeDefIndex: 33986
{

	// Fields
	public int value__; // 0x0
	public const Player.JNNEFELIEEO InValid = 0;
	public const Player.JNNEFELIEEO NBDash = 1;
	public const Player.JNNEFELIEEO NBSplit = 2;
	public const Player.JNNEFELIEEO Scout = 3;
	public const Player.JNNEFELIEEO Naru2NBGPPainUniversalPull = 4;
	public const Player.JNNEFELIEEO IIV_GP_PURPLE_Ball = 5;
	public const Player.JNNEFELIEEO IIV_GP_Boxing = 6;
	public const Player.JNNEFELIEEO IIV_GP_1v1 = 7;
	public const Player.JNNEFELIEEO FreeViewCamera = 8;
	public const Player.JNNEFELIEEO GB_GP_Gulag = 9;
	public const Player.JNNEFELIEEO RaSenSRK = 10;
	public const Player.JNNEFELIEEO NB1RE_GP_Defence = 11;
	public const Player.JNNEFELIEEO JSGhost = 12;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FFPJPPLCGFN // TypeDefIndex: 33987
{

	// Fields
	public int value__; // 0x0
	public const Player.FFPJPPLCGFN InValid = 0;
	public const Player.FFPJPPLCGFN JSGhost = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CAGOKLDOFCD // TypeDefIndex: 33988
{

	// Fields
	public int value__; // 0x0
	public const Player.CAGOKLDOFCD InValid = 0;
	public const Player.CAGOKLDOFCD IIV_GP_PURPLE_Ball = 1;
	public const Player.CAGOKLDOFCD IIV_GP_1v1 = 2;
	public const Player.CAGOKLDOFCD FreeViewCamera = 3;
	public const Player.CAGOKLDOFCD GB_GP_Gulag = 4;
	public const Player.CAGOKLDOFCD JSGhost = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MOOBKMEDOEO // TypeDefIndex: 33989
{

	// Fields
	public int value__; // 0x0
	public const Player.MOOBKMEDOEO InValid = 0;
	public const Player.MOOBKMEDOEO NBSplit = 1;
	public const Player.MOOBKMEDOEO ActionSkill = 2;
	public const Player.MOOBKMEDOEO Absorb = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OKMDDKNMGKM // TypeDefIndex: 33990
{

	// Fields
	public int value__; // 0x0
	public const Player.OKMDDKNMGKM InValid = 0;
	public const Player.OKMDDKNMGKM IIV_GP_PURPLE_Ball = 1;
	public const Player.OKMDDKNMGKM IIV_GP_1v1 = 2;
	public const Player.OKMDDKNMGKM FreeViewCamera = 3;
	public const Player.OKMDDKNMGKM GB_GP_Gulag = 4;
	public const Player.OKMDDKNMGKM JSGhost = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FPFGNEJEOJE // TypeDefIndex: 33991
{

	// Fields
	public int value__; // 0x0
	public const Player.FPFGNEJEOJE InValid = 0;
	public const Player.FPFGNEJEOJE IIV_GP_PURPLE_Ball = 1;
	public const Player.FPFGNEJEOJE IIV_GP_Boxing = 2;
	public const Player.FPFGNEJEOJE Stealth = 3;
	public const Player.FPFGNEJEOJE IIV_GP_1v1 = 4;
	public const Player.FPFGNEJEOJE NB1RE_GP_Defence = 5;
	public const Player.FPFGNEJEOJE JSGhost = 6;
	public const Player.FPFGNEJEOJE NetherWorldTransition = 7;
	public const Player.FPFGNEJEOJE InvincibleTransform = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class KLDIAMABPHM : Player.HMLDBIELBHL // TypeDefIndex: 33993
{

	// Fields
	protected Player HEGNGKMMKJG; // 0x30
	protected BitArrayBoolean CFBBOCBBKMK; // 0x38
	public Dictionary<uint, HashSet<uint>> FJFNKLJFAMD; // 0x40
	public Dictionary<uint, Player.KLDIAMABPHM.LFFLKAPNAGG> KBFKJMNJGCP; // 0x48
	protected HashSet<uint> FPPHCCPFBGB; // 0x50

	// Methods

	// RVA: 0x5D0FBD0 Offset: 0x5D0FBD0 VA: 0x5D0FBD0
	public void NLKFMNFGMOA(Player EBJFCDMDKEM) { }

	// RVA: 0x5D0FC40 Offset: 0x5D0FC40 VA: 0x5D0FC40 Slot: 4
	public override void IOHEBJIHNHB() { }

	// RVA: 0x5D0FCE0 Offset: 0x5D0FCE0 VA: 0x5D0FCE0
	public void MMKNGIFAFMO(uint MKAGLAHMEAL, List<uint> OHBJEALECAJ, bool NCPEKFFCKCI = true) { }

	// RVA: 0x5D10074 Offset: 0x5D10074 VA: 0x5D10074
	public void PBNAAHCBCCL(uint MKAGLAHMEAL) { }

	// RVA: 0x5D10170 Offset: 0x5D10170 VA: 0x5D10170 Slot: 5
	public override void NLLDFKKIABL(uint MKAGLAHMEAL) { }

	// RVA: 0x5D1025C Offset: 0x5D1025C VA: 0x5D1025C Slot: 6
	public override void IOCAMJHLKBI(uint MKAGLAHMEAL) { }

	// RVA: 0x5D10434 Offset: 0x5D10434 VA: 0x5D10434
	public bool AJKKIINGNGP(LGDPEFPFOBK GEJJCKLJBDB) { }

	// RVA: 0x5D106E4 Offset: 0x5D106E4 VA: 0x5D106E4
	public void JPNKEFJDCMK(uint MKAGLAHMEAL, float KNKIKOIJDDF) { }

	// RVA: 0x5D10864 Offset: 0x5D10864 VA: 0x5D10864
	public float DAJHNPALOPB() { }

	// RVA: 0x5D10AE4 Offset: 0x5D10AE4 VA: 0x5D10AE4
	public bool DNJNHKIIFMH(LGDPEFPFOBK GEJJCKLJBDB) { }

	// RVA: 0x5D10CB4 Offset: 0x5D10CB4 VA: 0x5D10CB4
	public void .ctor() { }

	// RVA: 0x5D10CBC Offset: 0x5D10CBC VA: 0x5D10CBC
	public void <>iFixBaseProxy_IOHEBJIHNHB() { }

	// RVA: 0x5D10CC0 Offset: 0x5D10CC0 VA: 0x5D10CC0
	public void <>iFixBaseProxy_NLLDFKKIABL(uint P0) { }

	// RVA: 0x5D10CC4 Offset: 0x5D10CC4 VA: 0x5D10CC4
	public void <>iFixBaseProxy_IOCAMJHLKBI(uint P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LFFLKAPNAGG // TypeDefIndex: 33992
{

	// Fields
	public uint PNNJKFJEELG; // 0x10
	public float PABIAABPEIG; // 0x14
	public float FJGICFGPJDE; // 0x18

	// Methods

	// RVA: 0x5D1085C Offset: 0x5D1085C VA: 0x5D1085C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum OBCJEJEEIGN // TypeDefIndex: 33994
{

	// Fields
	public int value__; // 0x0
	public const Player.OBCJEJEEIGN InValid = 0;
	public const Player.OBCJEJEEIGN NBDash = 1;
	public const Player.OBCJEJEEIGN NBSplit = 2;
	public const Player.OBCJEJEEIGN Naru2NBGPPainUniversalPull = 3;
	public const Player.OBCJEJEEIGN IIV_GP_PURPLE_Ball = 4;
	public const Player.OBCJEJEEIGN IIV_GP_Boxing = 5;
	public const Player.OBCJEJEEIGN RaSenSRK = 6;
	public const Player.OBCJEJEEIGN NB1RE_GP_Defence = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECLPJILFHGP // TypeDefIndex: 33995
{

	// Fields
	public int value__; // 0x0
	public const Player.ECLPJILFHGP NBDash = 0;
	public const Player.ECLPJILFHGP CityHeroBoy = 1;
	public const Player.ECLPJILFHGP IIV_GP_Boxing = 2;
	public const Player.ECLPJILFHGP NB1RE_GP_Defence = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MNAEIPANOOG // TypeDefIndex: 33996
{

	// Fields
	public int value__; // 0x0
	public const Player.MNAEIPANOOG CityHeroBoy = 0;
	public const Player.MNAEIPANOOG NB1RE_GP_Defence = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MKIPAJLDJAI // TypeDefIndex: 33997
{

	// Fields
	public int value__; // 0x0
	public const Player.MKIPAJLDJAI InValid = 0;
	public const Player.MKIPAJLDJAI NBSplit = 1;
	public const Player.MKIPAJLDJAI IIV_GP_PURPLE_Ball = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LCINEMDNEBC // TypeDefIndex: 33998
{

	// Fields
	public int value__; // 0x0
	public const Player.LCINEMDNEBC NBDash = 0;
	public const Player.LCINEMDNEBC NBSplit = 1;
	public const Player.LCINEMDNEBC CityHeroBoy = 2;
	public const Player.LCINEMDNEBC IIV_GP_Boxing = 3;
	public const Player.LCINEMDNEBC ForceTutorial = 4;
	public const Player.LCINEMDNEBC FreeViewCamera = 5;
	public const Player.LCINEMDNEBC RaSenSRK = 6;
	public const Player.LCINEMDNEBC NB1RE_GP_Defence = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ONLNCEEFABD // TypeDefIndex: 33999
{

	// Fields
	public HMGPJFPFGNN CPCMNMPLDGE; // 0x10
	public ILinkTwoPointEffect PMFCIBINOPN; // 0x28

	// Methods

	// RVA: 0x5D10CC8 Offset: 0x5D10CC8 VA: 0x5D10CC8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EBDEOHGGDGH : GEvent // TypeDefIndex: 34000
{

	// Fields
	public Player OFLDPDCLHEC; // 0x10
	public Player.FMMPPDGAMIJ CFGBMPGBIME; // 0x18
	public Player.FMMPPDGAMIJ AICBIFOBBGA; // 0x1C

	// Methods

	// RVA: 0x5D10CD0 Offset: 0x5D10CD0 VA: 0x5D10CD0
	public void ABHCFALJGHO(Player EBJFCDMDKEM, Player.FMMPPDGAMIJ JFPMEAGNLHN, Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D10D5C Offset: 0x5D10D5C VA: 0x5D10D5C
	public void IOHEBJIHNHB() { }

	// RVA: 0x5D10DCC Offset: 0x5D10DCC VA: 0x5D10DCC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MKEPIHCHMJF // TypeDefIndex: 34001
{

	// Fields
	public int value__; // 0x0
	public const Player.MKEPIHCHMJF Normal = 0;
	public const Player.MKEPIHCHMJF Jump = 1;
	public const Player.MKEPIHCHMJF Fall = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class DHOPOCELBFA // TypeDefIndex: 34002
{

	// Fields
	protected JKLBHBEFFAI BNFHMOOALBD; // 0x10
	[CompilerGenerated]
	private Player <NPLGDPBPNIM>k__BackingField; // 0x18

	// Properties
	protected Player OJFPLOFMLHL { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5D10DD4 Offset: 0x5D10DD4 VA: 0x5D10DD4
	protected Player NKAEGKDHLPP() { }

	[CompilerGenerated]
	// RVA: 0x5D10DDC Offset: 0x5D10DDC VA: 0x5D10DDC
	private void ONKDPFDNACK(Player JMBIHKHIHFF) { }

	// RVA: 0x5D07494 Offset: 0x5D07494 VA: 0x5D07494
	public void .ctor(Player CPPADHGBCEG) { }

	//  Slot: 4
	public abstract Player.FMMPPDGAMIJ HKBNNKGFKNI();

	// RVA: 0x5D0E128 Offset: 0x5D0E128 VA: 0x5D0E128
	public JKLBHBEFFAI PLDLDBGNGJA() { }

	// RVA: 0x5D10DE4 Offset: 0x5D10DE4 VA: 0x5D10DE4
	public void POHDEINNDOA(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1107C Offset: 0x5D1107C VA: 0x5D1107C
	public void JEOEKAAAMDJ(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1120C Offset: 0x5D1120C VA: 0x5D1120C
	public void MNICJGJAAAI(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D10E88 Offset: 0x5D10E88 VA: 0x5D10E88
	protected void DJOHPPNFCMN(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D11180 Offset: 0x5D11180 VA: 0x5D11180
	protected void PDLBEJGPCAN(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D0779C Offset: 0x5D0779C VA: 0x5D0779C Slot: 5
	protected virtual void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D0762C Offset: 0x5D0762C VA: 0x5D0762C Slot: 6
	protected virtual void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D112EC Offset: 0x5D112EC VA: 0x5D112EC Slot: 7
	protected virtual void CIKNNKNPEMM(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D07970 Offset: 0x5D07970 VA: 0x5D07970 Slot: 8
	protected virtual void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1135C Offset: 0x5D1135C VA: 0x5D1135C Slot: 9
	protected virtual bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D113C0 Offset: 0x5D113C0 VA: 0x5D113C0
	protected bool GBLBNDKOOND(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class LOJKGOIPMJA : Player.DHOPOCELBFA // TypeDefIndex: 34003
{

	// Methods

	// RVA: 0x5D11458 Offset: 0x5D11458 VA: 0x5D11458
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1148C Offset: 0x5D1148C VA: 0x5D1148C Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D114E8 Offset: 0x5D114E8 VA: 0x5D114E8 Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D11594 Offset: 0x5D11594 VA: 0x5D11594 Slot: 7
	protected override void CIKNNKNPEMM(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D12BF4 Offset: 0x5D12BF4 VA: 0x5D12BF4 Slot: 8
	protected override void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D146F8 Offset: 0x5D146F8 VA: 0x5D146F8
	private void ABDAMOCMGOE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D139B8 Offset: 0x5D139B8 VA: 0x5D139B8
	private void JEENEBJOPJE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1378C Offset: 0x5D1378C VA: 0x5D1378C
	private void EIHDPFOKANG(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D149CC Offset: 0x5D149CC VA: 0x5D149CC Slot: 10
	protected virtual void LLOFGCIIICM(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D12F30 Offset: 0x5D12F30 VA: 0x5D12F30
	private void GHBINNKPKMF(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1310C Offset: 0x5D1310C VA: 0x5D1310C
	private void KBGADBKPLBH(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D13464 Offset: 0x5D13464 VA: 0x5D13464
	private void EPKEIACMDAH(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D14404 Offset: 0x5D14404 VA: 0x5D14404
	private void PMNACIFEGGO(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D14654 Offset: 0x5D14654 VA: 0x5D14654
	private void JEIPMEBBHDI(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D14770 Offset: 0x5D14770 VA: 0x5D14770
	private void ACNPOGGOIDC(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D14814 Offset: 0x5D14814 VA: 0x5D14814
	private void HFDDCJNIKFJ(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D12AC4 Offset: 0x5D12AC4 VA: 0x5D12AC4
	private void OPCDEIFACJK(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D11B84 Offset: 0x5D11B84 VA: 0x5D11B84
	private void DHMDFIDMACG(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D11840 Offset: 0x5D11840 VA: 0x5D11840
	private void IIOOOLDNBFP(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D11DF4 Offset: 0x5D11DF4 VA: 0x5D11DF4
	private void FIOKEKJBCJP(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1204C Offset: 0x5D1204C VA: 0x5D1204C
	private void NNAJEJPFMPL(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D12104 Offset: 0x5D12104 VA: 0x5D12104
	private void MCFFGGJOPED(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D126D8 Offset: 0x5D126D8 VA: 0x5D126D8
	private void OEAMMLBAKPH(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D127C4 Offset: 0x5D127C4 VA: 0x5D127C4
	private void IMGAHFGFGCJ(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D12A30 Offset: 0x5D12A30 VA: 0x5D12A30
	private void PJAJDGALAEL(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1286C Offset: 0x5D1286C VA: 0x5D1286C
	private void HPLIJIFDEMG(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D153D4 Offset: 0x5D153D4 VA: 0x5D153D4
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }

	// RVA: 0x5D15438 Offset: 0x5D15438 VA: 0x5D15438
	public void <>iFixBaseProxy_CIKNNKNPEMM(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D154A8 Offset: 0x5D154A8 VA: 0x5D154A8
	public void <>iFixBaseProxy_AGDMMLIBOHE(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class MCDFPGIJOMF : Player.DHOPOCELBFA // TypeDefIndex: 34004
{

	// Methods

	// RVA: 0x5D15518 Offset: 0x5D15518 VA: 0x5D15518
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1554C Offset: 0x5D1554C VA: 0x5D1554C Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D155AC Offset: 0x5D155AC VA: 0x5D155AC Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1598C Offset: 0x5D1598C VA: 0x5D1598C Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D15C70 Offset: 0x5D15C70 VA: 0x5D15C70 Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D15CF0 Offset: 0x5D15CF0 VA: 0x5D15CF0 Slot: 8
	protected override void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D16990 Offset: 0x5D16990 VA: 0x5D16990 Slot: 10
	protected virtual void LLOFGCIIICM(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D171B4 Offset: 0x5D171B4 VA: 0x5D171B4 Slot: 11
	protected virtual void EHKKHDEELJH(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D173F8 Offset: 0x5D173F8 VA: 0x5D173F8 Slot: 12
	protected virtual void BKLPJNEJDPM(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1765C Offset: 0x5D1765C VA: 0x5D1765C Slot: 13
	protected virtual void JABPBFGBLJL(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D161D4 Offset: 0x5D161D4 VA: 0x5D161D4
	private void GDEFBBEIDCK(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1637C Offset: 0x5D1637C VA: 0x5D1637C
	private void DJKHGAMNCAM(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D16004 Offset: 0x5D16004 VA: 0x5D16004
	private void BAOFMDMEHFI(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D164A8 Offset: 0x5D164A8 VA: 0x5D164A8
	private void HPCCFBNAPFF(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D16774 Offset: 0x5D16774 VA: 0x5D16774
	private void EKIGCHMEOCG(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D16894 Offset: 0x5D16894 VA: 0x5D16894
	private void JENNOPPCIBC(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D15F58 Offset: 0x5D15F58 VA: 0x5D15F58
	private void HFDDCJNIKFJ(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D17700 Offset: 0x5D17700 VA: 0x5D17700
	private void OPCDEIFACJK(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1658C Offset: 0x5D1658C VA: 0x5D1658C
	private void GAJGHHJOKKB(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D177AC Offset: 0x5D177AC VA: 0x5D177AC
	private void LHLGEKKLEBO() { }

	// RVA: 0x5D17998 Offset: 0x5D17998 VA: 0x5D17998 Slot: 7
	protected override void CIKNNKNPEMM(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D17C74 Offset: 0x5D17C74 VA: 0x5D17C74
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D17CD0 Offset: 0x5D17CD0 VA: 0x5D17CD0
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D17D2C Offset: 0x5D17D2C VA: 0x5D17D2C
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }

	// RVA: 0x5D17D90 Offset: 0x5D17D90 VA: 0x5D17D90
	public void <>iFixBaseProxy_AGDMMLIBOHE(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D17E00 Offset: 0x5D17E00 VA: 0x5D17E00
	public void <>iFixBaseProxy_CIKNNKNPEMM(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class OEDAAOPEMPN : Player.DHOPOCELBFA // TypeDefIndex: 34005
{

	// Methods

	// RVA: 0x5D17E70 Offset: 0x5D17E70 VA: 0x5D17E70
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D17EA4 Offset: 0x5D17EA4 VA: 0x5D17EA4 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D17F04 Offset: 0x5D17F04 VA: 0x5D17F04 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D184BC Offset: 0x5D184BC VA: 0x5D184BC Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D188EC Offset: 0x5D188EC VA: 0x5D188EC
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D18948 Offset: 0x5D18948 VA: 0x5D18948
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class IHKCMIPLKNB : Player.DHOPOCELBFA // TypeDefIndex: 34006
{

	// Methods

	// RVA: 0x5D189A4 Offset: 0x5D189A4 VA: 0x5D189A4
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D189AC Offset: 0x5D189AC VA: 0x5D189AC Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D18A0C Offset: 0x5D18A0C VA: 0x5D18A0C Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D18A88 Offset: 0x5D18A88 VA: 0x5D18A88 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D18DA0 Offset: 0x5D18DA0 VA: 0x5D18DA0 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D19018 Offset: 0x5D19018 VA: 0x5D19018
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }

	// RVA: 0x5D19020 Offset: 0x5D19020 VA: 0x5D19020
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D19028 Offset: 0x5D19028 VA: 0x5D19028
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class JIOGDPAFPCH : Player.DHOPOCELBFA // TypeDefIndex: 34007
{

	// Methods

	// RVA: 0x5D19030 Offset: 0x5D19030 VA: 0x5D19030
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D19038 Offset: 0x5D19038 VA: 0x5D19038 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D19098 Offset: 0x5D19098 VA: 0x5D19098 Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D19110 Offset: 0x5D19110 VA: 0x5D19110 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D19398 Offset: 0x5D19398 VA: 0x5D19398 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D19578 Offset: 0x5D19578 VA: 0x5D19578
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }

	// RVA: 0x5D19580 Offset: 0x5D19580 VA: 0x5D19580
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D19588 Offset: 0x5D19588 VA: 0x5D19588
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MIPFPKDCKNE : Player.DHOPOCELBFA // TypeDefIndex: 34008
{

	// Methods

	// RVA: 0x5D19590 Offset: 0x5D19590 VA: 0x5D19590
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D19598 Offset: 0x5D19598 VA: 0x5D19598 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D195F8 Offset: 0x5D195F8 VA: 0x5D195F8 Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D19668 Offset: 0x5D19668 VA: 0x5D19668 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D197CC Offset: 0x5D197CC VA: 0x5D197CC Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D19B54 Offset: 0x5D19B54 VA: 0x5D19B54 Slot: 8
	protected override void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D19C2C Offset: 0x5D19C2C VA: 0x5D19C2C
	private void JDEHMKLDKPC(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1B00C Offset: 0x5D1B00C VA: 0x5D1B00C
	private void DKMIGHLMDPM(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1A554 Offset: 0x5D1A554 VA: 0x5D1A554
	private void DCKAECMCCKK(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1B0B4 Offset: 0x5D1B0B4 VA: 0x5D1B0B4
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }

	// RVA: 0x5D1B0BC Offset: 0x5D1B0BC VA: 0x5D1B0BC
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1B0C4 Offset: 0x5D1B0C4 VA: 0x5D1B0C4
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1B0CC Offset: 0x5D1B0CC VA: 0x5D1B0CC
	public void <>iFixBaseProxy_AGDMMLIBOHE(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DNJMFGJDHKD : Player.DHOPOCELBFA // TypeDefIndex: 34009
{

	// Fields
	private bool HCGGGIAJLDA; // 0x20

	// Methods

	// RVA: 0x5D1B0D4 Offset: 0x5D1B0D4 VA: 0x5D1B0D4
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1B0DC Offset: 0x5D1B0DC VA: 0x5D1B0DC Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D1B13C Offset: 0x5D1B13C VA: 0x5D1B13C Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1B588 Offset: 0x5D1B588 VA: 0x5D1B588 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D1BB00 Offset: 0x5D1BB00 VA: 0x5D1BB00
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1BB08 Offset: 0x5D1BB08 VA: 0x5D1BB08
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class DAMALDCMALN : Player.DHOPOCELBFA // TypeDefIndex: 34010
{

	// Methods

	// RVA: 0x5D1BB10 Offset: 0x5D1BB10 VA: 0x5D1BB10
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1BB18 Offset: 0x5D1BB18 VA: 0x5D1BB18 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D1BB78 Offset: 0x5D1BB78 VA: 0x5D1BB78 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1BE50 Offset: 0x5D1BE50 VA: 0x5D1BE50 Slot: 8
	protected override void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1C218 Offset: 0x5D1C218 VA: 0x5D1C218 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D1C420 Offset: 0x5D1C420 VA: 0x5D1C420 Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1C494 Offset: 0x5D1C494 VA: 0x5D1C494
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1C49C Offset: 0x5D1C49C VA: 0x5D1C49C
	public void <>iFixBaseProxy_AGDMMLIBOHE(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D1C4A4 Offset: 0x5D1C4A4 VA: 0x5D1C4A4
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1C4AC Offset: 0x5D1C4AC VA: 0x5D1C4AC
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class JMHCJANCOFJ : Player.DHOPOCELBFA // TypeDefIndex: 34011
{

	// Methods

	// RVA: 0x5D1C4B4 Offset: 0x5D1C4B4 VA: 0x5D1C4B4
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1C4BC Offset: 0x5D1C4BC VA: 0x5D1C4BC Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D1C51C Offset: 0x5D1C51C VA: 0x5D1C51C Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1C700 Offset: 0x5D1C700 VA: 0x5D1C700 Slot: 8
	protected override void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1C83C Offset: 0x5D1C83C VA: 0x5D1C83C Slot: 7
	protected override void CIKNNKNPEMM(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1C978 Offset: 0x5D1C978 VA: 0x5D1C978 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D1CAD0 Offset: 0x5D1CAD0 VA: 0x5D1CAD0 Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1CB44 Offset: 0x5D1CB44 VA: 0x5D1CB44
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1CB4C Offset: 0x5D1CB4C VA: 0x5D1CB4C
	public void <>iFixBaseProxy_AGDMMLIBOHE(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D1CB54 Offset: 0x5D1CB54 VA: 0x5D1CB54
	public void <>iFixBaseProxy_CIKNNKNPEMM(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D1CB5C Offset: 0x5D1CB5C VA: 0x5D1CB5C
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1CB64 Offset: 0x5D1CB64 VA: 0x5D1CB64
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FCCIKBMPFCB : Player.DHOPOCELBFA // TypeDefIndex: 34012
{

	// Methods

	// RVA: 0x5D1CB6C Offset: 0x5D1CB6C VA: 0x5D1CB6C
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1CB74 Offset: 0x5D1CB74 VA: 0x5D1CB74 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D1CBD4 Offset: 0x5D1CBD4 VA: 0x5D1CBD4 Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1CC50 Offset: 0x5D1CC50 VA: 0x5D1CC50 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1D124 Offset: 0x5D1D124 VA: 0x5D1D124 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D1D4B8 Offset: 0x5D1D4B8 VA: 0x5D1D4B8 Slot: 8
	protected override void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1DE04 Offset: 0x5D1DE04 VA: 0x5D1DE04 Slot: 7
	protected override void CIKNNKNPEMM(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1D5C8 Offset: 0x5D1D5C8 VA: 0x5D1D5C8
	private void HGCMADKOIOH(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1D718 Offset: 0x5D1D718 VA: 0x5D1D718
	private void NMIJNHHGLMK(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1DB64 Offset: 0x5D1DB64 VA: 0x5D1DB64
	private void IAGIOEIBGJJ(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1D8A0 Offset: 0x5D1D8A0 VA: 0x5D1D8A0
	private void DIBAGPFEOGM(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1E264 Offset: 0x5D1E264 VA: 0x5D1E264
	private void MPLBANLIGIE(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1DEE4 Offset: 0x5D1DEE4 VA: 0x5D1DEE4
	private void HDAHBGOLEAH(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1E308 Offset: 0x5D1E308 VA: 0x5D1E308
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }

	// RVA: 0x5D1E310 Offset: 0x5D1E310 VA: 0x5D1E310
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1E318 Offset: 0x5D1E318 VA: 0x5D1E318
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1E320 Offset: 0x5D1E320 VA: 0x5D1E320
	public void <>iFixBaseProxy_AGDMMLIBOHE(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D1E328 Offset: 0x5D1E328 VA: 0x5D1E328
	public void <>iFixBaseProxy_CIKNNKNPEMM(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FGLLHJLEFOA : Player.DHOPOCELBFA // TypeDefIndex: 34013
{

	// Methods

	// RVA: 0x5D1E330 Offset: 0x5D1E330 VA: 0x5D1E330
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1E338 Offset: 0x5D1E338 VA: 0x5D1E338 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HDCJGPLFKDO : Player.DHOPOCELBFA // TypeDefIndex: 34014
{

	// Methods

	// RVA: 0x5D1E398 Offset: 0x5D1E398 VA: 0x5D1E398
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1E3A0 Offset: 0x5D1E3A0 VA: 0x5D1E3A0 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D1E400 Offset: 0x5D1E400 VA: 0x5D1E400 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1E4F0 Offset: 0x5D1E4F0 VA: 0x5D1E4F0 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D1E5E0 Offset: 0x5D1E5E0 VA: 0x5D1E5E0
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1E5E8 Offset: 0x5D1E5E8 VA: 0x5D1E5E8
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class BIBGFBLLKJM : Player.DHOPOCELBFA // TypeDefIndex: 34015
{

	// Methods

	// RVA: 0x5D1E5F0 Offset: 0x5D1E5F0 VA: 0x5D1E5F0
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1E5F8 Offset: 0x5D1E5F8 VA: 0x5D1E5F8 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D1E658 Offset: 0x5D1E658 VA: 0x5D1E658 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1E748 Offset: 0x5D1E748 VA: 0x5D1E748 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D1E838 Offset: 0x5D1E838 VA: 0x5D1E838
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1E840 Offset: 0x5D1E840 VA: 0x5D1E840
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HPNPHJCKHDM : Player.DHOPOCELBFA // TypeDefIndex: 34016
{

	// Methods

	// RVA: 0x5D1E848 Offset: 0x5D1E848 VA: 0x5D1E848
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1E850 Offset: 0x5D1E850 VA: 0x5D1E850 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D1E8B0 Offset: 0x5D1E8B0 VA: 0x5D1E8B0 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1E9A0 Offset: 0x5D1E9A0 VA: 0x5D1E9A0 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D1EA90 Offset: 0x5D1EA90 VA: 0x5D1EA90
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1EA98 Offset: 0x5D1EA98 VA: 0x5D1EA98
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GHNCPJPJEPC : Player.DHOPOCELBFA // TypeDefIndex: 34017
{

	// Methods

	// RVA: 0x5D1EAA0 Offset: 0x5D1EAA0 VA: 0x5D1EAA0
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1EAA8 Offset: 0x5D1EAA8 VA: 0x5D1EAA8 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D1EB08 Offset: 0x5D1EB08 VA: 0x5D1EB08 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1EBF8 Offset: 0x5D1EBF8 VA: 0x5D1EBF8 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D1ECE8 Offset: 0x5D1ECE8 VA: 0x5D1ECE8 Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1ED58 Offset: 0x5D1ED58 VA: 0x5D1ED58 Slot: 8
	protected override void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1EE04 Offset: 0x5D1EE04 VA: 0x5D1EE04 Slot: 10
	protected virtual void LLOFGCIIICM(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1EFDC Offset: 0x5D1EFDC VA: 0x5D1EFDC
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1EFE4 Offset: 0x5D1EFE4 VA: 0x5D1EFE4
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1EFEC Offset: 0x5D1EFEC VA: 0x5D1EFEC
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }

	// RVA: 0x5D1EFF4 Offset: 0x5D1EFF4 VA: 0x5D1EFF4
	public void <>iFixBaseProxy_AGDMMLIBOHE(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AJANLJBFGIK : Player.DHOPOCELBFA // TypeDefIndex: 34018
{

	// Methods

	// RVA: 0x5D1EFFC Offset: 0x5D1EFFC VA: 0x5D1EFFC
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1F004 Offset: 0x5D1F004 VA: 0x5D1F004 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D1F064 Offset: 0x5D1F064 VA: 0x5D1F064 Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1F0D0 Offset: 0x5D1F0D0 VA: 0x5D1F0D0 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1F160 Offset: 0x5D1F160 VA: 0x5D1F160 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D1F1F0 Offset: 0x5D1F1F0 VA: 0x5D1F1F0
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }

	// RVA: 0x5D1F1F8 Offset: 0x5D1F1F8 VA: 0x5D1F1F8
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1F200 Offset: 0x5D1F200 VA: 0x5D1F200
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class IEBEMIOLKDO : Player.DHOPOCELBFA // TypeDefIndex: 34019
{

	// Methods

	// RVA: 0x5D1F208 Offset: 0x5D1F208 VA: 0x5D1F208
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1F210 Offset: 0x5D1F210 VA: 0x5D1F210 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D1F270 Offset: 0x5D1F270 VA: 0x5D1F270 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D1F358 Offset: 0x5D1F358 VA: 0x5D1F358 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1F42C Offset: 0x5D1F42C VA: 0x5D1F42C Slot: 7
	protected override void CIKNNKNPEMM(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1F4A4 Offset: 0x5D1F4A4 VA: 0x5D1F4A4 Slot: 8
	protected override void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1F794 Offset: 0x5D1F794 VA: 0x5D1F794 Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D1F58C Offset: 0x5D1F58C VA: 0x5D1F58C
	private void CECMEHKPNEB(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1F6A4 Offset: 0x5D1F6A4 VA: 0x5D1F6A4
	private void EAPELCOPPEN(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1F71C Offset: 0x5D1F71C VA: 0x5D1F71C
	private void GKNFPAOMGLJ(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1F810 Offset: 0x5D1F810 VA: 0x5D1F810
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1F818 Offset: 0x5D1F818 VA: 0x5D1F818
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D1F820 Offset: 0x5D1F820 VA: 0x5D1F820
	public void <>iFixBaseProxy_CIKNNKNPEMM(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D1F828 Offset: 0x5D1F828 VA: 0x5D1F828
	public void <>iFixBaseProxy_AGDMMLIBOHE(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D1F830 Offset: 0x5D1F830 VA: 0x5D1F830
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GPKPGKGGDEK : Player.DHOPOCELBFA // TypeDefIndex: 34020
{

	// Methods

	// RVA: 0x5D1F838 Offset: 0x5D1F838 VA: 0x5D1F838
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D1F840 Offset: 0x5D1F840 VA: 0x5D1F840 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D1F8A0 Offset: 0x5D1F8A0 VA: 0x5D1F8A0 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D1FBA4 Offset: 0x5D1FBA4 VA: 0x5D1FBA4 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D1FDA0 Offset: 0x5D1FDA0 VA: 0x5D1FDA0 Slot: 8
	protected override void AGDMMLIBOHE(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D1FF1C Offset: 0x5D1FF1C VA: 0x5D1FF1C Slot: 7
	protected override void CIKNNKNPEMM(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D200C0 Offset: 0x5D200C0 VA: 0x5D200C0 Slot: 9
	protected override bool EGBLPMCGJAC(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D20140 Offset: 0x5D20140 VA: 0x5D20140
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D20148 Offset: 0x5D20148 VA: 0x5D20148
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D20150 Offset: 0x5D20150 VA: 0x5D20150
	public void <>iFixBaseProxy_AGDMMLIBOHE(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D20158 Offset: 0x5D20158 VA: 0x5D20158
	public void <>iFixBaseProxy_CIKNNKNPEMM(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D20160 Offset: 0x5D20160 VA: 0x5D20160
	public bool <>iFixBaseProxy_EGBLPMCGJAC(JKLBHBEFFAI P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HBGEBNNNLPK : Player.DHOPOCELBFA // TypeDefIndex: 34021
{

	// Methods

	// RVA: 0x5D20168 Offset: 0x5D20168 VA: 0x5D20168
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D20170 Offset: 0x5D20170 VA: 0x5D20170 Slot: 4
	public override Player.FMMPPDGAMIJ HKBNNKGFKNI() { }

	// RVA: 0x5D201D0 Offset: 0x5D201D0 VA: 0x5D201D0 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D20440 Offset: 0x5D20440 VA: 0x5D20440 Slot: 5
	protected override void HPECLKLODDP(Player.FMMPPDGAMIJ MIGJDKNOKIF) { }

	// RVA: 0x5D206C0 Offset: 0x5D206C0 VA: 0x5D206C0
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }

	// RVA: 0x5D206C8 Offset: 0x5D206C8 VA: 0x5D206C8
	public void <>iFixBaseProxy_HPECLKLODDP(Player.FMMPPDGAMIJ P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class GOBIAGLDJBP : Player.MCDFPGIJOMF // TypeDefIndex: 34022
{

	// Methods

	// RVA: 0x5D206D0 Offset: 0x5D206D0 VA: 0x5D206D0
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D206D8 Offset: 0x5D206D8 VA: 0x5D206D8 Slot: 12
	protected override void BKLPJNEJDPM(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D208D0 Offset: 0x5D208D0 VA: 0x5D208D0 Slot: 11
	protected override void EHKKHDEELJH(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D20A18 Offset: 0x5D20A18 VA: 0x5D20A18 Slot: 10
	protected override void LLOFGCIIICM(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D20A90 Offset: 0x5D20A90 VA: 0x5D20A90
	public void <>iFixBaseProxy_BKLPJNEJDPM(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D20A98 Offset: 0x5D20A98 VA: 0x5D20A98
	public void <>iFixBaseProxy_EHKKHDEELJH(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5D20AA0 Offset: 0x5D20AA0 VA: 0x5D20AA0
	public void <>iFixBaseProxy_LLOFGCIIICM(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class MBHGLOEDEOP : Player.DAMALDCMALN // TypeDefIndex: 34023
{

	// Methods

	// RVA: 0x5D20AA8 Offset: 0x5D20AA8 VA: 0x5D20AA8
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D20AB0 Offset: 0x5D20AB0 VA: 0x5D20AB0 Slot: 6
	protected override void PFMMNANCCHK(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D20CA0 Offset: 0x5D20CA0 VA: 0x5D20CA0
	public void <>iFixBaseProxy_PFMMNANCCHK(Player.FMMPPDGAMIJ P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class CGLBIGNBDHB : Player.LOJKGOIPMJA // TypeDefIndex: 34024
{

	// Methods

	// RVA: 0x5D20CA4 Offset: 0x5D20CA4 VA: 0x5D20CA4
	public void .ctor(Player CPPADHGBCEG) { }

	// RVA: 0x5D20CAC Offset: 0x5D20CAC VA: 0x5D20CAC Slot: 10
	protected override void LLOFGCIIICM(Player.FMMPPDGAMIJ JFPMEAGNLHN, JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D20D24 Offset: 0x5D20D24 VA: 0x5D20D24
	public void <>iFixBaseProxy_LLOFGCIIICM(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CFCBIBMBDBI : MulticastDelegate // TypeDefIndex: 34025
{

	// Methods

	// RVA: 0x5D21050 Offset: 0x5D21050 VA: 0x5D21050
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x5D21164 Offset: 0x5D21164 VA: 0x5D21164 Slot: 13
	public virtual void Invoke(Player EBJFCDMDKEM, NHAGBEDAOKH CNLDIBPAHOA, float BFLGDMDPLCA = 0, float DJJIKEJCNJG = 0);

	// RVA: 0x5D21178 Offset: 0x5D21178 VA: 0x5D21178 Slot: 14
	public virtual IAsyncResult BeginInvoke(Player EBJFCDMDKEM, NHAGBEDAOKH CNLDIBPAHOA, float BFLGDMDPLCA, float DJJIKEJCNJG, AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x5D2127C Offset: 0x5D2127C VA: 0x5D2127C Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class FJLGOBJDCBA : MulticastDelegate // TypeDefIndex: 34026
{

	// Methods

	// RVA: 0x5D215FC Offset: 0x5D215FC VA: 0x5D215FC
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x5D21710 Offset: 0x5D21710 VA: 0x5D21710 Slot: 13
	public virtual void Invoke(Player EBJFCDMDKEM, Player.FMMPPDGAMIJ EPFIBCFCEIM, Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI PGMCBPMHNMM, JKLBHBEFFAI GEFBNGGJDEA);

	// RVA: 0x5D21724 Offset: 0x5D21724 VA: 0x5D21724 Slot: 14
	public virtual IAsyncResult BeginInvoke(Player EBJFCDMDKEM, Player.FMMPPDGAMIJ EPFIBCFCEIM, Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI PGMCBPMHNMM, JKLBHBEFFAI GEFBNGGJDEA, AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x5D21838 Offset: 0x5D21838 VA: 0x5D21838 Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class DHHEOHBGFAN : MulticastDelegate // TypeDefIndex: 34027
{

	// Methods

	// RVA: 0x5D21C88 Offset: 0x5D21C88 VA: 0x5D21C88
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x5D21D9C Offset: 0x5D21D9C VA: 0x5D21D9C Slot: 13
	public virtual void Invoke(Player EBJFCDMDKEM, Vector3 MGKHONPDKDN, Quaternion KJODBCPDJGL, float JFNNEFJACOK);

	// RVA: 0x5D21DB0 Offset: 0x5D21DB0 VA: 0x5D21DB0 Slot: 14
	public virtual IAsyncResult BeginInvoke(Player EBJFCDMDKEM, Vector3 MGKHONPDKDN, Quaternion KJODBCPDJGL, float JFNNEFJACOK, AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x5D21ED4 Offset: 0x5D21ED4 VA: 0x5D21ED4 Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ODGOJDLNIME // TypeDefIndex: 34028
{

	// Fields
	public int value__; // 0x0
	public const Player.ODGOJDLNIME Unhitted = 0;
	public const Player.ODGOJDLNIME Hitted = 1;
	public const Player.ODGOJDLNIME FadeIn = 2;
	public const Player.ODGOJDLNIME FadeOut = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class CNMAFBMHCEE // TypeDefIndex: 34029
{

	// Fields
	public string ILDBOMMKFKA; // 0x10
	public string APIJOGPEFIK; // 0x18
	public UGCLogicEntity NHDCKFFNCEL; // 0x20
	public GameObject FPAACIMKIKB; // 0x28
	public Action<GameObject> NPCIINBMLFN; // 0x30
	public bool LIFEJDOCEGL; // 0x38
	public LLKBKJNHFAO OGJKABBDION; // 0x40
	public bool NAAFKIDEFBJ; // 0x48
	public bool KFNOCJAJFLM; // 0x49

	// Methods

	// RVA: 0x5D21EE0 Offset: 0x5D21EE0 VA: 0x5D21EE0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FDPFGOFGNMI // TypeDefIndex: 34030
{

	// Fields
	public int value__; // 0x0
	public const Player.FDPFGOFGNMI Enable = 0;
	public const Player.FDPFGOFGNMI Disable = 1;
	public const Player.FDPFGOFGNMI Invisible = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GKKGJHNIFKJ // TypeDefIndex: 34031
{

	// Fields
	public bool GMPCJPFPIPC; // 0x10
	public IIDEKDPFNEP DKEBKBBOKPJ; // 0x18

	// Methods

	// RVA: 0x5D21EE8 Offset: 0x5D21EE8 VA: 0x5D21EE8
	public void IOHEBJIHNHB() { }

	// RVA: 0x5D21F54 Offset: 0x5D21F54 VA: 0x5D21F54
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class UGCRigidbodyCollisionHandler : MonoBehaviour // TypeDefIndex: 34032
{

	// Fields
	private Player HEGNGKMMKJG; // 0x20

	// Methods

	// RVA: 0x5D21F5C Offset: 0x5D21F5C VA: 0x5D21F5C
	public void Init(Player EBJFCDMDKEM) { }

	// RVA: 0x5D21FCC Offset: 0x5D21FCC VA: 0x5D21FCC
	private void OnControllerColliderHit(ControllerColliderHit BPNJIGOPLNB) { }

	// RVA: 0x5D220C0 Offset: 0x5D220C0 VA: 0x5D220C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum IMBMLBIIPOD // TypeDefIndex: 34033
{

	// Fields
	public int value__; // 0x0
	public const Player.IMBMLBIIPOD None = 0;
	public const Player.IMBMLBIIPOD XRayShader = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface BBHNGGPAEMD // TypeDefIndex: 34034
{

	// Methods

	//  Slot: 0
	public abstract uint KGCLDJNIHFK();

	//  Slot: 1
	public abstract bool AFCAJNHKFOD(Player JHHLKBAABON);

	//  Slot: 2
	public abstract void JFMLKHCDMKG();

	//  Slot: 3
	public abstract float CDPHEPCMGEE();

	//  Slot: 4
	public abstract void JOJBHDBOOAO();

	//  Slot: 5
	public abstract void LKOGKCDAFCG();

	//  Slot: 6
	public abstract void BKNKNIGNMKP();

	//  Slot: 7
	public abstract void JJLEIOPMMAN();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IHCIBIOELFA // TypeDefIndex: 34035
{

	// Fields
	public uint FAGCMGIIEPL; // 0x10
	public uint KABEFMDJMKD; // 0x14
	public float IFPBPMCONIK; // 0x18
	public float JNFGABLBDPI; // 0x1C
	public float LFEPHKHPDGO; // 0x20
	public float ENOMGAJLLII; // 0x24
	public bool IGAEGOEDGKG; // 0x28
	public HMGPJFPFGNN AMGECKOICHK; // 0x30
	public IGIJDPKPEMD IBIPIAPAGGL; // 0x48
	public ResourceID HCAPLJNLFMI; // 0x50
	public string NMMICGBNBCF; // 0x58
	public float PABIAABPEIG; // 0x60

	// Methods

	// RVA: 0x5D220C8 Offset: 0x5D220C8 VA: 0x5D220C8
	public void .ctor(uint IEIIKCMBGJI, float LPFOFGOGOEL, float HJBOJPKAGEA, float LFLCFKIEFAG, float BKGJFNMBHMO, ResourceID EBDHFIDJBJB, string PEMEJKALPEL) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 34036
{

	// Fields
	public static readonly Player.<>c <>9; // 0x0
	public static Comparison<LBEGNBJCAOD> <>9__172_0; // 0x8
	public static Comparison<FOJDIENJPEP> <>9__187_0; // 0x10
	public static Action<float> <>9__2662_0; // 0x18
	public static Comparison<uint> <>9__3127_1; // 0x20
	public static Comparison<MHHNLEJBAJL> <>9__3127_0; // 0x28
	public static Comparison<MHHNLEJBAJL> <>9__3142_0; // 0x30
	public static Comparison<OEGGEFBGMNO> <>9__3224_0; // 0x38

	// Methods

	// RVA: 0x5D221E0 Offset: 0x5D221E0 VA: 0x5D221E0
	private static void .cctor() { }

	// RVA: 0x5D22244 Offset: 0x5D22244 VA: 0x5D22244
	public void .ctor() { }

	// RVA: 0x5D2224C Offset: 0x5D2224C VA: 0x5D2224C
	internal int GMPHNJMBDHJ(LBEGNBJCAOD PEPEEBKDHDJ, LBEGNBJCAOD JBIJFIGOFMH) { }

	// RVA: 0x5D22280 Offset: 0x5D22280 VA: 0x5D22280
	internal int BGFNCKOPPIP(FOJDIENJPEP PEPEEBKDHDJ, FOJDIENJPEP JBIJFIGOFMH) { }

	// RVA: 0x5D222B4 Offset: 0x5D222B4 VA: 0x5D222B4
	internal void BOINOCPIADP(float DKONFKCJICJ) { }

	// RVA: 0x5D2232C Offset: 0x5D2232C VA: 0x5D2232C
	internal int NDPGIPNFHDJ(uint ELODGGGIDLK, uint DBDDKHDHPBO) { }

	// RVA: 0x5D22358 Offset: 0x5D22358 VA: 0x5D22358
	internal int PJLICHHKCBO(MHHNLEJBAJL ELODGGGIDLK, MHHNLEJBAJL DBDDKHDHPBO) { }

	// RVA: 0x5D22384 Offset: 0x5D22384 VA: 0x5D22384
	internal int LCHDFBGKHCP(MHHNLEJBAJL ELODGGGIDLK, MHHNLEJBAJL DBDDKHDHPBO) { }

	// RVA: 0x5D223B0 Offset: 0x5D223B0 VA: 0x5D223B0
	internal int NCHNMGHCLEB(OEGGEFBGMNO ELODGGGIDLK, OEGGEFBGMNO DBDDKHDHPBO) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class POHHJMFLCPN // TypeDefIndex: 34037
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public ITransformNode HILILDJEPAL; // 0x18

	// Methods

	// RVA: 0x5D223DC Offset: 0x5D223DC VA: 0x5D223DC
	public void .ctor() { }

	// RVA: 0x5D223E4 Offset: 0x5D223E4 VA: 0x5D223E4
	internal void INDOGPMLCMG(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22404 Offset: 0x5D22404 VA: 0x5D22404
	internal void BNCDELLCBCK(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22424 Offset: 0x5D22424 VA: 0x5D22424
	internal void GNFHOHFILGC(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22444 Offset: 0x5D22444 VA: 0x5D22444
	internal void CMJDJIPAILG(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22464 Offset: 0x5D22464 VA: 0x5D22464
	internal void KIFAFINCHFN(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D224B0 Offset: 0x5D224B0 VA: 0x5D224B0
	internal void AJHBHHAAGKG(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D224D0 Offset: 0x5D224D0 VA: 0x5D224D0
	internal void NBKLCOHPFNM(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D224F0 Offset: 0x5D224F0 VA: 0x5D224F0
	internal void AEBFMOLMLCI(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22510 Offset: 0x5D22510 VA: 0x5D22510
	internal void EGCBPHNJOOK(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22530 Offset: 0x5D22530 VA: 0x5D22530
	internal void FPFAGECELGM(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22550 Offset: 0x5D22550 VA: 0x5D22550
	internal void ONKDEFNJEHH(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22570 Offset: 0x5D22570 VA: 0x5D22570
	internal void MDIDONMMBKC(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22590 Offset: 0x5D22590 VA: 0x5D22590
	internal void HBICKIGNCBB(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D225B0 Offset: 0x5D225B0 VA: 0x5D225B0
	internal void OGJDGOEDNBA(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D225D0 Offset: 0x5D225D0 VA: 0x5D225D0
	internal void PADMIIDKOCP(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D225F0 Offset: 0x5D225F0 VA: 0x5D225F0
	internal void NCMHDNGJCJD(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22610 Offset: 0x5D22610 VA: 0x5D22610
	internal void PJJOBCNEIIC(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22630 Offset: 0x5D22630 VA: 0x5D22630
	internal void AIFEPOIJAGG(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	// RVA: 0x5D22650 Offset: 0x5D22650 VA: 0x5D22650
	internal void AOBMEGLCCKD(Player.ADMNGLOGIDL DIBKHPCCFBE) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class EKCALDFABLK // TypeDefIndex: 34038
{

	// Fields
	public Player CPPADHGBCEG; // 0x10
	public Vector3 KBCGOIADFAF; // 0x18
	public float DAMGDDJLEHN; // 0x24

	// Methods

	// RVA: 0x5D22658 Offset: 0x5D22658 VA: 0x5D22658
	public void .ctor() { }

	// RVA: 0x5D22660 Offset: 0x5D22660 VA: 0x5D22660
	internal void ADADODEMOKE(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class BEKOFKAMKCO // TypeDefIndex: 34039
{

	// Fields
	public float OBIFJALCHCC; // 0x10
	public bool DHCDFGPLGMH; // 0x14
	public Player GNOIJAKDDPN; // 0x18

	// Methods

	// RVA: 0x5D227E0 Offset: 0x5D227E0 VA: 0x5D227E0
	public void .ctor() { }

	// RVA: 0x5D227E8 Offset: 0x5D227E8 VA: 0x5D227E8
	internal void BHEOOBHJKLG(uint DAEAJCJNEDP, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x5D22810 Offset: 0x5D22810 VA: 0x5D22810
	internal void IIFFDKIFGIL() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class DGNGBGHHCJJ // TypeDefIndex: 34040
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public LevelTeleportDoor OMPGOMDOBAJ; // 0x18
	public uint KMCEKOCGLNJ; // 0x20

	// Methods

	// RVA: 0x5D22A64 Offset: 0x5D22A64 VA: 0x5D22A64
	public void .ctor() { }

	// RVA: 0x5D22A6C Offset: 0x5D22A6C VA: 0x5D22A6C
	internal void MBCAJBAENHB() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class LKFOJNMCCGE // TypeDefIndex: 34041
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public Vehicle LMMICKKKMFH; // 0x18

	// Methods

	// RVA: 0x5D22A94 Offset: 0x5D22A94 VA: 0x5D22A94
	public void .ctor() { }

	// RVA: 0x5D22A9C Offset: 0x5D22A9C VA: 0x5D22A9C
	internal void NPOBHEIMIIJ() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class LJDFFAFGLHH // TypeDefIndex: 34042
{

	// Fields
	public EntityVisualEffectManager AGMJNJFIJOD; // 0x10
	public Player GNOIJAKDDPN; // 0x18

	// Methods

	// RVA: 0x5D22BA8 Offset: 0x5D22BA8 VA: 0x5D22BA8
	public void .ctor() { }

	// RVA: 0x5D22BB0 Offset: 0x5D22BB0 VA: 0x5D22BB0
	internal void DOJKJCKPMCK(uint CJIHFICCNHM, ResourceID BOMNLMGAFPG, GameObject DPNPLBPPFLE) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class DHONIPCBGIB // TypeDefIndex: 34043
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public bool BFAALHMGOHK; // 0x18

	// Methods

	// RVA: 0x5D22C00 Offset: 0x5D22C00 VA: 0x5D22C00
	public void .ctor() { }

	// RVA: 0x5D22C08 Offset: 0x5D22C08 VA: 0x5D22C08
	internal void AOIKOANBAGP() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class FOACLHKODDA // TypeDefIndex: 34044
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public ResourceID BPKHAGEHPGH; // 0x18
	public float HJBOJPKAGEA; // 0x1C

	// Methods

	// RVA: 0x5D22CEC Offset: 0x5D22CEC VA: 0x5D22CEC
	public void .ctor() { }

	// RVA: 0x5D22CF4 Offset: 0x5D22CF4 VA: 0x5D22CF4
	internal void NEGKIANKEDF() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class MLEKALIJEAB // TypeDefIndex: 34045
{

	// Fields
	public TransformData BAEEFHFKOJL; // 0x10
	public Player GNOIJAKDDPN; // 0x18
	public ResourceID MCDPKMKIMGO; // 0x20
	public EAvatarModelIngameType CEJDCIDIEEM; // 0x24
	public bool ONELPAKKLOD; // 0x28
	public Action<bool> PKDILIFGKIM; // 0x30

	// Methods

	// RVA: 0x5D22DAC Offset: 0x5D22DAC VA: 0x5D22DAC
	public void .ctor() { }

	// RVA: 0x5D22DB4 Offset: 0x5D22DB4 VA: 0x5D22DB4
	internal void NADPDGDDLBJ(bool FMFMFMFIAEO) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class COJCMFOKHGF // TypeDefIndex: 34046
{

	// Fields
	public TransformData BAEEFHFKOJL; // 0x10
	public Player GNOIJAKDDPN; // 0x18
	public ResourceID MCDPKMKIMGO; // 0x20
	public EAvatarModelIngameType CEJDCIDIEEM; // 0x24
	public bool ONELPAKKLOD; // 0x28
	public Action<bool> PKDILIFGKIM; // 0x30

	// Methods

	// RVA: 0x5D22F8C Offset: 0x5D22F8C VA: 0x5D22F8C
	public void .ctor() { }

	// RVA: 0x5D22F94 Offset: 0x5D22F94 VA: 0x5D22F94
	internal void LGIPLMAPIJJ(bool FMFMFMFIAEO) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class OHNAKPHPIGO // TypeDefIndex: 34047
{

	// Fields
	public TransformData BAEEFHFKOJL; // 0x10
	public Player GNOIJAKDDPN; // 0x18
	public ResourceID MCDPKMKIMGO; // 0x20
	public EAvatarModelIngameType OLLIFILGCDJ; // 0x24
	public bool ONELPAKKLOD; // 0x28
	public Action<bool> PKDILIFGKIM; // 0x30

	// Methods

	// RVA: 0x5D2316C Offset: 0x5D2316C VA: 0x5D2316C
	public void .ctor() { }

	// RVA: 0x5D23174 Offset: 0x5D23174 VA: 0x5D23174
	internal void ONHENCOFHGL(bool FMFMFMFIAEO) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class FKEGLAEJBEI // TypeDefIndex: 34048
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public AvatarTransformData HKIGNLKOEOB; // 0x18

	// Methods

	// RVA: 0x5D23338 Offset: 0x5D23338 VA: 0x5D23338
	public void .ctor() { }

	// RVA: 0x5D23340 Offset: 0x5D23340 VA: 0x5D23340
	internal void INJOMCIHLOD(uint MGLNGCPFCNP, ResourceID IJNPKCNDFGJ, GameObject NKIMHOHELFB) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class LLJIGJKIKCJ // TypeDefIndex: 34049
{

	// Fields
	public GameObject BIDKJNLKBJB; // 0x10
	public Player GNOIJAKDDPN; // 0x18

	// Methods

	// RVA: 0x5D23390 Offset: 0x5D23390 VA: 0x5D23390
	public void .ctor() { }

	// RVA: 0x5D23398 Offset: 0x5D23398 VA: 0x5D23398
	internal void MNPPENOGOGK(uint KBIIDBAKGBJ, ResourceID BPKHAGEHPGH, GameObject ADNLAKBPELK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class AFNBBNHICPC // TypeDefIndex: 34050
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public uint IMIKJCMAEEJ; // 0x18

	// Methods

	// RVA: 0x5D23610 Offset: 0x5D23610 VA: 0x5D23610
	public void .ctor() { }

	// RVA: 0x5D23618 Offset: 0x5D23618 VA: 0x5D23618
	internal void CDLMMGCMILC() { }

	// RVA: 0x5D23658 Offset: 0x5D23658 VA: 0x5D23658
	internal void MFFGJLOACGP() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class FJBJHCKNFDM // TypeDefIndex: 34051
{

	// Fields
	public HMGPJFPFGNN FOJGBPIKPAM; // 0x10

	// Methods

	// RVA: 0x5D2369C Offset: 0x5D2369C VA: 0x5D2369C
	public void .ctor() { }

	// RVA: 0x5D236A4 Offset: 0x5D236A4 VA: 0x5D236A4
	internal bool GEDOEKIKAAI(MGKHPOPPMGP ICEAKIFOLBB) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class KHPDKDHKHMP // TypeDefIndex: 34052
{

	// Fields
	public Action<bool> PEGDGIKINFJ; // 0x10
	public Player GNOIJAKDDPN; // 0x18
	public uint DMENAADNEIB; // 0x20
	public float IINLPKFDLCN; // 0x24

	// Methods

	// RVA: 0x5D23758 Offset: 0x5D23758 VA: 0x5D23758
	public void .ctor() { }

	// RVA: 0x5D23760 Offset: 0x5D23760 VA: 0x5D23760
	internal void KIPKEKFNALO(bool HMHDFCEFJJI) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class AFOPLKHAENI // TypeDefIndex: 34053
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public uint NIGFHEGHLIF; // 0x18
	public Nullable<Vector3> NAMFLEDCGNB; // 0x1C

	// Methods

	// RVA: 0x5D237EC Offset: 0x5D237EC VA: 0x5D237EC
	public void .ctor() { }

	// RVA: 0x5D237F4 Offset: 0x5D237F4 VA: 0x5D237F4
	internal void GIJKMOAGMAI(bool IMAAJFMLAEK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class IKFIMDKMKMI // TypeDefIndex: 34054
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public uint DEKJCDHOMCE; // 0x18
	public uint NAPDFKHPNGC; // 0x1C

	// Methods

	// RVA: 0x5D238B8 Offset: 0x5D238B8 VA: 0x5D238B8
	public void .ctor() { }

	// RVA: 0x5D238C0 Offset: 0x5D238C0 VA: 0x5D238C0
	internal void HAFMJNJEOGC(bool HMEIHEOKNPL) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PKHEFGEAIEE // TypeDefIndex: 34055
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public uint DEKJCDHOMCE; // 0x18
	public int DNFMKKPIIGK; // 0x1C
	public HMGPJFPFGNN HBHGHCJBMHP; // 0x20

	// Methods

	// RVA: 0x5D23A90 Offset: 0x5D23A90 VA: 0x5D23A90
	public void .ctor() { }

	// RVA: 0x5D23A98 Offset: 0x5D23A98 VA: 0x5D23A98
	internal void MMGEPBFAJMG(bool HMEIHEOKNPL) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class MLJBPLPLOOA // TypeDefIndex: 34056
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public uint KBIIDBAKGBJ; // 0x18
	public GameObject NKIMHOHELFB; // 0x20
	public List<BoneNameRef> AAFAGLJMBEP; // 0x28

	// Methods

	// RVA: 0x5D23CE4 Offset: 0x5D23CE4 VA: 0x5D23CE4
	public void .ctor() { }

	// RVA: 0x5D23CEC Offset: 0x5D23CEC VA: 0x5D23CEC
	internal void MMLKHEJMMAF() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class NPONFMBMJFK // TypeDefIndex: 34057
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public float MMAIICIGCAN; // 0x18
	public float KLIJCJHKBJH; // 0x1C
	public float EPMJKPEKKAH; // 0x20

	// Methods

	// RVA: 0x5D23D14 Offset: 0x5D23D14 VA: 0x5D23D14
	public void .ctor() { }

	// RVA: 0x5D23D1C Offset: 0x5D23D1C VA: 0x5D23D1C
	internal bool MMPHODNMKKE(DGJHNGMHEAG BHALEMFNGJN) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class MGHBLCJCCOP // TypeDefIndex: 34058
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public Player KHJBOLAOENH; // 0x18
	public uint HBPOJMNDCDH; // 0x20
	public int HHCIIONKMIC; // 0x24
	public bool AHPCFBBMODN; // 0x28
	public uint FFDBPLHHLMK; // 0x2C
	public HMGPJFPFGNN BDJFBDDFBDI; // 0x30
	public uint IFJJCIKDDAP; // 0x48

	// Methods

	// RVA: 0x5D23D44 Offset: 0x5D23D44 VA: 0x5D23D44
	public void .ctor() { }

	// RVA: 0x5D23D4C Offset: 0x5D23D4C VA: 0x5D23D4C
	internal void PHDFPDMBCNE(bool IMAAJFMLAEK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class LELKJELCPLC // TypeDefIndex: 34059
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public Camera PDELAEGKADJ; // 0x18

	// Methods

	// RVA: 0x5D23F64 Offset: 0x5D23F64 VA: 0x5D23F64
	public void .ctor() { }

	// RVA: 0x5D23F6C Offset: 0x5D23F6C VA: 0x5D23F6C
	internal void JEAHJFJDLGF(uint KBIIDBAKGBJ, ResourceID BPKHAGEHPGH, GameObject NKIMHOHELFB) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class EINDIPAKPGF // TypeDefIndex: 34060
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public uint NNGFFGLGNFF; // 0x18
	public uint DEKJCDHOMCE; // 0x1C
	public uint AFLOKFJINHC; // 0x20

	// Methods

	// RVA: 0x5D2418C Offset: 0x5D2418C VA: 0x5D2418C
	public void .ctor() { }

	// RVA: 0x5D24194 Offset: 0x5D24194 VA: 0x5D24194
	internal void BBLCBIFBAEG(bool IMAAJFMLAEK) { }

	// RVA: 0x5D24358 Offset: 0x5D24358 VA: 0x5D24358
	internal void KOFNDHJIING(LICIANELKII MKAGLAHMEAL) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class LNDJDLBFHJM // TypeDefIndex: 34061
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public uint PJNPMDCNNCA; // 0x18
	public uint AFLOKFJINHC; // 0x1C

	// Methods

	// RVA: 0x5D24478 Offset: 0x5D24478 VA: 0x5D24478
	public void .ctor() { }

	// RVA: 0x5D24480 Offset: 0x5D24480 VA: 0x5D24480
	internal void PEKDCPKLIMP(bool IMAAJFMLAEK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class FPNNFAHCOAL // TypeDefIndex: 34062
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public uint PJNPMDCNNCA; // 0x18

	// Methods

	// RVA: 0x5D24560 Offset: 0x5D24560 VA: 0x5D24560
	public void .ctor() { }

	// RVA: 0x5D24568 Offset: 0x5D24568 VA: 0x5D24568
	internal void FPOFHEGOGAF() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PFNLEPANJOI // TypeDefIndex: 34063
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public byte JDOPEEHDGCO; // 0x18

	// Methods

	// RVA: 0x5D2458C Offset: 0x5D2458C VA: 0x5D2458C
	public void .ctor() { }

	// RVA: 0x5D24594 Offset: 0x5D24594 VA: 0x5D24594
	internal void FGDDEECNOLA() { }

	// RVA: 0x5D245D4 Offset: 0x5D245D4 VA: 0x5D245D4
	internal void CFLPOLNBPGA() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class JIEFCDBAMEG // TypeDefIndex: 34064
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public ManagedVisualInstanceHolder.OnManagedInstanceAttached FCPONCJLMDH; // 0x18

	// Methods

	// RVA: 0x5D24638 Offset: 0x5D24638 VA: 0x5D24638
	public void .ctor() { }

	// RVA: 0x5D24640 Offset: 0x5D24640 VA: 0x5D24640
	internal void GBFKCPEIGKB(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class JEPFPPJLJOF // TypeDefIndex: 34065
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public DGLEHNKHGAB EAGECFPGCCI; // 0x18

	// Methods

	// RVA: 0x5D246B8 Offset: 0x5D246B8 VA: 0x5D246B8
	public void .ctor() { }

	// RVA: 0x5D246C0 Offset: 0x5D246C0 VA: 0x5D246C0
	internal void ENFBOLDLFGD(bool IMAAJFMLAEK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class HMPAELEFAFP // TypeDefIndex: 34066
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public DGLEHNKHGAB EAGECFPGCCI; // 0x18
	public HMGPJFPFGNN KPBLHGILBJJ; // 0x20

	// Methods

	// RVA: 0x5D247E4 Offset: 0x5D247E4 VA: 0x5D247E4
	public void .ctor() { }

	// RVA: 0x5D247EC Offset: 0x5D247EC VA: 0x5D247EC
	internal void FLKHNOKJLBD(bool IMAAJFMLAEK) { }

	// RVA: 0x5D24978 Offset: 0x5D24978 VA: 0x5D24978
	internal void PKPEPOEBPNL() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class KCKJHHKEHNJ // TypeDefIndex: 34067
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public Player IFGKCEHGDAA; // 0x18
	public CollectionSuperEmote FBCBPPHDCHI; // 0x20

	// Methods

	// RVA: 0x5D24A08 Offset: 0x5D24A08 VA: 0x5D24A08
	public void .ctor() { }

	// RVA: 0x5D24A10 Offset: 0x5D24A10 VA: 0x5D24A10
	internal void DHEICFEHACC(bool IMAAJFMLAEK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class KIFMBIFFFBP // TypeDefIndex: 34068
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public CollectionSuperEmote FBCBPPHDCHI; // 0x18
	public DGLEHNKHGAB EAGECFPGCCI; // 0x20

	// Methods

	// RVA: 0x5D24AD0 Offset: 0x5D24AD0 VA: 0x5D24AD0
	public void .ctor() { }

	// RVA: 0x5D24AD8 Offset: 0x5D24AD8 VA: 0x5D24AD8
	internal void AMCBDOHFJEO(bool IMAAJFMLAEK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class GCCEDMAPECM // TypeDefIndex: 34069
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public int MMFKBJDMOJB; // 0x18

	// Methods

	// RVA: 0x5D24C2C Offset: 0x5D24C2C VA: 0x5D24C2C
	public void .ctor() { }

	// RVA: 0x5D24C34 Offset: 0x5D24C34 VA: 0x5D24C34
	internal void NLFFJABMEIE(GameObject NFCGLCAAPME) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class CKIKKNFCDIF // TypeDefIndex: 34070
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public ResourceID BKKCCBICFCA; // 0x18

	// Methods

	// RVA: 0x5D24C5C Offset: 0x5D24C5C VA: 0x5D24C5C
	public void .ctor() { }

	// RVA: 0x5D24C64 Offset: 0x5D24C64 VA: 0x5D24C64
	internal void LLJLFCACCBO(uint EIECGJDANGA, bool HMEIHEOKNPL, Object NIJFPAELNGO) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class JGBFDFJFGNJ // TypeDefIndex: 34071
{

	// Fields
	public HashSet<int> COFONJKKBHF; // 0x10

	// Methods

	// RVA: 0x5D24F04 Offset: 0x5D24F04 VA: 0x5D24F04
	public void .ctor() { }

	// RVA: 0x5D24F0C Offset: 0x5D24F0C VA: 0x5D24F0C
	internal bool KDKDEFJNOAJ(DGJHNGMHEAG BHALEMFNGJN) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class ABIGBOCICAI // TypeDefIndex: 34072
{

	// Fields
	public Player GNOIJAKDDPN; // 0x10
	public bool GFDJKNMKFGI; // 0x18
	public HashSet<int> COFONJKKBHF; // 0x20

	// Methods

	// RVA: 0x5D24FCC Offset: 0x5D24FCC VA: 0x5D24FCC
	public void .ctor() { }

	// RVA: 0x5D24FD4 Offset: 0x5D24FD4 VA: 0x5D24FD4
	internal bool DNENFPLCCGL(DGJHNGMHEAG BHALEMFNGJN) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class KBGDGEKJKPA : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34073
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20
	public Vector3 ENGPMANLEAP; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D2518C Offset: 0x5D2518C VA: 0x5D2518C
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D251B8 Offset: 0x5D251B8 VA: 0x5D251B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D251BC Offset: 0x5D251BC VA: 0x5D251BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D25394 Offset: 0x5D25394 VA: 0x5D25394 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D2539C Offset: 0x5D2539C VA: 0x5D2539C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D253DC Offset: 0x5D253DC VA: 0x5D253DC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class KICEBODPFKL : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34074
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20
	public Vector3 ENGPMANLEAP; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D253E4 Offset: 0x5D253E4 VA: 0x5D253E4
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D25410 Offset: 0x5D25410 VA: 0x5D25410 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D25414 Offset: 0x5D25414 VA: 0x5D25414 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D256A8 Offset: 0x5D256A8 VA: 0x5D256A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D256B0 Offset: 0x5D256B0 VA: 0x5D256B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D256F0 Offset: 0x5D256F0 VA: 0x5D256F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class LAICGCHGAPP : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34075
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D256F8 Offset: 0x5D256F8 VA: 0x5D256F8
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D25724 Offset: 0x5D25724 VA: 0x5D25724 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D25728 Offset: 0x5D25728 VA: 0x5D25728 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D25B3C Offset: 0x5D25B3C VA: 0x5D25B3C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D25B44 Offset: 0x5D25B44 VA: 0x5D25B44 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D25B84 Offset: 0x5D25B84 VA: 0x5D25B84 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class CMAHBGENPFB : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34076
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D25B8C Offset: 0x5D25B8C VA: 0x5D25B8C
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D25BB8 Offset: 0x5D25BB8 VA: 0x5D25BB8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D25BBC Offset: 0x5D25BBC VA: 0x5D25BBC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D25DDC Offset: 0x5D25DDC VA: 0x5D25DDC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D25DE4 Offset: 0x5D25DE4 VA: 0x5D25DE4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D25E24 Offset: 0x5D25E24 VA: 0x5D25E24 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class GKPCDJOCECE : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34077
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D25E2C Offset: 0x5D25E2C VA: 0x5D25E2C
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D25E58 Offset: 0x5D25E58 VA: 0x5D25E58 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D25E5C Offset: 0x5D25E5C VA: 0x5D25E5C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D25F48 Offset: 0x5D25F48 VA: 0x5D25F48 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D25F50 Offset: 0x5D25F50 VA: 0x5D25F50 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D25F90 Offset: 0x5D25F90 VA: 0x5D25F90 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PICOGFEOKHP : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34078
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public BaseGame NEKJJCNKBKC; // 0x20
	public EventDispatcher JCFIPKBPJKP; // 0x28
	public Player.LJHFPAPOOIN HPDEEAFNDKH; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D25F98 Offset: 0x5D25F98 VA: 0x5D25F98
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D25FC4 Offset: 0x5D25FC4 VA: 0x5D25FC4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D25FC8 Offset: 0x5D25FC8 VA: 0x5D25FC8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D26264 Offset: 0x5D26264 VA: 0x5D26264 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D2626C Offset: 0x5D2626C VA: 0x5D2626C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D262AC Offset: 0x5D262AC VA: 0x5D262AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class GODEOPINMPK : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34079
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20
	private GameObject IBOLDMNFABL; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D262B4 Offset: 0x5D262B4 VA: 0x5D262B4
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D262E0 Offset: 0x5D262E0 VA: 0x5D262E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D262E4 Offset: 0x5D262E4 VA: 0x5D262E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D2683C Offset: 0x5D2683C VA: 0x5D2683C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D26844 Offset: 0x5D26844 VA: 0x5D26844 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D26884 Offset: 0x5D26884 VA: 0x5D26884 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class MOPGKJJDJCN : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34080
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20
	private HGLGCJPLLHH CDADJHFJIDF; // 0x28
	private Animator AOALEKNBJGE; // 0x30
	private bool MJCFBJECNNC; // 0x38
	private FlightData NDMGBLDBBKB; // 0x40
	private PreviewTeamFlightView HGKCNGBJEBB; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D2688C Offset: 0x5D2688C VA: 0x5D2688C
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D268B8 Offset: 0x5D268B8 VA: 0x5D268B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D268BC Offset: 0x5D268BC VA: 0x5D268BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D272FC Offset: 0x5D272FC VA: 0x5D272FC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D27304 Offset: 0x5D27304 VA: 0x5D27304 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D27344 Offset: 0x5D27344 VA: 0x5D27344 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class FHAIDKICDNO : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34081
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D2734C Offset: 0x5D2734C VA: 0x5D2734C
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D27378 Offset: 0x5D27378 VA: 0x5D27378 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D2737C Offset: 0x5D2737C VA: 0x5D2737C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D27438 Offset: 0x5D27438 VA: 0x5D27438 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D27440 Offset: 0x5D27440 VA: 0x5D27440 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D27480 Offset: 0x5D27480 VA: 0x5D27480 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class NOJGJGHCFDA : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34082
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D27488 Offset: 0x5D27488 VA: 0x5D27488
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D274B4 Offset: 0x5D274B4 VA: 0x5D274B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D274B8 Offset: 0x5D274B8 VA: 0x5D274B8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D27574 Offset: 0x5D27574 VA: 0x5D27574 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D2757C Offset: 0x5D2757C VA: 0x5D2757C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D275BC Offset: 0x5D275BC VA: 0x5D275BC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class HPEDGICBMPK : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34083
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public PreviewTeamFlightView APKDHKMCGAC; // 0x20
	public Player GNOIJAKDDPN; // 0x28
	public FlightData BFHDAPFDCNC; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D275C4 Offset: 0x5D275C4 VA: 0x5D275C4
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D275F0 Offset: 0x5D275F0 VA: 0x5D275F0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D275F4 Offset: 0x5D275F4 VA: 0x5D275F4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D27760 Offset: 0x5D27760 VA: 0x5D27760 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D27768 Offset: 0x5D27768 VA: 0x5D27768 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D277A8 Offset: 0x5D277A8 VA: 0x5D277A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class NKBCFIKOFHC : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34084
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20
	public int PJNPMDCNNCA; // 0x28
	public int AFLOKFJINHC; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D277B0 Offset: 0x5D277B0 VA: 0x5D277B0
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D277DC Offset: 0x5D277DC VA: 0x5D277DC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D277E0 Offset: 0x5D277E0 VA: 0x5D277E0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D27CB4 Offset: 0x5D27CB4 VA: 0x5D27CB4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D27CBC Offset: 0x5D27CBC VA: 0x5D27CBC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D27CFC Offset: 0x5D27CFC VA: 0x5D27CFC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class LDOGKIFJDLD : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34085
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D27D04 Offset: 0x5D27D04 VA: 0x5D27D04
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D27D30 Offset: 0x5D27D30 VA: 0x5D27D30 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D27D34 Offset: 0x5D27D34 VA: 0x5D27D34 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D27E78 Offset: 0x5D27E78 VA: 0x5D27E78 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D27E80 Offset: 0x5D27E80 VA: 0x5D27E80 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D27EC0 Offset: 0x5D27EC0 VA: 0x5D27EC0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class EAFIKIMDFLF : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34086
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20
	public uint DEMMNLMENKK; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D27EC8 Offset: 0x5D27EC8 VA: 0x5D27EC8
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D27EF4 Offset: 0x5D27EF4 VA: 0x5D27EF4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D27EF8 Offset: 0x5D27EF8 VA: 0x5D27EF8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D28288 Offset: 0x5D28288 VA: 0x5D28288 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D28290 Offset: 0x5D28290 VA: 0x5D28290 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D282D0 Offset: 0x5D282D0 VA: 0x5D282D0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PFMGGNDLIIA : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34087
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20
	public uint GKCLJFKFBNC; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D282D8 Offset: 0x5D282D8 VA: 0x5D282D8
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D28304 Offset: 0x5D28304 VA: 0x5D28304 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D28308 Offset: 0x5D28308 VA: 0x5D28308 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D284D0 Offset: 0x5D284D0 VA: 0x5D284D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D284D8 Offset: 0x5D284D8 VA: 0x5D284D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D28518 Offset: 0x5D28518 VA: 0x5D28518 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class OKLNGMMMLDO : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34088
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20
	public uint PODNFIGOHML; // 0x28
	private bool GCBAKNOOBKB; // 0x2C
	private LevelObjectPantherTruck AFMMODNMFPK; // 0x30
	private bool PJPNOEKJECO; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D28520 Offset: 0x5D28520 VA: 0x5D28520
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D2854C Offset: 0x5D2854C VA: 0x5D2854C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D28550 Offset: 0x5D28550 VA: 0x5D28550 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D28CE8 Offset: 0x5D28CE8 VA: 0x5D28CE8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D28CF0 Offset: 0x5D28CF0 VA: 0x5D28CF0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D28D30 Offset: 0x5D28D30 VA: 0x5D28D30 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class CAMFKFGBPHI : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34089
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20
	public uint HIHOKLNGMEP; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D28D38 Offset: 0x5D28D38 VA: 0x5D28D38
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D28D64 Offset: 0x5D28D64 VA: 0x5D28D64 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D28D68 Offset: 0x5D28D68 VA: 0x5D28D68 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D28F98 Offset: 0x5D28F98 VA: 0x5D28F98 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D28FA0 Offset: 0x5D28FA0 VA: 0x5D28FA0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D28FE0 Offset: 0x5D28FE0 VA: 0x5D28FE0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class DPENINABDEJ : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34090
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D28FE8 Offset: 0x5D28FE8 VA: 0x5D28FE8
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D29014 Offset: 0x5D29014 VA: 0x5D29014 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D29018 Offset: 0x5D29018 VA: 0x5D29018 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D292F4 Offset: 0x5D292F4 VA: 0x5D292F4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D292FC Offset: 0x5D292FC VA: 0x5D292FC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D2933C Offset: 0x5D2933C VA: 0x5D2933C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class HKDHPOOBMDB : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34091
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D29344 Offset: 0x5D29344 VA: 0x5D29344
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D29370 Offset: 0x5D29370 VA: 0x5D29370 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D29374 Offset: 0x5D29374 VA: 0x5D29374 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D29650 Offset: 0x5D29650 VA: 0x5D29650 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D29658 Offset: 0x5D29658 VA: 0x5D29658 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D29698 Offset: 0x5D29698 VA: 0x5D29698 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PJELAODJOJC : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34092
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D296A0 Offset: 0x5D296A0 VA: 0x5D296A0
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D296CC Offset: 0x5D296CC VA: 0x5D296CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D296D0 Offset: 0x5D296D0 VA: 0x5D296D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D29840 Offset: 0x5D29840 VA: 0x5D29840 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D29848 Offset: 0x5D29848 VA: 0x5D29848 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D29888 Offset: 0x5D29888 VA: 0x5D29888 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class GFDBCNEPMKL : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34093
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20
	public EPreparationTimerType NFGODEOKJDM; // 0x28
	public uint MGLNGCPFCNP; // 0x2C
	public uint NNGFFGLGNFF; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D29890 Offset: 0x5D29890 VA: 0x5D29890
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D298BC Offset: 0x5D298BC VA: 0x5D298BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D298C0 Offset: 0x5D298C0 VA: 0x5D298C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D29CC4 Offset: 0x5D29CC4 VA: 0x5D29CC4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D29CCC Offset: 0x5D29CCC VA: 0x5D29CCC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D29D0C Offset: 0x5D29D0C VA: 0x5D29D0C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class BLPGAJKJJCH : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34094
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public Player GNOIJAKDDPN; // 0x20
	private HGLGCJPLLHH CDADJHFJIDF; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5D29D14 Offset: 0x5D29D14 VA: 0x5D29D14
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5D29D40 Offset: 0x5D29D40 VA: 0x5D29D40 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5D29D44 Offset: 0x5D29D44 VA: 0x5D29D44 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5D29F38 Offset: 0x5D29F38 VA: 0x5D29F38 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5D29F40 Offset: 0x5D29F40 VA: 0x5D29F40 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5D29F80 Offset: 0x5D29F80 VA: 0x5D29F80 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
