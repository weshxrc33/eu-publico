// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class SafeZone : Entity // TypeDefIndex: 36407
{

	// Fields
	public byte SafeZoneMaxIndex; // 0x68
	private GameObject EJGBDLMPJLG; // 0x70
	private Renderer LIKFBDLJHLK; // 0x78
	private float KOAIHHAKMIN; // 0x80
	private bool IGEPFDEBCFH; // 0x84
	private int DNJILPIOIHG; // 0x88
	private int ALHCGJGOCCK; // 0x8C
	public float TexMaxEffectLimitRadius; // 0x90
	public float TexMaxEffectRatio; // 0x94
	public float TexMinEffectLimitRadius; // 0x98
	public float TexMinEffectRatio; // 0x9C
	private int PHEBIBAGGIG; // 0xA0
	private int DHEPMLJIGFB; // 0xA4
	private float KHGGDAIEGNN; // 0xA8
	public const uint ISVISIBLE_FLOATINGLAND = 1;
	public const uint ISVISIBLE_SAPLAND = 2;
	public const uint ISVISIBLE_FINALSHOT = 4;
	protected BitArrayBoolean PIFFEEMFDCA; // 0xB0
	private SafeZone.ZoneDefinition CLCFEBACHFM; // 0xB8
	public bool ShowingRectZone; // 0xC0
	public float CurrentRadius; // 0xC4
	public float CurrentLength; // 0xC8
	public float CurrentWidth; // 0xCC
	public Vector3 CurrentForward; // 0xD0
	private bool NFOINMFFAHG; // 0xDC
	private bool EMELILPPENA; // 0xDD
	private bool JHECEINONHB; // 0xDE
	private int LLMEEOINCKI; // 0xE0
	private JNEBMDEDJMP AJDGOKNBPOJ; // 0xE4
	private int FLBJBIHFMIG; // 0xE8
	private JNEBMDEDJMP GFHJJAGNFIE; // 0xEC
	public bool EnableSafeZoneDamage; // 0xF0
	public float SafeZoneHeight; // 0xF4
	public float HeightScaleForRect; // 0xF8
	private SafeZone.ILGNEDPECJJ MGGBFBODLLJ; // 0x100
	private BloodType JFLBDBMDOKK; // 0x108
	private BitArrayBoolean EPNIKPMFPHD; // 0x110
	private const uint KEKNJONACEP = 1;
	private const uint ADJHCFMEKCC = 2;
	private bool LHBFFBCDAAM; // 0x118
	private int FMFEKMADOCD; // 0x11C
	private AudioResource OANFHDPHJEK; // 0x120
	private Dictionary<uint, SafeZone.ICGFDLPJCMJ> HDPDBMOEHJO; // 0x128
	private List<SafeZone.ICGFDLPJCMJ> NNPOKIGPJHO; // 0x130
	private Dictionary<uint, GameObject> KHCOBOCNIMO; // 0x138
	private AudioResource OMADGKAKPJH; // 0x140
	private static readonly int OMBIBNKFADH; // 0x0
	private int FFCAAGDKLCE; // 0x148
	private int JEHKMBFDNFM; // 0x14C
	private bool AJBNMHNKPIG; // 0x150
	private bool JNGCKPPNBDO; // 0x151
	private uint OOEPDOLJBIA; // 0x154
	private uint GPBKDBNKIKK; // 0x158
	private uint EFGAIIEOFJD; // 0x15C
	private uint MNEEAOHMOMJ; // 0x160

	// Properties
	public bool DBLIGHCBLHM { get; }

	// Methods

	// RVA: 0x672F760 Offset: 0x672F760 VA: 0x672F760 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x673013C Offset: 0x673013C VA: 0x673013C Slot: 20
	protected override void OnStart() { }

	// RVA: 0x6730234 Offset: 0x6730234 VA: 0x6730234 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6731B08 Offset: 0x6731B08 VA: 0x6731B08
	private void FMLECHKLJKK() { }

	// RVA: 0x673212C Offset: 0x673212C VA: 0x673212C
	public SafeZone.ZoneDefinition GetSafeZoneStatus() { }

	// RVA: 0x6730864 Offset: 0x6730864 VA: 0x6730864
	private void KDGNCMBCKMN() { }

	// RVA: 0x67322B8 Offset: 0x67322B8 VA: 0x67322B8
	protected void LDKKGDGJLOC() { }

	// RVA: 0x6732718 Offset: 0x6732718 VA: 0x6732718
	private void IJLKCIHOFDJ() { }

	// RVA: 0x6732BF0 Offset: 0x6732BF0 VA: 0x6732BF0
	public void RefreshZoneDamageEffect() { }

	// RVA: 0x6731264 Offset: 0x6731264 VA: 0x6731264
	protected void HHMMELBFJKE(bool KOCIHFGCEGG) { }

	// RVA: 0x673338C Offset: 0x673338C VA: 0x673338C
	public bool IsLocalPlayerOrObserverTargetIgnoreSafeZone() { }

	// RVA: 0x6733CA4 Offset: 0x6733CA4 VA: 0x6733CA4
	public bool IsZoneDamageEffectShowing() { }

	// RVA: 0x673360C Offset: 0x673360C VA: 0x673360C
	protected bool ANNDFMNALFH() { }

	// RVA: 0x67306BC Offset: 0x67306BC VA: 0x67306BC
	private void CLLKFPJLHAI() { }

	// RVA: 0x6732C4C Offset: 0x6732C4C VA: 0x6732C4C
	private bool OOMCDPEHFOD() { }

	// RVA: 0x6733DB4 Offset: 0x6733DB4 VA: 0x6733DB4
	private void CBODEGHFEGI(Vector3 OCNLEDJNJAE) { }

	// RVA: 0x6730790 Offset: 0x6730790 VA: 0x6730790
	private void JHPILNKLDJG() { }

	// RVA: 0x67334C4 Offset: 0x67334C4 VA: 0x67334C4
	protected bool CENMLKPBIGF() { }

	// RVA: 0x6734250 Offset: 0x6734250 VA: 0x6734250 Slot: 34
	protected virtual void HMHDACCGGND() { }

	// RVA: 0x6734344 Offset: 0x6734344 VA: 0x6734344
	private BloodType CCLONIADGFD() { }

	[IDTag(1)]
	// RVA: 0x6732E38 Offset: 0x6732E38 VA: 0x6732E38
	private void GALBKGFNHDM() { }

	[IDTag(0)]
	// RVA: 0x67343E0 Offset: 0x67343E0 VA: 0x67343E0
	private void GALBKGFNHDM(List<SafeZoneDisplayData> NIFOIFLJHOE, BloodType JIGHEKKNLOM) { }

	// RVA: 0x6734CE0 Offset: 0x6734CE0 VA: 0x6734CE0
	private void BHDFCMKMBFD(List<SafeZoneDisplayData> NIFOIFLJHOE) { }

	// RVA: 0x6734D68 Offset: 0x6734D68 VA: 0x6734D68
	private List<SafeZoneDisplayData> HBFJIFDAHLG(ResourceID GGDCNOCNMCB, ResourceID GIMOMCBBIIK, ResourceID GNBLGFFFEGH) { }

	// RVA: 0x67352D0 Offset: 0x67352D0 VA: 0x67352D0
	private ResourceID FPAIKHIOLLE(int KPOPBJOJPNH, ResourceID GGDCNOCNMCB, ResourceID GIMOMCBBIIK, ResourceID GNBLGFFFEGH) { }

	// RVA: 0x673536C Offset: 0x673536C VA: 0x673536C
	public bool IsZoneActive() { }

	// RVA: 0x6731F54 Offset: 0x6731F54 VA: 0x6731F54
	public bool IsSafePosition(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x6734148 Offset: 0x6734148 VA: 0x6734148
	public float Get2DDistanceToSafeZoneEdge(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x67353C4 Offset: 0x67353C4 VA: 0x67353C4
	public float GetDistanceToInnerCenterEdge(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x6735504 Offset: 0x6735504 VA: 0x6735504
	public float Get2DSqrMagnitudeToSafeZoneCenter(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x67355B0 Offset: 0x67355B0 VA: 0x67355B0
	public bool ShowWarning(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x6735870 Offset: 0x6735870 VA: 0x6735870
	public bool IsInInnerPosition(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x67359E8 Offset: 0x67359E8 VA: 0x67359E8
	public bool IsLocalPlayerInInnerSafePosition() { }

	// RVA: 0x6735C38 Offset: 0x6735C38 VA: 0x6735C38
	public bool IsLocalPlayerInSafePosition() { }

	// RVA: 0x6735E7C Offset: 0x6735E7C VA: 0x6735E7C
	public bool get_IsInitByMessage() { }

	// RVA: 0x6735EDC Offset: 0x6735EDC VA: 0x6735EDC
	public static bool ShouldUseSafeZoneInfoV2() { }

	// RVA: 0x6731E6C Offset: 0x6731E6C VA: 0x6731E6C
	private static bool EGCEHJAFCJJ() { }

	// RVA: 0x6735FB8 Offset: 0x6735FB8 VA: 0x6735FB8
	private void MONAAKFIMLP() { }

	// RVA: 0x673657C Offset: 0x673657C VA: 0x673657C
	private void FDOBKEKMNFH(int IDIDFCDKIGJ, JNEBMDEDJMP GOCJDFEOMJF, uint LPFOFGOGOEL) { }

	// RVA: 0x67361E4 Offset: 0x67361E4 VA: 0x67361E4
	private void DLDPPOFIGIL(int IDIDFCDKIGJ, JNEBMDEDJMP GOCJDFEOMJF, uint LPFOFGOGOEL, uint AIBNPEIABGO) { }

	[IDTag(0)]
	// RVA: 0x67368CC Offset: 0x67368CC VA: 0x67368CC
	public void InitByMessage(FFHEHCMJHAE EAGECFPGCCI) { }

	[IDTag(1)]
	// RVA: 0x67376E4 Offset: 0x67376E4 VA: 0x67376E4
	public void InitByMessage(FHLHOALFCHN EAGECFPGCCI) { }

	// RVA: 0x6737294 Offset: 0x6737294 VA: 0x6737294
	private void CMAFANLMDCA(bool GMAGEFMHPBJ) { }

	// RVA: 0x673792C Offset: 0x673792C VA: 0x673792C
	public void InitAllGamezoneMessage(DECBCJHIOMF EAGECFPGCCI) { }

	// RVA: 0x6737E0C Offset: 0x6737E0C VA: 0x6737E0C
	public void InitBombZoneMessage(EACKLJLJAGB EAGECFPGCCI) { }

	// RVA: 0x67384D0 Offset: 0x67384D0 VA: 0x67384D0
	public List<SafeZone.ICGFDLPJCMJ> GetBombZoneInfos() { }

	// RVA: 0x6738528 Offset: 0x6738528 VA: 0x6738528
	public int BombZoneIndexAtPosition(Vector3 DDJNJHKNOED) { }

	// RVA: 0x67386B4 Offset: 0x67386B4 VA: 0x67386B4
	public void UpdateBombZoneEffect(uint LNEALGDNCOC, bool NDAHIEPKNCJ) { }

	// RVA: 0x6738850 Offset: 0x6738850 VA: 0x6738850
	public Dictionary<uint, SafeZone.ICGFDLPJCMJ> GetGameZoneInfoMap() { }

	// RVA: 0x67388A8 Offset: 0x67388A8 VA: 0x67388A8
	public SafeZone.ICGFDLPJCMJ GetCurrentGameZoneInfo() { }

	// RVA: 0x6738924 Offset: 0x6738924 VA: 0x6738924
	public SafeZone.ICGFDLPJCMJ GetGameZoneInfoByIndex(uint KPOPBJOJPNH) { }

	// RVA: 0x6735818 Offset: 0x6735818 VA: 0x6735818
	public SafeZone.ZoneDefinition getZoneStatus() { }

	// RVA: 0x6733754 Offset: 0x6733754 VA: 0x6733754
	public int GetLocalPlayerSafeZoneDamage() { }

	// RVA: 0x67389E8 Offset: 0x67389E8 VA: 0x67389E8
	public int GetLocalPlayerSafeZoneDamageForTips() { }

	// RVA: 0x6738B2C Offset: 0x6738B2C VA: 0x6738B2C
	public bool IsInRebornFinal() { }

	// RVA: 0x6738BF4 Offset: 0x6738BF4 VA: 0x6738BF4
	public bool IsRebornFinalStart() { }

	// RVA: 0x6738D14 Offset: 0x6738D14 VA: 0x6738D14
	public void Hide() { }

	// RVA: 0x6738DFC Offset: 0x6738DFC VA: 0x6738DFC
	public void Destory() { }

	// RVA: 0x67392BC Offset: 0x67392BC VA: 0x67392BC Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x672FBB0 Offset: 0x672FBB0 VA: 0x672FBB0
	public void InitVFX() { }

	// RVA: 0x673225C Offset: 0x673225C VA: 0x673225C
	public void SetVFXEnable(bool NKJBGGDEANL) { }

	// RVA: 0x673934C Offset: 0x673934C VA: 0x673934C
	public void SetVisible(uint GCDNEOOIDCF, bool NKBOJPGJGDG) { }

	// RVA: 0x6739434 Offset: 0x6739434 VA: 0x6739434
	public void UpdateAlphaScale(float NCDMELOONAK) { }

	// RVA: 0x6739678 Offset: 0x6739678 VA: 0x6739678
	public void RestoreDefaultAlphaScale() { }

	// RVA: 0x6739740 Offset: 0x6739740 VA: 0x6739740
	private void BKKMEHLMBPE(LocalplayerBehitContext HKMMKMOFEBN) { }

	// RVA: 0x6736FF8 Offset: 0x6736FF8 VA: 0x6736FF8
	private void ECLFKEKHAAA() { }

	// RVA: 0x67374A4 Offset: 0x67374A4 VA: 0x67374A4
	public void CheckBRShowFFWSEffect() { }

	// RVA: 0x6739A64 Offset: 0x6739A64 VA: 0x6739A64
	public void CheckCSShowFFWSEffect() { }

	// RVA: 0x67397D0 Offset: 0x67397D0 VA: 0x67397D0
	private void GAHPEDHFHFA() { }

	// RVA: 0x6739D9C Offset: 0x6739D9C VA: 0x6739D9C
	private void GDBOGDKLCIF(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x6739F60 Offset: 0x6739F60 VA: 0x6739F60
	private void EJMIHGKEDBN() { }

	// RVA: 0x6739BC8 Offset: 0x6739BC8 VA: 0x6739BC8
	private void LMNDFPIKFOE() { }

	// RVA: 0x67375DC Offset: 0x67375DC VA: 0x67375DC
	private void GCNKKOJEHAJ(JNEBMDEDJMP NNBBEBIDILL) { }

	// RVA: 0x672FDBC Offset: 0x672FDBC VA: 0x672FDBC
	private void HCHJKKCGGEM(GEvent OHBLNJKFHNE) { }

	// RVA: 0x673A3DC Offset: 0x673A3DC VA: 0x673A3DC
	private void HMPBNPAJEDO() { }

	// RVA: 0x673A5E0 Offset: 0x673A5E0 VA: 0x673A5E0
	public void .ctor() { }

	// RVA: 0x673A810 Offset: 0x673A810 VA: 0x673A810
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x673A884 Offset: 0x673A884 VA: 0x673A884
	private void KNEOLLGABDK(uint CJIHFICCNHM, ResourceID BOMNLMGAFPG, GameObject DPNPLBPPFLE) { }

	[CompilerGenerated]
	// RVA: 0x673A948 Offset: 0x673A948 VA: 0x673A948
	private void BNMANOKHGPC(uint CJIHFICCNHM, ResourceID BOMNLMGAFPG, GameObject DPNPLBPPFLE) { }

	// RVA: 0x673A9F8 Offset: 0x673A9F8 VA: 0x673A9F8
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x673AA00 Offset: 0x673AA00 VA: 0x673AA00
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x673AA08 Offset: 0x673AA08 VA: 0x673AA08
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x673AA10 Offset: 0x673AA10 VA: 0x673AA10
	public void <>iFixBaseProxy_RecycleForInGameReload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ZoneDefinition // TypeDefIndex: 36403
{

	// Fields
	public int stageID; // 0x10
	public Vector3 OuterCenter; // 0x14
	public float OuterRadius; // 0x20
	public Vector3 InnerCenter; // 0x24
	public float InnerRadius; // 0x30
	public JNEBMDEDJMP TimeSpanType; // 0x34
	public uint StartTime; // 0x38
	public uint EndTime; // 0x3C
	public bool QuickPreShrink; // 0x40
	public bool IsPhaseRandomCenter; // 0x41
	public bool UsingZone; // 0x42
	public EAKLIFJGKOO OuterZone; // 0x48
	public EAKLIFJGKOO InnerZone; // 0x50
	public float MiniMapScale; // 0x58
	public float Damage; // 0x5C
	public float MaxDamage; // 0x60

	// Methods

	// RVA: 0x6735908 Offset: 0x6735908 VA: 0x6735908
	public bool PBMOINAOJIL(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x673AA18 Offset: 0x673AA18 VA: 0x673AA18
	public Vector3 CPCFBHOAKDN() { }

	// RVA: 0x673AAA0 Offset: 0x673AAA0 VA: 0x673AAA0
	public float FGLNFLFEOMO() { }

	// RVA: 0x673AB34 Offset: 0x673AB34 VA: 0x673AB34
	public float BLBHMGEJHPF() { }

	// RVA: 0x6732184 Offset: 0x6732184 VA: 0x6732184
	public bool FMLFHNGGIBG() { }

	// RVA: 0x67321F0 Offset: 0x67321F0 VA: 0x67321F0
	public bool GMHEBBMJBNF() { }

	// RVA: 0x673A808 Offset: 0x673A808 VA: 0x673A808
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ILGNEDPECJJ // TypeDefIndex: 36405
{

	// Fields
	private readonly Dictionary<uint, uint> HLJODOKLDIB; // 0x10
	private readonly Dictionary<uint, uint> ENKPJIJHAAI; // 0x18
	private List<GameObject> DIECKFHANGB; // 0x20
	private readonly List<SafeZoneDisplayData> CBBOJBFANKH; // 0x28
	private readonly List<uint> GMKHOBHCGNA; // 0x30
	private readonly Dictionary<uint, CommonParticleEffect> MDPBPDGDPMH; // 0x38
	private uint JNJKIKKLMDC; // 0x40

	// Properties
	public bool ICNHPNCENKD { get; }

	// Methods

	// RVA: 0x67344A8 Offset: 0x67344A8 VA: 0x67344A8
	public void .ctor(BloodType JIGHEKKNLOM, List<SafeZoneDisplayData> PHHADFPEFBM) { }

	// RVA: 0x673ABD0 Offset: 0x673ABD0 VA: 0x673ABD0
	private ResourceID GCGHFNMKGAA(SafeZoneDisplayData DBGHJOPJMJN, BloodType JIGHEKKNLOM) { }

	// RVA: 0x673AD28 Offset: 0x673AD28 VA: 0x673AD28
	private void LJGAIEIBIPK(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x673AE58 Offset: 0x673AE58 VA: 0x673AE58
	private CommonParticleEffect FLGNIMHJPMC(GameObject NKIMHOHELFB, bool MOOMGAOJJHM) { }

	// RVA: 0x673A1BC Offset: 0x673A1BC VA: 0x673A1BC
	public void LBKBNJKFBFL() { }

	// RVA: 0x6733D4C Offset: 0x6733D4C VA: 0x6733D4C
	public bool NDNMMNEMIDE() { }

	// RVA: 0x6733890 Offset: 0x6733890 VA: 0x6733890
	public void NEHOAHNHNGE(int GPBPDBAJDIB) { }

	// RVA: 0x673AFA8 Offset: 0x673AFA8 VA: 0x673AFA8
	private SafeZoneDisplayData IONAGFIMAPM(float PFLFKDEKGKC) { }

	// RVA: 0x6730398 Offset: 0x6730398 VA: 0x6730398
	public void CNDFBEIKLPH() { }

	// RVA: 0x6732EEC Offset: 0x6732EEC VA: 0x6732EEC
	public void IOHEBJIHNHB() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class CKIKKNFCDIF // TypeDefIndex: 36404
{

	// Fields
	public uint HJIEEDCHBJI; // 0x10
	public SafeZone.ILGNEDPECJJ GNOIJAKDDPN; // 0x18

	// Methods

	// RVA: 0x673ACE0 Offset: 0x673ACE0 VA: 0x673ACE0
	public void .ctor() { }

	// RVA: 0x673B1BC Offset: 0x673B1BC VA: 0x673B1BC
	internal void FJONJAKNJHF(uint CJIHFICCNHM, ResourceID BOMNLMGAFPG, GameObject DPNPLBPPFLE) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ICGFDLPJCMJ // TypeDefIndex: 36406
{

	// Fields
	public uint DMEOLOCHBNL; // 0x10
	public Vector3 FIGOEPGMDOB; // 0x14
	public uint INAPOCPHCOK; // 0x20
	public Vector3 NGLJDLMAMPM; // 0x24
	public Vector3 JPCACDOGELD; // 0x30

	// Methods

	// RVA: 0x6737DC4 Offset: 0x6737DC4 VA: 0x6737DC4
	public void .ctor() { }
}
