// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelTreasureHuntNormalTreasure : BaseLevelObject // TypeDefIndex: 35922
{

	// Fields
	[Header("Not Dig UIFX info")]
	private string DEBMOEAFFNF; // 0x138
	public Transform NotDigUIFXContainer; // 0x140
	[Header("Teammate Diged UIFX info")]
	private string IHEJHNJOAGH; // 0x148
	public Transform TeammateDigedUIFXContainer; // 0x150
	[Header("Digging UIFX info")]
	private string ECBJNPICLMI; // 0x158
	public Transform DiggingUIFXContainer; // 0x160
	private GameObject OIDBHNFMNOK; // 0x168
	public SphereCollider DigCollider; // 0x170
	public Transform AdjustPosition; // 0x178
	public Transform MainTransform; // 0x180
	private uint KBPDBBABFCJ; // 0x188
	private uint DKBBPEPCEKJ; // 0x18C
	private uint AMLFEJFJOLH; // 0x190
	private float BKIHBFNALEA; // 0x194
	private bool HMBNLODNNNM; // 0x198
	private bool OMJPDICLLAH; // 0x199
	private uint ABKOOKGAHMN; // 0x19C
	private float FGBHNHJHNKE; // 0x1A0
	private KONNILEOMIH ECILOABFHOE; // 0x1A4
	private KOHDPODOCKD FGBIKCMGDJC; // 0x1A8
	private ETreasureHuntMapIconState IMLONHKKEMF; // 0x1AC
	private EntityVisualEffectManager OJALKDKIIOI; // 0x1B0

	// Properties
	public KONNILEOMIH JFNABFHJNFD { get; set; }
	public bool IBEMAHMGGBG { get; set; }
	public KOHDPODOCKD KMGBCFAFDIO { get; set; }
	public ETreasureHuntMapIconState ELMHEDBPLCO { get; set; }

	// Methods

	// RVA: 0x65A5B24 Offset: 0x65A5B24 VA: 0x65A5B24
	public KONNILEOMIH get_NormalTreasureType() { }

	// RVA: 0x65A5B84 Offset: 0x65A5B84 VA: 0x65A5B84
	public void set_NormalTreasureType(KONNILEOMIH JMBIHKHIHFF) { }

	// RVA: 0x65A5BEC Offset: 0x65A5BEC VA: 0x65A5BEC
	public bool get_ShowMapIconUIFX() { }

	// RVA: 0x65A5C4C Offset: 0x65A5C4C VA: 0x65A5C4C
	public void set_ShowMapIconUIFX(bool JMBIHKHIHFF) { }

	// RVA: 0x65A5CAC Offset: 0x65A5CAC VA: 0x65A5CAC
	public KOHDPODOCKD get_State() { }

	// RVA: 0x65A5D04 Offset: 0x65A5D04 VA: 0x65A5D04
	public void set_State(KOHDPODOCKD JMBIHKHIHFF) { }

	// RVA: 0x65A5D6C Offset: 0x65A5D6C VA: 0x65A5D6C
	public ETreasureHuntMapIconState get_MapIconState() { }

	// RVA: 0x65A5DC4 Offset: 0x65A5DC4 VA: 0x65A5DC4
	public void set_MapIconState(ETreasureHuntMapIconState JMBIHKHIHFF) { }

	// RVA: 0x65A5E2C Offset: 0x65A5E2C VA: 0x65A5E2C
	private EntityVisualEffectManager BNPEIJKAJJN() { }

	// RVA: 0x65A5EC8 Offset: 0x65A5EC8 VA: 0x65A5EC8 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x65A5F50 Offset: 0x65A5F50 VA: 0x65A5F50 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x65A6058 Offset: 0x65A6058 VA: 0x65A6058 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x65A635C Offset: 0x65A635C VA: 0x65A635C Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x65A63DC Offset: 0x65A63DC VA: 0x65A63DC Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x65A67BC Offset: 0x65A67BC VA: 0x65A67BC Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x65A6D78 Offset: 0x65A6D78 VA: 0x65A6D78
	private bool CFEOBIIAPKE() { }

	// RVA: 0x65A6F20 Offset: 0x65A6F20 VA: 0x65A6F20
	private void KIKBBMIHAPE() { }

	// RVA: 0x65A6204 Offset: 0x65A6204 VA: 0x65A6204
	private void GMGOHDEONGD() { }

	// RVA: 0x65A6DE4 Offset: 0x65A6DE4 VA: 0x65A6DE4
	private ResourceID KDMFDIHDPEH(uint OCFCBKMKBCK) { }

	// RVA: 0x65A744C Offset: 0x65A744C VA: 0x65A744C
	public ResourceID GetDigAnimResId() { }

	// RVA: 0x65A722C Offset: 0x65A722C VA: 0x65A722C
	private void KGJLOKKKJCL(bool KBFIJEEKAEP = false) { }

	// RVA: 0x65A7AD4 Offset: 0x65A7AD4 VA: 0x65A7AD4 Slot: 31
	protected override void OnUpdateVisibleStateByStreamer(Vector3 KIEPMOAODDM, Vector3 OBGOPOJPNEJ) { }

	// RVA: 0x65A78C0 Offset: 0x65A78C0 VA: 0x65A78C0
	private void OMLGGPBCMFL(bool KBFIJEEKAEP = false) { }

	// RVA: 0x65A6758 Offset: 0x65A6758 VA: 0x65A6758
	public bool CanDig() { }

	// RVA: 0x65A7F1C Offset: 0x65A7F1C VA: 0x65A7F1C
	private void IPEPJNADKBH() { }

	// RVA: 0x65A7D74 Offset: 0x65A7D74 VA: 0x65A7D74
	private void KPEGEBAJCBA() { }

	// RVA: 0x65A7E48 Offset: 0x65A7E48 VA: 0x65A7E48
	private void OENNNIBOEKG() { }

	// RVA: 0x65A7344 Offset: 0x65A7344 VA: 0x65A7344
	private ResourceID EDKPKJILGEB(string NBHIGLOADEJ) { }

	// RVA: 0x65A6180 Offset: 0x65A6180 VA: 0x65A6180
	private void MPCHOHMMDKF() { }

	// RVA: 0x65A757C Offset: 0x65A757C VA: 0x65A757C
	private void LMNLFNHFCIE(ETreasureHuntMapIconState HEFKOLDIFCC, bool CAPDFCKBDLH) { }

	// RVA: 0x65A6C2C Offset: 0x65A6C2C VA: 0x65A6C2C
	private void FLGPAGEJPKL() { }

	// RVA: 0x65A7744 Offset: 0x65A7744 VA: 0x65A7744
	private void EIJPKGLJKNL() { }

	// RVA: 0x65A80A4 Offset: 0x65A80A4 VA: 0x65A80A4
	public void .ctor() { }

	// RVA: 0x65A8160 Offset: 0x65A8160 VA: 0x65A8160
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x65A8168 Offset: 0x65A8168 VA: 0x65A8168
	public void <>iFixBaseProxy_OnRecycle() { }

	// RVA: 0x65A8170 Offset: 0x65A8170 VA: 0x65A8170
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x65A8178 Offset: 0x65A8178 VA: 0x65A8178
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x65A8180 Offset: 0x65A8180 VA: 0x65A8180
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x65A8188 Offset: 0x65A8188 VA: 0x65A8188
	public void <>iFixBaseProxy_OnUpdateVisibleStateByStreamer(Vector3 P0, Vector3 P1) { }
}
