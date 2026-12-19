// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class RegionAnimation : MonoBehaviour // TypeDefIndex: 36395
{

	// Fields
	[SerializeField]
	[Tooltip("动画持续时间")]
	public float Duration; // 0x20
	[Tooltip("动画延迟时间")]
	[SerializeField]
	public float Delay; // 0x24
	[SerializeField]
	[Tooltip("位移")]
	public Vector3 Move; // 0x28
	[Tooltip("旋转")]
	[SerializeField]
	public Vector3 Rotate; // 0x34
	[Tooltip("启用世界坐标旋转中心，Rotate 按世界坐标轴旋转")]
	public bool UseWorldRotationPivot; // 0x40
	[Tooltip("动画初始状态下旋转中心的世界坐标，随 Move 一起移动")]
	public Vector3 WorldRotationPivot; // 0x44
	[Tooltip("横轴为归一化时间 0~1，纵轴为插值系数 0~1；默认线性。")]
	public AnimationCurve EaseCurve; // 0x50
	[Tooltip("坍塌开始时关闭所有子节点")]
	public bool DisableChildrenOnCollapse; // 0x58
	private Transform OPMMDJJIFAO; // 0x60
	private Vector3 IGHGIBAAPBE; // 0x68
	private Vector3 JJMHNGGKDEI; // 0x74
	private Vector3 BBIIMBHAFOO; // 0x80
	private Vector3 CGMEABPLGNI; // 0x8C
	private Vector3 APJIDJBMFJP; // 0x98
	private Quaternion ELPPOOAANOB; // 0xA4
	private Vector3 OHFDDDKDJNK; // 0xB4
	private float EOMFPBIMOCO; // 0xC0
	private bool PMBHEMHJNIO; // 0xC4
	private readonly List<GameObject> BDAEHMOBEEH; // 0xC8

	// Methods

	// RVA: 0x672C51C Offset: 0x672C51C VA: 0x672C51C
	private void Awake() { }

	// RVA: 0x672C57C Offset: 0x672C57C VA: 0x672C57C
	private void HBAOILBKPPF() { }

	// RVA: 0x672C784 Offset: 0x672C784 VA: 0x672C784
	public void InitializeFrom(RegionAnimation ABOIEBPGOPA) { }

	// RVA: 0x672B3D4 Offset: 0x672B3D4 VA: 0x672B3D4
	public void ResetAnimation() { }

	// RVA: 0x672CD84 Offset: 0x672CD84 VA: 0x672CD84
	public void ProcessAnimation(float JFNNEFJACOK, float HJBOJPKAGEA) { }

	// RVA: 0x672C2D8 Offset: 0x672C2D8 VA: 0x672C2D8
	public void SampleAnimation(float JNDBMIMGLFP) { }

	// RVA: 0x672CE08 Offset: 0x672CE08 VA: 0x672CE08
	private void AKLMECKBAAJ() { }

	// RVA: 0x672C988 Offset: 0x672C988 VA: 0x672C988
	private void OCEPNPAPDBF() { }

	// RVA: 0x672CB18 Offset: 0x672CB18 VA: 0x672CB18
	private void CHABDBPNFIN(float OADIMEDFCLO) { }

	// RVA: 0x672CFAC Offset: 0x672CFAC VA: 0x672CFAC
	public void .ctor() { }
}
