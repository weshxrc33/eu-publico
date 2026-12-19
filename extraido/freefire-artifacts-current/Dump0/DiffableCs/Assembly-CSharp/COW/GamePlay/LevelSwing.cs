// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelSwing : BaseLevelObject // TypeDefIndex: 35878
{

	// Fields
	private const float DDEJABOGJOA = 6.3;
	private const float BOIKDHBDJJN = 2.433;
	private const float ABKBDMJKIJP = 4;
	public float MaxSwingAngle; // 0x138
	public float SwingPeriod; // 0x13C
	public Vector3 SwingAxis; // 0x140
	public AnimRef SittingAnimation; // 0x150
	public AnimRef SittingAnimationFemale; // 0x158
	public Collider SwingCollider; // 0x160
	public Transform SeatTransform; // 0x168
	public Transform JumpOffPosition; // 0x170
	public Transform RotatePivot; // 0x178
	private HMGPJFPFGNN ECPPOCKABPH; // 0x180
	private HMGPJFPFGNN ELBCEEHEDJG; // 0x198
	private Quaternion KPNCDLCEJLK; // 0x1B0
	private float NEKCNDOBECJ; // 0x1C0
	private float MPBMHGFJFLA; // 0x1C4
	private float AFFIKEDHEMD; // 0x1C8
	private bool NNEKCJENOCC; // 0x1CC
	private float HLGHDACOLKB; // 0x1D0
	private float JCKFCMHEBAK; // 0x1D4
	private LevelSwingModel KJJLLABHLAG; // 0x1D8
	private Transform EIFKCPJCHDA; // 0x1E0
	private Transform OKLNKDHGKNF; // 0x1E8
	private Transform IEEIKDPKFGK; // 0x1F0

	// Methods

	// RVA: 0x6574B44 Offset: 0x6574B44 VA: 0x6574B44 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x6574BCC Offset: 0x6574BCC VA: 0x6574BCC Slot: 81
	protected override void OnModelShowed() { }

	// RVA: 0x6574F10 Offset: 0x6574F10 VA: 0x6574F10 Slot: 82
	protected override void JJLPGKAAMEI() { }

	// RVA: 0x6574C80 Offset: 0x6574C80 VA: 0x6574C80
	private void ABDKAJIEMFP() { }

	// RVA: 0x6575144 Offset: 0x6575144 VA: 0x6575144
	private void MMENDLOGMEE() { }

	// RVA: 0x6575230 Offset: 0x6575230 VA: 0x6575230 Slot: 26
	public override void OnUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x65752D4 Offset: 0x65752D4 VA: 0x65752D4
	private void HNEDHPNONMH(float JFNNEFJACOK) { }

	// RVA: 0x6575540 Offset: 0x6575540 VA: 0x6575540
	private void AMBOHLCBGEF() { }

	// RVA: 0x6575834 Offset: 0x6575834 VA: 0x6575834
	public bool HasPlayerOnSeat() { }

	// RVA: 0x657591C Offset: 0x657591C VA: 0x657591C
	public float GetInteractCooldownEndTime() { }

	// RVA: 0x6575974 Offset: 0x6575974 VA: 0x6575974
	public float GetInteractCooldownTime() { }

	// RVA: 0x65759CC Offset: 0x65759CC VA: 0x65759CC
	public Vector3 GetOnSeatPosition() { }

	// RVA: 0x6575AAC Offset: 0x6575AAC VA: 0x6575AAC
	public Vector3 GetOnSeatForward() { }

	// RVA: 0x6575B8C Offset: 0x6575B8C VA: 0x6575B8C
	public Vector3 GetOffPosition() { }

	// RVA: 0x6575CAC Offset: 0x6575CAC VA: 0x6575CAC Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6576468 Offset: 0x6576468 VA: 0x6576468 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x65761A8 Offset: 0x65761A8 VA: 0x65761A8
	private bool BFIBIKHGELM(Player EBJFCDMDKEM) { }

	[IDTag(1)]
	// RVA: 0x6576E94 Offset: 0x6576E94 VA: 0x6576E94
	internal void JEPHGLNFLNA(Player EBJFCDMDKEM) { }

	[IDTag(0)]
	// RVA: 0x6576DC8 Offset: 0x6576DC8 VA: 0x6576DC8
	internal void JEPHGLNFLNA(Player EBJFCDMDKEM, int EECALDNKDID) { }

	// RVA: 0x6574F8C Offset: 0x6574F8C VA: 0x6574F8C
	private void BKAMBOOJPGD(Player EBJFCDMDKEM) { }

	// RVA: 0x65774B4 Offset: 0x65774B4 VA: 0x65774B4
	private void KLNGNNKKKBF(Player EBJFCDMDKEM) { }

	// RVA: 0x6577518 Offset: 0x6577518 VA: 0x6577518
	private void MIICHJJCINC(HMGPJFPFGNN LFAPFFBCNIB, int EECALDNKDID) { }

	// RVA: 0x6576AFC Offset: 0x6576AFC VA: 0x6576AFC
	private void FCBOGBFFOLI(HMGPJFPFGNN LFAPFFBCNIB, int EECALDNKDID) { }

	// RVA: 0x6576C4C Offset: 0x6576C4C VA: 0x6576C4C
	private void PNKBPNHEIEN(HMGPJFPFGNN LFAPFFBCNIB, int EECALDNKDID) { }

	// RVA: 0x6577788 Offset: 0x6577788 VA: 0x6577788
	private bool MJMBAIBAJLD(HMGPJFPFGNN LFAPFFBCNIB) { }

	[IDTag(1)]
	// RVA: 0x65763A4 Offset: 0x65763A4 VA: 0x65763A4
	private void JDIMOJFPHPM(Player EBJFCDMDKEM, bool FLNAOCMEAMO, Vector3 NAMFLEDCGNB) { }

	[IDTag(0)]
	// RVA: 0x6576F04 Offset: 0x6576F04 VA: 0x6576F04
	private void JDIMOJFPHPM(Player EBJFCDMDKEM, bool FLNAOCMEAMO, Vector3 NAMFLEDCGNB, int EECALDNKDID) { }

	// RVA: 0x6577924 Offset: 0x6577924 VA: 0x6577924
	private void KIPMNHNEMBP(Player EBJFCDMDKEM) { }

	// RVA: 0x6577C04 Offset: 0x6577C04 VA: 0x6577C04
	private void NNDFNKAPNDO(Player EBJFCDMDKEM) { }

	// RVA: 0x65760E4 Offset: 0x65760E4 VA: 0x65760E4
	private bool AKIGIFGDPKM() { }

	// RVA: 0x6577B34 Offset: 0x6577B34 VA: 0x6577B34
	private void MCFOGFEMOFP() { }

	// RVA: 0x65769A4 Offset: 0x65769A4 VA: 0x65769A4
	public void SetInteractCooldownEndTime(float AIBNPEIABGO) { }

	// RVA: 0x657575C Offset: 0x657575C VA: 0x657575C
	private void JGPNMENEFKF() { }

	// RVA: 0x657806C Offset: 0x657806C VA: 0x657806C
	internal void CFLEMNBICDL(Player EBJFCDMDKEM, bool IBMGBFJHMAH) { }

	// RVA: 0x6577DE8 Offset: 0x6577DE8 VA: 0x6577DE8
	private void OIOEHMDGIKC(Player EBJFCDMDKEM) { }

	// RVA: 0x6578174 Offset: 0x6578174 VA: 0x6578174
	public void .ctor() { }

	// RVA: 0x6578294 Offset: 0x6578294 VA: 0x6578294
	public void <>iFixBaseProxy_OnModelShowed() { }

	// RVA: 0x657829C Offset: 0x657829C VA: 0x657829C
	public void <>iFixBaseProxy_JJLPGKAAMEI() { }

	// RVA: 0x65782A4 Offset: 0x65782A4 VA: 0x65782A4
	public void <>iFixBaseProxy_OnUpdate(float P0, float P1) { }

	// RVA: 0x65782AC Offset: 0x65782AC VA: 0x65782AC
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x65782B4 Offset: 0x65782B4 VA: 0x65782B4
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }
}
