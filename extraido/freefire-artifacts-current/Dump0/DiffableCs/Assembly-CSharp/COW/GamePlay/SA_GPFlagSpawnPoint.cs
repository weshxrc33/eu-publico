// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[DisallowMultipleComponent]
public class SA_GPFlagSpawnPoint : MonoBehaviour // TypeDefIndex: 34626
{

	// Fields
	private const float DMDHAEMKEBB = 1.5;
	private const float CONPIMGCAGD = 0;
	[SerializeField]
	private HMCNOPJCAEL m_PointType; // 0x20
	[SerializeField]
	private int m_Index; // 0x24
	public Transform OffBoardTargetTrans; // 0x28
	private SA_GPFlagInstance CJMICCKCJED; // 0x30
	private SA_GPFlagSpawnPoint.DGOOBPHJBFB ELNFIMCHNLI; // 0x38
	private SA_GPFlagSpawnPoint.MMBIFLEBIJL NDLPIONCGDN; // 0x60

	// Properties
	public HMCNOPJCAEL FLELMMBMNHB { get; }
	public int HCGOJHNIEFL { get; }

	// Methods

	// RVA: 0x5F53AF8 Offset: 0x5F53AF8 VA: 0x5F53AF8
	public HMCNOPJCAEL get_PointType() { }

	// RVA: 0x5F54790 Offset: 0x5F54790 VA: 0x5F54790
	public int get_Index() { }

	// RVA: 0x5F5485C Offset: 0x5F5485C VA: 0x5F5485C
	private void Awake() { }

	// RVA: 0x5F53C14 Offset: 0x5F53C14 VA: 0x5F53C14
	public bool BeginOffBoardTransition(Vector3 FHIDBMDJECC) { }

	// RVA: 0x5F53E6C Offset: 0x5F53E6C VA: 0x5F53E6C
	public void TickOffBoardTransition(float JFNNEFJACOK) { }

	// RVA: 0x5F541CC Offset: 0x5F541CC VA: 0x5F541CC
	public void ResetOffBoardTransition() { }

	// RVA: 0x5F542F0 Offset: 0x5F542F0 VA: 0x5F542F0
	public void ApplyOffBoardPoseImmediately() { }

	// RVA: 0x5F54AC0 Offset: 0x5F54AC0 VA: 0x5F54AC0
	private static Vector3 OFMKBFCPGMG(Vector3 IPEIHOPGCMG, Vector3 BAIGKJEOFJE, Vector3 FHIDBMDJECC, float EOMNLFOGJEC) { }

	// RVA: 0x5F54E5C Offset: 0x5F54E5C VA: 0x5F54E5C
	public void BindFlagInstance(SA_GPFlagInstance MPCGAFJEHLI) { }

	// RVA: 0x5F54EC4 Offset: 0x5F54EC4 VA: 0x5F54EC4
	public void UnbindFlagInstance(SA_GPFlagInstance MPCGAFJEHLI) { }

	// RVA: 0x5F54FAC Offset: 0x5F54FAC VA: 0x5F54FAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum IPHIIBBFHEP // TypeDefIndex: 34622
{

	// Fields
	public int value__; // 0x0
	public const SA_GPFlagSpawnPoint.IPHIIBBFHEP None = 0;
	public const SA_GPFlagSpawnPoint.IPHIIBBFHEP Playing = 1;
	public const SA_GPFlagSpawnPoint.IPHIIBBFHEP Completed = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct DGOOBPHJBFB // TypeDefIndex: 34623
{

	// Fields
	public Vector3 LHLEJEDBFPB; // 0x0
	public Quaternion BMAMOGIHJAI; // 0xC
	public Vector3 FIABPJAKAGM; // 0x1C

	// Methods

	// RVA: 0x5F548F0 Offset: 0x5F548F0 VA: 0x5F548F0
	public static SA_GPFlagSpawnPoint.DGOOBPHJBFB EPAPGDEFHIJ(Transform CCPIDIPIAJB) { }

	// RVA: 0x5F54DC4 Offset: 0x5F54DC4 VA: 0x5F54DC4
	public void IHJOCDIBJIJ(Transform CCPIDIPIAJB) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct LANMMAPHLFB // TypeDefIndex: 34624
{

	// Fields
	public Vector3 LHLEJEDBFPB; // 0x0
	public Quaternion BMAMOGIHJAI; // 0xC
	public Vector3 NGCIHPPCGCB; // 0x1C

	// Methods

	// RVA: 0x5F549DC Offset: 0x5F549DC VA: 0x5F549DC
	public static SA_GPFlagSpawnPoint.LANMMAPHLFB EPAPGDEFHIJ(Transform CCPIDIPIAJB) { }

	// RVA: 0x5F54D38 Offset: 0x5F54D38 VA: 0x5F54D38
	public void IHJOCDIBJIJ(Transform CCPIDIPIAJB) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct MMBIFLEBIJL // TypeDefIndex: 34625
{

	// Fields
	public SA_GPFlagSpawnPoint.LANMMAPHLFB IJOKHMNAODL; // 0x0
	public SA_GPFlagSpawnPoint.LANMMAPHLFB NHLIIDCCEDI; // 0x28
	public Vector3 CMPMMDGLBDC; // 0x50
	public float AEEBEMDACDF; // 0x5C
	public SA_GPFlagSpawnPoint.IPHIIBBFHEP CEOFHEPJHJA; // 0x60
}
