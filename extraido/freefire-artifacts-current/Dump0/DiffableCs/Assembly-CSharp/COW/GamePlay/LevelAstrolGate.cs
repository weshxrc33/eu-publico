// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class LevelAstrolGate : BaseLevelObject // TypeDefIndex: 35365
{

	// Fields
	public Transform ModelRoot; // 0x138
	public Transform VFXRoot; // 0x140
	public Collider m_Trigger; // 0x148
	private IBMALPPPILE FGBIKCMGDJC; // 0x150
	private float GFDAKCFPJGD; // 0x154
	private float AEMPOLIOCKO; // 0x158
	private float EEBKLACMPLI; // 0x15C
	private const float DJNMBDIOKBO = 2;
	private HMGPJFPFGNN BKEABOIPGJO; // 0x160
	private VisualInstanceHolder BJJFHAFDKKL; // 0x178
	private VisualInstanceHolder EHINAFPDCAO; // 0x180
	private VisualInstanceHolder MOOIJLHCAJN; // 0x188
	private GameObject IJMNODBCGEO; // 0x190
	private GameObject OCJMNDLOIJM; // 0x198
	private GameObject DLLHFNLBHDF; // 0x1A0
	private MLCIFNHNMHB JFNNNFPGOLK; // 0x1A8
	private Vector3 LENCNIGMAAL; // 0x1AC
	private uint JFOGJJHHGFF; // 0x1B8
	private HMCEKDCPDOA PKKODPABCNO; // 0x1C0
	private bool CLPPAFIBFDN; // 0x1C8
	private bool MEHHKIINEKC; // 0x1C9
	private bool KDMKEFGMIEF; // 0x1CA
	private ResourceID IBIIHIPPEGA; // 0x1CC
	private GameObject PKBPMHPNPBH; // 0x1D0

	// Properties
	protected override Transform JKBJKAJFIOM { get; }
	public MLCIFNHNMHB BEOMAPELIKM { get; set; }
	public Vector3 EBHHBIMGBFB { get; set; }
	public uint JHMFMGGEKPO { get; set; }
	public HMGPJFPFGNN BGCEOOAGOGD { get; }
	public HMCEKDCPDOA BNIDGDDFOJH { get; }
	public float DDBENANPOKC { get; }
	public bool OODBOKDJCNP { get; }

	// Methods

	// RVA: 0x623C2D4 Offset: 0x623C2D4 VA: 0x623C2D4 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x623C35C Offset: 0x623C35C VA: 0x623C35C
	private void JFIGDOOEAMF() { }

	// RVA: 0x623C49C Offset: 0x623C49C VA: 0x623C49C
	private void PJPAONNJCLI() { }

	// RVA: 0x623C5DC Offset: 0x623C5DC VA: 0x623C5DC Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x623C65C Offset: 0x623C65C VA: 0x623C65C Slot: 21
	public override void OnReUse() { }

	// RVA: 0x623C6C8 Offset: 0x623C6C8 VA: 0x623C6C8 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x623C870 Offset: 0x623C870 VA: 0x623C870
	private void OKKIHJHIPCA() { }

	// RVA: 0x623CC34 Offset: 0x623CC34 VA: 0x623CC34
	private void CABBFHLFKMJ(ResourceID ANJEFJPCDBA) { }

	// RVA: 0x623C958 Offset: 0x623C958 VA: 0x623C958
	private void EPKEEFPHDHA() { }

	// RVA: 0x623D08C Offset: 0x623D08C VA: 0x623D08C Slot: 18
	public override bool Recycle() { }

	// RVA: 0x623D194 Offset: 0x623D194 VA: 0x623D194 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x623DC08 Offset: 0x623DC08 VA: 0x623DC08 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x623E330 Offset: 0x623E330 VA: 0x623E330
	public void OnLocalPlayerEnter() { }

	// RVA: 0x623E598 Offset: 0x623E598 VA: 0x623E598
	public void OnLocalPlayerExit() { }

	// RVA: 0x623E70C Offset: 0x623E70C VA: 0x623E70C Slot: 54
	protected override Transform NNMKLHOHPGF() { }

	// RVA: 0x623E7E4 Offset: 0x623E7E4 VA: 0x623E7E4
	public MLCIFNHNMHB get_UIState() { }

	// RVA: 0x623E83C Offset: 0x623E83C VA: 0x623E83C
	public void set_UIState(MLCIFNHNMHB JMBIHKHIHFF) { }

	// RVA: 0x623E8A4 Offset: 0x623E8A4 VA: 0x623E8A4
	public Vector3 get_SelectedWorldPosition() { }

	// RVA: 0x623E908 Offset: 0x623E908 VA: 0x623E908
	public void set_SelectedWorldPosition(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x623E9A0 Offset: 0x623E9A0 VA: 0x623E9A0
	public uint get_UseCount() { }

	// RVA: 0x623EA00 Offset: 0x623EA00 VA: 0x623EA00
	public void set_UseCount(uint JMBIHKHIHFF) { }

	// RVA: 0x623EA68 Offset: 0x623EA68 VA: 0x623EA68
	public HMGPJFPFGNN get_CreatorID() { }

	// RVA: 0x623EADC Offset: 0x623EADC VA: 0x623EADC
	public HMCEKDCPDOA get_StyleConfig() { }

	// RVA: 0x623EB34 Offset: 0x623EB34 VA: 0x623EB34
	public float get_FirstSeleteTime() { }

	// RVA: 0x623EB94 Offset: 0x623EB94 VA: 0x623EB94
	public bool get_NearEnd() { }

	// RVA: 0x623EBEC Offset: 0x623EBEC VA: 0x623EBEC
	public void RequestTeleport() { }

	// RVA: 0x623ECD0 Offset: 0x623ECD0 VA: 0x623ECD0
	public void RequestFirstTeleport(Vector3 DDJNJHKNOED) { }

	// RVA: 0x623EE08 Offset: 0x623EE08 VA: 0x623EE08
	public bool IsTeleportAllowed() { }

	// RVA: 0x623F39C Offset: 0x623F39C VA: 0x623F39C
	public void OnTeleportSuccess(uint BELMEAJLOIM, Vector3 LMINMFKDPBN, uint FOJGBPIKPAM) { }

	// RVA: 0x623F7FC Offset: 0x623F7FC VA: 0x623F7FC Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x623F868 Offset: 0x623F868 VA: 0x623F868 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x623DF48 Offset: 0x623DF48 VA: 0x623DF48
	private void EGGGEMEDOFG() { }

	// RVA: 0x623FE30 Offset: 0x623FE30 VA: 0x623FE30
	private void FNHHMHOJHFP(DMMOFFLDPDP BHBMFHNCELB) { }

	// RVA: 0x623FF24 Offset: 0x623FF24 VA: 0x623FF24
	private void FEMJPGLLDDE(AIFEMJDKOKM AIDNGLNNNPN, HMCEKDCPDOA BNBFBFKBGMC) { }

	// RVA: 0x62402CC Offset: 0x62402CC VA: 0x62402CC
	private void OAKHOIDALEK(HMCEKDCPDOA BNBFBFKBGMC) { }

	// RVA: 0x624068C Offset: 0x624068C VA: 0x624068C
	private void EFLOCFJJGDB(GameObject APDNDLCPIGF) { }

	// RVA: 0x6240704 Offset: 0x6240704 VA: 0x6240704
	private void OCNMHCNKDDG(GameObject APDNDLCPIGF) { }

	// RVA: 0x624077C Offset: 0x624077C VA: 0x624077C
	private void NGHMFNBDNNA(GameObject APDNDLCPIGF) { }

	// RVA: 0x623D56C Offset: 0x623D56C VA: 0x623D56C
	private void PDENAKOIMJO(AIFEMJDKOKM AIDNGLNNNPN, HMCEKDCPDOA BNBFBFKBGMC) { }

	// RVA: 0x623D994 Offset: 0x623D994 VA: 0x623D994
	private void PFNOMLGJMGL(AIFEMJDKOKM AIDNGLNNNPN, HMCEKDCPDOA BNBFBFKBGMC) { }

	// RVA: 0x623DA18 Offset: 0x623DA18 VA: 0x623DA18
	private void BLJGJOGCGGK() { }

	// RVA: 0x623FAB0 Offset: 0x623FAB0 VA: 0x623FAB0
	private void LGJNEKIEMLA() { }

	// RVA: 0x623F700 Offset: 0x623F700 VA: 0x623F700
	private void KMAKHAJDELF() { }

	// RVA: 0x62407F4 Offset: 0x62407F4 VA: 0x62407F4 Slot: 85
	protected override void AGEONHFILAB(bool GPIGNFPBCEJ) { }

	// RVA: 0x62409D8 Offset: 0x62409D8 VA: 0x62409D8
	private void OACJJNCEFAN(StartObserveTargetContext HKMMKMOFEBN) { }

	// RVA: 0x6240C10 Offset: 0x6240C10 VA: 0x6240C10
	public void .ctor() { }

	// RVA: 0x6240CC8 Offset: 0x6240CC8 VA: 0x6240CC8
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x6240CD0 Offset: 0x6240CD0 VA: 0x6240CD0
	public void <>iFixBaseProxy_OnReUse() { }

	// RVA: 0x6240CD8 Offset: 0x6240CD8 VA: 0x6240CD8
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x6240CE0 Offset: 0x6240CE0 VA: 0x6240CE0
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x6240CE8 Offset: 0x6240CE8 VA: 0x6240CE8
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x6240CF0 Offset: 0x6240CF0 VA: 0x6240CF0
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x6240CF8 Offset: 0x6240CF8 VA: 0x6240CF8
	public Transform <>iFixBaseProxy_NNMKLHOHPGF() { }

	// RVA: 0x6240D00 Offset: 0x6240D00 VA: 0x6240D00
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x6240D08 Offset: 0x6240D08 VA: 0x6240D08
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x6240D10 Offset: 0x6240D10 VA: 0x6240D10
	public void <>iFixBaseProxy_AGEONHFILAB(bool P0) { }
}
