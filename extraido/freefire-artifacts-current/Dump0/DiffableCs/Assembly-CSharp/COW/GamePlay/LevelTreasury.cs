// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelTreasury : BaseLevelObject, IQuickChatLevelObject // TypeDefIndex: 35926
{

	// Fields
	public Transform m_GateRoot1; // 0x138
	public Transform m_GateRoot2; // 0x140
	public BoxCollider m_TriggerCollider; // 0x148
	public Animator m_GateAnimation; // 0x150
	public Transform m_NormalLoot; // 0x158
	public Transform m_UpgradeLoot; // 0x160
	private GameObject IADAJKEFNLL; // 0x168
	private GameObject GIBPFHDLOIB; // 0x170
	private bool APBHGFNKBEJ; // 0x178
	private bool BDBOLKJGEEK; // 0x179
	private int AJKMECGIKOE; // 0x17C
	private bool LLJEONAIHFF; // 0x180
	private uint IAOCPFOHCCF; // 0x184
	private bool FIMFCHAIMCA; // 0x188
	private bool GBACCGJNDJE; // 0x189
	private GameObject BACAOLJPCMO; // 0x190
	private ResourceID NIMMEPAGIJC; // 0x198
	private ResourceID PIBFLOACPFH; // 0x19C
	private TreasuryModel BNIEOLFMNAA; // 0x1A0
	private TreasuryUI JKAKNMMJDHA; // 0x1A8
	private OPPPEAFIHPG JJFJHODIEPJ; // 0x1B0
	private List<Material> FEEEOPEGMKJ; // 0x1B8
	private List<Material> FJHPIAHPCOO; // 0x1C0
	private static bool LIKDFLKBEOG; // 0x0
	private static bool HNGDLOGBOMH; // 0x1
	private Color EBDHIAEDIAL; // 0x1C8
	private Color DHKIDPEKPBJ; // 0x1D8
	private Color KIAPOLOMJPD; // 0x1E8
	private Color AFNEMDFFFLH; // 0x1F8
	private Color CEKOINOBLEL; // 0x208
	private MutableString HBMMEDLJNJA; // 0x218
	public Transform m_VfxRoot; // 0x220
	private bool MDKOLCBCOBD; // 0x228
	private bool POEPPKIFKLI; // 0x229
	private byte FEHGOHOEAGL; // 0x22A
	private byte IMAJEFKPABI; // 0x22B
	private byte NOMAHKAOEFP; // 0x22C
	private float DJDBCODBKGM; // 0x230
	private float IFJINBKDMNJ; // 0x234
	private const float EIBLJEFGIMJ = 3.7;
	private bool EJBAKPLPKFN; // 0x238
	private uint PCEFPEIOKOI; // 0x23C
	private ResourceID IEOOGIOFCFA; // 0x240
	private ResourceID EBAJKIHHGOK; // 0x244
	private Dictionary<HMGPJFPFGNN, byte> IICJFGBCFAI; // 0x248
	private EUIHudTreasuryMapState MIDDFLEJNBE; // 0x250
	private uint MAIMJOJIPHO; // 0x254
	private uint NPPCLEJBAHI; // 0x258
	private EntityVisualEffectManager DLMIOJOPPGI; // 0x260
	public CapsuleCollider m_MissionTrigger; // 0x268
	private uint JDLHHFGNLBP; // 0x270
	private bool PIFPFNMLJCG; // 0x274
	private bool KLGEMGOOIND; // 0x275
	private uint FECNADAOPGO; // 0x278
	private uint KDIHKKHKLAM; // 0x27C
	private uint EKLOPLPGJHA; // 0x280
	private uint MGJMBOGCFHJ; // 0x284
	private uint DOFPBCPANCJ; // 0x288
	private bool NDNEEDPBIFM; // 0x28C
	private GameObject CKOFEAAKIJM; // 0x290
	private uint GDKNIPFJIHG; // 0x298
	private uint ILHMEODMEJD; // 0x29C
	private ResourceID DKKHCABKMEJ; // 0x2A0
	private uint FKECDHLOIDO; // 0x2A4
	private ResourceID MGEAJKLKNEM; // 0x2A8
	private uint FMGFDDPBNMG; // 0x2AC
	private bool JNEKGBGPCGO; // 0x2B0
	private uint AJKOPOJBPFD; // 0x2B4
	private ResourceID IIHCEEKKNIF; // 0x2B8
	private Transform BLIHEADMEPN; // 0x2C0
	private bool KPKHLKPOLAC; // 0x2C8
	private LevelNBOrangeFoxTreasuryBreak OAKIDMGJAMB; // 0x2D0

	// Properties
	public bool ANBNMAADCDJ { get; }
	public int IEFKHLCIODJ { get; }
	public bool IGPLJIMHENC { get; }
	public bool LLICDMFNINC { get; }
	public bool AAFJJAGOAHD { get; }
	public byte BJLJFAJOHFN { get; }
	public bool JAIBMKBLJLM { get; }
	public bool CBPAOJCFDFH { get; }
	public bool LKBHODBKLPP { get; }
	public bool NOMNEAHPIDF { get; }
	public bool FMMFJDOJMBI { get; }

	// Methods

	// RVA: 0x65AD9A4 Offset: 0x65AD9A4 VA: 0x65AD9A4
	private EntityVisualEffectManager BNPEIJKAJJN() { }

	// RVA: 0x65ADA30 Offset: 0x65ADA30 VA: 0x65ADA30 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x65ADAB8 Offset: 0x65ADAB8 VA: 0x65ADAB8 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x65AE26C Offset: 0x65AE26C VA: 0x65AE26C Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x65AE2CC Offset: 0x65AE2CC VA: 0x65AE2CC
	public bool get_CanBeOpened() { }

	// RVA: 0x65AE32C Offset: 0x65AE32C VA: 0x65AE32C
	public int get_CurrentCountDown() { }

	// RVA: 0x65AE38C Offset: 0x65AE38C VA: 0x65AE38C
	public bool get_IsOpened() { }

	// RVA: 0x65AE4A4 Offset: 0x65AE4A4 VA: 0x65AE4A4
	public bool get_IsRobbed() { }

	// RVA: 0x65AE5B0 Offset: 0x65AE5B0 VA: 0x65AE5B0
	public bool get_IsUAVDead() { }

	// RVA: 0x65AE6C4 Offset: 0x65AE6C4 VA: 0x65AE6C4
	public byte get_RobberTeamID() { }

	// RVA: 0x65AE7D8 Offset: 0x65AE7D8 VA: 0x65AE7D8 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x65AED2C Offset: 0x65AED2C VA: 0x65AED2C
	private void COBJGMCDOHP() { }

	// RVA: 0x65AF220 Offset: 0x65AF220 VA: 0x65AF220
	private void CHDBALMMFNC(bool PKDCMPPAHPC) { }

	// RVA: 0x65AF38C Offset: 0x65AF38C VA: 0x65AF38C
	private void GIOIICJOBLO() { }

	// RVA: 0x65AF52C Offset: 0x65AF52C VA: 0x65AF52C Slot: 90
	protected virtual void DAKCPDCHPLC(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x65AF5A8 Offset: 0x65AF5A8 VA: 0x65AF5A8 Slot: 91
	protected virtual void PKJFKOGMKKO(ushort AFLOKFJINHC, ushort PJNPMDCNNCA) { }

	// RVA: 0x65B08C4 Offset: 0x65B08C4 VA: 0x65B08C4
	private bool PHHMGHMECJB() { }

	// RVA: 0x65B0F10 Offset: 0x65B0F10 VA: 0x65B0F10
	private void OHLGBCOMJIF(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x65B1004 Offset: 0x65B1004 VA: 0x65B1004
	private void MPONHCHBPIN(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x65B1248 Offset: 0x65B1248 VA: 0x65B1248
	private void GJNEALGPIFP() { }

	// RVA: 0x65B13FC Offset: 0x65B13FC VA: 0x65B13FC
	private void MJIAONMBMEN() { }

	// RVA: 0x65B14F4 Offset: 0x65B14F4 VA: 0x65B14F4 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x65B2700 Offset: 0x65B2700 VA: 0x65B2700 Slot: 21
	public override void OnReUse() { }

	// RVA: 0x65B2774 Offset: 0x65B2774 VA: 0x65B2774 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x65B0744 Offset: 0x65B0744 VA: 0x65B0744
	private void DKICDFMCHGC() { }

	// RVA: 0x65B287C Offset: 0x65B287C VA: 0x65B287C Slot: 20
	protected override void OnStart() { }

	// RVA: 0x65B2AB4 Offset: 0x65B2AB4 VA: 0x65B2AB4 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x65B1BB4 Offset: 0x65B1BB4 VA: 0x65B1BB4
	private void OAOIICFGJCP(bool EFOAPKBHKGO) { }

	// RVA: 0x65B3950 Offset: 0x65B3950 VA: 0x65B3950
	private void GGOHIMMDDHB(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x65B3B40 Offset: 0x65B3B40 VA: 0x65B3B40
	private void DEPDJAPHOND() { }

	// RVA: 0x65B3CF0 Offset: 0x65B3CF0 VA: 0x65B3CF0
	private void KGJJJBOEFGC() { }

	// RVA: 0x65B403C Offset: 0x65B403C VA: 0x65B403C
	private Texture NCMPALKAJDN() { }

	// RVA: 0x65B3BC4 Offset: 0x65B3BC4 VA: 0x65B3BC4
	private void GJOLOJCPONM() { }

	// RVA: 0x65B4210 Offset: 0x65B4210 VA: 0x65B4210 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x65AFAAC Offset: 0x65AFAAC VA: 0x65AFAAC
	private void DIILHINHHDD() { }

	// RVA: 0x65B45F4 Offset: 0x65B45F4 VA: 0x65B45F4
	public void OnLocalPlayerEnter(bool KKFBODGODOE) { }

	// RVA: 0x65B4658 Offset: 0x65B4658 VA: 0x65B4658
	public bool get_IsLocalPlayerInTreasury() { }

	// RVA: 0x65B476C Offset: 0x65B476C VA: 0x65B476C
	public void OnLocalPlayerExit() { }

	// RVA: 0x65B437C Offset: 0x65B437C VA: 0x65B437C
	private void KNDLBBEMJLD() { }

	// RVA: 0x65B47C4 Offset: 0x65B47C4 VA: 0x65B47C4
	private void APAGDFKPGMK() { }

	// RVA: 0x65B4A04 Offset: 0x65B4A04 VA: 0x65B4A04 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x65AE948 Offset: 0x65AE948 VA: 0x65AE948
	public void ShowInMap() { }

	// RVA: 0x65AFC14 Offset: 0x65AFC14 VA: 0x65AFC14
	public void UpdateModelEffect() { }

	// RVA: 0x65B50E8 Offset: 0x65B50E8 VA: 0x65B50E8
	public bool get_IsOpenByMission() { }

	// RVA: 0x65B5140 Offset: 0x65B5140 VA: 0x65B5140
	public void SetMissionInfo(byte PELPPHDJIDA, float BBGJHDNDDPP, ResourceID EGLHPNBMMDO) { }

	// RVA: 0x65B55DC Offset: 0x65B55DC VA: 0x65B55DC
	public EUIHudTreasuryMapState GetTreasuryState() { }

	// RVA: 0x65B574C Offset: 0x65B574C VA: 0x65B574C
	protected void CNIIJPPNILO(byte AFLOKFJINHC, byte PJNPMDCNNCA) { }

	// RVA: 0x65B53B8 Offset: 0x65B53B8 VA: 0x65B53B8
	protected void PPPHAMDNKBE(bool OPDFDKHJAIO) { }

	// RVA: 0x65B57F0 Offset: 0x65B57F0 VA: 0x65B57F0
	private void CKCLKHNENPJ(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x65B32FC Offset: 0x65B32FC VA: 0x65B32FC
	private void OEAKJONHHEB(bool EFOAPKBHKGO) { }

	// RVA: 0x65B09F0 Offset: 0x65B09F0 VA: 0x65B09F0
	private void NBBLFPIHCBG() { }

	// RVA: 0x65B59A8 Offset: 0x65B59A8 VA: 0x65B59A8
	private void KACEAELBHGJ() { }

	// RVA: 0x65B5D04 Offset: 0x65B5D04 VA: 0x65B5D04
	public void OnAddPlayer(uint FOJGBPIKPAM) { }

	// RVA: 0x65B5E2C Offset: 0x65B5E2C VA: 0x65B5E2C
	public void OnRemovePlayer(uint FOJGBPIKPAM) { }

	// RVA: 0x65B6088 Offset: 0x65B6088 VA: 0x65B6088
	public void OnSyncTriggerPlayers(List<uint> ENCHKGNIGJG) { }

	// RVA: 0x65B6518 Offset: 0x65B6518 VA: 0x65B6518
	public bool IsMultiTeamInTrigger() { }

	// RVA: 0x65B66A8 Offset: 0x65B66A8 VA: 0x65B66A8
	public int TeammateCountInTrigger(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x65B6894 Offset: 0x65B6894 VA: 0x65B6894
	public float GetChargeProgress() { }

	// RVA: 0x65B68EC Offset: 0x65B68EC VA: 0x65B68EC Slot: 89
	public bool IsInChargeTrigger() { }

	// RVA: 0x65B6A64 Offset: 0x65B6A64 VA: 0x65B6A64
	public bool InTriggerAllIsEnemy() { }

	// RVA: 0x65B6B84 Offset: 0x65B6B84 VA: 0x65B6B84
	private bool BDDDHINNOCA(ulong HNAJKPLCCDD) { }

	// RVA: 0x65B6D28 Offset: 0x65B6D28 VA: 0x65B6D28
	private void OHMMNPDOPHC(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x65B6E50 Offset: 0x65B6E50 VA: 0x65B6E50 Slot: 32
	public override void RecycleForInGameReload() { }

	// RVA: 0x65B6F58 Offset: 0x65B6F58 VA: 0x65B6F58 Slot: 88
	public override string GetBotAgentRuntimeData() { }

	// RVA: 0x65B7080 Offset: 0x65B7080 VA: 0x65B7080
	public bool TryUpgradeTreasury() { }

	// RVA: 0x65B7578 Offset: 0x65B7578 VA: 0x65B7578
	public bool get_HasUpgraded() { }

	// RVA: 0x65B75D0 Offset: 0x65B75D0 VA: 0x65B75D0
	public bool get_CanShowUpgrade() { }

	// RVA: 0x65B7680 Offset: 0x65B7680 VA: 0x65B7680
	public bool get_IsUpgrading() { }

	// RVA: 0x65B76E0 Offset: 0x65B76E0 VA: 0x65B76E0
	public void OnTreasuryUpgrade(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x65B7E38 Offset: 0x65B7E38 VA: 0x65B7E38
	private void OPOFGAJHBII() { }

	// RVA: 0x65B80B0 Offset: 0x65B80B0 VA: 0x65B80B0
	private void GDMBNCGCMND() { }

	// RVA: 0x65B3574 Offset: 0x65B3574 VA: 0x65B3574
	private void PAGECFOADJH() { }

	// RVA: 0x65B810C Offset: 0x65B810C VA: 0x65B810C Slot: 92
	protected virtual void JBDAFJHCCKO(ulong AFLOKFJINHC, ulong PJNPMDCNNCA) { }

	// RVA: 0x65B30D0 Offset: 0x65B30D0 VA: 0x65B30D0
	private bool IHKIBHHBJOH() { }

	// RVA: 0x65B84E4 Offset: 0x65B84E4 VA: 0x65B84E4
	private void HNEHBIOACHH(ObserverSwitchContext HKMMKMOFEBN) { }

	// RVA: 0x65B8580 Offset: 0x65B8580 VA: 0x65B8580
	private void FAFHILFLFHE(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x65B2DB4 Offset: 0x65B2DB4 VA: 0x65B2DB4
	private void EBMADCHJHFE(bool MMDPLEHGMJG, ResourceID HLNIMJBLPNC, ResourceID ILLMIDKAIHK, Transform DMNLKHIKMBH) { }

	// RVA: 0x65B88FC Offset: 0x65B88FC VA: 0x65B88FC
	private void NINPHLDIFJC() { }

	// RVA: 0x65B89C0 Offset: 0x65B89C0 VA: 0x65B89C0
	private void BGAAHCCAGLA() { }

	// RVA: 0x65B8A84 Offset: 0x65B8A84 VA: 0x65B8A84
	private void KGLIFMMEODO() { }

	// RVA: 0x65B8750 Offset: 0x65B8750 VA: 0x65B8750
	private uint LIDDDOHCFMO(ResourceID NFJHDPKIAJC, Transform DMNLKHIKMBH) { }

	// RVA: 0x65B8CB4 Offset: 0x65B8CB4 VA: 0x65B8CB4
	private void CJNCJNJAHBC(uint EIECGJDANGA, bool CFCJDKADMHO, Object APLOHOJKLAG) { }

	// RVA: 0x65B8B48 Offset: 0x65B8B48 VA: 0x65B8B48
	private void JFOFGCCOOBN(GameObject ALFKIDGEJPC, bool ENHIEAJKIHF) { }

	// RVA: 0x65B8EB4 Offset: 0x65B8EB4 VA: 0x65B8EB4
	private void KKGEEFJCIJH(GameObject ALFKIDGEJPC) { }

	// RVA: 0x65B9168 Offset: 0x65B9168 VA: 0x65B9168 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x65B93B4 Offset: 0x65B93B4 VA: 0x65B93B4 Slot: 93
	protected virtual void JHNCGABKHLF(bool AFLOKFJINHC, bool PJNPMDCNNCA) { }

	// RVA: 0x65B9650 Offset: 0x65B9650 VA: 0x65B9650
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x65B9814 Offset: 0x65B9814 VA: 0x65B9814
	private void FFCFPKPEFGO() { }

	// RVA: 0x65B9818 Offset: 0x65B9818 VA: 0x65B9818
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x65B9820 Offset: 0x65B9820 VA: 0x65B9820
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x65B9828 Offset: 0x65B9828 VA: 0x65B9828
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x65B9830 Offset: 0x65B9830 VA: 0x65B9830
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x65B9838 Offset: 0x65B9838 VA: 0x65B9838
	public void <>iFixBaseProxy_OnReUse() { }

	// RVA: 0x65B9840 Offset: 0x65B9840 VA: 0x65B9840
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x65B9848 Offset: 0x65B9848 VA: 0x65B9848
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x65B9850 Offset: 0x65B9850 VA: 0x65B9850
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x65B9858 Offset: 0x65B9858 VA: 0x65B9858
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x65B9860 Offset: 0x65B9860 VA: 0x65B9860
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x65B9868 Offset: 0x65B9868 VA: 0x65B9868
	public void <>iFixBaseProxy_RecycleForInGameReload() { }

	// RVA: 0x65B9870 Offset: 0x65B9870 VA: 0x65B9870
	public string <>iFixBaseProxy_GetBotAgentRuntimeData() { }

	// RVA: 0x65B9878 Offset: 0x65B9878 VA: 0x65B9878
	public void <>iFixBaseProxy_OnOnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PFBOAGEBBAJ // TypeDefIndex: 35924
{

	// Fields
	public int value__; // 0x0
	public const LevelTreasury.PFBOAGEBBAJ Add = 0;
	public const LevelTreasury.PFBOAGEBBAJ Destroy = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum CPKNABFLIOM // TypeDefIndex: 35925
{

	// Fields
	public int value__; // 0x0
	public const LevelTreasury.CPKNABFLIOM ETreasuryModelAction_ShowOrHide = 0;
	public const LevelTreasury.CPKNABFLIOM ETreasuryModelAction_OpenChanged = 1;
}
