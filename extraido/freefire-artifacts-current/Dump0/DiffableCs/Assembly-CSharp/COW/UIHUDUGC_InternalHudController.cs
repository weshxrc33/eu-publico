// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_InternalHudController : UIBaseController, IUIHUDBaseController // TypeDefIndex: 19606
{

	// Fields
	protected string m_EntityID; // 0xB0
	protected Dictionary<UIPanel, int> m_PanelDepth; // 0xB8
	private UGCInternalHudRepItem m_UGCInternalHudRepItem; // 0xC0

	// Methods

	// RVA: 0x2C57494 Offset: 0x2C57494 VA: 0x2C57494 Slot: 58
	public virtual void SetEntityID(string entityID) { }

	// RVA: 0x2C57884 Offset: 0x2C57884 VA: 0x2C57884 Slot: 59
	public virtual void DestroyEntity() { }

	// RVA: 0x2C67618 Offset: 0x2C67618 VA: 0x2C67618
	private void OnDepthChanged(int cur) { }

	// RVA: 0x2C58284 Offset: 0x2C58284 VA: 0x2C58284
	public void .ctor() { }
}
