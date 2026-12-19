// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class AvatarManager : MonoBehaviour // TypeDefIndex: 34178
{

	// Fields
	public SharedColorTable SkinColor; // 0x20
	private OverlayColorData IBAFFLPMJKA; // 0x28
	private OverlayColorData EEOHEHJNAMN; // 0x30
	public bool NeedRebindOnCharacterUpdate; // 0x38
	public const uint ISVISIBLE_PLAYER = 1;
	public const uint ISVISIBLE_WEAPON = 2;
	public const uint ISVISIBLE_CLOTHEFFECT = 4;
	public const uint ISVISIBLE_EMOTE_SHOW_MASK = 8;
	public const uint ISVISIBLE_ENEMY_HINT = 16;
	public const uint ISVISIBLE_HIDE_RESIDENTEFFECT = 32;
	public const uint ISVISIBLE_ADDITIVE_EFFECT = 64;
	public const uint ISVISIBLE_WEAPON_DURING_SKILL_ANIM = 128;
	public const uint ISVISIBLE_CLOTHEFFECT_DURING_SKILL = 256;
	public const int AuroraBoy3PRenderQ = 2501;
	public const int StealthRenderQ = 3000;
	public const int EclipseTransformSpecialOffset = 510;
	public const uint AvatarID_Eva = 101000001;
	public const uint AvatarID_Adam = 102000004;
	public bool IsChangedToDefaultModel; // 0x39
	public bool IsEquippedParachuteBag; // 0x3A
	public static int LOCAL_PLAYER_TEXTURE_SCALE; // 0x0
	private static bool BGAGNONDAAA; // 0x4
	private static int CNFGLGGBHEP; // 0x8
	private static int BMBEDPOOGKD; // 0xC
	private int NPFLIOHNAIH; // 0x3C
	private static List<string> JBOCGPHECFC; // 0x10
	private static Dictionary<string, Player.ADMNGLOGIDL> KMCAJJMJFHA; // 0x18
	private ulong GDJHJHNKDDH; // 0x40
	private LazyDictionary<uint, List<int>> APOKJOILDJN; // 0x48
	private bool MIOAJKMJPMB; // 0x50
	public AvatarManager.BGHFOPOKCNE OnCustomUMAUpdated; // 0x58
	private bool CNDGDDPKKIN; // 0x60
	private List<int> GCBHAEMPKMF; // 0x68
	private int AMGJJKDMKLF; // 0x70
	private LazyDictionary<int, bool> JEAJKLLCINO; // 0x78
	private UIModelTailor IIOLGMOEKMF; // 0x80
	private LazyDictionary<int, List<ParticleSystem>> LGEJDEBEANA; // 0x88
	private LazyDictionary<uint, AvatarManager.AKNAGLNDJCI> DBGNINMFONA; // 0x90
	private LazyDictionary<uint, bool> GFCIHDMAJFE; // 0x98
	private LazyDictionary<uint, bool> PNFMEFPNDPO; // 0xA0
	private LazyDictionary<uint, IngameAvatarClothEffectComponent.ClothEffectObject> EBHBKCABBHA; // 0xA8
	private LazyDictionary<int, AvatarManager.KFMCAPGCPDB> PBMLNLFNPKC; // 0xB0
	public bool IsRecycled; // 0xB8
	public AvatarManager.GPLKFKCPKLO m_PAvatarData; // 0xC0
	private const string JDLFONIEJNB = "Chest";
	private const string CAKGEIPGELK = "Vest";
	private const string LFGPODALGKK = "Hair";
	private const string CFNPPNKNNBC = "Helmet";
	private const string PCMDGCDCHDO = "Legs";
	private const string CEOMDOKONBJ = "Feet";
	private const string CPHOACKOPNN = "Face";
	private const string EJDIGKNHMEG = "HeadAdditive";
	private static readonly Dictionary<int, string> DJOGJBAEMDC; // 0x20
	private ITransformNode BFHNLJIKPMB; // 0xC8
	private ITransformNode FHIIIODPBND; // 0xD0
	private ITransformNode MPEIEIOBDOF; // 0xD8
	private ITransformNode PDHHKACHJDH; // 0xE0
	private GameObject MLHFFGMBHOJ; // 0xE8
	private ITransformNode EELBOGJOMME; // 0xF0
	private GameObject FBDCAKNGOAC; // 0xF8
	private ParticleSystem[] LKEKPDOCBEE; // 0x100
	private GameObject DCEIPGAJIJB; // 0x108
	private GameObject MOKCNNJJBKF; // 0x110
	private GameObject PLCJNAPPLJB; // 0x118
	private static readonly Vector3 DEHADMNONHP; // 0x28
	private static readonly Vector3 OBBENHIILLJ; // 0x34
	private static readonly Vector3 PDMCKIKDFIO; // 0x40
	private Dictionary<int, AvatarManager.LCJMGBOPKKO> HLFICJKMACF; // 0x120
	private Dictionary<uint, AvatarManager.LCJMGBOPKKO> IFNFEPLPHCJ; // 0x128
	private LazyDictionary<uint, GameObject> AMFJDMAHGCC; // 0x130
	internal IUmaAvatar HCKAJAKHCNJ; // 0x138
	public IngameAvatarClothEffectComponent m_ClothEffectComponent; // 0x140
	public IngameAvatarMaterialAnimComponent m_MaterialAnimComponent; // 0x148
	public IngameAvatarWeaponEffectComponent m_WeaponEffectComponent; // 0x150
	private GameObject FBNCLJHGCGL; // 0x158
	private AvatarManager.PrefabBackPackCtrl CNOBMHIOOFE; // 0x160
	private int HCNNAHHPDLJ; // 0x168
	private int EFFNEPGBLLG; // 0x16C
	private int DJFFDBKMLMC; // 0x170
	private int JKKBNKPPJKN; // 0x174
	private int NOFCDAPNJHA; // 0x178
	private int BHNHCGDEALN; // 0x17C
	private int HGJBBGADIAA; // 0x180
	private int NKKLKGJPIDO; // 0x184
	private readonly Dictionary<string, uint> MMPBMBJLJOJ; // 0x188
	private readonly Dictionary<string, HashSet<string>> LKBCPDLAODA; // 0x190
	public AvatarSuitData m_AvatarSuit; // 0x198
	private ResourceID EBEAGKFDNEL; // 0x1A0
	[CompilerGenerated]
	private bool <ILKMBJKFLGN>k__BackingField; // 0x1A4
	public bool init; // 0x1A5
	[CompilerGenerated]
	private Player <DMCOGDPBBEB>k__BackingField; // 0x1A8
	private EntityVisualEffectManager OJALKDKIIOI; // 0x1B0
	private VisualEffectLoadMethod BFBFICBOCNK; // 0x1B8
	[CompilerGenerated]
	private EPPlayerInfo <NCFLJFMNAFK>k__BackingField; // 0x1C0
	private bool HJBPCMGNLBC; // 0x1C8
	private bool OMCCBFEIDIG; // 0x1C9
	private string DBOOHCHICGJ; // 0x1D0
	private uint KEBOJJAGOAF; // 0x1D8
	private bool KKGCFAHAFMG; // 0x1DC
	private bool BGGAHDBBPNF; // 0x1DD
	private uint LOBIIMKNBAF; // 0x1E0
	private bool DMAHKDPOMFI; // 0x1E4
	private UMAContextSimple AIBOBKHBOKH; // 0x1E8
	private float GCMDNJFMDJO; // 0x1F0
	private bool ABJIMGPMOAC; // 0x1F4
	private bool NKGLJMGAAEE; // 0x1F5
	private bool HPBJBAHLIPD; // 0x1F6
	private bool KELODMCKGCM; // 0x1F7
	private bool NLKJNPCODBB; // 0x1F8
	public bool SkipBuildForSyncPropertyIfNotVisible; // 0x1F9
	private bool GJFINBIFBAB; // 0x1FA
	private static ResourceID[] IPECEIKAFOO; // 0x50
	private bool DLBPBJNMKEO; // 0x1FB
	private uint ELOPKEFKNAN; // 0x1FC
	private uint BMBKPCELLPB; // 0x200
	private bool OKICNPNOAGO; // 0x204
	private bool OMNBGLOIBKM; // 0x205
	private bool MGMHCJKHIJK; // 0x206
	private int EJJCBKKGDPF; // 0x208
	public Dictionary<uint, RenderTexture> JerseyNumberTextureDic; // 0x210
	public int JerseyNumber; // 0x218
	public string Nickname; // 0x220
	public uint LastCustomClothSlot; // 0x228
	private List<uint> NKHHJIPPALJ; // 0x230
	private bool LLDFJGCIOLO; // 0x238
	private bool DLIHGMGLFIA; // 0x239
	private Dictionary<string, int> HNIHFMKDODN; // 0x240
	private uint ILPEOOMAGDD; // 0x248
	private uint MIDBEBOAEPP; // 0x24C
	private uint OMGAAHPLCGD; // 0x250
	private uint OBLLLKIFACA; // 0x254
	private bool HKHINIMBDAG; // 0x258
	public UMAData.EffectType m_NoUmaEffectType; // 0x25C
	private bool FLNPEGBNIOG; // 0x260
	private List<EventClothEffectsData> JEBLAAEAPEL; // 0x268
	private List<EventClothEffectsData> DPLHPAHBHJA; // 0x270
	private List<string> NACGHPJIBKL; // 0x278
	private List<int> PKBNNAHBIPF; // 0x280
	private bool DCEGLNDCPKO; // 0x288
	private ulong DIBCFENMJDJ; // 0x290
	private const int GOPHEFDCCEJ = 100;
	public const int GameModeEffectIndex1 = 101;
	public const int KnockDownShowOnTargetEffectIndex = 102;
	private const int JNHGGHJGEHK = 2;
	private uint CHPILEGIKFD; // 0x298
	private uint CNDJBFDGHFI; // 0x29C
	private EpicClothesTextData MOGICFCFOPI; // 0x2A0
	private ResourceID PHINDJFNGGE; // 0x2A8
	private GameObject LHJAJCAHAML; // 0x2B0
	private bool HJLNGOPHMOL; // 0x2B8
	private bool BDFBFDLJIIG; // 0x2B9
	private ResourceID DKLNJAEAFFG; // 0x2BC

	// Properties
	public static int NBCENIDJFOB { get; }
	public static int COBECFADGJK { get; }
	private int LGKODLJLKOK { get; }
	public ulong JPHHCGLNHLP { get; }
	private UIModelTailor NAPPKCOBMLP { get; }
	public GameObject MOBJOJBEJNM { get; }
	public bool IJHFOGIBJHH { get; set; }
	public Player LIOJDNLFLBN { get; set; }
	public EPPlayerInfo HMHDOGOHBCL { get; set; }
	private bool CONCIEBBDDG { get; }
	public bool JOIKGNKNHCD { get; }
	public uint KCGLNBEJMIN { get; }
	public UMAData.EffectType EPAFLCAHJMH { get; }

	// Methods

	// RVA: 0x5D79EF0 Offset: 0x5D79EF0 VA: 0x5D79EF0
	public static int get_AuroraBoy1PRenderQ() { }

	// RVA: 0x5D79F9C Offset: 0x5D79F9C VA: 0x5D79F9C
	public static int get_TRANSPARENT_RENDERQUEUE() { }

	// RVA: 0x5D7A048 Offset: 0x5D7A048 VA: 0x5D7A048
	private int EJPJACGDEGC() { }

	// RVA: 0x5D7A0E8 Offset: 0x5D7A0E8 VA: 0x5D7A0E8
	public ulong get_EffectTriggerClientValue() { }

	// RVA: 0x5D7A148 Offset: 0x5D7A148 VA: 0x5D7A148
	private UIModelTailor DAAEFINBBAO() { }

	// RVA: 0x5D7A214 Offset: 0x5D7A214 VA: 0x5D7A214
	public void EnterEffectTriggerClientInNeed() { }

	// RVA: 0x5D7A8A4 Offset: 0x5D7A8A4 VA: 0x5D7A8A4
	public void OnMapEnemyEffectStart() { }

	// RVA: 0x5D7AD5C Offset: 0x5D7AD5C VA: 0x5D7AD5C
	public void Recycle() { }

	// RVA: 0x5D7C01C Offset: 0x5D7C01C VA: 0x5D7C01C
	public void OnReUse() { }

	[IDTag(1)]
	// RVA: 0x5D7CB50 Offset: 0x5D7CB50 VA: 0x5D7CB50
	public void OnMapEnemyEffectStop(StartObserveTargetContext HKMMKMOFEBN) { }

	[IDTag(0)]
	// RVA: 0x5D7CBB8 Offset: 0x5D7CBB8 VA: 0x5D7CBB8
	public void OnMapEnemyEffectStop() { }

	[IDTag(1)]
	// RVA: 0x5D7D14C Offset: 0x5D7D14C VA: 0x5D7D14C
	public void OnEffectTriggerClientValueChanged(int JFBEAJHPKHO, bool PAMAAPDIMJP) { }

	[IDTag(0)]
	// RVA: 0x5D7A520 Offset: 0x5D7A520 VA: 0x5D7A520
	public void OnEffectTriggerClientValueChanged(object[] MKMFPEHLKJD) { }

	// RVA: 0x5D7F8A4 Offset: 0x5D7F8A4 VA: 0x5D7F8A4
	private void COLEEFJHDNE(uint MGLNGCPFCNP, bool PKDCMPPAHPC) { }

	// RVA: 0x5D7FC18 Offset: 0x5D7FC18 VA: 0x5D7FC18
	public GameObject get_AvatarGO() { }

	[CompilerGenerated]
	// RVA: 0x5D7FC70 Offset: 0x5D7FC70 VA: 0x5D7FC70
	public bool get_DynamicAvatarReady() { }

	[CompilerGenerated]
	// RVA: 0x5D7FC78 Offset: 0x5D7FC78 VA: 0x5D7FC78
	public void set_DynamicAvatarReady(bool JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5D7FC80 Offset: 0x5D7FC80 VA: 0x5D7FC80
	public Player get_OwnerPlayer() { }

	[CompilerGenerated]
	// RVA: 0x5D7FC88 Offset: 0x5D7FC88 VA: 0x5D7FC88
	private void GJHLFEKOFAL(Player JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5D7FC94 Offset: 0x5D7FC94 VA: 0x5D7FC94
	public EPPlayerInfo get_OwnerEPPlayer() { }

	[CompilerGenerated]
	// RVA: 0x5D7FC9C Offset: 0x5D7FC9C VA: 0x5D7FC9C
	private void KFJEBDHFKAG(EPPlayerInfo JMBIHKHIHFF) { }

	// RVA: 0x5D7FCA8 Offset: 0x5D7FCA8 VA: 0x5D7FCA8
	private static ResourceID BFADLBCPFCL(bool PMHGMGMCEKB, bool IPKGGJNOIAC, bool DJNLHLIIDHP) { }

	// RVA: 0x5D7FEE0 Offset: 0x5D7FEE0 VA: 0x5D7FEE0
	public static AvatarManager CreateEpAvatar(bool IPKGGJNOIAC) { }

	// RVA: 0x5D80D00 Offset: 0x5D80D00 VA: 0x5D80D00
	public static uint CreateEpAvatarAsync(bool IPKGGJNOIAC, Action<AvatarManager> OPECBPNMJIE) { }

	// RVA: 0x5D80F1C Offset: 0x5D80F1C VA: 0x5D80F1C
	public static AvatarManager CreateUGCAvatar(bool IPKGGJNOIAC, bool AJCLKMJNBBK) { }

	// RVA: 0x5D82B48 Offset: 0x5D82B48 VA: 0x5D82B48
	public void Init(Player CPPADHGBCEG) { }

	// RVA: 0x5D854D0 Offset: 0x5D854D0 VA: 0x5D854D0
	private bool HGGINLDDPNO() { }

	// RVA: 0x5D85528 Offset: 0x5D85528 VA: 0x5D85528
	public void SetIsWithoutPlayerAvatar() { }

	// RVA: 0x5D81084 Offset: 0x5D81084 VA: 0x5D81084
	public void UGCInitCustom(bool AJCLKMJNBBK = false) { }

	// RVA: 0x5D8558C Offset: 0x5D8558C VA: 0x5D8558C
	public bool InitArtModel(bool MJKMJMFGACG) { }

	// RVA: 0x5D80068 Offset: 0x5D80068 VA: 0x5D80068
	public void InitElitePassPlayer(bool MJKMJMFGACG) { }

	// RVA: 0x5D86298 Offset: 0x5D86298 VA: 0x5D86298
	public void UGCSyncCustomAvatar(uint GMDHNJBLJMA, uint LPIAALMDIJG, uint NADGEAIBBHE) { }

	// RVA: 0x5D86C4C Offset: 0x5D86C4C VA: 0x5D86C4C
	public static ResourceID CalcAnimatorResIDByWeaponInfo(LLKBKJNHFAO.EFGFICOOHDK HGBPHLJENII, int JIIKLBFIMNE, bool AJCLKMJNBBK) { }

	// RVA: 0x5D866C0 Offset: 0x5D866C0 VA: 0x5D866C0
	public void UGCChangeACByWeaponWithoutPlayer(uint LPIAALMDIJG, bool AJCLKMJNBBK) { }

	// RVA: 0x5D87448 Offset: 0x5D87448 VA: 0x5D87448
	private bool PALMINLDFOM(SkinDataManager.SkinType COAEPCNOMMO) { }

	// RVA: 0x5D87538 Offset: 0x5D87538 VA: 0x5D87538
	private bool AFDJENOACFI() { }

	// RVA: 0x5D8760C Offset: 0x5D8760C VA: 0x5D8760C
	private bool NDMOENPDCGC() { }

	// RVA: 0x5D876F4 Offset: 0x5D876F4 VA: 0x5D876F4
	private GameObject NJBALILJNNO(string AJMECPJJKMB) { }

	// RVA: 0x5D87934 Offset: 0x5D87934 VA: 0x5D87934
	private bool JHEGPPACINE() { }

	// RVA: 0x5D87A1C Offset: 0x5D87A1C VA: 0x5D87A1C
	public void UGCEquipBagSkinWithoutPlayer(uint FCAJHACKKFO) { }

	// RVA: 0x5D88B90 Offset: 0x5D88B90 VA: 0x5D88B90
	public void RefreshBackPackSkinForSocialLobby(uint FCAJHACKKFO) { }

	// RVA: 0x5D88CF8 Offset: 0x5D88CF8 VA: 0x5D88CF8
	public void ResetEventClothesEffectsInited() { }

	// RVA: 0x5D88D50 Offset: 0x5D88D50 VA: 0x5D88D50
	public void RefreshClothesForSocialLobby(List<uint> GJNNEEHDDDP, bool CEIMADHCFPC = false, List<AccountCollectionCustomItemInfo> EJKFIDAHCHH, string LIAHEGCOIAD = "") { }

	// RVA: 0x5D8AA68 Offset: 0x5D8AA68 VA: 0x5D8AA68
	public bool UpdateClothesForSocialLobbyLight(List<uint> GJNNEEHDDDP, List<AccountCollectionCustomItemInfo> EJKFIDAHCHH, string LIAHEGCOIAD = "") { }

	// RVA: 0x5D8B634 Offset: 0x5D8B634 VA: 0x5D8B634
	private int GKIEGLBHIJI(List<uint> HILIINJKINN, uint GMDHNJBLJMA) { }

	// RVA: 0x5D8A774 Offset: 0x5D8A774 VA: 0x5D8A774
	private void BODMDFEJNLM() { }

	// RVA: 0x5D8B2C4 Offset: 0x5D8B2C4 VA: 0x5D8B2C4
	private static bool PIAHKJIAEBH(List<uint> PEPEEBKDHDJ, List<uint> JBIJFIGOFMH) { }

	// RVA: 0x5D8B438 Offset: 0x5D8B438 VA: 0x5D8B438
	private static bool LJFGADKAHDG(List<AccountCollectionCustomItemInfo> PEPEEBKDHDJ, List<AccountCollectionCustomItemInfo> JBIJFIGOFMH) { }

	// RVA: 0x5D8C5C8 Offset: 0x5D8C5C8 VA: 0x5D8C5C8
	private bool CBLMGBDHOBH(List<uint> HILIINJKINN, bool LCLHODGFPLJ, bool FPHLOKMAPMA, bool LHFFCNDCKOP, bool NODFMMKCJGA) { }

	// RVA: 0x5D8CD90 Offset: 0x5D8CD90 VA: 0x5D8CD90
	public bool HasReadyJerseyClothForSocialLobby() { }

	// RVA: 0x5D8C8C4 Offset: 0x5D8C8C4 VA: 0x5D8C8C4
	private bool JEMHEMGEIEP(List<uint> HILIINJKINN) { }

	// RVA: 0x5D8CE08 Offset: 0x5D8CE08 VA: 0x5D8CE08
	public void BindBattleBoardPlayerAnimation(AvatarManager.GPLKFKCPKLO IBAANHGFAFH, bool FCOONKDCELC = true) { }

	// RVA: 0x5D8D1F8 Offset: 0x5D8D1F8 VA: 0x5D8D1F8
	public void BindTargetAnimatorController(ResourceID IGPFEBMBPOC, ResourceID KNNHLPEMCGC) { }

	// RVA: 0x5D8D494 Offset: 0x5D8D494 VA: 0x5D8D494
	public void BindEPPlayerAndUpdateAnimation(EPPlayerInfo CPPADHGBCEG, bool GGNKPEGFMFO = true) { }

	// RVA: 0x5D8D528 Offset: 0x5D8D528 VA: 0x5D8D528
	public void BindEPPlayer(EPPlayerInfo CPPADHGBCEG) { }

	[IDTag(0)]
	// RVA: 0x5D8DA7C Offset: 0x5D8DA7C VA: 0x5D8DA7C
	public void UpdateEPPlayerAnimation() { }

	[IDTag(1)]
	// RVA: 0x5D8DCD4 Offset: 0x5D8DCD4 VA: 0x5D8DCD4
	public void UpdateEPPlayerAnimation(ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x5D8DF04 Offset: 0x5D8DF04 VA: 0x5D8DF04
	public void BindArenaNPCPLayer(EPPlayerInfo CPPADHGBCEG, ResourceID PBJMKMPIOJH) { }

	// RVA: 0x5D8DF90 Offset: 0x5D8DF90 VA: 0x5D8DF90
	public void UpdateAreanaNPCPlayerAnimation(ResourceID PBJMKMPIOJH) { }

	// RVA: 0x5D86564 Offset: 0x5D86564 VA: 0x5D86564
	public void ChangeRace(string MBMFJPDJLNK) { }

	// RVA: 0x5D8E1C0 Offset: 0x5D8E1C0 VA: 0x5D8E1C0
	public void SyncGenderFromAvatarId(uint GMDHNJBLJMA) { }

	// RVA: 0x5D8E27C Offset: 0x5D8E27C VA: 0x5D8E27C
	public void ClearPlayerSlots() { }

	// RVA: 0x5D8E3A8 Offset: 0x5D8E3A8 VA: 0x5D8E3A8
	public void ClearSetSlot() { }

	// RVA: 0x5D8E4E0 Offset: 0x5D8E4E0 VA: 0x5D8E4E0
	public void UpdateAvatarForce() { }

	// RVA: 0x5D8E5E0 Offset: 0x5D8E5E0 VA: 0x5D8E5E0
	public void AddUMAFinishUpdateCallBack(UMAData.CharacterUpdatedDelgate PKDILIFGKIM) { }

	// RVA: 0x5D8E834 Offset: 0x5D8E834 VA: 0x5D8E834
	public void RemoveUMAFinishUpdateCallBack(UMAData.CharacterUpdatedDelgate PKDILIFGKIM) { }

	// RVA: 0x5D8EA90 Offset: 0x5D8EA90 VA: 0x5D8EA90
	public void SetLocalPosition(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x5D8EB50 Offset: 0x5D8EB50 VA: 0x5D8EB50
	public void ResetLocalPosition() { }

	// RVA: 0x5D8EC48 Offset: 0x5D8EC48 VA: 0x5D8EC48
	public void SetSwimSurfDeadPostion() { }

	// RVA: 0x5D8EE58 Offset: 0x5D8EE58 VA: 0x5D8EE58
	public Vector3 GetLocalPosition() { }

	// RVA: 0x5D8EEC4 Offset: 0x5D8EEC4 VA: 0x5D8EEC4
	public void SetAnimator(Animator MDDDEDIPOHL, bool FDAFDDJMDLN, bool LCLOAMFBAGM) { }

	// RVA: 0x5D8F0EC Offset: 0x5D8F0EC VA: 0x5D8F0EC
	public void SetForceAnimatorAlwaysAnimate(bool IAMENMONCDO) { }

	// RVA: 0x5D8F2E4 Offset: 0x5D8F2E4 VA: 0x5D8F2E4
	public bool get_IsUMADataDirty() { }

	// RVA: 0x5D84D40 Offset: 0x5D84D40 VA: 0x5D84D40
	private bool CPEHKOAFGNK() { }

	// RVA: 0x5D8F40C Offset: 0x5D8F40C VA: 0x5D8F40C
	private bool KLBLJCMACGH() { }

	// RVA: 0x5D8F4C0 Offset: 0x5D8F4C0 VA: 0x5D8F4C0
	private bool EFJLAFEGAJF() { }

	// RVA: 0x5D84C84 Offset: 0x5D84C84 VA: 0x5D84C84
	public bool IsFemale() { }

	// RVA: 0x5D898E4 Offset: 0x5D898E4 VA: 0x5D898E4
	private void JBPDJPJFEOJ(bool JALMPKEEIIK = false) { }

	// RVA: 0x5D8F7E0 Offset: 0x5D8F7E0 VA: 0x5D8F7E0
	private void JPEGIGOAJHM(uint NHOOAEDOIGD, ref bool BDGMKMFIJDE, ref bool IFLLPCMKGGO, ref bool EKHLJLCEAGA, ref bool EIBLEDGLMOD, ref bool ABOOPDDMJAO, ref bool CNHLNADDIKN, ref bool GOOCADBGAIL) { }

	// RVA: 0x5D8F960 Offset: 0x5D8F960 VA: 0x5D8F960
	private void KFBNFOPILBG(bool BDGMKMFIJDE, bool IFLLPCMKGGO, bool EKHLJLCEAGA, bool EIBLEDGLMOD, bool ABOOPDDMJAO, bool CNHLNADDIKN, bool GOOCADBGAIL) { }

	// RVA: 0x5D8FDC0 Offset: 0x5D8FDC0 VA: 0x5D8FDC0
	public void UGCHideClothesEffect(bool IIDKNFIAJJC) { }

	// RVA: 0x5D902DC Offset: 0x5D902DC VA: 0x5D902DC
	public void SetSkillClothesEffectVisible(bool PKDCMPPAHPC) { }

	// RVA: 0x5D90220 Offset: 0x5D90220 VA: 0x5D90220
	private void BNFHHJBGKMB() { }

	// RVA: 0x5D9075C Offset: 0x5D9075C VA: 0x5D9075C
	private void OBGFONHFAHM(Dictionary<int, IngameAvatarClothEffectComponent.ClothEffectObject> DPOFPCPIHHM, bool OONIELCFHEK) { }

	// RVA: 0x5D903D4 Offset: 0x5D903D4 VA: 0x5D903D4
	private bool IAFLEECBCJD() { }

	// RVA: 0x5D9057C Offset: 0x5D9057C VA: 0x5D9057C
	private void CNJDIJNEKHA() { }

	[IDTag(1)]
	// RVA: 0x5D90CA8 Offset: 0x5D90CA8 VA: 0x5D90CA8
	private void KEFLKLHJBJF() { }

	[IDTag(0)]
	// RVA: 0x5D90D64 Offset: 0x5D90D64 VA: 0x5D90D64
	private void KEFLKLHJBJF(List<uint> HILIINJKINN) { }

	[IDTag(1)]
	// RVA: 0x5D921CC Offset: 0x5D921CC VA: 0x5D921CC
	private void EEJOINGAPOI(AvatarWardrobeData BHALEMFNGJN) { }

	// RVA: 0x5D9261C Offset: 0x5D9261C VA: 0x5D9261C
	private ResourceID NPNPMJAPONH(ClothesTriggerData EMIJACLFJPM, bool AJCLKMJNBBK) { }

	// RVA: 0x5D913D0 Offset: 0x5D913D0 VA: 0x5D913D0
	private void OKGNJNOICHC(uint GMDHNJBLJMA, uint LMFLNOJOFND, AvatarWardrobeData PGADJEHIEPP, bool AJCLKMJNBBK, bool PCKCAIIEPNC, bool FDAFDDJMDLN) { }

	// RVA: 0x5D93188 Offset: 0x5D93188 VA: 0x5D93188
	private void BLNNFKHIHJI(UIModelAvatarBase.EWardrobeType NFGODEOKJDM, uint CHKNJEHEIIM, int HPNDPNOFMPL = 0) { }

	[IDTag(0)]
	// RVA: 0x5D919E8 Offset: 0x5D919E8 VA: 0x5D919E8
	private void EEJOINGAPOI(List<uint> HILIINJKINN) { }

	// RVA: 0x5D9366C Offset: 0x5D9366C VA: 0x5D9366C
	private void DLKCMEOFBDL(ResourceID NDDOBFBIJAP, UIModelAvatarBase.EWardrobeType NFGODEOKJDM, bool FFLLNNHNFIF = false, bool KHGKHKDJEBF = false) { }

	// RVA: 0x5D929DC Offset: 0x5D929DC VA: 0x5D929DC
	private void IBLIDMHIFFN(ResourceID NDDOBFBIJAP, UIModelAvatarBase.EWardrobeType NFGODEOKJDM, bool KHGKHKDJEBF = false, uint[] IGMNGPCFLAG, bool MNHDKONMJAJ = false) { }

	// RVA: 0x5D92CC0 Offset: 0x5D92CC0 VA: 0x5D92CC0
	private void PJOCDGPPNEL(ResourceID NDDOBFBIJAP, UIModelAvatarBase.EWardrobeType NFGODEOKJDM, bool FFLLNNHNFIF = false, bool KHGKHKDJEBF = false, uint[] IGMNGPCFLAG, bool EPDKHPKGCLM = false, bool NKMCOGMMBMC = false, bool GKODOHAAOMN = false) { }

	// RVA: 0x5D937D8 Offset: 0x5D937D8 VA: 0x5D937D8
	protected Transform AMMCNKPGMHB(UIModelAvatarBase.EWardrobeType ANIDDEOGOIJ) { }

	// RVA: 0x5D8986C Offset: 0x5D8986C VA: 0x5D8986C
	private void MJDIOHECHCC() { }

	// RVA: 0x5D93888 Offset: 0x5D93888 VA: 0x5D93888
	public void InitSingleGameAvatarData() { }

	// RVA: 0x5D93F78 Offset: 0x5D93F78 VA: 0x5D93F78
	public void SyncAvatarProperties(AvatarManager.GPLKFKCPKLO BJLEBIHMEJD, bool FGODNMGHLAO = true, bool DFOKGCIMEHA = false) { }

	// RVA: 0x5D8A884 Offset: 0x5D8A884 VA: 0x5D8A884
	private void DKDGKCKPJGA() { }

	// RVA: 0x5D94F4C Offset: 0x5D94F4C VA: 0x5D94F4C
	public string GetNickname() { }

	// RVA: 0x5D7BBEC Offset: 0x5D7BBEC VA: 0x5D7BBEC
	public void ClearSlotsTextures() { }

	// RVA: 0x5D954AC Offset: 0x5D954AC VA: 0x5D954AC
	public void RefreshJerseyNumber() { }

	// RVA: 0x5D95A00 Offset: 0x5D95A00 VA: 0x5D95A00
	private void GLADDALOHCG() { }

	// RVA: 0x5D9646C Offset: 0x5D9646C VA: 0x5D9646C
	private int NHEAFOKEFDM(uint LMFLNOJOFND) { }

	// RVA: 0x5D95F50 Offset: 0x5D95F50 VA: 0x5D95F50
	public void RefreshJerseyNumberInternal(int BOPKFKILOEL, uint LMFLNOJOFND) { }

	// RVA: 0x5D9657C Offset: 0x5D9657C VA: 0x5D9657C
	private void KFBNGKOFDNH(bool PLLMKIJCFHB, RenderTexture MNNHKBNCMPC, uint BMAAIPMCDNF, string AJMECPJJKMB, int BOPKFKILOEL, uint LMFLNOJOFND) { }

	// RVA: 0x5D95054 Offset: 0x5D95054 VA: 0x5D95054
	public void SetJerseyNumberTexture(RenderTexture MNNHKBNCMPC, uint BMAAIPMCDNF, bool OIDKPBCOMKI = true, uint LMFLNOJOFND = 0) { }

	// RVA: 0x5D9692C Offset: 0x5D9692C VA: 0x5D9692C
	public bool CanSimple3P() { }

	// RVA: 0x5D9468C Offset: 0x5D9468C VA: 0x5D9468C
	public bool IsSimple3PModel(bool DPJDDIGIKHD = false) { }

	// RVA: 0x5D96B58 Offset: 0x5D96B58 VA: 0x5D96B58
	public bool IsSimple3PAttachment() { }

	// RVA: 0x5D96C68 Offset: 0x5D96C68 VA: 0x5D96C68
	public static bool SkipAllVestSlotAttachment() { }

	// RVA: 0x5D947A8 Offset: 0x5D947A8 VA: 0x5D947A8
	public void ChangeAvatarIdToDefault() { }

	// RVA: 0x5D96D14 Offset: 0x5D96D14 VA: 0x5D96D14
	public void TryEnableSharedUMA() { }

	// RVA: 0x5D974D0 Offset: 0x5D974D0 VA: 0x5D974D0
	public void DisableSharedUMA() { }

	// RVA: 0x5D97850 Offset: 0x5D97850 VA: 0x5D97850
	public void EndCabinWaitingPhase(bool FGODNMGHLAO, bool MFMACNNHLIE) { }

	// RVA: 0x5D985F4 Offset: 0x5D985F4 VA: 0x5D985F4
	private bool KHLOIEPDKOP() { }

	// RVA: 0x5D98694 Offset: 0x5D98694 VA: 0x5D98694
	public bool HasCloth(uint OJBNDGLLIHP) { }

	// RVA: 0x5D98254 Offset: 0x5D98254 VA: 0x5D98254
	private void KFPFFJKLJOD() { }

	// RVA: 0x5D987C0 Offset: 0x5D987C0 VA: 0x5D987C0
	private bool HEOLDKFJIDC() { }

	// RVA: 0x5D94894 Offset: 0x5D94894 VA: 0x5D94894
	private bool CJEMMEFJBMK() { }

	// RVA: 0x5D84E38 Offset: 0x5D84E38 VA: 0x5D84E38
	private void BBDGGAAIPGE(bool MJMJABNFJAA) { }

	// RVA: 0x5D988CC Offset: 0x5D988CC VA: 0x5D988CC
	public void UGCChangeAvatarCloth(List<uint> GJNNEEHDDDP, bool CEIMADHCFPC = false, List<AccountCollectionCustomItemInfo> EJKFIDAHCHH, string LIAHEGCOIAD = "") { }

	// RVA: 0x5D8FE5C Offset: 0x5D8FE5C VA: 0x5D8FE5C
	public void ClearAllClothes(bool DEOBCJKOEFF = true, bool MMGNONJLIEJ = false) { }

	// RVA: 0x5D99110 Offset: 0x5D99110 VA: 0x5D99110
	public void MetropolisChangeAvatarCloth(List<uint> GJNNEEHDDDP, bool CEIMADHCFPC = false, List<AccountCollectionCustomItemInfo> EJKFIDAHCHH, string LIAHEGCOIAD = "") { }

	// RVA: 0x5D998C8 Offset: 0x5D998C8 VA: 0x5D998C8
	public void ChangeAvatarCloth(List<uint> GJNNEEHDDDP, bool OCIGCCHLMHB) { }

	// RVA: 0x5D98FF4 Offset: 0x5D98FF4 VA: 0x5D98FF4
	public void ClearAllSlots(bool MMGNONJLIEJ = false) { }

	// RVA: 0x5D99D48 Offset: 0x5D99D48 VA: 0x5D99D48
	public void OnDebugTestRecipe(int DDJKLCNCHPL, List<uint> GFFOHDKHMNC) { }

	// RVA: 0x5D99DC0 Offset: 0x5D99DC0 VA: 0x5D99DC0
	public void T_SyncAvatarProperties(List<uint> PMHLLOELKBH, bool JFCDOODNGII = false) { }

	// RVA: 0x5D99E38 Offset: 0x5D99E38 VA: 0x5D99E38
	public void autotestUMA(List<uint> PMHLLOELKBH, uint MGLNGCPFCNP = 102000004, bool JFCDOODNGII = false) { }

	// RVA: 0x5D9A0F4 Offset: 0x5D9A0F4 VA: 0x5D9A0F4
	public void T_UpdateAvatar(List<uint> PMHLLOELKBH, bool JFCDOODNGII = false) { }

	// RVA: 0x5D9A16C Offset: 0x5D9A16C VA: 0x5D9A16C
	private void JCDAAAEFFPO(UMAData BHALEMFNGJN) { }

	// RVA: 0x5D9A7D8 Offset: 0x5D9A7D8 VA: 0x5D9A7D8
	public void SetClothEffectEmoteShowMaskVisibility(UIModelAvatarBase.EWardrobeType EACFEAGDCJF, bool BDENJIHNKBK) { }

	// RVA: 0x5D9A860 Offset: 0x5D9A860 VA: 0x5D9A860
	public void ResetClothEffectEmoteShowMaskVisibility() { }

	// RVA: 0x5D9A938 Offset: 0x5D9A938 VA: 0x5D9A938
	public Vector3 GetAvatarScale() { }

	// RVA: 0x5D9AA08 Offset: 0x5D9AA08 VA: 0x5D9AA08
	public uint get_AvatarID() { }

	// RVA: 0x5D8C694 Offset: 0x5D8C694 VA: 0x5D8C694
	private bool PLBPCAMNFHF() { }

	// RVA: 0x5D9AA78 Offset: 0x5D9AA78 VA: 0x5D9AA78
	public void LocalPlayerCastShadow(bool BGEEPOHPCMF) { }

	// RVA: 0x5D9B4B4 Offset: 0x5D9B4B4 VA: 0x5D9B4B4
	public void DebugUpdateCloth(uint LMFLNOJOFND, bool PMHGMGMCEKB) { }

	// RVA: 0x5D8F52C Offset: 0x5D8F52C VA: 0x5D8F52C
	public bool UpdateCloth(uint LMFLNOJOFND, bool AJCLKMJNBBK = false, bool MMGNONJLIEJ = false) { }

	// RVA: 0x5D8B96C Offset: 0x5D8B96C VA: 0x5D8B96C
	public void UpdateFace(uint GMDHNJBLJMA, bool JALMPKEEIIK = false) { }

	// RVA: 0x5D9B834 Offset: 0x5D9B834 VA: 0x5D9B834
	public void SetObservered(bool HDBLBGOENAL, bool BHHFBGKJEMJ) { }

	// RVA: 0x5D94A08 Offset: 0x5D94A08 VA: 0x5D94A08
	private void GHJAGAGEJJK(bool JALMPKEEIIK = false) { }

	// RVA: 0x5D9BE7C Offset: 0x5D9BE7C VA: 0x5D9BE7C
	public void LoadDefaultAvatar() { }

	// RVA: 0x5D9BED8 Offset: 0x5D9BED8 VA: 0x5D9BED8
	private void OnDestroy() { }

	// RVA: 0x5D9C3D0 Offset: 0x5D9C3D0 VA: 0x5D9C3D0
	public void CharacterCreatedCB(UMAData HGLPPKPNGMN) { }

	// RVA: 0x5D9C434 Offset: 0x5D9C434 VA: 0x5D9C434
	public void UpdateOffset(bool GEIGNABKKKO, bool HJBFKDAEBJE) { }

	// RVA: 0x5D852EC Offset: 0x5D852EC VA: 0x5D852EC
	public void SetLayerRecursively(GameObject APLOHOJKLAG, int GMNFOKAPAHO) { }

	// RVA: 0x5D7C088 Offset: 0x5D7C088 VA: 0x5D7C088
	public void SetVisible(bool LMMICKKKMFH, bool CDPBDIMMBCA = false) { }

	// RVA: 0x5D9C824 Offset: 0x5D9C824 VA: 0x5D9C824
	private void AIMEPPBAOBB(bool EKCDILONHJC) { }

	[IteratorStateMachine]
	// RVA: 0x5D9C778 Offset: 0x5D9C778 VA: 0x5D9C778
	private IEnumerator DHNMGKFGILJ() { }

	// RVA: 0x5D9CD30 Offset: 0x5D9CD30 VA: 0x5D9CD30
	public void SetUMARendererActive(bool LECGLOKJGPI) { }

	// RVA: 0x5D9CF28 Offset: 0x5D9CF28 VA: 0x5D9CF28
	public void SetUMARendererMaterial(Material HCANDMDHCNC) { }

	// RVA: 0x5D9D128 Offset: 0x5D9D128 VA: 0x5D9D128
	public void UpdateBigHeadAvatar(uint CFNCBGFAIIA, ResourceID LCMHOLHJMDH) { }

	[IDTag(1)]
	// RVA: 0x5D9D7C0 Offset: 0x5D9D7C0 VA: 0x5D9D7C0
	public void UpdateAvatarSlot(AvatarManager.BPNKGHIHOFH GCMNMMKEGMN, int FBEEFLAIJBH, bool MMGNONJLIEJ = false) { }

	[IDTag(0)]
	// RVA: 0x5D89570 Offset: 0x5D89570 VA: 0x5D89570
	public void UpdateAvatarSlot(string HCLJGGKFGCO, int FBEEFLAIJBH, bool MMGNONJLIEJ = false) { }

	// RVA: 0x5D97E44 Offset: 0x5D97E44 VA: 0x5D97E44
	public bool UpdateAvatarSlotGeneral(string HCLJGGKFGCO, int FBEEFLAIJBH) { }

	// RVA: 0x5D9DAB8 Offset: 0x5D9DAB8 VA: 0x5D9DAB8
	private bool MCCLINEBLPG(string HFFAGFGDMKC) { }

	// RVA: 0x5D9DEEC Offset: 0x5D9DEEC VA: 0x5D9DEEC
	private int OJIJEKHFGFH(string HCLJGGKFGCO, int FBEEFLAIJBH) { }

	// RVA: 0x5D9E4D8 Offset: 0x5D9E4D8 VA: 0x5D9E4D8
	private int AIJDBIEMIHG(string CPLGCHMIBEL) { }

	// RVA: 0x5D9D8E0 Offset: 0x5D9D8E0 VA: 0x5D9D8E0
	private int KLFIFOMDPAD(string CPLGCHMIBEL) { }

	// RVA: 0x5D9E198 Offset: 0x5D9E198 VA: 0x5D9E198
	private bool JBFEDGFCOGM(string HCLJGGKFGCO, int FBEEFLAIJBH) { }

	// RVA: 0x5D9E6AC Offset: 0x5D9E6AC VA: 0x5D9E6AC
	public void OnSyncAvatarEquip(LGDPEFPFOBK CDGBOGOPNGN) { }

	// RVA: 0x5D87C54 Offset: 0x5D87C54 VA: 0x5D87C54
	private void PBBNDDDDJCH(CHJDJHMPOJG NEDGGGCFOPO, PBJFPNMNEIK FEGIIICJPFO, uint GLPAPGFKFAI = 0) { }

	// RVA: 0x5D9EC3C Offset: 0x5D9EC3C VA: 0x5D9EC3C
	private bool IGEPNHGCOHB() { }

	// RVA: 0x5D97158 Offset: 0x5D97158 VA: 0x5D97158
	private void LDEMDNEALNM(CHJDJHMPOJG NEDGGGCFOPO, PBJFPNMNEIK FEGIIICJPFO) { }

	// RVA: 0x5D9ED90 Offset: 0x5D9ED90 VA: 0x5D9ED90
	private void IJMLIDNJPCA() { }

	// RVA: 0x5D9F118 Offset: 0x5D9F118 VA: 0x5D9F118
	private int NNMDLKKMBPH(uint GMDHNJBLJMA, bool IPKGGJNOIAC) { }

	// RVA: 0x5D9EA18 Offset: 0x5D9EA18 VA: 0x5D9EA18
	private void HAAHFMEBIEH(IHHLKFJGEBG IBAANHGFAFH, BackPackData PBGCKHFPNIG, uint PHECIEPAPNJ) { }

	// RVA: 0x5D98118 Offset: 0x5D98118 VA: 0x5D98118
	private void MBHHDPNEAFG() { }

	// RVA: 0x5D87B68 Offset: 0x5D87B68 VA: 0x5D87B68
	public void RemoveClothEffect(UIModelAvatarBase.EWardrobeType EACFEAGDCJF) { }

	// RVA: 0x5D9F2B8 Offset: 0x5D9F2B8 VA: 0x5D9F2B8
	public void OnSyncAvatarUnEquip(LGDPEFPFOBK CDGBOGOPNGN) { }

	// RVA: 0x5D9F324 Offset: 0x5D9F324 VA: 0x5D9F324
	public void OnSyncDropItem(LGDPEFPFOBK CDGBOGOPNGN) { }

	// RVA: 0x5D9F58C Offset: 0x5D9F58C VA: 0x5D9F58C
	public void InitAvatarEquipments(List<LGDPEFPFOBK> NLNGHPGMLDN) { }

	// RVA: 0x5D9F708 Offset: 0x5D9F708 VA: 0x5D9F708
	private bool DMIHNIDIBAP(AACOHFNEAJJ NGCBBIDLMDE, PBJFPNMNEIK BMAAIPMCDNF, bool GDEMAELNPBP, bool JFGAOHMNCPG = false) { }

	// RVA: 0x5D9F9C4 Offset: 0x5D9F9C4 VA: 0x5D9F9C4
	public void RefreshBackMountWeaponForSwimming(bool GDEMAELNPBP, bool JFGAOHMNCPG = false, PBJFPNMNEIK BMAAIPMCDNF = -1) { }

	// RVA: 0x5DA16B4 Offset: 0x5DA16B4 VA: 0x5DA16B4
	public void RefreshBackMountWeaponForBackMounted(bool CHMGECDNEFG, PBJFPNMNEIK BMAAIPMCDNF = -1) { }

	// RVA: 0x5DA173C Offset: 0x5DA173C VA: 0x5DA173C
	public void SetBackMountWeaponVisibility(bool PKDCMPPAHPC) { }

	// RVA: 0x5DA1500 Offset: 0x5DA1500 VA: 0x5DA1500
	public bool ShowSecondaryWeaponModel() { }

	[IDTag(1)]
	// RVA: 0x5DA17F4 Offset: 0x5DA17F4 VA: 0x5DA17F4
	public void RefreshBackMountWeapon() { }

	[IDTag(0)]
	// RVA: 0x5D9E7FC Offset: 0x5D9E7FC VA: 0x5D9E7FC
	public void RefreshBackMountWeapon(PBJFPNMNEIK BMAAIPMCDNF) { }

	// RVA: 0x5DA18D8 Offset: 0x5DA18D8 VA: 0x5DA18D8
	public void RefreshUGCBackMountWeapon(LLKBKJNHFAO GFAPOPBAAMJ, bool ALKDDDONJKM) { }

	// RVA: 0x5DA1D5C Offset: 0x5DA1D5C VA: 0x5DA1D5C
	public void RefreshBackMountWeaponForGettingOffSkateboard() { }

	// RVA: 0x5DA1E48 Offset: 0x5DA1E48 VA: 0x5DA1E48
	public void RefreshPendingBackWeaponSkins() { }

	// RVA: 0x5DA2328 Offset: 0x5DA2328 VA: 0x5DA2328
	private AvatarManager.BPNKGHIHOFH JDKAJGAOEOI(uint EIECGJDANGA) { }

	// RVA: 0x5DA2480 Offset: 0x5DA2480 VA: 0x5DA2480
	private void JENEIPLNKDD(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x5DA2B34 Offset: 0x5DA2B34 VA: 0x5DA2B34
	private void OJDNGFKICFE(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x5DA37E8 Offset: 0x5DA37E8 VA: 0x5DA37E8
	public void RefreshWeaponModel() { }

	// RVA: 0x5DA2698 Offset: 0x5DA2698 VA: 0x5DA2698
	private void LGKNFAPBDBP(uint NJPIEBGLOEF, AvatarManager.BPNKGHIHOFH BMAAIPMCDNF = -1) { }

	// RVA: 0x5DA3070 Offset: 0x5DA3070 VA: 0x5DA3070
	private void KCDPCHNOBLK(uint NJPIEBGLOEF, AvatarManager.BPNKGHIHOFH BMAAIPMCDNF = -1) { }

	// RVA: 0x5DA4238 Offset: 0x5DA4238 VA: 0x5DA4238
	public void DebugRefreshBackWeaponModel() { }

	// RVA: 0x5DA3B94 Offset: 0x5DA3B94 VA: 0x5DA3B94
	public Transform GetBackWeaponAttachPoint(AvatarManager.BPNKGHIHOFH BMAAIPMCDNF) { }

	// RVA: 0x5D9FC40 Offset: 0x5D9FC40 VA: 0x5D9FC40
	private void BGCJJJODCNK(AvatarManager.BPNKGHIHOFH EGONJGHCCLC, LGDPEFPFOBK CDGBOGOPNGN) { }

	// RVA: 0x5DA3DC0 Offset: 0x5DA3DC0 VA: 0x5DA3DC0
	private void FAHIJECKAAF(LGDPEFPFOBK CDGBOGOPNGN, GameObject KPKFFKHMHDB) { }

	// RVA: 0x5DA4294 Offset: 0x5DA4294 VA: 0x5DA4294
	private ResourceID MHPFMNDONHA(LEIDHOPHNBO ACLLDBICBLK, LGDPEFPFOBK CDGBOGOPNGN) { }

	// RVA: 0x5DA43F8 Offset: 0x5DA43F8 VA: 0x5DA43F8
	private ResourceID NGOLGGCBKLF(LEIDHOPHNBO ACLLDBICBLK, LGDPEFPFOBK CDGBOGOPNGN) { }

	[IDTag(1)]
	// RVA: 0x5DA455C Offset: 0x5DA455C VA: 0x5DA455C
	private void BKCDFNJOOFD(LGDPEFPFOBK CDGBOGOPNGN, AvatarManager.LCJMGBOPKKO LDOPJHKGJBC) { }

	[IDTag(0)]
	// RVA: 0x5DA3F88 Offset: 0x5DA3F88 VA: 0x5DA3F88
	private void BKCDFNJOOFD(LGDPEFPFOBK CDGBOGOPNGN, GameObject KLIAHGDKFKH) { }

	// RVA: 0x5DA4748 Offset: 0x5DA4748 VA: 0x5DA4748
	public void OnSyncSwapWeapon(PBJFPNMNEIK HDHNKBABMMH, PBJFPNMNEIK LNIJMFIGKCB) { }

	// RVA: 0x5D977A4 Offset: 0x5D977A4 VA: 0x5D977A4
	public void EquipParachuteBag() { }

	// RVA: 0x5DA47F8 Offset: 0x5DA47F8 VA: 0x5DA47F8
	public void UnequipParachuteBag() { }

	// RVA: 0x5D8C518 Offset: 0x5D8C518 VA: 0x5D8C518
	public void UnequipBagByAvatarUnequip() { }

	// RVA: 0x5D97048 Offset: 0x5D97048 VA: 0x5D97048
	public void UnequipBackpack() { }

	// RVA: 0x5DA4914 Offset: 0x5DA4914 VA: 0x5DA4914
	public void ClearWardrobe4SnowMan() { }

	// RVA: 0x5DA4B70 Offset: 0x5DA4B70 VA: 0x5DA4B70
	public void ResetSnowManAvatar() { }

	// RVA: 0x5DA4F00 Offset: 0x5DA4F00 VA: 0x5DA4F00
	public void InitPartyComboEffet() { }

	// RVA: 0x5DA57E4 Offset: 0x5DA57E4 VA: 0x5DA57E4
	public void SetPartyEffectShow(uint HPNDPNOFMPL = 0) { }

	// RVA: 0x5DA5A90 Offset: 0x5DA5A90 VA: 0x5DA5A90
	public void OnEnterSurf() { }

	// RVA: 0x5DA5FD8 Offset: 0x5DA5FD8 VA: 0x5DA5FD8
	public void OnExitSurf() { }

	// RVA: 0x5DA606C Offset: 0x5DA606C VA: 0x5DA606C
	public void OnEnterWater() { }

	// RVA: 0x5DA5F1C Offset: 0x5DA5F1C VA: 0x5DA5F1C
	public void OnExitWater() { }

	// RVA: 0x5DA6314 Offset: 0x5DA6314 VA: 0x5DA6314
	public void OnSurfMove(bool APNGKOCEPNG) { }

	// RVA: 0x5DA63D4 Offset: 0x5DA63D4 VA: 0x5DA63D4
	public void OnWaterMove(bool APNGKOCEPNG) { }

	// RVA: 0x5DA6AC0 Offset: 0x5DA6AC0 VA: 0x5DA6AC0
	public void OnWaterMoveEffectCallBack(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject APDNDLCPIGF) { }

	// RVA: 0x5DA6F0C Offset: 0x5DA6F0C VA: 0x5DA6F0C
	public void PlayHitProtectionEffect() { }

	// RVA: 0x5D9DD08 Offset: 0x5D9DD08 VA: 0x5D9DD08
	public static int FindReplacedRecipe(int EJKCKAJPOAH, int MEBPDEIGJLB) { }

	// RVA: 0x5D8FB4C Offset: 0x5D8FB4C VA: 0x5D8FB4C
	private bool GIIMBDIACOD() { }

	// RVA: 0x5D8A350 Offset: 0x5D8A350 VA: 0x5D8A350
	private void GEODJKDGGDF() { }

	// RVA: 0x5DA7218 Offset: 0x5DA7218 VA: 0x5DA7218
	private bool IJOHCHMLBNH(IEnumerable<uint> EPHJNFKDJEA, uint MGLNGCPFCNP) { }

	// RVA: 0x5DA75BC Offset: 0x5DA75BC VA: 0x5DA75BC
	public ResourceID GetSuitAnimation() { }

	// RVA: 0x5DA7680 Offset: 0x5DA7680 VA: 0x5DA7680
	public ResourceID GetAvatarSpecialAnimation() { }

	// RVA: 0x5D9E8F8 Offset: 0x5D9E8F8 VA: 0x5D9E8F8
	public byte EnableBackpackLogo(Player EBJFCDMDKEM) { }

	// RVA: 0x5D9E954 Offset: 0x5D9E954 VA: 0x5D9E954
	private ResourceID BKHBOBEMHHI(int HPNDPNOFMPL) { }

	// RVA: 0x5DA76D8 Offset: 0x5DA76D8 VA: 0x5DA76D8
	private void FMAJEPLJCON(GameObject LLCMHLFIMHL, byte BKOMAONGAAD) { }

	// RVA: 0x5D7B258 Offset: 0x5D7B258 VA: 0x5D7B258
	public void SwitchEffect(UMAData.EffectType EPAFLCAHJMH) { }

	// RVA: 0x5DA7950 Offset: 0x5DA7950 VA: 0x5DA7950
	public UMAData.EffectType get_effectType() { }

	// RVA: 0x5DA7748 Offset: 0x5DA7748 VA: 0x5DA7748
	public void SwitchEffectInNoUMAClothCheck(UMAData.EffectType MIGLAKFDFPP) { }

	// RVA: 0x5DA7B30 Offset: 0x5DA7B30 VA: 0x5DA7B30
	private void JNMPPLFCPBG(UMAData.EffectType EPAFLCAHJMH) { }

	// RVA: 0x5DA7DF0 Offset: 0x5DA7DF0 VA: 0x5DA7DF0
	private void MIGFJJJLJKL(Dictionary<int, IngameAvatarClothEffectComponent.ClothEffectObject> DPOFPCPIHHM) { }

	// RVA: 0x5DA8418 Offset: 0x5DA8418 VA: 0x5DA8418
	public void SetAvatarColor(Color JDPIDLHGDGB) { }

	// RVA: 0x5DA865C Offset: 0x5DA865C VA: 0x5DA865C
	public bool GetMeshBounds(ref Bounds HPMGOJHDEFN) { }

	// RVA: 0x5DA8860 Offset: 0x5DA8860 VA: 0x5DA8860
	public void SetShader(string ALCJIEMHAAA, PLHPGKLDALK DKEBKBBOKPJ, Shader EDNBNNDGFOK) { }

	// RVA: 0x5DA8A84 Offset: 0x5DA8A84 VA: 0x5DA8A84
	public void RevertToDefaultShader() { }

	// RVA: 0x5DA8DF4 Offset: 0x5DA8DF4 VA: 0x5DA8DF4
	public void SetRenderQ(int EDENGPACDIB, bool IAMENMONCDO = false, bool PHKJMJNFNKA = false) { }

	// RVA: 0x5DA9014 Offset: 0x5DA9014 VA: 0x5DA9014
	public void RevertToDefaultRenderQ() { }

	// RVA: 0x5DA9200 Offset: 0x5DA9200 VA: 0x5DA9200
	public void SetThermalView(bool NKJBGGDEANL) { }

	// RVA: 0x5DA9620 Offset: 0x5DA9620 VA: 0x5DA9620
	public void SetThermalViewByModel(bool NKJBGGDEANL, GameObject CDHOHPLEAOL) { }

	// RVA: 0x5DA98E4 Offset: 0x5DA98E4 VA: 0x5DA98E4
	public void SetMaskColors(Color[] EOKHMNHOFOE, Color[] HIEABKJHIEO, bool EOJGINJKOCG = false) { }

	// RVA: 0x5D967F4 Offset: 0x5D967F4 VA: 0x5D967F4
	public void SetOverrideDecalTexture(Texture BAHFLBAAFKE, uint LMFLNOJOFND, int FBEEFLAIJBH) { }

	// RVA: 0x5DA9A68 Offset: 0x5DA9A68 VA: 0x5DA9A68
	public void InvalidateUGCWeaponEffectIndexes() { }

	// RVA: 0x5DA9AD8 Offset: 0x5DA9AD8 VA: 0x5DA9AD8
	private void LateUpdate() { }

	// RVA: 0x5DA9C78 Offset: 0x5DA9C78 VA: 0x5DA9C78
	public void ApplyUGCWardrobeEffectState(ulong LIFGCKEBOCG) { }

	// RVA: 0x5DA9E88 Offset: 0x5DA9E88 VA: 0x5DA9E88
	private ulong KBEJKFFKEJP(ulong LIFGCKEBOCG) { }

	// RVA: 0x5DA9F00 Offset: 0x5DA9F00 VA: 0x5DA9F00
	private void ALNCAAEPPIE(List<EventClothEffectsData> NPOMFGEGLCI) { }

	// RVA: 0x5DAA4F0 Offset: 0x5DAA4F0 VA: 0x5DAA4F0
	private static ulong GHGEGDDKBLC(ulong CDJFJMOGDPL, Dictionary<int, int> HDIPOEIECPF) { }

	// RVA: -1 Offset: -1
	private static void KNLLLBOAFPE<T>(LazyDictionary<int, T> OJKJFJCGJPP, Dictionary<int, int> HDIPOEIECPF) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D288C Offset: 0x78D288C VA: 0x78D288C
	|-AvatarManager.KNLLLBOAFPE<bool>
	|
	|-RVA: 0x78D2F1C Offset: 0x78D2F1C VA: 0x78D2F1C
	|-AvatarManager.KNLLLBOAFPE<object>
	|
	|-RVA: 0x78D3610 Offset: 0x78D3610 VA: 0x78D3610
	|-AvatarManager.KNLLLBOAFPE<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5DAA34C Offset: 0x5DAA34C VA: 0x5DAA34C
	private static void KDICOOJCKFF(List<int> DLIBEGKKCEO, Dictionary<int, int> HDIPOEIECPF) { }

	// RVA: 0x5D7D2E8 Offset: 0x5D7D2E8 VA: 0x5D7D2E8
	private void FPLEFJLDMOL() { }

	// RVA: 0x5DAA6A8 Offset: 0x5DAA6A8 VA: 0x5DAA6A8
	public List<EventClothEffectsData> GetEventClothEffectsDataByType(uint NFGODEOKJDM) { }

	// RVA: 0x5D9C5F0 Offset: 0x5D9C5F0 VA: 0x5D9C5F0
	private EventClothEffectsData JOPKMDFGFAD(int KPOPBJOJPNH) { }

	// RVA: 0x5D7CCE8 Offset: 0x5D7CCE8 VA: 0x5D7CCE8
	private ResourceID PHLGBJJODHP(int KPOPBJOJPNH, bool GCGBHAEGHMA = false, bool PMAPMJFCJAF = false) { }

	// RVA: 0x5DAAAB0 Offset: 0x5DAAAB0 VA: 0x5DAAAB0
	public bool CheckClothIsBackPack(int KPOPBJOJPNH) { }

	// RVA: 0x5DAAB7C Offset: 0x5DAAB7C VA: 0x5DAAB7C
	private bool KNLJAACKFJI(int KPOPBJOJPNH) { }

	[IDTag(1)]
	// RVA: 0x5D7EED4 Offset: 0x5D7EED4 VA: 0x5D7EED4
	public void StartTriggeredEffect(int KPOPBJOJPNH) { }

	// RVA: 0x5DAAE10 Offset: 0x5DAAE10 VA: 0x5DAAE10
	private bool FIFJDPAHOFH(int KPOPBJOJPNH, ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x5DAB144 Offset: 0x5DAB144 VA: 0x5DAB144
	private bool EKLPOMCKBBM(int KPOPBJOJPNH) { }

	// RVA: 0x5DAB288 Offset: 0x5DAB288 VA: 0x5DAB288
	private void KJDIMMGKCFG(int KPOPBJOJPNH) { }

	// RVA: 0x5DAB51C Offset: 0x5DAB51C VA: 0x5DAB51C
	private ResourceID JCJJJDNFDFE(int KPOPBJOJPNH) { }

	// RVA: 0x5DAB6AC Offset: 0x5DAB6AC VA: 0x5DAB6AC
	private ResourceID MKEDJMJELAD(int KPOPBJOJPNH) { }

	// RVA: 0x5DAB028 Offset: 0x5DAB028 VA: 0x5DAB028
	private void HJOGPLFGEHM(int KPOPBJOJPNH, bool MIPMGCMAIJI) { }

	// RVA: 0x5DAB8F8 Offset: 0x5DAB8F8 VA: 0x5DAB8F8
	private void PJLCCFDFNCK(UIModelAvatarBase.EWardrobeType NFGODEOKJDM, ResourceID OIAKJKDKIEO, int KPOPBJOJPNH, bool MIPMGCMAIJI) { }

	// RVA: 0x5DABF34 Offset: 0x5DABF34 VA: 0x5DABF34
	private void CMKLHMNABME(bool DKDGGAAMLGE, bool NJLFNGOPKAG, int NFGODEOKJDM) { }

	// RVA: 0x5DAA980 Offset: 0x5DAA980 VA: 0x5DAA980
	private bool ONCDKPGNIEE(int NFGODEOKJDM, bool GMHIJCOANJL) { }

	// RVA: 0x5D9A54C Offset: 0x5D9A54C VA: 0x5D9A54C
	private void DEJCPOAKMJF() { }

	// RVA: 0x5D7B654 Offset: 0x5D7B654 VA: 0x5D7B654
	public void ClearTriggerEffect() { }

	// RVA: 0x5DAC14C Offset: 0x5DAC14C VA: 0x5DAC14C
	private void PCPOLECILLM(int KPOPBJOJPNH) { }

	// RVA: 0x5DAB834 Offset: 0x5DAB834 VA: 0x5DAB834
	private UIModelAvatarBase.EWardrobeType JKNMIEBMFCE(int KPOPBJOJPNH) { }

	[IDTag(0)]
	// RVA: 0x5D7CF48 Offset: 0x5D7CF48 VA: 0x5D7CF48
	public void StartTriggeredEffect(int KPOPBJOJPNH, ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x5DAC330 Offset: 0x5DAC330 VA: 0x5DAC330
	public bool IsTransformEffect(int KPOPBJOJPNH) { }

	[IDTag(1)]
	// RVA: 0x5D7B858 Offset: 0x5D7B858 VA: 0x5D7B858
	public void StopTriggeredEffect(int KPOPBJOJPNH, bool IACANODHMHE = false) { }

	[IDTag(0)]
	// RVA: 0x5DAAF58 Offset: 0x5DAAF58 VA: 0x5DAAF58
	public void StopTriggeredEffect(int KPOPBJOJPNH, ResourceID IJNPKCNDFGJ) { }

	// RVA: 0x5D7A960 Offset: 0x5D7A960 VA: 0x5D7A960
	private void AFGLGGEJLCF() { }

	// RVA: 0x5D7AC3C Offset: 0x5D7AC3C VA: 0x5D7AC3C
	private void IHKPNOHBICH(bool LECGLOKJGPI) { }

	// RVA: 0x5DAC4D0 Offset: 0x5DAC4D0 VA: 0x5DAC4D0
	private void NFEBPPGEPJJ(Dictionary<int, IngameAvatarClothEffectComponent.ClothEffectObject> DPOFPCPIHHM, bool LECGLOKJGPI) { }

	// RVA: 0x5DAAD4C Offset: 0x5DAAD4C VA: 0x5DAAD4C
	private EffectsRegulatorData LAAENAMAMDC(int KPOPBJOJPNH, bool LIAPBIAINDH) { }

	// RVA: 0x5D9C4AC Offset: 0x5D9C4AC VA: 0x5D9C4AC
	private bool AKBACAJDHEJ() { }

	[IteratorStateMachine]
	// RVA: 0x5D9C544 Offset: 0x5D9C544 VA: 0x5D9C544
	private IEnumerator JOALJBNJNFD() { }

	// RVA: 0x5D9A2BC Offset: 0x5D9A2BC VA: 0x5D9A2BC
	private void IPDMANKOKPJ() { }

	// RVA: 0x5DAC794 Offset: 0x5DAC794 VA: 0x5DAC794
	private void FJHKFODJFPD(int KPOPBJOJPNH, bool PKDCMPPAHPC) { }

	// RVA: 0x5DAB344 Offset: 0x5DAB344 VA: 0x5DAB344
	private bool EJNMPJOLCJG(int KPOPBJOJPNH) { }

	// RVA: 0x5D8A628 Offset: 0x5D8A628 VA: 0x5D8A628
	private void HDHFFHFBFAE() { }

	// RVA: 0x5DAC830 Offset: 0x5DAC830 VA: 0x5DAC830
	private bool MFLCGHFEEOC() { }

	// RVA: 0x5DA4C4C Offset: 0x5DA4C4C VA: 0x5DA4C4C
	public void UpdateEpicClothes(uint HPNDPNOFMPL, uint KPOPBJOJPNH, bool AMANIEBKGHN) { }

	// RVA: 0x5DACA6C Offset: 0x5DACA6C VA: 0x5DACA6C
	internal void BPNLEAEHKGC(ClothesUpData BHALEMFNGJN, bool AMANIEBKGHN) { }

	// RVA: 0x5DACD38 Offset: 0x5DACD38 VA: 0x5DACD38
	private bool FKKLACFEDPP() { }

	// RVA: 0x5DACF08 Offset: 0x5DACF08 VA: 0x5DACF08
	private bool BCLBFGMFONB() { }

	// RVA: 0x5DACE0C Offset: 0x5DACE0C VA: 0x5DACE0C
	private void MEBCJDOCIFO(ResourceID BPKHAGEHPGH) { }

	// RVA: 0x5DAD044 Offset: 0x5DAD044 VA: 0x5DAD044
	private void IJDMGBHOLGD() { }

	// RVA: 0x5DAD4FC Offset: 0x5DAD4FC VA: 0x5DAD4FC
	private void BJAFHMDKGGB() { }

	// RVA: 0x5DAD154 Offset: 0x5DAD154 VA: 0x5DAD154
	private void LHOENFFINIF() { }

	// RVA: 0x5DAD5D0 Offset: 0x5DAD5D0 VA: 0x5DAD5D0
	private bool JMNOINPNNCO() { }

	// RVA: 0x5D9A764 Offset: 0x5D9A764 VA: 0x5D9A764
	public void UpdateSpotLight() { }

	// RVA: 0x5DADB3C Offset: 0x5DADB3C VA: 0x5DADB3C
	private bool ILNDMOGDMKE() { }

	// RVA: 0x5DADCD8 Offset: 0x5DADCD8 VA: 0x5DADCD8
	public void SetAnimatorTickManually(bool MHDCOKANAJL) { }

	// RVA: 0x5DADE4C Offset: 0x5DADE4C VA: 0x5DADE4C
	public void SetUpdateWhenOffScreen(bool GCDNEOOIDCF) { }

	// RVA: 0x5DADF5C Offset: 0x5DADF5C VA: 0x5DADF5C
	public void SetUpdateWhenOffScreenDefault() { }

	// RVA: 0x5DAE068 Offset: 0x5DAE068 VA: 0x5DAE068
	public GameObject GetBackWeaponGameObject(uint EACKALHIFED) { }

	// RVA: 0x5DA415C Offset: 0x5DA415C VA: 0x5DA415C
	private void NHAAKNGOHHC(LGDPEFPFOBK CDGBOGOPNGN) { }

	// RVA: 0x5DAE148 Offset: 0x5DAE148 VA: 0x5DAE148
	public void RefreshBackWeaponHitProtectColliderInternal(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5DAE36C Offset: 0x5DAE36C VA: 0x5DAE36C
	public void SwapBackWeapon() { }

	// RVA: 0x5D92780 Offset: 0x5D92780 VA: 0x5D92780
	private void CNJBHBJBFBA(uint[] HHNHJAAOEFG, bool EABIGEPBNLA, bool CKILPFKFHAD) { }

	// RVA: 0x5D9C6BC Offset: 0x5D9C6BC VA: 0x5D9C6BC
	private bool OCOFIMGOFOJ(uint ILAIGACMOBD) { }

	// RVA: 0x5DAC414 Offset: 0x5DAC414 VA: 0x5DAC414
	private bool NEIHLCDLPPD(uint ILAIGACMOBD) { }

	// RVA: 0x5D928A0 Offset: 0x5D928A0 VA: 0x5D928A0
	private uint[] GPJDFKOKMJI(uint[] HEFDKEDDJOC, uint[] DKEGOCGAPEG) { }

	// RVA: 0x5DAE76C Offset: 0x5DAE76C VA: 0x5DAE76C
	private void IJFMOLJCGIL(List<uint> CNHKMMFNBJG, uint[] HHNHJAAOEFG) { }

	// RVA: 0x5DAE90C Offset: 0x5DAE90C VA: 0x5DAE90C
	public void .ctor() { }

	// RVA: 0x5DAEED4 Offset: 0x5DAEED4 VA: 0x5DAEED4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x5DAF630 Offset: 0x5DAF630 VA: 0x5DAF630
	private void IHPHIGPPDAF(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	[CompilerGenerated]
	// RVA: 0x5DAF638 Offset: 0x5DAF638 VA: 0x5DAF638
	private void OGPAIKEONEM(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	[CompilerGenerated]
	// RVA: 0x5DAF640 Offset: 0x5DAF640 VA: 0x5DAF640
	private void PMIACDGPLHJ(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	[CompilerGenerated]
	// RVA: 0x5DAF648 Offset: 0x5DAF648 VA: 0x5DAF648
	private void LONCIHKIPCB(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	[CompilerGenerated]
	// RVA: 0x5DAF650 Offset: 0x5DAF650 VA: 0x5DAF650
	private void ODCNGFHCAIE(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	[CompilerGenerated]
	// RVA: 0x5DAF658 Offset: 0x5DAF658 VA: 0x5DAF658
	private void PDMCOIHFHNN(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	[CompilerGenerated]
	// RVA: 0x5DAF660 Offset: 0x5DAF660 VA: 0x5DAF660
	private void PPLJCKAIEEP(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	[CompilerGenerated]
	// RVA: 0x5DAF668 Offset: 0x5DAF668 VA: 0x5DAF668
	private void ALLMIENELOB(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	[CompilerGenerated]
	// RVA: 0x5DAF670 Offset: 0x5DAF670 VA: 0x5DAF670
	private void DPLOGAHMMCH(Player.ADMNGLOGIDL DIBKHPCCFBE) { }

	[CompilerGenerated]
	// RVA: 0x5DAF678 Offset: 0x5DAF678 VA: 0x5DAF678
	private void LIOOJBPDGLC(Player.ADMNGLOGIDL DIBKHPCCFBE) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BGHFOPOKCNE : MulticastDelegate // TypeDefIndex: 34160
{

	// Methods

	// RVA: 0x5DE189C Offset: 0x5DE189C VA: 0x5DE189C
	public void .ctor(object BOAAMDCEEAH, IntPtr PLKJLLFMOCH) { }

	// RVA: 0x5DE193C Offset: 0x5DE193C VA: 0x5DE193C Slot: 13
	public virtual void Invoke();

	// RVA: 0x5DE1950 Offset: 0x5DE1950 VA: 0x5DE1950 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback PKDILIFGKIM, object BOAAMDCEEAH);

	// RVA: 0x5DE19A8 Offset: 0x5DE19A8 VA: 0x5DE19A8 Slot: 15
	public virtual void EndInvoke(IAsyncResult CNHKMMFNBJG);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AKNAGLNDJCI // TypeDefIndex: 34161
{

	// Fields
	public IngameAvatarClothEffectComponent.ClothEffectObject MIGLAKFDFPP; // 0x10
	public ClothesVFXEffectChange OOFINJGEJFL; // 0x18
	public bool HALKKDFOKPB; // 0x20

	// Methods

	// RVA: 0x5DE19B4 Offset: 0x5DE19B4 VA: 0x5DE19B4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class KFMCAPGCPDB // TypeDefIndex: 34162
{

	// Fields
	public ResourceID CHMFHMLIIBD; // 0x10
	public ResourceID DCECALLBHFL; // 0x14

	// Methods

	// RVA: 0x5DE19C4 Offset: 0x5DE19C4 VA: 0x5DE19C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GPLKFKCPKLO // TypeDefIndex: 34163
{

	// Fields
	public uint KCGLNBEJMIN; // 0x10
	public uint GHNDGFCPMIB; // 0x14
	public List<uint> IKPNCCINCCM; // 0x18
	public List<AccountCollectionCustomItemInfo> DJPJMHGALGD; // 0x20
	public string AAACNIAOEKJ; // 0x28
	public List<uint> DPBEGJBEGPO; // 0x30
	public bool OKHMGOLIINE; // 0x38

	// Methods

	// RVA: 0x5DE19CC Offset: 0x5DE19CC VA: 0x5DE19CC
	public static AvatarManager.GPLKFKCPKLO BFPOOEPICCJ(PHPMMAIDGMD PFJPCAEILOE) { }

	// RVA: 0x5DE1E10 Offset: 0x5DE1E10 VA: 0x5DE1E10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BPNKGHIHOFH // TypeDefIndex: 34164
{

	// Fields
	public int value__; // 0x0
	public const AvatarManager.BPNKGHIHOFH None = -1;
	public const AvatarManager.BPNKGHIHOFH BackMount = 0;
	public const AvatarManager.BPNKGHIHOFH Eyes = 1;
	public const AvatarManager.BPNKGHIHOFH Head = 2;
	public const AvatarManager.BPNKGHIHOFH Feet = 3;
	public const AvatarManager.BPNKGHIHOFH Hands = 4;
	public const AvatarManager.BPNKGHIHOFH InnerMouth = 5;
	public const AvatarManager.BPNKGHIHOFH Legs = 6;
	public const AvatarManager.BPNKGHIHOFH Torso = 7;
	public const AvatarManager.BPNKGHIHOFH BackMountLeft = 8;
	public const AvatarManager.BPNKGHIHOFH BackMountRight = 9;
	public const AvatarManager.BPNKGHIHOFH BagPack = 10;
	public const AvatarManager.BPNKGHIHOFH Vest = 11;
	public const AvatarManager.BPNKGHIHOFH Helmet = 12;
	public const AvatarManager.BPNKGHIHOFH Legpack = 13;
	public const AvatarManager.BPNKGHIHOFH ParachuteBag = 14;
	public const AvatarManager.BPNKGHIHOFH BackMountBottom = 15;
	public const AvatarManager.BPNKGHIHOFH BackMountRightLeg = 16;
	public const AvatarManager.BPNKGHIHOFH Hair = 17;
	public const AvatarManager.BPNKGHIHOFH MAX = 18;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LCJMGBOPKKO // TypeDefIndex: 34165
{

	// Fields
	public GameObject KLIAHGDKFKH; // 0x10
	public BitArrayBoolean CAPDFCKBDLH; // 0x18
	public bool AJKOKCHCPOO; // 0x20
	public ResourceID PGKGFJNPOKB; // 0x24
	public uint NDAIODNPLMB; // 0x28
	public bool NFCKNDOHMKI; // 0x2C
	public bool IBOCCEHEEEE; // 0x2D
	public uint IHCLICKBMNP; // 0x30
	public uint BEOBPMAGPKK; // 0x34
	public Object NDJGGBEMFPH; // 0x38
	public Object DBMLJALBGGL; // 0x40

	// Methods

	// RVA: 0x5DE1E20 Offset: 0x5DE1E20 VA: 0x5DE1E20
	public void LKLMDCDLHMI() { }

	// RVA: 0x5DE1FB4 Offset: 0x5DE1FB4 VA: 0x5DE1FB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PrefabBackPackCtrl : MonoBehaviour // TypeDefIndex: 34166
{

	// Fields
	private GameObject PDOFBIEDGHI; // 0x20
	private Action PEDJFGFEENM; // 0x28
	private uint FHKDLAJHFJN; // 0x30
	private AvatarManager BOMCDKLAAPD; // 0x38
	private List<GameObject> ILKJAKEAHNA; // 0x40
	private Dictionary<ResourceID, GameObject> JEGGJMMLGAD; // 0x48
	private Dictionary<uint, ResourceID> PDFKBMIBACK; // 0x50
	private OMDOLGHHCIC NBICLCJILHH; // 0x58
	private int LNOOPGLHPHB; // 0x60
	private int MCPHCLCLKHO; // 0x64
	private float MNHFMFIBNDC; // 0x68

	// Methods

	// RVA: 0x5DE2028 Offset: 0x5DE2028 VA: 0x5DE2028
	public void InitAvatarManager(AvatarManager HICBOAHPEEA, int NMHLNPBMMAP) { }

	// RVA: 0x5DE20AC Offset: 0x5DE20AC VA: 0x5DE20AC
	public void Load(ResourceID CCMBCCEGJEP, Action PKDILIFGKIM) { }

	// RVA: 0x5DE2568 Offset: 0x5DE2568 VA: 0x5DE2568
	private void JMMECFMHHIB(uint EIECGJDANGA, bool HMEIHEOKNPL, Object NIJFPAELNGO) { }

	// RVA: 0x5DE2A8C Offset: 0x5DE2A8C VA: 0x5DE2A8C
	public void LoadEffect(ResourceID OOFJOCGLEAB) { }

	// RVA: 0x5DE3070 Offset: 0x5DE3070 VA: 0x5DE3070
	private void AOLBLAIFLMC(uint EIECGJDANGA, bool HMEIHEOKNPL, Object APLOHOJKLAG) { }

	// RVA: 0x5DE3828 Offset: 0x5DE3828 VA: 0x5DE3828
	public void SetGameObjectActive(bool PKDCMPPAHPC) { }

	// RVA: 0x5DE38EC Offset: 0x5DE38EC VA: 0x5DE38EC
	public void PlayAnim(int MIBMFGOAFCI, bool BDOKCKLGHPC) { }

	// RVA: 0x5DE2244 Offset: 0x5DE2244 VA: 0x5DE2244
	public void UnEquip() { }

	// RVA: 0x5DE3E48 Offset: 0x5DE3E48 VA: 0x5DE3E48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 34167
{

	// Fields
	public static readonly AvatarManager.<>c <>9; // 0x0
	public static Predicate<GameObject> <>9__295_1; // 0x8
	public static Predicate<GameObject> <>9__295_0; // 0x10
	public static Action<uint, bool, Object> <>9__299_0; // 0x18

	// Methods

	// RVA: 0x5DE4100 Offset: 0x5DE4100 VA: 0x5DE4100
	private static void .cctor() { }

	// RVA: 0x5DE4164 Offset: 0x5DE4164 VA: 0x5DE4164
	public void .ctor() { }

	// RVA: 0x5DE416C Offset: 0x5DE416C VA: 0x5DE416C
	internal bool EPGFOOLNOBA(GameObject APDNDLCPIGF) { }

	// RVA: 0x5DE41D4 Offset: 0x5DE41D4 VA: 0x5DE41D4
	internal bool IGLFEBKAHNF(GameObject APDNDLCPIGF) { }

	// RVA: 0x5DE423C Offset: 0x5DE423C VA: 0x5DE423C
	internal void JJDMMPPDEHL(uint FMFMFMFIAEO, bool HMEIHEOKNPL, Object MIGLAKFDFPP) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class OAKEPOIADLF // TypeDefIndex: 34168
{

	// Fields
	public Action<AvatarManager> OPECBPNMJIE; // 0x10
	public bool IPKGGJNOIAC; // 0x18
	public Action<GameObject> JKGPECHFCMP; // 0x20

	// Methods

	// RVA: 0x5DE43B4 Offset: 0x5DE43B4 VA: 0x5DE43B4
	public void .ctor() { }

	// RVA: 0x5DE43BC Offset: 0x5DE43BC VA: 0x5DE43BC
	internal void FBGFCKOODHN(uint EIECGJDANGA, bool HMEIHEOKNPL, Object APLOHOJKLAG) { }

	// RVA: 0x5DE459C Offset: 0x5DE459C VA: 0x5DE459C
	internal void EMKKPEGFFMB(GameObject APDNDLCPIGF) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class HELNHKMKCOF // TypeDefIndex: 34169
{

	// Fields
	public uint NHOOAEDOIGD; // 0x10

	// Methods

	// RVA: 0x5DE46FC Offset: 0x5DE46FC VA: 0x5DE46FC
	public void .ctor() { }

	// RVA: 0x5DE4704 Offset: 0x5DE4704 VA: 0x5DE4704
	internal bool JFAOPGFCOCC(AccountCollectionCustomItemInfo ELODGGGIDLK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class EIFEDGNLGPH // TypeDefIndex: 34170
{

	// Fields
	public uint CJHGEGINHAG; // 0x10

	// Methods

	// RVA: 0x5DE4728 Offset: 0x5DE4728 VA: 0x5DE4728
	public void .ctor() { }

	// RVA: 0x5DE4730 Offset: 0x5DE4730 VA: 0x5DE4730
	internal bool JLLNBKMBJPJ(AccountCollectionCustomItemInfo ELODGGGIDLK) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class OGKDDAPKIKD // TypeDefIndex: 34171
{

	// Fields
	public AvatarManager GNOIJAKDDPN; // 0x10
	public bool PLLMKIJCFHB; // 0x18
	public RenderTexture MNNHKBNCMPC; // 0x20
	public byte BMAAIPMCDNF; // 0x28
	public string AJMECPJJKMB; // 0x30
	public int BOPKFKILOEL; // 0x38
	public uint LMFLNOJOFND; // 0x3C

	// Methods

	// RVA: 0x5DE4754 Offset: 0x5DE4754 VA: 0x5DE4754
	public void .ctor() { }

	// RVA: 0x5DE475C Offset: 0x5DE475C VA: 0x5DE475C
	internal void PJBBGPIECJH(uint EIECGJDANGA, bool HMHDFCEFJJI, Object APLOHOJKLAG) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class AOCLHHBJNNK // TypeDefIndex: 34172
{

	// Fields
	public AvatarManager GNOIJAKDDPN; // 0x10
	public IHHLKFJGEBG IBAANHGFAFH; // 0x18

	// Methods

	// RVA: 0x5DE49B8 Offset: 0x5DE49B8 VA: 0x5DE49B8
	public void .ctor() { }

	// RVA: 0x5DE49C0 Offset: 0x5DE49C0 VA: 0x5DE49C0
	internal void ONEKNJEKBLD() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class NAGBPOIFOBN // TypeDefIndex: 34173
{

	// Fields
	public byte INELOBKEELH; // 0x10
	public AvatarManager.AOCLHHBJNNK NHCFPECGFJJ; // 0x18

	// Methods

	// RVA: 0x5DE4AD8 Offset: 0x5DE4AD8 VA: 0x5DE4AD8
	public void .ctor() { }

	// RVA: 0x5DE4AE0 Offset: 0x5DE4AE0 VA: 0x5DE4AE0
	internal void PHPAEDFCCBL() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PDLFDGMFHEF // TypeDefIndex: 34174
{

	// Fields
	public BackPackData PBGCKHFPNIG; // 0x10
	public uint PHECIEPAPNJ; // 0x18
	public AvatarManager.NAGBPOIFOBN GAOJNAEGLMM; // 0x20

	// Methods

	// RVA: 0x5DE4B30 Offset: 0x5DE4B30 VA: 0x5DE4B30
	public void .ctor() { }

	// RVA: 0x5DE4B38 Offset: 0x5DE4B38 VA: 0x5DE4B38
	internal void CCDMKEMLFGC() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PCLBKNBKDPH // TypeDefIndex: 34175
{

	// Fields
	public ResourceID BBJEGFBPHPF; // 0x10
	public ResourceID ADDHMDGFJPC; // 0x14
	public AvatarManager.PDLFDGMFHEF CKCFEELKGBO; // 0x18

	// Methods

	// RVA: 0x5DE4B78 Offset: 0x5DE4B78 VA: 0x5DE4B78
	public void .ctor() { }

	// RVA: 0x5DE4B80 Offset: 0x5DE4B80 VA: 0x5DE4B80
	internal void DJDDIBPDDBA() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class AMGPPIKJEJD : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34176
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public AvatarManager GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5DE4D5C Offset: 0x5DE4D5C VA: 0x5DE4D5C
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5DE4D88 Offset: 0x5DE4D88 VA: 0x5DE4D88 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5DE4D8C Offset: 0x5DE4D8C VA: 0x5DE4D8C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5DE4E10 Offset: 0x5DE4E10 VA: 0x5DE4E10 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5DE4E18 Offset: 0x5DE4E18 VA: 0x5DE4E18 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5DE4E58 Offset: 0x5DE4E58 VA: 0x5DE4E58 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class NIKHBPPKMLM : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 34177
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public AvatarManager GNOIJAKDDPN; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5DE4E60 Offset: 0x5DE4E60 VA: 0x5DE4E60
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x5DE4E8C Offset: 0x5DE4E8C VA: 0x5DE4E8C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5DE4E90 Offset: 0x5DE4E90 VA: 0x5DE4E90 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x5DE4F14 Offset: 0x5DE4F14 VA: 0x5DE4F14 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5DE4F1C Offset: 0x5DE4F1C VA: 0x5DE4F1C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5DE4F5C Offset: 0x5DE4F5C VA: 0x5DE4F5C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
