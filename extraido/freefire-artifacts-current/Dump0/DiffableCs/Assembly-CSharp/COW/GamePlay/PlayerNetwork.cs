// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class PlayerNetwork : Player, IEventContext, LPMPJBMPANM // TypeDefIndex: 34661
{

	// Fields
	private bool OLBDIOIDEEA; // 0x28C8
	private bool JIGKAPNNDMJ; // 0x28C9
	protected float PDGOPDPDGOK; // 0x28CC
	protected float PLAGBCJNFFB; // 0x28D0
	private bool NEOHNDEDICE; // 0x28D4
	private float GACIGDDNBBH; // 0x28D8
	private float CFHOAENBLLG; // 0x28DC
	private float CCFHOOCADKI; // 0x28E0
	private bool KJGDJMKLDGO; // 0x28E4
	private int GLCHODPPFHB; // 0x28E8
	private float KOLKPJFBPNB; // 0x28EC
	private float MIKBEAOLEEA; // 0x28F0
	private float GJGKPPMCOMD; // 0x28F4
	private uint DGJCKOBOMJJ; // 0x28F8
	public uint m_LastValidTickCount; // 0x28FC
	private uint PHGFPHJFDEJ; // 0x2900
	private float JFGBNKOHEIH; // 0x2904
	public PlayerNetwork.FNIOKOCMLBN m_ShadowState; // 0x2908
	private List<JLKLCBKGBAO> MPFAFMAKBOH; // 0x2910
	public List<AODEBCIMJGF> PresetLoadoutInfos; // 0x2918
	public List<OKBKFALAHHF> PresetSkillInfos; // 0x2920
	protected uint GDHLLHECOMH; // 0x2928
	protected BaseProfileInfo HGIMJIOODHC; // 0x2930
	public JKLBHBEFFAI PreKnockDownState; // 0x2938
	protected bool DFJCLEALNFH; // 0x293C
	protected bool GGBELOPPFOJ; // 0x293D
	private SortedList<uint, uint> INIJOKOPNNP; // 0x2940
	private SortedList<uint, uint> LJFDKLIJJEK; // 0x2948
	private readonly SortedList<uint, uint> MNMINPPKIJC; // 0x2950
	private SortedList<uint, uint> IPACNBLBEJJ; // 0x2958
	private uint FCHFGGDJNKD; // 0x2960
	private uint APPGALOOKJP; // 0x2964
	private Dictionary<uint, uint> LOPGMDCONMB; // 0x2968
	private const float GFHNHAOOKFJ = 10000;
	protected float PEHHEHKAJGG; // 0x2970
	protected EPreparationTimerType KDBMOIFICMD; // 0x2974
	private uint FJNODLKBLDJ; // 0x2978
	private uint CCPFKNJJNKF; // 0x297C
	private uint MGMBHDMLBGB; // 0x2980
	private float NNEPMOOMOCD; // 0x2984
	private float MGJEEOHPMIO; // 0x2988
	private const float FFGOEPFGOFK = 0.5;
	private const float NPCGDDAMLKF = 0.01;
	private const float MCGOGDMBCBO = 0.0001;
	private const float IDGBKNBNJPO = 0.7;
	private float MIPAAAJMPGG; // 0x298C
	private bool GJBKFGIGFBH; // 0x2990
	private static HashSet<int> FAKFMOGHHEP; // 0x0
	private List<uint> JMPDGMJIOGP; // 0x2998
	private float MPBPNMJLOEE; // 0x29A0
	private static readonly object[] NEJGALPKDBN; // 0x8
	private static readonly object[] MKFADEMGJKB; // 0x10
	public const byte AbsorbPhaseNone = 0;
	public const byte AbsorbPhaseSpiral = 1;
	public const byte AbsorbPhaseHold = 2;
	public const byte AbsorbPhaseCatapult = 3;
	private byte LKCILCELEOO; // 0x29A4
	private const float FDDGINHMKAM = 3;
	private uint BMMGJDMIHIH; // 0x29A8
	private uint MCJINOBMFOJ; // 0x29AC
	private Vector3 BEHMLONKIAC; // 0x29B0
	private uint LHJPOPMAACI; // 0x29BC
	private float CJCNIOMHEFH; // 0x29C0
	private float CACKNHGIOFC; // 0x29C4
	private float DMDELAGNDOJ; // 0x29C8
	private float MFHPBLKIPAK; // 0x29CC
	private float NOALKEMGGII; // 0x29D0
	private float GANEBEBMCEN; // 0x29D4
	private float BJDPANEBHMO; // 0x29D8
	private uint CGECAOEIGLL; // 0x29DC
	private bool LOMAIPMHALF; // 0x29E0
	private float JIHICKKGPKH; // 0x29E4
	private const float GFPGHNLBJPF = 0.033333335;
	private bool DEAFCCDOBMA; // 0x29E8
	private bool KMPMODBBPBK; // 0x29E9
	private static Dictionary<uint, GJGHHDOCGBM> PAEJKEMHKKA; // 0x18
	private static HashSet<uint> IFMHMIEBDGA; // 0x20
	private static HashSet<uint> BOJELEAAENP; // 0x28
	private static HashSet<uint> NPBAJGHNFAI; // 0x30
	private static HashSet<uint> JGNPOLHCPIK; // 0x38
	private static Dictionary<uint, uint> JOPNEEJCNBD; // 0x40
	private static List<GJGHHDOCGBM> MJPJNPJGLGH; // 0x48
	private const int OAGMPGKKNJA = 1;
	private const float EBOPOJEMKHI = 0.000001;
	private bool KAOJNNCFAPL; // 0x29EA
	private bool MLIFOMDDNIN; // 0x29EB
	private Vector3 POKKCPCJMLC; // 0x29EC
	private Vector3 BFDKKOFBFJM; // 0x29F8
	private Vector3 PDEEHKLDHJL; // 0x2A04
	private Quaternion GMIPFAFGJIA; // 0x2A10
	private Quaternion BPAKMOLOKNA; // 0x2A20
	private Quaternion AMMIELOEKLM; // 0x2A30
	private int JNEHLPHJKJM; // 0x2A40
	private int EDGOGCNBLNJ; // 0x2A44
	private bool KPJGABCCPIM; // 0x2A48
	private bool BBPLCNJMIAM; // 0x2A49
	private uint INDCNMJBJGD; // 0x2A4C
	private uint NOICHKKLAMA; // 0x2A50
	private Player.FMMPPDGAMIJ NIMGKMOJNMB; // 0x2A54
	private JKLBHBEFFAI DHPGHCHDMGA; // 0x2A58
	private DNLGMAHPACG CPBOENACLKG; // 0x2A5C
	private uint FLHJLINEJCB; // 0x2A60
	private uint DECHPFPBHAA; // 0x2A64
	private uint DDPJCGEHCDO; // 0x2A68
	private float ILJJILKCBJL; // 0x2A6C

	// Properties
	private List<JLKLCBKGBAO> AAOCJPMAFFB { get; }
	public override BaseProfileInfo OLICPHADKIK { get; }
	protected ushort IIDMFPKFKLE { get; }
	public ESocialHall.TitleType CKFNDMIAOJA { get; }
	public override bool NNMLKLBDMLB { get; }

	// Methods

	// RVA: 0x5F65508 Offset: 0x5F65508 VA: 0x5F65508 Slot: 135
	public override void SendChangeToGBFootBall() { }

	// RVA: 0x5F65604 Offset: 0x5F65604 VA: 0x5F65604 Slot: 136
	public override void SendCancelGBFootBall() { }

	// RVA: 0x5F656F0 Offset: 0x5F656F0 VA: 0x5F656F0
	public void SetLastValidTick(uint OKGEPPFEOHP) { }

	// RVA: 0x5F65778 Offset: 0x5F65778 VA: 0x5F65778
	public float GetLastValidStateStaleTime() { }

	// RVA: 0x5F657FC Offset: 0x5F657FC VA: 0x5F657FC
	public uint GetInterpPosTickCount() { }

	// RVA: 0x5F65938 Offset: 0x5F65938 VA: 0x5F65938
	public void ResetShadowStateToCurrentPhysX() { }

	// RVA: 0x5F65B88 Offset: 0x5F65B88 VA: 0x5F65B88
	public bool SyncSnowOwlShadowState(POLIJMFCFCH HKFDKOHDDEG, out bool ONNNMCKFLGD) { }

	// RVA: 0x5F65CF4 Offset: 0x5F65CF4 VA: 0x5F65CF4 Slot: 410
	protected override bool CIDMLOKMLCP() { }

	// RVA: 0x5F65D64 Offset: 0x5F65D64 VA: 0x5F65D64 Slot: 411
	protected override bool GJAFMEBFIPA() { }

	// RVA: 0x5F65EA4 Offset: 0x5F65EA4 VA: 0x5F65EA4
	private List<JLKLCBKGBAO> EIFGKAGLMBG() { }

	// RVA: 0x5F65F8C Offset: 0x5F65F8C VA: 0x5F65F8C Slot: 307
	public override BaseProfileInfo get_Profile() { }

	// RVA: 0x5F65FEC Offset: 0x5F65FEC VA: 0x5F65FEC Slot: 150
	public override bool HaveFlight() { }

	[Obsolete("use GetWeaponOriginalSkinID instead")]
	// RVA: 0x5F6605C Offset: 0x5F6605C VA: 0x5F6605C
	public SortedList<uint, uint> GetPlayerWeaponSkinMap() { }

	// RVA: 0x5F660B4 Offset: 0x5F660B4 VA: 0x5F660B4
	public void SetIsInWaitingRoom(bool GCDNEOOIDCF) { }

	// RVA: 0x5F66118 Offset: 0x5F66118 VA: 0x5F66118
	public void UpdateVehicleSkinMap(List<uint> OGGOAKAIHPC) { }

	// RVA: 0x5F66398 Offset: 0x5F66398 VA: 0x5F66398
	public uint GetVehicleSkinIDByVehicleID(uint HPICKHMJOAA) { }

	// RVA: 0x5F66490 Offset: 0x5F66490 VA: 0x5F66490 Slot: 144
	public override BaseProfileInfo PlayerBaseProfile() { }

	// RVA: 0x5F664F0 Offset: 0x5F664F0 VA: 0x5F664F0
	private void EIOOMJOAHNN(INDIHBDAAGN IMKNIGAOPOK) { }

	// RVA: 0x5F66628 Offset: 0x5F66628 VA: 0x5F66628 Slot: 151
	public override void InitProperties(object EGEPLMNGINJ, bool DPHCPJEFIGD = true) { }

	// RVA: 0x5F6ACA8 Offset: 0x5F6ACA8 VA: 0x5F6ACA8
	private void IMGENLNHBHD(uint KONPHCKJOEK) { }

	// RVA: 0x5F6ABC8 Offset: 0x5F6ABC8 VA: 0x5F6ABC8
	private void PJMNCOLGOGA(DHHBEHAGFLP DDPHLGOOKAE) { }

	// RVA: 0x5F6B124 Offset: 0x5F6B124 VA: 0x5F6B124
	private void OLHMPLIBCEO(uint OMDONPKKIDL) { }

	// RVA: 0x5F6B3F8 Offset: 0x5F6B3F8 VA: 0x5F6B3F8
	private void KIBOMNDCCED(uint HDMEOCMPAGG) { }

	// RVA: 0x5F6AF28 Offset: 0x5F6AF28 VA: 0x5F6AF28
	private void IENPCGPELBG(uint DJOALIENDJC) { }

	// RVA: 0x5F6B6CC Offset: 0x5F6B6CC VA: 0x5F6B6CC
	private bool IHDFOIHMDCD(INDIHBDAAGN IMKNIGAOPOK) { }

	// RVA: 0x5F6B75C Offset: 0x5F6B75C VA: 0x5F6B75C
	protected bool EEBMEPCMJFO(string IMKADPMNIAO) { }

	// RVA: 0x5F68538 Offset: 0x5F68538 VA: 0x5F68538
	private void JMOJHDNMNDI(INDIHBDAAGN IMKNIGAOPOK) { }

	// RVA: 0x5F6C10C Offset: 0x5F6C10C VA: 0x5F6C10C Slot: 479
	protected virtual bool NCCGNELCEBC() { }

	// RVA: 0x5F6C168 Offset: 0x5F6C168 VA: 0x5F6C168 Slot: 409
	protected override void NLJPAPIANHC() { }

	// RVA: 0x5F6C820 Offset: 0x5F6C820 VA: 0x5F6C820
	protected void PCDELMGJCFM() { }

	// RVA: 0x5F6C9CC Offset: 0x5F6C9CC VA: 0x5F6C9CC
	private static void GGDAHOFLOHN(ABLLDGFKGFE BMLGFHJCDDA, OLGMPNPPDKN HKFDKOHDDEG) { }

	// RVA: 0x5F6CBF4 Offset: 0x5F6CBF4 VA: 0x5F6CBF4 Slot: 480
	public virtual void PushPlayerSyncedOptimizedStateData(object LADAKFINDGC, uint OPDKCEKJAFJ) { }

	// RVA: 0x5F6D39C Offset: 0x5F6D39C VA: 0x5F6D39C
	private void FCDBLBEMGHP(OLGMPNPPDKN ODAMNLLNGLC, ref Quaternion OKGMOEJNIAC, ref Quaternion ELMKOPOFNLB, uint OPDKCEKJAFJ) { }

	// RVA: 0x5F6E3E4 Offset: 0x5F6E3E4 VA: 0x5F6E3E4 Slot: 437
	public void PushPlayerSyncedPosition(object PPKAKBBBNKF, uint OPDKCEKJAFJ) { }

	// RVA: 0x5F6DBC0 Offset: 0x5F6DBC0 VA: 0x5F6DBC0
	private void EMKAKLFJANN(uint OPDKCEKJAFJ, uint JMOPPPLOFCB) { }

	// RVA: 0x5F6DA28 Offset: 0x5F6DA28 VA: 0x5F6DA28
	private bool DIBPBLBDALG(Player.FMMPPDGAMIJ NNJBKEAIGFK, JKLBHBEFFAI IEBPMBKMEED, uint OPDKCEKJAFJ) { }

	// RVA: 0x5F6CFEC Offset: 0x5F6CFEC VA: 0x5F6CFEC
	private void ICLOBCOPJCM() { }

	// RVA: 0x5F6DB24 Offset: 0x5F6DB24 VA: 0x5F6DB24
	private void KIDJJBOHBEK(Player.FMMPPDGAMIJ NNJBKEAIGFK) { }

	// RVA: 0x5F6E5F0 Offset: 0x5F6E5F0 VA: 0x5F6E5F0 Slot: 481
	public virtual void PushPlayerSyncedStateData(object LADAKFINDGC, uint OPDKCEKJAFJ) { }

	// RVA: 0x5F6E960 Offset: 0x5F6E960 VA: 0x5F6E960 Slot: 482
	public virtual void SyncStartFire(byte HKFDKOHDDEG) { }

	// RVA: 0x5F6EDC4 Offset: 0x5F6EDC4 VA: 0x5F6EDC4 Slot: 483
	public virtual void SyncStartWholeBodyFire(byte HKFDKOHDDEG, uint EGCFCOIJEHC) { }

	// RVA: 0x5F6F294 Offset: 0x5F6F294 VA: 0x5F6F294 Slot: 443
	public void SyncStartWeaponExpansionAbility() { }

	// RVA: 0x5F6F658 Offset: 0x5F6F658 VA: 0x5F6F658 Slot: 444
	public void SyncExecuteWeaponExpansionAbility(ONGKGHJPDDN MGFENPHILOD) { }

	// RVA: 0x5F6FCE0 Offset: 0x5F6FCE0 VA: 0x5F6FCE0 Slot: 445
	public void SyncExecuteWeaponExpansionAbilityState(EOLIMNPAEJH MGFENPHILOD) { }

	// RVA: 0x5F70338 Offset: 0x5F70338 VA: 0x5F70338 Slot: 446
	public void SyncEndWeaponExpansionAbility() { }

	// RVA: 0x5F70628 Offset: 0x5F70628 VA: 0x5F70628 Slot: 484
	public virtual void SyncStopFire() { }

	// RVA: 0x5F707C4 Offset: 0x5F707C4 VA: 0x5F707C4 Slot: 485
	public virtual void SyncStartReload(float PLIGAAJEHBO) { }

	// RVA: 0x5F70910 Offset: 0x5F70910 VA: 0x5F70910 Slot: 486
	public virtual void SyncStartSegmentReload(float PLIGAAJEHBO, float NGBCHIBKHPF) { }

	// RVA: 0x5F70B08 Offset: 0x5F70B08 VA: 0x5F70B08 Slot: 487
	public virtual void SyncStopReload(EPCOKPEBPOO EAGECFPGCCI) { }

	// RVA: 0x5F70BCC Offset: 0x5F70BCC VA: 0x5F70BCC
	private void HMENBLALBDE(bool LEPBILLLCMK = false) { }

	// RVA: 0x5F70CE8 Offset: 0x5F70CE8 VA: 0x5F70CE8
	private void HCNCOIMOGPP(float JFNNEFJACOK) { }

	// RVA: 0x5F710D0 Offset: 0x5F710D0 VA: 0x5F710D0 Slot: 488
	public virtual void SyncPlayEmotionAnimation(CNGBEKHLPLE EAGECFPGCCI) { }

	// RVA: 0x5F712C8 Offset: 0x5F712C8 VA: 0x5F712C8
	private void CJPABLPMBDJ(CNGBEKHLPLE EAGECFPGCCI) { }

	// RVA: 0x5F71518 Offset: 0x5F71518 VA: 0x5F71518 Slot: 489
	public virtual void SyncPickupInventory(LIHOPIABBFD EAGECFPGCCI) { }

	// RVA: 0x5F7176C Offset: 0x5F7176C VA: 0x5F7176C Slot: 490
	public virtual void SyncLoadoutRuntimeValue(CNLPCFDPDEA EAGECFPGCCI) { }

	// RVA: 0x5F717FC Offset: 0x5F717FC VA: 0x5F717FC Slot: 491
	public virtual void SyncDropInventory(uint NLNDGKMDLGK, uint HJGNCIPPFDD, byte MKAGLAHMEAL, uint NLLOHOGHPCN) { }

	// RVA: 0x5F718D0 Offset: 0x5F718D0 VA: 0x5F718D0 Slot: 492
	public virtual void SyncDropInventoryForDeath(OKFEIGJDMLC EAGECFPGCCI) { }

	// RVA: 0x5F719DC Offset: 0x5F719DC VA: 0x5F719DC Slot: 493
	public virtual void SyncUpdateTeamScoreboardInventory(List<HDNHCOECOEA> DLIBEGKKCEO) { }

	// RVA: 0x5F71A50 Offset: 0x5F71A50 VA: 0x5F71A50 Slot: 494
	public virtual void SyncUpdateScoreboardInventory(CPPKBELLLCH EAGECFPGCCI) { }

	// RVA: 0x5F71AC4 Offset: 0x5F71AC4 VA: 0x5F71AC4 Slot: 495
	public virtual void SyncRemoveInventoryList(JJDPBKLOAAD EAGECFPGCCI) { }

	// RVA: 0x5F71B54 Offset: 0x5F71B54 VA: 0x5F71B54 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5F7291C Offset: 0x5F7291C VA: 0x5F7291C
	private void EENLAJFLJJD() { }

	// RVA: 0x5F72EDC Offset: 0x5F72EDC VA: 0x5F72EDC
	private bool CHJNAOCONOD(float IFEGEFIOHOG, bool AAHLNLCMJFN, float JLGMIJBCINM) { }

	// RVA: 0x5F7328C Offset: 0x5F7328C VA: 0x5F7328C
	private bool NIOHMMIGHHH(float IFEGEFIOHOG, bool AAHLNLCMJFN, float JLGMIJBCINM) { }

	// RVA: 0x5F73420 Offset: 0x5F73420 VA: 0x5F73420
	private bool DGCACIOEGDD() { }

	// RVA: 0x5F73058 Offset: 0x5F73058 VA: 0x5F73058
	private void FLBEFIMBLHL(EntityVisualEffectManager MCNCMKBNBDA, PlayerNetwork.HKAEHILNDEA FFIFGDLFLMA, bool CFKACPOGGDI) { }

	// RVA: 0x5F73A50 Offset: 0x5F73A50 VA: 0x5F73A50
	private static ResourceID DCGMNLEIABO(PlayerNetwork.HKAEHILNDEA FFIFGDLFLMA) { }

	// RVA: 0x5F73690 Offset: 0x5F73690 VA: 0x5F73690
	private void FKHLGMCOLFK(EntityVisualEffectManager MCNCMKBNBDA, PlayerNetwork.HKAEHILNDEA FFIFGDLFLMA) { }

	// RVA: 0x5F73BF4 Offset: 0x5F73BF4 VA: 0x5F73BF4
	private uint JPACAAJFKNA(PlayerNetwork.HKAEHILNDEA FFIFGDLFLMA) { }

	// RVA: 0x5F73CA4 Offset: 0x5F73CA4 VA: 0x5F73CA4
	private void DDPLDJCGOJA(PlayerNetwork.HKAEHILNDEA FFIFGDLFLMA, uint AHGCKABBDAD) { }

	// RVA: 0x5F730F8 Offset: 0x5F730F8 VA: 0x5F730F8
	private void GFILBLGPPFC(EntityVisualEffectManager MCNCMKBNBDA, PlayerNetwork.HKAEHILNDEA FFIFGDLFLMA) { }

	// RVA: 0x5F72D2C Offset: 0x5F72D2C VA: 0x5F72D2C
	private void COKCGAKABEF() { }

	// RVA: 0x5F73D60 Offset: 0x5F73D60 VA: 0x5F73D60
	private void GFLHGHGIGCE(EntityVisualEffectManager MCNCMKBNBDA, ref uint AHGCKABBDAD) { }

	// RVA: 0x5F73E00 Offset: 0x5F73E00 VA: 0x5F73E00
	private static HashSet<int> MFCBHEKEOLE() { }

	// RVA: 0x5F73560 Offset: 0x5F73560 VA: 0x5F73560
	private bool FEDBDDAPNGH() { }

	// RVA: 0x5F740E0 Offset: 0x5F740E0 VA: 0x5F740E0 Slot: 461
	public void SyncDoAction(EANOHJDNMHG EAGECFPGCCI) { }

	// RVA: 0x5F753C8 Offset: 0x5F753C8 VA: 0x5F753C8 Slot: 462
	public void SyncTryUseInventory(bool MMIFKFMIBIK, uint OFHHJCMGMFN) { }

	// RVA: 0x5F75994 Offset: 0x5F75994 VA: 0x5F75994 Slot: 250
	public override void RequestStopEmote4Plant() { }

	// RVA: 0x5F75AFC Offset: 0x5F75AFC VA: 0x5F75AFC Slot: 242
	public override void RequestPlayEmote4Plant(DJPPHMNBDGN IKPONDBFMEN, uint KMCEKOCGLNJ) { }

	// RVA: 0x5F75FC8 Offset: 0x5F75FC8 VA: 0x5F75FC8 Slot: 243
	public override void RequestStoreInWareHouse(uint KMCEKOCGLNJ) { }

	// RVA: 0x5F760A4 Offset: 0x5F760A4 VA: 0x5F760A4 Slot: 244
	public override void RequestStopStoringInWarehouse() { }

	// RVA: 0x5F76464 Offset: 0x5F76464 VA: 0x5F76464 Slot: 245
	public override void RequestOpenTreasury() { }

	// RVA: 0x5F76CF4 Offset: 0x5F76CF4 VA: 0x5F76CF4 Slot: 246
	public override void RequestOpenTimingTreasureBox() { }

	// RVA: 0x5F76F08 Offset: 0x5F76F08 VA: 0x5F76F08 Slot: 247
	public override void RequestHayrickJump() { }

	// RVA: 0x5F77180 Offset: 0x5F77180 VA: 0x5F77180 Slot: 255
	public override void RequestPray4EscortBoss(uint KMCEKOCGLNJ) { }

	// RVA: 0x5F7725C Offset: 0x5F7725C VA: 0x5F7725C Slot: 256
	public override void RequestStopPraying4EscortBoss() { }

	// RVA: 0x5F77320 Offset: 0x5F77320 VA: 0x5F77320 Slot: 267
	public override void DoUpdateActionState(EAcationState GJNEDEBMCFP, EPreparationTimerType PNMDDDFOILN, float HJBOJPKAGEA, object[] CHAFNFPMHFL) { }

	// RVA: 0x5F7764C Offset: 0x5F7764C VA: 0x5F7764C Slot: 496
	public virtual void SyncEquipmentChanged(KCBMEMFPBEC EAGECFPGCCI) { }

	// RVA: 0x5F77990 Offset: 0x5F77990 VA: 0x5F77990 Slot: 497
	public virtual void SyncEquipmentChangedForDeath(MBGKOOEKHKD EAGECFPGCCI) { }

	// RVA: 0x5F77BF8 Offset: 0x5F77BF8 VA: 0x5F77BF8 Slot: 456
	public void SyncUnEquipAttachment(JHKJAAIEFIK EAGECFPGCCI) { }

	// RVA: 0x5F77E6C Offset: 0x5F77E6C VA: 0x5F77E6C Slot: 498
	public virtual void SyncAttachmentChanged(JPIDKMGBAFL EAGECFPGCCI) { }

	// RVA: 0x5F78014 Offset: 0x5F78014 VA: 0x5F78014 Slot: 499
	public virtual void SyncAttachmentChangedForDeath(IMHOMJEGDAJ EAGECFPGCCI) { }

	// RVA: 0x5F781BC Offset: 0x5F781BC VA: 0x5F781BC Slot: 500
	public virtual void SyncSafeBoxInventoryChanged(KGDDGNPMNDG EAGECFPGCCI) { }

	// RVA: 0x5F78230 Offset: 0x5F78230 VA: 0x5F78230 Slot: 501
	public virtual void SyncPlayersVisibility(ulong PJNPMDCNNCA) { }

	// RVA: 0x5F786FC Offset: 0x5F786FC VA: 0x5F786FC
	public void NotifyServerGotForceSyncState(uint MHGGPJNIMKN, bool CEGGAJOPADC) { }

	// RVA: 0x5F788F4 Offset: 0x5F788F4 VA: 0x5F788F4 Slot: 460
	public void SyncStateWithServer(FBGKOBGBCEL EAGECFPGCCI) { }

	// RVA: 0x5F79DDC Offset: 0x5F79DDC VA: 0x5F79DDC Slot: 142
	public override bool IsInBlackHoleAbsorb() { }

	// RVA: 0x5F79E48 Offset: 0x5F79E48 VA: 0x5F79E48 Slot: 289
	protected override bool PBIENEHFMMA(LevelCatapult JHCHOPOGODC) { }

	// RVA: 0x5F79F54 Offset: 0x5F79F54 VA: 0x5F79F54 Slot: 292
	protected override void CELNHJNHHFF() { }

	// RVA: 0x5F79938 Offset: 0x5F79938 VA: 0x5F79938
	private void ICDODFELCNA(byte MLNFLJPCCOC, bool OEDDEMFEDKA) { }

	// RVA: 0x5F79FB4 Offset: 0x5F79FB4 VA: 0x5F79FB4
	private void AJMPDCIAGBL() { }

	// RVA: 0x5F7A170 Offset: 0x5F7A170 VA: 0x5F7A170 Slot: 290
	protected override void BKJCIMJEHLL() { }

	// RVA: 0x5F7A2F8 Offset: 0x5F7A2F8 VA: 0x5F7A2F8
	private void KJACLINKLKK() { }

	// RVA: 0x5F7A3CC Offset: 0x5F7A3CC VA: 0x5F7A3CC Slot: 291
	protected override void AAEKMBDNMCA() { }

	// RVA: 0x5F7A60C Offset: 0x5F7A60C VA: 0x5F7A60C
	public void SendAbsorbStruggle() { }

	// RVA: 0x5F7A708 Offset: 0x5F7A708 VA: 0x5F7A708
	public void SendBlackHoleAbsorbRequest(uint LNFCMIODINO) { }

	// RVA: 0x5F7A820 Offset: 0x5F7A820 VA: 0x5F7A820 Slot: 214
	public override void OnWeaponReloadImmediateStarted(float JBBDEGMNOLP, bool PKNNGEBJNDA = false) { }

	// RVA: 0x5F7ABFC Offset: 0x5F7ABFC VA: 0x5F7ABFC Slot: 215
	public override void OnWeaponReloadImmediateFinished(bool PBAFOMKMEKF) { }

	// RVA: 0x5F7A8B8 Offset: 0x5F7A8B8 VA: 0x5F7A8B8
	public void SendStartReload(float JBBDEGMNOLP, bool PKNNGEBJNDA) { }

	// RVA: 0x5F7AC78 Offset: 0x5F7AC78 VA: 0x5F7AC78
	public void SendFinishReload(bool PBAFOMKMEKF) { }

	// RVA: 0x5F7AE44 Offset: 0x5F7AE44 VA: 0x5F7AE44 Slot: 217
	public override void OnWeaponReloadStarted(float JBBDEGMNOLP, bool PKNNGEBJNDA = false) { }

	// RVA: 0x5F7AFD0 Offset: 0x5F7AFD0 VA: 0x5F7AFD0 Slot: 218
	public override void OnWeaponReloadFinished(bool PBAFOMKMEKF) { }

	// RVA: 0x5F7B140 Offset: 0x5F7B140 VA: 0x5F7B140 Slot: 212
	public override void OnWeaponLift(bool EDLHFPBOENC = false) { }

	// RVA: 0x5F7B5C8 Offset: 0x5F7B5C8 VA: 0x5F7B5C8 Slot: 166
	public override void UpdateAI(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5F7B6A8 Offset: 0x5F7B6A8 VA: 0x5F7B6A8 Slot: 174
	protected override void DPEMFKEAHKP() { }

	// RVA: 0x5F7B804 Offset: 0x5F7B804 VA: 0x5F7B804
	private void ALMPEKANBIO(bool FHCGGLJCMDC, float JFNNEFJACOK, out bool NICBHOIDAFM, out float HFOECDDOPMP) { }

	// RVA: 0x5F7BD90 Offset: 0x5F7BD90 VA: 0x5F7BD90 Slot: 167
	public override void UpdateBehavior(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5F727C4 Offset: 0x5F727C4 VA: 0x5F727C4
	private void PELAFAGHCHN() { }

	// RVA: 0x5F7CD88 Offset: 0x5F7CD88 VA: 0x5F7CD88
	private void NCOEOKMEFAK() { }

	// RVA: 0x5F68294 Offset: 0x5F68294 VA: 0x5F68294
	protected Vector3 OADAEONNGPE(Vector3 MGJEJJKLKDJ, Player.FMMPPDGAMIJ FEBCHKPOMNP, float JPIJLKABCKN = 0) { }

	// RVA: 0x5F7CF98 Offset: 0x5F7CF98 VA: 0x5F7CF98 Slot: 149
	protected override void COCLCJFAFND() { }

	// RVA: 0x5F7D060 Offset: 0x5F7D060 VA: 0x5F7D060
	private void CHIBEINLDBA(float JFNNEFJACOK, out bool NICBHOIDAFM, out float HFOECDDOPMP) { }

	// RVA: 0x5F7D250 Offset: 0x5F7D250 VA: 0x5F7D250 Slot: 171
	public override void UpdateKinematics(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5F72314 Offset: 0x5F72314 VA: 0x5F72314
	public void ComputePosition(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x5F7F3B8 Offset: 0x5F7F3B8 VA: 0x5F7F3B8
	private void EBLJJFIIHMP(Transform OHGGJPPKJNN, float KNJPHMMAOPC, Quaternion PKBAEGBAOEG) { }

	// RVA: 0x5F7F6AC Offset: 0x5F7F6AC VA: 0x5F7F6AC
	private void EBKBGJNEDKL(Transform OHGGJPPKJNN, float KNJPHMMAOPC, float JFNNEFJACOK) { }

	// RVA: 0x5F7FBE4 Offset: 0x5F7FBE4 VA: 0x5F7FBE4
	private void KIIBFPECEFO(Transform OHGGJPPKJNN, float KNJPHMMAOPC, float JFNNEFJACOK) { }

	// RVA: 0x5F7F204 Offset: 0x5F7F204 VA: 0x5F7F204
	private void HOFBFJAJKBP(float BKIEONGFPJM) { }

	// RVA: 0x5F7F168 Offset: 0x5F7F168 VA: 0x5F7F168
	private void HPOLELDJJDN(float BKIEONGFPJM) { }

	// RVA: 0x5F802EC Offset: 0x5F802EC VA: 0x5F802EC
	private void IEOIGABHPJK(float BKIEONGFPJM, Transform CCPIDIPIAJB) { }

	// RVA: 0x5F8057C Offset: 0x5F8057C VA: 0x5F8057C Slot: 23
	public override void OnRecycleClearData() { }

	// RVA: 0x5F80A88 Offset: 0x5F80A88 VA: 0x5F80A88 Slot: 296
	public override void OnGetOffSeesaw(LevelSeesaw KOAEOLPHCKO) { }

	// RVA: 0x5F80BF8 Offset: 0x5F80BF8 VA: 0x5F80BF8 Slot: 295
	public override void OnGetOffChair(LevelChair PFFLJCJHJAE) { }

	// RVA: 0x5F80C70 Offset: 0x5F80C70 VA: 0x5F80C70
	private void AHGPCJNHJNK() { }

	// RVA: 0x5F80DC8 Offset: 0x5F80DC8 VA: 0x5F80DC8 Slot: 274
	public override void OnGetOffLevelSwing(LevelSwing LEEHJAGOLJB) { }

	// RVA: 0x5F80E40 Offset: 0x5F80E40 VA: 0x5F80E40 Slot: 271
	public override void OnGetOffVehicle() { }

	// RVA: 0x5F80FBC Offset: 0x5F80FBC VA: 0x5F80FBC Slot: 270
	public override void OnGetOnVehicle(Vehicle LMMICKKKMFH) { }

	// RVA: 0x5F810E8 Offset: 0x5F810E8 VA: 0x5F810E8 Slot: 268
	public override void OnGetOnFerrisWheel(LevelFerrisWheel NJIAEPFHHFD, byte DMDMMMPAEDA, byte FOICHBGKPHG) { }

	// RVA: 0x5F81244 Offset: 0x5F81244 VA: 0x5F81244 Slot: 269
	public override void OnGetOffFerrisWheel(byte DMDMMMPAEDA, byte FOICHBGKPHG) { }

	// RVA: 0x5F812CC Offset: 0x5F812CC VA: 0x5F812CC Slot: 148
	public override void ClientSetOnBoard() { }

	// RVA: 0x5F81390 Offset: 0x5F81390 VA: 0x5F81390 Slot: 182
	public override int TakeDamage(int KINDDAJAODF, HMGPJFPFGNN JMFBIBMAPGC, AIKKFGIADLN FNIELMFKOPC, int BDKDICJPFBC = -1, Vector3 BFGLEBMFAEK, Vector3 LGBGNCDABPC, List<float> PFLNDMICGGL, EMCCNFPLHJJ NBCEFJNLMLL, uint JIFLHHMFAGE = 0) { }

	// RVA: 0x5F81C9C Offset: 0x5F81C9C VA: 0x5F81C9C Slot: 69
	public override void TakeHealing(OMGJELFMHJN MGNKIGDPOFJ, List<float> PFLNDMICGGL) { }

	// RVA: 0x5F82330 Offset: 0x5F82330 VA: 0x5F82330 Slot: 216
	public override void OnWeaponReloadSpeedChanged(float PLIGAAJEHBO) { }

	// RVA: 0x5F82510 Offset: 0x5F82510 VA: 0x5F82510 Slot: 193
	public override void StartFiring(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5F82A48 Offset: 0x5F82A48 VA: 0x5F82A48 Slot: 194
	public override void StartWholeBodyFiring(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5F82E3C Offset: 0x5F82E3C VA: 0x5F82E3C Slot: 195
	public override void StartWarmUp(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5F82FBC Offset: 0x5F82FBC VA: 0x5F82FBC Slot: 197
	public override void StopCharge(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5F8313C Offset: 0x5F8313C VA: 0x5F8313C Slot: 196
	public override void StopFire(LLKBKJNHFAO GFAPOPBAAMJ) { }

	[IDTag(0)]
	// RVA: 0x5F834C4 Offset: 0x5F834C4 VA: 0x5F834C4 Slot: 201
	public override void SwapWeapon(int LMOGCDDCMJH, bool HPFEILBCLDE = false, List<int> HEGPAPLIFDK) { }

	[IDTag(1)]
	// RVA: 0x5F836B0 Offset: 0x5F836B0 VA: 0x5F836B0 Slot: 202
	public override void SwapWeapon(PBJFPNMNEIK GDHBKEOBBDE, bool HPFEILBCLDE = false) { }

	// RVA: 0x5F8392C Offset: 0x5F8392C VA: 0x5F8392C Slot: 177
	public override void OnLandFinsish() { }

	// RVA: 0x5F839AC Offset: 0x5F839AC VA: 0x5F839AC Slot: 502
	public virtual void SyncStartGrenade() { }

	// RVA: 0x5F83AF4 Offset: 0x5F83AF4 VA: 0x5F83AF4 Slot: 503
	public virtual void SyncStopGrenade() { }

	// RVA: 0x5F83E44 Offset: 0x5F83E44 VA: 0x5F83E44
	private bool NEPINPJGKAD(LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x5F84178 Offset: 0x5F84178 VA: 0x5F84178 Slot: 504
	public virtual void SyncTriggerGrenade() { }

	// RVA: 0x5F847C4 Offset: 0x5F847C4 VA: 0x5F847C4 Slot: 505
	public virtual void SyncStopSighting() { }

	// RVA: 0x5F84828 Offset: 0x5F84828 VA: 0x5F84828 Slot: 199
	public override bool GetSightingState() { }

	// RVA: 0x5F848B0 Offset: 0x5F848B0 VA: 0x5F848B0 Slot: 333
	public override bool RequestExecuteTarget(HMGPJFPFGNN CCPIDIPIAJB) { }

	// RVA: 0x5F84A80 Offset: 0x5F84A80 VA: 0x5F84A80 Slot: 470
	public void OnRequestExecuteTargetRes(AANJFCGOEFM DHOAGPPIFPJ) { }

	// RVA: 0x5F84C40 Offset: 0x5F84C40 VA: 0x5F84C40
	public void OnBeExecutedRes(AANJFCGOEFM DHOAGPPIFPJ) { }

	// RVA: 0x5F84E4C Offset: 0x5F84E4C VA: 0x5F84E4C Slot: 334
	public override bool RequestStopExecute() { }

	// RVA: 0x5F84FA0 Offset: 0x5F84FA0 VA: 0x5F84FA0 Slot: 471
	public void OnRequestStopExecuteTargetRes(IMAGLPMJFKK DHOAGPPIFPJ) { }

	// RVA: 0x5F85108 Offset: 0x5F85108 VA: 0x5F85108 Slot: 239
	public override bool RequestRescureTarget(HMGPJFPFGNN CCPIDIPIAJB) { }

	// RVA: 0x5F852C0 Offset: 0x5F852C0 VA: 0x5F852C0 Slot: 323
	public override bool RequestRescueAssistTarget(HMGPJFPFGNN CCPIDIPIAJB) { }

	// RVA: 0x5F85450 Offset: 0x5F85450 VA: 0x5F85450 Slot: 468
	public void OnRequestResureTargetRes(PDNOBAHPAMB DHOAGPPIFPJ) { }

	// RVA: 0x5F85A68 Offset: 0x5F85A68 VA: 0x5F85A68 Slot: 240
	public override bool RequestStopResure() { }

	// RVA: 0x5F85BBC Offset: 0x5F85BBC VA: 0x5F85BBC Slot: 324
	public override bool RequestStopAssistingRescure() { }

	// RVA: 0x5F85CAC Offset: 0x5F85CAC VA: 0x5F85CAC Slot: 469
	public void OnRequestStopResureTargetRes(HDCEJAAAGNI DHOAGPPIFPJ) { }

	// RVA: 0x5F85E54 Offset: 0x5F85E54 VA: 0x5F85E54
	public void SyncBeRescured(PDNOBAHPAMB EAGECFPGCCI) { }

	// RVA: 0x5F85FB4 Offset: 0x5F85FB4 VA: 0x5F85FB4 Slot: 159
	public override void Dead(int DOFLFJHAKDA, uint NDAIODNPLMB, HMGPJFPFGNN JMFBIBMAPGC, bool IFMANLDLCEO = false, bool HHEEPLBDBFB = false, bool MEOACEIELBP = false, bool DAHKBHAKEJI = false) { }

	// RVA: 0x5F86C0C Offset: 0x5F86C0C VA: 0x5F86C0C Slot: 466
	public void SyncKnockDown(AHIAEDGKFCI EAGECFPGCCI) { }

	// RVA: 0x5F8771C Offset: 0x5F8771C VA: 0x5F8771C
	private void AMAEIGEJMPA(AHIAEDGKFCI EAGECFPGCCI) { }

	// RVA: 0x5F86240 Offset: 0x5F86240 VA: 0x5F86240
	private void EOBOMCGEDCN(HMGPJFPFGNN IJLCPBIBMAI, HMGPJFPFGNN BKOFBCIELGO, bool IFMANLDLCEO) { }

	// RVA: 0x5F87820 Offset: 0x5F87820 VA: 0x5F87820 Slot: 467
	public void SyncRevive(Player.COGAFBDFOMJ EOBEFGBCLKJ) { }

	// RVA: 0x5F87B54 Offset: 0x5F87B54 VA: 0x5F87B54
	public void SyncRevive3P(uint OKGEPPFEOHP = 0) { }

	// RVA: 0x5F87CFC Offset: 0x5F87CFC VA: 0x5F87CFC Slot: 173
	public override bool InKnockRevivedSafeTime() { }

	// RVA: 0x5F87D68 Offset: 0x5F87D68 VA: 0x5F87D68
	public void SyncBeginFootball(KIDBGJCPLBI EAGECFPGCCI) { }

	// RVA: 0x5F8810C Offset: 0x5F8810C VA: 0x5F8810C
	public void SyncReviveFromFootball() { }

	// RVA: 0x5F88184 Offset: 0x5F88184 VA: 0x5F88184 Slot: 506
	public virtual void SyncLocalPlayerSimpleChangeFootballState(bool MPMDDKKDAHA) { }

	// RVA: 0x5F88234 Offset: 0x5F88234 VA: 0x5F88234 Slot: 507
	public virtual void RequestFoceSyncPosition() { }

	// RVA: 0x5F88418 Offset: 0x5F88418 VA: 0x5F88418 Slot: 279
	public override bool RequestPlayCustomAnimation() { }

	// RVA: 0x5F88510 Offset: 0x5F88510 VA: 0x5F88510 Slot: 280
	public override bool RequestUseBattleFlag() { }

	// RVA: 0x5F886A0 Offset: 0x5F886A0 VA: 0x5F886A0 Slot: 281
	public override bool RequestPlayEmotionAnimation(uint PODJHGGBHOB = 1, float HHAPPOOJGPC = 0, Action<bool> PKDILIFGKIM, bool PECFJLLCFEF = false, bool JFEIBDMAFEB = false, bool OKEJBLLODHN = false) { }

	// RVA: 0x5F88CB4 Offset: 0x5F88CB4 VA: 0x5F88CB4
	public bool RequestPlayEmotionAnimationLocalOnly(uint PODJHGGBHOB = 1, float JLOEJDIKKGO = 0, Action<bool> PKDILIFGKIM, bool PECFJLLCFEF = false, bool JFEIBDMAFEB = false, bool OKEJBLLODHN = false) { }

	// RVA: 0x5F88920 Offset: 0x5F88920 VA: 0x5F88920
	public void SendEmoteRequest(uint PODJHGGBHOB, bool PECFJLLCFEF, bool OKEJBLLODHN) { }

	// RVA: 0x5F88EF4 Offset: 0x5F88EF4 VA: 0x5F88EF4
	public void SyncDeadPosition(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x5F8918C Offset: 0x5F8918C VA: 0x5F8918C Slot: 476
	public void SyncInventoryInfo(LHADOGDEKAL DHOAGPPIFPJ) { }

	// RVA: 0x5F89458 Offset: 0x5F89458 VA: 0x5F89458 Slot: 477
	public void SyncAttachmentInfo(List<FEGOOGGJBOF> GGOOBNLPJEP) { }

	// RVA: 0x5F89598 Offset: 0x5F89598 VA: 0x5F89598
	public void SyncSecondWeaponDataStatus(DGLPNMPDMAE DHOAGPPIFPJ) { }

	// RVA: 0x5F896A0 Offset: 0x5F896A0 VA: 0x5F896A0
	public void SyncWeaponAmmoInClip(CBFFMMDDNJA DHOAGPPIFPJ) { }

	// RVA: 0x5F89720 Offset: 0x5F89720 VA: 0x5F89720 Slot: 288
	public override void ReviveInitMotionState(Vector3 NAMFLEDCGNB, Quaternion OKGMOEJNIAC, Quaternion ELMKOPOFNLB, uint ADLDDOCKMAM) { }

	// RVA: 0x5F89BE4 Offset: 0x5F89BE4 VA: 0x5F89BE4
	private void GOKLHPHGJMD() { }

	// RVA: 0x5F89E70 Offset: 0x5F89E70 VA: 0x5F89E70 Slot: 508
	public virtual void SyncTeleportInfo(FBGKOBGBCEL EAGECFPGCCI) { }

	// RVA: 0x5F7FE20 Offset: 0x5F7FE20 VA: 0x5F7FE20
	private bool KHHEDCDEHIF() { }

	// RVA: 0x5F7FFD0 Offset: 0x5F7FFD0 VA: 0x5F7FFD0
	private void LKDEHJOADOA(float CPLGLPEOKAM, Vector3 KBCGOIADFAF, Vector3 KKHOIHAMJDL, Vector3 LBMEIHCKKKC) { }

	// RVA: 0x5F7F324 Offset: 0x5F7F324 VA: 0x5F7F324
	private bool ONPEIAJIILG() { }

	// RVA: 0x5F8ADC0 Offset: 0x5F8ADC0 VA: 0x5F8ADC0
	protected ushort CGALPBDMHEI() { }

	// RVA: 0x5F8AE20 Offset: 0x5F8AE20 VA: 0x5F8AE20
	private float CCOLBFKAMIM(ushort MDGLNPLINHN) { }

	// RVA: 0x5F8AE94 Offset: 0x5F8AE94 VA: 0x5F8AE94
	protected void AGFBIHPIDDD(ushort GGMMAIPONDI, ushort PNHKAMAMCDM) { }

	// RVA: 0x5F8B224 Offset: 0x5F8B224 VA: 0x5F8B224
	protected void EKDPCHDJGFM(ushort GGMMAIPONDI, ushort PNHKAMAMCDM) { }

	// RVA: 0x5F8B330 Offset: 0x5F8B330 VA: 0x5F8B330
	protected void GGPPGFNBHJK(ushort GGMMAIPONDI, ushort PNHKAMAMCDM) { }

	// RVA: 0x5F8B420 Offset: 0x5F8B420 VA: 0x5F8B420
	protected void GDDCGMMAFJF(ushort GGMMAIPONDI, ushort PNHKAMAMCDM) { }

	// RVA: 0x5F8B510 Offset: 0x5F8B510 VA: 0x5F8B510
	protected void JKGJFMKCAKD(ushort GGMMAIPONDI, ushort PNHKAMAMCDM) { }

	// RVA: 0x5F8B600 Offset: 0x5F8B600 VA: 0x5F8B600
	protected void BNGNDCDKEIP(ushort GGMMAIPONDI, ushort PNHKAMAMCDM) { }

	// RVA: 0x5F8B6F4 Offset: 0x5F8B6F4 VA: 0x5F8B6F4
	protected void DBECKHGMHFF(ushort GGMMAIPONDI, ushort PNHKAMAMCDM) { }

	// RVA: 0x5F8B8A8 Offset: 0x5F8B8A8 VA: 0x5F8B8A8
	protected void FKDMLLMKHDO(ushort GGMMAIPONDI, ushort PNHKAMAMCDM) { }

	// RVA: 0x5F8BA08 Offset: 0x5F8BA08 VA: 0x5F8BA08
	protected void ACHFACDMMJK(ushort GGMMAIPONDI, ushort PNHKAMAMCDM) { }

	// RVA: 0x5F8BB00 Offset: 0x5F8BB00 VA: 0x5F8BB00
	protected void OFFHCNKKKFD(ushort GGMMAIPONDI, ushort PNHKAMAMCDM) { }

	// RVA: 0x5F8BCF8 Offset: 0x5F8BCF8 VA: 0x5F8BCF8
	protected void CGGFBHEJEAO(ushort GGMMAIPONDI, ushort PNHKAMAMCDM) { }

	// RVA: 0x5F8BDF4 Offset: 0x5F8BDF4 VA: 0x5F8BDF4 Slot: 509
	public virtual void ShowAttMsg(string EAGECFPGCCI) { }

	// RVA: 0x5F8BF1C Offset: 0x5F8BF1C VA: 0x5F8BF1C
	public void OnSyncPlayerCollectionSkin(uint MFAMNCJBDCE) { }

	// RVA: 0x5F8BFFC Offset: 0x5F8BFFC VA: 0x5F8BFFC Slot: 227
	public override void OnSwitchWeaponSkin(uint OCIMBFGIHEH, uint MFAMNCJBDCE) { }

	// RVA: 0x5F8C2E4 Offset: 0x5F8C2E4 VA: 0x5F8C2E4
	public void ResetWeaponSkinToOriginal(uint BDKDICJPFBC) { }

	// RVA: 0x5F8C418 Offset: 0x5F8C418 VA: 0x5F8C418
	public bool OnDebugSetSkinID(uint HLCDGPCGCMB, uint MFAMNCJBDCE) { }

	// RVA: 0x5F8C490 Offset: 0x5F8C490 VA: 0x5F8C490
	public void SocialLobbyRefreshSkyboard() { }

	// RVA: 0x5F8C690 Offset: 0x5F8C690 VA: 0x5F8C690
	public void SocialLobbyUpdateNickName(string GDMBCBNJHBD) { }

	// RVA: 0x5F8C70C Offset: 0x5F8C70C VA: 0x5F8C70C
	public ESocialHall.TitleType get_SocialHallChosenTitleType() { }

	// RVA: 0x5F8C784 Offset: 0x5F8C784 VA: 0x5F8C784
	public void SetSocialHallChosenTitleType(ESocialHall.TitleType JIIIIDJPOCC) { }

	// RVA: 0x5F8C860 Offset: 0x5F8C860 VA: 0x5F8C860
	public void SocialLobbyRefreshBackPackIfVisible() { }

	// RVA: 0x5F8C988 Offset: 0x5F8C988 VA: 0x5F8C988
	public void SocialLobbyRefreshFistWeaponIfDirty() { }

	// RVA: 0x5F8CC8C Offset: 0x5F8CC8C VA: 0x5F8CC8C Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x5F808F0 Offset: 0x5F808F0 VA: 0x5F808F0
	private static void MICBCEKOOEB() { }

	// RVA: 0x5F8D7F8 Offset: 0x5F8D7F8 VA: 0x5F8D7F8
	public void OnLoadoutChanged(uint FJKJAMKECKC) { }

	// RVA: 0x5F8DA5C Offset: 0x5F8DA5C VA: 0x5F8DA5C
	public void OnSyncPresetInfo(ACHPGEIJDNO EAGECFPGCCI) { }

	// RVA: 0x5F8DBBC Offset: 0x5F8DBBC VA: 0x5F8DBBC
	public OKBKFALAHHF GetCurPresetSchema() { }

	// RVA: 0x5F8DD3C Offset: 0x5F8DD3C VA: 0x5F8DD3C
	public void OnPetSkillsChanged(List<PNAEBOAPHMN> AFKOOIEDFAB) { }

	// RVA: 0x5F8DFE0 Offset: 0x5F8DFE0 VA: 0x5F8DFE0
	public void OnPresetChanged(JAGMDLMHBJN EAGECFPGCCI) { }

	// RVA: 0x5F8E2A0 Offset: 0x5F8E2A0 VA: 0x5F8E2A0
	public void OnSkillsChanged(List<BJKNFPOOLED> HDALPMICLIM, IGGCNIFHOLO MKAGLAHMEAL) { }

	// RVA: 0x5F6BB18 Offset: 0x5F6BB18 VA: 0x5F6BB18
	private void CIILLPBCMKM(uint DOFLFJHAKDA, uint NDAIODNPLMB) { }

	// RVA: 0x5F6B9D0 Offset: 0x5F6B9D0 VA: 0x5F6B9D0
	internal void KGONICJMBNL() { }

	// RVA: 0x5F80820 Offset: 0x5F80820 VA: 0x5F80820
	private void KCPGPIDLCOC() { }

	// RVA: 0x5F8FEFC Offset: 0x5F8FEFC VA: 0x5F8FEFC
	public void UpdateWeaponSkinsMapping(List<uint> GAOLOJLOHCI) { }

	// RVA: 0x5F6C064 Offset: 0x5F6C064 VA: 0x5F6C064
	private void GHPMHLBBNJE(uint DHFCAFKFHEG) { }

	// RVA: 0x5F6BEF8 Offset: 0x5F6BEF8 VA: 0x5F6BEF8
	private void BHMPAFFBLJC(uint DOFLFJHAKDA, uint NDAIODNPLMB) { }

	// RVA: 0x5F90264 Offset: 0x5F90264 VA: 0x5F90264 Slot: 249
	public override void LocalStopSquareDancing() { }

	// RVA: 0x5F902D4 Offset: 0x5F902D4 VA: 0x5F902D4
	public uint GetWeaponOriginalSkinID(uint DOFLFJHAKDA) { }

	// RVA: 0x5F90390 Offset: 0x5F90390 VA: 0x5F90390
	public uint GetWeaponPropertySkinID(uint DOFLFJHAKDA) { }

	// RVA: 0x5F90454 Offset: 0x5F90454 VA: 0x5F90454 Slot: 157
	public override uint GetWeaponRelatedFinalShotID() { }

	// RVA: 0x5F904B4 Offset: 0x5F904B4 VA: 0x5F904B4 Slot: 158
	public override uint GetWeaponRelatedPropertySkinID(uint DOFLFJHAKDA) { }

	// RVA: 0x5F90578 Offset: 0x5F90578 VA: 0x5F90578 Slot: 317
	public override void DoEnterGameCache3P() { }

	// RVA: 0x5F90780 Offset: 0x5F90780 VA: 0x5F90780
	public uint GetWeaponBuffSkinID(uint DOFLFJHAKDA) { }

	// RVA: 0x5F90854 Offset: 0x5F90854 VA: 0x5F90854 Slot: 315
	public override void OnResetServerTime() { }

	// RVA: 0x5F90900 Offset: 0x5F90900 VA: 0x5F90900 Slot: 401
	public override bool RequestPlayBooyahSuperEmote(uint BPEFAEBOLAE) { }

	// RVA: 0x5F90A6C Offset: 0x5F90A6C VA: 0x5F90A6C Slot: 402
	public override bool RequestPlaySuperEmote(uint BPEFAEBOLAE) { }

	// RVA: 0x5F90C2C Offset: 0x5F90C2C VA: 0x5F90C2C Slot: 403
	public override bool RequestPlaySuperEmoteInteractiveAnimation(uint BPEFAEBOLAE, Player IFGKCEHGDAA) { }

	// RVA: 0x5F90FF8 Offset: 0x5F90FF8 VA: 0x5F90FF8 Slot: 322
	public override void DoCacheAfterPlayerJoin() { }

	// RVA: 0x5F721A8 Offset: 0x5F721A8 VA: 0x5F721A8
	private bool BHPAMJBIICO() { }

	// RVA: 0x5F913A8 Offset: 0x5F913A8 VA: 0x5F913A8
	private bool MKDOBHPAIFA() { }

	// RVA: 0x5F915B4 Offset: 0x5F915B4 VA: 0x5F915B4
	private bool DALAKMFACGJ() { }

	// RVA: 0x5F7EF74 Offset: 0x5F7EF74 VA: 0x5F7EF74
	internal bool NGEKJMGHAJE(bool NICBHOIDAFM, float JFNNEFJACOK) { }

	// RVA: 0x5F918A0 Offset: 0x5F918A0 VA: 0x5F918A0
	private void HMCFPKKNEDI() { }

	// RVA: 0x5F91908 Offset: 0x5F91908 VA: 0x5F91908
	private void GFBGIEKMDFP(Transform OHGGJPPKJNN) { }

	// RVA: 0x5F91EA4 Offset: 0x5F91EA4 VA: 0x5F91EA4
	private void AFMKABMDODB(Vector3 DDJNJHKNOED, Quaternion PKBAEGBAOEG) { }

	// RVA: 0x5F91A6C Offset: 0x5F91A6C VA: 0x5F91A6C
	private void LCEJPIDDLEI() { }

	// RVA: 0x5F9203C Offset: 0x5F9203C VA: 0x5F9203C
	private void FAAENJLDNHL() { }

	// RVA: 0x5F91B58 Offset: 0x5F91B58 VA: 0x5F91B58
	private void KEEIIPALFGG(Transform OHGGJPPKJNN) { }

	// RVA: 0x5F91FCC Offset: 0x5F91FCC VA: 0x5F91FCC
	private Vector3 EGMEAELOPHE() { }

	// RVA: 0x5F9235C Offset: 0x5F9235C VA: 0x5F9235C
	private Quaternion HBABOBGOLEI() { }

	// RVA: 0x5F7CC40 Offset: 0x5F7CC40 VA: 0x5F7CC40
	internal bool PGLEOMOKNAG() { }

	// RVA: 0x5F9244C Offset: 0x5F9244C VA: 0x5F9244C
	internal void KLPBAGBNGFO() { }

	// RVA: 0x5F7CCB8 Offset: 0x5F7CCB8 VA: 0x5F7CCB8
	internal void IGMBLGKIFLK() { }

	// RVA: 0x5F926AC Offset: 0x5F926AC VA: 0x5F926AC
	private JKLBHBEFFAI KDEKPIJHBEO() { }

	// RVA: 0x5F929EC Offset: 0x5F929EC VA: 0x5F929EC
	private Player EIJNAIHLLMO() { }

	// RVA: 0x5F928D8 Offset: 0x5F928D8 VA: 0x5F928D8
	private void KOAOJJCKDIE(JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5F92518 Offset: 0x5F92518 VA: 0x5F92518
	internal void HHOEODNNFHG() { }

	// RVA: 0x5F81050 Offset: 0x5F81050 VA: 0x5F81050
	internal void DMHDOPJCBOD() { }

	// RVA: 0x5F91D10 Offset: 0x5F91D10 VA: 0x5F91D10
	private void FEEAJHIDPGI(Transform OHGGJPPKJNN, Vector3 NAMFLEDCGNB, Quaternion OKGMOEJNIAC, float JFNNEFJACOK) { }

	// RVA: 0x5F92BD8 Offset: 0x5F92BD8 VA: 0x5F92BD8 Slot: 382
	public override bool get_IsServerAuthorizedPhysXStateSwitchPending() { }

	// RVA: 0x5F92C3C Offset: 0x5F92C3C VA: 0x5F92C3C Slot: 383
	public override bool IsApplyingServerAuthorizedPhysXStateSwitch() { }

	// RVA: 0x5F92CBC Offset: 0x5F92CBC VA: 0x5F92CBC Slot: 386
	public override bool ShouldUseServerAuthorizedPhysXStateSwitch(Player.FMMPPDGAMIJ KJHADHAICOH, Player.FMMPPDGAMIJ LHIINGCGCMI, DNLGMAHPACG MKAGLAHMEAL) { }

	// RVA: 0x5F92EF0 Offset: 0x5F92EF0 VA: 0x5F92EF0 Slot: 387
	public override void RequestOrSwitchPhysXState(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA, DNLGMAHPACG MKAGLAHMEAL) { }

	// RVA: 0x5F9324C Offset: 0x5F9324C VA: 0x5F9324C
	public void SyncServerAuthorizedSwitchPhysXState(COJDDLFFHDC EAGECFPGCCI) { }

	// RVA: 0x5F93D50 Offset: 0x5F93D50 VA: 0x5F93D50
	private void MLBLAAKHBEL(uint FJKGBEJMFIB) { }

	// RVA: 0x5F94144 Offset: 0x5F94144 VA: 0x5F94144
	private void FBGDMDPELGE(Player.FMMPPDGAMIJ FPGDIMNIFLP, JKLBHBEFFAI LIEKPOGBMGH, DNLGMAHPACG MKAGLAHMEAL) { }

	// RVA: 0x5F93FB4 Offset: 0x5F93FB4 VA: 0x5F93FB4
	private bool BOCEFFLNAOA(DNLGMAHPACG MKAGLAHMEAL) { }

	// RVA: 0x5F93A30 Offset: 0x5F93A30 VA: 0x5F93A30
	private void IEFINBHFMFN(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI GEFBNGGJDEA, COJDDLFFHDC EAGECFPGCCI) { }

	// RVA: 0x5F94258 Offset: 0x5F94258 VA: 0x5F94258
	private Vector3 FHFKGOOGAAA(Vector3 NAOCADBBBJP, DNLGMAHPACG MKAGLAHMEAL) { }

	// RVA: 0x5F945D8 Offset: 0x5F945D8 VA: 0x5F945D8
	private Vector3 BJNCPFHLHLN(Vector3 HOBIAEEIOPJ, Vector3 FDEBLAEGOKJ, DNLGMAHPACG MKAGLAHMEAL) { }

	// RVA: 0x5F947A4 Offset: 0x5F947A4 VA: 0x5F947A4
	private bool LMBMBNEDDJC(DNLGMAHPACG MKAGLAHMEAL) { }

	// RVA: 0x5F94814 Offset: 0x5F94814 VA: 0x5F94814 Slot: 384
	protected override void ODDFILGOKAG(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5F949D0 Offset: 0x5F949D0 VA: 0x5F949D0 Slot: 385
	protected override void ELJGELMKLBA(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5F94A54 Offset: 0x5F94A54 VA: 0x5F94A54
	private void JCLGNNJIFGM(Player.FMMPPDGAMIJ MIGJDKNOKIF, JKLBHBEFFAI AECDEACBOPA) { }

	// RVA: 0x5F948BC Offset: 0x5F948BC VA: 0x5F948BC
	private void MHALBLKHELE() { }

	// RVA: 0x5F94E6C Offset: 0x5F94E6C VA: 0x5F94E6C Slot: 388
	public override bool ShouldIgnoreSyncedPhysXState(Player.FMMPPDGAMIJ LADAKFINDGC, JKLBHBEFFAI BCDDPLNEMAF, uint FIGKJOMKBJL) { }

	// RVA: 0x5F9394C Offset: 0x5F9394C VA: 0x5F9394C
	private void NHPLGMACBCK(uint FJKGBEJMFIB) { }

	// RVA: 0x5F934C0 Offset: 0x5F934C0 VA: 0x5F934C0
	private void ANDPEDPHOHA(uint FJKGBEJMFIB) { }

	// RVA: 0x5F93548 Offset: 0x5F93548 VA: 0x5F93548
	private void BOBPICENMIE() { }

	// RVA: 0x5F936B8 Offset: 0x5F936B8 VA: 0x5F936B8
	private void GDPALFLACGJ() { }

	// RVA: 0x5F95270 Offset: 0x5F95270 VA: 0x5F95270 Slot: 389
	protected override void PLEPGAOOFIG() { }

	// RVA: 0x5F952F0 Offset: 0x5F952F0 VA: 0x5F952F0
	private void IBEMGOAGLNO() { }

	// RVA: 0x5F95184 Offset: 0x5F95184 VA: 0x5F95184
	private void NGCCKIJHLLC() { }

	// RVA: 0x5F93860 Offset: 0x5F93860 VA: 0x5F93860
	private void ICHAIMAGNGM() { }

	// RVA: 0x5F953F4 Offset: 0x5F953F4 VA: 0x5F953F4 Slot: 360
	public override void SendEnterAliveJSGhost() { }

	// RVA: 0x5F954F0 Offset: 0x5F954F0 VA: 0x5F954F0 Slot: 361
	public override void SendExitAliveJSGhost() { }

	// RVA: 0x5F955DC Offset: 0x5F955DC VA: 0x5F955DC Slot: 356
	public override void SendEnterDeadJSGhost(KONAPAAGEBE MKAGLAHMEAL = 7) { }

	// RVA: 0x5F956E8 Offset: 0x5F956E8 VA: 0x5F956E8 Slot: 357
	public override void SendExitDeadJSGhost(HMGPJFPFGNN LCDCIBDHDJO) { }

	// RVA: 0x5F958CC Offset: 0x5F958CC VA: 0x5F958CC Slot: 358
	public override void SendJSGhostEncourageBubble(bool HGAKHBIEDCC) { }

	// RVA: 0x5F95ADC Offset: 0x5F95ADC VA: 0x5F95ADC Slot: 359
	public override void SendJSGhostFollowClick() { }

	// RVA: 0x5F95BD8 Offset: 0x5F95BD8 VA: 0x5F95BD8
	public void .ctor() { }

	// RVA: 0x5F95E38 Offset: 0x5F95E38 VA: 0x5F95E38
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x5F96168 Offset: 0x5F96168 VA: 0x5F96168
	private void LABOKOKPEGO() { }

	[CompilerGenerated]
	// RVA: 0x5F96170 Offset: 0x5F96170 VA: 0x5F96170
	private void ENCIGFPMELM() { }

	// RVA: 0x5F9617C Offset: 0x5F9617C VA: 0x5F9617C
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x5F96184 Offset: 0x5F96184 VA: 0x5F96184
	public void <>iFixBaseProxy_SendChangeToGBFootBall() { }

	// RVA: 0x5F9618C Offset: 0x5F9618C VA: 0x5F9618C
	public void <>iFixBaseProxy_SendCancelGBFootBall() { }

	// RVA: 0x5F96194 Offset: 0x5F96194 VA: 0x5F96194
	public bool <>iFixBaseProxy_CIDMLOKMLCP() { }

	// RVA: 0x5F9619C Offset: 0x5F9619C VA: 0x5F9619C
	public bool <>iFixBaseProxy_GJAFMEBFIPA() { }

	// RVA: 0x5F961A4 Offset: 0x5F961A4 VA: 0x5F961A4
	public BaseProfileInfo <>iFixBaseProxy_get_Profile() { }

	// RVA: 0x5F961AC Offset: 0x5F961AC VA: 0x5F961AC
	public bool <>iFixBaseProxy_HaveFlight() { }

	// RVA: 0x5F961B4 Offset: 0x5F961B4 VA: 0x5F961B4
	public BaseProfileInfo <>iFixBaseProxy_PlayerBaseProfile() { }

	// RVA: 0x5F961BC Offset: 0x5F961BC VA: 0x5F961BC
	public void <>iFixBaseProxy_InitProperties(object P0, bool P1) { }

	// RVA: 0x5F961C4 Offset: 0x5F961C4 VA: 0x5F961C4
	public void <>iFixBaseProxy_NLJPAPIANHC() { }

	// RVA: 0x5F961CC Offset: 0x5F961CC VA: 0x5F961CC
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x5F961D4 Offset: 0x5F961D4 VA: 0x5F961D4
	public void <>iFixBaseProxy_RequestStopEmote4Plant() { }

	// RVA: 0x5F961DC Offset: 0x5F961DC VA: 0x5F961DC
	public void <>iFixBaseProxy_RequestPlayEmote4Plant(DJPPHMNBDGN P0, uint P1) { }

	// RVA: 0x5F961E4 Offset: 0x5F961E4 VA: 0x5F961E4
	public void <>iFixBaseProxy_RequestStoreInWareHouse(uint P0) { }

	// RVA: 0x5F961EC Offset: 0x5F961EC VA: 0x5F961EC
	public void <>iFixBaseProxy_RequestStopStoringInWarehouse() { }

	// RVA: 0x5F961F4 Offset: 0x5F961F4 VA: 0x5F961F4
	public void <>iFixBaseProxy_RequestOpenTreasury() { }

	// RVA: 0x5F961FC Offset: 0x5F961FC VA: 0x5F961FC
	public void <>iFixBaseProxy_RequestOpenTimingTreasureBox() { }

	// RVA: 0x5F96204 Offset: 0x5F96204 VA: 0x5F96204
	public void <>iFixBaseProxy_RequestHayrickJump() { }

	// RVA: 0x5F9620C Offset: 0x5F9620C VA: 0x5F9620C
	public void <>iFixBaseProxy_RequestPray4EscortBoss(uint P0) { }

	// RVA: 0x5F96214 Offset: 0x5F96214 VA: 0x5F96214
	public void <>iFixBaseProxy_RequestStopPraying4EscortBoss() { }

	// RVA: 0x5F9621C Offset: 0x5F9621C VA: 0x5F9621C
	public void <>iFixBaseProxy_DoUpdateActionState(EAcationState P0, EPreparationTimerType P1, float P2, object[] P3) { }

	// RVA: 0x5F96224 Offset: 0x5F96224 VA: 0x5F96224
	public bool <>iFixBaseProxy_IsInBlackHoleAbsorb() { }

	// RVA: 0x5F9622C Offset: 0x5F9622C VA: 0x5F9622C
	public bool <>iFixBaseProxy_PBIENEHFMMA(LevelCatapult P0) { }

	// RVA: 0x5F96234 Offset: 0x5F96234 VA: 0x5F96234
	public void <>iFixBaseProxy_CELNHJNHHFF() { }

	// RVA: 0x5F9623C Offset: 0x5F9623C VA: 0x5F9623C
	public void <>iFixBaseProxy_BKJCIMJEHLL() { }

	// RVA: 0x5F96244 Offset: 0x5F96244 VA: 0x5F96244
	public void <>iFixBaseProxy_AAEKMBDNMCA() { }

	// RVA: 0x5F9624C Offset: 0x5F9624C VA: 0x5F9624C
	public void <>iFixBaseProxy_OnWeaponReloadImmediateStarted(float P0, bool P1) { }

	// RVA: 0x5F96254 Offset: 0x5F96254 VA: 0x5F96254
	public void <>iFixBaseProxy_OnWeaponReloadImmediateFinished(bool P0) { }

	// RVA: 0x5F9625C Offset: 0x5F9625C VA: 0x5F9625C
	public void <>iFixBaseProxy_OnWeaponReloadStarted(float P0, bool P1) { }

	// RVA: 0x5F96264 Offset: 0x5F96264 VA: 0x5F96264
	public void <>iFixBaseProxy_OnWeaponReloadFinished(bool P0) { }

	// RVA: 0x5F9626C Offset: 0x5F9626C VA: 0x5F9626C
	public void <>iFixBaseProxy_OnWeaponLift(bool P0) { }

	// RVA: 0x5F96274 Offset: 0x5F96274 VA: 0x5F96274
	public void <>iFixBaseProxy_UpdateAI(float P0, float P1) { }

	// RVA: 0x5F9627C Offset: 0x5F9627C VA: 0x5F9627C
	public void <>iFixBaseProxy_DPEMFKEAHKP() { }

	// RVA: 0x5F96284 Offset: 0x5F96284 VA: 0x5F96284
	public void <>iFixBaseProxy_UpdateBehavior(float P0, float P1) { }

	// RVA: 0x5F9628C Offset: 0x5F9628C VA: 0x5F9628C
	public void <>iFixBaseProxy_COCLCJFAFND() { }

	// RVA: 0x5F96294 Offset: 0x5F96294 VA: 0x5F96294
	public void <>iFixBaseProxy_UpdateKinematics(float P0, float P1) { }

	// RVA: 0x5F9629C Offset: 0x5F9629C VA: 0x5F9629C
	public void <>iFixBaseProxy_OnRecycleClearData() { }

	// RVA: 0x5F962A4 Offset: 0x5F962A4 VA: 0x5F962A4
	public void <>iFixBaseProxy_OnGetOffSeesaw(LevelSeesaw P0) { }

	// RVA: 0x5F962AC Offset: 0x5F962AC VA: 0x5F962AC
	public void <>iFixBaseProxy_OnGetOffChair(LevelChair P0) { }

	// RVA: 0x5F962B4 Offset: 0x5F962B4 VA: 0x5F962B4
	public void <>iFixBaseProxy_OnGetOffLevelSwing(LevelSwing P0) { }

	// RVA: 0x5F962BC Offset: 0x5F962BC VA: 0x5F962BC
	public void <>iFixBaseProxy_OnGetOffVehicle() { }

	// RVA: 0x5F962C4 Offset: 0x5F962C4 VA: 0x5F962C4
	public void <>iFixBaseProxy_OnGetOnVehicle(Vehicle P0) { }

	// RVA: 0x5F962CC Offset: 0x5F962CC VA: 0x5F962CC
	public void <>iFixBaseProxy_OnGetOnFerrisWheel(LevelFerrisWheel P0, byte P1, byte P2) { }

	// RVA: 0x5F962D4 Offset: 0x5F962D4 VA: 0x5F962D4
	public void <>iFixBaseProxy_OnGetOffFerrisWheel(byte P0, byte P1) { }

	// RVA: 0x5F962DC Offset: 0x5F962DC VA: 0x5F962DC
	public void <>iFixBaseProxy_ClientSetOnBoard() { }

	// RVA: 0x5F962E4 Offset: 0x5F962E4 VA: 0x5F962E4
	public int <>iFixBaseProxy_TakeDamage(int P0, HMGPJFPFGNN P1, AIKKFGIADLN P2, int P3, Vector3 P4, Vector3 P5, List<float> P6, EMCCNFPLHJJ P7, uint P8) { }

	// RVA: 0x5F96318 Offset: 0x5F96318 VA: 0x5F96318
	public void <>iFixBaseProxy_TakeHealing(OMGJELFMHJN P0, List<float> P1) { }

	// RVA: 0x5F96320 Offset: 0x5F96320 VA: 0x5F96320
	public void <>iFixBaseProxy_OnWeaponReloadSpeedChanged(float P0) { }

	// RVA: 0x5F96328 Offset: 0x5F96328 VA: 0x5F96328
	public void <>iFixBaseProxy_StartFiring(LLKBKJNHFAO P0) { }

	// RVA: 0x5F96330 Offset: 0x5F96330 VA: 0x5F96330
	public void <>iFixBaseProxy_StartWholeBodyFiring(LLKBKJNHFAO P0) { }

	// RVA: 0x5F96338 Offset: 0x5F96338 VA: 0x5F96338
	public void <>iFixBaseProxy_StartWarmUp(LLKBKJNHFAO P0) { }

	// RVA: 0x5F96340 Offset: 0x5F96340 VA: 0x5F96340
	public void <>iFixBaseProxy_StopCharge(LLKBKJNHFAO P0) { }

	// RVA: 0x5F96348 Offset: 0x5F96348 VA: 0x5F96348
	public void <>iFixBaseProxy_StopFire(LLKBKJNHFAO P0) { }

	// RVA: 0x5F96350 Offset: 0x5F96350 VA: 0x5F96350
	public void <>iFixBaseProxy_SwapWeapon(int P0, bool P1, List<int> P2) { }

	// RVA: 0x5F96358 Offset: 0x5F96358 VA: 0x5F96358
	public void <>iFixBaseProxy_SwapWeapon(PBJFPNMNEIK P0, bool P1) { }

	// RVA: 0x5F96360 Offset: 0x5F96360 VA: 0x5F96360
	public void <>iFixBaseProxy_OnLandFinsish() { }

	// RVA: 0x5F96368 Offset: 0x5F96368 VA: 0x5F96368
	public bool <>iFixBaseProxy_GetSightingState() { }

	// RVA: 0x5F96370 Offset: 0x5F96370 VA: 0x5F96370
	public bool <>iFixBaseProxy_RequestExecuteTarget(HMGPJFPFGNN P0) { }

	// RVA: 0x5F963A4 Offset: 0x5F963A4 VA: 0x5F963A4
	public bool <>iFixBaseProxy_RequestStopExecute() { }

	// RVA: 0x5F963AC Offset: 0x5F963AC VA: 0x5F963AC
	public bool <>iFixBaseProxy_RequestRescureTarget(HMGPJFPFGNN P0) { }

	// RVA: 0x5F963E0 Offset: 0x5F963E0 VA: 0x5F963E0
	public bool <>iFixBaseProxy_RequestRescueAssistTarget(HMGPJFPFGNN P0) { }

	// RVA: 0x5F96414 Offset: 0x5F96414 VA: 0x5F96414
	public bool <>iFixBaseProxy_RequestStopResure() { }

	// RVA: 0x5F9641C Offset: 0x5F9641C VA: 0x5F9641C
	public bool <>iFixBaseProxy_RequestStopAssistingRescure() { }

	// RVA: 0x5F96424 Offset: 0x5F96424 VA: 0x5F96424
	public void <>iFixBaseProxy_Dead(int P0, uint P1, HMGPJFPFGNN P2, bool P3, bool P4, bool P5, bool P6) { }

	// RVA: 0x5F96458 Offset: 0x5F96458 VA: 0x5F96458
	public bool <>iFixBaseProxy_InKnockRevivedSafeTime() { }

	// RVA: 0x5F96460 Offset: 0x5F96460 VA: 0x5F96460
	public bool <>iFixBaseProxy_RequestPlayCustomAnimation() { }

	// RVA: 0x5F96468 Offset: 0x5F96468 VA: 0x5F96468
	public bool <>iFixBaseProxy_RequestUseBattleFlag() { }

	// RVA: 0x5F96470 Offset: 0x5F96470 VA: 0x5F96470
	public bool <>iFixBaseProxy_RequestPlayEmotionAnimation(uint P0, float P1, Action<bool> P2, bool P3, bool P4, bool P5) { }

	// RVA: 0x5F96478 Offset: 0x5F96478 VA: 0x5F96478
	public void <>iFixBaseProxy_ReviveInitMotionState(Vector3 P0, Quaternion P1, Quaternion P2, uint P3) { }

	// RVA: 0x5F96488 Offset: 0x5F96488 VA: 0x5F96488
	public void <>iFixBaseProxy_OnSwitchWeaponSkin(uint P0, uint P1) { }

	// RVA: 0x5F96490 Offset: 0x5F96490 VA: 0x5F96490
	public void <>iFixBaseProxy_LocalStopSquareDancing() { }

	// RVA: 0x5F96498 Offset: 0x5F96498 VA: 0x5F96498
	public uint <>iFixBaseProxy_GetWeaponRelatedFinalShotID() { }

	// RVA: 0x5F964A0 Offset: 0x5F964A0 VA: 0x5F964A0
	public uint <>iFixBaseProxy_GetWeaponRelatedPropertySkinID(uint P0) { }

	// RVA: 0x5F964A8 Offset: 0x5F964A8 VA: 0x5F964A8
	public void <>iFixBaseProxy_DoEnterGameCache3P() { }

	// RVA: 0x5F964B0 Offset: 0x5F964B0 VA: 0x5F964B0
	public void <>iFixBaseProxy_OnResetServerTime() { }

	// RVA: 0x5F964B8 Offset: 0x5F964B8 VA: 0x5F964B8
	public bool <>iFixBaseProxy_RequestPlayBooyahSuperEmote(uint P0) { }

	// RVA: 0x5F964C0 Offset: 0x5F964C0 VA: 0x5F964C0
	public bool <>iFixBaseProxy_RequestPlaySuperEmote(uint P0) { }

	// RVA: 0x5F964C8 Offset: 0x5F964C8 VA: 0x5F964C8
	public bool <>iFixBaseProxy_RequestPlaySuperEmoteInteractiveAnimation(uint P0, Player P1) { }

	// RVA: 0x5F964D0 Offset: 0x5F964D0 VA: 0x5F964D0
	public void <>iFixBaseProxy_DoCacheAfterPlayerJoin() { }

	// RVA: 0x5F964D8 Offset: 0x5F964D8 VA: 0x5F964D8
	public bool <>iFixBaseProxy_get_IsServerAuthorizedPhysXStateSwitchPending() { }

	// RVA: 0x5F964E0 Offset: 0x5F964E0 VA: 0x5F964E0
	public bool <>iFixBaseProxy_IsApplyingServerAuthorizedPhysXStateSwitch() { }

	// RVA: 0x5F964E8 Offset: 0x5F964E8 VA: 0x5F964E8
	public bool <>iFixBaseProxy_ShouldUseServerAuthorizedPhysXStateSwitch(Player.FMMPPDGAMIJ P0, Player.FMMPPDGAMIJ P1, DNLGMAHPACG P2) { }

	// RVA: 0x5F964F0 Offset: 0x5F964F0 VA: 0x5F964F0
	public void <>iFixBaseProxy_RequestOrSwitchPhysXState(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1, DNLGMAHPACG P2) { }

	// RVA: 0x5F964F8 Offset: 0x5F964F8 VA: 0x5F964F8
	public void <>iFixBaseProxy_ODDFILGOKAG(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5F96500 Offset: 0x5F96500 VA: 0x5F96500
	public void <>iFixBaseProxy_ELJGELMKLBA(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1) { }

	// RVA: 0x5F96508 Offset: 0x5F96508 VA: 0x5F96508
	public bool <>iFixBaseProxy_ShouldIgnoreSyncedPhysXState(Player.FMMPPDGAMIJ P0, JKLBHBEFFAI P1, uint P2) { }

	// RVA: 0x5F96510 Offset: 0x5F96510 VA: 0x5F96510
	public void <>iFixBaseProxy_PLEPGAOOFIG() { }

	// RVA: 0x5F96518 Offset: 0x5F96518 VA: 0x5F96518
	public void <>iFixBaseProxy_SendEnterAliveJSGhost() { }

	// RVA: 0x5F96520 Offset: 0x5F96520 VA: 0x5F96520
	public void <>iFixBaseProxy_SendExitAliveJSGhost() { }

	// RVA: 0x5F96528 Offset: 0x5F96528 VA: 0x5F96528
	public void <>iFixBaseProxy_SendEnterDeadJSGhost(KONAPAAGEBE P0) { }

	// RVA: 0x5F96530 Offset: 0x5F96530 VA: 0x5F96530
	public void <>iFixBaseProxy_SendExitDeadJSGhost(HMGPJFPFGNN P0) { }

	// RVA: 0x5F96564 Offset: 0x5F96564 VA: 0x5F96564
	public void <>iFixBaseProxy_SendJSGhostEncourageBubble(bool P0) { }

	// RVA: 0x5F9656C Offset: 0x5F9656C VA: 0x5F9656C
	public void <>iFixBaseProxy_SendJSGhostFollowClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FNIOKOCMLBN : ShadowStateBase // TypeDefIndex: 34655
{

	// Fields
	public Vector3 NKJJDGNCAMB; // 0x24
	public Vector3 ANAIGJIFOAK; // 0x30
	public Quaternion NAOHCOCPGBI; // 0x3C
	public Quaternion EENNOFPPBCF; // 0x4C
	public Quaternion BMBGKBKAGEL; // 0x5C
	public Quaternion ANGAOLADDGK; // 0x6C
	public Player.FMMPPDGAMIJ HHDLLIIBKFA; // 0x7C
	public JKLBHBEFFAI IJICOAMBKOM; // 0x80
	public float OHLCEMNDLCE; // 0x84
	public float HCKGIMLMFFL; // 0x88
	public Vector3 ICHPJPPENFM; // 0x8C
	public uint NCDDKNLPCIA; // 0x98
	public Vector3 AGDENOIDKLC; // 0x9C
	public Vector3 NMMFFPCDEFI; // 0xA8
	public int MJNOJPAJPOM; // 0xB4
	public uint KFEEICGAEGI; // 0xB8

	// Methods

	// RVA: 0x5FA5FD8 Offset: 0x5FA5FD8 VA: 0x5FA5FD8 Slot: 4
	public override void Clear() { }

	// RVA: 0x5FA606C Offset: 0x5FA606C VA: 0x5FA606C
	public void .ctor() { }

	// RVA: 0x5FA6074 Offset: 0x5FA6074 VA: 0x5FA6074
	public void <>iFixBaseProxy_Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum HKAEHILNDEA // TypeDefIndex: 34656
{

	// Fields
	public int value__; // 0x0
	public const PlayerNetwork.HKAEHILNDEA None = 0;
	public const PlayerNetwork.HKAEHILNDEA SpeedUp = 1;
	public const PlayerNetwork.HKAEHILNDEA SpeedDown = 2;
	public const PlayerNetwork.HKAEHILNDEA HealReduce = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 34657
{

	// Fields
	public static readonly PlayerNetwork.<>c <>9; // 0x0
	public static Predicate<OKBKFALAHHF> <>9__312_0; // 0x8

	// Methods

	// RVA: 0x5FA607C Offset: 0x5FA607C VA: 0x5FA607C
	private static void .cctor() { }

	// RVA: 0x5FA60E0 Offset: 0x5FA60E0 VA: 0x5FA60E0
	public void .ctor() { }

	// RVA: 0x5FA60E8 Offset: 0x5FA60E8 VA: 0x5FA60E8
	internal bool GAINDEDLCAO(OKBKFALAHHF DKEBKBBOKPJ) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class BPOLOLMEDCN // TypeDefIndex: 34658
{

	// Fields
	public PlayerNetwork GNOIJAKDDPN; // 0x10
	public uint FJKGBEJMFIB; // 0x18

	// Methods

	// RVA: 0x5FA6100 Offset: 0x5FA6100 VA: 0x5FA6100
	public void .ctor() { }

	// RVA: 0x5FA6108 Offset: 0x5FA6108 VA: 0x5FA6108
	internal void CKLNFFFNLHP() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class AGFONNCBDKE // TypeDefIndex: 34659
{

	// Fields
	public PlayerNetwork GNOIJAKDDPN; // 0x10
	public Player.FMMPPDGAMIJ FPGDIMNIFLP; // 0x18
	public JKLBHBEFFAI LIEKPOGBMGH; // 0x1C
	public DNLGMAHPACG MKAGLAHMEAL; // 0x20

	// Methods

	// RVA: 0x5FA6130 Offset: 0x5FA6130 VA: 0x5FA6130
	public void .ctor() { }

	// RVA: 0x5FA6138 Offset: 0x5FA6138 VA: 0x5FA6138
	internal void LMIFNBAIOOC() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class CPPGMLAPMGL // TypeDefIndex: 34660
{

	// Fields
	public PlayerNetwork GNOIJAKDDPN; // 0x10
	public CNGBEKHLPLE EAGECFPGCCI; // 0x18

	// Methods

	// RVA: 0x5FA6164 Offset: 0x5FA6164 VA: 0x5FA6164
	public void .ctor() { }

	// RVA: 0x5FA616C Offset: 0x5FA616C VA: 0x5FA616C
	internal void OEEKGAGLDJK(bool IMAAJFMLAEK) { }
}
