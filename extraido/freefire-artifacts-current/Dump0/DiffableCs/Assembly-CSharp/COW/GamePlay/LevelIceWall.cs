// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelIceWall : BaseLevelObject, EJKIPBCHAOD // TypeDefIndex: 35572
{

	// Fields
	public IceWall[] m_IceWall; // 0x138
	public Collider m_IceWallTrigger; // 0x140
	public GameObject m_CrackRoot; // 0x148
	public GameObject m_HalfCrackRoot; // 0x150
	public UILabel m_ClanNameLabel; // 0x158
	public MeshRenderer m_PrimeIcon; // 0x160
	private TextureIconCDNResource GOJPODONLKE; // 0x168
	private Material JAPKEIGGGNL; // 0x170
	private Renderer[] FCJIJEIMMJG; // 0x178
	private ResourceID BOPJBHAFCOC; // 0x180
	private ResourceID MGAFLAFGHPF; // 0x184
	private int BCPFEMLHOOH; // 0x188
	private int CFCDPFJCMNH; // 0x18C
	private float MDCGPJDBKNC; // 0x190
	private bool JFJBFBJEMAL; // 0x194
	private bool PMECLMGCCEN; // 0x195
	private bool MKKAALLLEAB; // 0x196
	private static List<Material> BAALIKDBJKA; // 0x0
	private List<Material> OEPAAIFFFMH; // 0x198
	private Player LNBDIKIAGFO; // 0x1A0
	private MeshRenderer KGPNOOLKBIB; // 0x1A8
	private const int FHFPIPCDAFM = 234;
	private const int NJONKNJLKAH = 32;
	public static readonly ResourceID CityHeroBoyIceWallPreExplodeRes; // 0x8
	public static readonly ResourceID CityHeroBoyIceWallPreExplodeEnemyRes; // 0xC
	public static readonly ResourceID CityHeroBoyIceWallExplodeRes; // 0x10
	public static readonly ResourceID CityHeroBoyIceWallExplodeEnemyRes; // 0x14
	public static readonly ResourceID CityHeroBoyIceWallExplodePerkRes; // 0x18
	public static readonly ResourceID CityHeroBoyIceWallExplodeEnemyPerkRes; // 0x1C
	public static readonly ResourceID CityHeroBoyIceWallExplodeSfxRes; // 0x20
	public static string[] DECAL_SHADER_NAME; // 0x28
	private MPHFHAOOCOH BIACBDILIKH; // 0x1B0
	private bool FHPDEDCPHCE; // 0x1B8
	private bool DNADIDMIALM; // 0x1B9
	private int NPFLIOHNAIH; // 0x1BC
	private int AMLCDFPJDHM; // 0x1C0
	private int KCIAPDDKHED; // 0x1C4
	private bool ODDBEKDHMAD; // 0x1C8
	protected uint AILBGIAMODD; // 0x1CC
	private LevelIceWall.FNIOKOCMLBN IDAGHNBHDMD; // 0x1D0
	private GameObject PIKINBDMJGA; // 0x1D8
	private RandomIceWallVFXHelper GHCCADNIMCK; // 0x1E0
	private float GANEKMJEBBF; // 0x1E8
	private Vector3 CLEGFOFNHPH; // 0x1EC
	private Quaternion GBDBAOGECAK; // 0x1F8
	private HMGPJFPFGNN LIFHDAALINH; // 0x208
	private Collider[] OMBMOLNCHMD; // 0x220
	private Dictionary<int, Object> IAPLJBDMMLD; // 0x228
	private OMDOLGHHCIC DBAJKPFAMKG; // 0x230
	private VisualInstanceHolder NAKNCNCBEMG; // 0x238
	private Dictionary<uint, uint> CHKAFACNOIN; // 0x240
	private Dictionary<uint, ResourceID> LALJFJJPJLB; // 0x248
	private readonly Dictionary<int, ResourceID> DGBDJFGFCHK; // 0x250
	private Renderer OHJEMKICLOI; // 0x258
	private float DGEJCDDKJEO; // 0x260
	private Coroutine HJAMFHMMDOF; // 0x268
	private bool LLICPEENNHH; // 0x270
	private GameObject BAAJIDOCAOM; // 0x278
	private ResourceID BENIGCEFDFP; // 0x280
	private static Nullable<bool> JJPFEPHAGKJ; // 0x30
	private GameObject EPLKPGBNECK; // 0x288
	private ResourceID EMFLAPDNIEO; // 0x290
	private GameObject FGCKFLGOANI; // 0x298
	private GameObject HPFPGJCGMDL; // 0x2A0
	private ResourceID FFIDNEKIOPC; // 0x2A8
	private string IFMJHAJCDJN; // 0x2B0
	private string CFKIDAHELPP; // 0x2B8
	private bool CPNFMCLMAAP; // 0x2C0
	private GameObject DHECMPGNBGH; // 0x2C8
	private ResourceID KMMFHHAEEJJ; // 0x2D0
	private string IDGDCKDNDCI; // 0x2D8
	private float LANBKKOIKMM; // 0x2E0
	private bool KEBANGOLBED; // 0x2E4
	private const string LKAPCPOBGLO = "ICEWALL_RECOVERHP_SKILL";
	private Vector3 BMCBNCJLAAC; // 0x2E8
	private const string ICGFMLJGKPH = "ICEWALL_EXTRAHP_VIEW";
	private const string EKEFNFEGCOP = "extrahp_effect";
	private Vector3 IEOLMCHCMLJ; // 0x2F4
	private bool HMAPDCOKKLP; // 0x300
	private ResourceID HGFCKFOFHEP; // 0x304
	private uint BPIMNNOPEOA; // 0x308
	private uint GODHFOGEHJL; // 0x30C
	private EntityVisualEffectManager DLMIOJOPPGI; // 0x310

	// Properties
	public int OCNGNHLCDFA { get; }
	public bool KAJBDGAGCPC { get; }
	private int LGKODLJLKOK { get; }
	private int IBMMMJKDBFH { get; }
	private int PFMODIBJHJE { get; }
	public HMGPJFPFGNN JHDICKMKFNC { get; }
	public bool CKJLOLMNMLB { get; }

	// Methods

	// RVA: 0x63DF21C Offset: 0x63DF21C VA: 0x63DF21C
	public int get_InitHP() { }

	// RVA: 0x63DF27C Offset: 0x63DF27C VA: 0x63DF27C
	public bool get_IsLocalSimulation() { }

	// RVA: 0x63DF2DC Offset: 0x63DF2DC VA: 0x63DF2DC
	private int EJPJACGDEGC() { }

	// RVA: 0x63DF37C Offset: 0x63DF37C VA: 0x63DF37C
	private int FAABJGLHKOC() { }

	// RVA: 0x63DF41C Offset: 0x63DF41C VA: 0x63DF41C
	private int IFMGDEJHKCM() { }

	// RVA: 0x63DF4C4 Offset: 0x63DF4C4 VA: 0x63DF4C4
	public void UpdateShadowState(LevelIceWall.FNIOKOCMLBN HKBEHELNEKJ, uint NHOMMGPAGJE) { }

	// RVA: 0x63DF5A4 Offset: 0x63DF5A4 VA: 0x63DF5A4
	public HMGPJFPFGNN get_OwnerPlayerID() { }

	// RVA: 0x63DF614 Offset: 0x63DF614 VA: 0x63DF614
	public Collider[] GetOverlapFixColliders() { }

	// RVA: 0x63DF6C8 Offset: 0x63DF6C8 VA: 0x63DF6C8
	public bool get_IsFollowOwnerWall() { }

	// RVA: 0x63DF740 Offset: 0x63DF740 VA: 0x63DF740
	public bool IsWithinOverlapFixCoarseDistanceSqr(Vector3 DDJNJHKNOED, float BHAPEBANNNL) { }

	// RVA: 0x63DF8D4 Offset: 0x63DF8D4 VA: 0x63DF8D4
	private bool PJBBAGJMIBH() { }

	// RVA: 0x63DFAB8 Offset: 0x63DFAB8 VA: 0x63DFAB8
	public void Init(CBECCNGLGEJ IOLHFCFKPAC, MPHFHAOOCOH KANEFBCNGNO, int NCFPBOCHHOK, uint ANLNFCDEOHN, bool CAJHABONBCG, bool MPJAFECPGDJ, bool JKAPLEOHNPM = false, bool CPBNJMEHJAA = false, byte LJIAKNEHPID = 0, uint HOFPBFNPHPD = 0, bool DEPOOAMKOHE = false) { }

	// RVA: 0x63E2A04 Offset: 0x63E2A04 VA: 0x63E2A04
	private void JAOAEFPPOML(uint HOFPBFNPHPD) { }

	// RVA: 0x63E2C8C Offset: 0x63E2C8C VA: 0x63E2C8C
	private void GAPFJOINKJO(uint HOFPBFNPHPD) { }

	// RVA: 0x63E3594 Offset: 0x63E3594 VA: 0x63E3594
	private ResourceID LMGFDPHGGPD() { }

	// RVA: 0x63E0800 Offset: 0x63E0800 VA: 0x63E0800
	private ResourceID DCDPEKLJGAG() { }

	// RVA: 0x63E258C Offset: 0x63E258C VA: 0x63E258C
	private bool DNDMAOLLIEI(string FNONHGHPLAK) { }

	// RVA: 0x63E2490 Offset: 0x63E2490 VA: 0x63E2490
	public bool NeedGetOut() { }

	[IteratorStateMachine]
	// RVA: 0x63E24E4 Offset: 0x63E24E4 VA: 0x63E24E4
	private IEnumerator HAHKBGCKHEI() { }

	// RVA: 0x63E2414 Offset: 0x63E2414 VA: 0x63E2414
	private void OFHOOAJMJKJ() { }

	// RVA: 0x63E37E0 Offset: 0x63E37E0 VA: 0x63E37E0 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x63E3868 Offset: 0x63E3868 VA: 0x63E3868
	public void GetRenderer() { }

	// RVA: 0x63E3A58 Offset: 0x63E3A58 VA: 0x63E3A58 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x63E3AC4 Offset: 0x63E3AC4 VA: 0x63E3AC4
	private void DBHHCHFFNMK() { }

	// RVA: 0x63E4118 Offset: 0x63E4118 VA: 0x63E4118
	private void PJPAONNJCLI() { }

	// RVA: 0x63E4468 Offset: 0x63E4468 VA: 0x63E4468 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x63E4618 Offset: 0x63E4618 VA: 0x63E4618
	private void FECDBANNCLB() { }

	// RVA: 0x63E484C Offset: 0x63E484C VA: 0x63E484C
	private void EGJGHHEKIGC(float BHPGKFIDCKE) { }

	// RVA: 0x63E2688 Offset: 0x63E2688 VA: 0x63E2688
	private void CJJDMKKJLLO() { }

	// RVA: 0x63E4EDC Offset: 0x63E4EDC VA: 0x63E4EDC Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x63E57D8 Offset: 0x63E57D8 VA: 0x63E57D8 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x63E5954 Offset: 0x63E5954 VA: 0x63E5954
	public void SyncState(Vector3 DDJNJHKNOED, Quaternion PKBAEGBAOEG, uint OPDKCEKJAFJ) { }

	// RVA: 0x63E5A88 Offset: 0x63E5A88 VA: 0x63E5A88 Slot: 21
	public override void OnReUse() { }

	// RVA: 0x63E5AF4 Offset: 0x63E5AF4 VA: 0x63E5AF4 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x63E5B68 Offset: 0x63E5B68 VA: 0x63E5B68 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x63E5300 Offset: 0x63E5300 VA: 0x63E5300
	public void DestroyIceWall() { }

	// RVA: 0x63E44E4 Offset: 0x63E44E4 VA: 0x63E44E4
	private void JKMEHMBMIOP() { }

	// RVA: 0x63E6AB4 Offset: 0x63E6AB4 VA: 0x63E6AB4
	public void UGCDestroyIceWall() { }

	// RVA: 0x63E1768 Offset: 0x63E1768 VA: 0x63E1768
	private ResourceID GFPPOIHMIOL() { }

	// RVA: 0x63E5BD4 Offset: 0x63E5BD4 VA: 0x63E5BD4
	private ResourceID DEJEDAGGJBG() { }

	// RVA: 0x63E18B0 Offset: 0x63E18B0 VA: 0x63E18B0
	private ResourceID FHBCKNPILDL() { }

	// RVA: 0x63E5D1C Offset: 0x63E5D1C VA: 0x63E5D1C
	private ResourceID EECALIPLENN() { }

	// RVA: 0x63E6EAC Offset: 0x63E6EAC VA: 0x63E6EAC
	public ResourceID GetHitSparkleVFX() { }

	// RVA: 0x63E7050 Offset: 0x63E7050 VA: 0x63E7050
	public ResourceID GetHitSFX() { }

	// RVA: 0x63E2080 Offset: 0x63E2080 VA: 0x63E2080
	private void AFMOELMGNCK() { }

	// RVA: 0x63E33D0 Offset: 0x63E33D0 VA: 0x63E33D0
	private void ODAOFOOIMJB() { }

	// RVA: 0x63E70B8 Offset: 0x63E70B8 VA: 0x63E70B8
	private void DBIGMCAKOGF(GameObject APDNDLCPIGF) { }

	// RVA: 0x63E7490 Offset: 0x63E7490 VA: 0x63E7490
	private void IKKBAHKKKIF(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x63E7AE4 Offset: 0x63E7AE4 VA: 0x63E7AE4
	public void PlayRandomIceWallVFX() { }

	// RVA: 0x63E6318 Offset: 0x63E6318 VA: 0x63E6318
	private void GBAGAJOOJCI() { }

	// RVA: 0x63E19DC Offset: 0x63E19DC VA: 0x63E19DC
	private void AMLNPIKGEBL(ResourceID MIGLAKFDFPP, ResourceID KEDOBEABDHB) { }

	// RVA: 0x63E8920 Offset: 0x63E8920 VA: 0x63E8920
	private void AIMFIABMPOG(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x63E8C44 Offset: 0x63E8C44 VA: 0x63E8C44 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x63E8CA4 Offset: 0x63E8CA4 VA: 0x63E8CA4 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x63E93D8 Offset: 0x63E93D8 VA: 0x63E93D8
	public void OnHalfCrackChange(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x63E69A4 Offset: 0x63E69A4 VA: 0x63E69A4
	private void JHKNEIPEAKH() { }

	// RVA: 0x63E9458 Offset: 0x63E9458 VA: 0x63E9458
	public void OnVFXMultiCustomChange(ulong EPECAJIDFMG, ulong BIMNBPDIDFC) { }

	// RVA: 0x63E96A4 Offset: 0x63E96A4 VA: 0x63E96A4
	private void CHOBPEKCKMD(uint EOLPFNADEMO, bool JKMJENOEDBD) { }

	// RVA: 0x63E9940 Offset: 0x63E9940 VA: 0x63E9940
	public void OnStateChange(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x63E66AC Offset: 0x63E66AC VA: 0x63E66AC
	public void OnBurnDotEffectChange(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x63E9B30 Offset: 0x63E9B30 VA: 0x63E9B30
	private bool KIPJMBHHNDD() { }

	// RVA: 0x63E9D60 Offset: 0x63E9D60 VA: 0x63E9D60
	private void CGDCHAFLHNA(GameObject APDNDLCPIGF) { }

	// RVA: 0x63E1D74 Offset: 0x63E1D74 VA: 0x63E1D74
	public void OnPoisonEffectChange(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x63E9EF0 Offset: 0x63E9EF0 VA: 0x63E9EF0
	private void DHGNBCELHKP(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x63E7F00 Offset: 0x63E7F00 VA: 0x63E7F00
	public void OnIceWallHealSelfEffect(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x63EA37C Offset: 0x63EA37C VA: 0x63EA37C
	private void AJHLLKJMMDJ(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x63EA6E4 Offset: 0x63EA6E4 VA: 0x63EA6E4
	private void NOABOLCBEMJ(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x63E8430 Offset: 0x63E8430 VA: 0x63E8430
	public void OnIceWallShowHealRangeEffect(float AFLOKFJINHC, float PJNPMDCNNCA) { }

	// RVA: 0x63EAA4C Offset: 0x63EAA4C VA: 0x63EAA4C
	private void GEOOGDAGCCK(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x63E13D0 Offset: 0x63E13D0 VA: 0x63E13D0
	private void HMFEBJKFBOF(bool EFOAPKBHKGO) { }

	// RVA: 0x63EADC4 Offset: 0x63EADC4 VA: 0x63EADC4
	private void GCMPKDAJNBC(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x63EB2B0 Offset: 0x63EB2B0 VA: 0x63EB2B0 Slot: 39
	protected override void UnRegisterEntity() { }

	// RVA: 0x63E0A20 Offset: 0x63E0A20 VA: 0x63E0A20
	private void APKMELAKDMM(bool JMBIHKHIHFF) { }

	// RVA: 0x63EB324 Offset: 0x63EB324 VA: 0x63EB324
	private void HNKHAAHMFLP(bool GCDNEOOIDCF) { }

	// RVA: 0x63E1044 Offset: 0x63E1044 VA: 0x63E1044
	private void EJFMJICGBED(bool EFOAPKBHKGO) { }

	// RVA: 0x63EB408 Offset: 0x63EB408 VA: 0x63EB408
	private ResourceID MCCOPKFILNG() { }

	// RVA: 0x63EB5F0 Offset: 0x63EB5F0 VA: 0x63EB5F0
	private Vector3 FMEBDIEGHDP() { }

	// RVA: 0x63EB508 Offset: 0x63EB508 VA: 0x63EB508
	private ResourceID LODIAJLFNFF() { }

	// RVA: 0x63EB6AC Offset: 0x63EB6AC VA: 0x63EB6AC
	private void KNGNIPLNCLH(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x63E87E0 Offset: 0x63E87E0 VA: 0x63E87E0
	private bool HAFCDLGGHIG() { }

	// RVA: 0x63EBB70 Offset: 0x63EBB70 VA: 0x63EBB70
	public void OnSightingStateChanged(UiSightingStateChangedContext HKMMKMOFEBN) { }

	// RVA: 0x63EC158 Offset: 0x63EC158 VA: 0x63EC158
	private void NAGFNPJBFHE(bool IEAGIANOLCF) { }

	// RVA: 0x63E3FA8 Offset: 0x63E3FA8 VA: 0x63E3FA8
	public void RefreshAdminObserverSighting(bool IAMENMONCDO) { }

	// RVA: 0x63EBC10 Offset: 0x63EBC10 VA: 0x63EBC10
	private void FGPAPADMINL(LLKBKJNHFAO GFAPOPBAAMJ, bool IAMENMONCDO) { }

	// RVA: 0x63EC1C4 Offset: 0x63EC1C4 VA: 0x63EC1C4
	private ResourceID ACJNGGMBAEE(int MOJGPCFALFN) { }

	// RVA: 0x63E7C4C Offset: 0x63E7C4C VA: 0x63E7C4C
	private void DHGCKLBMIPO() { }

	// RVA: 0x63EC2F0 Offset: 0x63EC2F0 VA: 0x63EC2F0
	public void DestroySkillVFX(int MOJGPCFALFN) { }

	// RVA: 0x63EC494 Offset: 0x63EC494 VA: 0x63EC494
	public void GenerateSkillVFX(int MOJGPCFALFN) { }

	// RVA: 0x63EC744 Offset: 0x63EC744 VA: 0x63EC744
	public void OnObserverSwitch(ObserverSwitchContext HKMMKMOFEBN) { }

	// RVA: 0x63EC7AC Offset: 0x63EC7AC VA: 0x63EC7AC
	public void RefreshSkillVfxVisible() { }

	// RVA: 0x63E3180 Offset: 0x63E3180 VA: 0x63E3180
	private void AHHEOCIJNEJ() { }

	// RVA: 0x63ECA10 Offset: 0x63ECA10 VA: 0x63ECA10
	public void PlayIceWallOnceEffect(ResourceID MLJDBBLAPNN, ResourceID HCKFFONPIKD) { }

	// RVA: 0x63E7BC0 Offset: 0x63E7BC0 VA: 0x63E7BC0
	public EntityVisualEffectManager GetVisualEffectManager() { }

	// RVA: 0x63ECD4C Offset: 0x63ECD4C VA: 0x63ECD4C
	private static uint LOFALOKLDCC(ulong JMBIHKHIHFF) { }

	// RVA: 0x63ECDA4 Offset: 0x63ECDA4 VA: 0x63ECDA4
	private static uint PLFMCCIEGJF(ulong JMBIHKHIHFF) { }

	// RVA: 0x63ECDFC Offset: 0x63ECDFC VA: 0x63ECDFC
	private static ResourceID BLIOOOLENEJ(uint INFBEDNMJLK, bool CGLJMEOIEII) { }

	// RVA: 0x63ECEF0 Offset: 0x63ECEF0 VA: 0x63ECEF0
	private static ResourceID FOMHBHLDBBO(uint INFBEDNMJLK, bool CGLJMEOIEII) { }

	// RVA: 0x63ED060 Offset: 0x63ED060 VA: 0x63ED060
	public void OnCityHeroBoyBuff(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x63ED150 Offset: 0x63ED150 VA: 0x63ED150
	public void OnCityHeroBoyBuffShowPreExplodeVfx(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x63ED504 Offset: 0x63ED504 VA: 0x63ED504 Slot: 78
	public override void TakeDamage(int PFLFKDEKGKC) { }

	// RVA: 0x63E5E48 Offset: 0x63E5E48 VA: 0x63E5E48
	private void HPIMCHFKNDC() { }

	// RVA: 0x63ED67C Offset: 0x63ED67C VA: 0x63ED67C
	public void HideCrackInHdLobby() { }

	// RVA: 0x63E0D9C Offset: 0x63E0D9C VA: 0x63E0D9C
	private void PMEEOGCDGCJ() { }

	// RVA: 0x63ED7B8 Offset: 0x63ED7B8 VA: 0x63ED7B8 Slot: 89
	public void IceWallPlayVfx(ResourceID NDPOFCCOCIO, float HJBOJPKAGEA) { }

	// RVA: 0x63ED9B8 Offset: 0x63ED9B8 VA: 0x63ED9B8
	public void .ctor() { }

	// RVA: 0x63EDE6C Offset: 0x63EDE6C VA: 0x63EDE6C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x63EE15C Offset: 0x63EE15C VA: 0x63EE15C
	private void LFKAECCAEEO(bool CNHKMMFNBJG) { }

	// RVA: 0x63EE244 Offset: 0x63EE244 VA: 0x63EE244
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x63EE24C Offset: 0x63EE24C VA: 0x63EE24C
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x63EE254 Offset: 0x63EE254 VA: 0x63EE254
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x63EE25C Offset: 0x63EE25C VA: 0x63EE25C
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x63EE264 Offset: 0x63EE264 VA: 0x63EE264
	public void <>iFixBaseProxy_OnReUse() { }

	// RVA: 0x63EE26C Offset: 0x63EE26C VA: 0x63EE26C
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x63EE274 Offset: 0x63EE274 VA: 0x63EE274
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x63EE27C Offset: 0x63EE27C VA: 0x63EE27C
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x63EE284 Offset: 0x63EE284 VA: 0x63EE284
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x63EE28C Offset: 0x63EE28C VA: 0x63EE28C
	public void <>iFixBaseProxy_UnRegisterEntity() { }

	// RVA: 0x63EE294 Offset: 0x63EE294 VA: 0x63EE294
	public void <>iFixBaseProxy_TakeDamage(int P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FNIOKOCMLBN : ShadowStateBase // TypeDefIndex: 35567
{

	// Fields
	public Vector3 ANAIGJIFOAK; // 0x24
	public Quaternion EENNOFPPBCF; // 0x30
	public Vector3 NKJJDGNCAMB; // 0x40
	public Quaternion NAOHCOCPGBI; // 0x4C

	// Methods

	// RVA: 0x63EDE64 Offset: 0x63EDE64 VA: 0x63EDE64
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MOJGPCFALFN // TypeDefIndex: 35568
{

	// Fields
	public int value__; // 0x0
	public const LevelIceWall.MOJGPCFALFN None = 0;
	public const LevelIceWall.MOJGPCFALFN MarkIceWall = 1;
	public const LevelIceWall.MOJGPCFALFN BeMarkIceWall = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class GJNPKKNFDGA // TypeDefIndex: 35569
{

	// Fields
	public LevelIceWall GNOIJAKDDPN; // 0x10
	public ResourceID CBNPOKIGIMN; // 0x18

	// Methods

	// RVA: 0x63E9B28 Offset: 0x63E9B28 VA: 0x63E9B28
	public void .ctor() { }

	// RVA: 0x63EE29C Offset: 0x63EE29C VA: 0x63EE29C
	internal void MHOLMIAOFCI(uint EDCMEOLGEFI, bool PIACIGCCOOK, Object APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class EDPAOGBFEEO // TypeDefIndex: 35570
{

	// Fields
	public LevelIceWall GNOIJAKDDPN; // 0x10
	public int GFHPKLKJEJJ; // 0x18
	public int MOJGPCFALFN; // 0x1C
	public ResourceID NFJHDPKIAJC; // 0x20

	// Methods

	// RVA: 0x63EC73C Offset: 0x63EC73C VA: 0x63EC73C
	public void .ctor() { }

	// RVA: 0x63EE59C Offset: 0x63EE59C VA: 0x63EE59C
	internal void EBENLADOFFB(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class MCKBNKBNGGE : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 35571
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public LevelIceWall GNOIJAKDDPN; // 0x20
	private float LHJLLDADEPP; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x63E37B4 Offset: 0x63E37B4 VA: 0x63E37B4
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x63EEAEC Offset: 0x63EEAEC VA: 0x63EEAEC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x63EEAF0 Offset: 0x63EEAF0 VA: 0x63EEAF0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x63EEE10 Offset: 0x63EEE10 VA: 0x63EEE10 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x63EEE18 Offset: 0x63EEE18 VA: 0x63EEE18 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x63EEE58 Offset: 0x63EEE58 VA: 0x63EEE58 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
