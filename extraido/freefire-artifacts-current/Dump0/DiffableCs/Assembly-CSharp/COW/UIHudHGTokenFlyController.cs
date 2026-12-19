// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudHGTokenFlyController : UIBaseController // TypeDefIndex: 17038
{

	// Fields
	private UIHudHGTokenFlyView m_View; // 0xB0
	private Queue<TweenPositionArc> m_FlyObjectPool; // 0xB8
	private List<TweenPositionArc> m_AllFlyObj; // 0xC0

	// Methods

	// RVA: 0x20626A4 Offset: 0x20626A4 VA: 0x20626A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2062750 Offset: 0x2062750 VA: 0x2062750 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2062914 Offset: 0x2062914 VA: 0x2062914
	public void PlayFly(Vector3 endPos, float flySpeed = 1) { }

	// RVA: 0x2062D08 Offset: 0x2062D08 VA: 0x2062D08
	private void OnFlyObjEnd(TweenPositionArc flyObj) { }

	// RVA: 0x2062E2C Offset: 0x2062E2C VA: 0x2062E2C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x206304C Offset: 0x206304C VA: 0x206304C
	public void .ctor() { }

	// RVA: 0x2063158 Offset: 0x2063158 VA: 0x2063158
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2063160 Offset: 0x2063160 VA: 0x2063160
	public void <>iFixBaseProxy_OnUIDestory() { }
}
