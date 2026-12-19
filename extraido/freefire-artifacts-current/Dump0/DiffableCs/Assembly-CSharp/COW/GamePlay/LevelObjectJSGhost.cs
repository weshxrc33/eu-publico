// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelObjectJSGhost : BaseLevelObject, AKPIHKIKFOO, JOOIOMGCLOO // TypeDefIndex: 35216
{

	// Fields
	private const float NOPGANHAHGD = 1.34;
	private const float GGJPALKCLJL = 0.3;
	private const float HIBGBGDNFMN = 0.3;
	private const float ONIJNMANFHI = 65;
	private const float AKKMNLNCCED = 1.34;
	private const uint NOLDLPFMAOK = 2;
	private const float LCHGADHCOIB = 3;
	private const float GCPLAGGDGOF = 0.08;
	private readonly LevelForceField.HLLJBFLMINA IDAGHNBHDMD; // 0x138
	private ResourceID IIKJKIFHAKK; // 0x140
	private OPKDDPLAMAK CBDIMICLONF; // 0x148
	private readonly LCEMAGFJDOO EDHAELMNPCO; // 0x150
	private FHBHBIBOLBO FBAJACJNCOK; // 0x158
	private CharacterController BNBPBKHPJBB; // 0x160
	private LevelObjectJSGPAnomaly AOEDIOAIDOB; // 0x168
	private Quaternion ANNHCMNJILB; // 0x170
	private Quaternion DFKPABJLAGH; // 0x180
	private Quaternion NKFEPHNIGMC; // 0x190
	private uint CJEONOAKHAO; // 0x1A0
	private uint MPLMJOCMAJO; // 0x1A4
	private bool ONEHKOOIEAJ; // 0x1A8
	private bool LGNJDLLHJJD; // 0x1A9
	private uint IIDNLNMNNKH; // 0x1AC
	private uint AILBGIAMODD; // 0x1B0
	private uint EAKEONINKJF; // 0x1B4
	private uint ALGIIJDNJFJ; // 0x1B8
	private readonly FBBKIFIKODH EHJCBCCLKJL; // 0x1C0
	private JSGhostModel NEMDNHAOGAL; // 0x1C8
	private NLICMOJJPLD CJDOFPKOLKN; // 0x1D0
	private uint EOKFPOOFOMA; // 0x1D4
	private ResourceID CHAIJPIFMPH; // 0x1D8
	private VisualInstanceHolder JDKLHOPPNGI; // 0x1E0
	private HMGPJFPFGNN OCPNGELMLHH; // 0x1E8
	private int GFGGDMMMOEK; // 0x200
	private Transform HIDKMEPKNIA; // 0x208
	private bool BALFIFJLEGC; // 0x210
	private LevelMovePlatform PGPEBHCMICK; // 0x218
	private Vector3 AEJFHINPLII; // 0x220
	private Vector3 IBBBEKIICOB; // 0x22C
	private List<LevelMovePlatform> FADBDBKLEPI; // 0x238
	public HMGPJFPFGNN OwnerID; // 0x240
	public byte TeamID; // 0x258
	public uint ObjectID; // 0x25C
	[CompilerGenerated]
	private BBGDNKOJHBG <JFCGHFGMBDJ>k__BackingField; // 0x260
	private VisualInstanceHolder MIAIBNMMDJN; // 0x268
	private VisualInstanceHolder OHDACGNMCNG; // 0x270

	// Properties
	public BBGDNKOJHBG LNDPJLFLAAL { get; set; }
	public bool GLILECBPLPI { get; }
	public HMGPJFPFGNN KHLCKJEKLOF { get; }
	public int FEKJFHGKFFE { get; }
	public NLICMOJJPLD HEGBLHJJINJ { get; }
	public float KILHHILGEKJ { get; }
	public bool IKGNPBCFAIC { get; }
	public bool PKPGAKBGOIA { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x61CDD8C Offset: 0x61CDD8C VA: 0x61CDD8C
	public BBGDNKOJHBG get_GhostKind() { }

	[CompilerGenerated]
	// RVA: 0x61CDD94 Offset: 0x61CDD94 VA: 0x61CDD94
	private void AHBLBOGFEHL(BBGDNKOJHBG JMBIHKHIHFF) { }

	// RVA: 0x61CDD9C Offset: 0x61CDD9C VA: 0x61CDD9C
	public bool get_IsFollowingTeammate() { }

	// RVA: 0x61CDE88 Offset: 0x61CDE88 VA: 0x61CDE88
	public HMGPJFPFGNN get_FollowTargetID() { }

	// RVA: 0x61CDEF8 Offset: 0x61CDEF8 VA: 0x61CDEF8
	public int get_FollowSlotIndex() { }

	// RVA: 0x61CDF58 Offset: 0x61CDF58 VA: 0x61CDF58
	public NLICMOJJPLD get_MotionState() { }

	// RVA: 0x61CDFB8 Offset: 0x61CDFB8 VA: 0x61CDFB8
	public float get_MotionHorizontalSpeed() { }

	// RVA: 0x61CE020 Offset: 0x61CE020 VA: 0x61CE020
	public bool get_MotionGrounded() { }

	// RVA: 0x61CE088 Offset: 0x61CE088 VA: 0x61CE088
	public bool get_IsSprinting() { }

	// RVA: 0x61CE0F0 Offset: 0x61CE0F0 VA: 0x61CE0F0 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x61CE178 Offset: 0x61CE178 VA: 0x61CE178
	public void Init(ResourceID BPKHAGEHPGH) { }

	// RVA: 0x61CE1E0 Offset: 0x61CE1E0 VA: 0x61CE1E0 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x61C8290 Offset: 0x61C8290 VA: 0x61C8290
	public void ApplyTransformSync(HIDAMPFLCHJ HKFDKOHDDEG) { }

	// RVA: 0x61CED40 Offset: 0x61CED40 VA: 0x61CED40
	public void RequestPlayEmote(uint DEKJCDHOMCE) { }

	[IDTag(1)]
	// RVA: 0x61CEF9C Offset: 0x61CEF9C VA: 0x61CEF9C
	public void PlayEmote(ResourceID GGDFNGPBMLH) { }

	[IDTag(0)]
	// RVA: 0x61CF058 Offset: 0x61CF058 VA: 0x61CF058
	public void PlayEmote(ResourceID GGDFNGPBMLH, ResourceID JPDOEAJPNMG) { }

	// RVA: 0x61C8864 Offset: 0x61C8864 VA: 0x61C8864
	public void PlayAnim(NFHIMMMFHOE EAGECFPGCCI) { }

	[IDTag(1)]
	// RVA: 0x61CF3B8 Offset: 0x61CF3B8 VA: 0x61CF3B8
	private void EGFECKKLPLI(JCBHMGAMOOC LNFHMMNAAPL) { }

	[IDTag(0)]
	// RVA: 0x61CF8A4 Offset: 0x61CF8A4 VA: 0x61CF8A4
	private void EGFECKKLPLI(ResourceID BKPEDKGBAEF) { }

	// RVA: 0x61CF9D8 Offset: 0x61CF9D8 VA: 0x61CF9D8
	private void EGGENLCCBNL(string NMIKHANELEF) { }

	// RVA: 0x61CF588 Offset: 0x61CF588 VA: 0x61CF588
	private void OKDHCFCDILD() { }

	// RVA: 0x61CFC6C Offset: 0x61CFC6C VA: 0x61CFC6C
	public void PlayDeadJSGhostCapture() { }

	// RVA: 0x61CFEBC Offset: 0x61CFEBC VA: 0x61CFEBC
	public void StopDeadJSGhostCapture() { }

	// RVA: 0x61CFF18 Offset: 0x61CFF18 VA: 0x61CFF18
	public void CancelDeadJSGhostCapture() { }

	// RVA: 0x61CFFE4 Offset: 0x61CFFE4 VA: 0x61CFFE4
	private void PODNPDPHLEA(uint EIECGJDANGA, bool CFCJDKADMHO, Object NIJFPAELNGO) { }

	// RVA: 0x61D01DC Offset: 0x61D01DC VA: 0x61D01DC
	private void GEIBLPBCBCO(float OBIFJALCHCC) { }

	// RVA: 0x61D0440 Offset: 0x61D0440 VA: 0x61D0440
	private void MJLCGIIOLFF() { }

	// RVA: 0x61CEF0C Offset: 0x61CEF0C VA: 0x61CEF0C
	private bool OFFCGBKDDGI() { }

	// RVA: 0x61CF294 Offset: 0x61CF294 VA: 0x61CF294
	private void DFELOMAFFCD() { }

	// RVA: 0x61D04BC Offset: 0x61D04BC VA: 0x61D04BC
	public void SetMoveRequest(Vector3 OIKPMIBBHDF, bool NPJBPFHKPKB, bool CFJMKNDAPLO, bool KBEEECBGJCF) { }

	// RVA: 0x61D0588 Offset: 0x61D0588 VA: 0x61D0588
	public void SetMoveProfile(float OOEIEKDJPIP, float EKGEEEFGOCE, float BMLMCCMHPEC, float BAODOMCHOLJ) { }

	// RVA: 0x61D062C Offset: 0x61D062C VA: 0x61D062C
	public void RunLocalFrame(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x61D1374 Offset: 0x61D1374 VA: 0x61D1374
	private void LKAGBEBPKLN() { }

	// RVA: 0x61D1440 Offset: 0x61D1440 VA: 0x61D1440
	internal void CCNNANHADPH() { }

	// RVA: 0x61D158C Offset: 0x61D158C VA: 0x61D158C
	private void JANOKOMDLJE(Quaternion JEOAGNPFKGB) { }

	// RVA: 0x61D1654 Offset: 0x61D1654 VA: 0x61D1654
	private void MCHKDNLNINI(Quaternion JEOAGNPFKGB, uint FKMHGFEBNCM) { }

	// RVA: 0x61D17C4 Offset: 0x61D17C4 VA: 0x61D17C4
	private void OPOMKHKFGOI() { }

	// RVA: 0x61D18F8 Offset: 0x61D18F8 VA: 0x61D18F8 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x61D1D54 Offset: 0x61D1D54 VA: 0x61D1D54 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x61D29F0 Offset: 0x61D29F0 VA: 0x61D29F0 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x61D2B7C Offset: 0x61D2B7C VA: 0x61D2B7C
	public void RegisterCameraModeVisibilityEvent() { }

	// RVA: 0x61CF5F4 Offset: 0x61CF5F4 VA: 0x61CF5F4 Slot: 89
	public bool IsVisibleToLocalViewer() { }

	// RVA: 0x61D2CA4 Offset: 0x61D2CA4 VA: 0x61D2CA4 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x61D2EA4 Offset: 0x61D2EA4 VA: 0x61D2EA4 Slot: 49
	public Vector3 GetCameraTrackableEntityPosition() { }

	// RVA: 0x61D2F08 Offset: 0x61D2F08 VA: 0x61D2F08 Slot: 50
	public Vector3 GetCameraTrackableEntityTopPosition() { }

	// RVA: 0x61D2FE8 Offset: 0x61D2FE8 VA: 0x61D2FE8 Slot: 51
	public Quaternion GetCameraTrackableEntityAimRotation() { }

	// RVA: 0x61D3058 Offset: 0x61D3058 VA: 0x61D3058 Slot: 52
	public Transform GetCameraTrackableEntityTransfrom() { }

	// RVA: 0x61D30C0 Offset: 0x61D30C0 VA: 0x61D30C0 Slot: 53
	public bool IsCameraTrackableEntityAlive() { }

	// RVA: 0x61CE408 Offset: 0x61CE408 VA: 0x61CE408
	private void BLONEOJFPKJ(NDIEJHIMDNM DKEBKBBOKPJ) { }

	// RVA: 0x61D4550 Offset: 0x61D4550 VA: 0x61D4550
	public void TeleportLogicPosition(Vector3 DLIMBEGFDEC) { }

	// RVA: 0x61D3520 Offset: 0x61D3520 VA: 0x61D3520
	private void PODGFOGFDDP() { }

	// RVA: 0x61D4740 Offset: 0x61D4740 VA: 0x61D4740
	private void OnTriggerEnter(Collider IOKLCGOOKLO) { }

	// RVA: 0x61D4D74 Offset: 0x61D4D74 VA: 0x61D4D74
	private void OnTriggerExit(Collider IOKLCGOOKLO) { }

	// RVA: 0x61D497C Offset: 0x61D497C VA: 0x61D497C
	private void LOAEABFEPOF(Collider IOKLCGOOKLO, bool IBMGBFJHMAH) { }

	// RVA: 0x61D4E04 Offset: 0x61D4E04 VA: 0x61D4E04
	internal void KBLOJKMCEBC() { }

	[IDTag(1)]
	// RVA: 0x61D22CC Offset: 0x61D22CC VA: 0x61D22CC
	public void ForceLeaveAnomalyTrigger() { }

	[IDTag(0)]
	// RVA: 0x61D51E0 Offset: 0x61D51E0 VA: 0x61D51E0
	public void ForceLeaveAnomalyTrigger(LevelObjectJSGPAnomaly JAGJKPJEIAK) { }

	// RVA: 0x61D117C Offset: 0x61D117C VA: 0x61D117C
	private void BKPHBIOMPAF() { }

	// RVA: 0x61D546C Offset: 0x61D546C VA: 0x61D546C
	public void ForceLeaveMovePlatform() { }

	// RVA: 0x61D3734 Offset: 0x61D3734 VA: 0x61D3734
	private void NKDMCLLKEKF() { }

	// RVA: 0x61D55DC Offset: 0x61D55DC VA: 0x61D55DC
	private void PCJECKFPDFC() { }

	// RVA: 0x61C9568 Offset: 0x61C9568 VA: 0x61C9568
	public void RefreshModelPresentation() { }

	// RVA: 0x61D5718 Offset: 0x61D5718 VA: 0x61D5718 Slot: 81
	protected override void OnModelShowed() { }

	// RVA: 0x61D5CF4 Offset: 0x61D5CF4 VA: 0x61D5CF4 Slot: 82
	protected override void JJLPGKAAMEI() { }

	// RVA: 0x61D593C Offset: 0x61D593C VA: 0x61D593C
	private void OCLLELHMECA() { }

	// RVA: 0x61D3E80 Offset: 0x61D3E80 VA: 0x61D3E80
	private void HNGOBLILDEG() { }

	// RVA: 0x61D606C Offset: 0x61D606C VA: 0x61D606C
	public void SetFollowTarget(HMGPJFPFGNN CFIBGDPNLHI, bool NOFFOKALJPC = true) { }

	// RVA: 0x61D1A34 Offset: 0x61D1A34 VA: 0x61D1A34
	public void EnsureFollowAttached() { }

	// RVA: 0x61D6708 Offset: 0x61D6708 VA: 0x61D6708
	private Vector3 OKOPLPHBPKO() { }

	// RVA: 0x61D6AAC Offset: 0x61D6AAC VA: 0x61D6AAC
	private void JIKPGIKHNDK() { }

	// RVA: 0x61D68F0 Offset: 0x61D68F0 VA: 0x61D68F0
	private void PDFGNMNJDAI(Vector3 DDJNJHKNOED) { }

	// RVA: 0x61D6C1C Offset: 0x61D6C1C VA: 0x61D6C1C
	public void PlayFollowVisibilityVfx() { }

	// RVA: 0x61D21CC Offset: 0x61D21CC VA: 0x61D21CC
	private void IMNJBIBCIOA() { }

	// RVA: 0x61D224C Offset: 0x61D224C VA: 0x61D224C
	private void AJFMOJBPDBK() { }

	// RVA: 0x61D2330 Offset: 0x61D2330 VA: 0x61D2330
	public void ClearFollowTarget(bool HKKHBCEHHAM = true) { }

	// RVA: 0x61D0770 Offset: 0x61D0770 VA: 0x61D0770
	private void JPAGBJEHIAP() { }

	// RVA: 0x61D5A9C Offset: 0x61D5A9C VA: 0x61D5A9C
	private void HNJKGPGPHEE() { }

	// RVA: 0x61D5E2C Offset: 0x61D5E2C VA: 0x61D5E2C
	private void AAGBEFPLFNP() { }

	// RVA: 0x61D67E0 Offset: 0x61D67E0 VA: 0x61D67E0
	private void LAGNOJKJNLA() { }

	// RVA: 0x61D65A4 Offset: 0x61D65A4 VA: 0x61D65A4
	private static Player ALKJLIIEBIJ(HMGPJFPFGNN MGLNGCPFCNP) { }

	// RVA: 0x61CEA80 Offset: 0x61CEA80 VA: 0x61CEA80
	private void LJCJDDFLPCC(HIDAMPFLCHJ HKFDKOHDDEG) { }

	// RVA: 0x61D38E4 Offset: 0x61D38E4 VA: 0x61D38E4
	private bool LAHKEHKKPNM() { }

	// RVA: 0x61D6CF0 Offset: 0x61D6CF0 VA: 0x61D6CF0
	private static LevelMovePlatform NINONAOGIDD(uint EOPKEGHFIOD) { }

	// RVA: 0x61D3A44 Offset: 0x61D3A44 VA: 0x61D3A44
	private void DNEPAHEBEBP(uint NCDDKNLPCIA, Vector3 NAMFLEDCGNB, Quaternion OKGMOEJNIAC) { }

	// RVA: 0x61D47D0 Offset: 0x61D47D0 VA: 0x61D47D0
	private bool OPMLHMIEEEL(Collider IOKLCGOOKLO, bool IBMGBFJHMAH) { }

	// RVA: 0x61D6E08 Offset: 0x61D6E08 VA: 0x61D6E08
	private void BEEEFCDGMFF(LevelMovePlatform BIIOBHGCFCJ) { }

	// RVA: 0x61D6FEC Offset: 0x61D6FEC VA: 0x61D6FEC
	private void IECIJKHICPF(LevelMovePlatform BIIOBHGCFCJ) { }

	// RVA: 0x61D4194 Offset: 0x61D4194 VA: 0x61D4194
	private void HIFOGLCHBEH() { }

	// RVA: 0x61D2878 Offset: 0x61D2878 VA: 0x61D2878
	private void CEMFPFNNPEF() { }

	// RVA: 0x61D0C08 Offset: 0x61D0C08 VA: 0x61D0C08
	private void ENOAINEJJGC() { }

	// RVA: 0x61D0FA4 Offset: 0x61D0FA4 VA: 0x61D0FA4
	private void CEJOOGMEJJO() { }

	// RVA: 0x61D75DC Offset: 0x61D75DC VA: 0x61D75DC
	private void HDMMIKGGJON() { }

	// RVA: 0x61D7224 Offset: 0x61D7224 VA: 0x61D7224
	private void AGFKHKOPEBI(LevelMovePlatform BIIOBHGCFCJ) { }

	// RVA: 0x61D7418 Offset: 0x61D7418 VA: 0x61D7418
	private void NABEHFCKFBD(LevelMovePlatform BIIOBHGCFCJ) { }

	// RVA: 0x61D7524 Offset: 0x61D7524 VA: 0x61D7524
	private LevelMovePlatform OJCJDBDPDGN() { }

	// RVA: 0x61D31B4 Offset: 0x61D31B4 VA: 0x61D31B4
	private static void FLCIDEMBOGD(uint NCDDKNLPCIA, MFIFPHKCDAB DDJNJHKNOED, EIAKNGOKEOJ PKBAEGBAOEG, MFIFPHKCDAB BBCGLIMFBBM, EIAKNGOKEOJ MDIMKDJGGDP, Vector3 DJOEFKMCINA, Quaternion EOOJOEDFHIE, out Vector3 NAMFLEDCGNB, out Quaternion OKGMOEJNIAC) { }

	// RVA: 0x61D0934 Offset: 0x61D0934 VA: 0x61D0934
	private void IBPJMJFHHKM() { }

	// RVA: 0x61D7818 Offset: 0x61D7818 VA: 0x61D7818
	private void GKMDIAGKACB() { }

	// RVA: 0x61D26CC Offset: 0x61D26CC VA: 0x61D26CC
	private void IFKAOGJPKFM() { }

	// RVA: 0x61D787C Offset: 0x61D787C VA: 0x61D787C
	public void .ctor() { }

	// RVA: 0x61D7B18 Offset: 0x61D7B18 VA: 0x61D7B18
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x61D7B20 Offset: 0x61D7B20 VA: 0x61D7B20
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x61D7B28 Offset: 0x61D7B28 VA: 0x61D7B28
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x61D7B30 Offset: 0x61D7B30 VA: 0x61D7B30
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x61D7B38 Offset: 0x61D7B38 VA: 0x61D7B38
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x61D7B40 Offset: 0x61D7B40 VA: 0x61D7B40
	public void <>iFixBaseProxy_OnModelShowed() { }

	// RVA: 0x61D7B48 Offset: 0x61D7B48 VA: 0x61D7B48
	public void <>iFixBaseProxy_JJLPGKAAMEI() { }
}
