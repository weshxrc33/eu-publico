// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class UGCFirstPersonCamera : FollowCamera, JNDLHPJNKNL<UGCCameraConfigRepItem> // TypeDefIndex: 34333
{

	// Fields
	private Transform CKJNPFMAAOK; // 0x1A0
	private Transform ALDAODKKLHN; // 0x1A8
	public string swingBindBoneName; // 0x1B0
	public string forwardBindBoneName; // 0x1B8
	public float ballRadius; // 0x1C0
	public Vector3 firstFollowPosOffset; // 0x1C4
	public Vector3 CreepFollowPosOffset; // 0x1D0
	public Vector3 deadPosOffset; // 0x1DC
	public float minDeflectionAngle; // 0x1E8
	public float maxDeflectionAngle; // 0x1EC
	public int filterRecordMax; // 0x1F0
	public float filterRecordLerp; // 0x1F4
	public int filterRecordIndex; // 0x1F8
	public Vector3[] filterRecord; // 0x200
	private Vector3 GMJPIEIAAFH; // 0x208
	public float lerpStep; // 0x214
	public float walkingLerp; // 0x218
	public int startAndStopLerpFrame; // 0x21C
	private int MMPELLCPOGF; // 0x220
	private bool FCBKAOGAGNO; // 0x224
	public float distance; // 0x228
	public float rayCastdIstance; // 0x22C
	public int distanceFrame; // 0x230
	private int ANKOBFOCGFA; // 0x234
	public bool useTestRotate; // 0x238
	public Vector3 testRotate; // 0x23C
	public Vector3 testCrouchRotate; // 0x248
	private readonly ILHJBPAAKBK BPLAPJGFHJL; // 0x258

	// Properties
	public override Vector3 PCACJOCEEAD { get; }
	public override Quaternion LBHGBPOHHHA { get; }

	// Methods

	// RVA: 0x5E2C168 Offset: 0x5E2C168 VA: 0x5E2C168 Slot: 17
	public override float GetFovNormal() { }

	// RVA: 0x5E2C1C8 Offset: 0x5E2C1C8 VA: 0x5E2C1C8 Slot: 9
	public override Vector3 get_TransTargetPos() { }

	// RVA: 0x5E2C2A4 Offset: 0x5E2C2A4 VA: 0x5E2C2A4 Slot: 10
	public override Quaternion get_TransTargetRot() { }

	// RVA: 0x5E2C3F4 Offset: 0x5E2C3F4 VA: 0x5E2C3F4 Slot: 4
	protected override void CJNDODJLACC() { }

	// RVA: 0x5E2D0BC Offset: 0x5E2D0BC VA: 0x5E2D0BC
	private Vector3 PBPEHACIPIJ() { }

	// RVA: 0x5E2D550 Offset: 0x5E2D550 VA: 0x5E2D550
	private Vector3 OBOABEDMBDO(Vector3 MNFEGBHMMFC) { }

	// RVA: 0x5E2CAA4 Offset: 0x5E2CAA4 VA: 0x5E2CAA4
	private Vector3 BDFJFODPCGF() { }

	// RVA: 0x5E2D978 Offset: 0x5E2D978 VA: 0x5E2D978 Slot: 18
	public override float GetCapSuleOffsetZ() { }

	// RVA: 0x5E2C56C Offset: 0x5E2C56C VA: 0x5E2C56C
	protected Quaternion LPHNNKGNKFP() { }

	// RVA: 0x5E2DD0C Offset: 0x5E2DD0C VA: 0x5E2DD0C Slot: 6
	protected override void BPJINHEBAIB() { }

	// RVA: 0x5E2DF84 Offset: 0x5E2DF84 VA: 0x5E2DF84 Slot: 7
	public override void OnCameraChanged() { }

	// RVA: 0x5E2E038 Offset: 0x5E2E038 VA: 0x5E2E038 Slot: 24
	public override void RefreshState(UGCCameraConfigRepItem LCHMIHLGKIE) { }

	// RVA: 0x5E2E34C Offset: 0x5E2E34C VA: 0x5E2E34C Slot: 13
	public void InitManually(CBNBAFLENJK IEPBGEAKOAF, float NPBJILOJNCK, float LBNFEMJNMDO, float ALAKLLHBBME, float NNMBFBKILKN, Vector3 HHFFAAOGFMO, GEKOLGOFKED KHBKGEFCBAG, PDIGEEPAIFN HGCEAMJPLJG, JOOIOMGCLOO JNLEFPKCEOC) { }

	// RVA: 0x5E2E58C Offset: 0x5E2E58C VA: 0x5E2E58C Slot: 14
	public void UninitManually() { }

	// RVA: 0x5E2E6B0 Offset: 0x5E2E6B0 VA: 0x5E2E6B0
	public void .ctor() { }

	// RVA: 0x5E2E88C Offset: 0x5E2E88C VA: 0x5E2E88C
	public float <>iFixBaseProxy_GetFovNormal() { }

	// RVA: 0x5E2E894 Offset: 0x5E2E894 VA: 0x5E2E894
	public Vector3 <>iFixBaseProxy_get_TransTargetPos() { }

	// RVA: 0x5E2E89C Offset: 0x5E2E89C VA: 0x5E2E89C
	public Quaternion <>iFixBaseProxy_get_TransTargetRot() { }

	// RVA: 0x5E2E8A4 Offset: 0x5E2E8A4 VA: 0x5E2E8A4
	public void <>iFixBaseProxy_CJNDODJLACC() { }

	// RVA: 0x5E2E8AC Offset: 0x5E2E8AC VA: 0x5E2E8AC
	public float <>iFixBaseProxy_GetCapSuleOffsetZ() { }

	// RVA: 0x5E2E8B4 Offset: 0x5E2E8B4 VA: 0x5E2E8B4
	public void <>iFixBaseProxy_BPJINHEBAIB() { }

	// RVA: 0x5E2E8BC Offset: 0x5E2E8BC VA: 0x5E2E8BC
	public void <>iFixBaseProxy_OnCameraChanged() { }

	// RVA: 0x5E2E8C4 Offset: 0x5E2E8C4 VA: 0x5E2E8C4
	public void <>iFixBaseProxy_RefreshState(UGCCameraConfigRepItem P0) { }
}
