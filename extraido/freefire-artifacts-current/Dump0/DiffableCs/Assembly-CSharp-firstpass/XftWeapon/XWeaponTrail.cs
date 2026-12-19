// Dll : Assembly-CSharp-firstpass.dll
// Namespace: XftWeapon
public class XWeaponTrail : MonoBehaviour // TypeDefIndex: 41834
{

	// Fields
	public static string Version; // 0x0
	public bool UseWith2D; // 0x20
	public bool UseWithSRP; // 0x21
	public string SortingLayerName; // 0x28
	public int SortingOrder; // 0x30
	public Transform PointStart; // 0x38
	public Transform PointEnd; // 0x40
	public int MaxFrame; // 0x48
	public int Granularity; // 0x4C
	public float Fps; // 0x50
	public Gradient MyColor; // 0x58
	[SerializeField]
	private Material m_MyMaterial; // 0x60
	protected float mTrailWidth; // 0x68
	protected XWeaponTrail.Element mHeadElem; // 0x70
	protected List<XWeaponTrail.Element> mSnapshotList; // 0x78
	protected XWeaponTrail.ElementPool mElemPool; // 0x80
	protected Spline mSpline; // 0x88
	protected float mFadeT; // 0x90
	protected bool mIsFading; // 0x94
	protected float mFadeTime; // 0x98
	protected float mElapsedTime; // 0x9C
	protected float mFadeElapsedime; // 0xA0
	protected GameObject mMeshObj; // 0xA8
	protected VertexPool mVertexPool; // 0xB0
	protected VertexPool.VertexSegment mVertexSegment; // 0xB8
	protected bool mInited; // 0xC0
	protected bool mActivated; // 0xC1
	protected Camera _myCamera; // 0xC8

	// Properties
	public float UpdateInterval { get; }
	public Vector3 CurHeadPos { get; }
	public float TrailWidth { get; }
	public Camera MyCamera { get; }
	public Material MyMaterial { get; set; }

	// Methods

	// RVA: 0x1402B28 Offset: 0x1402B28 VA: 0x1402B28
	public float get_UpdateInterval() { }

	// RVA: 0x1402B38 Offset: 0x1402B38 VA: 0x1402B38
	public Vector3 get_CurHeadPos() { }

	// RVA: 0x1402BB0 Offset: 0x1402BB0 VA: 0x1402BB0
	public float get_TrailWidth() { }

	// RVA: 0x1402BB8 Offset: 0x1402BB8 VA: 0x1402BB8
	public Camera get_MyCamera() { }

	// RVA: 0x1402D38 Offset: 0x1402D38 VA: 0x1402D38
	public Material get_MyMaterial() { }

	// RVA: 0x1402D40 Offset: 0x1402D40 VA: 0x1402D40
	public void set_MyMaterial(Material value) { }

	// RVA: 0x1402C88 Offset: 0x1402C88 VA: 0x1402C88
	protected Camera FindMyCamera() { }

	// RVA: 0x1402E20 Offset: 0x1402E20 VA: 0x1402E20
	public void Init() { }

	// RVA: 0x14034D8 Offset: 0x14034D8 VA: 0x14034D8
	public void Activate() { }

	// RVA: 0x1403D34 Offset: 0x1403D34 VA: 0x1403D34
	public void Deactivate() { }

	// RVA: 0x1403D7C Offset: 0x1403D7C VA: 0x1403D7C
	private void OnEnable() { }

	// RVA: 0x1403F48 Offset: 0x1403F48 VA: 0x1403F48
	private void OnDisable() { }

	// RVA: 0x1404140 Offset: 0x1404140 VA: 0x1404140
	private void Update() { }

	// RVA: 0x14043D4 Offset: 0x14043D4 VA: 0x14043D4
	private void LateUpdate() { }

	// RVA: 0x1404228 Offset: 0x1404228 VA: 0x1404228
	public void MyPreRender(Camera cam) { }

	// RVA: 0x14044BC Offset: 0x14044BC VA: 0x14044BC
	public void MyPostRender(Camera cam) { }

	// RVA: 0x14048AC Offset: 0x14048AC VA: 0x14048AC
	private void OnDestroy() { }

	// RVA: 0x14048C8 Offset: 0x14048C8 VA: 0x14048C8
	private void Start() { }

	// RVA: 0x14048D0 Offset: 0x14048D0 VA: 0x14048D0
	private void OnDrawGizmos() { }

	// RVA: 0x14033A0 Offset: 0x14033A0 VA: 0x14033A0
	private void InitSpline() { }

	// RVA: 0x1403770 Offset: 0x1403770 VA: 0x1403770
	private void RefreshSpline() { }

	// RVA: 0x1403908 Offset: 0x1403908 VA: 0x1403908
	private void UpdateVertex() { }

	// RVA: 0x1404B14 Offset: 0x1404B14 VA: 0x1404B14
	private void UpdateIndices() { }

	// RVA: 0x1404628 Offset: 0x1404628 VA: 0x1404628
	private void UpdateHeadElem() { }

	// RVA: 0x140480C Offset: 0x140480C VA: 0x140480C
	private void UpdateFade() { }

	// RVA: 0x14046E0 Offset: 0x14046E0 VA: 0x14046E0
	private void RecordCurElem() { }

	// RVA: 0x1403138 Offset: 0x1403138 VA: 0x1403138
	private void InitOriginalElements() { }

	// RVA: 0x1403084 Offset: 0x1403084 VA: 0x1403084
	private void InitMeshObj() { }

	// RVA: 0x1404E88 Offset: 0x1404E88 VA: 0x1404E88
	public void .ctor() { }

	// RVA: 0x1404FF4 Offset: 0x1404FF4 VA: 0x1404FF4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class Element // TypeDefIndex: 41832
{

	// Fields
	public Vector3 PointStart; // 0x10
	public Vector3 PointEnd; // 0x1C

	// Properties
	public Vector3 Pos { get; }

	// Methods

	// RVA: 0x1403740 Offset: 0x1403740 VA: 0x1403740
	public Vector3 get_Pos() { }

	// RVA: 0x1404E28 Offset: 0x1404E28 VA: 0x1404E28
	public void .ctor(Vector3 start, Vector3 end) { }

	// RVA: 0x1404FEC Offset: 0x1404FEC VA: 0x1404FEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class ElementPool // TypeDefIndex: 41833
{

	// Fields
	private readonly Stack<XWeaponTrail.Element> _stack; // 0x10
	[CompilerGenerated]
	private int <CountAll>k__BackingField; // 0x18

	// Properties
	public int CountAll { get; set; }
	public int CountActive { get; }
	public int CountInactive { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1405060 Offset: 0x1405060 VA: 0x1405060
	public int get_CountAll() { }

	[CompilerGenerated]
	// RVA: 0x1405068 Offset: 0x1405068 VA: 0x1405068
	private void set_CountAll(int value) { }

	// RVA: 0x1405070 Offset: 0x1405070 VA: 0x1405070
	public int get_CountActive() { }

	// RVA: 0x14050CC Offset: 0x14050CC VA: 0x14050CC
	public int get_CountInactive() { }

	// RVA: 0x1402F74 Offset: 0x1402F74 VA: 0x1402F74
	public void .ctor(int preCount) { }

	// RVA: 0x1404C90 Offset: 0x1404C90 VA: 0x1404C90
	public XWeaponTrail.Element Get() { }

	// RVA: 0x1404D3C Offset: 0x1404D3C VA: 0x1404D3C
	public void Release(XWeaponTrail.Element element) { }
}
