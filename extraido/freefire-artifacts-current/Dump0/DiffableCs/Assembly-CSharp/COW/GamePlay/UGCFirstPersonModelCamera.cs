// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class UGCFirstPersonModelCamera : FollowCamera, JNDLHPJNKNL<UGCCameraConfigRepItem> // TypeDefIndex: 34334
{

	// Fields
	private Transform CKJNPFMAAOK; // 0x1A0
	private Transform ALDAODKKLHN; // 0x1A8
	public float minDeflectionAngle; // 0x1B0
	public float maxDeflectionAngle; // 0x1B4
	public float ballRadius; // 0x1B8
	public int filterRecordMax; // 0x1BC
	public float filterRecordLerp; // 0x1C0
	public int filterRecordIndex; // 0x1C4
	public Vector3[] filterRecord; // 0x1C8
	public Vector3 firstFollowPosOffset; // 0x1D0
	public Vector3 CreepFollowPosOffset; // 0x1DC
	public Vector3 deadPosOffset; // 0x1E8
	public string swingBindBoneName; // 0x1F8
	public string forwardBindBoneName; // 0x200
	public float Stabilization; // 0x208
	public bool useTestRotate; // 0x20C
	public Vector3 testRotate; // 0x210
	public Vector3 testCrouchRotate; // 0x21C
	public Vector3 testCrawlRotate; // 0x228
	public float runForwardMaxMagnitude; // 0x234
	public float runForwardSpeed; // 0x238
	public float runForwardRevertSpeed; // 0x23C
	private float PKCOHEMAPJI; // 0x240
	private float NLMGALHJFFD; // 0x244
	private bool COKBDMLHANO; // 0x248
	private float INKKMHCFFDO; // 0x24C
	private float JADEKBOMCPL; // 0x250
	private bool JPLDDGBMHBF; // 0x254
	private VisualInstanceHolder FDLGBMPFIPI; // 0x258
	private Camera JKKEGGELGKD; // 0x260
	private readonly ILHJBPAAKBK BPLAPJGFHJL; // 0x268
	private Vector3 KNIGMNFNKHK; // 0x270

	// Properties
	public override Vector3 PCACJOCEEAD { get; }
	public override Quaternion LBHGBPOHHHA { get; }

	// Methods

	// RVA: 0x5E2E8CC Offset: 0x5E2E8CC VA: 0x5E2E8CC
	public Vector3 LerpRotate(Vector3 CCPIDIPIAJB) { }

	// RVA: 0x5E2E9BC Offset: 0x5E2E9BC VA: 0x5E2E9BC Slot: 17
	public override float GetFovNormal() { }

	// RVA: 0x5E2EA70 Offset: 0x5E2EA70 VA: 0x5E2EA70 Slot: 9
	public override Vector3 get_TransTargetPos() { }

	// RVA: 0x5E2EB4C Offset: 0x5E2EB4C VA: 0x5E2EB4C Slot: 10
	public override Quaternion get_TransTargetRot() { }

	// RVA: 0x5E2EC9C Offset: 0x5E2EC9C VA: 0x5E2EC9C Slot: 4
	protected override void CJNDODJLACC() { }

	// RVA: 0x5E2F5E8 Offset: 0x5E2F5E8 VA: 0x5E2F5E8
	private Vector3 BDFJFODPCGF() { }

	// RVA: 0x5E2EE8C Offset: 0x5E2EE8C VA: 0x5E2EE8C
	protected Quaternion LPHNNKGNKFP() { }

	// RVA: 0x5E2F724 Offset: 0x5E2F724 VA: 0x5E2F724
	private Vector3 PBPEHACIPIJ() { }

	// RVA: 0x5E2FCA4 Offset: 0x5E2FCA4 VA: 0x5E2FCA4
	public void PlayFireEffect() { }

	// RVA: 0x5E2FD18 Offset: 0x5E2FD18 VA: 0x5E2FD18 Slot: 18
	public override float GetCapSuleOffsetZ() { }

	// RVA: 0x5E2FE30 Offset: 0x5E2FE30 VA: 0x5E2FE30 Slot: 6
	protected override void BPJINHEBAIB() { }

	// RVA: 0x5E300FC Offset: 0x5E300FC VA: 0x5E300FC Slot: 8
	public override void OnCameraUnLoaded() { }

	// RVA: 0x5E30268 Offset: 0x5E30268 VA: 0x5E30268 Slot: 7
	public override void OnCameraChanged() { }

	// RVA: 0x5E30554 Offset: 0x5E30554 VA: 0x5E30554
	private void PMCIHGIKNLM(GameObject NKIMHOHELFB) { }

	// RVA: 0x5E30730 Offset: 0x5E30730 VA: 0x5E30730 Slot: 24
	public override void RefreshState(UGCCameraConfigRepItem LCHMIHLGKIE) { }

	// RVA: 0x5E30A84 Offset: 0x5E30A84 VA: 0x5E30A84
	public void .ctor() { }

	// RVA: 0x5E30C28 Offset: 0x5E30C28 VA: 0x5E30C28
	public float <>iFixBaseProxy_GetFovNormal() { }

	// RVA: 0x5E30C30 Offset: 0x5E30C30 VA: 0x5E30C30
	public Vector3 <>iFixBaseProxy_get_TransTargetPos() { }

	// RVA: 0x5E30C38 Offset: 0x5E30C38 VA: 0x5E30C38
	public Quaternion <>iFixBaseProxy_get_TransTargetRot() { }

	// RVA: 0x5E30C40 Offset: 0x5E30C40 VA: 0x5E30C40
	public void <>iFixBaseProxy_CJNDODJLACC() { }

	// RVA: 0x5E30C48 Offset: 0x5E30C48 VA: 0x5E30C48
	public float <>iFixBaseProxy_GetCapSuleOffsetZ() { }

	// RVA: 0x5E30C50 Offset: 0x5E30C50 VA: 0x5E30C50
	public void <>iFixBaseProxy_BPJINHEBAIB() { }

	// RVA: 0x5E30C58 Offset: 0x5E30C58 VA: 0x5E30C58
	public void <>iFixBaseProxy_OnCameraUnLoaded() { }

	// RVA: 0x5E30C60 Offset: 0x5E30C60 VA: 0x5E30C60
	public void <>iFixBaseProxy_OnCameraChanged() { }

	// RVA: 0x5E30C68 Offset: 0x5E30C68 VA: 0x5E30C68
	public void <>iFixBaseProxy_RefreshState(UGCCameraConfigRepItem P0) { }
}
