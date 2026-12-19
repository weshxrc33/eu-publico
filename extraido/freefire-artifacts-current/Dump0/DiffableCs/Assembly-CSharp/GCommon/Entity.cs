// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class Entity : MonoBehaviour, IEntityTicker, IEntityInfo // TypeDefIndex: 38788
{

	// Fields
	public static uint sUniqueEntityID; // 0x0
	public bool NeedUpdate; // 0x20
	public bool NeedStreamerUpdate; // 0x21
	public bool UseNeedStreamerDynamic; // 0x22
	public bool NeedStreamerDynamic; // 0x23
	public bool NeedUpdateStreamerOnRegister; // 0x24
	public bool NeedPVS; // 0x25
	public bool NeedPVSCullParticleSystem; // 0x26
	private bool m_VisibleHandlerRegistered; // 0x27
	private bool m_Recycle; // 0x28
	protected EntityInfo m_EntityInfo; // 0x30
	private Dictionary<string, ITransformNode> m_cachedTransformNodeDic; // 0x48
	private ITransformNode m_emptyTransformNode; // 0x50
	private static List<Transform> s_reusedChildrenList; // 0x8
	protected Transform m_CachedTransform; // 0x58
	private uint m_UniqueID; // 0x60
	protected EEntityProxyType m_ProxyType; // 0x64

	// Properties
	public virtual Transform CachedTransform { get; }
	public Vector3 Position { get; set; }
	public Vector3 Forward { get; set; }
	public Vector3 Right { get; set; }
	public Vector3 Up { get; set; }
	public Quaternion Rotation { get; set; }
	public uint UniqueID { get; }

	// Methods

	// RVA: 0x714DE80 Offset: 0x714DE80 VA: 0x714DE80
	private static uint GetUniqueID() { }

	// RVA: 0x714DEE4 Offset: 0x714DEE4 VA: 0x714DEE4 Slot: 9
	public EntityInfo GetEntityInfo() { }

	// RVA: 0x714DEF8 Offset: 0x714DEF8 VA: 0x714DEF8 Slot: 10
	public virtual void InitEntityInfo() { }

	// RVA: 0x714DEFC Offset: 0x714DEFC VA: 0x714DEFC Slot: 11
	public virtual Transform get_CachedTransform() { }

	// RVA: 0x714DFEC Offset: 0x714DFEC VA: 0x714DFEC Slot: 12
	public Vector3 get_Position() { }

	// RVA: 0x714E0F8 Offset: 0x714E0F8 VA: 0x714E0F8
	public void set_Position(Vector3 value) { }

	// RVA: 0x714E1FC Offset: 0x714E1FC VA: 0x714E1FC
	public Vector3 get_Forward() { }

	// RVA: 0x714E308 Offset: 0x714E308 VA: 0x714E308
	public void set_Forward(Vector3 value) { }

	// RVA: 0x714E4A4 Offset: 0x714E4A4 VA: 0x714E4A4
	public Vector3 get_Right() { }

	// RVA: 0x714E5B0 Offset: 0x714E5B0 VA: 0x714E5B0
	public void set_Right(Vector3 value) { }

	// RVA: 0x714E74C Offset: 0x714E74C VA: 0x714E74C
	public Vector3 get_Up() { }

	// RVA: 0x714E858 Offset: 0x714E858 VA: 0x714E858
	public void set_Up(Vector3 value) { }

	// RVA: 0x714E9F4 Offset: 0x714E9F4 VA: 0x714E9F4 Slot: 13
	public Quaternion get_Rotation() { }

	// RVA: 0x714EB00 Offset: 0x714EB00 VA: 0x714EB00
	public void set_Rotation(Quaternion value) { }

	// RVA: 0x714EC0C Offset: 0x714EC0C VA: 0x714EC0C
	public uint get_UniqueID() { }

	// RVA: 0x714EC14 Offset: 0x714EC14 VA: 0x714EC14
	public void SetNeedStreamerUpdate(bool v) { }

	// RVA: 0x714EE24 Offset: 0x714EE24 VA: 0x714EE24
	private void Awake() { }

	// RVA: 0x714EED4 Offset: 0x714EED4 VA: 0x714EED4
	private void Start() { }

	// RVA: 0x714EF90 Offset: 0x714EF90 VA: 0x714EF90
	private void OnDestroy() { }

	// RVA: 0x714F03C Offset: 0x714F03C VA: 0x714F03C Slot: 14
	protected virtual void UpdateVisibleOnRegister() { }

	// RVA: 0x714EC24 Offset: 0x714EC24 VA: 0x714EC24
	public void RegisterVisibleHandler() { }

	// RVA: 0x714ED3C Offset: 0x714ED3C VA: 0x714ED3C
	public void UnregisterVisibleHandler() { }

	// RVA: 0x714F138 Offset: 0x714F138 VA: 0x714F138
	public void RegisterVisibleHandlerEnableStreamerDynamic() { }

	// RVA: 0x714F230 Offset: 0x714F230 VA: 0x714F230
	public void UnregisterVisibleHandlerEnableStreamerDynamic() { }

	// RVA: 0x714F314 Offset: 0x714F314 VA: 0x714F314 Slot: 15
	public virtual void Show() { }

	// RVA: 0x714F334 Offset: 0x714F334 VA: 0x714F334 Slot: 16
	public virtual void Hide() { }

	// RVA: 0x714F354 Offset: 0x714F354 VA: 0x714F354 Slot: 17
	public virtual void ReUse() { }

	// RVA: 0x714F434 Offset: 0x714F434 VA: 0x714F434 Slot: 18
	public virtual bool Recycle() { }

	// RVA: 0x714F50C Offset: 0x714F50C VA: 0x714F50C Slot: 19
	protected virtual void OnAwake() { }

	// RVA: 0x714F510 Offset: 0x714F510 VA: 0x714F510 Slot: 20
	protected virtual void OnStart() { }

	// RVA: 0x714F514 Offset: 0x714F514 VA: 0x714F514 Slot: 21
	public virtual void OnReUse() { }

	// RVA: 0x714F518 Offset: 0x714F518 VA: 0x714F518 Slot: 22
	public virtual void OnRecycle() { }

	// RVA: 0x714F554 Offset: 0x714F554 VA: 0x714F554 Slot: 23
	public virtual void OnRecycleClearData() { }

	// RVA: 0x714F558 Offset: 0x714F558 VA: 0x714F558 Slot: 24
	protected virtual void OnOnDestroy() { }

	// RVA: 0x714F55C Offset: 0x714F55C VA: 0x714F55C Slot: 25
	public virtual void OnFixedUpdate(float gameTime, float deltaTime) { }

	// RVA: 0x714F560 Offset: 0x714F560 VA: 0x714F560 Slot: 26
	public virtual void OnUpdate(float gameTime, float deltaTime) { }

	// RVA: 0x714F564 Offset: 0x714F564 VA: 0x714F564 Slot: 27
	public virtual void OnPaused() { }

	// RVA: 0x714F568 Offset: 0x714F568 VA: 0x714F568 Slot: 28
	public virtual void OnResumed() { }

	// RVA: 0x714F56C Offset: 0x714F56C VA: 0x714F56C
	public bool IsAutonomousProxy() { }

	// RVA: 0x714F57C Offset: 0x714F57C VA: 0x714F57C
	public bool IsSimulatedProxy() { }

	// RVA: 0x714F58C Offset: 0x714F58C VA: 0x714F58C
	public void SetAutonomousProxy() { }

	// RVA: 0x714F594 Offset: 0x714F594 VA: 0x714F594
	public void SetSimulatedProxy() { }

	// RVA: 0x714F5A0 Offset: 0x714F5A0 VA: 0x714F5A0
	public float GetMaxBoundsExtent() { }

	// RVA: 0x714F700 Offset: 0x714F700 VA: 0x714F700 Slot: 29
	public virtual ITransformNode GetTransformNode(string name) { }

	// RVA: 0x714FAB4 Offset: 0x714FAB4 VA: 0x714FAB4
	public static Transform FindTransformByName(GameObject go, string name, bool reverse = false) { }

	// RVA: 0x714FD38 Offset: 0x714FD38 VA: 0x714FD38
	public static Bounds GetMaxBounds(Transform obj, bool needFindDeactive = false) { }

	// RVA: 0x714FF68 Offset: 0x714FF68 VA: 0x714FF68
	public static Bounds GetMaxBoundsUseCustom(Transform obj, bool needFindDeactive = false, CustomBounds[] custombounds) { }

	// RVA: 0x71501E4 Offset: 0x71501E4 VA: 0x71501E4
	public static float GetMaxBoundsExtent(Bounds bounds) { }

	// RVA: 0x714F684 Offset: 0x714F684 VA: 0x714F684
	public static float GetMaxBoundsExtent(Transform obj) { }

	// RVA: 0x715029C Offset: 0x715029C VA: 0x715029C Slot: 30
	protected virtual void UpdateVisibleStateByStreamer(Vector3 min, Vector3 max) { }

	// RVA: 0x71504B8 Offset: 0x71504B8 VA: 0x71504B8 Slot: 31
	protected virtual void OnUpdateVisibleStateByStreamer(Vector3 min, Vector3 max) { }

	// RVA: 0x7150594 Offset: 0x7150594 VA: 0x7150594
	protected void TryClearLocalPlayerTriggerEntityInfo(Collider specificTrigger) { }

	// RVA: 0x7150CF8 Offset: 0x7150CF8 VA: 0x7150CF8
	protected bool ForceCallStreamerUpdate() { }

	// RVA: 0x7150E00 Offset: 0x7150E00 VA: 0x7150E00
	protected void SetUniqueId(uint newId) { }

	// RVA: 0x7150E08 Offset: 0x7150E08 VA: 0x7150E08 Slot: 32
	public virtual void RecycleForInGameReload() { }

	// RVA: 0x7150E0C Offset: 0x7150E0C VA: 0x7150E0C Slot: 33
	public virtual void ResetForInGameReload() { }

	// RVA: 0x7150E10 Offset: 0x7150E10 VA: 0x7150E10
	public void .ctor() { }

	// RVA: 0x7150E18 Offset: 0x7150E18 VA: 0x7150E18
	private static void .cctor() { }
}
