// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal abstract class GNFCCFLANDF : MatchGame, ISessionHanlder // TypeDefIndex: 36487
{

	// Fields
	[CompilerGenerated]
	private static ulong <COGIACPPAGP>k__BackingField; // 0x0
	private static readonly Dictionary<uint, string> LLEMBDFDPMA; // 0x8
	protected long FJLKJNAJKIM; // 0x278
	[CompilerGenerated]
	private static byte[] <POBJIKNMOJN>k__BackingField; // 0x10
	[CompilerGenerated]
	private static HMACSHA256 <IKHJHCENABM>k__BackingField; // 0x18
	[CompilerGenerated]
	private float <HCJLDGADJHK>k__BackingField; // 0x280
	protected static readonly Vector3 JMPCMGDKHCE; // 0x20
	protected static readonly Vector3 KGGFGLNIENI; // 0x2C
	protected GameObject HFOCPAHJCMK; // 0x288
	protected ITransformNode FBOIDEIPCDM; // 0x290
	protected Transform OBFKKFPIMNJ; // 0x298
	protected float BFHGJEFAHMJ; // 0x2A0
	private float KJDAFFAKKDE; // 0x2A4
	private float DAGNHJKAABF; // 0x2A8
	private const float NMKMLFGDHEN = 1;
	private const float INFLLLKDHAL = 1;
	public uint CAAANFBEBHJ; // 0x2AC
	public ulong HIJILIGHJBA; // 0x2B0
	protected ulong ILPEIBICDLC; // 0x2B8
	public uint HJGNCIPPFDD; // 0x2C0
	public uint ODKDIOJKLIL; // 0x2C4
	public float CDJGBAJNGFI; // 0x2C8
	private uint DLCOLPJKCCK; // 0x2CC
	protected PJABDPFHLKA JCJEPAELLHD; // 0x2D0
	private GGDEDFFNGLK MDFGBDALHPK; // 0x2D8
	protected JNCGGDGBMHP JPGCGLHFBDL; // 0x2E0
	protected HKABCCFINIC LFNPDHGPCKN; // 0x2E8
	protected CMILJNEIBAM IEGDBODHIMA; // 0x2F0
	protected HBGHIEHJOCA IEPBDOJCJPC; // 0x2F8
	protected AFDNBPBJHOH EHDEJMMIMCG; // 0x300
	protected JDILGDIMKKH PKAICDJEIFD; // 0x308
	[CompilerGenerated]
	private BHJGCMGBBGL <KIMMLGABIKL>k__BackingField; // 0x310
	protected float NBBMKEFGDGC; // 0x318
	protected HMGPJFPFGNN FDFCIKMKEDC; // 0x320
	protected List<HMGPJFPFGNN> OGCPNBKOEHH; // 0x338
	protected List<HMGPJFPFGNN> FNOEMJABHPJ; // 0x340
	protected float IKMPCDNNIEM; // 0x348
	protected float ACADLHIJHIG; // 0x34C
	protected float DJNKNCEDMNG; // 0x350
	protected int KMPDJBKMDIP; // 0x354
	private Dictionary<HMGPJFPFGNN, byte> HFPBMLKIDNL; // 0x358
	public const byte JNDENLJPNIN = 255;
	private bool KNEMJEKBPLH; // 0x360
	private static CSVAsyncDataMap<uint, InGameShaderWarmupConfig> PCIFBHFIGHD; // 0x38
	private readonly IAOODJCMIAB FDJBKBPIEIC; // 0x368
	private BAMGAHIEBGF BIJMICAPGCO; // 0x370
	private bool AOFMLDFEOLE; // 0x378
	private DDDGAPMMKCL EIHHMJMMGIA; // 0x380
	private DDDGAPMMKCL BDKLNOJLBAN; // 0x388
	public UGCRunnerManager LDFAHHOIJED; // 0x390
	protected bool OJMJLBAHHNI; // 0x398
	private BDNAONOPNJP OLICNDPDHBP; // 0x3A0
	private Stack<IEnumerator> CCALINEPKJJ; // 0x3A8
	private FTimer NNPLMALNHOG; // 0x3B0
	private IEnumerator EPHHEENKEPD; // 0x3B8
	private MNBLCHLOMCJ IGHMCHPJFGN; // 0x3C0
	private GCHBFGDHICL CNNICIEIFIH; // 0x3C8
	private uint IJPLCMKEDDO; // 0x3D0
	private FTimer LDMOFDENPCA; // 0x3D8
	private static List.Enumerator<int> HBBGBPMCGPJ; // 0x40
	private byte[] HOEPKIENOJC; // 0x3E0
	private string KJGNEJNGOOI; // 0x3E8
	private byte[] JIPJIDAMFMM; // 0x3F0
	private ulong OGDJCEJDCHG; // 0x3F8
	private static GNFCCFLANDF.KDMLBOHHJDB[] CGNJBKGEAAC; // 0x58
	private KEDKIJEOFDE PIHAOPJGJLL; // 0x400
	private float MOMICOFDGJN; // 0x408

	// Properties
	public static ulong AJANBFFBGEE { get; set; }
	public static byte[] NCKJBBGKDPK { get; set; }
	public static HMACSHA256 FLGDEEMCGFK { get; set; }
	public float EBLAJEEFGNK { get; set; }
	public PJABDPFHLKA DOKMAFKBALI { get; }
	public GGDEDFFNGLK DJMEKNGDNJD { get; }
	public JNCGGDGBMHP NDEHBKCGMBE { get; }
	public HKABCCFINIC HKABCCFINIC { get; }
	public CMILJNEIBAM CMILJNEIBAM { get; }
	public HBGHIEHJOCA HBGHIEHJOCA { get; }
	public AFDNBPBJHOH AFDNBPBJHOH { get; }
	public JDILGDIMKKH JDILGDIMKKH { get; }
	public BHJGCMGBBGL BHJGCMGBBGL { get; set; }
	public DDDGAPMMKCL DDDGAPMMKCL { get; }
	public UGCRunnerManager BHDOMPPOEEE { get; }
	public bool EFAIHJKGNJO { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x677F6C4 Offset: 0x677F6C4 VA: 0x677F6C4
	public static ulong GECHHNMNMKI() { }

	[CompilerGenerated]
	// RVA: 0x677F740 Offset: 0x677F740 VA: 0x677F740
	private static void BJPACPAFIMM(ulong JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x677F7CC Offset: 0x677F7CC VA: 0x677F7CC
	public static byte[] GACBFFMFBME() { }

	[CompilerGenerated]
	// RVA: 0x677F848 Offset: 0x677F848 VA: 0x677F848
	private static void MLEKIBLBJMI(byte[] JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x677F8B4 Offset: 0x677F8B4 VA: 0x677F8B4
	public static HMACSHA256 OLFOCFALEFL() { }

	[CompilerGenerated]
	// RVA: 0x677F930 Offset: 0x677F930 VA: 0x677F930
	private static void JODNJBCLOLD(HMACSHA256 JMBIHKHIHFF) { }

	// RVA: 0x677F99C Offset: 0x677F99C VA: 0x677F99C Slot: 49
	public override void OnMatchStart() { }

	[CompilerGenerated]
	// RVA: 0x677FB90 Offset: 0x677FB90 VA: 0x677FB90
	public float BICBEHNENJD() { }

	[CompilerGenerated]
	// RVA: 0x677FB98 Offset: 0x677FB98 VA: 0x677FB98
	public void JGFJEPIAEFL(float JMBIHKHIHFF) { }

	// RVA: 0x677FBA0 Offset: 0x677FBA0 VA: 0x677FBA0
	public PJABDPFHLKA JEJHKOPINPA() { }

	// RVA: 0x677FBF8 Offset: 0x677FBF8 VA: 0x677FBF8
	public GGDEDFFNGLK HHMDMPAEHHH() { }

	// RVA: 0x677FC50 Offset: 0x677FC50 VA: 0x677FC50
	public JNCGGDGBMHP GAPCGFKKFNK() { }

	// RVA: 0x677FCA8 Offset: 0x677FCA8 VA: 0x677FCA8
	public HKABCCFINIC CNCBAMOEBHD() { }

	// RVA: 0x677FD00 Offset: 0x677FD00 VA: 0x677FD00
	public CMILJNEIBAM ICAJGLPHCBF() { }

	// RVA: 0x677FD58 Offset: 0x677FD58 VA: 0x677FD58
	public HBGHIEHJOCA MEIEEKKCLAK() { }

	// RVA: 0x677FDB0 Offset: 0x677FDB0 VA: 0x677FDB0
	public AFDNBPBJHOH OICHPFPMCFJ() { }

	// RVA: 0x677FE08 Offset: 0x677FE08 VA: 0x677FE08
	public JDILGDIMKKH KPLAEIEBPCI() { }

	[CompilerGenerated]
	// RVA: 0x677FE60 Offset: 0x677FE60 VA: 0x677FE60
	public BHJGCMGBBGL GJAAOGACFKG() { }

	[CompilerGenerated]
	// RVA: 0x677FE68 Offset: 0x677FE68 VA: 0x677FE68
	private void EEJFKGIHPOC(BHJGCMGBBGL JMBIHKHIHFF) { }

	// RVA: 0x677FE74 Offset: 0x677FE74 VA: 0x677FE74
	public DDDGAPMMKCL HHKDDBBNOIM() { }

	// RVA: 0x677FECC Offset: 0x677FECC VA: 0x677FECC
	public DDDGAPMMKCL IKPIBGCCEGK() { }

	// RVA: 0x677FF90 Offset: 0x677FF90 VA: 0x677FF90
	public byte OKKGOFFDDKH(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x6780078 Offset: 0x6780078 VA: 0x6780078
	public void JJEMAPLLMHN(HMGPJFPFGNN FOJGBPIKPAM, byte BKOMAONGAAD) { }

	// RVA: 0x67801D4 Offset: 0x67801D4 VA: 0x67801D4 Slot: 71
	public override bool IsOnlineGame() { }

	// RVA: 0x6780234 Offset: 0x6780234 VA: 0x6780234 Slot: 122
	protected virtual bool ALJKMEDMIFF() { }

	// RVA: 0x6780288 Offset: 0x6780288 VA: 0x6780288 Slot: 123
	protected virtual void IKEDFAFBEFJ() { }

	// RVA: 0x67802DC Offset: 0x67802DC VA: 0x67802DC Slot: 124
	protected virtual bool AGCAPNIOKHE() { }

	// RVA: 0x6780334 Offset: 0x6780334 VA: 0x6780334 Slot: 125
	protected virtual void JAAIJICNKKG(BGOMACJHNAG MKAGLAHMEAL) { }

	// RVA: 0x6780390 Offset: 0x6780390 VA: 0x6780390 Slot: 30
	public override LoadingProcess[] GetLoadingProcesses() { }

	// RVA: 0x678054C Offset: 0x678054C VA: 0x678054C Slot: 31
	public override bool IsOptWaitGameInitAfterLoadScene() { }

	// RVA: 0x678048C Offset: 0x678048C VA: 0x678048C
	public JOMGMEEDHPP LDHKKGBDPPG() { }

	// RVA: 0x6780678 Offset: 0x6780678 VA: 0x6780678
	public MatchGameClient DNJBDNGHLFP() { }

	// RVA: 0x678076C Offset: 0x678076C VA: 0x678076C Slot: 126
	public UGCRunnerManager MPDDHPPPFNF() { }

	// RVA: 0x67807C4 Offset: 0x67807C4 VA: 0x67807C4 Slot: 127
	public bool PPHLPGFFCNJ(UIModelUGCResourceSelect.ETableType MJKEPMFBFJF, string BPKHAGEHPGH) { }

	// RVA: 0x6780840 Offset: 0x6780840 VA: 0x6780840 Slot: 32
	public override void OnLoadingFailed(int BGLKKDDANNK) { }

	// RVA: 0x6780BAC Offset: 0x6780BAC VA: 0x6780BAC Slot: 33
	public override void OnLoadingSceneFailed() { }

	// RVA: 0x6780EAC Offset: 0x6780EAC VA: 0x6780EAC
	private void LMEKGMFIBPF() { }

	// RVA: 0x67811C8 Offset: 0x67811C8 VA: 0x67811C8 Slot: 9
	protected override void OnAwake() { }

	// RVA: 0x67815F4 Offset: 0x67815F4 VA: 0x67815F4 Slot: 10
	protected override void OnSceneLoaded() { }

	// RVA: 0x67839FC Offset: 0x67839FC VA: 0x67839FC
	private void GEHOGKNFEFL() { }

	// RVA: 0x6783B2C Offset: 0x6783B2C VA: 0x6783B2C
	private void CMBEGKAAFAF() { }

	// RVA: 0x6783BA4 Offset: 0x6783BA4 VA: 0x6783BA4
	private void MKICIKIKJIN() { }

	// RVA: 0x6783CAC Offset: 0x6783CAC VA: 0x6783CAC
	private void MMGCBLIFHCO(uint MGLNGCPFCNP) { }

	// RVA: 0x6783D38 Offset: 0x6783D38 VA: 0x6783D38
	private void CBGNCAECFLC() { }

	// RVA: 0x6783DBC Offset: 0x6783DBC VA: 0x6783DBC
	public void JPLHHMCOBKG() { }

	// RVA: 0x6783370 Offset: 0x6783370 VA: 0x6783370
	protected void MDFLMIJOINE() { }

	// RVA: 0x6783EA4 Offset: 0x6783EA4 VA: 0x6783EA4
	protected void CDFIODEIMIJ(ResourceID BPKHAGEHPGH, ref string[] FMKDDIPMHLE) { }

	// RVA: 0x6784190 Offset: 0x6784190 VA: 0x6784190 Slot: 7
	public override bool NeedPreloadBeforeLoadScene() { }

	// RVA: 0x67841EC Offset: 0x67841EC VA: 0x67841EC Slot: 11
	protected override void OnPreloadLoaded() { }

	// RVA: 0x6784740 Offset: 0x6784740 VA: 0x6784740
	private void LEBIGNKPKDI() { }

	// RVA: 0x67847E8 Offset: 0x67847E8 VA: 0x67847E8 Slot: 12
	protected override void AfterPreloadLoaded() { }

	// RVA: 0x67849C0 Offset: 0x67849C0 VA: 0x67849C0
	public bool BBKCGAONJDM() { }

	// RVA: 0x6784A20 Offset: 0x6784A20 VA: 0x6784A20 Slot: 128
	protected virtual void IMDKPAJILFL() { }

	// RVA: 0x678451C Offset: 0x678451C VA: 0x678451C
	protected void JIEEMGGDPMN() { }

	// RVA: 0x6784B1C Offset: 0x6784B1C VA: 0x6784B1C
	public void EJKNAEOIKPL(HMGPJFPFGNN MLEMDLEGAFG, AvatarManager.GPLKFKCPKLO BJLEBIHMEJD, bool FGODNMGHLAO) { }

	// RVA: 0x6784BE8 Offset: 0x6784BE8 VA: 0x6784BE8
	protected void IDGDFIOIKCA() { }

	// RVA: 0x6784C54 Offset: 0x6784C54 VA: 0x6784C54 Slot: 5
	public override uint GetPreloadCountPerFrame() { }

	// RVA: 0x6784D08 Offset: 0x6784D08 VA: 0x6784D08 Slot: 119
	public void OnPingSent(int EKCHDDIMMDP) { }

	// RVA: 0x6784E48 Offset: 0x6784E48 VA: 0x6784E48
	public int CAACKOGLFEG() { }

	// RVA: 0x6784EAC Offset: 0x6784EAC VA: 0x6784EAC Slot: 120
	public void OnPingReceiveTimeout() { }

	// RVA: 0x6784F2C Offset: 0x6784F2C VA: 0x6784F2C Slot: 121
	public void OnReconnect() { }

	// RVA: 0x6785138 Offset: 0x6785138 VA: 0x6785138 Slot: 117
	public void OnConnected(bool CNHKMMFNBJG) { }

	// RVA: 0x67852C4 Offset: 0x67852C4 VA: 0x67852C4 Slot: 118
	public void OnDisconnected(DisconnectedReason MKAGLAHMEAL) { }

	// RVA: 0x6785BB4 Offset: 0x6785BB4 VA: 0x6785BB4
	public bool PDJNMMJBCAI(DisconnectedReason MKAGLAHMEAL) { }

	// RVA: 0x6785CD8 Offset: 0x6785CD8 VA: 0x6785CD8 Slot: 129
	protected virtual void MGMNPBIHPGN(uint ALBFJIPIBEF) { }

	// RVA: 0x6785D34 Offset: 0x6785D34 VA: 0x6785D34 Slot: 116
	public override void AfterJoinMatchFinish() { }

	// RVA: 0x6786B80 Offset: 0x6786B80 VA: 0x6786B80
	private void KNFBJNMACBF() { }

	// RVA: 0x6786E00 Offset: 0x6786E00 VA: 0x6786E00 Slot: 130
	protected virtual void ACEDOEIPPCE() { }

	// RVA: 0x67881D4 Offset: 0x67881D4 VA: 0x67881D4
	private static void AHBEPIOGAAE() { }

	// RVA: 0x67883FC Offset: 0x67883FC VA: 0x67883FC
	private bool FBMOANDPKPK(InGameShaderWarmupConfig DLIDOJEJMMC) { }

	// RVA: 0x6787DB4 Offset: 0x6787DB4 VA: 0x6787DB4
	private void ENFJDGLDNHK() { }

	[IteratorStateMachine]
	// RVA: 0x6788774 Offset: 0x6788774 VA: 0x6788774
	public IEnumerator GDMNADONCBE() { }

	// RVA: 0x6788848 Offset: 0x6788848 VA: 0x6788848
	private void GBEHGKKIKEO(JoinMatchContext HKMMKMOFEBN) { }

	// RVA: 0x6788A68 Offset: 0x6788A68 VA: 0x6788A68
	private void CFBIEOJAJNP() { }

	[IteratorStateMachine]
	// RVA: 0x6788B3C Offset: 0x6788B3C VA: 0x6788B3C
	private IEnumerator NPBHBAMMJAC() { }

	// RVA: 0x6788C10 Offset: 0x6788C10 VA: 0x6788C10
	private void PKDHGCBLEKD() { }

	// RVA: 0x6789138 Offset: 0x6789138 VA: 0x6789138
	protected void EGLLPEPCAIO() { }

	// RVA: 0x6789220 Offset: 0x6789220 VA: 0x6789220
	private void PMNMOBNDHGG() { }

	// RVA: 0x67892B4 Offset: 0x67892B4 VA: 0x67892B4
	private void FJCMBGJKOHA() { }

	// RVA: 0x67893D4 Offset: 0x67893D4 VA: 0x67893D4
	private void FAMDFHDNJFG() { }

	// RVA: 0x6789484 Offset: 0x6789484 VA: 0x6789484
	private void MCAFANNGKLH() { }

	// RVA: 0x6789828 Offset: 0x6789828 VA: 0x6789828
	private void AGOOAKAPJDJ() { }

	// RVA: 0x6789B40 Offset: 0x6789B40 VA: 0x6789B40
	private void NIEMOIJLGBL() { }

	// RVA: 0x6789C90 Offset: 0x6789C90 VA: 0x6789C90
	private void GAFICOPKMNC() { }

	// RVA: 0x6789EA8 Offset: 0x6789EA8 VA: 0x6789EA8
	private void KCMPDAOGLPH() { }

	// RVA: 0x678A0C0 Offset: 0x678A0C0 VA: 0x678A0C0
	private void EGOHLOFJPKI() { }

	// RVA: 0x678A244 Offset: 0x678A244 VA: 0x678A244
	private void KHDFDCOAFIK() { }

	[IDTag(1)]
	// RVA: 0x678A45C Offset: 0x678A45C VA: 0x678A45C
	private void DLADDPFADHM() { }

	// RVA: 0x678A5AC Offset: 0x678A5AC VA: 0x678A5AC
	private void PCAMCEFNHOH() { }

	// RVA: 0x6789AC4 Offset: 0x6789AC4 VA: 0x6789AC4
	private void CALGNKDKGFK() { }

	// RVA: 0x678A6D8 Offset: 0x678A6D8 VA: 0x678A6D8
	private void DIAIKDHFANC() { }

	// RVA: 0x678A764 Offset: 0x678A764 VA: 0x678A764 Slot: 16
	protected override void OnInputUpdate() { }

	// RVA: 0x678A7E4 Offset: 0x678A7E4 VA: 0x678A7E4 Slot: 15
	protected override void OnUpdate() { }

	// RVA: 0x678AA78 Offset: 0x678AA78 VA: 0x678AA78
	private void BICKKOPFENE() { }

	// RVA: 0x678AE0C Offset: 0x678AE0C VA: 0x678AE0C Slot: 17
	protected override void OnFixedUpdate() { }

	// RVA: 0x6789668 Offset: 0x6789668 VA: 0x6789668
	public void CDLGFGBJPBA(bool NKJBGGDEANL) { }

	// RVA: 0x6789360 Offset: 0x6789360 VA: 0x6789360
	public void HPEDGALKJGM(bool NKJBGGDEANL) { }

	// RVA: 0x67896D4 Offset: 0x67896D4 VA: 0x67896D4
	public void FLLJCFEOKBC(bool NKJBGGDEANL) { }

	[IDTag(0)]
	// RVA: 0x6789740 Offset: 0x6789740 VA: 0x6789740
	public void DLADDPFADHM(bool NKJBGGDEANL) { }

	// RVA: 0x67897AC Offset: 0x67897AC VA: 0x67897AC
	public void DFMOLMMODPI(uint INNJKHJNABL) { }

	// RVA: 0x678AF38 Offset: 0x678AF38 VA: 0x678AF38 Slot: 19
	protected override void OnNetworkFixedUpdate() { }

	// RVA: 0x678B030 Offset: 0x678B030 VA: 0x678B030 Slot: 131
	protected virtual bool KLPOAGOMGHK() { }

	// RVA: 0x678B090 Offset: 0x678B090 VA: 0x678B090 Slot: 14
	protected override void OnDestroy() { }

	// RVA: 0x678B8F0 Offset: 0x678B8F0 VA: 0x678B8F0 Slot: 66
	protected override void OnInitWithInGameReload() { }

	// RVA: 0x678BB40 Offset: 0x678BB40 VA: 0x678BB40 Slot: 67
	protected override void OnUnInitWithInGameReload() { }

	// RVA: 0x678BCC0 Offset: 0x678BCC0 VA: 0x678BCC0 Slot: 34
	public override int GetGameType() { }

	// RVA: 0x678BD20 Offset: 0x678BD20 VA: 0x678BD20
	public HBGHIEHJOCA PFEDOLAICKF() { }

	// RVA: 0x678BDDC Offset: 0x678BDDC VA: 0x678BDDC
	public void HGLPAFHKKCE(PJBHIJGLMPI EAGECFPGCCI) { }

	// RVA: 0x678BEC4 Offset: 0x678BEC4 VA: 0x678BEC4
	private void CFLADGGJIEK() { }

	// RVA: 0x678C0E0 Offset: 0x678C0E0 VA: 0x678C0E0
	public void HCODKFEDDFM(NOBPBDCDBIP OBIPOJJOKKJ) { }

	// RVA: 0x678C1DC Offset: 0x678C1DC VA: 0x678C1DC
	public void HEMONEFNDPK(DJBOKBHCPDF DHOAGPPIFPJ) { }

	[IDTag(1)]
	// RVA: 0x678C56C Offset: 0x678C56C VA: 0x678C56C
	public void ICJPNJNNJLG(DAJNELNNIKN EAGECFPGCCI) { }

	[IDTag(0)]
	// RVA: 0x678C788 Offset: 0x678C788 VA: 0x678C788
	public void ICJPNJNNJLG(uint MFMBDFPIHMH) { }

	// RVA: 0x678C7F8 Offset: 0x678C7F8 VA: 0x678C7F8
	public void GNANLNFOKCP() { }

	// RVA: 0x678C910 Offset: 0x678C910 VA: 0x678C910
	public float LHDFKKMFEHG() { }

	// RVA: 0x678C988 Offset: 0x678C988 VA: 0x678C988
	public float NEBKEEAEPDI() { }

	// RVA: 0x678CA08 Offset: 0x678CA08 VA: 0x678CA08
	public uint MNAJPNKAFBI() { }

	// RVA: 0x678CA78 Offset: 0x678CA78 VA: 0x678CA78
	protected ResourceID[] HABEKEFONJE() { }

	// RVA: 0x678CBA4 Offset: 0x678CBA4 VA: 0x678CBA4 Slot: 27
	public override ResourceID[] GetAudioPreloadResourceID() { }

	// RVA: 0x678CD94 Offset: 0x678CD94 VA: 0x678CD94
	private void IPADLLEPMHF(List<int> DHOAGPPIFPJ, ref List<int> NMIDIEOBGPJ) { }

	// RVA: 0x678CFB0 Offset: 0x678CFB0 VA: 0x678CFB0 Slot: 29
	public override List<int> GetPreloadUmaResource() { }

	[IteratorStateMachine]
	// RVA: 0x678D2F8 Offset: 0x678D2F8 VA: 0x678D2F8 Slot: 28
	public override IEnumerator PreloadUmas() { }

	// RVA: 0x678D3AC Offset: 0x678D3AC VA: 0x678D3AC Slot: 132
	protected virtual OLGMJNGPMAA JHEONHJDMGD() { }

	// RVA: 0x678D404 Offset: 0x678D404 VA: 0x678D404
	private bool NEFBKMBHOJE() { }

	// RVA: 0x678D564 Offset: 0x678D564 VA: 0x678D564
	private void LHOAPELGKKN(OLGMJNGPMAA BDIFJBPKFKH) { }

	// RVA: 0x678D650 Offset: 0x678D650 VA: 0x678D650
	private void BMPJEFFGFFE() { }

	// RVA: 0x678D7BC Offset: 0x678D7BC VA: 0x678D7BC
	private List<byte> LAMFALDJCMF() { }

	// RVA: 0x678DAEC Offset: 0x678DAEC VA: 0x678DAEC
	protected List<BBGEGKNLLII> NCAGJBDIHMJ() { }

	// RVA: 0x678DCE0 Offset: 0x678DCE0 VA: 0x678DCE0 Slot: 133
	protected virtual bool FCFNCBAKODK(DisconnectedReason MKAGLAHMEAL) { }

	// RVA: 0x678DD58 Offset: 0x678DD58 VA: 0x678DD58
	private void LOCBCEIPJNF() { }

	// RVA: 0x6782CAC Offset: 0x6782CAC VA: 0x6782CAC
	protected void LGJHIBHONKE() { }

	// RVA: 0x678DF14 Offset: 0x678DF14 VA: 0x678DF14
	protected void JOABFCJJAHB() { }

	// RVA: 0x678E1E0 Offset: 0x678E1E0 VA: 0x678E1E0
	protected void AOPNNPBLAFE(BKEEEFEJPMM MKAGLAHMEAL) { }

	// RVA: 0x678E2A4 Offset: 0x678E2A4 VA: 0x678E2A4
	public void POJBHNEMPPO(BKEEEFEJPMM MKAGLAHMEAL) { }

	// RVA: 0x678E57C Offset: 0x678E57C VA: 0x678E57C
	public void AFIIHCIKGBN() { }

	// RVA: 0x678E6E8 Offset: 0x678E6E8 VA: 0x678E6E8 Slot: 46
	public override void PauseGame(bool LMMICKKKMFH) { }

	// RVA: 0x678EAE0 Offset: 0x678EAE0 VA: 0x678EAE0 Slot: 47
	public override bool IsGamePaused() { }

	// RVA: 0x677BC64 Offset: 0x677BC64 VA: 0x677BC64 Slot: 114
	public override bool CanActiveSkillTakeEffect(HMGPJFPFGNN FOJGBPIKPAM, OOADMBAGAPO CMGOKALODDA, out string NGJBMPCPOEN) { }

	// RVA: 0x678EB40 Offset: 0x678EB40 VA: 0x678EB40 Slot: 134
	public virtual bool LBBIEJAOKNB() { }

	// RVA: 0x678EB94 Offset: 0x678EB94 VA: 0x678EB94 Slot: 135
	public virtual bool KDMLKKOEPAI() { }

	// RVA: 0x678EBE8 Offset: 0x678EBE8 VA: 0x678EBE8
	public bool BKHPEOCCOAP(ulong DAIHBNJBKAA) { }

	// RVA: 0x677E09C Offset: 0x677E09C VA: 0x677E09C Slot: 91
	public override Player CreatePlayer(Transform DNJDEBJMCGP, ulong DAIHBNJBKAA, ulong PEHKEMDHFLE, HMGPJFPFGNN FOJGBPIKPAM, bool PGEGJPOPKGE = false, object MHOINGDMEHF) { }

	// RVA: 0x678ECF4 Offset: 0x678ECF4 VA: 0x678ECF4
	protected ushort KGGGAIPJLEC() { }

	// RVA: 0x6783688 Offset: 0x6783688 VA: 0x6783688
	private void LFGPHHEGPIL() { }

	// RVA: 0x678EDA8 Offset: 0x678EDA8 VA: 0x678EDA8 Slot: 136
	protected virtual void OOOMKHGACEM() { }

	// RVA: 0x678EFEC Offset: 0x678EFEC VA: 0x678EFEC Slot: 52
	public override void OnLoadingMaskClosed() { }

	// RVA: 0x678F0DC Offset: 0x678F0DC VA: 0x678F0DC Slot: 137
	protected virtual MPKABAPEAHG CPLPGMJFMMD() { }

	// RVA: 0x678F134 Offset: 0x678F134 VA: 0x678F134
	protected void PCEEOLAALEB() { }

	// RVA: 0x678F1C8 Offset: 0x678F1C8 VA: 0x678F1C8
	protected void FGKDODOGDAD() { }

	// RVA: 0x679021C Offset: 0x679021C VA: 0x679021C
	protected void CKOMPCLKEOP() { }

	// RVA: 0x678FF70 Offset: 0x678FF70 VA: 0x678FF70
	protected float LFAPBBIFGBG(HMGPJFPFGNN LFAPFFBCNIB) { }

	// RVA: 0x67902E8 Offset: 0x67902E8 VA: 0x67902E8 Slot: 138
	public virtual void BPFNONBAPGJ() { }

	// RVA: 0x679039C Offset: 0x679039C VA: 0x679039C
	public void CJBHMNMKKII() { }

	// RVA: 0x6790460 Offset: 0x6790460 VA: 0x6790460 Slot: 139
	protected virtual void LOJNKOONIKK(uint OFJEOKKKENL) { }

	// RVA: 0x67904BC Offset: 0x67904BC VA: 0x67904BC Slot: 113
	public override KEDKIJEOFDE CurrentLvlAbilityModule() { }

	// RVA: 0x679051C Offset: 0x679051C VA: 0x679051C Slot: 140
	protected virtual void DBPEIFGKGCB() { }

	// RVA: 0x6790608 Offset: 0x6790608 VA: 0x6790608 Slot: 115
	public override float ReconnectTime() { }

	// RVA: 0x678B820 Offset: 0x678B820 VA: 0x678B820
	protected bool IEPFAKHCHLK() { }

	// RVA: 0x6790668 Offset: 0x6790668 VA: 0x6790668 Slot: 141
	public virtual void IIIBGFMILNA() { }

	// RVA: 0x67906BC Offset: 0x67906BC VA: 0x67906BC Slot: 142
	public virtual void KFIIGJIMIDF() { }

	// RVA: 0x6790B1C Offset: 0x6790B1C VA: 0x6790B1C Slot: 143
	public virtual void AKEEOAKLIOL() { }

	// RVA: 0x6790DB4 Offset: 0x6790DB4 VA: 0x6790DB4 Slot: 144
	public virtual bool HEGGNGBCDEA() { }

	// RVA: 0x67825C0 Offset: 0x67825C0 VA: 0x67825C0
	private void DGJJAGFPBKK(string KGGHHOECCCM, uint HEJIAHCGOML, uint GHHIDLILFAJ) { }

	// RVA: 0x6790E08 Offset: 0x6790E08 VA: 0x6790E08
	protected void .ctor() { }

	// RVA: 0x6791050 Offset: 0x6791050 VA: 0x6791050
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x679149C Offset: 0x679149C VA: 0x679149C
	private void PDOLOGGMNHI(uint COAEPCNOMMO, bool PACALFLMOPP, Object ICEAKIFOLBB) { }

	// RVA: 0x67914D0 Offset: 0x67914D0 VA: 0x67914D0
	public void <>iFixBaseProxy_OnSceneLoaded() { }

	// RVA: 0x67914D8 Offset: 0x67914D8 VA: 0x67914D8
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x67914E0 Offset: 0x67914E0 VA: 0x67914E0
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x67914E8 Offset: 0x67914E8 VA: 0x67914E8
	public bool <>iFixBaseProxy_CanActiveSkillTakeEffect(HMGPJFPFGNN P0, OOADMBAGAPO P1, out string P2) { }

	// RVA: 0x679151C Offset: 0x679151C VA: 0x679151C
	public void <>iFixBaseProxy_OnPreloadLoaded() { }

	// RVA: 0x6791524 Offset: 0x6791524 VA: 0x6791524
	public void <>iFixBaseProxy_OnMatchStart() { }

	// RVA: 0x679152C Offset: 0x679152C VA: 0x679152C
	public void <>iFixBaseProxy_OnUnInitWithInGameReload() { }

	// RVA: 0x6791534 Offset: 0x6791534 VA: 0x6791534
	public void <>iFixBaseProxy_OnLoadingMaskClosed() { }

	// RVA: 0x679153C Offset: 0x679153C VA: 0x679153C
	public bool <>iFixBaseProxy_IsOnlineGame() { }

	// RVA: 0x6791544 Offset: 0x6791544 VA: 0x6791544
	public LoadingProcess[] <>iFixBaseProxy_GetLoadingProcesses() { }

	// RVA: 0x679154C Offset: 0x679154C VA: 0x679154C
	public bool <>iFixBaseProxy_IsOptWaitGameInitAfterLoadScene() { }

	// RVA: 0x6791554 Offset: 0x6791554 VA: 0x6791554
	public void <>iFixBaseProxy_OnLoadingFailed(int P0) { }

	// RVA: 0x679155C Offset: 0x679155C VA: 0x679155C
	public void <>iFixBaseProxy_OnLoadingSceneFailed() { }

	// RVA: 0x6791564 Offset: 0x6791564 VA: 0x6791564
	public bool <>iFixBaseProxy_NeedPreloadBeforeLoadScene() { }

	// RVA: 0x679156C Offset: 0x679156C VA: 0x679156C
	public void <>iFixBaseProxy_AfterPreloadLoaded() { }

	// RVA: 0x6791574 Offset: 0x6791574 VA: 0x6791574
	public uint <>iFixBaseProxy_GetPreloadCountPerFrame() { }

	// RVA: 0x679157C Offset: 0x679157C VA: 0x679157C
	public void <>iFixBaseProxy_AfterJoinMatchFinish() { }

	// RVA: 0x6791584 Offset: 0x6791584 VA: 0x6791584
	public void <>iFixBaseProxy_OnInputUpdate() { }

	// RVA: 0x679158C Offset: 0x679158C VA: 0x679158C
	public void <>iFixBaseProxy_OnUpdate() { }

	// RVA: 0x6791594 Offset: 0x6791594 VA: 0x6791594
	public void <>iFixBaseProxy_OnFixedUpdate() { }

	// RVA: 0x679159C Offset: 0x679159C VA: 0x679159C
	public void <>iFixBaseProxy_OnNetworkFixedUpdate() { }

	// RVA: 0x67915A4 Offset: 0x67915A4 VA: 0x67915A4
	public void <>iFixBaseProxy_OnInitWithInGameReload() { }

	// RVA: 0x67915AC Offset: 0x67915AC VA: 0x67915AC
	public int <>iFixBaseProxy_GetGameType() { }

	// RVA: 0x67915B4 Offset: 0x67915B4 VA: 0x67915B4
	public ResourceID[] <>iFixBaseProxy_GetAudioPreloadResourceID() { }

	// RVA: 0x67915BC Offset: 0x67915BC VA: 0x67915BC
	public List<int> <>iFixBaseProxy_GetPreloadUmaResource() { }

	// RVA: 0x67915C4 Offset: 0x67915C4 VA: 0x67915C4
	public IEnumerator <>iFixBaseProxy_PreloadUmas() { }

	// RVA: 0x67915CC Offset: 0x67915CC VA: 0x67915CC
	public void <>iFixBaseProxy_PauseGame(bool P0) { }

	// RVA: 0x67915D4 Offset: 0x67915D4 VA: 0x67915D4
	public bool <>iFixBaseProxy_IsGamePaused() { }

	// RVA: 0x67915DC Offset: 0x67915DC VA: 0x67915DC
	public Player <>iFixBaseProxy_CreatePlayer(Transform P0, ulong P1, ulong P2, HMGPJFPFGNN P3, bool P4, object P5) { }

	// RVA: 0x6791610 Offset: 0x6791610 VA: 0x6791610
	public KEDKIJEOFDE <>iFixBaseProxy_CurrentLvlAbilityModule() { }

	// RVA: 0x6791618 Offset: 0x6791618 VA: 0x6791618
	public float <>iFixBaseProxy_ReconnectTime() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct KDMLBOHHJDB // TypeDefIndex: 36481
{

	// Fields
	public string GOPOBAMDLCL; // 0x0
	public int GELNLKIDGKK; // 0x8
	public FontStyle NMGCFHBFFHM; // 0xC

	// Methods

	// RVA: 0x6791464 Offset: 0x6791464 VA: 0x6791464
	public void .ctor(string FNLMBGOHNHN, int HIDJLIDIHGG, FontStyle LIAGIMGMNFO) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 36482
{

	// Fields
	public static readonly GNFCCFLANDF.<>c <>9; // 0x0
	public static Func<InGameShaderWarmupConfig, uint> <>9__136_0; // 0x8
	public static Action<int> <>9__246_0; // 0x10

	// Methods

	// RVA: 0x6791700 Offset: 0x6791700 VA: 0x6791700
	private static void .cctor() { }

	// RVA: 0x6791764 Offset: 0x6791764 VA: 0x6791764
	public void .ctor() { }

	// RVA: 0x679176C Offset: 0x679176C VA: 0x679176C
	internal uint FANELGIIICF(InGameShaderWarmupConfig JMBIHKHIHFF) { }

	// RVA: 0x6791788 Offset: 0x6791788 VA: 0x6791788
	internal void LAPNJNIKKMH(int LJIPEKDAIME) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PFMINJEHGOI // TypeDefIndex: 36483
{

	// Fields
	public UIModelActivity CFHJHEFKHMH; // 0x10
	public List<BBGEGKNLLII> CNHKMMFNBJG; // 0x18

	// Methods

	// RVA: 0x678DCD8 Offset: 0x678DCD8 VA: 0x678DCD8
	public void .ctor() { }

	// RVA: 0x6791848 Offset: 0x6791848 VA: 0x6791848
	internal void PDADDOFNPPL(ClientActivityDesc OADIMEDFCLO) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class PMOKIMBEFHB : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 36484
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public GNFCCFLANDF GNOIJAKDDPN; // 0x20
	private IEnumerator PCDDIKBPPED; // 0x28
	private bool FFBGCBJIEFA; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x678881C Offset: 0x678881C VA: 0x678881C
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6791970 Offset: 0x6791970 VA: 0x6791970 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6791974 Offset: 0x6791974 VA: 0x6791974 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6791E80 Offset: 0x6791E80 VA: 0x6791E80 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6791E88 Offset: 0x6791E88 VA: 0x6791E88 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6791EC8 Offset: 0x6791EC8 VA: 0x6791EC8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class LCFBBONEKHJ : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 36485
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public GNFCCFLANDF GNOIJAKDDPN; // 0x20
	private float IBKAECBADNK; // 0x28
	private HNKBFICMINM NNJOGHELGNH; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6788BE4 Offset: 0x6788BE4 VA: 0x6788BE4
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x6791ED0 Offset: 0x6791ED0 VA: 0x6791ED0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6791ED4 Offset: 0x6791ED4 VA: 0x6791ED4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x6794F5C Offset: 0x6794F5C VA: 0x6794F5C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6794F64 Offset: 0x6794F64 VA: 0x6794F64 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6794FA4 Offset: 0x6794FA4 VA: 0x6794FA4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class MJCMGJPFEHP : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 36486
{

	// Fields
	private int GJJOPOFAOKB; // 0x10
	private object EKNJAFMOCMO; // 0x18
	public GNFCCFLANDF GNOIJAKDDPN; // 0x20
	private List<int> KLAADIAALOH; // 0x28
	private int KIEOFOJJOOK; // 0x30
	private SlotOverlayCacheManager JKIPDBBMMIE; // 0x38
	private List.Enumerator<int> ALCIOGOPHGB; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x68AFFF4 Offset: 0x68AFFF4 VA: 0x68AFFF4
	public void .ctor(int GJJOPOFAOKB) { }

	[DebuggerHidden]
	// RVA: 0x68B0020 Offset: 0x68B0020 VA: 0x68B0020 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x68B0098 Offset: 0x68B0098 VA: 0x68B0098 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x68B0660 Offset: 0x68B0660 VA: 0x68B0660
	private void DLGEIJCFELG() { }

	[DebuggerHidden]
	// RVA: 0x68B06F0 Offset: 0x68B06F0 VA: 0x68B06F0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x68B06F8 Offset: 0x68B06F8 VA: 0x68B06F8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x68B0738 Offset: 0x68B0738 VA: 0x68B0738 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
