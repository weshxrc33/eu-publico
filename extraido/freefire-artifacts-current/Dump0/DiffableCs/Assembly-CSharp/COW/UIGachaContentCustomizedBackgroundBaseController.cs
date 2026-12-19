// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIGachaContentCustomizedBackgroundBaseController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20578
{

	// Fields
	public const float END_PREVIEW_PRIVILEGE_DELAY_TIME = 3;
	protected UIGachaContentCustomizedBackgroundView m_View; // 0xB0
	protected UIModelGacha m_ModelGacha; // 0xB8
	protected uint m_GachaID; // 0xC0
	protected bool m_IsNeedDownloadRes; // 0xC4
	protected Dictionary<uint, List<UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX>> m_VFXDict; // 0xC8
	protected EGachaCustomizedBackgroundVFXType m_CurVFXType; // 0xD0
	protected UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX m_CurVFX; // 0xD8
	protected UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX m_PendingVFX; // 0xE0
	protected int m_CurVFXIndex; // 0xE8
	protected Vector3 m_OriginalMaskLabelPosition; // 0xEC

	// Methods

	// RVA: 0x31409FC Offset: 0x31409FC VA: 0x31409FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3140AB0 Offset: 0x3140AB0 VA: 0x3140AB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3140DBC Offset: 0x3140DBC VA: 0x3140DBC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x314128C Offset: 0x314128C VA: 0x314128C Slot: 36
	protected override void OnVisibilityChanged() { }

	//  Slot: 58
	public abstract void SetViewData(uint gachaID = 0);

	//  Slot: 59
	protected abstract void OnMaskBtnClick();

	//  Slot: 60
	protected abstract void OnVFXShow();

	//  Slot: 61
	protected abstract void OnVFXHide();

	// RVA: 0x31413C0 Offset: 0x31413C0 VA: 0x31413C0
	public void SetMaskBtnVisible(bool visible, bool isShowLabel = true) { }

	// RVA: 0x31414C4 Offset: 0x31414C4 VA: 0x31414C4
	public void SetMaskLabelPosition(Vector3 position) { }

	// RVA: 0x314157C Offset: 0x314157C VA: 0x314157C
	public void SetMaskLabelText(string key) { }

	// RVA: 0x3141640 Offset: 0x3141640 VA: 0x3141640
	private void OnGetLoadingCardInitPosition(float x, float y) { }

	// RVA: 0x31416D8 Offset: 0x31416D8 VA: 0x31416D8
	public void ShowPrivilegeMaskView(Nullable<Vector3> labelPosition, bool isLoadingCard = false) { }

	// RVA: 0x3141814 Offset: 0x3141814 VA: 0x3141814
	public void HidePrivilegeMaskView() { }

	// RVA: 0x31418A4 Offset: 0x31418A4 VA: 0x31418A4 Slot: 62
	public virtual void ShowVFX(EGachaCustomizedBackgroundVFXType type, int index = 0, bool forceRefresh = false) { }

	// RVA: 0x3141324 Offset: 0x3141324 VA: 0x3141324
	public void HideVFX() { }

	// RVA: 0x3141D10 Offset: 0x3141D10 VA: 0x3141D10
	public List<ResourceID> GetNeedDownloadResList() { }

	// RVA: 0x31421D4 Offset: 0x31421D4 VA: 0x31421D4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3142260 Offset: 0x3142260 VA: 0x3142260 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3142974 Offset: 0x3142974 VA: 0x3142974
	protected void .ctor() { }

	// RVA: 0x3142A88 Offset: 0x3142A88 VA: 0x3142A88
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3142A90 Offset: 0x3142A90 VA: 0x3142A90
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3142A98 Offset: 0x3142A98 VA: 0x3142A98
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BackgroundVFX // TypeDefIndex: 20576
{

	// Fields
	private UIGachaContentCustomizedBackgroundBaseController.BackgroundVFX.ActiveAgent m_GO; // 0x10
	private PlayableDirector m_PD; // 0x18
	private double m_PDLength; // 0x20
	private uint m_PDFinishDelayCall; // 0x28
	public Action ActionOnShow; // 0x30
	public Action ActionOnFinish; // 0x38
	private ResourceID m_ResID; // 0x40
	[CompilerGenerated]
	private bool <IsDummyVFX>k__BackingField; // 0x44
	private Transform m_Parent; // 0x48
	private bool m_IsAsyncLoad; // 0x50
	private uint m_Ticket; // 0x54
	private bool m_IsPendingInitAfterDownload; // 0x58

	// Properties
	public GameObject GO { get; }
	public ResourceID ResID { get; }
	public bool IsDummyVFX { get; set; }

	// Methods

	// RVA: 0x3142AA0 Offset: 0x3142AA0 VA: 0x3142AA0
	public GameObject get_GO() { }

	// RVA: 0x314217C Offset: 0x314217C VA: 0x314217C
	public ResourceID get_ResID() { }

	[CompilerGenerated]
	// RVA: 0x3142B94 Offset: 0x3142B94 VA: 0x3142B94
	public bool get_IsDummyVFX() { }

	[CompilerGenerated]
	// RVA: 0x3142B9C Offset: 0x3142B9C VA: 0x3142B9C
	private void set_IsDummyVFX(bool value) { }

	// RVA: 0x3142BA4 Offset: 0x3142BA4 VA: 0x3142BA4
	public void .ctor(ResourceID resID, Transform parent, bool isAsyncLoad = false, bool isDelayInit = false) { }

	// RVA: 0x3142F5C Offset: 0x3142F5C VA: 0x3142F5C
	public void .ctor(Transform parent, double length) { }

	// RVA: 0x3142CBC Offset: 0x3142CBC VA: 0x3142CBC
	private void InitGameObject() { }

	// RVA: 0x31430A0 Offset: 0x31430A0 VA: 0x31430A0
	private void InitGameObjectInternal(GameObject go, Transform parent) { }

	// RVA: 0x3141B64 Offset: 0x3141B64 VA: 0x3141B64
	public bool SetActive(bool active) { }

	// RVA: 0x3141CA4 Offset: 0x3141CA4 VA: 0x3141CA4
	public void SetActionAfterGOInit(Action action) { }

	// RVA: 0x31434C0 Offset: 0x31434C0 VA: 0x31434C0
	public void ReplayTimeline(double time = 0) { }

	// RVA: 0x3143728 Offset: 0x3143728 VA: 0x3143728
	public double GetCurTimelineTime() { }

	// RVA: 0x31428F8 Offset: 0x31428F8 VA: 0x31428F8
	public void InitGameObjectAfterDownload() { }

	// RVA: 0x31427A4 Offset: 0x31427A4 VA: 0x31427A4
	public void TryDestroyGameObjectWhenNeedDownloadAgain() { }

	// RVA: 0x3143920 Offset: 0x3143920 VA: 0x3143920
	public void ReleaseGameObject() { }

	// RVA: 0x314108C Offset: 0x314108C VA: 0x314108C
	public void Clear() { }

	[CompilerGenerated]
	// RVA: 0x3143A34 Offset: 0x3143A34 VA: 0x3143A34
	private void <InitGameObject>b__22_0(uint ticket, bool success, Object obj) { }

	[CompilerGenerated]
	// RVA: 0x3143AFC Offset: 0x3143AFC VA: 0x3143AFC
	private void <ReplayTimeline>b__26_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ActiveAgent // TypeDefIndex: 20575
{

	// Fields
	private bool m_IsPendingActive; // 0x10
	public Action ActionAfterGOInit; // 0x18
	private GameObject m_GO; // 0x20

	// Properties
	public bool IsPendingActive { get; }
	public GameObject GO { get; }

	// Methods

	// RVA: 0x314333C Offset: 0x314333C VA: 0x314333C
	public bool get_IsPendingActive() { }

	// RVA: 0x3142B34 Offset: 0x3142B34 VA: 0x3142B34
	public GameObject get_GO() { }

	// RVA: 0x31432CC Offset: 0x31432CC VA: 0x31432CC
	public void InitGameObject(GameObject go) { }

	// RVA: 0x3143394 Offset: 0x3143394 VA: 0x3143394
	public bool SetActive(bool active) { }

	// RVA: 0x3143804 Offset: 0x3143804 VA: 0x3143804
	public void Clear() { }

	// RVA: 0x3142CB4 Offset: 0x3142CB4 VA: 0x3142CB4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 20577
{

	// Fields
	public UIGachaContentCustomizedBackgroundBaseController <>4__this; // 0x10
	public EGachaCustomizedBackgroundVFXType type; // 0x18
	public int index; // 0x1C
	public bool forceRefresh; // 0x20

	// Methods

	// RVA: 0x3141B5C Offset: 0x3141B5C VA: 0x3141B5C
	public void .ctor() { }

	// RVA: 0x3143B18 Offset: 0x3143B18 VA: 0x3143B18
	internal void <ShowVFX>b__0() { }
}
