// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[AddComponentMenu("")]
public class UIHudSafezonePosMarkController : UIHudNameBaseController // TypeDefIndex: 38125
{

	// Fields
	private UIHudTutorialTargetGuideView KCDACEHNBKE; // 0x108
	private const float DCAGLGJOCLP = 1;
	private Vector3 DCLEFPNNPAG; // 0x110
	private SafeZone PPDJPGPNKJN; // 0x120
	private readonly Color AHOADNINBIE; // 0x128
	private List<Transform> NKDKIOBNNNP; // 0x138
	private Vector3[] DFCFPJEABNK; // 0x140
	private Quaternion[] CIKMBDPPCDC; // 0x148
	private JNHPMNJDKEN GCIGHNOBIBA; // 0x150
	private float MCGPHMIODPF; // 0x158
	private const float JKCEPLPJDHM = 0.1;

	// Methods

	// RVA: 0x6E86154 Offset: 0x6E86154 VA: 0x6E86154
	public static ResourceID GetResourceID() { }

	// RVA: 0x6E86200 Offset: 0x6E86200 VA: 0x6E86200 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x6E86560 Offset: 0x6E86560 VA: 0x6E86560 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x6E86800 Offset: 0x6E86800 VA: 0x6E86800 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x6E86860 Offset: 0x6E86860 VA: 0x6E86860 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x6E868C0 Offset: 0x6E868C0 VA: 0x6E868C0 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x6E86A24 Offset: 0x6E86A24 VA: 0x6E86A24 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x6E86A94 Offset: 0x6E86A94 VA: 0x6E86A94 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x6E86AF4 Offset: 0x6E86AF4 VA: 0x6E86AF4
	public void BindPlayerAndWorldPosition(Vector3 BAIGKJEOFJE) { }

	// RVA: 0x6E86B8C Offset: 0x6E86B8C VA: 0x6E86B8C Slot: 67
	protected override void UpdateNamePosition() { }

	// RVA: 0x6E86F20 Offset: 0x6E86F20 VA: 0x6E86F20 Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x6E870B4 Offset: 0x6E870B4 VA: 0x6E870B4
	private void IGHKFMKNJAH(Vector3 OEPEPHMBPKO, Vector3 JFBAAGMKCCI) { }

	// RVA: 0x6E87848 Offset: 0x6E87848 VA: 0x6E87848
	private Vector3 NDDFOIPCCND(Vector3 AOOANDMNKLF, Vector3 BOHHPCALIDA, out Vector3 OJIOLMFNKJN) { }

	// RVA: 0x6E865CC Offset: 0x6E865CC VA: 0x6E865CC
	private void DCMLFJPFGFC() { }

	// RVA: 0x6E87E8C Offset: 0x6E87E8C VA: 0x6E87E8C
	public void .ctor() { }

	// RVA: 0x6E8801C Offset: 0x6E8801C VA: 0x6E8801C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x6E88024 Offset: 0x6E88024 VA: 0x6E88024
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x6E8802C Offset: 0x6E8802C VA: 0x6E8802C
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x6E88034 Offset: 0x6E88034 VA: 0x6E88034
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x6E8803C Offset: 0x6E8803C VA: 0x6E8803C
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x6E88044 Offset: 0x6E88044 VA: 0x6E88044
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }

	// RVA: 0x6E8804C Offset: 0x6E8804C VA: 0x6E8804C
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x6E88054 Offset: 0x6E88054 VA: 0x6E88054
	public void <>iFixBaseProxy_UpdateNamePosition() { }

	// RVA: 0x6E8805C Offset: 0x6E8805C VA: 0x6E8805C
	public void <>iFixBaseProxy_LateUpdate() { }
}
