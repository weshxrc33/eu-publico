// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelAutoPathBomb : LevelObjectSpawnedAttackable // TypeDefIndex: 35373
{

	// Fields
	[Header("LevelAutoPathBomb")]
	[SerializeField]
	private Animator m_Animator; // 0x180
	[SerializeField]
	private Transform m_RootTrans; // 0x188
	[SerializeField]
	private SkinnedMeshRenderer m_Renderer; // 0x190
	[SerializeField]
	private Material m_PursueMaterial; // 0x198
	public bool BlockEnemyDetectTip; // 0x1A0
	public bool IsBroodMother; // 0x1A1
	private const string KILHGJCAGDK = "SpiderHold";
	private const string FCGIMDCEHGE = "SpiderCrawl";
	private const string FNMNGOPINMJ = "SpiderDeploy";
	private const string LNODHPMCKKP = "SpiderTrack";
	protected EntityVisualEffectManager NPOLONPHOHC; // 0x1A8
	private bool DLIHGMGLFIA; // 0x1B0
	private bool LAMFFCDFPCO; // 0x1B1
	protected HMGPJFPFGNN KPKJDOHNCLE; // 0x1B8
	protected GBMKGGEEPEJ HEMMKPDFHPP; // 0x1D0
	private float BJMNFMCBGAO; // 0x1D4
	protected Vector3 IBJPBHJLAEI; // 0x1D8
	protected Vector3 PCEAEKHCHKA; // 0x1E4
	private LevelAutoPathBomb.MIONHKHHLMO IDAGHNBHDMD; // 0x1F0
	private Quaternion INMPGCNLJAA; // 0x1F8
	protected uint EEJGFKNPGFE; // 0x208
	protected uint ABMDFGHNAIO; // 0x20C
	protected uint KEHBHOAJACK; // 0x210
	private uint LPJOIDIICNO; // 0x214
	private SoulBond MKOFMPGMFNP; // 0x218
	protected GameObject HPLPDCLKFFL; // 0x220
	private bool GEFANCFALKI; // 0x228
	protected bool LFKANCELNMA; // 0x229
	private uint NFJHEFEAPOB; // 0x22C
	private Material[] HLKMICLMEGP; // 0x230
	protected uint IGLKCKAKPEA; // 0x238

	// Properties
	protected VisualEffectLoadMethod GNHLGDGPGNC { get; }
	public float CPIPILEMHGM { get; }
	protected virtual ResourceID DGFMJOHPCKF { get; }
	protected virtual ResourceID HPHBEONOKGP { get; }
	protected virtual ResourceID AGFOMEIKNGF { get; }
	protected virtual ResourceID IKMLCBGHINI { get; }
	protected virtual ResourceID CINCGKPKNKL { get; }
	protected virtual ResourceID GLCIEALOCAN { get; }
	protected virtual ResourceID FHLHHEDEKLK { get; }
	public virtual string HOECPKIFBNB { get; }
	public override bool DAHBOABJLAI { get; }
	public override int CELICJLLOMK { get; }
	public override bool APDDBBOIFFM { get; }

	// Methods

	// RVA: 0x624903C Offset: 0x624903C VA: 0x624903C
	protected VisualEffectLoadMethod LFJHOHCKBIN() { }

	// RVA: 0x62490AC Offset: 0x62490AC VA: 0x62490AC
	public float get_SpiderRadius() { }

	// RVA: 0x6249114 Offset: 0x6249114 VA: 0x6249114 Slot: 133
	protected virtual ResourceID LMEOFJJMOKO() { }

	// RVA: 0x62491FC Offset: 0x62491FC VA: 0x62491FC Slot: 134
	protected virtual ResourceID OPNCELAILLG() { }

	// RVA: 0x62492B8 Offset: 0x62492B8 VA: 0x62492B8 Slot: 135
	protected virtual ResourceID EOOOABEJBEK() { }

	// RVA: 0x6249374 Offset: 0x6249374 VA: 0x6249374 Slot: 136
	protected virtual ResourceID NFJHOJECMGN() { }

	// RVA: 0x624945C Offset: 0x624945C VA: 0x624945C Slot: 137
	protected virtual ResourceID EEKCEMOJPCP() { }

	// RVA: 0x6249544 Offset: 0x6249544 VA: 0x6249544 Slot: 138
	protected virtual ResourceID CAJFGDAGHFH() { }

	// RVA: 0x624962C Offset: 0x624962C VA: 0x624962C Slot: 139
	protected virtual ResourceID GMGIIDPCPFN() { }

	// RVA: 0x62496E8 Offset: 0x62496E8 VA: 0x62496E8 Slot: 140
	public virtual string get_MiniMapIcon() { }

	// RVA: 0x6249770 Offset: 0x6249770 VA: 0x6249770 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x62497F8 Offset: 0x62497F8 VA: 0x62497F8 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x6249868 Offset: 0x6249868 VA: 0x6249868
	private void BFNNEMLBGLN(bool JMBIHKHIHFF) { }

	// RVA: 0x6249A9C Offset: 0x6249A9C VA: 0x6249A9C Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x624A720 Offset: 0x624A720 VA: 0x624A720
	private void IDPOEEAMINM() { }

	// RVA: 0x624A784 Offset: 0x624A784 VA: 0x624A784
	private void GMELLCLBNOI() { }

	// RVA: 0x6249DE4 Offset: 0x6249DE4 VA: 0x6249DE4
	private void FGBMADLBHDD(PBPBHINJNLH DKEBKBBOKPJ) { }

	// RVA: 0x624A3DC Offset: 0x624A3DC VA: 0x624A3DC
	private void HGMLOMIDIJF(NLFBBKDHMKA DKEBKBBOKPJ) { }

	// RVA: 0x624AD88 Offset: 0x624AD88 VA: 0x624AD88 Slot: 141
	protected virtual void JMNCFAAAJOC(GBMKGGEEPEJ DKGDNNKBLCP) { }

	// RVA: 0x624ADEC Offset: 0x624ADEC VA: 0x624ADEC Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x624B368 Offset: 0x624B368 VA: 0x624B368
	private void EIJNIBHACGN(Player KNGJNFIOGDP) { }

	// RVA: 0x624B5D0 Offset: 0x624B5D0 VA: 0x624B5D0 Slot: 142
	protected virtual void NOBKPPNGCPM(GBMKGGEEPEJ HKFDKOHDDEG) { }

	// RVA: 0x624D160 Offset: 0x624D160 VA: 0x624D160
	private void LFGHNOPMCCE(uint CJIHFICCNHM, ResourceID BOMNLMGAFPG, GameObject DPNPLBPPFLE) { }

	// RVA: 0x624C630 Offset: 0x624C630 VA: 0x624C630
	protected void IOBPLLLIFOI() { }

	// RVA: 0x624CB4C Offset: 0x624CB4C VA: 0x624CB4C
	protected void JABKIMLGFML() { }

	// RVA: 0x624CE0C Offset: 0x624CE0C VA: 0x624CE0C
	private void DBGIGJPMEHJ() { }

	// RVA: 0x624D820 Offset: 0x624D820 VA: 0x624D820 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x624D8FC Offset: 0x624D8FC VA: 0x624D8FC
	private void DCJDNMDGDIC() { }

	// RVA: 0x624D9E0 Offset: 0x624D9E0 VA: 0x624D9E0
	private void HNOKKAMOKAH() { }

	// RVA: 0x624DB54 Offset: 0x624DB54 VA: 0x624DB54
	private void IGFPNCHDDLE() { }

	// RVA: 0x624DC44 Offset: 0x624DC44 VA: 0x624DC44
	private void GKOHLGEDANG() { }

	// RVA: 0x624DCAC Offset: 0x624DCAC VA: 0x624DCAC
	private void IIBJFGPFHBI() { }

	// RVA: 0x624DE18 Offset: 0x624DE18 VA: 0x624DE18
	private void LEMFBJDKBHH() { }

	// RVA: 0x624DF84 Offset: 0x624DF84 VA: 0x624DF84 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x6249D54 Offset: 0x6249D54 VA: 0x6249D54
	protected void PCAKCHJEDCL() { }

	// RVA: 0x624DFF0 Offset: 0x624DFF0 VA: 0x624DFF0 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x624E200 Offset: 0x624E200 VA: 0x624E200 Slot: 129
	public override void TakeDamage(AIKKFGIADLN FNIELMFKOPC, EMCCNFPLHJJ NBCEFJNLMLL, List<float> PFLNDMICGGL, uint HNIHHCIFGIP = 0) { }

	// RVA: 0x624E32C Offset: 0x624E32C VA: 0x624E32C Slot: 131
	public override bool get_CanBeLockedByAimAssist() { }

	// RVA: 0x624E388 Offset: 0x624E388 VA: 0x624E388 Slot: 117
	public override int get_MaxHp() { }

	// RVA: 0x624E3E8 Offset: 0x624E3E8 VA: 0x624E3E8 Slot: 132
	public override bool get_IsMovableEntity() { }

	// RVA: 0x624E448 Offset: 0x624E448 VA: 0x624E448 Slot: 118
	public override uint GetAttackableID() { }

	// RVA: 0x624E4A8 Offset: 0x624E4A8 VA: 0x624E4A8 Slot: 120
	public override float GetAttackableRadius() { }

	// RVA: 0x624E510 Offset: 0x624E510 VA: 0x624E510 Slot: 123
	public override bool CanAssistByUGC(float LLAJHDGCGFD) { }

	// RVA: 0x624E580 Offset: 0x624E580 VA: 0x624E580 Slot: 125
	public override bool CanAssitByWeapon(Player GBPMNNACEMP, LLKBKJNHFAO GFAPOPBAAMJ) { }

	// RVA: 0x624AC18 Offset: 0x624AC18 VA: 0x624AC18
	private void OGFOLMGIHAK() { }

	// RVA: 0x624D4C0 Offset: 0x624D4C0 VA: 0x624D4C0
	private void EFCIDDKADFI(Player KNGJNFIOGDP) { }

	// RVA: 0x624C4B0 Offset: 0x624C4B0 VA: 0x624C4B0
	private void FFKOINLFOME() { }

	// RVA: 0x624C9CC Offset: 0x624C9CC VA: 0x624C9CC
	private void EBJNGIOGLIN() { }

	// RVA: 0x624E664 Offset: 0x624E664 VA: 0x624E664
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x624E700 Offset: 0x624E700 VA: 0x624E700
	private void HKIGLGFLECI(uint OLHAGMKIMIB, ResourceID COFIPPPPMFM, GameObject NMOMIBGNKCM) { }

	// RVA: 0x624E724 Offset: 0x624E724 VA: 0x624E724
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x624E72C Offset: 0x624E72C VA: 0x624E72C
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x624E734 Offset: 0x624E734 VA: 0x624E734
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x624E73C Offset: 0x624E73C VA: 0x624E73C
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x624E744 Offset: 0x624E744 VA: 0x624E744
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x624E74C Offset: 0x624E74C VA: 0x624E74C
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x624E754 Offset: 0x624E754 VA: 0x624E754
	public void <>iFixBaseProxy_TakeDamage(AIKKFGIADLN P0, EMCCNFPLHJJ P1, List<float> P2, uint P3) { }

	// RVA: 0x624E75C Offset: 0x624E75C VA: 0x624E75C
	public bool <>iFixBaseProxy_get_CanBeLockedByAimAssist() { }

	// RVA: 0x624E764 Offset: 0x624E764 VA: 0x624E764
	public bool <>iFixBaseProxy_get_IsMovableEntity() { }

	// RVA: 0x624E76C Offset: 0x624E76C VA: 0x624E76C
	public uint <>iFixBaseProxy_GetAttackableID() { }

	// RVA: 0x624E774 Offset: 0x624E774 VA: 0x624E774
	public float <>iFixBaseProxy_GetAttackableRadius() { }

	// RVA: 0x624E77C Offset: 0x624E77C VA: 0x624E77C
	public bool <>iFixBaseProxy_CanAssistByUGC(float P0) { }

	// RVA: 0x624E784 Offset: 0x624E784 VA: 0x624E784
	public bool <>iFixBaseProxy_CanAssitByWeapon(Player P0, LLKBKJNHFAO P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MIONHKHHLMO // TypeDefIndex: 35370
{

	// Fields
	[CompilerGenerated]
	private uint <LCDPMINBAAH>k__BackingField; // 0x10
	private uint EODDEAJJDHH; // 0x14
	private uint JNCIMHNEFBG; // 0x18
	private Vector3 JFPFFKDKPLN; // 0x1C
	private Vector3 FHEFLGGFFHM; // 0x28
	private bool MOFGJPMENKI; // 0x34
	private uint MKPOOJANFFM; // 0x38
	private uint ICABPEHFOII; // 0x3C
	private uint JOOJFCCPPMK; // 0x40
	private float FFALOKAOBCL; // 0x44

	// Properties
	public uint KNCFJDIDNIJ { get; set; }
	public bool JIAOHENOEJL { get; }
	public Vector3 PLPCJNDNPPA { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x624E78C Offset: 0x624E78C VA: 0x624E78C
	public uint JCPKLAFNFEC() { }

	[CompilerGenerated]
	// RVA: 0x624E794 Offset: 0x624E794 VA: 0x624E794
	private void DJOHJMGJGGD(uint JMBIHKHIHFF) { }

	// RVA: 0x624E79C Offset: 0x624E79C VA: 0x624E79C
	public bool MMKFJOBDEMH() { }

	// RVA: 0x624E5F8 Offset: 0x624E5F8 VA: 0x624E5F8
	public Vector3 GGIKOLKAEOC() { }

	// RVA: 0x624A8A0 Offset: 0x624A8A0 VA: 0x624A8A0
	public void FGNJGFJEBNN(Vector3 ILHAAHPCDBL, uint MFMBDFPIHMH, uint KLLFHBPCAHC, Entity PJEPCEEOPMK) { }

	// RVA: 0x6249914 Offset: 0x6249914 VA: 0x6249914
	public void IOHEBJIHNHB(Entity PJEPCEEOPMK) { }

	// RVA: 0x624B07C Offset: 0x624B07C VA: 0x624B07C
	public void PBJJDBLNOCK(ref Vector3 IHBJCDLCCBD, bool AONOJDAAIJG) { }

	// RVA: 0x624E804 Offset: 0x624E804 VA: 0x624E804
	private Vector3 LODEAEMHEOP(uint DGBBCIJMHFN, Vector3 ILHAAHPCDBL) { }

	// RVA: 0x624E6F8 Offset: 0x624E6F8 VA: 0x624E6F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 35371
{

	// Fields
	public static readonly LevelAutoPathBomb.<>c <>9; // 0x0
	public static ManagedVisualInstanceHolder.OnManagedInstanceAttached <>9__63_1; // 0x8

	// Methods

	// RVA: 0x624E9FC Offset: 0x624E9FC VA: 0x624E9FC
	private static void .cctor() { }

	// RVA: 0x624EA60 Offset: 0x624EA60 VA: 0x624EA60
	public void .ctor() { }

	// RVA: 0x624EA68 Offset: 0x624EA68 VA: 0x624EA68
	internal void CEPBIOMCCMO(uint CJIHFICCNHM, ResourceID BOMNLMGAFPG, GameObject DPNPLBPPFLE) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class DPHKMKKGECF // TypeDefIndex: 35372
{

	// Fields
	public LevelAutoPathBomb GNOIJAKDDPN; // 0x10
	public GBMKGGEEPEJ HKFDKOHDDEG; // 0x18

	// Methods

	// RVA: 0x624AD80 Offset: 0x624AD80 VA: 0x624AD80
	public void .ctor() { }

	// RVA: 0x624EB34 Offset: 0x624EB34 VA: 0x624EB34
	internal void ENNDHJPIENB() { }
}
