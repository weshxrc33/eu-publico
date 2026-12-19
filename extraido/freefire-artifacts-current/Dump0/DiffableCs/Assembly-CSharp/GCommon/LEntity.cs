// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class LEntity : PooledClassObject, IEntityTicker, IEntityInfo // TypeDefIndex: 38607
{

	// Fields
	private bool m_LResActive; // 0x20
	public bool NeedUpdate; // 0x21
	public bool NeedStreamerUpdate; // 0x22
	public bool NeedStreamerDynamic; // 0x23
	public bool NeedPVS; // 0x24
	public bool NeedPVSCullParticleSystem; // 0x25
	protected bool m_VisibleHandlerRegistered; // 0x26
	public EntityInfo m_EntityInfo; // 0x28
	private Dictionary<string, ITransformNode> m_cachedTransformNodeDic; // 0x40
	private ITransformNode m_emptyTransformNode; // 0x48
	public bool IsInTrigger; // 0x50
	private GameObject gameobject; // 0x58
	private LTransform lTransform; // 0x60
	private uint m_UniqueID; // 0x68
	protected EEntityProxyType m_ProxyType; // 0x6C

	// Properties
	public virtual bool EnableAsyncLoad { get; }
	public virtual ResourceID LResID { get; }
	protected bool LResActive { get; set; }
	public GameObject gameObject { get; set; }
	public LTransform LTransform { get; }
	public uint UniqueID { get; }

	// Methods

	// RVA: 0x70E25CC Offset: 0x70E25CC VA: 0x70E25CC Slot: 14
	public virtual bool get_EnableAsyncLoad() { }

	// RVA: 0x70E2648 Offset: 0x70E2648 VA: 0x70E2648 Slot: 15
	public virtual ResourceID get_LResID() { }

	// RVA: 0x70E26C4 Offset: 0x70E26C4 VA: 0x70E26C4
	protected bool get_LResActive() { }

	// RVA: 0x70E26CC Offset: 0x70E26CC VA: 0x70E26CC
	protected void set_LResActive(bool value) { }

	// RVA: 0x70E26D4 Offset: 0x70E26D4 VA: 0x70E26D4 Slot: 13
	public EntityInfo GetEntityInfo() { }

	// RVA: 0x70E26E8 Offset: 0x70E26E8 VA: 0x70E26E8 Slot: 16
	public virtual void InitEntityInfo() { }

	// RVA: 0x70E26EC Offset: 0x70E26EC VA: 0x70E26EC
	public GameObject get_gameObject() { }

	// RVA: 0x70E26F4 Offset: 0x70E26F4 VA: 0x70E26F4
	public void set_gameObject(GameObject value) { }

	// RVA: 0x70E26FC Offset: 0x70E26FC VA: 0x70E26FC
	public LTransform get_LTransform() { }

	// RVA: 0x70E2704 Offset: 0x70E2704 VA: 0x70E2704
	public void LoadRes() { }

	// RVA: 0x70E287C Offset: 0x70E287C VA: 0x70E287C
	private void LoadModelCallBack(uint uniqueid, bool success, Object obj) { }

	// RVA: 0x70E2A3C Offset: 0x70E2A3C VA: 0x70E2A3C Slot: 17
	public virtual void RecyleLRes() { }

	// RVA: 0x70E2B9C Offset: 0x70E2B9C VA: 0x70E2B9C Slot: 18
	protected virtual void RefreshLRes(bool recyle = true) { }

	// RVA: 0x70E2CF4 Offset: 0x70E2CF4 VA: 0x70E2CF4 Slot: 19
	protected virtual void OnLoadModel() { }

	// RVA: 0x70E2CF8 Offset: 0x70E2CF8 VA: 0x70E2CF8
	public uint get_UniqueID() { }

	// RVA: 0x70E2D00 Offset: 0x70E2D00 VA: 0x70E2D00
	public void SetNeedStreamerUpdate(bool v) { }

	// RVA: 0x70E2D58 Offset: 0x70E2D58 VA: 0x70E2D58 Slot: 6
	public override void OnRelease() { }

	// RVA: 0x70E2DE8 Offset: 0x70E2DE8 VA: 0x70E2DE8 Slot: 20
	public virtual void Init() { }

	// RVA: 0x70E3020 Offset: 0x70E3020 VA: 0x70E3020
	public void UpdateLActive(bool active) { }

	// RVA: 0x70E2EE0 Offset: 0x70E2EE0 VA: 0x70E2EE0
	public bool CheckActive() { }

	// RVA: 0x70E305C Offset: 0x70E305C VA: 0x70E305C Slot: 21
	protected virtual bool CheckIsInStreamerRange(Vector3 checkPos) { }

	// RVA: 0x70E31A0 Offset: 0x70E31A0 VA: 0x70E31A0 Slot: 22
	public virtual void InitRes() { }

	// RVA: 0x70E31D8 Offset: 0x70E31D8 VA: 0x70E31D8 Slot: 23
	public virtual void Start() { }

	// RVA: 0x70E32A8 Offset: 0x70E32A8 VA: 0x70E32A8 Slot: 24
	public virtual void Destroy() { }

	// RVA: 0x70E3344 Offset: 0x70E3344 VA: 0x70E3344 Slot: 25
	public virtual void Recycle() { }

	// RVA: 0x70E3378 Offset: 0x70E3378 VA: 0x70E3378 Slot: 26
	public virtual void RecycleRes() { }

	// RVA: 0x70E33C8 Offset: 0x70E33C8 VA: 0x70E33C8 Slot: 27
	public virtual void InitComponent() { }

	// RVA: 0x70E3428 Offset: 0x70E3428 VA: 0x70E3428 Slot: 28
	protected virtual bool NeedRecyleLRes() { }

	// RVA: 0x70E3430 Offset: 0x70E3430 VA: 0x70E3430
	protected bool NeedEnableStreamerDynamic() { }

	// RVA: 0x70E3438 Offset: 0x70E3438 VA: 0x70E3438 Slot: 29
	public virtual void RegisterVisibleHandler() { }

	// RVA: 0x70E35A4 Offset: 0x70E35A4 VA: 0x70E35A4 Slot: 30
	public virtual void UnregisterVisibleHandler() { }

	// RVA: 0x70E3718 Offset: 0x70E3718 VA: 0x70E3718 Slot: 31
	public virtual void OnInit() { }

	// RVA: 0x70E371C Offset: 0x70E371C VA: 0x70E371C Slot: 32
	public virtual void OnInitRes() { }

	// RVA: 0x70E3720 Offset: 0x70E3720 VA: 0x70E3720 Slot: 33
	public virtual void OnStart() { }

	// RVA: 0x70E3724 Offset: 0x70E3724 VA: 0x70E3724 Slot: 34
	public virtual void OnDestroy() { }

	// RVA: 0x70E3728 Offset: 0x70E3728 VA: 0x70E3728 Slot: 35
	public virtual void OnRecycle() { }

	// RVA: 0x70E372C Offset: 0x70E372C VA: 0x70E372C Slot: 36
	public virtual void OnRecycleRes() { }

	// RVA: 0x70E3730 Offset: 0x70E3730 VA: 0x70E3730 Slot: 37
	public virtual void OnRecyleLRes() { }

	// RVA: 0x70E374C Offset: 0x70E374C VA: 0x70E374C Slot: 38
	public virtual void OnFixedUpdate(float gameTime, float deltaTime) { }

	// RVA: 0x70E3750 Offset: 0x70E3750 VA: 0x70E3750 Slot: 39
	public virtual void OnUpdate(float gameTime, float deltaTime) { }

	// RVA: 0x70E3754 Offset: 0x70E3754 VA: 0x70E3754 Slot: 40
	public virtual void OnPaused() { }

	// RVA: 0x70E3758 Offset: 0x70E3758 VA: 0x70E3758 Slot: 41
	public virtual void OnResumed() { }

	// RVA: 0x70E375C Offset: 0x70E375C VA: 0x70E375C
	public bool IsAutonomousProxy() { }

	// RVA: 0x70E376C Offset: 0x70E376C VA: 0x70E376C
	public bool IsSimulatedProxy() { }

	// RVA: 0x70E377C Offset: 0x70E377C VA: 0x70E377C
	public void SetAutonomousProxy() { }

	// RVA: 0x70E3784 Offset: 0x70E3784 VA: 0x70E3784
	public void SetSimulatedProxy() { }

	// RVA: 0x70E3790 Offset: 0x70E3790 VA: 0x70E3790
	public float GetMaxBoundsExtent() { }

	// RVA: 0x70E38EC Offset: 0x70E38EC VA: 0x70E38EC Slot: 42
	public virtual ITransformNode GetTransformNode(string name) { }

	// RVA: 0x70E3D30 Offset: 0x70E3D30 VA: 0x70E3D30
	public static Bounds GetMaxBounds(Transform obj, bool needFindDeactive = false) { }

	// RVA: 0x70E3F60 Offset: 0x70E3F60 VA: 0x70E3F60
	public static float GetMaxBoundsExtent(Bounds bounds) { }

	// RVA: 0x70E38C0 Offset: 0x70E38C0 VA: 0x70E38C0
	public static float GetMaxBoundsExtent(Transform obj) { }

	// RVA: 0x70E4018 Offset: 0x70E4018 VA: 0x70E4018 Slot: 43
	public virtual void UpdateVisibleStateByStreamer(Vector3 min, Vector3 max) { }

	// RVA: 0x70E4198 Offset: 0x70E4198 VA: 0x70E4198 Slot: 44
	protected virtual void OnUpdateVisibleStateByStreamer(Vector3 min, Vector3 max) { }

	// RVA: 0x70E426C Offset: 0x70E426C VA: 0x70E426C
	protected bool ForceCallStreamerUpdate() { }

	// RVA: 0x70E4374 Offset: 0x70E4374 VA: 0x70E4374
	protected void SetUniqueId(uint newId) { }

	// RVA: 0x70E437C Offset: 0x70E437C VA: 0x70E437C
	public void .ctor() { }
}
