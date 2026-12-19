// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisTokenFlyController : UIBaseController // TypeDefIndex: 17994
{

	// Fields
	private UIHudMetropolisTokenFlyView m_View; // 0xB0
	private Queue<UIHudMetropolisTokenFly> m_FlyObjectPool; // 0xB8
	private List<UIHudMetropolisTokenFly> m_AllFlyObj; // 0xC0

	// Methods

	// RVA: 0x2542E6C Offset: 0x2542E6C VA: 0x2542E6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2542F18 Offset: 0x2542F18 VA: 0x2542F18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x25430DC Offset: 0x25430DC VA: 0x25430DC
	public void PlayFly(Vector3 startPos, Vector3 endPos) { }

	// RVA: 0x2543434 Offset: 0x2543434 VA: 0x2543434
	public void OnFlyObjEnd(UIHudMetropolisTokenFly flyObj) { }

	// RVA: 0x2543558 Offset: 0x2543558 VA: 0x2543558 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x25437F4 Offset: 0x25437F4 VA: 0x25437F4
	public void .ctor() { }

	// RVA: 0x2543900 Offset: 0x2543900 VA: 0x2543900
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2543908 Offset: 0x2543908 VA: 0x2543908
	public void <>iFixBaseProxy_OnUIDestory() { }
}
