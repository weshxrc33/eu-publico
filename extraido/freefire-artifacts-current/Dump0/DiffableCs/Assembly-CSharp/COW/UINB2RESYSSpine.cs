// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINB2RESYSSpine // TypeDefIndex: 15115
{

	// Methods

	// RVA: 0x186CA40 Offset: 0x186CA40 VA: 0x186CA40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimpleSpineLoader // TypeDefIndex: 15112
{

	// Fields
	protected SkeletonAnimation m_SkeletonAnimation; // 0x10
	[CompilerGenerated]
	private GameObject <SpineGo>k__BackingField; // 0x18
	[CompilerGenerated]
	private Transform <transform>k__BackingField; // 0x20
	protected bool m_IsAsync; // 0x28
	protected uint m_AsyncResultTicket; // 0x2C
	protected Transform parent; // 0x30
	[CompilerGenerated]
	private bool <IsReady>k__BackingField; // 0x38
	protected bool m_IsLocal; // 0x39
	protected Vector3 m_Position; // 0x3C
	protected ResourceID m_ResID; // 0x48
	protected float m_Delay; // 0x4C
	protected uint m_DelayLoadKey; // 0x50
	protected Action m_LoadOverCallBack; // 0x58
	private string m_CacheAnim; // 0x60
	private string m_CacheAddAnim; // 0x68
	private bool m_Loop; // 0x70

	// Properties
	public GameObject SpineGo { get; set; }
	public Transform transform { get; set; }
	public bool IsReady { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1885EFC Offset: 0x1885EFC VA: 0x1885EFC
	protected void set_SpineGo(GameObject value) { }

	[CompilerGenerated]
	// RVA: 0x1885F04 Offset: 0x1885F04 VA: 0x1885F04
	public GameObject get_SpineGo() { }

	[CompilerGenerated]
	// RVA: 0x1885F0C Offset: 0x1885F0C VA: 0x1885F0C
	protected void set_transform(Transform value) { }

	[CompilerGenerated]
	// RVA: 0x1885F14 Offset: 0x1885F14 VA: 0x1885F14
	public Transform get_transform() { }

	[CompilerGenerated]
	// RVA: 0x1885F1C Offset: 0x1885F1C VA: 0x1885F1C
	protected void set_IsReady(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1885F24 Offset: 0x1885F24 VA: 0x1885F24
	public bool get_IsReady() { }

	// RVA: 0x1885F2C Offset: 0x1885F2C VA: 0x1885F2C
	public void .ctor(bool aSync) { }

	[IDTag(1)]
	// RVA: 0x1885F5C Offset: 0x1885F5C VA: 0x1885F5C
	public void Load(ResourceID resId, Transform parent, Action action) { }

	// RVA: 0x188634C Offset: 0x188634C VA: 0x188634C
	public void SetParent(Transform parent, Vector3 position, bool local) { }

	[IDTag(0)]
	// RVA: 0x1886030 Offset: 0x1886030 VA: 0x1886030
	public void Load(ResourceID resId, float delay, Transform parent, Vector3 position, bool local, Action action) { }

	// RVA: 0x188669C Offset: 0x188669C VA: 0x188669C Slot: 4
	protected virtual void OnEffectGoLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x1886820 Offset: 0x1886820 VA: 0x1886820 Slot: 5
	protected virtual void FindSkeletonAnimation() { }

	// RVA: 0x1886914 Offset: 0x1886914 VA: 0x1886914 Slot: 6
	protected virtual void OnOnEffectGoLoadedCompleteCallback(GameObject go) { }

	// RVA: 0x18864F8 Offset: 0x18864F8 VA: 0x18864F8
	protected void SetDelay(float time) { }

	// RVA: 0x1886DBC Offset: 0x1886DBC VA: 0x1886DBC Slot: 7
	protected virtual void OnDelayLoadCallback() { }

	// RVA: 0x1886C50 Offset: 0x1886C50 VA: 0x1886C50
	public void PlaySkeletonAnimation(string name, bool loop = false) { }

	// RVA: 0x1887030 Offset: 0x1887030 VA: 0x1887030 Slot: 8
	public virtual void Destroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimpleSpineLoader_NB2RESYS : UINB2RESYSSpine.SimpleSpineLoader // TypeDefIndex: 15113
{

	// Fields
	public UINB2RESYSSpineView View; // 0x78

	// Methods

	// RVA: 0x18871D4 Offset: 0x18871D4 VA: 0x18871D4
	public void .ctor(bool aSync) { }

	// RVA: 0x1887204 Offset: 0x1887204 VA: 0x1887204 Slot: 5
	protected override void FindSkeletonAnimation() { }

	// RVA: 0x1887374 Offset: 0x1887374 VA: 0x1887374
	public void <>iFixBaseProxy_FindSkeletonAnimation() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RoleSpineHelper // TypeDefIndex: 15114
{

	// Fields
	[CompilerGenerated]
	private int <SpineID>k__BackingField; // 0x10
	private Transform m_SpineRoot; // 0x18
	private ResourceID m_ResID; // 0x20
	private bool m_Async; // 0x24
	private UINB2RESYSSpine.SimpleSpineLoader_NB2RESYS m_SpineLoader; // 0x28
	public string UIFXAnimClipOnInit; // 0x30
	public string SkeletonAnimClipOnInit; // 0x38
	public bool LoopSkeletonAnimOnInit; // 0x40
	public Nullable<float> ForceSpineAlphaOnInit; // 0x44
	public Action OnLoaded; // 0x50

	// Properties
	public int SpineID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1887378 Offset: 0x1887378 VA: 0x1887378
	public int get_SpineID() { }

	[CompilerGenerated]
	// RVA: 0x1887380 Offset: 0x1887380 VA: 0x1887380
	private void set_SpineID(int value) { }

	// RVA: 0x1887388 Offset: 0x1887388 VA: 0x1887388
	public void .ctor(int spineID, ResourceID resID, Transform spineRoot, bool async) { }

	// RVA: 0x1887550 Offset: 0x1887550 VA: 0x1887550 Slot: 4
	public virtual void Destroy() { }

	// RVA: 0x18875DC Offset: 0x18875DC VA: 0x18875DC
	private void LoadSpine() { }

	[IDTag(0)]
	// RVA: 0x18876C0 Offset: 0x18876C0 VA: 0x18876C0
	private bool PlayAnim(Animation anim, string strAnim) { }

	// RVA: 0x18877F8 Offset: 0x18877F8 VA: 0x18877F8
	public void LoadAndShow() { }

	// RVA: 0x18878D0 Offset: 0x18878D0 VA: 0x18878D0
	private void OnSimpleSpineLoaded() { }

	[IDTag(1)]
	// RVA: 0x1887958 Offset: 0x1887958 VA: 0x1887958
	public void PlayAnim(string uifxAnim, string skeletonAnim, bool loopOnSkeleton, Nullable<float> forceSpineAlpha) { }

	// RVA: 0x1887BD8 Offset: 0x1887BD8 VA: 0x1887BD8
	public bool GetCurSkeletonAnim(out string animName) { }

	// RVA: 0x1887D54 Offset: 0x1887D54 VA: 0x1887D54
	public void SetSkeletonAnim(string animName) { }
}
