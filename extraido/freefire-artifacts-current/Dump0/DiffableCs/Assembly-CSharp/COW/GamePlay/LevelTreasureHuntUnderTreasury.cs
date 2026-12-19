// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelTreasureHuntUnderTreasury : BaseLevelObject // TypeDefIndex: 35923
{

	// Fields
	[Header("Main info")]
	public Transform m_ModelTrans; // 0x138
	public Transform m_ColliderTrans; // 0x140
	public Transform m_CenterTrans; // 0x148
	[Header("Button info")]
	public string m_ButtonResName; // 0x150
	public Transform m_ButtonTrans; // 0x158
	[Header("FrontDoor info")]
	public string m_FrontDoorResName_A; // 0x160
	public string m_FrontDoorResName_B; // 0x168
	public string m_FrontDoorBreakResName; // 0x170
	public Transform m_FrontDoorTrans; // 0x178
	public Transform m_FrontDoorTrans_1; // 0x180
	[Header("BackDoor info")]
	public string m_BackDoorResName; // 0x188
	public Transform m_BackDoorTrans; // 0x190
	[Header("Treasury info")]
	public string m_TreasuryResName; // 0x198
	public Transform m_TreasuryTrans; // 0x1A0
	private float FGBHNHJHNKE; // 0x1A8
	private bool BDBOLKJGEEK; // 0x1AC
	private KEIDODJCPNI FGBIKCMGDJC; // 0x1B0
	private KOHDPODOCKD FGLNNFLOJCO; // 0x1B4
	private readonly Dictionary<ResourceID, uint> MPKLJMDNCAK; // 0x1B8
	private readonly Dictionary<ResourceID, GameObject> OKBICNAKODG; // 0x1C0
	private EntityVisualEffectManager OJALKDKIIOI; // 0x1C8
	private TreasureHuntButtonEffectView MIJGDCFINGH; // 0x1D0
	private Collider EJOFCNAOCJI; // 0x1D8
	private GameObject BGONBIGMGCD; // 0x1E0
	private Animator FMGBBEOEDPC; // 0x1E8
	private TreasurehuntUnderTreasuryEffectView EGHBAAGHOGC; // 0x1F0
	private TreasureHuntFrontDoorEffectView IHDNMKCLHOK; // 0x1F8
	private bool OMJPDICLLAH; // 0x200
	private ETreasureHuntMapIconState IMLONHKKEMF; // 0x204
	private uint IKONEPGBDIP; // 0x208
	private uint ABKOOKGAHMN; // 0x20C
	private bool JHHKHMMBMMB; // 0x210
	private uint OAGFAOPIIIA; // 0x214
	private uint MOHOGNMCNCC; // 0x218

	// Properties
	public bool IBEMAHMGGBG { get; set; }
	public ETreasureHuntMapIconState ELMHEDBPLCO { get; set; }
	public KEIDODJCPNI KMGBCFAFDIO { get; }
	public KOHDPODOCKD PKAGIBBIHJM { get; }

	// Methods

	// RVA: 0x65A8190 Offset: 0x65A8190 VA: 0x65A8190
	public bool get_ShowMapIconUIFX() { }

	// RVA: 0x65A81F0 Offset: 0x65A81F0 VA: 0x65A81F0
	public void set_ShowMapIconUIFX(bool JMBIHKHIHFF) { }

	// RVA: 0x65A8250 Offset: 0x65A8250 VA: 0x65A8250
	public ETreasureHuntMapIconState get_MapIconState() { }

	// RVA: 0x65A82A8 Offset: 0x65A82A8 VA: 0x65A82A8
	public void set_MapIconState(ETreasureHuntMapIconState JMBIHKHIHFF) { }

	// RVA: 0x65A8310 Offset: 0x65A8310 VA: 0x65A8310
	private EntityVisualEffectManager BNPEIJKAJJN() { }

	// RVA: 0x65A83AC Offset: 0x65A83AC VA: 0x65A83AC
	public KEIDODJCPNI get_State() { }

	// RVA: 0x65A8404 Offset: 0x65A8404 VA: 0x65A8404
	public KOHDPODOCKD get_MapState() { }

	// RVA: 0x65A845C Offset: 0x65A845C VA: 0x65A845C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x65A84E4 Offset: 0x65A84E4 VA: 0x65A84E4 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x65A8604 Offset: 0x65A8604 VA: 0x65A8604 Slot: 34
	protected override void OnUserDefineReplicationInfo() { }

	// RVA: 0x65A875C Offset: 0x65A875C VA: 0x65A875C Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x65A87BC Offset: 0x65A87BC VA: 0x65A87BC
	private void JKJFGAPGMPB(uint EPFIBCFCEIM, uint MIGJDKNOKIF) { }

	// RVA: 0x65A89F4 Offset: 0x65A89F4 VA: 0x65A89F4 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x65A8AFC Offset: 0x65A8AFC VA: 0x65A8AFC
	private void PJPAONNJCLI() { }

	// RVA: 0x65A8C10 Offset: 0x65A8C10 VA: 0x65A8C10 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x65A8D9C Offset: 0x65A8D9C VA: 0x65A8D9C Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x65A8E1C Offset: 0x65A8E1C VA: 0x65A8E1C Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x65A919C Offset: 0x65A919C VA: 0x65A919C Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x65A9C8C Offset: 0x65A9C8C VA: 0x65A9C8C Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x65A9ED8 Offset: 0x65A9ED8 VA: 0x65A9ED8 Slot: 85
	protected override void AGEONHFILAB(bool GPIGNFPBCEJ) { }

	// RVA: 0x65AA6FC Offset: 0x65AA6FC VA: 0x65AA6FC
	public void UpdateMapState(KOHDPODOCKD ANOBCEHHIMP, bool PALFIPKFIIL) { }

	// RVA: 0x65A9B00 Offset: 0x65A9B00 VA: 0x65A9B00
	public void ChangeMapIconState(ETreasureHuntMapIconState HEFKOLDIFCC) { }

	// RVA: 0x65A97E0 Offset: 0x65A97E0 VA: 0x65A97E0
	private void KGJLOKKKJCL() { }

	// RVA: 0x65ABB90 Offset: 0x65ABB90 VA: 0x65ABB90
	private void GILEMAILGCA(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x65ABC1C Offset: 0x65ABC1C VA: 0x65ABC1C
	private void BLALLGHCDLD(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x65ABDBC Offset: 0x65ABDBC VA: 0x65ABDBC
	private void JEMKPIOJJHL(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x65AC0D8 Offset: 0x65AC0D8 VA: 0x65AC0D8
	private void MIDADGKFPHI(uint KKCMLFDNNCD) { }

	// RVA: 0x65AC428 Offset: 0x65AC428 VA: 0x65AC428
	private void OMPGCHBELKG(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x65AC5AC Offset: 0x65AC5AC VA: 0x65AC5AC
	private void FDFKBLCBKFD() { }

	// RVA: 0x65AB60C Offset: 0x65AB60C VA: 0x65AB60C
	private void ACABKADPACN() { }

	// RVA: 0x65AC698 Offset: 0x65AC698 VA: 0x65AC698
	private void ICKGELBDMDC() { }

	// RVA: 0x65AC8F4 Offset: 0x65AC8F4 VA: 0x65AC8F4
	private void BFMBEFKOOGE(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x65A9F5C Offset: 0x65A9F5C VA: 0x65A9F5C
	private void LOELEENOIDO() { }

	// RVA: 0x65ACF00 Offset: 0x65ACF00 VA: 0x65ACF00
	public void ForceTryShowModel() { }

	// RVA: 0x65ACF94 Offset: 0x65ACF94 VA: 0x65ACF94
	public void ResetNeedSyncModel() { }

	// RVA: 0x65ACAF4 Offset: 0x65ACAF4 VA: 0x65ACAF4
	private void KAKMPHANJCL() { }

	// RVA: 0x65AA5B8 Offset: 0x65AA5B8 VA: 0x65AA5B8
	private void NKJNCMBNHAI() { }

	// RVA: 0x65AD144 Offset: 0x65AD144 VA: 0x65AD144
	public void RefreshTreasuryVisible(bool EFOAPKBHKGO) { }

	// RVA: 0x65AB26C Offset: 0x65AB26C VA: 0x65AB26C
	private void FIHPBIGKJAB(ResourceID BPKHAGEHPGH, Transform CGBFKGHCDGL, ManagedVisualInstanceHolder.OnManagedInstanceAttached PKDILIFGKIM) { }

	// RVA: 0x65AB4C4 Offset: 0x65AB4C4 VA: 0x65AB4C4
	private void DBGHGAHNILM(ResourceID BPKHAGEHPGH) { }

	// RVA: 0x65AA46C Offset: 0x65AA46C VA: 0x65AA46C
	private void IDABLEKNFFE() { }

	// RVA: 0x65AB164 Offset: 0x65AB164 VA: 0x65AB164
	private ResourceID EDKPKJILGEB(string NBHIGLOADEJ) { }

	// RVA: 0x65A95C0 Offset: 0x65A95C0 VA: 0x65A95C0
	private void DKIAKCLIPJE() { }

	// RVA: 0x65AAD0C Offset: 0x65AAD0C VA: 0x65AAD0C
	private void FPAKOFFPNOI(ResourceID BPKHAGEHPGH) { }

	// RVA: 0x65AABC0 Offset: 0x65AABC0 VA: 0x65AABC0
	private void CEJIFADAHON(ResourceID BPKHAGEHPGH) { }

	// RVA: 0x65AD23C Offset: 0x65AD23C VA: 0x65AD23C
	private void JACBAMKILDE() { }

	// RVA: 0x65AD444 Offset: 0x65AD444 VA: 0x65AD444
	public bool CheckOpenDoorTrigger() { }

	// RVA: 0x65AD4F8 Offset: 0x65AD4F8 VA: 0x65AD4F8
	public void SetTriggerInfo(Collider EEEIAJMJPGL) { }

	// RVA: 0x65AD62C Offset: 0x65AD62C VA: 0x65AD62C
	public void ReSetTriggerInfo() { }

	// RVA: 0x65AAA2C Offset: 0x65AAA2C VA: 0x65AAA2C
	private void EIJPKGLJKNL() { }

	// RVA: 0x65ACA78 Offset: 0x65ACA78 VA: 0x65ACA78
	private Transform NJDBIBMEMDJ() { }

	// RVA: 0x65AB3C0 Offset: 0x65AB3C0 VA: 0x65AB3C0
	private ResourceID JEHJNFNOGKN() { }

	// RVA: 0x65ACE7C Offset: 0x65ACE7C VA: 0x65ACE7C
	private ResourceID EFIOINJAIHE() { }

	// RVA: 0x65AD68C Offset: 0x65AD68C VA: 0x65AD68C
	public ResourceID GetDigAnimResId() { }

	// RVA: 0x65A8C84 Offset: 0x65A8C84 VA: 0x65A8C84
	private void IOHEBJIHNHB() { }

	// RVA: 0x65AD788 Offset: 0x65AD788 VA: 0x65AD788
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x65AD868 Offset: 0x65AD868 VA: 0x65AD868
	private void MOHCDBDKKJJ() { }

	[CompilerGenerated]
	// RVA: 0x65AD8BC Offset: 0x65AD8BC VA: 0x65AD8BC
	private void AKKJBNFEFMH() { }

	// RVA: 0x65AD954 Offset: 0x65AD954 VA: 0x65AD954
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x65AD95C Offset: 0x65AD95C VA: 0x65AD95C
	public void <>iFixBaseProxy_OnUserDefineReplicationInfo() { }

	// RVA: 0x65AD964 Offset: 0x65AD964 VA: 0x65AD964
	public int <>iFixBaseProxy_GetMaxRepDataCount() { }

	// RVA: 0x65AD96C Offset: 0x65AD96C VA: 0x65AD96C
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x65AD974 Offset: 0x65AD974 VA: 0x65AD974
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x65AD97C Offset: 0x65AD97C VA: 0x65AD97C
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x65AD984 Offset: 0x65AD984 VA: 0x65AD984
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x65AD98C Offset: 0x65AD98C VA: 0x65AD98C
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x65AD994 Offset: 0x65AD994 VA: 0x65AD994
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }

	// RVA: 0x65AD99C Offset: 0x65AD99C VA: 0x65AD99C
	public void <>iFixBaseProxy_AGEONHFILAB(bool P0) { }
}
