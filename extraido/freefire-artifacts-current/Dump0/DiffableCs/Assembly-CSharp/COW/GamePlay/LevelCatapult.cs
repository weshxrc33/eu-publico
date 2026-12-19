// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelCatapult : BaseLevelObject // TypeDefIndex: 35410
{

	// Fields
	private HMGPJFPFGNN JDDGEGLJPPD; // 0x138
	public Transform InCatapultPosition; // 0x150
	public Transform OutCatapultPosition; // 0x158
	[HideInInspector]
	public Vector3 originalForward; // 0x160
	public Transform BoardRoot; // 0x170
	public Transform HorizontalRotRoot; // 0x178
	public Transform VerticalRotRoot; // 0x180
	public Transform ChargingEffectAnchor; // 0x188
	private Collider HKBIKDJLIND; // 0x190
	private uint MINHOHHHBAN; // 0x198
	private uint EMOGDAAGPOM; // 0x19C
	private AudioPlaybackParams_Unity EMAPLKEMGLM; // 0x1A0
	private GameObject HPDNHPACMGM; // 0x1A8
	private GameObject ADEEEKHJBOJ; // 0x1B0
	private GameObject NANDDMNNIMF; // 0x1B8
	private GameObject DMLFADDGEKH; // 0x1C0
	private EntityVisualEffectManager DCFAOPJDGAN; // 0x1C8
	private uint EPCOCNAPGJC; // 0x1D0
	private uint GNJENANNJMF; // 0x1D4
	private float IPPHIFLHNGJ; // 0x1D8
	private VisualInstanceHolder DJIEFNCEDCJ; // 0x1E0
	private bool LJFPNNNBKLO; // 0x1E8
	private bool EJJFJELNLBA; // 0x1E9
	private bool FFNLJOOEIEK; // 0x1EA
	private Vector3 EGEPFCILGLA; // 0x1EC
	private bool HHOJCGJNDFK; // 0x1F8
	private int BLFMIEKINFJ; // 0x1FC
	private readonly List<Renderer> GDKGDLBBONA; // 0x200
	private readonly List<Collider> GAGGEDNPNEN; // 0x208
	private bool BMMBDGDJPIA; // 0x210
	private bool NJMOFAJAHFI; // 0x211
	private ResourceID BOPJBHAFCOC; // 0x214
	private uint MEBHJBJIPHP; // 0x218
	private bool OLDGHOENOED; // 0x21C
	public bool m_ShowGizmos; // 0x21D
	public GameObject m_DestroyEffect; // 0x220
	public GameObject[] m_TimesEffects; // 0x228
	private OMDOLGHHCIC DBAJKPFAMKG; // 0x230
	private uint JFJMIBENNBJ; // 0x238
	private const float ALPJBNOKCIG = 3;
	private uint IJOFKKIIBHL; // 0x23C
	private UGCHandCatapultRepItem BMMHLKCHKON; // 0x240
	protected uint AILBGIAMODD; // 0x248
	private LevelCatapult.HHNEGILJGCA IDAGHNBHDMD; // 0x250
	private uint GOBALKFBGKI; // 0x258
	private LevelCatapult.HHNEGILJGCA HKJCCFJOMJE; // 0x260
	private Vector3 BHMFPJHMHEA; // 0x268
	private Vector3 MDCMMCHKGDO; // 0x274
	private Vector3 JHLAIIPMKBG; // 0x280
	private bool GOCGBENPACL; // 0x28C
	private Quaternion CFGEHHOLBGP; // 0x290
	private const float DNPMCGJFJBL = 3;
	public float RotHorizontalRangeMinAngle; // 0x2A0
	public float RotHorizontalRangeMaxAngle; // 0x2A4
	public float OriginalForwardAngle; // 0x2A8
	[CompilerGenerated]
	private bool <HPDPEAHPGKC>k__BackingField; // 0x2AC

	// Properties
	public bool LCCAEKMHNMP { get; }
	private ResourceID DKFICNEHBON { get; }
	private ResourceID INLFIPGOBMI { get; }
	private ResourceID FHIAHICBJHB { get; }
	public bool JKMPIJDAPCH { get; }
	public bool FLFLMOFANKN { get; }
	public Vector3 HLEBCAHAPKO { get; set; }
	public Quaternion ALKNLENLMEO { get; set; }
	public int GBAIBIPGBON { get; }
	public bool GLBOAJCAIAP { get; set; }

	// Methods

	// RVA: 0x626D7F8 Offset: 0x626D7F8 VA: 0x626D7F8
	public bool get_UsesNipModels() { }

	// RVA: 0x626D870 Offset: 0x626D870 VA: 0x626D870
	private ResourceID HGFGDAHNPLP() { }

	// RVA: 0x626D950 Offset: 0x626D950 VA: 0x626D950
	private ResourceID LBCHACNMJMK() { }

	// RVA: 0x626DA30 Offset: 0x626DA30 VA: 0x626DA30
	private ResourceID MBLNMCLPDJF() { }

	// RVA: 0x626DB10 Offset: 0x626DB10 VA: 0x626DB10
	public bool get_IsAbsorb() { }

	// RVA: 0x626DB68 Offset: 0x626DB68 VA: 0x626DB68
	public UGCHandCatapultRepItem GetUGCHandCatapultRepItem() { }

	// RVA: 0x626DBC0 Offset: 0x626DBC0 VA: 0x626DBC0
	public bool get_IsProp() { }

	// RVA: 0x626DC18 Offset: 0x626DC18 VA: 0x626DC18
	public HMGPJFPFGNN PIDInCatapult() { }

	// RVA: 0x626DC90 Offset: 0x626DC90 VA: 0x626DC90
	public Vector3 get_AbsoluteForward() { }

	// RVA: 0x626DCF4 Offset: 0x626DCF4 VA: 0x626DCF4
	public void set_AbsoluteForward(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x626E0B0 Offset: 0x626E0B0 VA: 0x626E0B0
	public Quaternion get_AbsoluteRotation() { }

	// RVA: 0x626E118 Offset: 0x626E118 VA: 0x626E118
	public void set_AbsoluteRotation(Quaternion JMBIHKHIHFF) { }

	// RVA: 0x626DDF8 Offset: 0x626DDF8 VA: 0x626DDF8
	private void KGFOBMIKICD() { }

	// RVA: 0x626E554 Offset: 0x626E554 VA: 0x626E554 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x626E658 Offset: 0x626E658 VA: 0x626E658 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x626F9D0 Offset: 0x626F9D0 VA: 0x626F9D0
	public void Init(uint OFHHJCMGMFN, uint LMNKMMFJEMN) { }

	// RVA: 0x626FC5C Offset: 0x626FC5C VA: 0x626FC5C
	public void SetAbsorb(bool CCNIKFPOLPO) { }

	// RVA: 0x626EE24 Offset: 0x626EE24 VA: 0x626EE24
	public int get_AvailibleTimes() { }

	// RVA: 0x626FCC4 Offset: 0x626FCC4 VA: 0x626FCC4 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x626FEE8 Offset: 0x626FEE8 VA: 0x626FEE8 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x626FF48 Offset: 0x626FF48 VA: 0x626FF48
	private void JFGCKIMHEIA(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x62701CC Offset: 0x62701CC VA: 0x62701CC
	private void CEGOLDNOKDI(int AFLOKFJINHC, int PJNPMDCNNCA) { }

	// RVA: 0x627052C Offset: 0x627052C VA: 0x627052C
	private void EHPHADOKPJP() { }

	// RVA: 0x6270680 Offset: 0x6270680 VA: 0x6270680
	private void CCMEHBMAKJM() { }

	// RVA: 0x6270278 Offset: 0x6270278 VA: 0x6270278
	private bool NPALAABELPP() { }

	// RVA: 0x6270700 Offset: 0x6270700 VA: 0x6270700
	private void CECLMCPLNHE() { }

	// RVA: 0x62709E0 Offset: 0x62709E0 VA: 0x62709E0
	private LevelObjectBlackHole HKBAFDGDNLO() { }

	// RVA: 0x627045C Offset: 0x627045C VA: 0x627045C
	private JNJLAPKHPHP HFGIIEKHKLC() { }

	// RVA: 0x6270CF0 Offset: 0x6270CF0 VA: 0x6270CF0 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x627166C Offset: 0x627166C VA: 0x627166C Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6271744 Offset: 0x6271744 VA: 0x6271744 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x626EC54 Offset: 0x626EC54 VA: 0x626EC54
	public void CalculateHorizontalRotationRange() { }

	// RVA: 0x62717CC Offset: 0x62717CC VA: 0x62717CC
	public void PushSyncState(Quaternion HFJDFOGGNOL, uint OPDKCEKJAFJ) { }

	// RVA: 0x62718E8 Offset: 0x62718E8 VA: 0x62718E8 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6271D0C Offset: 0x6271D0C VA: 0x6271D0C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6271D94 Offset: 0x6271D94 VA: 0x6271D94 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x62724E8 Offset: 0x62724E8 VA: 0x62724E8
	private bool NIGMNFMOIHD(Player GMDLNNBJEIN) { }

	// RVA: 0x6272B6C Offset: 0x6272B6C VA: 0x6272B6C
	private void KPBPCKOJBCN() { }

	// RVA: 0x6272DA0 Offset: 0x6272DA0 VA: 0x6272DA0
	private void ENDGCLFAIJJ(Vector3 NDGLAHAGMGE, HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x6272850 Offset: 0x6272850 VA: 0x6272850
	private void OEMLEBOOCEO(Player GMDLNNBJEIN, bool BEPAOMHJAPD) { }

	// RVA: 0x6273170 Offset: 0x6273170 VA: 0x6273170 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x62742C8 Offset: 0x62742C8 VA: 0x62742C8
	private void OMABEBDIKDE() { }

	[CompilerGenerated]
	// RVA: 0x62744C4 Offset: 0x62744C4 VA: 0x62744C4
	public bool get_IsWaitingForLaunch() { }

	[CompilerGenerated]
	// RVA: 0x62744CC Offset: 0x62744CC VA: 0x62744CC
	public void set_IsWaitingForLaunch(bool JMBIHKHIHFF) { }

	// RVA: 0x62744D4 Offset: 0x62744D4 VA: 0x62744D4
	public void PrepareLaunch() { }

	// RVA: 0x6271350 Offset: 0x6271350 VA: 0x6271350
	private void EPDFOHPHFOD() { }

	// RVA: 0x6271408 Offset: 0x6271408 VA: 0x6271408
	private void GHJKDFLEJLB() { }

	// RVA: 0x6274DF8 Offset: 0x6274DF8 VA: 0x6274DF8
	private void NMDEKDGNDCL() { }

	// RVA: 0x6272654 Offset: 0x6272654 VA: 0x6272654
	internal void PFKAINIAHJI(Player DKJHHNCOGOJ, uint ADMNDAPJDJN, byte CCFELNPKLMG) { }

	// RVA: 0x6274F00 Offset: 0x6274F00 VA: 0x6274F00
	private void AIMFIABMPOG(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x62749EC Offset: 0x62749EC VA: 0x62749EC
	public void RealLaunch() { }

	// RVA: 0x62714BC Offset: 0x62714BC VA: 0x62714BC
	private void DBJAIPHLGDO() { }

	// RVA: 0x6275634 Offset: 0x6275634 VA: 0x6275634
	private void GNEPILGAKAK() { }

	// RVA: 0x62740FC Offset: 0x62740FC VA: 0x62740FC
	private void NNBLFLJONCO() { }

	// RVA: 0x6275818 Offset: 0x6275818 VA: 0x6275818
	private void MHNCMBKJNBM() { }

	// RVA: 0x6274088 Offset: 0x6274088 VA: 0x6274088
	private void BEFHHACNJJG() { }

	// RVA: 0x6274210 Offset: 0x6274210 VA: 0x6274210
	private void PHJMDGICELE() { }

	// RVA: 0x6272F18 Offset: 0x6272F18 VA: 0x6272F18
	private void BBNKFGPGCJL() { }

	// RVA: 0x62730C8 Offset: 0x62730C8 VA: 0x62730C8
	private void EHHKEBMCFOJ() { }

	// RVA: 0x626E2F4 Offset: 0x626E2F4 VA: 0x626E2F4
	private void KNJGJMEEIGP() { }

	// RVA: 0x626E4AC Offset: 0x626E4AC VA: 0x626E4AC
	private void BIJFKCCHEBA() { }

	// RVA: 0x627159C Offset: 0x627159C VA: 0x627159C
	private void OOEKGKEAFCO() { }

	// RVA: 0x627489C Offset: 0x627489C VA: 0x627489C
	private void DONHFJHKCFD() { }

	// RVA: 0x6275A34 Offset: 0x6275A34 VA: 0x6275A34 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x6275BAC Offset: 0x6275BAC VA: 0x6275BAC
	private void GMOGBBENJPI(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x626F850 Offset: 0x626F850 VA: 0x626F850
	private void LLCABMMPKAM(bool PKDCMPPAHPC) { }

	// RVA: 0x626EB5C Offset: 0x626EB5C VA: 0x626EB5C
	internal void EIOILJMIMHN() { }

	// RVA: 0x6275D70 Offset: 0x6275D70 VA: 0x6275D70
	private void DHNDOBOBGPG() { }

	// RVA: 0x626EF34 Offset: 0x626EF34 VA: 0x626EF34
	private void ALDLJNDJAEH() { }

	// RVA: 0x6275F4C Offset: 0x6275F4C VA: 0x6275F4C
	private void IEBPCGBDFHI(uint EIECGJDANGA, bool OMONHFKDODH, Object NMIDIEOBGPJ) { }

	// RVA: 0x62760C0 Offset: 0x62760C0 VA: 0x62760C0
	private void DDPHNLIBPCF(GameObject NKIMHOHELFB) { }

	// RVA: 0x6276168 Offset: 0x6276168 VA: 0x6276168
	private void OACKENHBPFG(PropCatapult KKCFIMHODJH) { }

	// RVA: 0x6276ADC Offset: 0x6276ADC VA: 0x6276ADC
	private void MMLNDMFANNL(uint EIECGJDANGA, bool OMONHFKDODH, Object NMIDIEOBGPJ) { }

	// RVA: 0x6276C64 Offset: 0x6276C64 VA: 0x6276C64
	private void MHFFALLMAOC(uint EIECGJDANGA, bool OMONHFKDODH, Object NMIDIEOBGPJ) { }

	// RVA: 0x6276DEC Offset: 0x6276DEC VA: 0x6276DEC
	private void HEDAGNELOIM() { }

	// RVA: 0x6270F34 Offset: 0x6270F34 VA: 0x6270F34
	private void NCJJEKKHAJK() { }

	// RVA: 0x62752C4 Offset: 0x62752C4 VA: 0x62752C4
	private void LEPMHMECBFK(GameObject APLOHOJKLAG, ResourceID MLJDBBLAPNN) { }

	// RVA: 0x62754AC Offset: 0x62754AC VA: 0x62754AC
	private void HKGIKGPDMGA(ResourceID IJNPKCNDFGJ, GameObject APLOHOJKLAG) { }

	// RVA: 0x6277068 Offset: 0x6277068 VA: 0x6277068 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x6277170 Offset: 0x6277170 VA: 0x6277170
	public void .ctor() { }

	// RVA: 0x62773E4 Offset: 0x62773E4 VA: 0x62773E4
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x62773EC Offset: 0x62773EC VA: 0x62773EC
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x62773F4 Offset: 0x62773F4 VA: 0x62773F4
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x62773FC Offset: 0x62773FC VA: 0x62773FC
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x6277404 Offset: 0x6277404 VA: 0x6277404
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x627740C Offset: 0x627740C VA: 0x627740C
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x6277414 Offset: 0x6277414 VA: 0x6277414
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x627741C Offset: 0x627741C VA: 0x627741C
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x6277424 Offset: 0x6277424 VA: 0x6277424
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x627742C Offset: 0x627742C VA: 0x627742C
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x6277434 Offset: 0x6277434 VA: 0x6277434
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x627743C Offset: 0x627743C VA: 0x627743C
	public void <>iFixBaseProxy_RecycleForInGameReload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HHNEGILJGCA : ShadowStateBase // TypeDefIndex: 35408
{

	// Fields
	public Quaternion NAOHCOCPGBI; // 0x24
	public Quaternion EENNOFPPBCF; // 0x34

	// Methods

	// RVA: 0x6277444 Offset: 0x6277444 VA: 0x6277444
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum KNKLDNCIMOG // TypeDefIndex: 35409
{

	// Fields
	public int value__; // 0x0
	public const LevelCatapult.KNKLDNCIMOG SYNC = 0;
	public const LevelCatapult.KNKLDNCIMOG SYNCLIST = 1;
	public const LevelCatapult.KNKLDNCIMOG GET_IN = 2;
	public const LevelCatapult.KNKLDNCIMOG GET_OUT = 3;
	public const LevelCatapult.KNKLDNCIMOG LAUNCH = 4;
	public const LevelCatapult.KNKLDNCIMOG DESTORY = 5;
	public const LevelCatapult.KNKLDNCIMOG ADD = 6;
}
