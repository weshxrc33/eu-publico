// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal abstract class CameraControllerBase : MonoBehaviour // TypeDefIndex: 34282
{

	// Fields
	public CameraControllerManager m_Manager; // 0x20
	public bool ClearTargetOnDisableOnce; // 0x28
	protected Camera CGHBDBMOKLA; // 0x30
	protected JOOIOMGCLOO BEGIPIKNOHL; // 0x38
	protected Transform KNJNLCHNCOO; // 0x40
	protected NNBIBGIFEJP DKFLBLHJDNJ; // 0x48
	protected OJONAJONOAI JHCBCPALBPP; // 0x50
	[CompilerGenerated]
	private GJNHLIEOKOL <FPMAFADGJIG>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <BPEMCENKECA>k__BackingField; // 0x5C
	[CompilerGenerated]
	private float <PHHPBAGKLBK>k__BackingField; // 0x60
	protected ECCFEOCELHM CIJEEBPDDMK; // 0x64
	protected bool BMJFCCMJJKM; // 0x68

	// Properties
	public Camera FNMBNNGEHOG { get; set; }
	public JOOIOMGCLOO FEIDIBJINLC { get; set; }
	public Transform PPOMCBPFMIN { get; }
	public GJNHLIEOKOL MJKMFJEKOHO { get; set; }
	public float GIPLGABDJMG { get; set; }
	public float KNCGNDDLCNF { get; set; }
	public virtual Vector3 PCACJOCEEAD { get; }
	public virtual Quaternion LBHGBPOHHHA { get; }

	// Methods

	// RVA: 0x5E01FE8 Offset: 0x5E01FE8 VA: 0x5E01FE8
	public Camera get_TargetCamera() { }

	// RVA: 0x5E02040 Offset: 0x5E02040 VA: 0x5E02040
	public void set_TargetCamera(Camera JMBIHKHIHFF) { }

	// RVA: 0x5E020B0 Offset: 0x5E020B0 VA: 0x5E020B0
	public void set_TargetEntity(JOOIOMGCLOO JMBIHKHIHFF) { }

	// RVA: 0x5E00904 Offset: 0x5E00904 VA: 0x5E00904
	public JOOIOMGCLOO get_TargetEntity() { }

	// RVA: 0x5E021C8 Offset: 0x5E021C8 VA: 0x5E021C8
	private void OnDisable() { }

	// RVA: 0x5E0095C Offset: 0x5E0095C VA: 0x5E0095C
	public Transform get_CachedCameraTransfrom() { }

	// RVA: 0x5E02248 Offset: 0x5E02248 VA: 0x5E02248
	public void StartCameraShake(float HJBOJPKAGEA, float LLCNPEGGMLF, float JAEJMPGGBPN = 1) { }

	// RVA: 0x5E02408 Offset: 0x5E02408 VA: 0x5E02408
	public void EndCameraShake() { }

	// RVA: 0x5E024FC Offset: 0x5E024FC VA: 0x5E024FC
	public void StartEnforcedCameraShake(float HJBOJPKAGEA, Vector2 BAFFLGAGPPD, bool ONMDINEIILF = false) { }

	// RVA: 0x5E02704 Offset: 0x5E02704 VA: 0x5E02704
	public void EndEnforcedCameraShake() { }

	// RVA: 0x5E027E0 Offset: 0x5E027E0 VA: 0x5E027E0
	public void StartGunFeelSpringRecoil(Vector2 BIKLNAJMJEH, float JMJBEPMHAGO, float NNACMKBFEPF, Vector2 IJFCFCLBKOE) { }

	// RVA: 0x5E029C4 Offset: 0x5E029C4 VA: 0x5E029C4
	public void ResetGunFeelSpringRecoil() { }

	// RVA: 0x5E02AD4 Offset: 0x5E02AD4 VA: 0x5E02AD4
	public void PlayUGCShake(Vector3 IAEODGBIAND, float CMEAKPNNAOB, float JFDGJEICLPG, int PNONFNOIJFH, int BLMAAIDIKAD, int EDDAMCCPMML) { }

	// RVA: 0x5E02BE8 Offset: 0x5E02BE8 VA: 0x5E02BE8
	private void LateUpdate() { }

	// RVA: 0x5E019DC Offset: 0x5E019DC VA: 0x5E019DC Slot: 4
	protected virtual void CJNDODJLACC() { }

	// RVA: 0x5E033A8 Offset: 0x5E033A8 VA: 0x5E033A8 Slot: 5
	protected virtual void AHNNIEDBOLA() { }

	// RVA: 0x5E03404 Offset: 0x5E03404 VA: 0x5E03404 Slot: 6
	protected virtual void BPJINHEBAIB() { }

	// RVA: 0x5E00DF0 Offset: 0x5E00DF0 VA: 0x5E00DF0 Slot: 7
	public virtual void OnCameraChanged() { }

	// RVA: 0x5E00C14 Offset: 0x5E00C14 VA: 0x5E00C14 Slot: 8
	public virtual void OnCameraUnLoaded() { }

	[CompilerGenerated]
	// RVA: 0x5E03458 Offset: 0x5E03458 VA: 0x5E03458
	public GJNHLIEOKOL get_TransType() { }

	[CompilerGenerated]
	// RVA: 0x5E03460 Offset: 0x5E03460 VA: 0x5E03460
	protected void PNNMAONJLNG(GJNHLIEOKOL JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5E03468 Offset: 0x5E03468 VA: 0x5E03468
	public float get_TransDuration() { }

	[CompilerGenerated]
	// RVA: 0x5E03470 Offset: 0x5E03470 VA: 0x5E03470
	protected void MNNOBIBJBOE(float JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x5E03478 Offset: 0x5E03478 VA: 0x5E03478
	public float get_TransTargetFOV() { }

	[CompilerGenerated]
	// RVA: 0x5E03480 Offset: 0x5E03480 VA: 0x5E03480
	protected void IBCPMFDKIAL(float JMBIHKHIHFF) { }

	// RVA: 0x5E03488 Offset: 0x5E03488 VA: 0x5E03488 Slot: 9
	public virtual Vector3 get_TransTargetPos() { }

	// RVA: 0x5E034F4 Offset: 0x5E034F4 VA: 0x5E034F4 Slot: 10
	public virtual Quaternion get_TransTargetRot() { }

	// RVA: 0x5E03558 Offset: 0x5E03558 VA: 0x5E03558
	public void SetCameraBlockType(ECCFEOCELHM NFGODEOKJDM) { }

	// RVA: 0x5E035B8 Offset: 0x5E035B8 VA: 0x5E035B8 Slot: 11
	protected virtual bool GELLCOBBPDH() { }

	// RVA: 0x5E01880 Offset: 0x5E01880 VA: 0x5E01880
	protected void .ctor() { }
}
