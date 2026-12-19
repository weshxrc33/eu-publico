// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIHUDUGC_BaseController : IUIHUDBaseController // TypeDefIndex: 19553
{

	// Fields
	protected UGCEntityRepItem m_UGCEntityRepItem; // 0x10
	protected UGCHudWidgetRepItem m_BaseWidgetCmpt; // 0x18
	public UGCUIBehaviour m_Rect; // 0x20
	protected string m_EntityID; // 0x28
	protected string m_HudEntityId; // 0x30
	protected UIHUDUGC_CustomHudController m_HudController; // 0x38
	public string m_ParentEntityId; // 0x40
	protected Vector3 m_InitLocalPosition; // 0x48
	protected bool m_IsInitCheck; // 0x54
	protected UGCHudWidgetType m_WidgetType; // 0x58
	public int Index; // 0x5C
	public List<UIHUDUGC_BaseController> Children; // 0x60
	public int m_WidgetId; // 0x68
	public bool NeedRefreshSizeAndPosition; // 0x6C
	private int m_Priority; // 0x70
	private UGCUIBehaviour m_ObservedRect; // 0x78
	[CompilerGenerated]
	private Action<UIHUDUGC_BaseController> Changed; // 0x80
	[CompilerGenerated]
	private Action<UIHUDUGC_BaseController> Destroyed; // 0x88
	[CompilerGenerated]
	private Action<UIHUDUGC_BaseController> ChildAdded; // 0x90
	[CompilerGenerated]
	private Action<UIHUDUGC_BaseController> ChildRemoved; // 0x98
	protected bool m_IsClientEntity; // 0xA0

	// Properties
	public int Priority { get; set; }
	protected UIHUDUGC_CustomHudController HudController { get; }
	public string HostHudEntityID { get; }
	public int WidgetID { get; }
	public string EntityID { get; }
	public UGCUIBehaviour Rect { get; }
	public UGCHudWidgetType WidgetType { get; }
	public bool LogicActive { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2C2CF3C Offset: 0x2C2CF3C VA: 0x2C2CF3C
	public void add_Changed(Action<UIHUDUGC_BaseController> value) { }

	[CompilerGenerated]
	// RVA: 0x2C2CFF0 Offset: 0x2C2CFF0 VA: 0x2C2CFF0
	public void remove_Changed(Action<UIHUDUGC_BaseController> value) { }

	[CompilerGenerated]
	// RVA: 0x2C2D0A4 Offset: 0x2C2D0A4 VA: 0x2C2D0A4
	public void add_Destroyed(Action<UIHUDUGC_BaseController> value) { }

	[CompilerGenerated]
	// RVA: 0x2C2D158 Offset: 0x2C2D158 VA: 0x2C2D158
	public void remove_Destroyed(Action<UIHUDUGC_BaseController> value) { }

	[CompilerGenerated]
	// RVA: 0x2C2D20C Offset: 0x2C2D20C VA: 0x2C2D20C
	public void add_ChildAdded(Action<UIHUDUGC_BaseController> value) { }

	[CompilerGenerated]
	// RVA: 0x2C2D2C0 Offset: 0x2C2D2C0 VA: 0x2C2D2C0
	public void remove_ChildAdded(Action<UIHUDUGC_BaseController> value) { }

	[CompilerGenerated]
	// RVA: 0x2C2D374 Offset: 0x2C2D374 VA: 0x2C2D374
	public void add_ChildRemoved(Action<UIHUDUGC_BaseController> value) { }

	[CompilerGenerated]
	// RVA: 0x2C2D428 Offset: 0x2C2D428 VA: 0x2C2D428
	public void remove_ChildRemoved(Action<UIHUDUGC_BaseController> value) { }

	// RVA: 0x2C2D4DC Offset: 0x2C2D4DC VA: 0x2C2D4DC
	public int get_Priority() { }

	// RVA: 0x2C2D53C Offset: 0x2C2D53C VA: 0x2C2D53C
	public void set_Priority(int value) { }

	// RVA: 0x2C2D5A4 Offset: 0x2C2D5A4 VA: 0x2C2D5A4
	protected UIHUDUGC_CustomHudController get_HudController() { }

	// RVA: 0x2C2D738 Offset: 0x2C2D738 VA: 0x2C2D738
	public string get_HostHudEntityID() { }

	// RVA: 0x2C2D798 Offset: 0x2C2D798 VA: 0x2C2D798
	public int get_WidgetID() { }

	// RVA: 0x2C27F78 Offset: 0x2C27F78 VA: 0x2C27F78
	public string get_EntityID() { }

	// RVA: 0x2C2D7F8 Offset: 0x2C2D7F8 VA: 0x2C2D7F8
	public UGCUIBehaviour get_Rect() { }

	// RVA: 0x2C2D858 Offset: 0x2C2D858 VA: 0x2C2D858
	public UGCHudWidgetType get_WidgetType() { }

	// RVA: 0x2C2D8B8 Offset: 0x2C2D8B8 VA: 0x2C2D8B8
	public bool get_LogicActive() { }

	// RVA: 0x2C2D94C Offset: 0x2C2D94C VA: 0x2C2D94C Slot: 6
	protected virtual void InitEntityData() { }

	// RVA: 0x2C2DE44 Offset: 0x2C2DE44 VA: 0x2C2DE44 Slot: 7
	public virtual void SetEntityID(string entityID) { }

	// RVA: 0x2C2DF2C Offset: 0x2C2DF2C VA: 0x2C2DF2C
	public bool IsClientWidget() { }

	// RVA: 0x2C2DF8C Offset: 0x2C2DF8C VA: 0x2C2DF8C
	public void SetEntityType(DCJIINBALOC entityType) { }

	//  Slot: 8
	protected abstract void OnDestroy();

	// RVA: 0x2C2E148 Offset: 0x2C2E148 VA: 0x2C2E148 Slot: 9
	public virtual void DestroyEntity() { }

	// RVA: 0x2C2EA14 Offset: 0x2C2EA14 VA: 0x2C2EA14 Slot: 10
	protected virtual void OnChildIndexChangeEvent(int cur) { }

	// RVA: 0x2C2ECCC Offset: 0x2C2ECCC VA: 0x2C2ECCC Slot: 11
	protected virtual void OnPriorityChangeEvent(int cur) { }

	// RVA: 0x2C2EF10 Offset: 0x2C2EF10 VA: 0x2C2EF10 Slot: 12
	protected virtual void OnParentEntityIDChanged(string cur) { }

	// RVA: 0x2C2F814 Offset: 0x2C2F814 VA: 0x2C2F814 Slot: 13
	protected virtual void OnHostHudEntityChanged(string cur) { }

	// RVA: 0x2C2FA24 Offset: 0x2C2FA24 VA: 0x2C2FA24 Slot: 14
	protected virtual void OnFileIDChanged(int cur) { }

	//  Slot: 15
	protected abstract Vector3 GetRectLocalPosition();

	// RVA: 0x2C2FB1C Offset: 0x2C2FB1C VA: 0x2C2FB1C Slot: 16
	protected virtual void InitWidget() { }

	// RVA: 0x2C2FF18 Offset: 0x2C2FF18 VA: 0x2C2FF18 Slot: 17
	protected virtual void RefreshWidgetInfo() { }

	// RVA: 0x2C300D8 Offset: 0x2C300D8 VA: 0x2C300D8
	public static UIHUDUGC_BaseController Rebuild(DCJIINBALOC entityType, string entityID) { }

	// RVA: 0x2C30620 Offset: 0x2C30620 VA: 0x2C30620 Slot: 18
	protected virtual void OnActiveSelfChanged(bool value) { }

	// RVA: 0x2C3086C Offset: 0x2C3086C VA: 0x2C3086C Slot: 19
	protected virtual void OnAnchorPositionChanged(Vector3 cur) { }

	// RVA: 0x2C309F4 Offset: 0x2C309F4 VA: 0x2C309F4 Slot: 20
	protected virtual void OnAnchorMinChanged(Vector2 cur) { }

	// RVA: 0x2C30B60 Offset: 0x2C30B60 VA: 0x2C30B60 Slot: 21
	protected virtual void OnAnchorMaxChanged(Vector2 cur) { }

	// RVA: 0x2C30CCC Offset: 0x2C30CCC VA: 0x2C30CCC Slot: 22
	protected virtual void OnPivotChanged(Vector2 cur) { }

	// RVA: 0x2C30E38 Offset: 0x2C30E38 VA: 0x2C30E38 Slot: 23
	protected virtual void OnSizeDeltaChanged(Vector2 cur) { }

	// RVA: 0x2C30FA4 Offset: 0x2C30FA4 VA: 0x2C30FA4 Slot: 24
	protected virtual void OnAngleChanged(float cur) { }

	// RVA: 0x2C31108 Offset: 0x2C31108 VA: 0x2C31108
	protected string GetUniqueID() { }

	// RVA: 0x2C311B0 Offset: 0x2C311B0 VA: 0x2C311B0 Slot: 25
	public virtual void RefreshAlpha() { }

	// RVA: 0x2C3120C Offset: 0x2C3120C VA: 0x2C3120C Slot: 26
	public virtual void FlushPendingChanges() { }

	// RVA: 0x2C31268 Offset: 0x2C31268 VA: 0x2C31268 Slot: 27
	public virtual bool IsChildPositionManaged(UIHUDUGC_BaseController child) { }

	// RVA: 0x2C312C4 Offset: 0x2C312C4 VA: 0x2C312C4 Slot: 28
	public virtual void SetRootParent() { }

	// RVA: 0x2C2F6AC Offset: 0x2C2F6AC VA: 0x2C2F6AC
	public void AddChild(UIHUDUGC_BaseController child) { }

	// RVA: 0x2C2E694 Offset: 0x2C2E694 VA: 0x2C2E694
	public void RemoveChild(UIHUDUGC_BaseController child) { }

	// RVA: 0x2C314BC Offset: 0x2C314BC VA: 0x2C314BC
	public void GetDirectWidgets(List<UIWidget> widgets) { }

	// RVA: 0x2C315C8 Offset: 0x2C315C8 VA: 0x2C315C8 Slot: 29
	public virtual void SetParentHasChanged() { }

	// RVA: 0x2C307EC Offset: 0x2C307EC VA: 0x2C307EC
	protected void NotifyChanged() { }

	// RVA: 0x2C2E614 Offset: 0x2C2E614 VA: 0x2C2E614
	protected void NotifyDestroyed() { }

	// RVA: 0x2C2FC14 Offset: 0x2C2FC14 VA: 0x2C2FC14
	private void RegisterObservedRectCallbacks() { }

	// RVA: 0x2C2E770 Offset: 0x2C2E770 VA: 0x2C2E770
	private void UnregisterObservedRectCallbacks() { }

	// RVA: 0x2C31808 Offset: 0x2C31808 VA: 0x2C31808
	protected void .ctor() { }
}
