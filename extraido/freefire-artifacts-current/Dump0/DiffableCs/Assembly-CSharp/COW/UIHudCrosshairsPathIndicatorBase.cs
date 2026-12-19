// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCrosshairsPathIndicatorBase // TypeDefIndex: 21286
{

	// Fields
	protected GameObject m_MaterialGo; // 0x10
	protected Transform m_MaterialTrans; // 0x18
	protected const float m_YOffset = 0.3;
	protected uint m_AsyncLoadTicket; // 0x20

	// Methods

	// RVA: 0x34A6608 Offset: 0x34A6608 VA: 0x34A6608 Slot: 4
	protected virtual void CancelAsyncLoad() { }

	// RVA: 0x34A66E4 Offset: 0x34A66E4 VA: 0x34A66E4 Slot: 5
	protected virtual void OnMaterialLoaded(uint ticket, bool success, Object obj) { }

	// RVA: 0x34A0E3C Offset: 0x34A0E3C VA: 0x34A0E3C Slot: 6
	protected virtual ResourceID GetIndicatorResID() { }

	// RVA: 0x34A0F58 Offset: 0x34A0F58 VA: 0x34A0F58 Slot: 7
	protected virtual EventID GetIndicatorEventID() { }

	// RVA: 0x34A6958 Offset: 0x34A6958 VA: 0x34A6958 Slot: 8
	public virtual void OnInit() { }

	// RVA: 0x34A6AB0 Offset: 0x34A6AB0 VA: 0x34A6AB0 Slot: 9
	public virtual void OnDestroy() { }

	// RVA: 0x34A6CF8 Offset: 0x34A6CF8 VA: 0x34A6CF8 Slot: 10
	public virtual void OnUpdate() { }

	// RVA: 0x34A6EEC Offset: 0x34A6EEC VA: 0x34A6EEC Slot: 11
	protected virtual void CalVFXRotate() { }

	// RVA: 0x34A0FBC Offset: 0x34A0FBC VA: 0x34A0FBC Slot: 12
	protected virtual void OnIndicatorStateChange(CrosshairsIndicatorStateContext data) { }

	// RVA: 0x34A0E30 Offset: 0x34A0E30 VA: 0x34A0E30
	public void .ctor() { }
}
