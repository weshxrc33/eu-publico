// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIInGamePoolMgr : MonoSingleton<UIInGamePoolMgr> // TypeDefIndex: 27696
{

	// Fields
	private Dictionary<Type, Queue<UIBaseController>> m_InGameUIPoolDic; // 0x20
	private HashSet<Type> m_InGameUIByKillCam; // 0x28

	// Methods

	// RVA: 0x4EF8CEC Offset: 0x4EF8CEC VA: 0x4EF8CEC Slot: 5
	public override void Init() { }

	// RVA: 0x4EF8F10 Offset: 0x4EF8F10 VA: 0x4EF8F10
	public UIBaseController GetUIControllerNoCreate(Type uiType) { }

	// RVA: 0x4EF9158 Offset: 0x4EF9158 VA: 0x4EF9158
	public void RecycleUIController(UIBaseController uicontroller, UIBaseController parentCtrl, bool recyleByKillCam, bool IsRootController) { }

	// RVA: 0x4EF9CEC Offset: 0x4EF9CEC VA: 0x4EF9CEC
	public void ClearKillCamCtrl() { }

	// RVA: 0x4EFA178 Offset: 0x4EFA178 VA: 0x4EFA178
	public void ClearPool() { }

	// RVA: 0x4EFA51C Offset: 0x4EFA51C VA: 0x4EFA51C
	public void .ctor() { }

	// RVA: 0x4EFA574 Offset: 0x4EFA574 VA: 0x4EFA574
	public void <>iFixBaseProxy_Init() { }
}
