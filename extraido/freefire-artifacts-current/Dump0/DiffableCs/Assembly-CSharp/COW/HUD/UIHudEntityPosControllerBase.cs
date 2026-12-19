// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public abstract class UIHudEntityPosControllerBase : UIBaseController // TypeDefIndex: 32241
{

	// Fields
	protected Entity m_TargetEntity; // 0xB0
	internal Player m_TargetPlayer; // 0xB8
	public Camera Cam; // 0xC0
	protected GameObject Container; // 0xC8
	protected GameObject icon; // 0xD0
	protected UILabel DistanceLabel; // 0xD8
	protected UILabel BGM; // 0xE0
	protected UISprite ArrowUp; // 0xE8
	protected UISprite ArrowLeft; // 0xF0
	protected UISprite ArrowRight; // 0xF8
	protected UISprite ArrowDown; // 0x100
	protected bool m_EventsRegistered; // 0x108
	protected float m_EntityPosOffset; // 0x10C
	private float viewPortBoundary; // 0x110
	private Vector2 m_MinimapSize; // 0x114
	private Vector2 m_ArrowHalfSize; // 0x11C
	private int m_PrevDistance; // 0x124
	private Vector3 m_LastViewPos; // 0x128
	private float m_MarginUp; // 0x134
	protected bool m_ShowArrows; // 0x138
	protected bool m_ShowDistance; // 0x139

	// Properties
	protected bool HasBinding { get; }

	// Methods

	// RVA: 0x55A7CC4 Offset: 0x55A7CC4 VA: 0x55A7CC4
	protected bool get_HasBinding() { }

	// RVA: 0x55A7D80 Offset: 0x55A7D80 VA: 0x55A7D80 Slot: 56
	protected virtual void UpdateTargetPlayer() { }

	// RVA: 0x55A7E20 Offset: 0x55A7E20 VA: 0x55A7E20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55A7EE4 Offset: 0x55A7EE4 VA: 0x55A7EE4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x55A8324 Offset: 0x55A8324 VA: 0x55A8324 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x55A8468 Offset: 0x55A8468 VA: 0x55A8468
	private void RegisterEvents() { }

	// RVA: 0x55A83E0 Offset: 0x55A83E0 VA: 0x55A83E0
	private void UnRegisterEvents() { }

	// RVA: 0x55A84F0 Offset: 0x55A84F0 VA: 0x55A84F0 Slot: 57
	protected virtual void OnRegisterEvents() { }

	// RVA: 0x55A8544 Offset: 0x55A8544 VA: 0x55A8544 Slot: 58
	protected virtual void OnUnRegisterEvents() { }

	// RVA: 0x55A8598 Offset: 0x55A8598 VA: 0x55A8598 Slot: 59
	public virtual void BindTarget(Entity e) { }

	// RVA: 0x55A868C Offset: 0x55A868C VA: 0x55A868C Slot: 60
	public virtual void UnBindTarget() { }

	// RVA: 0x55A8788 Offset: 0x55A8788 VA: 0x55A8788 Slot: 61
	public virtual void RecycleUI() { }

	// RVA: 0x55A887C Offset: 0x55A887C VA: 0x55A887C
	protected void LateUpdate() { }

	// RVA: 0x55A8908 Offset: 0x55A8908 VA: 0x55A8908 Slot: 62
	protected virtual void DoUpdate() { }

	// RVA: 0x55A899C Offset: 0x55A899C VA: 0x55A899C
	protected void UpdatePosition() { }

	// RVA: 0x55A9054 Offset: 0x55A9054 VA: 0x55A9054
	protected void UpdatePositionNoArrows(Vector3 viewPos) { }

	// RVA: 0x55A8F08 Offset: 0x55A8F08 VA: 0x55A8F08
	protected void UpdatePositionWithArrow(Vector3 viewPos) { }

	// RVA: 0x55A917C Offset: 0x55A917C VA: 0x55A917C
	protected void SetViewPos(Vector3 viewPos) { }

	// RVA: 0x55A8B7C Offset: 0x55A8B7C VA: 0x55A8B7C
	protected void UpdateDistance() { }

	// RVA: 0x55A80D4 Offset: 0x55A80D4 VA: 0x55A80D4
	protected Vector2 ViewDistance(MonoBehaviour a, MonoBehaviour b, bool view) { }

	// RVA: 0x55A950C Offset: 0x55A950C VA: 0x55A950C Slot: 63
	protected virtual Vector3 GetRefPos(Entity e) { }

	// RVA: 0x55A92D0 Offset: 0x55A92D0 VA: 0x55A92D0
	protected void ShowArrowDirection(UIHudEntityPosControllerBase.EArrowDirection direction) { }

	// RVA: 0x55A958C Offset: 0x55A958C VA: 0x55A958C
	protected void SetViewActive(MonoBehaviour obj, bool active) { }

	// RVA: 0x55A96D0 Offset: 0x55A96D0 VA: 0x55A96D0
	protected void .ctor() { }

	// RVA: 0x55A9768 Offset: 0x55A9768 VA: 0x55A9768
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x55A9770 Offset: 0x55A9770 VA: 0x55A9770
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x55A9778 Offset: 0x55A9778 VA: 0x55A9778
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum EArrowDirection // TypeDefIndex: 32240
{

	// Fields
	public int value__; // 0x0
	public const UIHudEntityPosControllerBase.EArrowDirection NONE = 0;
	public const UIHudEntityPosControllerBase.EArrowDirection UP = 1;
	public const UIHudEntityPosControllerBase.EArrowDirection DOWN = 2;
	public const UIHudEntityPosControllerBase.EArrowDirection LEFT = 3;
	public const UIHudEntityPosControllerBase.EArrowDirection RIGHT = 4;
}
