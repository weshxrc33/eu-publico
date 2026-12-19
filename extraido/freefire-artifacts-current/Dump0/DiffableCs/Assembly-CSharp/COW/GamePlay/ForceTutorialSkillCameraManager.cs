// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class ForceTutorialSkillCameraManager : MonoBehaviour // TypeDefIndex: 34311
{

	// Fields
	[SerializeField]
	private Animator m_Animator; // 0x20
	[SerializeField]
	private Transform m_ReferenceTransform; // 0x28
	[Header("Transition Settings")]
	public float TransitionDuration; // 0x30
	[Header("Camera Type")]
	public FKKLCDOFBID ForcetTutorialSkillCameraType; // 0x34
	[Header("Transition Type")]
	public AOIELCMKCKO ForcetTutorialSkillCameraTransitionType; // 0x38
	[Header("UI Exist Time")]
	public float UIExistTime; // 0x3C
	[Header("TimeScale")]
	public float TimeScale; // 0x40
	private Dictionary<int, string> NGONANEELLF; // 0x48

	// Properties
	public Transform BIDBHJGJFCL { get; }

	// Methods

	// RVA: 0x5E1E2F8 Offset: 0x5E1E2F8 VA: 0x5E1E2F8
	public Transform get_ReferenceTransform() { }

	// RVA: 0x5E1D3A8 Offset: 0x5E1D3A8 VA: 0x5E1D3A8
	public void GetAnimationFirstFrame(int GCAFDLBLNAH, out Vector3 DDJNJHKNOED, out Quaternion PKBAEGBAOEG, out float NPBJILOJNCK) { }

	// RVA: 0x5E1E358 Offset: 0x5E1E358 VA: 0x5E1E358
	private void IOKAFCNDIII(string LJLEEIFBDKA, out Vector3 DDJNJHKNOED, out Quaternion PKBAEGBAOEG, out float NPBJILOJNCK) { }

	// RVA: 0x5E1DBCC Offset: 0x5E1DBCC VA: 0x5E1DBCC
	public void StartAnimation() { }

	// RVA: 0x5E1E5A0 Offset: 0x5E1E5A0 VA: 0x5E1E5A0
	public void HomerAnimEnd() { }

	// RVA: 0x5E1E6D4 Offset: 0x5E1E6D4 VA: 0x5E1E6D4
	public void KodaAnimEnd() { }

	// RVA: 0x5E1E808 Offset: 0x5E1E808 VA: 0x5E1E808
	public void TasuyaAnimStart() { }

	// RVA: 0x5E1E93C Offset: 0x5E1E93C VA: 0x5E1E93C
	public void TasuyaAnimPause() { }

	// RVA: 0x5E1EA70 Offset: 0x5E1EA70 VA: 0x5E1EA70
	public void TasuyaAnimEnd() { }

	// RVA: 0x5E1EBA4 Offset: 0x5E1EBA4 VA: 0x5E1EBA4
	public void .ctor() { }
}
