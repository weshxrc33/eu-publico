// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CustomHudItem : MonoBehaviour, IEventContext // TypeDefIndex: 24380
{

	// Fields
	public UIEventListener m_EventListener; // 0x20
	public string m_HudName; // 0x28
	public UISprite m_LockIcon; // 0x30
	public UISprite m_Hidden; // 0x38
	public UIWidget m_BG; // 0x40
	public bool m_Circle; // 0x48
	public UI2DSprite m_2dSprite; // 0x50
	public int OnlyGameMode; // 0x58
	public string GameModeHideHud; // 0x60
	public List<CustomHudReloadSprite> NeedReloadSprite; // 0x68

	// Methods

	// RVA: 0x438AA24 Offset: 0x438AA24 VA: 0x438AA24 Slot: 4
	protected virtual void Awake() { }

	// RVA: 0x438AC24 Offset: 0x438AC24 VA: 0x438AC24 Slot: 5
	protected virtual void OnHudPress(GameObject go, bool state) { }

	// RVA: 0x438ADA0 Offset: 0x438ADA0 VA: 0x438ADA0 Slot: 6
	protected virtual void OnHudDragStart(GameObject go) { }

	// RVA: 0x438AE04 Offset: 0x438AE04 VA: 0x438AE04 Slot: 7
	protected virtual void OnHudDragEnd(GameObject go) { }

	// RVA: 0x438AF78 Offset: 0x438AF78 VA: 0x438AF78 Slot: 8
	protected virtual void OnLostFocus() { }

	// RVA: 0x438AFD4 Offset: 0x438AFD4 VA: 0x438AFD4 Slot: 9
	protected virtual void OnFocus() { }

	// RVA: 0x438B030 Offset: 0x438B030 VA: 0x438B030
	public void LostFocus() { }

	// RVA: 0x438B0A0 Offset: 0x438B0A0 VA: 0x438B0A0
	public void Focus() { }

	// RVA: 0x438B110 Offset: 0x438B110 VA: 0x438B110
	public void .ctor() { }
}
