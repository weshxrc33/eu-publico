// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelAirdrop : BaseLevelObject // TypeDefIndex: 35353
{

	// Fields
	public static LevelAirdrop.LIFJLBGIICA levelAirdropSyncState; // 0x0
	public static LevelAirdrop.CCOEEJEIPBJ levelAirdropInfoWater; // 0x8
	public static LevelAirdrop.AIFBNICDJPO levelAirdropSyncReenter; // 0x10
	public static LevelAirdrop.EJOFLGKAJNC levelAirdropZombieSurprise; // 0x18
	public static LevelAirdrop.NCMECIMPMOF levelAirdropDestroy; // 0x20
	public static LevelAirdrop.ENJADIGGCEC levelAirdropIceDestructibleSync; // 0x28
	public static LevelAirdrop.FNGEDPFBBPO levelAirdropPlayerMeteoriteLanded; // 0x30
	private Airdrop MNHPCADKEMB; // 0x138
	private bool GICLHKJCHKH; // 0x140
	private bool MMOJDFKEEJK; // 0x141
	private bool FIFLKBLKFCD; // 0x142
	private float HFGNMAEBDFN; // 0x144
	private bool NBEIDFAALGI; // 0x148
	private bool FKNFIBONFLG; // 0x149
	private float CNJGBJLDPOI; // 0x14C
	private uint KPMHJLMGJKK; // 0x150
	private VisualInstanceHolder DFMNOLPCNMD; // 0x158
	private VisualInstanceHolder GDKNIPFJIHG; // 0x160
	private GameObject FDOIBKOEPIF; // 0x168
	private Color OIBMFHOJFFE; // 0x170
	private VisualInstanceHolder AHIPOIFBJKC; // 0x180
	private LevelAirdrop.LBLDMBOALME DNKIMNMLBJD; // 0x188
	private ResourceID MBNHCPGLOIF; // 0x18C
	private const float HOMHNKKLPHE = -1;
	public uint OwnerPlayerID; // 0x190
	[CompilerGenerated]
	private Airdrop.ILIBKLMJOJJ <FDLLLBKGOOE>k__BackingField; // 0x194
	private Vector3 CLENALBBJGB; // 0x198
	private AirdropPlayerMeteorite.BEMOOJOLDBA DHPNFICJIGG; // 0x1A4
	private bool LLONNGACHNN; // 0x1A8
	private bool NNBEBKPDACH; // 0x1A9
	private bool ILKPOKKDEPO; // 0x1AA
	private bool PGICHACCJKJ; // 0x1AB
	private bool MPELKMNNOFN; // 0x1AC
	private float COEBJBJDBGD; // 0x1B0
	private float GGGDGFNGJGO; // 0x1B4
	private bool FOGNIGLEKFE; // 0x1B8
	private bool OHIDPGDOEIF; // 0x1B9
	private uint MNPGOCADMDH; // 0x1BC
	private uint FFKHACGBBFJ; // 0x1C0
	private uint EDDGDJIEDPC; // 0x1C4
	private uint JNKHLOBFJCD; // 0x1C8
	private ResourceID LLDJLEEMNHJ; // 0x1CC
	private ResourceID NIIIPFGPJKE; // 0x1D0
	private bool IDBPDFFBNPH; // 0x1D4
	private uint HDDMCDKONEL; // 0x1D8
	private PlayerMeteoriteAirdropSkin KMKJGFHHMJL; // 0x1E0
	private GameObject OJJDNGGGJPE; // 0x1E8
	private const uint BGDPKELECFD = 2;
	public uint AirdropMarkMainItemID; // 0x1F0
	[CompilerGenerated]
	private uint <OFJCOGFLCLA>k__BackingField; // 0x1F4
	private bool LKKBPGGDHMB; // 0x1F8
	private uint JLDIKBGNBCB; // 0x1FC
	private readonly EntityVisualEffectManager OJALKDKIIOI; // 0x200
	private uint HKNAOEOBLBJ; // 0x208
	private uint HGNCJFMFEHN; // 0x20C
	private Animator DCGJMCIBIAP; // 0x210
	private uint NKNFJEBOLCC; // 0x218
	private Queue<LevelAirdrop.IFMCJJLPJIF> FIOJMHGELME; // 0x220
	private uint DHEKIAHPNAH; // 0x228
	private ResourceID MGEAJKLKNEM; // 0x22C
	private uint GIMCJOHOIHN; // 0x230
	private bool JNEKGBGPCGO; // 0x234
	private ResourceID AJKOPOJBPFD; // 0x238
	private uint LMDAHKIMHIJ; // 0x23C
	public ResourceID m_AsyncModelResID; // 0x240
	public GameObject m_ModelObject; // 0x248
	protected uint AILBGIAMODD; // 0x250
	protected Vector3 ABNIPNDCOBP; // 0x254
	private LevelAirdrop.FNIOKOCMLBN IDAGHNBHDMD; // 0x260
	private bool IFPEJFHKLMH; // 0x268
	private Queue<Vector3> DOAFCJAIIHC; // 0x270
	private Vector3 JMIPKCCHCFK; // 0x278
	public bool IsLanding; // 0x284
	private bool MLPDBCCIFOE; // 0x285
	private bool MGLFAFOADPM; // 0x286
	private bool NBDCIKMNJFJ; // 0x287
	private Vector3 HPPJDBLMAEF; // 0x288
	private float NCDHBLKKHAN; // 0x294

	// Properties
	public Airdrop.ILIBKLMJOJJ ELLPIJABEGE { get; set; }
	public uint JPOLAOCNKGL { get; set; }
	public bool NMOBBCMJPJC { get; }
	public bool IPEKKMMNLKM { get; }
	public bool LGNFBDGLBJK { get; }
	public bool HLKAHAKEEJC { get; }
	public Vector3 LPHMKOGCIEO { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x62261FC Offset: 0x62261FC VA: 0x62261FC
	public Airdrop.ILIBKLMJOJJ get_m_AirdropType() { }

	[CompilerGenerated]
	// RVA: 0x6226204 Offset: 0x6226204 VA: 0x6226204
	private void ABLNKJONBAF(Airdrop.ILIBKLMJOJJ JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x622620C Offset: 0x622620C VA: 0x622620C
	public uint get_AirDropLevel() { }

	[CompilerGenerated]
	// RVA: 0x6226214 Offset: 0x6226214 VA: 0x6226214
	public void set_AirDropLevel(uint JMBIHKHIHFF) { }

	// RVA: 0x622621C Offset: 0x622621C VA: 0x622621C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x62262A4 Offset: 0x62262A4 VA: 0x62262A4
	public void SetShowOnMap(bool EFOAPKBHKGO, Airdrop.ILIBKLMJOJJ PFKKOHKOMHP) { }

	// RVA: 0x62266CC Offset: 0x62266CC VA: 0x62266CC Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x622728C Offset: 0x622728C VA: 0x622728C Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6226920 Offset: 0x6226920 VA: 0x6226920
	private void DEILGHCBHDC(bool EFOAPKBHKGO) { }

	// RVA: 0x622730C Offset: 0x622730C VA: 0x622730C Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6228030 Offset: 0x6228030 VA: 0x6228030 Slot: 21
	public override void OnReUse() { }

	// RVA: 0x62280A8 Offset: 0x62280A8 VA: 0x62280A8 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x6228B30 Offset: 0x6228B30 VA: 0x6228B30 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6228C0C Offset: 0x6228C0C VA: 0x6228C0C
	public void ProcessAirDropBreathEffect(bool HDBHFAHNBED, bool LOELHEIKAOA, uint PAHDLKKBHGO = 0) { }

	// RVA: 0x6226FD8 Offset: 0x6226FD8 VA: 0x6226FD8
	private void IBJGHKJDLIJ() { }

	// RVA: 0x6227A8C Offset: 0x6227A8C VA: 0x6227A8C
	private void OKDBHFFDIGP() { }

	// RVA: 0x6229150 Offset: 0x6229150 VA: 0x6229150
	private void NJIIOOHBMLI(bool LECGLOKJGPI) { }

	// RVA: 0x6229200 Offset: 0x6229200 VA: 0x6229200
	private void NANJEADPDBC(GameObject APDNDLCPIGF) { }

	// RVA: 0x622957C Offset: 0x622957C VA: 0x622957C
	private void ADNLBHPBGAA(IDOEMKOLPKE ODAMNLLNGLC) { }

	// RVA: 0x6229658 Offset: 0x6229658 VA: 0x6229658
	private void DIMAAGDNACM() { }

	// RVA: 0x6226CC0 Offset: 0x6226CC0 VA: 0x6226CC0
	private void JICONONKLFH() { }

	// RVA: 0x6229B74 Offset: 0x6229B74 VA: 0x6229B74
	private void OLEDIGJLMGF(float MNDGIMBGMIH) { }

	// RVA: 0x6226AAC Offset: 0x6226AAC VA: 0x6226AAC
	private void KCBFCJLPDFB() { }

	// RVA: 0x6229C04 Offset: 0x6229C04 VA: 0x6229C04
	public void NotifyNormalAirDropMapIconInventoryState(bool HDBHFAHNBED, bool LOELHEIKAOA) { }

	// RVA: 0x6229DFC Offset: 0x6229DFC VA: 0x6229DFC
	public bool get_IsSyncUISleep() { }

	// RVA: 0x622977C Offset: 0x622977C VA: 0x622977C
	private void LJAPNMAFHLM() { }

	// RVA: 0x6229928 Offset: 0x6229928 VA: 0x6229928
	private void MEIBJELIKLE() { }

	// RVA: 0x6229E5C Offset: 0x6229E5C VA: 0x6229E5C
	public void SyncIceDestructibleAirdropInitState(IDOEMKOLPKE ODAMNLLNGLC) { }

	// RVA: 0x6227B00 Offset: 0x6227B00 VA: 0x6227B00
	public void SyncIceDestructibleAirdropState(IDOEMKOLPKE ODAMNLLNGLC) { }

	// RVA: 0x6229FF8 Offset: 0x6229FF8 VA: 0x6229FF8
	public bool IsIceDestructibleAirdrop() { }

	// RVA: 0x622A060 Offset: 0x622A060 VA: 0x622A060
	public bool IsMeteoriteAirdrop() { }

	// RVA: 0x62278D8 Offset: 0x62278D8 VA: 0x62278D8
	public bool IsPlayerMeteoriteAirdrop() { }

	// RVA: 0x622A0C8 Offset: 0x622A0C8 VA: 0x622A0C8
	public bool get_IsPlayerMeteoriteMainLootPicked() { }

	// RVA: 0x622A120 Offset: 0x622A120 VA: 0x622A120
	public bool get_IsPlayerMeteoriteMapIconVisible() { }

	// RVA: 0x622A1CC Offset: 0x622A1CC VA: 0x622A1CC
	public bool get_IsPlayerMeteoriteLightPillarDestroyed() { }

	// RVA: 0x622A22C Offset: 0x622A22C VA: 0x622A22C
	public void SetPlayerMeteoriteAirdropSkin(uint MNJEDOIMHJK, PlayerMeteoriteAirdropSkin GADCHHEEGPN) { }

	// RVA: 0x622A2F4 Offset: 0x622A2F4 VA: 0x622A2F4
	public PlayerMeteoriteAirdropSkin GetPlayerMeteoriteAirdropSkinData() { }

	// RVA: 0x622A3B0 Offset: 0x622A3B0 VA: 0x622A3B0
	public float GetPlayerMeteoriteMarkerSqrDistance(Vector3 KIDBGNJAIPB) { }

	// RVA: 0x622A488 Offset: 0x622A488 VA: 0x622A488
	public void OnPlayerMeteoriteAirdropCreated() { }

	// RVA: 0x6229AD4 Offset: 0x6229AD4 VA: 0x6229AD4
	private void AAICNABCILK(IDOEMKOLPKE ODAMNLLNGLC) { }

	// RVA: 0x622B530 Offset: 0x622B530 VA: 0x622B530
	private void DMOIJNHKFFE() { }

	// RVA: 0x622B22C Offset: 0x622B22C VA: 0x622B22C
	private void BNFHPMLABEF(string APHLGJOKACK) { }

	// RVA: 0x6228688 Offset: 0x6228688 VA: 0x6228688
	private void CINAEOEJCJM() { }

	// RVA: 0x622AE14 Offset: 0x622AE14 VA: 0x622AE14
	private void KKEDKFJNFCP() { }

	// RVA: 0x622B868 Offset: 0x622B868 VA: 0x622B868
	private void KNJOIAFIMMH() { }

	// RVA: 0x6226DF4 Offset: 0x6226DF4 VA: 0x6226DF4
	private void MECLCDFJBCI() { }

	// RVA: 0x622BA94 Offset: 0x622BA94 VA: 0x622BA94
	private void OnDisable() { }

	// RVA: 0x622A86C Offset: 0x622A86C VA: 0x622A86C
	private void MJPAFINMAJG(ResourceID BKPEDKGBAEF, ResourceID CHOLCOFJMFI) { }

	// RVA: 0x622B7C8 Offset: 0x622B7C8 VA: 0x622B7C8
	private void LFMCIDNBPON() { }

	// RVA: 0x622BBC0 Offset: 0x622BBC0 VA: 0x622BBC0
	private void IHLIDNIBBNA() { }

	// RVA: 0x622BCB8 Offset: 0x622BCB8 VA: 0x622BCB8
	public void OnPlayerMeteoriteMainLootPicked(bool NFPPHIOAJHO, float AMELGGMFPOC) { }

	// RVA: 0x622C20C Offset: 0x622C20C VA: 0x622C20C
	public void OnPlayerMeteoriteLightPillarDestroyed() { }

	// RVA: 0x622C2D0 Offset: 0x622C2D0 VA: 0x622C2D0
	public void OnPlayerMeteoriteLootEmpty() { }

	// RVA: 0x622C388 Offset: 0x622C388 VA: 0x622C388
	public bool ShouldHidePlayerMeteoriteLightPillar() { }

	// RVA: 0x6226D44 Offset: 0x6226D44 VA: 0x6226D44
	private void EACCJFBPONE() { }

	// RVA: 0x622C5EC Offset: 0x622C5EC VA: 0x622C5EC
	private void HLNLGJHCAMC() { }

	// RVA: 0x622BEC8 Offset: 0x622BEC8 VA: 0x622BEC8
	private void DNMFDIMMIHG() { }

	// RVA: 0x622C768 Offset: 0x622C768 VA: 0x622C768
	private static bool FMBMJFNGMDE(float AMELGGMFPOC, float DBGIMPBACGM, float FALDBHIFHHK) { }

	// RVA: 0x6227938 Offset: 0x6227938 VA: 0x6227938
	private void LOKEHOMCABJ(AirdropPlayerMeteorite.BEMOOJOLDBA HKFDKOHDDEG) { }

	// RVA: 0x622C80C Offset: 0x622C80C VA: 0x622C80C
	private void AAGPPCDACBL() { }

	// RVA: 0x622ACBC Offset: 0x622ACBC VA: 0x622ACBC
	private void PIMBCAMHABE(MeteorAirdropMapIconState HKFDKOHDDEG) { }

	// RVA: 0x62263C0 Offset: 0x62263C0 VA: 0x62263C0
	public void RefreshBloodMoonLootAnim() { }

	// RVA: 0x622CC58 Offset: 0x622CC58 VA: 0x622CC58
	public void LoadSpawnVfx() { }

	// RVA: 0x622CEDC Offset: 0x622CEDC VA: 0x622CEDC
	private void LLMIJHMMDGO() { }

	// RVA: 0x622A808 Offset: 0x622A808 VA: 0x622A808
	private void DGFNAKDGGNG() { }

	// RVA: 0x622C9D0 Offset: 0x622C9D0 VA: 0x622C9D0
	private void ALFKJLKMJPK() { }

	// RVA: 0x622B9BC Offset: 0x622B9BC VA: 0x622B9BC
	private void NFPPCNHPBHL() { }

	// RVA: 0x622A6BC Offset: 0x622A6BC VA: 0x622A6BC
	private void DFMPANAMIFG() { }

	// RVA: 0x622BA20 Offset: 0x622BA20 VA: 0x622BA20
	public void ReleasePlayerMeteoriteModelVfx() { }

	// RVA: 0x622CAB8 Offset: 0x622CAB8 VA: 0x622CAB8
	private void BLIKLOIAJBP() { }

	// RVA: 0x622D020 Offset: 0x622D020 VA: 0x622D020 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x6228E34 Offset: 0x6228E34 VA: 0x6228E34
	private void GKEJHHNMNBG(bool LOELHEIKAOA, uint PAHDLKKBHGO) { }

	// RVA: 0x622D3C4 Offset: 0x622D3C4 VA: 0x622D3C4
	private float HNFKBCOMDBD() { }

	// RVA: 0x622D434 Offset: 0x622D434 VA: 0x622D434
	private void HFFIJDEFGOH(uint HKGLBIIKKIG, ResourceID BOCBPFJALOP, GameObject APDNDLCPIGF) { }

	// RVA: 0x622DA28 Offset: 0x622DA28 VA: 0x622DA28
	public void ShowAirDropWeaponLevelBoxVFX(bool HDBHFAHNBED, bool LOELHEIKAOA, uint LMDAEPKCBON, Vector3 HHFFAAOGFMO, Vector3 MIKKIMGJLHB) { }

	// RVA: 0x6228804 Offset: 0x6228804 VA: 0x6228804
	public void RecyleAirDropWeaponLevelBoxVFX() { }

	// RVA: 0x622DCE0 Offset: 0x622DCE0 VA: 0x622DCE0
	private void JECPDHJPKKJ(GameObject APDNDLCPIGF) { }

	// RVA: 0x622E088 Offset: 0x622E088 VA: 0x622E088
	public void PlayUpgradeGemLoopEffect(Vector3 DLIMBEGFDEC) { }

	// RVA: 0x622E28C Offset: 0x622E28C VA: 0x622E28C
	private void PHCEPOLONEI(GameObject APDNDLCPIGF) { }

	// RVA: 0x622E420 Offset: 0x622E420 VA: 0x622E420
	public void PlayUpgradeGemUnlockEffect() { }

	// RVA: 0x622D330 Offset: 0x622D330 VA: 0x622D330
	private void OFGFJOLJOAI(bool LECGLOKJGPI) { }

	// RVA: 0x622E530 Offset: 0x622E530 VA: 0x622E530
	public void LoadModel(bool EOAEGIDIMLA, ResourceID HLNIMJBLPNC, ResourceID ILLMIDKAIHK) { }

	// RVA: 0x622E82C Offset: 0x622E82C VA: 0x622E82C
	private uint OOGMMIBEDMC(ResourceID NFJHDPKIAJC) { }

	// RVA: 0x622E9D0 Offset: 0x622E9D0 VA: 0x622E9D0
	private void DBDCACFPKEO(ResourceID HLNIMJBLPNC) { }

	// RVA: 0x622EEA4 Offset: 0x622EEA4 VA: 0x622EEA4
	private void FEDOGHCBMLI(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x622F07C Offset: 0x622F07C VA: 0x622F07C
	private void GFGPPOCCIAJ(GameObject JEIIOGGCMFB) { }

	// RVA: 0x622F1BC Offset: 0x622F1BC VA: 0x622F1BC
	private void BJLIOLLIEDA(GameObject NKIMHOHELFB) { }

	// RVA: 0x6228AC8 Offset: 0x6228AC8 VA: 0x6228AC8
	private void GCLMLHPDEPP() { }

	// RVA: 0x622EBF0 Offset: 0x622EBF0 VA: 0x622EBF0
	private void FHOJFONFJDM(GameObject LJJMMIAFECN) { }

	// RVA: 0x622F320 Offset: 0x622F320 VA: 0x622F320
	private void IDNEMKEGJPK(Airdrop HDLBFGCLJOE) { }

	// RVA: 0x622F530 Offset: 0x622F530 VA: 0x622F530
	private void FKKGKNLCLED() { }

	// RVA: 0x6227724 Offset: 0x6227724 VA: 0x6227724
	private void MLMHBGBGHDG(LevelAirdrop.BPMPPCPPMCB BHGFJPDDIAD, LevelAirdrop.CPDPHILLBDI PCOLLDDBKAN) { }

	// RVA: 0x622F6EC Offset: 0x622F6EC VA: 0x622F6EC
	private void IIJDEFKBOHN(LevelAirdrop.BPMPPCPPMCB BHGFJPDDIAD, LevelAirdrop.CPDPHILLBDI PCOLLDDBKAN) { }

	// RVA: 0x622F8E4 Offset: 0x622F8E4 VA: 0x622F8E4 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x6227870 Offset: 0x6227870 VA: 0x6227870
	public void SetNeedForceUpdate(bool JMBIHKHIHFF) { }

	// RVA: 0x622F9EC Offset: 0x622F9EC VA: 0x622F9EC Slot: 89
	public virtual void PushSyncState(IDOEMKOLPKE ODAMNLLNGLC, uint OPDKCEKJAFJ, bool NCKIDKGHGGH = false) { }

	// RVA: 0x6227CA4 Offset: 0x6227CA4 VA: 0x6227CA4
	private void MJKALJLNNEI(IDOEMKOLPKE ODAMNLLNGLC, uint OPDKCEKJAFJ, bool LOKABDBKCGA) { }

	// RVA: 0x6230260 Offset: 0x6230260 VA: 0x6230260 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x62303C0 Offset: 0x62303C0 VA: 0x62303C0
	public Vector3 get_TargetPosition() { }

	// RVA: 0x622FDC8 Offset: 0x622FDC8 VA: 0x622FDC8
	private void COLNNBBJBJC() { }

	// RVA: 0x6230470 Offset: 0x6230470 VA: 0x6230470
	public void .ctor() { }

	// RVA: 0x6230690 Offset: 0x6230690 VA: 0x6230690
	private static void .cctor() { }

	// RVA: 0x6230890 Offset: 0x6230890 VA: 0x6230890
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x6230898 Offset: 0x6230898 VA: 0x6230898
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x62308A0 Offset: 0x62308A0 VA: 0x62308A0
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x62308A8 Offset: 0x62308A8 VA: 0x62308A8
	public void <>iFixBaseProxy_OnReUse() { }

	// RVA: 0x62308B0 Offset: 0x62308B0 VA: 0x62308B0
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x62308B8 Offset: 0x62308B8 VA: 0x62308B8
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x62308C0 Offset: 0x62308C0 VA: 0x62308C0
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x62308C8 Offset: 0x62308C8 VA: 0x62308C8
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x62308D0 Offset: 0x62308D0 VA: 0x62308D0
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class GICICBDENGN // TypeDefIndex: 35339
{

	// Fields
	public LevelAirdrop.CEPBBGGOLCG PNMDDDFOILN; // 0x10
	public IDOEMKOLPKE ODAMNLLNGLC; // 0x18

	// Methods

	// RVA: 0x62308D8 Offset: 0x62308D8 VA: 0x62308D8
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LIFJLBGIICA : LevelAirdrop.GICICBDENGN // TypeDefIndex: 35340
{

	// Fields
	public uint OPDKCEKJAFJ; // 0x20

	// Methods

	// RVA: 0x62308E0 Offset: 0x62308E0 VA: 0x62308E0
	public LevelAirdrop.LIFJLBGIICA ABHCFALJGHO(LevelAirdrop.CEPBBGGOLCG BHGFJPDDIAD, IDOEMKOLPKE DCCJNGLBDCG, uint BFLGDMDPLCA) { }

	// RVA: 0x6230974 Offset: 0x6230974 VA: 0x6230974
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CCOEEJEIPBJ : LevelAirdrop.GICICBDENGN // TypeDefIndex: 35341
{

	// Methods

	// RVA: 0x623097C Offset: 0x623097C VA: 0x623097C
	public LevelAirdrop.CCOEEJEIPBJ ABHCFALJGHO(LevelAirdrop.CEPBBGGOLCG BHGFJPDDIAD) { }

	// RVA: 0x62309E0 Offset: 0x62309E0 VA: 0x62309E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AIFBNICDJPO : LevelAirdrop.GICICBDENGN // TypeDefIndex: 35342
{

	// Fields
	public uint OPDKCEKJAFJ; // 0x20

	// Methods

	// RVA: 0x62309E8 Offset: 0x62309E8 VA: 0x62309E8
	public LevelAirdrop.AIFBNICDJPO ABHCFALJGHO(LevelAirdrop.CEPBBGGOLCG BHGFJPDDIAD, IDOEMKOLPKE DCCJNGLBDCG, uint BFLGDMDPLCA) { }

	// RVA: 0x6230A7C Offset: 0x6230A7C VA: 0x6230A7C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EJOFLGKAJNC : LevelAirdrop.GICICBDENGN // TypeDefIndex: 35343
{

	// Methods

	// RVA: 0x6230A84 Offset: 0x6230A84 VA: 0x6230A84
	public LevelAirdrop.EJOFLGKAJNC ABHCFALJGHO(LevelAirdrop.CEPBBGGOLCG BHGFJPDDIAD) { }

	// RVA: 0x6230AE8 Offset: 0x6230AE8 VA: 0x6230AE8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NCMECIMPMOF : LevelAirdrop.GICICBDENGN // TypeDefIndex: 35344
{

	// Methods

	// RVA: 0x6230AF0 Offset: 0x6230AF0 VA: 0x6230AF0
	public LevelAirdrop.NCMECIMPMOF ABHCFALJGHO(LevelAirdrop.CEPBBGGOLCG BHGFJPDDIAD) { }

	// RVA: 0x6230B54 Offset: 0x6230B54 VA: 0x6230B54
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ENJADIGGCEC : LevelAirdrop.GICICBDENGN // TypeDefIndex: 35345
{

	// Fields
	public uint OPDKCEKJAFJ; // 0x20

	// Methods

	// RVA: 0x6230B5C Offset: 0x6230B5C VA: 0x6230B5C
	public LevelAirdrop.ENJADIGGCEC ABHCFALJGHO(LevelAirdrop.CEPBBGGOLCG BHGFJPDDIAD, IDOEMKOLPKE DCCJNGLBDCG, uint BFLGDMDPLCA) { }

	// RVA: 0x6230BF0 Offset: 0x6230BF0 VA: 0x6230BF0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FNGEDPFBBPO : LevelAirdrop.GICICBDENGN // TypeDefIndex: 35346
{

	// Fields
	public uint OPDKCEKJAFJ; // 0x20
	public bool LOKABDBKCGA; // 0x24

	// Methods

	// RVA: 0x6230BF8 Offset: 0x6230BF8 VA: 0x6230BF8
	public LevelAirdrop.FNGEDPFBBPO ABHCFALJGHO(LevelAirdrop.CEPBBGGOLCG BHGFJPDDIAD, IDOEMKOLPKE DCCJNGLBDCG, uint BFLGDMDPLCA, bool DJJIKEJCNJG) { }

	// RVA: 0x6230CA4 Offset: 0x6230CA4 VA: 0x6230CA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CEPBBGGOLCG // TypeDefIndex: 35347
{

	// Fields
	public int value__; // 0x0
	public const LevelAirdrop.CEPBBGGOLCG SYNC_STATE = 0;
	public const LevelAirdrop.CEPBBGGOLCG INTO_WATER = 1;
	public const LevelAirdrop.CEPBBGGOLCG SYNC_REENTER = 2;
	public const LevelAirdrop.CEPBBGGOLCG SYNC_ZombieSurprise = 3;
	public const LevelAirdrop.CEPBBGGOLCG DESTROY = 4;
	public const LevelAirdrop.CEPBBGGOLCG ICE_DESTRUCTIBLE_SYNC = 5;
	public const LevelAirdrop.CEPBBGGOLCG PLAYER_METEORITE_LANDED = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum LBLDMBOALME // TypeDefIndex: 35348
{

	// Fields
	public int value__; // 0x0
	public const LevelAirdrop.LBLDMBOALME None = 0;
	public const LevelAirdrop.LBLDMBOALME Wait = 1;
	public const LevelAirdrop.LBLDMBOALME Show = 2;
	public const LevelAirdrop.LBLDMBOALME Hide = 3;
	public const LevelAirdrop.LBLDMBOALME Destroy = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BPMPPCPPMCB // TypeDefIndex: 35349
{

	// Fields
	public int value__; // 0x0
	public const LevelAirdrop.BPMPPCPPMCB EAirdropModelAction_EnterStable = 0;
	public const LevelAirdrop.BPMPPCPPMCB EAirdropModelAction_EnterWater = 1;
	public const LevelAirdrop.BPMPPCPPMCB EAirdropModelAction_Reenter = 2;
	public const LevelAirdrop.BPMPPCPPMCB EAirdropModelAction_SyncServerLanded = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private abstract class CPDPHILLBDI // TypeDefIndex: 35350
{

	// Methods

	// RVA: 0x6230CAC Offset: 0x6230CAC VA: 0x6230CAC
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct IFMCJJLPJIF // TypeDefIndex: 35351
{

	// Fields
	public LevelAirdrop.BPMPPCPPMCB KBOFKINEKLG; // 0x0
	public LevelAirdrop.CPDPHILLBDI DNAPEIMGKDP; // 0x8
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FNIOKOCMLBN : ShadowStateBase // TypeDefIndex: 35352
{

	// Fields
	public Vector3 ANAIGJIFOAK; // 0x24
	public Quaternion EENNOFPPBCF; // 0x30
	public Vector3 NKJJDGNCAMB; // 0x40
	public Quaternion NAOHCOCPGBI; // 0x4C
	public Vector3 CIIBADFCFHN; // 0x5C

	// Methods

	// RVA: 0x6230CF0 Offset: 0x6230CF0 VA: 0x6230CF0
	public void .ctor() { }
}
