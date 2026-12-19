// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelContainerBase : BaseLevelObject, IPVSItemActive // TypeDefIndex: 35441
{

	// Fields
	public static LevelContainerBase.KODEDPNKKGK levelContainerActionAdd; // 0x0
	public static LevelContainerBase.NLKNDFGJOJG levelContainerActionDel; // 0x8
	public static LevelContainerBase.NDBJMHPOOMB levelContainerActionUpdate; // 0x10
	public static LevelContainerBase.ELHCONFIFAD levelContainerActionAddContainer; // 0x18
	public static LevelContainerBase.IFEJOJAEGIM levelContainerActionDelContainer; // 0x20
	public static LevelContainerBase.LDKNICEJELF levelContainerActionUpdateLaser; // 0x28
	public static LevelContainerBase.LKLIOMPGDHN levelContainerActionPickContainer; // 0x30
	public float concentricRadiusMin; // 0x138
	public float concentricRadiusMax; // 0x13C
	protected List<BJIJPAFGAEG> PABFNFNFIEO; // 0x140
	protected List<BJIJPAFGAEG> KPAFFBJJIIG; // 0x148
	protected ObjectPool<BJIJPAFGAEG> JKPPBEBJJHM; // 0x150
	protected List<BJIJPAFGAEG> EELBFLMDBPN; // 0x158
	protected bool IOLOIBGCGJG; // 0x160
	public BJIJPAFGAEG DeletedPickup; // 0x168
	protected bool FBKFHMLDPII; // 0x170
	protected bool LCKEJOBIMNF; // 0x171
	protected List<MeshRenderer> DJMJECPPMIF; // 0x178
	protected bool NCMBPJCNLOE; // 0x180
	protected BoxCollider MPALMOEHKCA; // 0x188
	public byte m_ContainerType; // 0x190
	private bool NGHBFOPNADC; // 0x191
	public bool NeedAttachModel; // 0x192
	protected bool IGHGMHJFOKK; // 0x193
	protected bool BKJCKNAPEKJ; // 0x194
	private BJIJPAFGAEG.BLHPNJHHJJL BJHPDMACFAE; // 0x198
	private static List<MeshRenderer> ICNODEKCODJ; // 0x38
	public static Vector3 DEFAULT_SIZE; // 0x40

	// Properties
	protected BoxCollider ALBNCCNILPB { get; }
	public byte JMFFDKEFNHD { get; set; }
	public bool BBDLJOGFOGH { get; set; }

	// Methods

	// RVA: 0x628EC78 Offset: 0x628EC78 VA: 0x628EC78
	protected BoxCollider LMCJBLICMCE() { }

	// RVA: 0x628ED74 Offset: 0x628ED74 VA: 0x628ED74
	public byte get_ContainerType() { }

	// RVA: 0x628EDCC Offset: 0x628EDCC VA: 0x628EDCC
	public void set_ContainerType(byte JMBIHKHIHFF) { }

	// RVA: 0x628EE30 Offset: 0x628EE30 VA: 0x628EE30
	public bool get_InWater() { }

	// RVA: 0x628EE88 Offset: 0x628EE88 VA: 0x628EE88
	public void set_InWater(bool JMBIHKHIHFF) { }

	// RVA: 0x628EEE8 Offset: 0x628EEE8 VA: 0x628EEE8 Slot: 90
	protected virtual ResourceID BMHJPAJPILC() { }

	// RVA: 0x628EF9C Offset: 0x628EF9C VA: 0x628EF9C
	public int GetCount() { }

	// RVA: 0x628F01C Offset: 0x628F01C VA: 0x628F01C
	public List<BJIJPAFGAEG> GetPickUpList() { }

	// RVA: 0x628F074 Offset: 0x628F074 VA: 0x628F074
	public List<BJIJPAFGAEG> GetPickUpCombineList() { }

	// RVA: 0x628F4F8 Offset: 0x628F4F8 VA: 0x628F4F8
	public BJIJPAFGAEG ContainsPickupByItemDataID(uint BIMIIANNFND, out Vector3 FEDBGNPNDHN) { }

	// RVA: 0x628F790 Offset: 0x628F790 VA: 0x628F790 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x628F7F4 Offset: 0x628F7F4 VA: 0x628F7F4 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x628F858 Offset: 0x628F858 VA: 0x628F858
	protected void FEMAMMMGBAE(HMGPJFPFGNN GKFOKLIPABA) { }

	// RVA: 0x628FBD8 Offset: 0x628FBD8 VA: 0x628FBD8
	protected void GGLJLOAAPFO(uint OFHHJCMGMFN, uint KBIIDBAKGBJ, HMGPJFPFGNN GKFOKLIPABA) { }

	// RVA: 0x6290080 Offset: 0x6290080 VA: 0x6290080 Slot: 91
	protected virtual void AOEBHEIGGJO(bool JHPDJCLHCJF = true) { }

	// RVA: 0x62903B8 Offset: 0x62903B8 VA: 0x62903B8 Slot: 92
	protected virtual void MENDGGHPKBI() { }

	// RVA: 0x62901EC Offset: 0x62901EC VA: 0x62901EC
	protected void ENDACBALGDI() { }

	// RVA: 0x6290830 Offset: 0x6290830 VA: 0x6290830 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x62908A0 Offset: 0x62908A0 VA: 0x62908A0
	public void Init(DJPPHMNBDGN NFGODEOKJDM, uint MGLNGCPFCNP) { }

	// RVA: 0x6290A3C Offset: 0x6290A3C VA: 0x6290A3C Slot: 74
	protected override void PreRegister() { }

	// RVA: 0x6290958 Offset: 0x6290958 VA: 0x6290958
	protected void GFBHGCFNJIF() { }

	// RVA: 0x6290544 Offset: 0x6290544 VA: 0x6290544
	protected void JBMMFFPCDHK() { }

	// RVA: 0x6290AC8 Offset: 0x6290AC8 VA: 0x6290AC8 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x6290CCC Offset: 0x6290CCC VA: 0x6290CCC
	protected Vector3 EMKHKHPCPMI(Vector3 ENGPMANLEAP) { }

	// RVA: 0x6290FE8 Offset: 0x6290FE8 VA: 0x6290FE8 Slot: 93
	protected virtual void NCCEAOAHGKJ(BJIJPAFGAEG CMEICAHBBDE, uint FOJGBPIKPAM = 520093696, bool GNDKMLBENBN = false, bool MFEGCJKOENA = false) { }

	// RVA: 0x629107C Offset: 0x629107C VA: 0x629107C Slot: 94
	protected virtual void IAJAHFBFBOL(BJIJPAFGAEG CMEICAHBBDE, uint KBIIDBAKGBJ) { }

	// RVA: 0x62910EC Offset: 0x62910EC VA: 0x62910EC
	protected void GPPNMHDNJPH(GameObject APLOHOJKLAG) { }

	// RVA: 0x62912C0 Offset: 0x62912C0 VA: 0x62912C0
	public static void DelAnimInWater(GameObject APLOHOJKLAG) { }

	// RVA: 0x6291410 Offset: 0x6291410 VA: 0x6291410
	public void InitAttachModel(ref BJIJPAFGAEG CMEICAHBBDE, bool BPPJJFNHGFB = false) { }

	// RVA: 0x6291DFC Offset: 0x6291DFC VA: 0x6291DFC
	protected void ILCANCKCDEK(GameObject BEJLLMGDBOM, BJIJPAFGAEG CMEICAHBBDE, bool BPPJJFNHGFB) { }

	// RVA: 0x62923E4 Offset: 0x62923E4 VA: 0x62923E4 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x629246C Offset: 0x629246C VA: 0x629246C Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x6292B60 Offset: 0x6292B60 VA: 0x6292B60 Slot: 95
	protected virtual void IJADCOHKFPI() { }

	// RVA: 0x629206C Offset: 0x629206C VA: 0x629206C
	public void AddRenderers(GameObject CDHOHPLEAOL) { }

	// RVA: 0x6292E04 Offset: 0x6292E04 VA: 0x6292E04
	public void RemoveRenderers(GameObject CDHOHPLEAOL) { }

	// RVA: 0x6290600 Offset: 0x6290600 VA: 0x6290600 Slot: 89
	public void SetRenderersActive(bool PBBCLKAALFD) { }

	// RVA: 0x629311C Offset: 0x629311C VA: 0x629311C
	public void SetSize(Vector3 GELNLKIDGKK, float AOPALMEOHHB, float PFHEKLJNMEE) { }

	// RVA: 0x6293254 Offset: 0x6293254 VA: 0x6293254
	public void SetTriggerEnable(bool NKJBGGDEANL) { }

	// RVA: 0x629334C Offset: 0x629334C VA: 0x629334C
	public static string GetNameTag(byte FOIHIKANLGI) { }

	// RVA: 0x6293570 Offset: 0x6293570 VA: 0x6293570
	public static DJPPHMNBDGN GetLevelObjectType(byte FOIHIKANLGI) { }

	// RVA: 0x62935F0 Offset: 0x62935F0 VA: 0x62935F0
	public static BJIJPAFGAEG MapMsgid2PickUp(uint MABNMDCDBOG, uint HFFIPEHBHAI, uint MDAPKEGMOFA, byte NFGODEOKJDM, uint GBCHBJHILKO = 0, ushort FMNHHJEMMDG = 0, uint BKFFOENOPOK = 0, uint MLOBIOPODPN = 0, uint DKFMGIMBHLD = 0, string HJECHGABIOD = "", byte NKBLIHNKCKK = 0, bool EMIHDLLECPN = false) { }

	[IDTag(0)]
	// RVA: 0x629373C Offset: 0x629373C VA: 0x629373C
	internal static bool LMJEGCEIKDD(List<CIJEDMCLMMH> PMKBJNJGIMC, uint CPCIOAEIGEH, HMGPJFPFGNN CALPIFAPLGJ) { }

	[IDTag(1)]
	// RVA: 0x6293A08 Offset: 0x6293A08 VA: 0x6293A08
	internal static bool LMJEGCEIKDD(HMGPJFPFGNN FNDMJFLIGGN, uint CPCIOAEIGEH, HMGPJFPFGNN CALPIFAPLGJ) { }

	[IDTag(0)]
	// RVA: 0x6293BF8 Offset: 0x6293BF8 VA: 0x6293BF8
	internal static bool AGDCOPOMLEC(List<CIJEDMCLMMH> PMKBJNJGIMC, uint CPCIOAEIGEH, HMGPJFPFGNN CALPIFAPLGJ) { }

	[IDTag(1)]
	// RVA: 0x6293E4C Offset: 0x6293E4C VA: 0x6293E4C
	internal static bool AGDCOPOMLEC(HMGPJFPFGNN FNDMJFLIGGN, HMGPJFPFGNN CALPIFAPLGJ) { }

	// RVA: 0x6294034 Offset: 0x6294034 VA: 0x6294034
	public bool IsLootContainer() { }

	// RVA: 0x629409C Offset: 0x629409C VA: 0x629409C
	public void .ctor() { }

	// RVA: 0x62941B8 Offset: 0x62941B8 VA: 0x62941B8
	private static void .cctor() { }

	// RVA: 0x6294460 Offset: 0x6294460 VA: 0x6294460
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x6294468 Offset: 0x6294468 VA: 0x6294468
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x6294470 Offset: 0x6294470 VA: 0x6294470
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x6294478 Offset: 0x6294478 VA: 0x6294478
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x6294480 Offset: 0x6294480 VA: 0x6294480
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x6294488 Offset: 0x6294488 VA: 0x6294488
	public void <>iFixBaseProxy_PreRegister() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public abstract class AEOHPAGCKOH // TypeDefIndex: 35433
{

	// Fields
	public OEPHPKPNBEC PNMDDDFOILN; // 0x10

	// Methods

	// RVA: 0x6294490 Offset: 0x6294490 VA: 0x6294490
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class KODEDPNKKGK : LevelContainerBase.AEOHPAGCKOH // TypeDefIndex: 35434
{

	// Fields
	public uint KBIIDBAKGBJ; // 0x14
	public uint OFHHJCMGMFN; // 0x18
	public uint MDAPKEGMOFA; // 0x1C
	public FPDCHHGADBE CPJIBNMJADJ; // 0x20
	public int CMHBCPJHPPN; // 0x28
	public byte FOIHIKANLGI; // 0x2C
	public ushort FMNHHJEMMDG; // 0x2E
	public bool BBDLJOGFOGH; // 0x30
	public uint DJBDNFLOLGI; // 0x34
	public uint PLBFNBKILJM; // 0x38
	public uint MLOBIOPODPN; // 0x3C
	public string HJECHGABIOD; // 0x40
	public byte NKBLIHNKCKK; // 0x48
	public bool EMIHDLLECPN; // 0x49

	// Methods

	// RVA: 0x6294498 Offset: 0x6294498 VA: 0x6294498
	public LevelContainerBase.AEOHPAGCKOH ABHCFALJGHO(OEPHPKPNBEC DCCJNGLBDCG, uint BFLGDMDPLCA, uint DJJIKEJCNJG, uint OEOINLLJIOL, FPDCHHGADBE CGBFKGHCDGL, int CPOGAAMIBCD = 0, byte ICHJJIEOEBG = 255, ushort ONKJJIKMOFM = 0, bool PLNPDDDNPCF = false, uint LOFABNHLNNL = 0, uint GJLBKKFLLCN = 0, uint PKDFPEPFPBA = 0, string HJECHGABIOD = "", byte FELCENINGPA = 0, bool OCAJGLCDDNI = false) { }

	// RVA: 0x6294428 Offset: 0x6294428 VA: 0x6294428
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NLKNDFGJOJG : LevelContainerBase.AEOHPAGCKOH // TypeDefIndex: 35435
{

	// Fields
	public uint KBIIDBAKGBJ; // 0x14
	public uint OFHHJCMGMFN; // 0x18
	public uint MDAPKEGMOFA; // 0x1C
	public HMGPJFPFGNN GKFOKLIPABA; // 0x20

	// Methods

	// RVA: 0x6294604 Offset: 0x6294604 VA: 0x6294604
	public LevelContainerBase.AEOHPAGCKOH ABHCFALJGHO(OEPHPKPNBEC DCCJNGLBDCG, uint BFLGDMDPLCA, uint DJJIKEJCNJG, uint OEOINLLJIOL, uint CPOGAAMIBCD = 0) { }

	// RVA: 0x6294430 Offset: 0x6294430 VA: 0x6294430
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NDBJMHPOOMB : LevelContainerBase.AEOHPAGCKOH // TypeDefIndex: 35436
{

	// Fields
	public object IMCIFJNAECJ; // 0x18

	// Methods

	// RVA: 0x6294714 Offset: 0x6294714 VA: 0x6294714
	public LevelContainerBase.AEOHPAGCKOH ABHCFALJGHO(OEPHPKPNBEC DCCJNGLBDCG, object BFLGDMDPLCA) { }

	// RVA: 0x6294438 Offset: 0x6294438 VA: 0x6294438
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ELHCONFIFAD : LevelContainerBase.AEOHPAGCKOH // TypeDefIndex: 35437
{

	// Fields
	public object IMCIFJNAECJ; // 0x18

	// Methods

	// RVA: 0x629479C Offset: 0x629479C VA: 0x629479C
	public LevelContainerBase.AEOHPAGCKOH ABHCFALJGHO(OEPHPKPNBEC DCCJNGLBDCG, object BFLGDMDPLCA) { }

	// RVA: 0x6294440 Offset: 0x6294440 VA: 0x6294440
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class IFEJOJAEGIM : LevelContainerBase.AEOHPAGCKOH // TypeDefIndex: 35438
{

	// Fields
	public HMGPJFPFGNN GKFOKLIPABA; // 0x18

	// Methods

	// RVA: 0x6294824 Offset: 0x6294824 VA: 0x6294824
	public LevelContainerBase.AEOHPAGCKOH ABHCFALJGHO(OEPHPKPNBEC DCCJNGLBDCG, uint BFLGDMDPLCA = 0) { }

	// RVA: 0x6294448 Offset: 0x6294448 VA: 0x6294448
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LDKNICEJELF : LevelContainerBase.AEOHPAGCKOH // TypeDefIndex: 35439
{

	// Fields
	public object HKJILIHNILC; // 0x18

	// Methods

	// RVA: 0x6294900 Offset: 0x6294900 VA: 0x6294900
	public LevelContainerBase.AEOHPAGCKOH ABHCFALJGHO(OEPHPKPNBEC DCCJNGLBDCG, object BFLGDMDPLCA) { }

	// RVA: 0x6294450 Offset: 0x6294450 VA: 0x6294450
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LKLIOMPGDHN : LevelContainerBase.AEOHPAGCKOH // TypeDefIndex: 35440
{

	// Fields
	public HMGPJFPFGNN FOJGBPIKPAM; // 0x18

	// Methods

	// RVA: 0x6294988 Offset: 0x6294988 VA: 0x6294988
	public LevelContainerBase.AEOHPAGCKOH ABHCFALJGHO(OEPHPKPNBEC DCCJNGLBDCG, HMGPJFPFGNN BFLGDMDPLCA) { }

	// RVA: 0x6294458 Offset: 0x6294458 VA: 0x6294458
	public void .ctor() { }
}
