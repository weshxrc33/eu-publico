// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class NewPlayerAnimationSystemComponent : AnimationSystemComponent // TypeDefIndex: 34129
{

	// Fields
	private bool LINHLJPNBLO; // 0x78
	private bool ILDIFBBFGOL; // 0x79
	private bool HNNCAMLKGLI; // 0x7A
	private bool MLANAIFCPOL; // 0x7B
	private int LMBDLPMPNGJ; // 0x7C
	private bool PPEBMPDEFGM; // 0x80
	protected Player APHCKJEAOHA; // 0x88
	protected bool FMNLMFJLLCO; // 0x90
	private bool JMHHHPBGADP; // 0x91
	private float FCHLCEOFIAH; // 0x94
	private bool JCMJMDKHCLJ; // 0x98
	protected bool PIOMODMKEEK; // 0x99
	protected bool LEMCAGNKCAP; // 0x9A
	private static bool BGAGNONDAAA; // 0x0
	protected static int KHBKDMGAALE; // 0x4
	protected static int BAGFPMOMBEK; // 0x8
	protected static int KMGDJLKDKPN; // 0xC
	protected static int IABEKONLICH; // 0x10
	private static int HMKFKOFNJFA; // 0x14
	private static int GJFNAKEABNM; // 0x18
	private static int FPOABFJIAOG; // 0x1C
	private static int JKNCCEBFFLG; // 0x20
	private static int OJEHJPIOPCF; // 0x24
	private static int ELPCPMDJCNH; // 0x28
	protected static int GGOGJKIFGPL; // 0x2C
	protected static int JOPDIHMMEFC; // 0x30
	private Nullable<bool> FHIMPPCNJHH; // 0x9B
	private HashSet<int> LHMHGCGHBCP; // 0xA0
	private bool MLBHOOEIGIA; // 0xA8
	private const string EHKFNONLDIF = "CustomAnim";
	private const string AEMJOMMEOCP = "ExecutionAnim";
	private const string LALLEEEDLLF = "OnChair";
	private const string COGBELNDLEM = "PartyDance";
	public const string FreezeEmoteAnimName = "FreezeEmote";
	public const string FreezeEmoteAnimIdleName = "EmoteIdle";
	private const string FKFOJGEHPDN = "LastKillCustom";
	private const string FCBNJKELLNA = "KnockDownCustomize";
	private AnimRef MMBFKAJGNCI; // 0xB0
	private bool GDJOPBMMPIC; // 0xB8
	private bool KBOBMCOHLMC; // 0xB9
	private bool DFJEKECKCEO; // 0xBA
	private int HCACIGHEPCO; // 0xBC
	private ResourceID DEGILAEKGEK; // 0xC0
	private bool MBDJNLECDAJ; // 0xC4
	public bool UGCCorrectOverrideClipByOriginClip; // 0xC5
	protected float EIIDCFOPNKJ; // 0xC8
	private bool CPAJDEDBCCB; // 0xCC
	private AnimationClip OIGOPAPFJLM; // 0xD0
	private AnimatorOverrideController PPHIJMCDOKF; // 0xD8
	private bool EBMNGDPOILD; // 0xE0
	protected float NNABONHMLNG; // 0xE4
	protected float AGIEPDOMMLP; // 0xE8
	protected float PPOBEOHHOLK; // 0xEC
	private bool OOALJKPHHLD; // 0xF0
	private float IGGAJJMBNFO; // 0xF4
	private float LOFCIJNNMIG; // 0xF8
	private bool GHNOELPEAID; // 0xFC
	private LazyDictionary<RuntimeAnimatorController, AnimationClip> GCJKGGDPCIP; // 0x100
	private static List<KeyValuePair<AnimationClip, AnimationClip>> KBMELIAJIIL; // 0x38
	private static List<KeyValuePair<AnimationClip, AnimationClip>> FDENHNNGDEN; // 0x40
	private static List<KeyValuePair<AnimationClip, AnimationClip>> KIBAAJKGMBJ; // 0x48
	private static List<KeyValuePair<string, AnimationClip>> JPJFHKJLBIB; // 0x50
	private static Dictionary<string, AnimationClip> PMHDECBNBHK; // 0x58
	private static List<string> NJGPDMGJBMN; // 0x60
	private const string NIOFKHODNFM = "NewBaseAnimController";
	private const string OKMBINBAEPP = "NewBaseFemaleAnimController";
	private static readonly bool EONPALLPGBI; // 0x68
	private static List<AnimationClip> LAOOPODBHBK; // 0x70
	private static List<AnimationClip> KALJEGALHKA; // 0x78
	private static Dictionary<string, int> BIPFGFFIGNO; // 0x80
	private static Dictionary<string, int> ANIDIEMNMBK; // 0x88
	private static List<KeyValuePair<int, int>> DOMOAICLPKL; // 0x90
	private static List<KeyValuePair<int, int>> BIJIGNLLPBI; // 0x98
	private static Dictionary<string, AnimationClip> NLFOIKOLFKP; // 0xA0
	private static Dictionary<string, AnimationClip> MBMKEPEHCNL; // 0xA8
	private static List<AnimatorOverrideController> OIEOJADHOLO; // 0xB0
	private bool JIKCIFOPIMC; // 0x108
	private int PNCMABODCFB; // 0x10C
	private AnimatorOverrideController GJKLLLPGGGK; // 0x110
	private AnimatorOverrideController FIJHNDIOBNF; // 0x118
	private static AnimatorOverrideController MDNKLLBPNKN; // 0xB8
	private static AnimatorOverrideController KHHJBGDKENC; // 0xC0
	private bool AEFIFLBEMKI; // 0x120
	private RuntimeAnimatorController JHFLHPIGMPK; // 0x128
	private bool AKKKCIKOCMH; // 0x130
	private static int BALNPAIKMEJ; // 0xC8
	private static int POCLOCLMOAN; // 0xCC
	public static bool ClearInvisibleController; // 0xD0
	public static bool ClearInvisibleAnimatorCache; // 0xD1
	public HHHJFIKEKPA m_UGCPlayAnimCallback; // 0x138
	private static Dictionary<string, AnimationClip> GCOPJKNGNJG; // 0xD8
	private static Dictionary<string, Dictionary<string, string>> KNIFHJOJNFJ; // 0xE0
	private static bool DIFEIDKCOKD; // 0xE8
	private static Dictionary<string, AnimationClip> LNJKPFDCDLA; // 0xF0
	private static bool DJHFMDLCNJG; // 0xF8
	private static Dictionary<string, AnimationClip> PJBEKIBNKHN; // 0x100
	private static List<AnimatorOverrideController> JLBLFGGMKOL; // 0x108
	private static Dictionary<string, int> KDDINNIFICE; // 0x110
	private static Dictionary<string, int> AEBKLPMCPHG; // 0x118
	private const int JGHPJOIJPAP = 5;
	private const int CLFHCLBMIBN = 0;
	private const bool EMBDNEJGFFL = true;
	private const bool KOAAHCJBPDP = false;
	private bool PBNNIHOBCEL; // 0x140
	private int BEIEKAMEMKL; // 0x144
	private Dictionary<string, NewPlayerAnimationSystemComponent.PFEDJNANJHA> GIENKMFKPGJ; // 0x148
	private int BDMEPEHNOLP; // 0x150
	private AnimatorOverrideController CBIHFKGGGGJ; // 0x158

	// Properties
	private static bool PIEOALHCBHL { get; }
	public bool NOGFMBJCKKC { get; set; }
	public bool BAADFNDOHLN { get; }
	private bool GHECIIFGFED { get; }
	private bool NIFKPPCLHAM { get; }
	public bool MMPCHAAHDIE { get; set; }
	public bool LABDEEJICBN { get; set; }
	public float LMKEBDGJIBM { get; }
	private AnimatorOverrideController KLMPNLALGJK { get; }
	private bool IJDEDJIMOCK { get; }

	// Methods

	// RVA: 0x5D2D63C Offset: 0x5D2D63C VA: 0x5D2D63C Slot: 20
	public override float GetRealSpeed() { }

	// RVA: 0x5D2D6A4 Offset: 0x5D2D6A4 VA: 0x5D2D6A4
	private static bool MKBFFABFNHB() { }

	// RVA: 0x5D2D7B0 Offset: 0x5D2D7B0 VA: 0x5D2D7B0
	public bool get_UGCSettedFemale() { }

	// RVA: 0x5D2D810 Offset: 0x5D2D810 VA: 0x5D2D810
	public void set_UGCSettedFemale(bool JMBIHKHIHFF) { }

	// RVA: 0x5D2D878 Offset: 0x5D2D878 VA: 0x5D2D878
	public bool get_IsPlayEmoteFinish() { }

	// RVA: 0x5D2D8D0 Offset: 0x5D2D8D0 VA: 0x5D2D8D0
	private bool JJGKFKDABHN() { }

	// RVA: 0x5D2D9C4 Offset: 0x5D2D9C4 VA: 0x5D2D9C4
	public void SetCrossOverAnimSpeed(float KJFCIJHFHHM) { }

	// RVA: 0x5D2DAEC Offset: 0x5D2DAEC VA: 0x5D2DAEC
	public void ResetAnimationSpeed() { }

	// RVA: 0x5D2DB6C Offset: 0x5D2DB6C VA: 0x5D2DB6C
	public void SetAnimationSpeed(float KJFCIJHFHHM) { }

	// RVA: 0x5D2DCC4 Offset: 0x5D2DCC4 VA: 0x5D2DCC4 Slot: 21
	public virtual void Init(Player CPPADHGBCEG) { }

	// RVA: 0x5D2E520 Offset: 0x5D2E520 VA: 0x5D2E520
	private bool ANJGJOCLPBN() { }

	// RVA: 0x5D2E5D4 Offset: 0x5D2E5D4 VA: 0x5D2E5D4
	public bool get_DoCrossFrameUpdate() { }

	// RVA: 0x5D2E40C Offset: 0x5D2E40C VA: 0x5D2E40C
	public void set_DoCrossFrameUpdate(bool JMBIHKHIHFF) { }

	// RVA: 0x5D2E62C Offset: 0x5D2E62C VA: 0x5D2E62C
	public AnimationRuntimeHandle PlayCustomAnimUpper(ResourceID DHOAGPPIFPJ, bool MIEDBCEDIEL = false, float JLOEJDIKKGO = 0) { }

	[IDTag(0)]
	// RVA: 0x5D2E97C Offset: 0x5D2E97C VA: 0x5D2E97C
	public AnimationRuntimeHandle PlayCustomAnim(ResourceID DHOAGPPIFPJ, bool MIEDBCEDIEL = false, float JLOEJDIKKGO = 0, bool IMBOPABBACA = false, Action PKDILIFGKIM, float HIGABCLNGNC = 0) { }

	// RVA: 0x5D2EB58 Offset: 0x5D2EB58 VA: 0x5D2EB58
	public AnimationRuntimeHandle PlayKnockDownAnim(bool PMLKBPJMNMD = false) { }

	// RVA: 0x5D2EF64 Offset: 0x5D2EF64 VA: 0x5D2EF64
	private bool LCJGPFPDPLM(AnimationClip GHEGOIDHCGI) { }

	// RVA: 0x5D2F1A8 Offset: 0x5D2F1A8 VA: 0x5D2F1A8
	public void ClearCustomAnim() { }

	// RVA: 0x5D2F664 Offset: 0x5D2F664 VA: 0x5D2F664
	public void ClearFreezeEmote() { }

	// RVA: 0x5D2F700 Offset: 0x5D2F700 VA: 0x5D2F700
	public void ClearEmoteIdle() { }

	[IDTag(1)]
	// RVA: 0x5D2F79C Offset: 0x5D2F79C VA: 0x5D2F79C
	public AnimationRuntimeHandle PlayCustomAnim(AnimationClip GHEGOIDHCGI, bool MIEDBCEDIEL = false, float JLOEJDIKKGO = 0) { }

	// RVA: 0x5D2F8C8 Offset: 0x5D2F8C8 VA: 0x5D2F8C8
	public AnimationRuntimeHandle PlayExecutionAnim(ResourceID DHOAGPPIFPJ, bool MIEDBCEDIEL = false, float JLOEJDIKKGO = 0) { }

	// RVA: 0x5D2FAB0 Offset: 0x5D2FAB0 VA: 0x5D2FAB0
	public void LoadCustomLastKillAnim(ResourceID PCDIMPDEEBC) { }

	// RVA: 0x5D2FCE4 Offset: 0x5D2FCE4 VA: 0x5D2FCE4
	public void PlayFreezeCustomAnim(ResourceID PNKPFNCPHMI, ResourceID JALCBMNMGEK) { }

	// RVA: 0x5D2FF10 Offset: 0x5D2FF10 VA: 0x5D2FF10 Slot: 13
	protected override void OnHandleAnimationFinished(AnimationID JPICNBIKLEM) { }

	// RVA: 0x5D30120 Offset: 0x5D30120 VA: 0x5D30120
	public void PlayPartyDance(ResourceID DHOAGPPIFPJ, float OFCFNLLOCCI = 0) { }

	// RVA: 0x5D303B0 Offset: 0x5D303B0 VA: 0x5D303B0
	public void PlaySitting() { }

	// RVA: 0x5D30A40 Offset: 0x5D30A40 VA: 0x5D30A40
	public float GetCurrentAnimationnNormalizedTime() { }

	// RVA: 0x5D30BB8 Offset: 0x5D30BB8 VA: 0x5D30BB8
	public float GetCurrentAnimationLength() { }

	// RVA: 0x5D30D30 Offset: 0x5D30D30 VA: 0x5D30D30
	public bool CurrentAnimationIsName(string AJMECPJJKMB) { }

	// RVA: 0x5D30EC0 Offset: 0x5D30EC0 VA: 0x5D30EC0
	public void PlayBeginCreep(JKLBHBEFFAI JMLOOOFKICG) { }

	// RVA: 0x5D3100C Offset: 0x5D3100C VA: 0x5D3100C
	public bool IsDuringCreep() { }

	// RVA: 0x5D311F4 Offset: 0x5D311F4 VA: 0x5D311F4 Slot: 22
	public virtual void PlayEndCreep(JKLBHBEFFAI GEFBNGGJDEA) { }

	// RVA: 0x5D312F0 Offset: 0x5D312F0 VA: 0x5D312F0
	private bool KCOCENMCEKF() { }

	// RVA: 0x5D31398 Offset: 0x5D31398 VA: 0x5D31398
	public bool get_IsAttackRight() { }

	// RVA: 0x5D313F8 Offset: 0x5D313F8 VA: 0x5D313F8
	public void set_IsAttackRight(bool JMBIHKHIHFF) { }

	// RVA: 0x5D31460 Offset: 0x5D31460 VA: 0x5D31460 Slot: 23
	public virtual void PlayFireAnim(bool CIIBHCHCGHF = false) { }

	// RVA: 0x5D31DBC Offset: 0x5D31DBC VA: 0x5D31DBC Slot: 24
	protected virtual void BHEHMMAKBGF() { }

	// RVA: 0x5D31E84 Offset: 0x5D31E84 VA: 0x5D31E84 Slot: 25
	protected virtual bool BAMDEKECNKA() { }

	// RVA: 0x5D31F2C Offset: 0x5D31F2C VA: 0x5D31F2C Slot: 26
	protected virtual bool FEMGOIGNNDB() { }

	// RVA: 0x5D31FD4 Offset: 0x5D31FD4 VA: 0x5D31FD4 Slot: 27
	public virtual void PlayWholeBodyFireAnim(float JLOEJDIKKGO = 0) { }

	// RVA: 0x5D32248 Offset: 0x5D32248 VA: 0x5D32248 Slot: 28
	public virtual void PlayMeleeEnergyChargeAnimation(float JLOEJDIKKGO = 0) { }

	// RVA: 0x5D32324 Offset: 0x5D32324 VA: 0x5D32324 Slot: 29
	public virtual void PlayMeleeEnergyEndAnimation(float JLOEJDIKKGO = 0) { }

	// RVA: 0x5D32400 Offset: 0x5D32400 VA: 0x5D32400 Slot: 30
	public virtual void PlayMeleeEnergyAttackAnimation(float JLOEJDIKKGO = 0) { }

	// RVA: 0x5D32520 Offset: 0x5D32520 VA: 0x5D32520 Slot: 31
	public virtual void PlayStopFire() { }

	// RVA: 0x5D32704 Offset: 0x5D32704 VA: 0x5D32704 Slot: 32
	public virtual void PlayReloadAnim(float PLIGAAJEHBO = 1) { }

	// RVA: 0x5D32934 Offset: 0x5D32934 VA: 0x5D32934 Slot: 33
	public virtual void ChangeReloadAnimSpeed(float PLIGAAJEHBO = 1) { }

	// RVA: 0x5D329E0 Offset: 0x5D329E0 VA: 0x5D329E0 Slot: 34
	protected virtual void OOOIJFKOGHD() { }

	// RVA: 0x5D32AA8 Offset: 0x5D32AA8 VA: 0x5D32AA8 Slot: 35
	public virtual bool IsPlayingStandReloadAnim() { }

	// RVA: 0x5D32B48 Offset: 0x5D32B48 VA: 0x5D32B48 Slot: 36
	public virtual void PlaySegmentReloadLoopAnim(float PLIGAAJEHBO = 1) { }

	// RVA: 0x5D32D78 Offset: 0x5D32D78 VA: 0x5D32D78 Slot: 37
	public virtual void PlaySegmentReloadEndAnim(float PLIGAAJEHBO = 1) { }

	// RVA: 0x5D32FA8 Offset: 0x5D32FA8 VA: 0x5D32FA8 Slot: 38
	protected virtual void CNENAKBBMBC() { }

	// RVA: 0x5D33070 Offset: 0x5D33070 VA: 0x5D33070 Slot: 39
	protected virtual void LNKIOMPJLCJ() { }

	// RVA: 0x5D33138 Offset: 0x5D33138 VA: 0x5D33138 Slot: 40
	public virtual bool IsPlayingStandSegmentReloadLoopAnim() { }

	// RVA: 0x5D331E0 Offset: 0x5D331E0 VA: 0x5D331E0 Slot: 41
	public virtual bool IsPlayingStandSegmentReloadEndAnim() { }

	// RVA: 0x5D33288 Offset: 0x5D33288 VA: 0x5D33288
	public bool IsPlayingSegmentReloadEndAnim() { }

	// RVA: 0x5D333C0 Offset: 0x5D333C0 VA: 0x5D333C0
	public bool IsPlayingSegmentReloadAnim() { }

	// RVA: 0x5D33580 Offset: 0x5D33580 VA: 0x5D33580 Slot: 42
	public virtual bool IsPlayingCrawlToStandAnim() { }

	// RVA: 0x5D33628 Offset: 0x5D33628 VA: 0x5D33628
	public void PlayFallingLandAnim(float OPHHGFBIBOG = 1, bool PMLKBPJMNMD = false) { }

	// RVA: 0x5D33764 Offset: 0x5D33764 VA: 0x5D33764
	private static bool DDECBJGGPKO(float JLOEJDIKKGO) { }

	// RVA: 0x5D337C0 Offset: 0x5D337C0 VA: 0x5D337C0
	public void PlayParartureAmim(bool EHGLNALJCCN, float JLOEJDIKKGO = 0) { }

	// RVA: 0x5D33944 Offset: 0x5D33944 VA: 0x5D33944 Slot: 43
	public virtual void PlayHitFlyEndAnimation(float KJFCIJHFHHM = 1) { }

	// RVA: 0x5D33A4C Offset: 0x5D33A4C VA: 0x5D33A4C Slot: 44
	public virtual void PlayCarryingAnim() { }

	// RVA: 0x5D33D58 Offset: 0x5D33D58 VA: 0x5D33D58 Slot: 45
	public virtual void StopCarryingAnim() { }

	// RVA: 0x5D33DB4 Offset: 0x5D33DB4 VA: 0x5D33DB4 Slot: 46
	public virtual void UpdateCarryingAnim() { }

	// RVA: 0x5D33F74 Offset: 0x5D33F74 VA: 0x5D33F74 Slot: 47
	public virtual void PlayPassiveMovingStartAnim() { }

	// RVA: 0x5D33FE8 Offset: 0x5D33FE8 VA: 0x5D33FE8 Slot: 48
	public virtual void PlayPassiveMovingEndAnim() { }

	// RVA: 0x5D3405C Offset: 0x5D3405C VA: 0x5D3405C Slot: 49
	public virtual void PlayBeingCarriedAnim() { }

	// RVA: 0x5D342EC Offset: 0x5D342EC VA: 0x5D342EC Slot: 50
	public virtual void StopBeingCarriedAnim() { }

	// RVA: 0x5D34348 Offset: 0x5D34348 VA: 0x5D34348 Slot: 51
	public virtual void UpdateBeingCarriedAnim() { }

	// RVA: 0x5D341A0 Offset: 0x5D341A0 VA: 0x5D341A0
	private bool ABLJBOOFFIA() { }

	// RVA: 0x5D34520 Offset: 0x5D34520 VA: 0x5D34520
	private void NDCJACKPGOK() { }

	// RVA: 0x5D34660 Offset: 0x5D34660 VA: 0x5D34660 Slot: 52
	public virtual AnimationID PlayChangeWeaponAnim(LLKBKJNHFAO HPAKKCNDGNG, float KJFCIJHFHHM = 1) { }

	// RVA: 0x5D34CE0 Offset: 0x5D34CE0 VA: 0x5D34CE0 Slot: 53
	protected virtual AnimationID CIJCKMIKCPB() { }

	// RVA: 0x5D34910 Offset: 0x5D34910 VA: 0x5D34910
	private bool JCLPKBGBIIK(string MKAGLAHMEAL) { }

	// RVA: 0x5D34E40 Offset: 0x5D34E40 VA: 0x5D34E40 Slot: 54
	public virtual void Play1PSightAnim() { }

	// RVA: 0x5D34E9C Offset: 0x5D34E9C VA: 0x5D34E9C
	public void PlayStartSkyDiving(bool LJOCLJKHLNJ) { }

	// RVA: 0x5D34FC4 Offset: 0x5D34FC4 VA: 0x5D34FC4
	public void PlayStartTeamFlightSkyDiving(bool LJOCLJKHLNJ = false, float JLOEJDIKKGO = 0) { }

	// RVA: 0x5D35230 Offset: 0x5D35230 VA: 0x5D35230
	public void PlayStartTeamSkyDriving(bool HALKDMDHLBC, float JLOEJDIKKGO = 0) { }

	// RVA: 0x5D35400 Offset: 0x5D35400 VA: 0x5D35400
	public void PlayFlightGetOffBoard() { }

	// RVA: 0x5D355E8 Offset: 0x5D355E8 VA: 0x5D355E8
	public void PlayFlightOpenAnim(float JLOEJDIKKGO = 0) { }

	// RVA: 0x5D3586C Offset: 0x5D3586C VA: 0x5D3586C
	public void PlayFlightGetOnBoard(KJKGOBJGPPO CLINJNGEFMH = 0) { }

	// RVA: 0x5D35A44 Offset: 0x5D35A44 VA: 0x5D35A44
	public void PlayStartFlightSkyDiving(bool LJOCLJKHLNJ, KJKGOBJGPPO CLINJNGEFMH = 0) { }

	// RVA: 0x5D35C00 Offset: 0x5D35C00 VA: 0x5D35C00
	public void PlayStartFlightParachuting(bool HALKDMDHLBC, KJKGOBJGPPO CLINJNGEFMH = 0, float JLOEJDIKKGO = 0) { }

	// RVA: 0x5D35EF4 Offset: 0x5D35EF4 VA: 0x5D35EF4
	public void PlayStartSkyDriving(bool HALKDMDHLBC, KJKGOBJGPPO CLINJNGEFMH = 0) { }

	// RVA: 0x5D360B8 Offset: 0x5D360B8 VA: 0x5D360B8
	public void PlayStartSkySurfing(bool HALKDMDHLBC) { }

	// RVA: 0x5D361E8 Offset: 0x5D361E8 VA: 0x5D361E8
	public void PlayStartParachuting() { }

	// RVA: 0x5D362A8 Offset: 0x5D362A8 VA: 0x5D362A8
	public void PlayStartSwimming(Player.FMMPPDGAMIJ JFPMEAGNLHN) { }

	// RVA: 0x5D363D8 Offset: 0x5D363D8 VA: 0x5D363D8
	public void PlaySwimmingToSurf() { }

	// RVA: 0x5D364A0 Offset: 0x5D364A0 VA: 0x5D364A0
	public void PlayJump(bool NMPGAAGKNBF = false) { }

	// RVA: 0x5D3657C Offset: 0x5D3657C VA: 0x5D3657C Slot: 55
	public virtual void PlayJumpLand() { }

	// RVA: 0x5D36644 Offset: 0x5D36644 VA: 0x5D36644
	public void PlaySecondJump() { }

	// RVA: 0x5D3670C Offset: 0x5D3670C VA: 0x5D3670C
	public void PlaySecondJumpRush() { }

	// RVA: 0x5D367CC Offset: 0x5D367CC VA: 0x5D367CC
	private bool BFLHOCCKEDM() { }

	// RVA: 0x5D3690C Offset: 0x5D3690C VA: 0x5D3690C
	public void PlaySpeedRunwayDashStart() { }

	// RVA: 0x5D369D8 Offset: 0x5D369D8 VA: 0x5D369D8
	public void PlaySpeedRunwayDashLoop() { }

	// RVA: 0x5D36AE4 Offset: 0x5D36AE4 VA: 0x5D36AE4
	public void StopSpeedRunwayDash() { }

	// RVA: 0x5D36C10 Offset: 0x5D36C10 VA: 0x5D36C10
	public void PlayHitAnimation() { }

	// RVA: 0x5D36E10 Offset: 0x5D36E10 VA: 0x5D36E10
	public void PlayDead(bool IFMANLDLCEO, IOLOFACDBII BOHHPCALIDA = 0) { }

	// RVA: 0x5D371B8 Offset: 0x5D371B8 VA: 0x5D371B8
	public void PlayLastKillAnimation() { }

	// RVA: 0x5D37278 Offset: 0x5D37278 VA: 0x5D37278
	public void SetDeadAnimation() { }

	// RVA: 0x5D37340 Offset: 0x5D37340 VA: 0x5D37340
	public void PlayRescueAnimation(bool MMIFKFMIBIK) { }

	// RVA: 0x5D375C4 Offset: 0x5D375C4 VA: 0x5D375C4
	public void PlayCureAnimation(bool MMIFKFMIBIK) { }

	// RVA: 0x5D37A34 Offset: 0x5D37A34 VA: 0x5D37A34
	public void PlayEatMushRoomAnimation(bool MMIFKFMIBIK) { }

	// RVA: 0x5D37C8C Offset: 0x5D37C8C VA: 0x5D37C8C
	public void PlayRepairingAnimation(bool MMIFKFMIBIK) { }

	// RVA: 0x5D37FC8 Offset: 0x5D37FC8 VA: 0x5D37FC8
	public float PlaySummoningAnimation(ResourceID MLJDBBLAPNN, bool MIEDBCEDIEL, bool AGGGPFDEMJB) { }

	// RVA: 0x5D3820C Offset: 0x5D3820C VA: 0x5D3820C
	public void PlayPreparationAnimation(bool MMIFKFMIBIK) { }

	// RVA: 0x5D38644 Offset: 0x5D38644 VA: 0x5D38644 Slot: 56
	public virtual void PlayTriggerGrenade() { }

	// RVA: 0x5D3873C Offset: 0x5D3873C VA: 0x5D3873C Slot: 57
	public virtual void PlayStartGrenade(bool MMIFKFMIBIK) { }

	// RVA: 0x5D38B3C Offset: 0x5D38B3C VA: 0x5D38B3C Slot: 58
	public virtual void PlayStartThrowKnife(bool MMIFKFMIBIK) { }

	// RVA: 0x5D38DE0 Offset: 0x5D38DE0 VA: 0x5D38DE0
	public void PlayPullBolt(float JNOMAKPPLNH = 1) { }

	// RVA: 0x5D38FA4 Offset: 0x5D38FA4 VA: 0x5D38FA4
	public void PlaySkateboard() { }

	// RVA: 0x5D39130 Offset: 0x5D39130 VA: 0x5D39130
	public void PlaySkateboardDash() { }

	// RVA: 0x5D391F8 Offset: 0x5D391F8 VA: 0x5D391F8
	public void PlaySkateboardJump() { }

	// RVA: 0x5D392C0 Offset: 0x5D392C0 VA: 0x5D392C0
	public void PlaySkateboardLand(float OPHHGFBIBOG = 1) { }

	// RVA: 0x5D393E8 Offset: 0x5D393E8 VA: 0x5D393E8 Slot: 59
	public virtual void PlayInspectorAnim() { }

	// RVA: 0x5D39444 Offset: 0x5D39444 VA: 0x5D39444
	public void SetParachutingSpeed(float KKKKBHNDPPE, float EKFGEDMEMIF) { }

	// RVA: 0x5D39578 Offset: 0x5D39578 VA: 0x5D39578
	public void SetJetFlySpeed(float KKKKBHNDPPE, float EKFGEDMEMIF) { }

	// RVA: 0x5D3966C Offset: 0x5D3966C VA: 0x5D3966C
	public void SetSkydivingSpeed(float EKFGEDMEMIF) { }

	// RVA: 0x5D397BC Offset: 0x5D397BC VA: 0x5D397BC
	public void SetSkysurfingSpeed(float EKFGEDMEMIF) { }

	// RVA: 0x5D398C8 Offset: 0x5D398C8 VA: 0x5D398C8
	public void SetFlightRoamSpeed(float KKKKBHNDPPE, float EKFGEDMEMIF) { }

	// RVA: 0x5D399BC Offset: 0x5D399BC VA: 0x5D399BC Slot: 60
	public virtual void GetOnVehicle(int NAMFLEDCGNB) { }

	// RVA: 0x5D39B24 Offset: 0x5D39B24 VA: 0x5D39B24 Slot: 61
	public virtual void GetOffVehicle() { }

	// RVA: 0x5D39A20 Offset: 0x5D39A20 VA: 0x5D39A20
	private void APENDHFMMKE(float NAMFLEDCGNB) { }

	// RVA: 0x5D39B80 Offset: 0x5D39B80 VA: 0x5D39B80 Slot: 62
	protected virtual float BDAGJIKJLHP(float NJIAEPFHHFD) { }

	// RVA: 0x5D39BEC Offset: 0x5D39BEC VA: 0x5D39BEC
	public float get_LastSpeedZ() { }

	// RVA: 0x5D39C4C Offset: 0x5D39C4C VA: 0x5D39C4C Slot: 63
	public virtual void SetSpeed(float KKKKBHNDPPE, float EKFGEDMEMIF, bool EBNAJDNEDAJ = false) { }

	// RVA: 0x5D3A22C Offset: 0x5D3A22C VA: 0x5D3A22C
	public void SetFPPFiringTime(float KBPBPLDHBCA) { }

	// RVA: 0x5D3A2F4 Offset: 0x5D3A2F4 VA: 0x5D3A2F4
	public void SetInShoal(bool EODAIFBHIPI) { }

	// RVA: 0x5D3A3CC Offset: 0x5D3A3CC VA: 0x5D3A3CC
	public void UpdateAnimSpeed(float KJFCIJHFHHM) { }

	// RVA: 0x5D3A4D4 Offset: 0x5D3A4D4 VA: 0x5D3A4D4
	public void SetVehicleSteeringAngle(float PCECDOJFDCB) { }

	// RVA: 0x5D3A594 Offset: 0x5D3A594 VA: 0x5D3A594
	public void SetHasDriver(float PCECDOJFDCB) { }

	// RVA: 0x5D32648 Offset: 0x5D32648 VA: 0x5D32648
	public void RefreshBaseLayerDefaultState(bool MLKBPGGLPKJ = false) { }

	// RVA: 0x5D3A640 Offset: 0x5D3A640 VA: 0x5D3A640
	public void ResetToAnimatorDefaultState() { }

	// RVA: 0x5D3A77C Offset: 0x5D3A77C VA: 0x5D3A77C
	public void UpdateSpeedScale(float FPABCHIFELI) { }

	// RVA: 0x5D3A93C Offset: 0x5D3A93C VA: 0x5D3A93C
	private Dictionary<string, AnimationClip> CICCPKNDBME(Dictionary<string, AnimationClip> NKGCBIABOPH, AnimatorOverrideController FGMPDLCGFIP) { }

	// RVA: 0x5D3ADA8 Offset: 0x5D3ADA8 VA: 0x5D3ADA8
	private void PKEPFDGIHAN(RuntimeAnimatorController FGMPDLCGFIP) { }

	// RVA: 0x5D3AFE8 Offset: 0x5D3AFE8 VA: 0x5D3AFE8
	private void GHEJELLAHIA(RuntimeAnimatorController FGMPDLCGFIP) { }

	// RVA: 0x5D3B214 Offset: 0x5D3B214 VA: 0x5D3B214
	public void ReplaceJumpLandingClip() { }

	// RVA: 0x5D3B870 Offset: 0x5D3B870 VA: 0x5D3B870
	public void RecoverJumpLandingClip() { }

	// RVA: 0x5D3B9FC Offset: 0x5D3B9FC VA: 0x5D3B9FC Slot: 9
	protected override uint GetMaxLayerUsed() { }

	// RVA: 0x5D3BAB0 Offset: 0x5D3BAB0 VA: 0x5D3BAB0 Slot: 14
	protected override void BeforeTransitionToDefaultStateAfterFinish() { }

	// RVA: 0x5D3BB84 Offset: 0x5D3BB84 VA: 0x5D3BB84 Slot: 64
	public virtual bool IsNotNeedRefreshUpbodyLayer() { }

	// RVA: 0x5D33C64 Offset: 0x5D33C64 VA: 0x5D33C64
	public bool IsPlayingStandFire() { }

	// RVA: 0x5D3BBE0 Offset: 0x5D3BBE0 VA: 0x5D3BBE0
	public bool IsPlayingGrendaFireEnd() { }

	// RVA: 0x5D3BC88 Offset: 0x5D3BC88 VA: 0x5D3BC88 Slot: 15
	protected override void OnTransitionToDefaultState(int GKBLMFEOGJP, bool PMLKBPJMNMD = false, bool MLKBPGGLPKJ = false) { }

	// RVA: 0x5D3C300 Offset: 0x5D3C300 VA: 0x5D3C300
	private void CPEFAEMIKMI(bool PMLKBPJMNMD = false, bool MLKBPGGLPKJ = false) { }

	// RVA: 0x5D3DDC8 Offset: 0x5D3DDC8 VA: 0x5D3DDC8 Slot: 18
	protected override void Awake() { }

	// RVA: 0x5D35758 Offset: 0x5D35758 VA: 0x5D35758
	public void SetAnimatorCullingMode(AnimatorCullingMode MMBDLLAIKPE) { }

	// RVA: 0x5D3DEE8 Offset: 0x5D3DEE8 VA: 0x5D3DEE8
	public void SetForceAnimatorAlwaysAnimate(bool IAMENMONCDO, string MKAGLAHMEAL) { }

	// RVA: 0x5D354F0 Offset: 0x5D354F0 VA: 0x5D354F0
	public void ReSetAnimatorCullingMode() { }

	// RVA: 0x5D3E328 Offset: 0x5D3E328 VA: 0x5D3E328 Slot: 19
	public override void EnableAnimator(bool FDCDCCLENBC) { }

	// RVA: 0x5D3E400 Offset: 0x5D3E400 VA: 0x5D3E400 Slot: 11
	public override void OnAnimControllerSwitched() { }

	// RVA: 0x5D3E6FC Offset: 0x5D3E6FC VA: 0x5D3E6FC
	public void Tick(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5D3ED1C Offset: 0x5D3ED1C VA: 0x5D3ED1C Slot: 65
	protected virtual void LateUpdate() { }

	// RVA: 0x5D3EF34 Offset: 0x5D3EF34 VA: 0x5D3EF34
	public void SetEnableOptAnimationIntervalByFrustum(bool HKFDKOHDDEG) { }

	// RVA: 0x5D3E878 Offset: 0x5D3E878 VA: 0x5D3E878
	public void UpdateAnimator(bool EBFJNJHJIEI = false) { }

	// RVA: 0x5D3EFEC Offset: 0x5D3EFEC VA: 0x5D3EFEC
	public void DisableCrossFrameUpdate() { }

	// RVA: 0x5D3F050 Offset: 0x5D3F050 VA: 0x5D3F050
	public void ResetCrossFrameUpdate() { }

	// RVA: 0x5D3F0F8 Offset: 0x5D3F0F8 VA: 0x5D3F0F8
	public void ForceUpdateAnimator(bool LOPDPBJBDDI = false) { }

	// RVA: -1 Offset: -1 Slot: 16
	protected override T PlayAnimInternal<T>(AnimationConfigData BHALEMFNGJN, bool PMLKBPJMNMD, float IPMIJIHIPHF = 0, bool MIEDBCEDIEL = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7971F7C Offset: 0x7971F7C VA: 0x7971F7C
	|-NewPlayerAnimationSystemComponent.PlayAnimInternal<object>
	*/

	// RVA: 0x5D3F3E0 Offset: 0x5D3F3E0 VA: 0x5D3F3E0
	public void AddAnimSkip(AnimationID JPICNBIKLEM) { }

	// RVA: 0x5D3F4B0 Offset: 0x5D3F4B0 VA: 0x5D3F4B0
	public void RemoveAnimSkip(AnimationID JPICNBIKLEM) { }

	// RVA: 0x5D3DCF8 Offset: 0x5D3DCF8 VA: 0x5D3DCF8
	private bool BCOIBCFKEBE(AnimationID JPICNBIKLEM) { }

	// RVA: 0x5D3F580 Offset: 0x5D3F580 VA: 0x5D3F580
	public static void ReleaseStaticResources() { }

	// RVA: 0x5D2FFA0 Offset: 0x5D2FFA0 VA: 0x5D2FFA0
	public bool IsEmoteAnim(AnimationID JPICNBIKLEM) { }

	// RVA: 0x5D3F950 Offset: 0x5D3F950 VA: 0x5D3F950
	public bool IsChangeWeaponAnim(AnimationID JPICNBIKLEM) { }

	// RVA: 0x5D3FBFC Offset: 0x5D3FBFC VA: 0x5D3FBFC
	public bool IsPlayingEmoteAnim() { }

	// RVA: 0x5D3FCF0 Offset: 0x5D3FCF0 VA: 0x5D3FCF0
	public bool IsPlayingSameCustomAnimation(ResourceID JPICNBIKLEM) { }

	// RVA: 0x5D3FF34 Offset: 0x5D3FF34 VA: 0x5D3FF34
	public void BindTransformerAnimator(Animator HAEFGIAMMFA, bool PPKOJOBPIJI = false) { }

	// RVA: 0x5D40918 Offset: 0x5D40918 VA: 0x5D40918
	private void KNGGCLOFAEM(Animator HAEFGIAMMFA, bool PPKOJOBPIJI) { }

	// RVA: 0x5D40E24 Offset: 0x5D40E24 VA: 0x5D40E24
	public void SetAnimatorFloat(int MGLNGCPFCNP, float JMBIHKHIHFF) { }

	// RVA: 0x5D40EA8 Offset: 0x5D40EA8 VA: 0x5D40EA8
	public void SetAnimatorBool(int MGLNGCPFCNP, bool JMBIHKHIHFF) { }

	// RVA: 0x5D40F34 Offset: 0x5D40F34 VA: 0x5D40F34
	public void SetAnimatorTrigger(int AJMECPJJKMB, bool OCLKACJHJOO) { }

	// RVA: 0x5D40FDC Offset: 0x5D40FDC VA: 0x5D40FDC
	public void SlavePlay(int KIHLDJLPCHE, int GMNFOKAPAHO, float JLOEJDIKKGO) { }

	// RVA: 0x5D41150 Offset: 0x5D41150 VA: 0x5D41150 Slot: 66
	protected virtual void DHDBIDNMKFO(Player CPPADHGBCEG) { }

	// RVA: 0x5D4135C Offset: 0x5D4135C VA: 0x5D4135C
	public void DisableDynamicAnimationFlag(bool HCMOMEBOODN) { }

	// RVA: 0x5D413CC Offset: 0x5D413CC VA: 0x5D413CC
	public void Clear() { }

	[Conditional("SBT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Conditional("RCT_BUILD")]
	// RVA: 0x5D415AC Offset: 0x5D415AC VA: 0x5D415AC
	private static void APFNCGLBKCB(string EAGECFPGCCI) { }

	// RVA: 0x5D2E7E8 Offset: 0x5D2E7E8 VA: 0x5D2E7E8
	private void EPPOFNGJKGD(string LJLEEIFBDKA, AnimRef JMILKHIGGKO, float HIGABCLNGNC = 0) { }

	// RVA: 0x5D2F244 Offset: 0x5D2F244 VA: 0x5D2F244
	private AnimatorOverrideController PDJGKMLEBAG(string LJLEEIFBDKA, AnimationClip GHEGOIDHCGI) { }

	// RVA: 0x5D41668 Offset: 0x5D41668 VA: 0x5D41668
	private AnimatorOverrideController JEDDIJKCCGG(string LJLEEIFBDKA, AnimationClip GHEGOIDHCGI) { }

	// RVA: 0x5D41F44 Offset: 0x5D41F44 VA: 0x5D41F44
	private static void NPIEBLFIJHG(RuntimeAnimatorController FMPONCEJKEL, AnimatorOverrideController DNMEJHLEHIF) { }

	// RVA: 0x5D42070 Offset: 0x5D42070 VA: 0x5D42070
	private static void JJHDPLBFFPA(AnimatorOverrideController HEIHECLHKCD, AnimatorOverrideController DNMEJHLEHIF) { }

	// RVA: 0x5D41CF4 Offset: 0x5D41CF4 VA: 0x5D41CF4
	private AnimatorOverrideController AIBDEFHAMIE(string LJLEEIFBDKA, AnimationClip GHEGOIDHCGI) { }

	// RVA: 0x5D42194 Offset: 0x5D42194 VA: 0x5D42194
	public void ClearControllerAndCache() { }

	// RVA: 0x5D42460 Offset: 0x5D42460 VA: 0x5D42460
	public void ClearAnimatorControllerAndCache() { }

	// RVA: 0x5D425D0 Offset: 0x5D425D0 VA: 0x5D425D0
	public void ClearAnimatorCache() { }

	// RVA: 0x5D42764 Offset: 0x5D42764 VA: 0x5D42764
	private void HIGFGDBBDFO(ref AnimatorOverrideController OJKJFJCGJPP) { }

	// RVA: 0x5D42A30 Offset: 0x5D42A30 VA: 0x5D42A30
	public bool NeedSetController() { }

	// RVA: 0x5D42B4C Offset: 0x5D42B4C VA: 0x5D42B4C
	public void RevertController() { }

	// RVA: 0x5D42D64 Offset: 0x5D42D64 VA: 0x5D42D64
	private void DGGACJLBBOO(AnimatorOverrideController MDDDEDIPOHL) { }

	// RVA: 0x5D430BC Offset: 0x5D430BC VA: 0x5D430BC
	private bool DGEJCMBGCGI() { }

	// RVA: 0x5D4315C Offset: 0x5D4315C VA: 0x5D4315C
	private void NGINHDIBCMM() { }

	// RVA: 0x5D434F8 Offset: 0x5D434F8 VA: 0x5D434F8
	private void BJBNIEPCCLK(string LJLEEIFBDKA, string GGDIGJCIBMB, Dictionary<string, AnimationClip> HNOEIHEIAPL) { }

	// RVA: 0x5D43770 Offset: 0x5D43770 VA: 0x5D43770
	private void JAJKPLPOLCH(AnimatorOverrideController MDDDEDIPOHL) { }

	// RVA: 0x5D441A0 Offset: 0x5D441A0 VA: 0x5D441A0 Slot: 10
	public override AnimationRuntimeHandle PlayAnim(AnimationID JPICNBIKLEM, bool KJIEHKDHEOA = false, float CDKDKLJFNEF = 0, bool PMLKBPJMNMD = false, bool MIEDBCEDIEL = false) { }

	// RVA: 0x5D3E4B4 Offset: 0x5D3E4B4 VA: 0x5D3E4B4
	internal void EBPIJACDMHA() { }

	// RVA: 0x5D2E294 Offset: 0x5D2E294 VA: 0x5D2E294
	private bool CMDFHBJPDMJ() { }

	// RVA: 0x5D45D1C Offset: 0x5D45D1C VA: 0x5D45D1C
	private bool MOLLPFJPAPL() { }

	// RVA: 0x5D45EBC Offset: 0x5D45EBC VA: 0x5D45EBC
	private bool NDBLJIJDFGC(AnimationConfigData BHALEMFNGJN) { }

	// RVA: 0x5D46040 Offset: 0x5D46040 VA: 0x5D46040
	private bool HFCHHBEMCHO(AnimationConfigData BHALEMFNGJN) { }

	// RVA: 0x5D3FEB4 Offset: 0x5D3FEB4 VA: 0x5D3FEB4
	private AnimatorOverrideController DCPMHFKLOMF() { }

	// RVA: 0x5D46128 Offset: 0x5D46128 VA: 0x5D46128
	private AnimatorOverrideController DPLMIDBLKCM() { }

	// RVA: 0x5D46200 Offset: 0x5D46200 VA: 0x5D46200
	private AnimatorOverrideController JOLKMOMBKNL() { }

	// RVA: 0x5D4635C Offset: 0x5D4635C VA: 0x5D4635C
	private AnimatorOverrideController HJGJGMHIFIG(RuntimeAnimatorController MJHINFIFIPH, ref AnimatorOverrideController LKEPEDMBNKE) { }

	[IDTag(2)]
	// RVA: 0x5D459DC Offset: 0x5D459DC VA: 0x5D459DC
	private void CIJJKLGDEHM(AnimationID JPICNBIKLEM) { }

	[IDTag(1)]
	// RVA: 0x5D46A98 Offset: 0x5D46A98 VA: 0x5D46A98
	private void CIJJKLGDEHM(AnimationID JPICNBIKLEM, string[] JDHEAMJDFDP) { }

	// RVA: 0x5D464B4 Offset: 0x5D464B4 VA: 0x5D464B4
	private void ILMIGBDJJLI(List<string[]> MBCHPGLJEAO, AnimationID JPICNBIKLEM) { }

	// RVA: 0x5D46D1C Offset: 0x5D46D1C VA: 0x5D46D1C
	private void IGHOHCBJLMO(List<AnimRef> CKFIBANKGOG, AnimationID OEHOFGIIFMA) { }

	// RVA: 0x5D46FD0 Offset: 0x5D46FD0 VA: 0x5D46FD0
	private void OEPFOLJJBJI(AnimatorOverrideController NKGCBIABOPH) { }

	// RVA: 0x5D46DF4 Offset: 0x5D46DF4 VA: 0x5D46DF4
	private bool IPHJFNBGDMN(List<AnimRef> CKFIBANKGOG, AnimatorOverrideController NKGCBIABOPH) { }

	[IDTag(0)]
	// RVA: 0x5D472B0 Offset: 0x5D472B0 VA: 0x5D472B0
	private void CIJJKLGDEHM(AnimationClip CMNEHKDCIBH) { }

	[IDTag(1)]
	// RVA: 0x5D471C0 Offset: 0x5D471C0 VA: 0x5D471C0
	private bool IAMIJOGDDLB(AnimatorOverrideController MDCDCDPOAFB) { }

	[IDTag(0)]
	// RVA: 0x5D474B4 Offset: 0x5D474B4 VA: 0x5D474B4
	private bool IAMIJOGDDLB(List<AnimationClip> FKAEAIAODGJ, AnimatorOverrideController MDCDCDPOAFB) { }

	// RVA: 0x5D476FC Offset: 0x5D476FC VA: 0x5D476FC
	private void JGKIFMELCEI(string AJMECPJJKMB, AnimationClip GHEGOIDHCGI) { }

	// RVA: 0x5D478E0 Offset: 0x5D478E0 VA: 0x5D478E0
	private AnimatorOverrideController DBBBFOFNHJM(AnimatorOverrideController MDDDEDIPOHL) { }

	// RVA: 0x5D418C8 Offset: 0x5D418C8 VA: 0x5D418C8
	private AnimatorOverrideController MIDFPAAKLMA(string LJLEEIFBDKA, AnimationClip GHEGOIDHCGI) { }

	[IDTag(1)]
	// RVA: 0x5D44E7C Offset: 0x5D44E7C VA: 0x5D44E7C
	private bool CGBFNJDLHDE(AnimationID JPICNBIKLEM) { }

	[IDTag(0)]
	// RVA: 0x5D45478 Offset: 0x5D45478 VA: 0x5D45478
	private bool CGBFNJDLHDE(AnimationID JPICNBIKLEM, string[] JDHEAMJDFDP, bool HFMOIMCOIJL = false) { }

	// RVA: 0x5D48820 Offset: 0x5D48820 VA: 0x5D48820
	private void IKKDLMKPPIL(int MBACHBPJONL) { }

	// RVA: 0x5D48884 Offset: 0x5D48884 VA: 0x5D48884
	public void PreloadVehicleDynamicClips(Vehicle MABNHGFOHON, bool IIOLGNFAHJA) { }

	// RVA: 0x5D48BA4 Offset: 0x5D48BA4 VA: 0x5D48BA4
	private void GCNKIPBGAMM(AnimationID JPICNBIKLEM, string[] NKJDPIEDPGD) { }

	// RVA: 0x5D44CC4 Offset: 0x5D44CC4 VA: 0x5D44CC4
	private string[] JOIBCFPKDOE(Vehicle MABNHGFOHON, bool IIOLGNFAHJA) { }

	// RVA: 0x5D44948 Offset: 0x5D44948 VA: 0x5D44948
	private static bool KIOGKMKKOBH(AnimationID JPICNBIKLEM) { }

	// RVA: 0x5D48C88 Offset: 0x5D48C88 VA: 0x5D48C88
	private AnimatorOverrideController BIGGKGOBLID(AnimatorOverrideController PLGGFEEPEOC) { }

	// RVA: 0x5D48744 Offset: 0x5D48744 VA: 0x5D48744
	private List<AnimationClip> DONFEIMLMBD() { }

	[IDTag(0)]
	// RVA: 0x5D48E24 Offset: 0x5D48E24 VA: 0x5D48E24 Slot: 67
	protected virtual AnimatorOverrideController KFKOICLBFFA(List<KeyValuePair<AnimationClip, AnimationClip>> OFAMNEKEEDF) { }

	[IDTag(1)]
	// RVA: 0x5D47B80 Offset: 0x5D47B80 VA: 0x5D47B80
	private void DMKDOCMOHHF(List<KeyValuePair<AnimationClip, AnimationClip>> OFAMNEKEEDF) { }

	[IDTag(0)]
	// RVA: 0x5D49320 Offset: 0x5D49320 VA: 0x5D49320
	private void DMKDOCMOHHF(ref AnimatorOverrideController CKNIFKPBOJO, List<KeyValuePair<AnimationClip, AnimationClip>> OFAMNEKEEDF) { }

	// RVA: 0x5D482B4 Offset: 0x5D482B4 VA: 0x5D482B4
	private void PCAIDBGAAAB(bool PMHGMGMCEKB, ref int MBACHBPJONL, string[] ECOHCDILBEG) { }

	// RVA: 0x5D47CA8 Offset: 0x5D47CA8 VA: 0x5D47CA8
	private void EINEJLIMKPJ(List<KeyValuePair<AnimationClip, AnimationClip>> EOPFOGINMNK, bool OMIOIMKKHBC) { }

	// RVA: 0x5D49AEC Offset: 0x5D49AEC VA: 0x5D49AEC
	private void NECGNBHCFMJ(List<KeyValuePair<AnimationClip, AnimationClip>> EOPFOGINMNK) { }

	// RVA: 0x5D49448 Offset: 0x5D49448 VA: 0x5D49448
	private void OMIKIEJKHEM(List<KeyValuePair<AnimationClip, AnimationClip>> EOPFOGINMNK) { }

	// RVA: 0x5D481CC Offset: 0x5D481CC VA: 0x5D481CC
	private void ONMPDDMGMKO(List<KeyValuePair<AnimationClip, AnimationClip>> OFAMNEKEEDF) { }

	// RVA: 0x5D49E5C Offset: 0x5D49E5C VA: 0x5D49E5C
	private void CAMECAOOJBD(AnimatorOverrideController FOLBGKJFJKL) { }

	// RVA: 0x5D4A4F4 Offset: 0x5D4A4F4 VA: 0x5D4A4F4
	private void DEDHBBPNDMG() { }

	// RVA: 0x5D4A680 Offset: 0x5D4A680 VA: 0x5D4A680
	private void GEDCOPCMBJL(Dictionary<string, AnimationClip> LIALAKPFHHO) { }

	// RVA: 0x5D4AB80 Offset: 0x5D4AB80 VA: 0x5D4AB80
	private void BEKBHBJCHMF(string[] DLBEKMIDFJH, Dictionary<string, AnimationClip> CMNEHKDCIBH) { }

	// RVA: 0x5D40D50 Offset: 0x5D40D50 VA: 0x5D40D50
	private bool ICEAILKIDOL() { }

	// RVA: 0x5D47050 Offset: 0x5D47050 VA: 0x5D47050
	private void CCPEGHNAGBK(RuntimeAnimatorController FGMPDLCGFIP) { }

	// RVA: 0x5D4AF68 Offset: 0x5D4AF68 VA: 0x5D4AF68
	private bool PLODJGFKCNL(RuntimeAnimatorController GHAMKPMAJOF) { }

	// RVA: 0x5D4B170 Offset: 0x5D4B170 VA: 0x5D4B170
	public void SwitchWeaponAnimController(AnimatorOverrideController MDDDEDIPOHL) { }

	// RVA: 0x5D4B630 Offset: 0x5D4B630 VA: 0x5D4B630 Slot: 12
	public override void SwitchAnimController(AnimatorOverrideController FGMPDLCGFIP) { }

	// RVA: 0x5D4BE20 Offset: 0x5D4BE20 VA: 0x5D4BE20
	private void CGGBHHGLJHN() { }

	// RVA: 0x5D4B710 Offset: 0x5D4B710 VA: 0x5D4B710
	protected AnimatorOverrideController IDCFLMGMHAE(AnimatorOverrideController FGMPDLCGFIP) { }

	// RVA: 0x5D4BE7C Offset: 0x5D4BE7C VA: 0x5D4BE7C
	private AnimatorOverrideController GMDGHEKNGHO(Dictionary<string, AnimationClip> IEOOFOGCKGM, AnimatorOverrideController MJHINFIFIPH) { }

	// RVA: 0x5D4BF70 Offset: 0x5D4BF70 VA: 0x5D4BF70
	private void KHGOLJEMFAL(Dictionary<string, AnimationClip> IEOOFOGCKGM, AnimatorOverrideController NKGCBIABOPH) { }

	[IDTag(1)]
	// RVA: 0x5D3AF60 Offset: 0x5D3AF60 VA: 0x5D3AF60
	private AnimatorOverrideController CAEIABNMNKB(RuntimeAnimatorController MJHINFIFIPH) { }

	[IDTag(0)]
	// RVA: 0x5D4C404 Offset: 0x5D4C404 VA: 0x5D4C404
	private AnimatorOverrideController CAEIABNMNKB(RuntimeAnimatorController MJHINFIFIPH, ref bool GHDKIPEKEFA) { }

	[IDTag(1)]
	// RVA: 0x5D4C7B8 Offset: 0x5D4C7B8 VA: 0x5D4C7B8
	private static AnimatorOverrideController KFKOICLBFFA(RuntimeAnimatorController MJHINFIFIPH) { }

	// RVA: 0x5D4B2D4 Offset: 0x5D4B2D4 VA: 0x5D4B2D4
	private void NMGGIMAPOBN(AnimatorOverrideController MDDDEDIPOHL) { }

	// RVA: 0x5D4CA88 Offset: 0x5D4CA88 VA: 0x5D4CA88
	private void CNHGEDKEGHP(NewPlayerAnimationSystemComponent.PGEMOGJIDIB IFDAMALPENG, Dictionary<string, AnimationClip> EAABLCIDFEN) { }

	// RVA: 0x5D4CB10 Offset: 0x5D4CB10 VA: 0x5D4CB10
	public void SetOverrideClips(Dictionary<string, AnimationClip> EAABLCIDFEN, NewPlayerAnimationSystemComponent.PGEMOGJIDIB IFDAMALPENG) { }

	// RVA: 0x5D4CFCC Offset: 0x5D4CFCC VA: 0x5D4CFCC
	public void SetOverrideClip(string AJMECPJJKMB, AnimationClip GHEGOIDHCGI, NewPlayerAnimationSystemComponent.PGEMOGJIDIB IFDAMALPENG) { }

	// RVA: 0x5D3B95C Offset: 0x5D3B95C VA: 0x5D3B95C
	public void ClearOverrideClip(string AJMECPJJKMB, NewPlayerAnimationSystemComponent.PGEMOGJIDIB IFDAMALPENG) { }

	// RVA: 0x5D4C84C Offset: 0x5D4C84C VA: 0x5D4C84C
	public void ClearOverrideClips(NewPlayerAnimationSystemComponent.PGEMOGJIDIB IFDAMALPENG) { }

	[IDTag(0)]
	// RVA: 0x5D4D0DC Offset: 0x5D4D0DC VA: 0x5D4D0DC
	private bool OHHEIANOLAI(NewPlayerAnimationSystemComponent.PFEDJNANJHA DKEBKBBOKPJ, NewPlayerAnimationSystemComponent.PGEMOGJIDIB IFDAMALPENG, AnimationClip GHEGOIDHCGI) { }

	[IDTag(1)]
	// RVA: 0x5D4CCFC Offset: 0x5D4CCFC VA: 0x5D4CCFC
	private bool OHHEIANOLAI(string AJMECPJJKMB, AnimationClip GHEGOIDHCGI, NewPlayerAnimationSystemComponent.PGEMOGJIDIB IFDAMALPENG) { }

	// RVA: 0x5D4D074 Offset: 0x5D4D074 VA: 0x5D4D074
	private bool IDLKNAPEGBB(NewPlayerAnimationSystemComponent.PGEMOGJIDIB GMDLNNBJEIN) { }

	// RVA: 0x5D3B530 Offset: 0x5D3B530 VA: 0x5D3B530
	private AnimatorOverrideController EDKEIMNAAPM(string LJLEEIFBDKA, AnimationClip GHEGOIDHCGI, NewPlayerAnimationSystemComponent.PGEMOGJIDIB IFDAMALPENG) { }

	// RVA: 0x5D2F4DC Offset: 0x5D2F4DC VA: 0x5D2F4DC
	private void ANBJOCDHLFL(AnimatorOverrideController FGMPDLCGFIP) { }

	// RVA: 0x5D4B494 Offset: 0x5D4B494 VA: 0x5D4B494
	private void PEHKKDOKDHL(AnimatorOverrideController LBHLAIBDKDH) { }

	// RVA: 0x5D4D3F8 Offset: 0x5D4D3F8 VA: 0x5D4D3F8
	private AnimatorOverrideController JDAELPCGEOO(AnimatorOverrideController OAHEMBIAIGI, AnimatorOverrideController LBHLAIBDKDH, bool NPHKKLFJCHF, bool IAKJFJMFGBH) { }

	// RVA: 0x5D41774 Offset: 0x5D41774 VA: 0x5D41774
	private bool EFPICFIDEBK(AnimatorOverrideController HEIHECLHKCD) { }

	// RVA: 0x5D4C67C Offset: 0x5D4C67C VA: 0x5D4C67C
	private void PMBPPEJODAB(AnimatorOverrideController DNMEJHLEHIF, ref bool AEGBNJEJJCH) { }

	// RVA: 0x5D4D868 Offset: 0x5D4D868 VA: 0x5D4D868
	private void KHKALLJMGOP(AnimatorOverrideController DNMEJHLEHIF, ref bool AEGBNJEJJCH) { }

	// RVA: 0x5D4D750 Offset: 0x5D4D750 VA: 0x5D4D750
	private void NLIGBMDDAID(AnimatorOverrideController DNMEJHLEHIF) { }

	// RVA: 0x5D42918 Offset: 0x5D42918 VA: 0x5D42918
	private void ALAKAPIDHMC(AnimatorOverrideController OJKJFJCGJPP) { }

	// RVA: 0x5D4DE68 Offset: 0x5D4DE68 VA: 0x5D4DE68
	public void .ctor() { }

	// RVA: 0x5D4E004 Offset: 0x5D4E004 VA: 0x5D4E004
	private static void .cctor() { }

	// RVA: 0x5D4E544 Offset: 0x5D4E544 VA: 0x5D4E544
	public float <>iFixBaseProxy_GetRealSpeed() { }

	// RVA: 0x5D4E54C Offset: 0x5D4E54C VA: 0x5D4E54C
	public void <>iFixBaseProxy_OnHandleAnimationFinished(AnimationID P0) { }

	// RVA: 0x5D4E558 Offset: 0x5D4E558 VA: 0x5D4E558
	public uint <>iFixBaseProxy_GetMaxLayerUsed() { }

	// RVA: 0x5D4E560 Offset: 0x5D4E560 VA: 0x5D4E560
	public void <>iFixBaseProxy_BeforeTransitionToDefaultStateAfterFinish() { }

	// RVA: 0x5D4E568 Offset: 0x5D4E568 VA: 0x5D4E568
	public void <>iFixBaseProxy_OnTransitionToDefaultState(int P0, bool P1, bool P2) { }

	// RVA: 0x5D4E570 Offset: 0x5D4E570 VA: 0x5D4E570
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x5D4E578 Offset: 0x5D4E578 VA: 0x5D4E578
	public void <>iFixBaseProxy_EnableAnimator(bool P0) { }

	// RVA: 0x5D4E580 Offset: 0x5D4E580 VA: 0x5D4E580
	public void <>iFixBaseProxy_OnAnimControllerSwitched() { }

	// RVA: 0x5D4E588 Offset: 0x5D4E588 VA: 0x5D4E588
	public AnimationRuntimeHandle <>iFixBaseProxy_PlayAnim(AnimationID P0, bool P1, float P2, bool P3, bool P4) { }

	// RVA: 0x5D4E594 Offset: 0x5D4E594 VA: 0x5D4E594
	public void <>iFixBaseProxy_SwitchAnimController(AnimatorOverrideController P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum KBJCBCJNNAP // TypeDefIndex: 34126
{

	// Fields
	public int value__; // 0x0
	public const NewPlayerAnimationSystemComponent.KBJCBCJNNAP AnimIndex3 = 0;
	public const NewPlayerAnimationSystemComponent.KBJCBCJNNAP AnimIndex1 = 1;
	public const NewPlayerAnimationSystemComponent.KBJCBCJNNAP AnimIndex2 = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PGEMOGJIDIB // TypeDefIndex: 34127
{

	// Fields
	public int value__; // 0x0
	public const NewPlayerAnimationSystemComponent.PGEMOGJIDIB Default = 0;
	public const NewPlayerAnimationSystemComponent.PGEMOGJIDIB CustomAnim = 1;
	public const NewPlayerAnimationSystemComponent.PGEMOGJIDIB ActionCollection = 2;
	public const NewPlayerAnimationSystemComponent.PGEMOGJIDIB AboveActionCollection = 3;
	public const NewPlayerAnimationSystemComponent.PGEMOGJIDIB UGC = 4;
	public const NewPlayerAnimationSystemComponent.PGEMOGJIDIB Count = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PFEDJNANJHA // TypeDefIndex: 34128
{

	// Fields
	public int ELFMGPOHOFI; // 0x10
	public int GPNBPDDBPFE; // 0x14
	public AnimationClip[] LNKEMHBOKIF; // 0x18

	// Methods

	// RVA: 0x5D5B15C Offset: 0x5D5B15C VA: 0x5D5B15C
	public void .ctor() { }
}
