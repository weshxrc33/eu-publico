// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class UGCLevelMiniSentry : BaseAutoGenIDLevelObject // TypeDefIndex: 36100
{

	// Fields
	private const float DJOANMCEFGM = 100;
	public Transform Root; // 0x138
	public Transform RotY; // 0x140
	public Transform Center; // 0x148
	public Transform FirePoint; // 0x150
	public GameObject TeammateEffects; // 0x158
	public GameObject EnemyEffects; // 0x160
	public float AngleSpeed; // 0x168
	public float AngleUp; // 0x16C
	public float AngleDown; // 0x170
	public Vector3 FirePosLocalPosition; // 0x174
	public float FireAngle; // 0x180
	public Animator FireAnimator; // 0x188
	public Vector3 ExplodeEffectScale; // 0x190
	public GameObject AttackRangeEffect; // 0x1A0
	private TransformRotater JGIMNJKMDBO; // 0x1A8
	private HMGPJFPFGNN FICFOKHCKGB; // 0x1B0
	private Vector3 BKDPCONPOIN; // 0x1C8
	private bool GGEKNNIAEOC; // 0x1D4
	private ParticleSystem FGNIEDDFDFH; // 0x1D8
	protected bool NOHOEDJKGGB; // 0x1E0
	[CompilerGenerated]
	private UGCAimAssistEntityRepItem <KLICEGPCGBJ>k__BackingField; // 0x1E8
	private uint FHMBAENNKDP; // 0x1F0
	private uint IEGECBLNEEP; // 0x1F4
	private JKHJIPFKBJL OBPDLFMOLDA; // 0x1F8
	private GameObject ECLPNFFINNL; // 0x200

	// Properties
	public UGCAimAssistEntityRepItem HDDAJGJFEHJ { get; set; }
	private Vector3 IKJGBNAPIOG { get; }
	private Vector3 ABCKDGBFBJC { get; }
	public uint GFGCCCJFHFL { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6642074 Offset: 0x6642074 VA: 0x6642074
	public UGCAimAssistEntityRepItem get_AimAssistEntityRepItem() { }

	[CompilerGenerated]
	// RVA: 0x664207C Offset: 0x664207C VA: 0x664207C
	private void LKMPNJEPMHL(UGCAimAssistEntityRepItem JMBIHKHIHFF) { }

	// RVA: 0x6642088 Offset: 0x6642088 VA: 0x6642088 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6642110 Offset: 0x6642110 VA: 0x6642110
	private Vector3 EDGBHMGDLEK() { }

	// RVA: 0x6642178 Offset: 0x6642178 VA: 0x6642178
	private Vector3 NFNLMNPBDKP() { }

	// RVA: 0x66421E0 Offset: 0x66421E0 VA: 0x66421E0
	public uint get_TeamId() { }

	// RVA: 0x6642238 Offset: 0x6642238 VA: 0x6642238
	public void set_TeamId(uint JMBIHKHIHFF) { }

	// RVA: 0x66422A0 Offset: 0x66422A0 VA: 0x66422A0 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x66423A4 Offset: 0x66423A4 VA: 0x66423A4
	public void Init(OMCFACAINKF EJKFIDAHCHH, string GFHCKJJNHMI) { }

	// RVA: 0x6642488 Offset: 0x6642488 VA: 0x6642488
	private void GJHJOBNNCAN() { }

	// RVA: 0x6642A3C Offset: 0x6642A3C VA: 0x6642A3C Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x6642A9C Offset: 0x6642A9C VA: 0x6642A9C Slot: 64
	public override bool CreateDynamicallyForUGC(string GFHCKJJNHMI) { }

	// RVA: 0x6642B58 Offset: 0x6642B58 VA: 0x6642B58 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x6642E84 Offset: 0x6642E84 VA: 0x6642E84
	public bool IsSameTeam(HMGPJFPFGNN HEMMGKMEMIJ) { }

	// RVA: 0x6642FE0 Offset: 0x6642FE0 VA: 0x6642FE0
	public uint MaxHP() { }

	// RVA: 0x66427E8 Offset: 0x66427E8 VA: 0x66427E8
	private void LNPGEBMCPCG() { }

	// RVA: 0x6643040 Offset: 0x6643040 VA: 0x6643040
	private void DHPJAMFGFCP(object[] MKMFPEHLKJD) { }

	// RVA: 0x66430D8 Offset: 0x66430D8 VA: 0x66430D8
	public void OnTargetChange(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x6643268 Offset: 0x6643268 VA: 0x6643268
	public void OnRoatationChange(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x6643414 Offset: 0x6643414 VA: 0x6643414
	public void OnStatusChange(uint AFLOKFJINHC, uint PJNPMDCNNCA) { }

	// RVA: 0x6643390 Offset: 0x6643390 VA: 0x6643390
	private void CDDOGHMAGGD(float ELODGGGIDLK, float DBDDKHDHPBO) { }

	// RVA: 0x66439BC Offset: 0x66439BC VA: 0x66439BC
	private void JJNMKOJBLME() { }

	// RVA: 0x6643A48 Offset: 0x6643A48 VA: 0x6643A48 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6643E5C Offset: 0x6643E5C VA: 0x6643E5C
	private void BFODAONHCMP(Player EBJFCDMDKEM, bool BPNJIGOPLNB) { }

	// RVA: 0x66443E8 Offset: 0x66443E8 VA: 0x66443E8
	private Vector3 MDCGAFAEOOH(Player EBJFCDMDKEM, bool BPNJIGOPLNB) { }

	// RVA: 0x66440C8 Offset: 0x66440C8 VA: 0x66440C8
	private void OAOOCFILOGG(NetworkAIPawn IBNPBDMHKKG, bool BPNJIGOPLNB) { }

	// RVA: 0x6645148 Offset: 0x6645148 VA: 0x6645148
	private Vector3 DFEMEHGKMNL(NetworkAIPawn IBNPBDMHKKG, bool BPNJIGOPLNB) { }

	// RVA: 0x66450AC Offset: 0x66450AC VA: 0x66450AC
	private float ICEPDLMMKKO(float KIEPMOAODDM, float OBGOPOJPNEJ) { }

	// RVA: 0x6644B00 Offset: 0x6644B00 VA: 0x6644B00
	private void KGFPDMPEJAM(Vector3 KBCGOIADFAF, Vector3 OCNLEDJNJAE) { }

	// RVA: 0x6644E10 Offset: 0x6644E10 VA: 0x6644E10
	private void LGBKKKEAOEF() { }

	// RVA: 0x6645538 Offset: 0x6645538 VA: 0x6645538 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x66455B8 Offset: 0x66455B8 VA: 0x66455B8
	private void MJAMFLMPOMH(float JFNNEFJACOK) { }

	// RVA: 0x6643858 Offset: 0x6643858 VA: 0x6643858
	private void HEGKNNHKPJG(float ELODGGGIDLK, float DBDDKHDHPBO) { }

	// RVA: 0x6644334 Offset: 0x6644334 VA: 0x6644334
	private void HBEFBGPPADM(Vector3 NAMFLEDCGNB) { }

	// RVA: 0x664584C Offset: 0x664584C VA: 0x664584C
	private void JFMGPMHDPKI() { }

	// RVA: 0x6642940 Offset: 0x6642940 VA: 0x6642940
	private void EOBOKMANCKL() { }

	// RVA: 0x6644FFC Offset: 0x6644FFC VA: 0x6644FFC
	private void PANGCAADHND() { }

	// RVA: 0x66437A8 Offset: 0x66437A8 VA: 0x66437A8
	private void COGKCALPKBM() { }

	// RVA: 0x66458A8 Offset: 0x66458A8 VA: 0x66458A8
	private void EKLDAAMFNBH(ResourceID KEDOBEABDHB, ResourceID ABOIEBPGOPA) { }

	// RVA: 0x66429E8 Offset: 0x66429E8 VA: 0x66429E8
	private void OPIONNGCFID() { }

	// RVA: 0x66459E8 Offset: 0x66459E8 VA: 0x66459E8
	public void UpdateAttackRange(bool EFOAPKBHKGO, float BKGJFNMBHMO) { }

	// RVA: 0x6645B1C Offset: 0x6645B1C VA: 0x6645B1C Slot: 61
	public override void OnSyncUGCEntityProperty(long JOIAPKGLDKP, UGCSimpleValue PJNPMDCNNCA) { }

	// RVA: 0x6645E04 Offset: 0x6645E04 VA: 0x6645E04
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x6645E90 Offset: 0x6645E90 VA: 0x6645E90
	private void CDNEGOGEOAJ() { }

	// RVA: 0x6645E94 Offset: 0x6645E94 VA: 0x6645E94
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x6645E9C Offset: 0x6645E9C VA: 0x6645E9C
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x6645EA4 Offset: 0x6645EA4 VA: 0x6645EA4
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x6645EAC Offset: 0x6645EAC VA: 0x6645EAC
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }

	// RVA: 0x6645EB4 Offset: 0x6645EB4 VA: 0x6645EB4
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x6645EBC Offset: 0x6645EBC VA: 0x6645EBC
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x6645EC4 Offset: 0x6645EC4 VA: 0x6645EC4
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x6645ECC Offset: 0x6645ECC VA: 0x6645ECC
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}
