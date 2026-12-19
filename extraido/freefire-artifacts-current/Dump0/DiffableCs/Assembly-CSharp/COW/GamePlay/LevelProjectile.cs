// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelProjectile : BaseLevelObject // TypeDefIndex: 35789
{

	// Fields
	private LayerMask PCFBFNELLKH; // 0x138
	private Vector3 LBAIPJHKKCE; // 0x13C
	private Vector3 BAODOMCHOLJ; // 0x148
	private float CDIPMKJFFAE; // 0x154
	private static readonly float GNPOGAFELCF; // 0x0
	private bool ILLEFKEJKPF; // 0x158
	private JNHPMNJDKEN IEFKFCPGDGH; // 0x160
	private JNHPMNJDKEN ODIJHGMNAOI; // 0x168
	private JNHPMNJDKEN DCHJCJLMAKB; // 0x170
	private INLOKDLLJIC IKKBHMEDBCN; // 0x178
	private bool HEMEMAMFBJK; // 0x180
	private float JPHEPGPIFFH; // 0x184
	private float NHNNLLLKKLH; // 0x188
	protected JIDCIAGPGFB OFFCLGEJFCH; // 0x190
	private Vector3 PAONGAFEDHH; // 0x198
	private Func<Collider, bool> NEGKGDDMPBC; // 0x1A8
	private Func<Collider, bool> BLAGKFNOAHN; // 0x1B0
	private uint PLBNKFGEOIN; // 0x1B8
	private uint CNAIINDLKLF; // 0x1BC
	private bool MAIMMHDLBEP; // 0x1C0
	private float JBHDFONNBLH; // 0x1C4
	private float LBAOPDCNLHK; // 0x1C8
	private bool CPAKEHGIEPD; // 0x1CC
	private bool OLBHIHLJEFC; // 0x1CD
	private bool EMFENGBFDBK; // 0x1CE
	private float GAALINBJLHE; // 0x1D0
	private float KBAECOLHOGM; // 0x1D4
	private float AFOCKKPCGFH; // 0x1D8
	private float LMLAIIHBMGN; // 0x1DC
	private uint OAJFBBAJIML; // 0x1E0
	public bool m_LocalExplode; // 0x1E4
	private bool LMIDPKNHOPO; // 0x1E5
	private uint JAMMDNNIALB; // 0x1E8
	private const float PBFLAKLJION = 0.001;
	private float FAAGPCFEDJE; // 0x1EC
	private TrailRenderer ECKCKGOONEN; // 0x1F0
	private EntityVisualEffectManager DLMIOJOPPGI; // 0x1F8
	private Dictionary<int, uint> PEDJLINIHPL; // 0x200
	protected LevelProjectile.EJGDMMFDIOC DLKKMKNAIDE; // 0x208
	private int DIBIHLGCLEE; // 0x2B8
	public Projectile m_projectile; // 0x2C0
	private uint DNKKMGKMAFM; // 0x2C8
	private GameObject BJMBMIMFJMB; // 0x2D0
	private GameObject PINOMOFNNAN; // 0x2D8
	private const string JGHANEOPDBL = "bone_RightArm";
	private const string BCDFIDCOCKK = "bone_LeftArm";
	private float JMKEOAHIDIH; // 0x2E0
	private ResourceID HCAOMIDKPNN; // 0x2E4
	private ResourceID PMHPKCPDNBF; // 0x2E8
	private ResourceID LGOKGGCDGJJ; // 0x2EC
	private List<float> GDDNCGFPBNO; // 0x2F0
	private int[] CNFMDBPAKMF; // 0x2F8
	private float[] GAEMKPCENGF; // 0x300
	private List<JNHPMNJDKEN> IFOBNILAFJI; // 0x308
	private List<JNHPMNJDKEN> JNOMLIIAIIB; // 0x310
	private static Func<Collider, bool> HEMJNACBNHH; // 0x8
	private bool MKMJODILHBJ; // 0x318
	private int BCFAICGNPDD; // 0x31C
	private float FBDPFHIMGDA; // 0x320
	private float ADKGPGFHFON; // 0x324
	private float IKAFDELEOGF; // 0x328
	private float FLOFGCPLKIH; // 0x32C
	private float EPCBBCDBMIO; // 0x330
	private float MFNBKMLDDED; // 0x334
	private float GBPHHLOEOJA; // 0x338
	private float IEABDEOIGKF; // 0x33C
	private float NEMDMCJOHDJ; // 0x340
	private float PCNCDGEDIGJ; // 0x344
	private ResourceID BOPJBHAFCOC; // 0x348

	// Properties
	private JNHPMNJDKEN NEAPPILAPLI { get; }
	private JNHPMNJDKEN AOHNCBEAKEO { get; }
	public INLOKDLLJIC GIIPOBKNKEG { get; set; }
	public HMGPJFPFGNN OJFPLOFMLHL { get; }

	// Methods

	// RVA: 0x6512400 Offset: 0x6512400 VA: 0x6512400 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x6512554 Offset: 0x6512554 VA: 0x6512554
	private JNHPMNJDKEN OMDNHCMHOGD() { }

	// RVA: 0x6512618 Offset: 0x6512618 VA: 0x6512618
	private JNHPMNJDKEN EHEGLPLOGGO() { }

	// RVA: 0x65126DC Offset: 0x65126DC VA: 0x65126DC
	private static VisualEffectLoadMethod LLPOPBFMOJI() { }

	// RVA: 0x6512788 Offset: 0x6512788 VA: 0x6512788
	public EntityVisualEffectManager GetVisualEffectManager() { }

	// RVA: 0x6512818 Offset: 0x6512818 VA: 0x6512818
	public void CancelOrDetachEntityVisualEffect(LevelProjectile.ADAHCNCLGOP LJODGNIEKLL) { }

	// RVA: 0x6512A20 Offset: 0x6512A20 VA: 0x6512A20
	public void set_GData(INLOKDLLJIC JMBIHKHIHFF) { }

	// RVA: 0x6512F94 Offset: 0x6512F94 VA: 0x6512F94
	public INLOKDLLJIC get_GData() { }

	// RVA: 0x6512FEC Offset: 0x6512FEC VA: 0x6512FEC
	public HMGPJFPFGNN get_Owner() { }

	// RVA: 0x651305C Offset: 0x651305C VA: 0x651305C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x65130E4 Offset: 0x65130E4 VA: 0x65130E4 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6512C98 Offset: 0x6512C98 VA: 0x6512C98
	private void CHOADBEENCN() { }

	// RVA: 0x6513164 Offset: 0x6513164 VA: 0x6513164
	private void BEBEIJGKGFL() { }

	// RVA: 0x65132B4 Offset: 0x65132B4 VA: 0x65132B4
	public void SetLocalData(uint KJGBNAGNBIM, Vector3 ENGPMANLEAP, LevelProjectile.EJGDMMFDIOC AEADFIJJOMF, float EAEOFDEMINO = -1, bool ABLNNMFECAH = false, bool FFOPMFOJDHJ = true, float NNHMHBKAEHP = 999) { }

	// RVA: 0x6514160 Offset: 0x6514160 VA: 0x6514160
	public void SetGrenadeDataScale(Player EBJFCDMDKEM) { }

	// RVA: 0x651361C Offset: 0x651361C VA: 0x651361C
	private int KEPGHAOHOOI(LevelProjectile.EJGDMMFDIOC AEADFIJJOMF) { }

	// RVA: 0x6514350 Offset: 0x6514350 VA: 0x6514350
	public void SetGrenadeDataScaleDetail(float DBKHIDKHJBI, float KOOOMHBFOBP) { }

	// RVA: 0x6513F10 Offset: 0x6513F10 VA: 0x6513F10
	public void PlayThrowSound() { }

	// RVA: 0x65142E4 Offset: 0x65142E4 VA: 0x65142E4
	private bool OAIFCIFLIGP(LLKBKJNHFAO.HFHDDCCPILO NFGODEOKJDM) { }

	// RVA: 0x6514420 Offset: 0x6514420 VA: 0x6514420
	private uint AHGAOMCDCPG() { }

	// RVA: 0x65146D8 Offset: 0x65146D8 VA: 0x65146D8
	private bool MCBPAGACDBC() { }

	// RVA: 0x65147E4 Offset: 0x65147E4 VA: 0x65147E4
	private bool IKMCDGIJOOH(int GMNFOKAPAHO) { }

	// RVA: 0x65149DC Offset: 0x65149DC VA: 0x65149DC
	private bool EKIAIFDMLAB() { }

	// RVA: 0x6513764 Offset: 0x6513764 VA: 0x6513764
	private void CGBNNOMNECL(uint OFHHJCMGMFN, Vector3 KCGLGIFNMHE) { }

	// RVA: 0x6514A6C Offset: 0x6514A6C VA: 0x6514A6C
	public float GetExplodeRange() { }

	// RVA: 0x6514AEC Offset: 0x6514AEC VA: 0x6514AEC
	private void BBIOKEEPADG() { }

	// RVA: 0x6514DE0 Offset: 0x6514DE0 VA: 0x6514DE0
	private void CGBGPPDNJLH() { }

	// RVA: 0x6515D54 Offset: 0x6515D54 VA: 0x6515D54
	private void IFFLJKNNBDA(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject APDNDLCPIGF) { }

	// RVA: 0x651627C Offset: 0x651627C VA: 0x651627C
	private float DMBKJLEKKAJ() { }

	// RVA: 0x65161E0 Offset: 0x65161E0 VA: 0x65161E0
	private bool APFJIDPNEFG() { }

	// RVA: 0x65150B4 Offset: 0x65150B4 VA: 0x65150B4
	private void FCHOMOLKBJH(uint OFHHJCMGMFN, Vector3 GHKJEKFCLDN, int MKMFPEHLKJD) { }

	// RVA: 0x6514E7C Offset: 0x6514E7C VA: 0x6514E7C
	private void JGJCKFBGPAH() { }

	// RVA: 0x65179DC Offset: 0x65179DC VA: 0x65179DC
	private void INJLPMIJKIG() { }

	// RVA: 0x6516450 Offset: 0x6516450 VA: 0x6516450
	private void AKAEJOMMLGO(Vector3 GHKJEKFCLDN) { }

	// RVA: 0x65166E4 Offset: 0x65166E4 VA: 0x65166E4
	private ResourceID KJFGIHANLMG() { }

	// RVA: 0x65168D0 Offset: 0x65168D0 VA: 0x65168D0
	private ResourceID BOBEFHAECHD() { }

	// RVA: 0x6512E7C Offset: 0x6512E7C VA: 0x6512E7C
	private ResourceID FDONPEPBDFB() { }

	// RVA: 0x6516E28 Offset: 0x6516E28 VA: 0x6516E28
	private ResourceID MMHABNAOMBO() { }

	// RVA: 0x6516F28 Offset: 0x6516F28 VA: 0x6516F28
	private int CPGCJKGFFAK(Player EBJFCDMDKEM, INLOKDLLJIC.DMDJOAAAJCL GGMFAJOKONC) { }

	// RVA: 0x6517540 Offset: 0x6517540 VA: 0x6517540
	private void MNFHLBEEJEP(float FDAFMELOOAH) { }

	// RVA: 0x6517660 Offset: 0x6517660 VA: 0x6517660
	private void DBHIBHJMIBG(Player EBJFCDMDKEM, float FDAFMELOOAH) { }

	// RVA: 0x651909C Offset: 0x651909C VA: 0x651909C
	private void DNOJBPDPDKH(ResourceID BFIIMODCIIA, float JFMGIHLNLNP, Vector3 NAMFLEDCGNB, Vector3 BOHHPCALIDA) { }

	// RVA: 0x651943C Offset: 0x651943C VA: 0x651943C Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x651A524 Offset: 0x651A524 VA: 0x651A524 Slot: 89
	protected virtual void DLMOOFCPLOI(JNHPMNJDKEN IEFKFCPGDGH) { }

	// RVA: 0x651B39C Offset: 0x651B39C VA: 0x651B39C
	protected bool GPICGBPMEFE(JNHPMNJDKEN IEFKFCPGDGH) { }

	// RVA: 0x651B6B0 Offset: 0x651B6B0 VA: 0x651B6B0
	protected bool HFDKPKOCGDN(JNHPMNJDKEN IEFKFCPGDGH) { }

	// RVA: 0x651B9CC Offset: 0x651B9CC VA: 0x651B9CC
	public void OnPlayHitEffect(JNHPMNJDKEN IEFKFCPGDGH) { }

	// RVA: 0x651BDA8 Offset: 0x651BDA8 VA: 0x651BDA8
	private void DGADBNBNMFA(Vector3 DCLCOGAFHCL) { }

	// RVA: 0x651BF48 Offset: 0x651BF48 VA: 0x651BF48
	private bool BMMNDLKKANJ(Vector3 LHLEJEDBFPB, Vector3 MLKEGJJJBBA, float FHEDMHFJKJC, uint IAFEKOKHCND, ref JNHPMNJDKEN IEFKFCPGDGH, GameObject JBFDFLENOJG) { }

	// RVA: 0x651C440 Offset: 0x651C440 VA: 0x651C440 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x651E570 Offset: 0x651E570 VA: 0x651E570
	private Vector3 NJEBGAHMBIO(Vector3 GODDMJENIIB, Vector3 OJKBGLAKCKJ) { }

	// RVA: 0x651E9D8 Offset: 0x651E9D8 VA: 0x651E9D8
	private Func<Collider, bool> CBPMFMNKEDO(bool OKFLPFCKDJP) { }

	// RVA: 0x651EB3C Offset: 0x651EB3C VA: 0x651EB3C
	private bool MNPNGGBDLAJ(Collider KHMOPMIKCPC) { }

	// RVA: 0x651EC04 Offset: 0x651EC04 VA: 0x651EC04
	private bool AABNBOALLMN(Collider KHMOPMIKCPC) { }

	// RVA: 0x651ED1C Offset: 0x651ED1C VA: 0x651ED1C
	private static bool CGKKHMNMEHD(Collider KHMOPMIKCPC) { }

	// RVA: 0x651D970 Offset: 0x651D970 VA: 0x651D970
	private void JGLPLIOCIJL(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x651A454 Offset: 0x651A454 VA: 0x651A454
	public void SetIsSplitedProjectile(bool HKEEDDIDOIH) { }

	// RVA: 0x651A4BC Offset: 0x651A4BC VA: 0x651A4BC
	public void SetIsSplitedSubProjectile(bool CJOOIOLOHAH) { }

	// RVA: 0x651F3D0 Offset: 0x651F3D0 VA: 0x651F3D0
	public void SetCanGrenadeSplit(Player CMNIKPGCHON) { }

	// RVA: 0x651EF00 Offset: 0x651EF00 VA: 0x651EF00
	public void PlayProjectileSplitSound() { }

	// RVA: 0x651F2B8 Offset: 0x651F2B8 VA: 0x651F2B8
	public void SetMainGrenadeModelScale(float AMGGBKBFOMJ) { }

	// RVA: 0x651E6B0 Offset: 0x651E6B0 VA: 0x651E6B0
	private bool DMGCJADPLLA() { }

	// RVA: 0x651F700 Offset: 0x651F700 VA: 0x651F700
	public int GetMaxDamage() { }

	// RVA: 0x6517B44 Offset: 0x6517B44 VA: 0x6517B44
	private void APANNPFKEDH() { }

	// RVA: 0x651F88C Offset: 0x651F88C VA: 0x651F88C
	private void AJJFCPDAPEB(MovableShootingTarget CCPIDIPIAJB) { }

	// RVA: 0x6518088 Offset: 0x6518088 VA: 0x6518088
	private void LPEOGLBCHBB() { }

	// RVA: 0x65182E8 Offset: 0x65182E8 VA: 0x65182E8
	private void LJMHNGMAICP() { }

	// RVA: 0x65189F0 Offset: 0x65189F0 VA: 0x65189F0
	private void HJLFKJBKNKA() { }

	// RVA: 0x6518C3C Offset: 0x6518C3C VA: 0x6518C3C
	private void NBOFJPBLAGF() { }

	// RVA: 0x6513CDC Offset: 0x6513CDC VA: 0x6513CDC
	private void GHJNBFLBKFK() { }

	// RVA: 0x651FC40 Offset: 0x651FC40 VA: 0x651FC40
	private void COCNHIENPAH(uint EIECGJDANGA, bool BDLCIABCFAM, Object APLOHOJKLAG) { }

	// RVA: 0x6516828 Offset: 0x6516828 VA: 0x6516828
	private void HCILMKFCOPO() { }

	// RVA: 0x651E4EC Offset: 0x651E4EC VA: 0x651E4EC
	private bool CPEKLOFBKOB() { }

	// RVA: 0x651E8F4 Offset: 0x651E8F4 VA: 0x651E8F4
	public bool IsSnowBall() { }

	// RVA: 0x651FCC4 Offset: 0x651FCC4 VA: 0x651FCC4 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x6520054 Offset: 0x6520054 VA: 0x6520054 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x652012C Offset: 0x652012C VA: 0x652012C
	private void JKCIEEMKHDC() { }

	// RVA: 0x651FD30 Offset: 0x651FD30 VA: 0x651FD30
	private void MCKDACKLGLK() { }

	// RVA: 0x6514BA4 Offset: 0x6514BA4 VA: 0x6514BA4
	private void DFFOCKAJMBH(GameObject CAENNIMHMID, float DBGIMPBACGM = 0) { }

	// RVA: 0x651F370 Offset: 0x651F370 VA: 0x651F370
	public void SetResId(ResourceID MLJDBBLAPNN) { }

	// RVA: 0x65203D8 Offset: 0x65203D8 VA: 0x65203D8
	private void APPACEKDDPN(uint MGLNGCPFCNP) { }

	// RVA: 0x6518E88 Offset: 0x6518E88 VA: 0x6518E88
	public void OnGrenadeExplode(uint MGLNGCPFCNP) { }

	// RVA: 0x6520580 Offset: 0x6520580 VA: 0x6520580
	public void .ctor() { }

	// RVA: 0x6520794 Offset: 0x6520794 VA: 0x6520794
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x6520844 Offset: 0x6520844 VA: 0x6520844
	private void BJAIBLGPMAN() { }

	// RVA: 0x6520868 Offset: 0x6520868 VA: 0x6520868
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x6520870 Offset: 0x6520870 VA: 0x6520870
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x6520878 Offset: 0x6520878 VA: 0x6520878
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x6520880 Offset: 0x6520880 VA: 0x6520880
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x6520888 Offset: 0x6520888 VA: 0x6520888
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x6520890 Offset: 0x6520890 VA: 0x6520890
	public bool <>iFixBaseProxy_Recycle() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ADAHCNCLGOP // TypeDefIndex: 35784
{

	// Fields
	public int value__; // 0x0
	public const LevelProjectile.ADAHCNCLGOP flash_effect = 0;
	public const LevelProjectile.ADAHCNCLGOP alert_effect = 1;
	public const LevelProjectile.ADAHCNCLGOP trail_effect = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct EJGDMMFDIOC // TypeDefIndex: 35785
{

	// Fields
	public HMGPJFPFGNN JHDICKMKFNC; // 0x0
	public uint LKNMAGMAHIJ; // 0x18
	public TssSdtInt NFPHCGIFOIO; // 0x20
	public float DFJIGINENMI; // 0x28
	public float POJLPNHHHJN; // 0x2C
	public float CPHOMCDPEFL; // 0x30
	public TssSdtInt FPPOEFDJCDA; // 0x38
	public int IBKAENCAGDH; // 0x40
	public EKGCLNDJDMO BACJPIMHIBP; // 0x48
	public Vector3 POEPHKDGLBH; // 0x50
	public float DLAIONFJBIG; // 0x5C
	public int AJFIJEGFLJH; // 0x60
	public uint EOGIPFIPKHB; // 0x64
	public Vector3 DBLKHBPJNBJ; // 0x68
	public float GIHOMJGKEJD; // 0x74
	public float OCMBPDBHAJN; // 0x78
	public float AIADAAHAFMG; // 0x7C
	public float EGOJCPFFGIE; // 0x80
	public float PLELFEEKEEP; // 0x84
	public float GHGIAEDAHIH; // 0x88
	public float BKCLJPAOLCO; // 0x8C
	public float EEGIKKDLNLG; // 0x90
	public float FGGNAFIKCLF; // 0x94
	public LLKBKJNHFAO.EFGFICOOHDK LMAPALFDNPO; // 0x98
	public int EJNHLENDFLP; // 0x9C
	public float FCGKDOOHMHB; // 0xA0
	public float PCNEJCGFKAC; // 0xA4
	public uint DIJKDDHFLHE; // 0xA8

	// Methods

	// RVA: 0x6520244 Offset: 0x6520244 VA: 0x6520244
	public void IOHEBJIHNHB() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ODGIKKOGKLO // TypeDefIndex: 35786
{

	// Fields
	public int value__; // 0x0
	public const LevelProjectile.ODGIKKOGKLO SYNC_STATE = 0;
	public const LevelProjectile.ODGIKKOGKLO THROW = 1;
	public const LevelProjectile.ODGIKKOGKLO EXPLODE = 2;
	public const LevelProjectile.ODGIKKOGKLO SYNC_PENETRATE_EFFECT = 3;
	public const LevelProjectile.ODGIKKOGKLO Destroy = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class EFNBMEJGILH // TypeDefIndex: 35787
{

	// Fields
	public LevelProjectile GNOIJAKDDPN; // 0x10
	public uint JNHNNHOFPFC; // 0x18
	public OCFCHPGPLOO MKEDNMCAGJB; // 0x20
	public GameObject APDNDLCPIGF; // 0x28
	public float NHEFIIJCJNE; // 0x30

	// Methods

	// RVA: 0x65161D8 Offset: 0x65161D8 VA: 0x65161D8
	public void .ctor() { }

	// RVA: 0x65208DC Offset: 0x65208DC VA: 0x65208DC
	internal void NGNNEPHNEKO() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class FENFMFCJDDP // TypeDefIndex: 35788
{

	// Fields
	public LevelProjectile GNOIJAKDDPN; // 0x10
	public Player EBJFCDMDKEM; // 0x18

	// Methods

	// RVA: 0x6519094 Offset: 0x6519094 VA: 0x6519094
	public void .ctor() { }

	// RVA: 0x6520C6C Offset: 0x6520C6C VA: 0x6520C6C
	internal bool OPGGMMLMFKC() { }

	// RVA: 0x6520C94 Offset: 0x6520C94 VA: 0x6520C94
	internal bool EEHLAAJKJPG() { }
}
