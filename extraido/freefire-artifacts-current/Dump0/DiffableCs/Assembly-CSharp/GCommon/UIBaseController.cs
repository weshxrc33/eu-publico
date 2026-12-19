// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[AddComponentMenu("")]
public class UIBaseController : MonoBehaviour, IShare // TypeDefIndex: 39318
{

	// Fields
	private Dictionary<int, UIBaseController.CachedPosScale> m_CachedPosition; // 0x20
	private static Vector3 RemotePosition; // 0x0
	protected bool m_NeedRemotePos; // 0x28
	protected bool m_NeedParseWigdet; // 0x29
	[CompilerGenerated]
	private UIBaseController <ParentController>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <IsInit>k__BackingField; // 0x38
	[CompilerGenerated]
	private bool <IsOpened>k__BackingField; // 0x39
	[CompilerGenerated]
	private bool <IsClosed>k__BackingField; // 0x3A
	public bool IsRootController; // 0x3B
	private UIBaseView view; // 0x40
	protected List<UIBaseController> m_ChildControllers; // 0x48
	private List<UIBaseScene.AsyncUICreationRequest> m_AsyncChildCreations; // 0x50
	protected UIPanel m_RootPanel; // 0x58
	protected BitArray128 m_UIGroup128; // 0x60
	private const uint VISIBILITY_STATE_GROUP = 1;
	private const uint VISIBILITY_STATE_SHOWHIDE = 2;
	private const uint VISIBILITY_STATE_NAVIGATION = 4;
	private const uint VISIBILITY_STATE_EXTRAFLAG = 8;
	private const uint VISIBILITY_STATE_GAMEPHASE = 16;
	private const uint VISIBILITY_STATE_SETTING = 32;
	private const uint VISIBILITY_STATE_InTrap = 64;
	private const uint VISIBILITY_STATE_ROOMSETTING = 128;
	private const uint VISIBILITY_STATE_UGC_VISIBILITY = 256;
	private const uint VISIBILITY_STATE_UGC_CAMERA_HARDCODED = 512;
	private const uint VISIBILITY_STATE_SPECTATORTARGET = 1024;
	public const uint VISIBILITY_STATE_ROOM_HANGUP = 33554432;
	public const uint VISIBILITY_STATE_CUSTOM6 = 16777216;
	public const uint VISIBILITY_STATE_CUSTOM5 = 67108864;
	public const uint VISIBILITY_STATE_CUSTOM4 = 134217728;
	public const uint VISIBILITY_STATE_CUSTOM3 = 268435456;
	public const uint VISIBILITY_STATE_CUSTOM2 = 268435456;
	public const uint VISIBILITY_STATE_CUSTOM1 = 268435456;
	protected BitArrayBoolean m_StoredActiveState; // 0x68
	private List<UIBaseModel> m_RegisterModels; // 0x70
	private List<UIBaseController.AutoRegisterItem> m_RegisterEvents; // 0x78
	private Action CursorEventOnShowOrCreate; // 0x80
	private Action CursorEventOnHideOrDestroy; // 0x88
	private Vector3 m_OrignalScale; // 0x90
	private bool m_LastVisibilityState; // 0x9C
	private bool m_HideByMovePos; // 0x9D
	private IEnumerator m_DelayedRefreshVisibilityCoroutine; // 0xA0
	private bool m_DelayedRefreshVisibilityMove; // 0xA8
	private bool m_ForceRefreshVisibilityImmediately; // 0xA9

	// Properties
	public UIBaseController ParentController { get; set; }
	public bool IsInit { get; set; }
	public bool IsOpened { get; set; }
	public bool IsClosed { get; set; }
	public List<UIBaseController> ChildControllers { get; }
	protected virtual bool DelayRefreshVisibilityOneFrame { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72C31E0 Offset: 0x72C31E0 VA: 0x72C31E0
	public UIBaseController get_ParentController() { }

	[CompilerGenerated]
	// RVA: 0x72C31E8 Offset: 0x72C31E8 VA: 0x72C31E8
	public void set_ParentController(UIBaseController value) { }

	[CompilerGenerated]
	// RVA: 0x72C31F0 Offset: 0x72C31F0 VA: 0x72C31F0
	public bool get_IsInit() { }

	[CompilerGenerated]
	// RVA: 0x72C31F8 Offset: 0x72C31F8 VA: 0x72C31F8
	internal void set_IsInit(bool value) { }

	[CompilerGenerated]
	// RVA: 0x72C3200 Offset: 0x72C3200 VA: 0x72C3200
	public bool get_IsOpened() { }

	[CompilerGenerated]
	// RVA: 0x72C3208 Offset: 0x72C3208 VA: 0x72C3208
	internal void set_IsOpened(bool value) { }

	[CompilerGenerated]
	// RVA: 0x72C3210 Offset: 0x72C3210 VA: 0x72C3210
	public bool get_IsClosed() { }

	[CompilerGenerated]
	// RVA: 0x72C3218 Offset: 0x72C3218 VA: 0x72C3218
	internal void set_IsClosed(bool value) { }

	// RVA: 0x72C3220 Offset: 0x72C3220 VA: 0x72C3220
	public List<UIBaseController> get_ChildControllers() { }

	// RVA: 0x72C3228 Offset: 0x72C3228 VA: 0x72C3228
	private void RegistEventInternal(EventID eventID, object eventHandler) { }

	// RVA: 0x72C41D8 Offset: 0x72C41D8 VA: 0x72C41D8
	protected void AutoRegisterFEvent(EventID eventID, EventDispatcher.FEventHandler eventHandler) { }

	// RVA: 0x72C41DC Offset: 0x72C41DC VA: 0x72C41DC
	protected void AutoRegisterBEvent(EventID eventID, EventDispatcher.BEventHandler eventHandler) { }

	// RVA: 0x72C41E0 Offset: 0x72C41E0 VA: 0x72C41E0
	protected void AutoRegisterVEvent(EventID eventID, EventDispatcher.VEventHandler eventHandler) { }

	// RVA: 0x72C41E4 Offset: 0x72C41E4 VA: 0x72C41E4
	protected void AutoRegisterUEvent(EventID eventID, EventDispatcher.UEventHandler eventHandler) { }

	// RVA: 0x72C41E8 Offset: 0x72C41E8 VA: 0x72C41E8
	protected void AutoRegisterUEvent(EventID eventID, EventDispatcher.UUEventHandler eventHandler) { }

	// RVA: 0x72C41EC Offset: 0x72C41EC VA: 0x72C41EC
	protected void AutoRegisterIEvent(EventID eventID, EventDispatcher.IEventHandler eventHandler) { }

	// RVA: 0x72C41F0 Offset: 0x72C41F0 VA: 0x72C41F0
	protected void AutoRegisterIEvent(EventID eventID, EventDispatcher.IIEventHandler eventHandler) { }

	// RVA: 0x72C41F4 Offset: 0x72C41F4 VA: 0x72C41F4
	protected void AutoRegisterUlEvent(EventID eventID, EventDispatcher.UlEventHandler eventHandler) { }

	// RVA: 0x72C41F8 Offset: 0x72C41F8 VA: 0x72C41F8
	protected void AutoRegisterIIEvent(EventID eventID, EventDispatcher.IIEventHandler eventHandler) { }

	// RVA: 0x72C41FC Offset: 0x72C41FC VA: 0x72C41FC
	protected void AutoRegisterUUEvent(EventID eventID, EventDispatcher.UUEventHandler eventHandler) { }

	// RVA: 0x72C4200 Offset: 0x72C4200 VA: 0x72C4200
	protected void AutoRegisterSEvent(EventID eventID, EventDispatcher.SEventHandler eventHandler) { }

	// RVA: 0x72C4204 Offset: 0x72C4204 VA: 0x72C4204
	protected void AutoRegisterBtEvent(EventID eventID, EventDispatcher.BtEventHandler eventHandler) { }

	// RVA: 0x72C4208 Offset: 0x72C4208 VA: 0x72C4208
	protected void AutoRegisterUsEvent(EventID eventID, EventDispatcher.UsEventHandler eventHandler) { }

	// RVA: 0x72C420C Offset: 0x72C420C VA: 0x72C420C
	protected void AutoRegisterSbEvent(EventID eventID, EventDispatcher.SbEventHandler eventHandler) { }

	// RVA: 0x72C4210 Offset: 0x72C4210 VA: 0x72C4210
	protected void AutoRegisterUBEvent(EventID eventID, EventDispatcher.UBEventHandler eventHandler) { }

	// RVA: 0x72C4214 Offset: 0x72C4214 VA: 0x72C4214
	protected void AutoRegisterBUEvent(EventID eventID, EventDispatcher.BUEventHandler eventHandler) { }

	// RVA: 0x72C4218 Offset: 0x72C4218 VA: 0x72C4218
	protected void AutoRegisterIUEvent(EventID eventID, EventDispatcher.IUEventHandler eventHandler) { }

	// RVA: 0x72C421C Offset: 0x72C421C VA: 0x72C421C
	protected void AutoRegisterUIEvent(EventID eventID, EventDispatcher.UIEventHandler eventHandler) { }

	// RVA: 0x72C4220 Offset: 0x72C4220 VA: 0x72C4220
	protected void AutoRegisterIBEvent(EventID eventID, EventDispatcher.IBEventHandler eventHandler) { }

	// RVA: 0x72C4224 Offset: 0x72C4224 VA: 0x72C4224
	protected void AutoRegisterSBEvent(EventID eventID, EventDispatcher.SBEventHandler eventHandler) { }

	// RVA: 0x72C4228 Offset: 0x72C4228 VA: 0x72C4228
	protected void AutoRegisterBBEvent(EventID eventID, EventDispatcher.BBEventHandler eventHandler) { }

	// RVA: 0x72C422C Offset: 0x72C422C VA: 0x72C422C
	protected void AutoRegisterUlBEvent(EventID eventID, EventDispatcher.UlBEventHandler eventHandler) { }

	// RVA: 0x72C4230 Offset: 0x72C4230 VA: 0x72C4230
	protected void AutoRegisterIFEvent(EventID eventID, EventDispatcher.IFEventHandler eventHandler) { }

	// RVA: 0x72C4234 Offset: 0x72C4234 VA: 0x72C4234
	protected void AutoRegisterFFEvent(EventID eventID, EventDispatcher.FFEventHandler eventHandler) { }

	// RVA: 0x72C4238 Offset: 0x72C4238 VA: 0x72C4238
	protected void AutoRegisterFBEvent(EventID eventID, EventDispatcher.FBEventHandler eventHandler) { }

	// RVA: 0x72C423C Offset: 0x72C423C VA: 0x72C423C
	protected void AutoRegisterSSEvent(EventID eventID, EventDispatcher.SSEventHandler eventHandler) { }

	// RVA: 0x72C4240 Offset: 0x72C4240 VA: 0x72C4240
	protected void AutoRegisterISEvent(EventID eventID, EventDispatcher.ISEventHandler eventHandler) { }

	// RVA: 0x72C4244 Offset: 0x72C4244 VA: 0x72C4244
	protected void AutoRegisterSUEvent(EventID eventID, EventDispatcher.SUEventHandler eventHandler) { }

	// RVA: 0x72C4248 Offset: 0x72C4248 VA: 0x72C4248
	protected void AutoRegisterUBtEvent(EventID eventID, EventDispatcher.UBtEventHandler eventHandler) { }

	// RVA: 0x72C424C Offset: 0x72C424C VA: 0x72C424C
	protected void AutoRegisterUFEvent(EventID eventID, EventDispatcher.UFEventHandler eventHandler) { }

	// RVA: 0x72C4250 Offset: 0x72C4250 VA: 0x72C4250
	protected void AutoRegisterUlIEvent(EventID eventID, EventDispatcher.UlIEventHandler eventHandler) { }

	// RVA: 0x72C4254 Offset: 0x72C4254 VA: 0x72C4254
	protected void AutoRegisterSFEvent(EventID eventID, EventDispatcher.SFEventHandler eventHandler) { }

	// RVA: 0x72C4258 Offset: 0x72C4258 VA: 0x72C4258
	protected void AutoRegisterUUlEvent(EventID eventID, EventDispatcher.UUlEventHandler eventHandler) { }

	// RVA: 0x72C425C Offset: 0x72C425C VA: 0x72C425C
	protected void AutoRegisterUsBEvent(EventID eventID, EventDispatcher.UsBEventHandler eventHandler) { }

	// RVA: 0x72C4260 Offset: 0x72C4260 VA: 0x72C4260
	protected void AutoRegisterBtBtEvent(EventID eventID, EventDispatcher.BtBtEventHandler eventHandler) { }

	// RVA: 0x72C4264 Offset: 0x72C4264 VA: 0x72C4264
	protected void AutoRegisterUsUsEvent(EventID eventID, EventDispatcher.UsUsEventHandler eventHandler) { }

	// RVA: 0x72C4268 Offset: 0x72C4268 VA: 0x72C4268
	protected void AutoRegisterUUsEvent(EventID eventID, EventDispatcher.UUsEventHandler eventHandler) { }

	// RVA: 0x72C426C Offset: 0x72C426C VA: 0x72C426C
	protected void AutoRegisterIBtEvent(EventID eventID, EventDispatcher.IBtEventHandler eventHandler) { }

	// RVA: 0x72C4270 Offset: 0x72C4270 VA: 0x72C4270
	protected void AutoRegisterFBtEvent(EventID eventID, EventDispatcher.FBtEventHandler eventHandler) { }

	// RVA: 0x72C4274 Offset: 0x72C4274 VA: 0x72C4274
	protected void AutoRegisterLUlEvent(EventID eventID, EventDispatcher.LUlEventHandler eventHandler) { }

	// RVA: -1 Offset: -1
	protected void AutoRegisterTEvent<T>(EventID eventID, EventDispatcher.TEventHandler<T> eventHandler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CCE70 Offset: 0x79CCE70 VA: 0x79CCE70
	|-UIBaseController.AutoRegisterTEvent<object>
	*/

	// RVA: 0x72C4278 Offset: 0x72C4278 VA: 0x72C4278
	private void UnregisterAllEvent() { }

	// RVA: 0x72C5DB4 Offset: 0x72C5DB4 VA: 0x72C5DB4
	protected void AutoRegisterModel(UIBaseModel model, IUIModelDataChangeObserver observer) { }

	// RVA: 0x72C6094 Offset: 0x72C6094 VA: 0x72C6094
	private void UnregisterAllModel() { }

	// RVA: 0x72C642C Offset: 0x72C642C VA: 0x72C642C Slot: 11
	public virtual bool KillCamRecyleDontDestroy() { }

	// RVA: 0x72C6434 Offset: 0x72C6434 VA: 0x72C6434 Slot: 12
	public virtual bool RecyleDontDestroy() { }

	// RVA: 0x72C643C Offset: 0x72C643C VA: 0x72C643C Slot: 13
	public virtual bool IsSuspendingEnabled() { }

	// RVA: 0x72C6444 Offset: 0x72C6444 VA: 0x72C6444 Slot: 14
	protected virtual void Awake() { }

	// RVA: 0x72C66C4 Offset: 0x72C66C4 VA: 0x72C66C4 Slot: 15
	public void Close() { }

	// RVA: 0x72C7224 Offset: 0x72C7224 VA: 0x72C7224 Slot: 16
	protected virtual void OnSuspend() { }

	// RVA: 0x72C7228 Offset: 0x72C7228 VA: 0x72C7228 Slot: 17
	protected virtual void OnResume() { }

	// RVA: 0x72C722C Offset: 0x72C722C VA: 0x72C722C Slot: 18
	public virtual bool Suspend() { }

	// RVA: 0x72C7530 Offset: 0x72C7530 VA: 0x72C7530 Slot: 19
	public virtual bool Resume() { }

	// RVA: 0x72C775C Offset: 0x72C775C VA: 0x72C775C Slot: 20
	public virtual bool IsSuspended() { }

	// RVA: 0x72C787C Offset: 0x72C787C VA: 0x72C787C
	public void Recyle() { }

	// RVA: 0x72C7B24 Offset: 0x72C7B24 VA: 0x72C7B24
	internal void Destroy() { }

	// RVA: 0x72C7F60 Offset: 0x72C7F60 VA: 0x72C7F60
	internal void UIOpen() { }

	// RVA: 0x72C7F9C Offset: 0x72C7F9C VA: 0x72C7F9C
	internal static bool IsUIGroupAllowed(UInt128 groupFlags, UInt128 activeGroup) { }

	// RVA: 0x72C8230 Offset: 0x72C8230 VA: 0x72C8230
	internal void UIActiveGroupSwitch(UInt128 activeGroup, bool immediate = false) { }

	// RVA: 0x72C8470 Offset: 0x72C8470 VA: 0x72C8470 Slot: 21
	public virtual GameObject GetViewRootObject() { }

	// RVA: 0x72C8478 Offset: 0x72C8478 VA: 0x72C8478
	public Transform GetViewRootTransform() { }

	// RVA: -1 Offset: -1 Slot: 22
	protected virtual T OpenChildControllerWith3DUI<T>(Transform parent, Vector3 localPosition, EUIAnchor anchor = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CD608 Offset: 0x79CD608 VA: 0x79CD608
	|-UIBaseController.OpenChildControllerWith3DUI<object>
	*/

	// RVA: -1 Offset: -1 Slot: 23
	protected virtual T OpenChildController<T>(Transform parent, Vector3 localPosition, EUIAnchor anchor = 0, bool noCache = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CD2FC Offset: 0x79CD2FC VA: 0x79CD2FC
	|-UIBaseController.OpenChildController<object>
	*/

	// RVA: 0x72C849C Offset: 0x72C849C VA: 0x72C849C Slot: 24
	public virtual UIBaseController OpenChildController(Type uiType, Transform parent, Vector3 localPosition, EUIAnchor anchor = 0, bool noCache = false) { }

	// RVA: 0x72C8B0C Offset: 0x72C8B0C VA: 0x72C8B0C
	protected UIBaseScene.AsyncUICreationRequest OpenChildControllerAsync(Type type, Transform parent, Func<bool> valid, Action<UIBaseController> completed, PoolCreationScheduler scheduler) { }

	// RVA: 0x72C6E04 Offset: 0x72C6E04 VA: 0x72C6E04
	private void CancelAsyncChildCreations() { }

	// RVA: 0x72C6EC8 Offset: 0x72C6EC8 VA: 0x72C6EC8
	public void RemoveChild(UIBaseController controller) { }

	// RVA: 0x72C9268 Offset: 0x72C9268 VA: 0x72C9268
	public void AddChild(UIBaseController controller, bool setParent = false) { }

	// RVA: 0x72C9358 Offset: 0x72C9358 VA: 0x72C9358 Slot: 25
	protected virtual void OnChildControllerOpenChildController() { }

	// RVA: 0x72C9424 Offset: 0x72C9424 VA: 0x72C9424
	protected UIBaseView CreateView(Type type) { }

	// RVA: 0x72C968C Offset: 0x72C968C VA: 0x72C968C
	protected UIBaseView CreateView(Type type, Transform viewTransform) { }

	[Obsolete("use CreateView(Type type) instead")]
	// RVA: -1 Offset: -1
	protected T CreateView<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CD194 Offset: 0x79CD194 VA: 0x79CD194
	|-UIBaseController.CreateView<object>
	*/

	// RVA: 0x72C97FC Offset: 0x72C97FC VA: 0x72C97FC
	public void ReInitView() { }

	// RVA: 0x72C983C Offset: 0x72C983C VA: 0x72C983C Slot: 26
	protected virtual void OnUIInit() { }

	// RVA: 0x72C9870 Offset: 0x72C9870 VA: 0x72C9870 Slot: 27
	public virtual void OnUIReInit() { }

	// RVA: 0x72C9874 Offset: 0x72C9874 VA: 0x72C9874 Slot: 28
	protected virtual void OnUIOpen() { }

	// RVA: 0x72C9878 Offset: 0x72C9878 VA: 0x72C9878 Slot: 29
	protected virtual void OnUIOpenAsChild() { }

	// RVA: 0x72C987C Offset: 0x72C987C VA: 0x72C987C Slot: 30
	public virtual void OnRecyle() { }

	// RVA: 0x72C9880 Offset: 0x72C9880 VA: 0x72C9880 Slot: 31
	protected virtual void OnUIClose() { }

	// RVA: 0x72C9884 Offset: 0x72C9884 VA: 0x72C9884 Slot: 32
	protected virtual void OnUIDestory() { }

	// RVA: 0x72C99BC Offset: 0x72C99BC VA: 0x72C99BC Slot: 33
	protected virtual void OnUIDestroy() { }

	// RVA: 0x72C99C0 Offset: 0x72C99C0 VA: 0x72C99C0 Slot: 34
	protected virtual void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x72C99C4 Offset: 0x72C99C4 VA: 0x72C99C4 Slot: 35
	protected virtual void OnVisibilityByPosChanged(bool visibility) { }

	// RVA: 0x72C99CC Offset: 0x72C99CC VA: 0x72C99CC Slot: 36
	protected virtual void OnVisibilityChanged() { }

	// RVA: 0x72C99D0 Offset: 0x72C99D0 VA: 0x72C99D0 Slot: 37
	protected virtual void SetControllerCursorEvent(Action OnShowOrCreate, Action OnHideOrDestory) { }

	// RVA: 0x72C99D4 Offset: 0x72C99D4 VA: 0x72C99D4 Slot: 38
	protected virtual void OnDestroy() { }

	// RVA: 0x72C99D8 Offset: 0x72C99D8 VA: 0x72C99D8 Slot: 39
	public virtual void Show() { }

	// RVA: 0x72C9A2C Offset: 0x72C9A2C VA: 0x72C9A2C Slot: 40
	public virtual void Hide() { }

	// RVA: 0x72C9A80 Offset: 0x72C9A80 VA: 0x72C9A80 Slot: 41
	public void SetVisibility(bool v) { }

	// RVA: 0x72C9AD4 Offset: 0x72C9AD4 VA: 0x72C9AD4
	public void SetNavigationVisibility(bool v) { }

	// RVA: 0x72C9B28 Offset: 0x72C9B28 VA: 0x72C9B28
	public void SetExtraFlagVisibility(bool v) { }

	// RVA: 0x72C9B7C Offset: 0x72C9B7C VA: 0x72C9B7C
	public void SetGamePhaseVisibility(bool v) { }

	// RVA: 0x72C9BD0 Offset: 0x72C9BD0 VA: 0x72C9BD0
	public void SetInTrapVisibility(bool v) { }

	// RVA: 0x72C9C24 Offset: 0x72C9C24 VA: 0x72C9C24
	public void SetSettingVisibility(bool v) { }

	// RVA: 0x72C9C78 Offset: 0x72C9C78 VA: 0x72C9C78
	public void SetRoomSettingVisibility(bool v) { }

	// RVA: 0x72C9CCC Offset: 0x72C9CCC VA: 0x72C9CCC Slot: 42
	public virtual void SetUGCVisibility(bool v) { }

	// RVA: 0x72C9D20 Offset: 0x72C9D20 VA: 0x72C9D20
	public void SetUGCCameraHardCodedVisibility(bool v) { }

	// RVA: 0x72C9D74 Offset: 0x72C9D74 VA: 0x72C9D74
	public void SetSpectatorTargetVisibility(bool v) { }

	// RVA: 0x72C9DC8 Offset: 0x72C9DC8 VA: 0x72C9DC8
	public void SetActiveState(uint flag, bool v) { }

	// RVA: 0x72C9E14 Offset: 0x72C9E14 VA: 0x72C9E14
	public bool GetShowHideState() { }

	// RVA: 0x72C9E34 Offset: 0x72C9E34 VA: 0x72C9E34
	private bool GetActiveState(uint flag) { }

	// RVA: 0x72C9E50 Offset: 0x72C9E50 VA: 0x72C9E50
	public void SwitchGroup(ulong activeGroup) { }

	// RVA: 0x72C9E90 Offset: 0x72C9E90 VA: 0x72C9E90 Slot: 43
	public virtual bool IsVisible() { }

	// RVA: 0x72CA0A8 Offset: 0x72CA0A8 VA: 0x72CA0A8
	public UIBaseController SetUIGroup(UInt128 groupFlags) { }

	// RVA: 0x72CA0DC Offset: 0x72CA0DC VA: 0x72CA0DC
	public UIBaseController.AutoRegisterItem GetAutoRegiserItem(EventID eventID) { }

	// RVA: 0x72CA1C0 Offset: 0x72CA1C0 VA: 0x72CA1C0
	public void ResetVisible() { }

	// RVA: 0x72CA26C Offset: 0x72CA26C VA: 0x72CA26C
	public void MovePanel() { }

	// RVA: 0x72CA330 Offset: 0x72CA330 VA: 0x72CA330
	public void RecoverPanel() { }

	// RVA: 0x72CA3A8 Offset: 0x72CA3A8 VA: 0x72CA3A8 Slot: 44
	protected virtual bool get_DelayRefreshVisibilityOneFrame() { }

	// RVA: 0x72C9920 Offset: 0x72C9920 VA: 0x72C9920
	private void StopDelayedRefreshVisibility() { }

	// RVA: 0x72CA3B0 Offset: 0x72CA3B0 VA: 0x72CA3B0
	private void DelayRefreshVisibility(bool move) { }

	[IteratorStateMachine]
	// RVA: 0x72CA4B4 Offset: 0x72CA4B4 VA: 0x72CA4B4
	private IEnumerator DelayedRefreshVisibilityFCO() { }

	// RVA: 0x72C7ACC Offset: 0x72C7ACC VA: 0x72C7ACC
	private void RefreshVisibilityWithoutDelay(bool move = false) { }

	// RVA: 0x72CA558 Offset: 0x72CA558 VA: 0x72CA558 Slot: 45
	protected virtual void RefreshVisibility(bool move = false) { }

	// RVA: 0x72CA5B8 Offset: 0x72CA5B8 VA: 0x72CA5B8
	private void RefreshVisibilityImmediately(bool move) { }

	// RVA: 0x72CA8FC Offset: 0x72CA8FC VA: 0x72CA8FC
	public void RefreshVisibilityForHide() { }

	// RVA: 0x72CAAF8 Offset: 0x72CAAF8 VA: 0x72CAAF8
	public static void SetGameObjectsActive(bool flag, MonoBehaviour[] monoBehaviours) { }

	// RVA: 0x72CABA4 Offset: 0x72CABA4 VA: 0x72CABA4
	public static void SetGameObjectActive(MonoBehaviour monoBehaviour, bool flag, Action<bool> changed) { }

	// RVA: 0x72C7438 Offset: 0x72C7438 VA: 0x72C7438
	public static void SetGameObjectActive(GameObject go, bool flag, Action<bool> changed) { }

	// RVA: 0x72CACA4 Offset: 0x72CACA4 VA: 0x72CACA4
	public static void SetGameObjectsActive(bool flag, GameObject[] gameObjects) { }

	// RVA: 0x72CADF0 Offset: 0x72CADF0 VA: 0x72CADF0
	public static void SetBehaviorActive(Behaviour go, bool flag, Action<bool> changed) { }

	// RVA: 0x72CAEE8 Offset: 0x72CAEE8 VA: 0x72CAEE8 Slot: 46
	public virtual void BeforeScreenshot() { }

	// RVA: 0x72CB1E8 Offset: 0x72CB1E8 VA: 0x72CB1E8 Slot: 47
	public virtual void AfterScreenshot() { }

	// RVA: 0x72CB4B4 Offset: 0x72CB4B4 VA: 0x72CB4B4 Slot: 48
	public virtual void BeforeSharePreview() { }

	// RVA: 0x72CB4B8 Offset: 0x72CB4B8 VA: 0x72CB4B8 Slot: 49
	public virtual void AfterSharePreview() { }

	// RVA: 0x72CB4BC Offset: 0x72CB4BC VA: 0x72CB4BC Slot: 50
	public virtual void OnShare(bool success, int platform) { }

	// RVA: 0x72CB4C0 Offset: 0x72CB4C0 VA: 0x72CB4C0 Slot: 51
	public virtual void OnSaveSharePhoto(bool success) { }

	// RVA: 0x72CB4C4 Offset: 0x72CB4C4 VA: 0x72CB4C4 Slot: 52
	public virtual void OnCopyShareLink(bool success) { }

	// RVA: 0x72CB4C8 Offset: 0x72CB4C8 VA: 0x72CB4C8 Slot: 53
	protected virtual ResourceID GetResID() { }

	// RVA: 0x72CB544 Offset: 0x72CB544 VA: 0x72CB544 Slot: 54
	protected virtual bool UseInGamePreInstancePoolReturn() { }

	// RVA: 0x72CB54C Offset: 0x72CB54C VA: 0x72CB54C Slot: 55
	protected virtual void OnRecycleUIGameObject() { }

	// RVA: 0x72C6F38 Offset: 0x72C6F38 VA: 0x72C6F38
	private bool NeedReturn2Pool() { }

	// RVA: 0x72C713C Offset: 0x72C713C VA: 0x72C713C
	private void Return2Pool() { }

	// RVA: 0x72CB550 Offset: 0x72CB550 VA: 0x72CB550
	protected void StopCoroutineEx(ref Coroutine co) { }

	// RVA: 0x72CB594 Offset: 0x72CB594 VA: 0x72CB594
	public UIBaseView GetBaseView() { }

	// RVA: 0x72CB59C Offset: 0x72CB59C VA: 0x72CB59C
	public string DoLoc(string key) { }

	// RVA: 0x72CB600 Offset: 0x72CB600 VA: 0x72CB600
	public void CancelDelayCallByGameEngine(ref uint delayCall) { }

	// RVA: 0x72CB680 Offset: 0x72CB680 VA: 0x72CB680
	public void .ctor() { }

	// RVA: 0x72CB6F4 Offset: 0x72CB6F4 VA: 0x72CB6F4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CachedPosScale // TypeDefIndex: 39312
{

	// Fields
	public Vector3 LocalPosition; // 0x10
	public Vector3 Scale; // 0x1C
	public Animator Aimation; // 0x28
	public UIWidget[] m_CachedWidgetList; // 0x30
	public bool Active; // 0x38

	// Properties
	public UIWidget[] CachedWidgetList { get; set; }

	// Methods

	// RVA: 0x72CB750 Offset: 0x72CB750 VA: 0x72CB750
	public void set_CachedWidgetList(UIWidget[] value) { }

	// RVA: 0x72CB758 Offset: 0x72CB758 VA: 0x72CB758
	public UIWidget[] get_CachedWidgetList() { }

	// RVA: 0x72CB760 Offset: 0x72CB760 VA: 0x72CB760
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AutoRegisterItem // TypeDefIndex: 39313
{

	// Fields
	public EventID EventID; // 0x10
	public object Handler; // 0x18
	public Action Unregister; // 0x20

	// Methods

	// RVA: 0x72C4194 Offset: 0x72C4194 VA: 0x72C4194
	public void .ctor(EventID id, object handler) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass116_0 // TypeDefIndex: 39314
{

	// Fields
	public UIBaseController <>4__this; // 0x10
	public Func<bool> valid; // 0x18
	public bool finished; // 0x20
	public UIBaseScene.AsyncUICreationRequest request; // 0x28
	public Action<UIBaseController> completed; // 0x30

	// Methods

	// RVA: 0x72C8E1C Offset: 0x72C8E1C VA: 0x72C8E1C
	public void .ctor() { }

	// RVA: 0x72CB768 Offset: 0x72CB768 VA: 0x72CB768
	internal bool <OpenChildControllerAsync>b__0() { }

	// RVA: 0x72CB860 Offset: 0x72CB860 VA: 0x72CB860
	internal void <OpenChildControllerAsync>b__1(UIBaseController controller) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass158_0 // TypeDefIndex: 39315
{

	// Fields
	public EventID eventID; // 0x10

	// Methods

	// RVA: 0x72CA1B8 Offset: 0x72CA1B8 VA: 0x72CA1B8
	public void .ctor() { }

	// RVA: 0x72CBAFC Offset: 0x72CBAFC VA: 0x72CBAFC
	internal bool <GetAutoRegiserItem>b__0(UIBaseController.AutoRegisterItem item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass92_0<T> // TypeDefIndex: 39316
{

	// Fields
	public EventID eventID; // 0x0
	public EventDispatcher.TEventHandler<T> eventHandler; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3D4D8 Offset: 0x7B3D4D8 VA: 0x7B3D4D8
	|-UIBaseController.<>c__DisplayClass92_0<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <AutoRegisterTEvent>b__0() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B3D4E0 Offset: 0x7B3D4E0 VA: 0x7B3D4E0
	|-UIBaseController.<>c__DisplayClass92_0<object>.<AutoRegisterTEvent>b__0
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayedRefreshVisibilityFCO>d__172 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39317
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x72CA52C Offset: 0x72CA52C VA: 0x72CA52C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x72CBB20 Offset: 0x72CBB20 VA: 0x72CBB20 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x72CBB24 Offset: 0x72CBB24 VA: 0x72CBB24 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x72CBBCC Offset: 0x72CBBCC VA: 0x72CBBCC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x72CBBD4 Offset: 0x72CBBD4 VA: 0x72CBBD4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x72CBC14 Offset: 0x72CBC14 VA: 0x72CBC14 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
