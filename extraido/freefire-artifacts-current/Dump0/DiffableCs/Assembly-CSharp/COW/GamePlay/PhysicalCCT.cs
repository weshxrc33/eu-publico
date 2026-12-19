// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class PhysicalCCT : MonoBehaviour // TypeDefIndex: 36874
{

	// Fields
	[Header("Traditional CCT config")]
	public float SlopeLimit; // 0x20
	public float StepOffset; // 0x24
	public float SkinWidth; // 0x28
	public float Radius; // 0x2C
	public float Height; // 0x30
	public float MinMoveDistance; // 0x34
	[Header("Physical CCT config")]
	public bool IsServerDriven; // 0x38
	public float Mass; // 0x3C
	private float PIIHNNEIBLE; // 0x40
	public float MaxSpeed; // 0x44
	public bool UseGravity; // 0x48
	public float GravityScale; // 0x4C
	private Vector3 DHKKEECHFHB; // 0x50
	public bool EnableRotateWithGravity; // 0x5C
	public bool UseLerpForRotateWithGravity; // 0x5D
	public bool IsRotatingWithGravity; // 0x5E
	public bool SmoothMovement; // 0x5F
	public float ControlMoveSensibility; // 0x60
	public float LoseControlMoveSensibility; // 0x64
	public float RotateSensibility; // 0x68
	public float UpDirectionRotateSensibility; // 0x6C
	public bool UseCustomPushForce; // 0x70
	public float CustomPushForce; // 0x74
	public float JumpHeight; // 0x78
	public int JumpMaxCount; // 0x7C
	public int JumpCount; // 0x80
	public bool CanMoveInAir; // 0x84
	public bool InteractiveRigidbodyHandling; // 0x85
	public EPBIGNLFPOD InteractionType; // 0x88
	public bool NotifyCollisionEvents; // 0x8C
	public bool SolveMovementCollisions; // 0x8D
	[Range(0, 3)]
	public int MaxCollisionResolveCount; // 0x90
	public bool ShouldDetectGroundHit; // 0x94
	public bool ForbidUphillMovementWhenSliding; // 0x95
	public bool SlightMove; // 0x96
	public Vector3 CharacterUp; // 0x98
	public Vector3 CharacterForward; // 0xA4
	public Vector3 CharacterRight; // 0xB0
	public CollisionFlags CurrentCollisionFlags; // 0xBC
	private List<PhysicalCCT.NMBNOCPOPPM> JLECPBDKFGA; // 0xC0
	private List<BNCMMHBANMH> GNLEKDADAFI; // 0xC8
	public PhysicalCCT.GroundingState CurrentGroundState; // 0xD0
	public PhysicalCCT.GroundingState LastGroundState; // 0x110
	public const float GroundDetectionBackDistance = 0.002;
	private RaycastHit[] KCAAKOECKKN; // 0x150
	private bool PDIALACGFOE; // 0x158
	private int EHADFPDGGOI; // 0x15C
	public float DeltaTime; // 0x160
	private Vector3 MJKMIIGHKDI; // 0x164
	private Vector3 CNCFPPPAIPL; // 0x170
	public Vector3 Velocity; // 0x17C
	private readonly PMALDEBOMDK AKOPPDFDHAE; // 0x188
	private Quaternion LLECIMDFEKA; // 0x190
	public Vector3 AdditionalForceToApply; // 0x1A0
	private AJFNBOLNFHD MDNGPFLMHFH; // 0x1B0
	[CompilerGenerated]
	private UGCPhysicsManager <IFNDDNBKFEI>k__BackingField; // 0x1B8
	private CharacterController MGHJPCPAODA; // 0x1C0
	private Transform EBNDOFCFBGF; // 0x1C8
	private Vector3 LPDCBFLGKGD; // 0x1D0
	private Vector3 FLLHJELJJNA; // 0x1DC
	private Vector3 JCFIFBJJLKI; // 0x1E8
	private float MHLKLBCNFAM; // 0x1F4
	private float GOLHDAGPDMP; // 0x1F8

	// Properties
	public Vector3 LDCLIJBCEHD { get; }
	public Vector3 PINPMBFOILH { get; set; }
	public float NANLMKKIMDG { get; }
	public bool APOGGMCBAMD { get; }
	public bool ICKMOEJLKBM { get; }
	public bool IMIPPAPHMKE { get; }
	public bool HNJLDGDAFMI { get; }
	public bool GJFMGKFBEIF { get; }
	public bool KPEKAJHOACH { get; }
	public Vector3 LHLEJEDBFPB { get; }
	public Vector3 PGEKGKEKNAO { get; }
	public Quaternion BEGBCBAHMPM { get; set; }
	public UGCPhysicsManager GGCLOGJCMKI { get; set; }

	// Methods

	// RVA: 0x69F9930 Offset: 0x69F9930 VA: 0x69F9930
	public Vector3 get_CenterOffset() { }

	// RVA: 0x69F99A4 Offset: 0x69F99A4 VA: 0x69F99A4
	public Vector3 get_GravityDirection() { }

	// RVA: 0x69F9A04 Offset: 0x69F9A04 VA: 0x69F9A04
	public void set_GravityDirection(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x69F9B58 Offset: 0x69F9B58 VA: 0x69F9B58
	public float get_GroundDetectionDistance() { }

	// RVA: 0x69F9BE4 Offset: 0x69F9BE4 VA: 0x69F9BE4
	public bool get_IsLanding() { }

	// RVA: 0x69F9C5C Offset: 0x69F9C5C VA: 0x69F9C5C
	public bool get_IsSliding() { }

	// RVA: 0x69F9E88 Offset: 0x69F9E88 VA: 0x69F9E88
	public bool get_IsGrounded() { }

	// RVA: 0x69F9EE0 Offset: 0x69F9EE0 VA: 0x69F9EE0
	public bool get_IsIgnoringMovementInput() { }

	// RVA: 0x69FA030 Offset: 0x69FA030 VA: 0x69FA030
	public bool get_IsIgnoringGravity() { }

	// RVA: 0x69FA090 Offset: 0x69FA090 VA: 0x69FA090
	public bool get_IsForcingUnGround() { }

	// RVA: 0x69FA0E8 Offset: 0x69FA0E8 VA: 0x69FA0E8
	public Vector3 get_Position() { }

	// RVA: 0x69FA150 Offset: 0x69FA150 VA: 0x69FA150
	public Vector3 get_CenterPosition() { }

	// RVA: 0x69FA270 Offset: 0x69FA270 VA: 0x69FA270
	public Quaternion get_RotationNew() { }

	// RVA: 0x69FA2D8 Offset: 0x69FA2D8 VA: 0x69FA2D8
	public void set_RotationNew(Quaternion JMBIHKHIHFF) { }

	[CompilerGenerated]
	// RVA: 0x69FA5AC Offset: 0x69FA5AC VA: 0x69FA5AC
	public UGCPhysicsManager get_PhysicsManager() { }

	[CompilerGenerated]
	// RVA: 0x69FA5B4 Offset: 0x69FA5B4 VA: 0x69FA5B4
	private void NIHOEMFMHCH(UGCPhysicsManager JMBIHKHIHFF) { }

	// RVA: 0x69FA5C0 Offset: 0x69FA5C0 VA: 0x69FA5C0
	internal void HPBNMGEHLBO(float PJNPMDCNNCA) { }

	// RVA: 0x69FA660 Offset: 0x69FA660 VA: 0x69FA660
	internal void IMOGIMOKBHM(float PJNPMDCNNCA) { }

	// RVA: 0x69FA700 Offset: 0x69FA700 VA: 0x69FA700
	internal void MBCNAMAKNPK(float PJNPMDCNNCA) { }

	// RVA: 0x69FA80C Offset: 0x69FA80C VA: 0x69FA80C
	internal void DBOAEKBHEPI(float PJNPMDCNNCA) { }

	// RVA: 0x69FA8A0 Offset: 0x69FA8A0 VA: 0x69FA8A0
	internal void CEKGFIMMNNG(float PJNPMDCNNCA) { }

	// RVA: 0x69FA95C Offset: 0x69FA95C VA: 0x69FA95C
	internal void JABBGACGHFF(float PJNPMDCNNCA) { }

	// RVA: 0x69FAA78 Offset: 0x69FAA78 VA: 0x69FAA78
	internal void PHLBPBDHCBN(float PJNPMDCNNCA) { }

	// RVA: 0x69FAAEC Offset: 0x69FAAEC VA: 0x69FAAEC
	internal void HDEGPLHCKFB(Vector3 PJNPMDCNNCA) { }

	// RVA: 0x69FADD8 Offset: 0x69FADD8 VA: 0x69FADD8
	internal void FJNFMPMCAPA(float PJNPMDCNNCA) { }

	// RVA: 0x69FAE68 Offset: 0x69FAE68 VA: 0x69FAE68
	internal void BCGBGEFBBDO(bool PJNPMDCNNCA) { }

	// RVA: 0x69FAED0 Offset: 0x69FAED0 VA: 0x69FAED0
	internal void FOFMKMILBML(bool PJNPMDCNNCA) { }

	// RVA: 0x69FAF30 Offset: 0x69FAF30 VA: 0x69FAF30
	internal void PJJPHKFLGIM(bool PJNPMDCNNCA) { }

	// RVA: 0x69FAF90 Offset: 0x69FAF90 VA: 0x69FAF90
	internal void HKAMFBFHMOL(float PJNPMDCNNCA) { }

	// RVA: 0x69FB010 Offset: 0x69FB010 VA: 0x69FB010
	internal void GHAAPDFEHHD(int PJNPMDCNNCA) { }

	// RVA: 0x69FB074 Offset: 0x69FB074 VA: 0x69FB074
	internal void JFJHDOOEOPE(float PJNPMDCNNCA) { }

	// RVA: 0x69FB0F8 Offset: 0x69FB0F8 VA: 0x69FB0F8
	internal void APOEADJLPJC(int PJNPMDCNNCA) { }

	// RVA: 0x69FB174 Offset: 0x69FB174 VA: 0x69FB174
	internal void HBIFNPNILFN(bool PJNPMDCNNCA) { }

	// RVA: 0x69FB1DC Offset: 0x69FB1DC VA: 0x69FB1DC
	public void InitCCT(AJFNBOLNFHD NNIDJMDPCDP, CharacterController DHIBCOHNLIJ, UGCPhysicsManager EGMBEGCOPAA, NPGKLIBNPJI OMGFKMKGFPD, bool PLEGKICBPJK) { }

	// RVA: 0x69FBE70 Offset: 0x69FBE70 VA: 0x69FBE70
	public int AddMovementEffect(Vector3 HOBIAEEIOPJ, Vector3 FAHNJDNLFEK, float HJBOJPKAGEA, float NNACMKBFEPF, int MKAKIHGDNFE, int CMGCAJKJFNO) { }

	// RVA: 0x69FAD70 Offset: 0x69FAD70 VA: 0x69FAD70
	public void ForceUnground(int NCLKNFFPJKJ = 1) { }

	// RVA: 0x69FC238 Offset: 0x69FC238 VA: 0x69FC238
	public void ForceSetPosition(Vector3 DDJNJHKNOED) { }

	// RVA: 0x69FC2E8 Offset: 0x69FC2E8 VA: 0x69FC2E8
	public void UpdatePhase1(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x69FD724 Offset: 0x69FD724 VA: 0x69FD724
	public void UpdatePhase2(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x69FDEA4 Offset: 0x69FDEA4 VA: 0x69FDEA4
	private Vector3 MCJMKDEDJDF(Vector3 LMMICKKKMFH) { }

	// RVA: 0x69FD554 Offset: 0x69FD554 VA: 0x69FD554
	private CollisionFlags PFCLBEJGAOG(ref Vector3 DDJNJHKNOED, Vector3 HOBIAEEIOPJ, float JFNNEFJACOK, bool MJCJPBKPIJN) { }

	// RVA: 0x69FE4B8 Offset: 0x69FE4B8 VA: 0x69FE4B8
	private void OnControllerColliderHit(ControllerColliderHit BPNJIGOPLNB) { }

	// RVA: 0x69FD0FC Offset: 0x69FD0FC VA: 0x69FD0FC
	private void CNOAHKPGEIM(BNCMMHBANMH AFKCGAPNAOL, Vector3 DDJNJHKNOED, float JFNNEFJACOK, out Vector3 LAKOAMFLOKF, out Vector3 OGFJJHJOBJG) { }

	// RVA: 0x69F9CD8 Offset: 0x69F9CD8 VA: 0x69F9CD8
	private bool JKGJOHDLDMJ(PhysicalCCT.GroundingState HKFDKOHDDEG) { }

	// RVA: 0x69FC8BC Offset: 0x69FC8BC VA: 0x69FC8BC
	private void MMMJCBMJENJ(float JFNNEFJACOK) { }

	// RVA: 0x69FCA34 Offset: 0x69FCA34 VA: 0x69FCA34
	private void EEEAILKJCDP(float JFNNEFJACOK) { }

	// RVA: 0x69FD480 Offset: 0x69FD480 VA: 0x69FD480
	private Vector3 GLDMPBCCLHD(Vector3 LMMICKKKMFH, Vector3 JOIPEOLFBKO) { }

	// RVA: 0x69FE728 Offset: 0x69FE728 VA: 0x69FE728
	public Vector3 ReorientVelocityToPlane(Vector3 IKIAPDCNFGP, Vector3 OFFCJAHNDAB, Vector3 JOIPEOLFBKO) { }

	// RVA: 0x69FB92C Offset: 0x69FB92C VA: 0x69FB92C
	private void KOAMGBEFOOL() { }

	// RVA: 0x69FE084 Offset: 0x69FE084 VA: 0x69FE084
	private void OFAHOLMMCJO() { }

	// RVA: 0x69FEE4C Offset: 0x69FEE4C VA: 0x69FEE4C
	private bool CKGMIDMKHFK(Vector3 DDJNJHKNOED, Vector3 ENGPMANLEAP, float NNMBFBKILKN, int BGLEFMGFAFB, out RaycastHit MGNCDLKKALN) { }

	// RVA: 0x69FE964 Offset: 0x69FE964 VA: 0x69FE964
	private bool FLHNGMNONPD(Vector3 DDJNJHKNOED, Vector3 ENGPMANLEAP, float NNMBFBKILKN, int BGLEFMGFAFB, out RaycastHit MGNCDLKKALN) { }

	// RVA: 0x69FF6B0 Offset: 0x69FF6B0 VA: 0x69FF6B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NMBNOCPOPPM // TypeDefIndex: 36872
{

	// Fields
	public BNCMMHBANMH MJDJHLPIFIM; // 0x10
	public Vector3 FNGPECCEDNC; // 0x18
	public Vector3 BDMCBEPIBJO; // 0x24
	public Vector3 DMENGACFOKE; // 0x30

	// Properties
	public Vector3 MGMNBBMNBGO { get; }

	// Methods

	// RVA: 0x69FF248 Offset: 0x69FF248 VA: 0x69FF248
	public Vector3 ELKEENDEILG() { }

	// RVA: 0x69FF160 Offset: 0x69FF160 VA: 0x69FF160
	public bool JHMFJEFEFFP() { }

	// RVA: 0x69FE720 Offset: 0x69FE720 VA: 0x69FE720
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public struct GroundingState // TypeDefIndex: 36873
{

	// Fields
	public bool IsGrounded; // 0x0
	public Vector3 GroundNormal; // 0x4
	public Vector3 SnapToGroundDisplacement; // 0x10
	public BNCMMHBANMH Mover; // 0x20
	public Vector3 MoverVelocityAtPosition; // 0x28
	public Vector3 MoverAngularVelocityAtPosition; // 0x34
}
