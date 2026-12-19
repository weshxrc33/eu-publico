// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelSeesaw : BaseLevelObject // TypeDefIndex: 35838
{

	// Fields
	public AnimRef SittingAnimation0; // 0x138
	public AnimRef SittingAnimation1; // 0x140
	public AnimRef SittingAnimationFemale0; // 0x148
	public AnimRef SittingAnimationFemale1; // 0x150
	public Transform Seat0; // 0x158
	public Transform Seat1; // 0x160
	public Transform JumpOffSeat0; // 0x168
	public Transform JumpOffSeat1; // 0x170
	public GameObject VirtualPlayerOnSeat; // 0x178
	public Animator VirtualMaleAnimator0; // 0x180
	public Animator VirtualMaleAnimator1; // 0x188
	public Animator VirtualFemaleAnimator0; // 0x190
	public Animator VirtualFemaleAnimator1; // 0x198
	public Animator SeesawAnimator; // 0x1A0
	protected HMGPJFPFGNN FJIBELFNJMG; // 0x1A8
	protected HMGPJFPFGNN AONFOFOGAKF; // 0x1C0
	private GameObject BLHJKACOKCP; // 0x1D8
	protected uint CCOAFJPLNLB; // 0x1E0
	protected bool ILAIFJEGKJD; // 0x1E4
	protected HMGPJFPFGNN CMEOGAFJDLK; // 0x1E8
	protected HMGPJFPFGNN HCDBMHKPDMA; // 0x200

	// Methods

	// RVA: 0x6552758 Offset: 0x6552758 VA: 0x6552758 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x65527E0 Offset: 0x65527E0 VA: 0x65527E0 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x655284C Offset: 0x655284C VA: 0x655284C Slot: 20
	protected override void OnStart() { }

	// RVA: 0x6552CF8 Offset: 0x6552CF8 VA: 0x6552CF8 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x65530C8 Offset: 0x65530C8 VA: 0x65530C8
	private void NCBHLCLCGDC(uint FOJGBPIKPAM) { }

	// RVA: 0x6553644 Offset: 0x6553644 VA: 0x6553644
	private void IDPLBGEOOIM(bool CPIEHIJLLPB) { }

	// RVA: 0x65539DC Offset: 0x65539DC VA: 0x65539DC
	private void FPIADJIPFIA(GEvent BHALEMFNGJN) { }

	// RVA: 0x6553B5C Offset: 0x6553B5C VA: 0x6553B5C
	private void HGOONHAPFMK(Player GMDLNNBJEIN) { }

	// RVA: 0x65545AC Offset: 0x65545AC VA: 0x65545AC
	private int DFNHCGMCBGN() { }

	// RVA: 0x65540AC Offset: 0x65540AC VA: 0x65540AC
	internal bool OCIJDFOIPLJ(Player EBJFCDMDKEM) { }

	// RVA: 0x6554724 Offset: 0x6554724 VA: 0x6554724
	internal bool FJIDPJCDAGP(Player LNNELHKPJFC) { }

	// RVA: 0x6554EF4 Offset: 0x6554EF4 VA: 0x6554EF4
	internal bool IINHIBDDOAJ(Player LNNELHKPJFC) { }

	// RVA: 0x6554950 Offset: 0x6554950 VA: 0x6554950
	public bool IsServerPhaseDual() { }

	// RVA: 0x6555020 Offset: 0x6555020 VA: 0x6555020
	public bool IsServerPhaseSingle() { }

	// RVA: 0x655509C Offset: 0x655509C VA: 0x655509C
	public static string GetLocKeyForSeesawError(byte CNHKMMFNBJG) { }

	// RVA: 0x65551A8 Offset: 0x65551A8 VA: 0x65551A8
	public void ApplyServerState(OFDCPHKEIJG EAGECFPGCCI) { }

	// RVA: 0x65557F0 Offset: 0x65557F0 VA: 0x65557F0
	private void LMMILPDMANJ(HMGPJFPFGNN JPLDAPHGBNI, HMGPJFPFGNN PEFIMKMINGB) { }

	// RVA: 0x6556068 Offset: 0x6556068 VA: 0x6556068
	private void MOODPFPPNDG() { }

	// RVA: 0x6554298 Offset: 0x6554298 VA: 0x6554298
	private int APEIOCDGDNN(HMGPJFPFGNN FOJGBPIKPAM) { }

	// RVA: 0x655656C Offset: 0x655656C VA: 0x655656C
	public HMGPJFPFGNN GetSeatPlayerIDOnSeat() { }

	// RVA: 0x655637C Offset: 0x655637C VA: 0x655637C
	public HMGPJFPFGNN GetOtherSeatPlayerID(HMGPJFPFGNN LNNELHKPJFC) { }

	// RVA: 0x6556744 Offset: 0x6556744 VA: 0x6556744
	public HMGPJFPFGNN GetNearestSeatPlayerID(Vector3 DDJNJHKNOED) { }

	// RVA: 0x65549CC Offset: 0x65549CC VA: 0x65549CC
	public int GetTargetSeatIndexForPlayer(Vector3 DDJNJHKNOED) { }

	// RVA: 0x6556A4C Offset: 0x6556A4C VA: 0x6556A4C
	private int BJGAMAOCAIC(Player EBJFCDMDKEM) { }

	// RVA: 0x6556B50 Offset: 0x6556B50 VA: 0x6556B50 Slot: 72
	public override void DoAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x6556F88 Offset: 0x6556F88 VA: 0x6556F88 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x6554D48 Offset: 0x6554D48 VA: 0x6554D48
	internal bool BFIBIKHGELM(Player EBJFCDMDKEM) { }

	// RVA: 0x6554434 Offset: 0x6554434 VA: 0x6554434
	private void HCNNKPEOOMG(Player EBJFCDMDKEM, int KPEGLIGKHDC) { }

	// RVA: 0x6553464 Offset: 0x6553464 VA: 0x6553464
	private void EEHIFJCBNMJ(Player EBJFCDMDKEM) { }

	// RVA: 0x65574C8 Offset: 0x65574C8 VA: 0x65574C8
	public Vector3 GetSeatOnPositionForSeatIndex(int KPEGLIGKHDC) { }

	// RVA: 0x6557648 Offset: 0x6557648 VA: 0x6557648
	public Vector3 GetOffPositionForSeat(int KPEGLIGKHDC) { }

	// RVA: 0x6555EF0 Offset: 0x6555EF0 VA: 0x6555EF0
	private Vector3 OJIMHMFHOLC(int KPEGLIGKHDC) { }

	// RVA: 0x6557334 Offset: 0x6557334 VA: 0x6557334
	private void OIOEHMDGIKC(Player EBJFCDMDKEM, bool GKAJIAAGLDF = false) { }

	// RVA: 0x65576AC Offset: 0x65576AC VA: 0x65576AC
	private void IKPPPILMNCF(Player LNNELHKPJFC, bool GKAJIAAGLDF) { }

	// RVA: 0x6552A90 Offset: 0x6552A90 VA: 0x6552A90
	private void FPDJAFMIFHJ() { }

	// RVA: 0x6557CEC Offset: 0x6557CEC VA: 0x6557CEC
	private void ADHIJHNDDIE(int FCEBJPMLHCF) { }

	// RVA: 0x6552F3C Offset: 0x6552F3C VA: 0x6552F3C
	private void BFLDENBDKCN() { }

	// RVA: 0x6557894 Offset: 0x6557894 VA: 0x6557894
	private void LIJBOKGOHNE(int FCEBJPMLHCF) { }

	// RVA: 0x6557F14 Offset: 0x6557F14 VA: 0x6557F14
	private void HNBFNKKJFME(Transform DNFMKKPIIGK) { }

	// RVA: 0x6558114 Offset: 0x6558114 VA: 0x6558114
	private void GKDABLJDNAF() { }

	// RVA: 0x6558428 Offset: 0x6558428 VA: 0x6558428 Slot: 64
	public override bool CreateDynamicallyForUGC(string GFHCKJJNHMI) { }

	// RVA: 0x65584A0 Offset: 0x65584A0 VA: 0x65584A0
	public void .ctor() { }

	// RVA: 0x6558560 Offset: 0x6558560 VA: 0x6558560
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x6558568 Offset: 0x6558568 VA: 0x6558568
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x6558570 Offset: 0x6558570 VA: 0x6558570
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x6558578 Offset: 0x6558578 VA: 0x6558578
	public void <>iFixBaseProxy_DoAction(object[] P0) { }

	// RVA: 0x6558580 Offset: 0x6558580 VA: 0x6558580
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x6558588 Offset: 0x6558588 VA: 0x6558588
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }
}
