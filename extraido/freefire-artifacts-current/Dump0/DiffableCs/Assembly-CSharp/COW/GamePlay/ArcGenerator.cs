// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class ArcGenerator : MonoBehaviour // TypeDefIndex: 35231
{

	// Fields
	[Header("id in SlidePrefabConfig.csv")]
	public int MePrefabID; // 0x20
	private string EAMKHENJOJI; // 0x28
	public Transform ModelRoot; // 0x30
	public Transform pointA; // 0x38
	public Transform pointB; // 0x40
	public ArcGenerator.DHGABPLPMKO PathType; // 0x48
	public float AngleDegrees; // 0x4C
	public float LineStandardLength; // 0x50
	public float LineLengthScale; // 0x54
	private Transform AGIIEJCODEE; // 0x58
	private bool KCHJPLACKNG; // 0x60
	private Vector3 IJCMAKNDFIE; // 0x64
	private Vector3 PFNILLMKDCH; // 0x70
	private float KJHBAMHAFEB; // 0x7C
	[Header("Auto Generator, don't modify by manual in editor")]
	public int m_GroupID; // 0x80
	[Header("Auto Generator, don't modify by manual in editor")]
	public int m_Number; // 0x84
	public BoxCollider LinePathBoxCollderTrigger; // 0x88
	private const float KMJEFMFIGHK = 4;
	private Material BGMIHHECLHE; // 0x90
	private LineRenderer IGGKPFEPLNE; // 0x98
	private Color OMHILFCOMJM; // 0xA0
	private Color EIHKPJFNOFH; // 0xB0
	private bool OJHDNPEKMPH; // 0xC0
	private bool KKGEFHIHIHM; // 0xC1

	// Properties
	public ArcGenerator.DHGABPLPMKO HMGOPINBOAC { get; }
	public Transform CNKANOFECKC { get; }
	public Vector3 CIBLLHILFCC { get; }
	public Vector3 DKIBONOLMDE { get; }
	public float DALFKKMLIPB { get; }
	public int HMIKEOAJCMN { get; set; }
	public int DECKJGBJFPM { get; set; }

	// Methods

	// RVA: 0x61DDD10 Offset: 0x61DDD10 VA: 0x61DDD10
	public ArcGenerator.DHGABPLPMKO get_CurPathType() { }

	// RVA: 0x61DDD68 Offset: 0x61DDD68 VA: 0x61DDD68
	public Transform get_CacheTransform() { }

	// RVA: 0x61DDE64 Offset: 0x61DDE64 VA: 0x61DDE64
	public Vector3 get_CircleCenter() { }

	// RVA: 0x61DDEC4 Offset: 0x61DDEC4 VA: 0x61DDEC4
	public Vector3 get_CircelPlane() { }

	// RVA: 0x61DDF24 Offset: 0x61DDF24 VA: 0x61DDF24
	public float get_Raduis() { }

	// RVA: 0x61DDF7C Offset: 0x61DDF7C VA: 0x61DDF7C
	public int get_GroupID() { }

	// RVA: 0x61DDFD4 Offset: 0x61DDFD4 VA: 0x61DDFD4
	public void set_GroupID(int JMBIHKHIHFF) { }

	// RVA: 0x61DE034 Offset: 0x61DE034 VA: 0x61DE034
	public int get_Number() { }

	// RVA: 0x61DE08C Offset: 0x61DE08C VA: 0x61DE08C
	public void set_Number(int JMBIHKHIHFF) { }

	// RVA: 0x61DE0EC Offset: 0x61DE0EC VA: 0x61DE0EC
	private void Start() { }

	// RVA: 0x61DE1D4 Offset: 0x61DE1D4 VA: 0x61DE1D4
	public void DebugToggleShowLineRender() { }

	// RVA: 0x61DE2E8 Offset: 0x61DE2E8 VA: 0x61DE2E8
	public void ChangeArchColor(bool GKDNIDMFKAL) { }

	// RVA: 0x61DE440 Offset: 0x61DE440 VA: 0x61DE440
	public void MultGameInitGroupAndModelName(ArcGenerator.FNMOMPICJNM IHMDFIPHACB) { }

	// RVA: 0x61DE544 Offset: 0x61DE544 VA: 0x61DE544
	public void PostCreateRegisterAndCalcArcInfo() { }

	// RVA: 0x61DE6EC Offset: 0x61DE6EC VA: 0x61DE6EC
	public void InitLineBoxColliderSizeAndCenter() { }

	// RVA: 0x61DE14C Offset: 0x61DE14C VA: 0x61DE14C
	private void EDPLJCEKKFD() { }

	// RVA: 0x61DE5A4 Offset: 0x61DE5A4 VA: 0x61DE5A4
	private void DCAIIANEGME() { }

	// RVA: 0x61DE8C0 Offset: 0x61DE8C0 VA: 0x61DE8C0
	private void FKFFAFEJIIE() { }

	// RVA: 0x61DEB4C Offset: 0x61DEB4C VA: 0x61DEB4C
	private void JKJFLACIEIF(uint KBIIDBAKGBJ, ResourceID JPDOEAJPNMG, GameObject NKIMHOHELFB) { }

	// RVA: 0x61DEC54 Offset: 0x61DEC54 VA: 0x61DEC54
	private void IEDNABDLNHP(GameObject NKIMHOHELFB) { }

	// RVA: 0x61DED20 Offset: 0x61DED20 VA: 0x61DED20
	private bool KGBLINIAKBD() { }

	// RVA: 0x61DE668 Offset: 0x61DE668 VA: 0x61DE668
	private void FDJEPGBKAAL() { }

	// RVA: 0x61DEEAC Offset: 0x61DEEAC VA: 0x61DEEAC
	private void ANJAOIEBIOL() { }

	// RVA: 0x61DEF30 Offset: 0x61DEF30 VA: 0x61DEF30
	private void PKNPMBLIOIK() { }

	// RVA: 0x61DF2E0 Offset: 0x61DF2E0 VA: 0x61DF2E0
	public bool IsCanTriggerArcRun(Vector3 JBIIEMDPJHL, float NMKCLIDLHEE, ref Vector3 PLJHONGIAFF) { }

	// RVA: 0x61DF55C Offset: 0x61DF55C VA: 0x61DF55C
	public NALFEDHPECH CalcArcRunDirType(Vector3 KFMGPBNFHNE, Vector3 PEEFPNHAMCM) { }

	// RVA: 0x61DF760 Offset: 0x61DF760 VA: 0x61DF760
	public Vector3 GetPointTangentForward(Vector3 JBIIEMDPJHL, NALFEDHPECH COMOFNEHGKH) { }

	// RVA: 0x61DFB50 Offset: 0x61DFB50 VA: 0x61DFB50
	public void CalcOnceMoveTargetPoint(float JFADCIHPILL, Vector3 AHDOFIDALII, NALFEDHPECH COMOFNEHGKH, AGDIHBBHIPH GPIOFPBEFBN) { }

	// RVA: 0x61DF46C Offset: 0x61DF46C VA: 0x61DF46C
	private Vector3 IBFBGPDKJIF(Vector3 JBIIEMDPJHL) { }

	// RVA: 0x61E0638 Offset: 0x61E0638 VA: 0x61E0638
	private Vector3 HKHEDMLKAFF(Vector3 JBIIEMDPJHL) { }

	// RVA: 0x61E0450 Offset: 0x61E0450 VA: 0x61E0450
	private Vector3 BCJKOPPMCLL(Vector3 JBIIEMDPJHL) { }

	// RVA: 0x61E078C Offset: 0x61E078C VA: 0x61E078C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DHGABPLPMKO // TypeDefIndex: 35229
{

	// Fields
	public int value__; // 0x0
	public const ArcGenerator.DHGABPLPMKO PathType_Line = 0;
	public const ArcGenerator.DHGABPLPMKO PathType_LeftRadian = 1;
	public const ArcGenerator.DHGABPLPMKO PathType_RightRadian = 2;
	public const ArcGenerator.DHGABPLPMKO PathType_UpRadian = 3;
	public const ArcGenerator.DHGABPLPMKO PathType_DownRadian = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FNMOMPICJNM // TypeDefIndex: 35230
{

	// Fields
	public int DMDMMMPAEDA; // 0x10
	public int LANCHMEELCA; // 0x14
	public ArcGenerator.DHGABPLPMKO BIGEIFGMFOD; // 0x18
	public float EOAFICFANNC; // 0x1C
	public float HLJJDOFFDPG; // 0x20

	// Methods

	// RVA: 0x61E0828 Offset: 0x61E0828 VA: 0x61E0828
	public void .ctor() { }
}
