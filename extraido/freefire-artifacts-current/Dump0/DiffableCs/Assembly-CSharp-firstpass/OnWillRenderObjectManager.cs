// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class OnWillRenderObjectManager : MonoBehaviour // TypeDefIndex: 41491
{

	// Fields
	private static OnWillRenderObjectManager m_instance; // 0x0
	public static bool EnableLegacyRegister; // 0x8
	private Queue<OnWillRenderObjectManager.OnWillRenderObjectTrigger> m_TriggerPool; // 0x20
	private List<OnWillRenderObjectManager.OnWillRenderObjectTrigger> m_Delegates; // 0x28

	// Properties
	public static OnWillRenderObjectManager instance { get; }

	// Methods

	// RVA: 0x13B6F04 Offset: 0x13B6F04 VA: 0x13B6F04
	public static OnWillRenderObjectManager get_instance() { }

	// RVA: 0x13B7200 Offset: 0x13B7200 VA: 0x13B7200
	public void RegisterLegacy(GameObject go, Action callback) { }

	// RVA: 0x13B7640 Offset: 0x13B7640 VA: 0x13B7640
	public void Register(GameObject go, IOnWillRenderObjectInterface callBackInterface) { }

	// RVA: 0x13B7890 Offset: 0x13B7890 VA: 0x13B7890
	public void UnRegister(GameObject go) { }

	// RVA: 0x13B7450 Offset: 0x13B7450 VA: 0x13B7450
	private OnWillRenderObjectManager.OnWillRenderObjectTrigger Find(GameObject go) { }

	// RVA: 0x13B7A4C Offset: 0x13B7A4C VA: 0x13B7A4C
	public void OnPreCull() { }

	// RVA: 0x13B7D48 Offset: 0x13B7D48 VA: 0x13B7D48
	public void OnDestroy() { }

	// RVA: 0x13B7DF8 Offset: 0x13B7DF8 VA: 0x13B7DF8
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private class OnWillRenderObjectTrigger // TypeDefIndex: 41490
{

	// Fields
	public GameObject gameObject; // 0x10
	public IOnWillRenderObjectInterface callbackInterface; // 0x18
	public Action callbackLegacy; // 0x20

	// Methods

	// RVA: 0x13B79C8 Offset: 0x13B79C8 VA: 0x13B79C8
	public void Reset() { }

	// RVA: 0x13B7638 Offset: 0x13B7638 VA: 0x13B7638
	public void .ctor() { }
}
