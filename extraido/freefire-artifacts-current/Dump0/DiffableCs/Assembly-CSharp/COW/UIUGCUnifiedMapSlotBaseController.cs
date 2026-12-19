// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCUnifiedMapSlotBaseController : UIBaseController // TypeDefIndex: 18942
{

	// Fields
	protected SceneEditSlotInfo m_SlotInfo; // 0xB0
	protected UIModelSceneEdit m_Model; // 0xB8
	protected UINavigationUtil.UINavigationFrom m_LogFrom; // 0xC0
	protected string m_LogFromInfo; // 0xC8
	protected EUGCScene m_LogFromScene; // 0xD0
	private List<List<UIUGCUnifiedMapSlotBaseController.MapSlotItem>> m_SlotItems; // 0xD8
	private ERecommendationType m_RecommendationType; // 0xE0
	private UIUGCHotIndicatorController m_HotIndicatorCtrl; // 0xE8
	private bool m_KolInited; // 0xF0
	private float m_KolNameOriginalX; // 0xF4
	private float m_KolNameNoIconX; // 0xF8

	// Methods

	// RVA: 0x2967D34 Offset: 0x2967D34 VA: 0x2967D34
	protected void AddMapSlotItemGroup(UIUGCUnifiedMapSlotBaseController.MapSlotItem[] items) { }

	// RVA: 0x296AE34 Offset: 0x296AE34 VA: 0x296AE34 Slot: 26
	protected sealed override void OnUIInit() { }

	// RVA: 0x296AD3C Offset: 0x296AD3C VA: 0x296AD3C Slot: 56
	protected virtual void OnSlotInit() { }

	// RVA: 0x2969320 Offset: 0x2969320 VA: 0x2969320 Slot: 57
	public virtual void SetSlotInfo(SceneEditSlotInfo slotInfo) { }

	// RVA: 0x2969214 Offset: 0x2969214 VA: 0x2969214 Slot: 58
	public virtual void SetFromInfo(UINavigationUtil.UINavigationFrom from, string fromInfo, EUGCScene scene) { }

	// RVA: 0x2968DA8 Offset: 0x2968DA8 VA: 0x2968DA8
	public void SetRecommendationType(ERecommendationType type) { }

	// RVA: 0x2969D38 Offset: 0x2969D38 VA: 0x2969D38
	protected void ShowHotIndicator(GameObject hotContainer) { }

	// RVA: 0x296AFF0 Offset: 0x296AFF0 VA: 0x296AFF0
	protected bool HotIndicatorNeedShow() { }

	// RVA: 0x296970C Offset: 0x296970C VA: 0x296970C
	protected void ShowKol(UILabel kolAuthorName, UINetworkTexture kolAuthorIcon, GameObject defaultAuthorIcon) { }

	// RVA: 0x296A9D8 Offset: 0x296A9D8 VA: 0x296A9D8
	protected bool PlayTimeNeedShow() { }

	// RVA: 0x296AA60 Offset: 0x296AA60 VA: 0x296AA60
	protected void ShowPlayTime(UILabel timeLabel, bool show) { }

	// RVA: 0x296A5F8 Offset: 0x296A5F8 VA: 0x296A5F8
	protected void ShowSpecialState(GameObject lockState, UILabel lockTxt, UISprite warningIcon, bool show) { }

	// RVA: 0x296A10C Offset: 0x296A10C VA: 0x296A10C
	protected string GetMapName() { }

	// RVA: 0x296A2C4 Offset: 0x296A2C4 VA: 0x296A2C4
	protected string GetMapModeText() { }

	// RVA: 0x296A3A0 Offset: 0x296A3A0 VA: 0x296A3A0
	protected void ModifyLabelItem(string content, UILabel label, int maxWidth, UISprite bg, int padding = 0, string tail = "...") { }

	// RVA: 0x2969F70 Offset: 0x2969F70 VA: 0x2969F70
	protected void SetMapBg(UINetworkTexture cdnSlotIcon, UITexture gameMapBg, UITexture gameBitMap, UITexture gameBitOutlineMap, UISprite iconItemSprite) { }

	// RVA: 0x296B064 Offset: 0x296B064 VA: 0x296B064
	protected void OnMapSlotBtnClick() { }

	// RVA: 0x29694F8 Offset: 0x29694F8 VA: 0x29694F8
	public void .ctor() { }

	// RVA: 0x296B37C Offset: 0x296B37C VA: 0x296B37C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MapSlotItem // TypeDefIndex: 18941
{

	// Fields
	public UIUGCUnifiedMapSlotBaseController.MapSlotItem.NeedShowAction NeedShow; // 0x10
	public Action OnShow; // 0x18
	public Action OnHide; // 0x20

	// Methods

	// RVA: 0x2967D2C Offset: 0x2967D2C VA: 0x2967D2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class NeedShowAction : MulticastDelegate // TypeDefIndex: 18940
{

	// Methods

	// RVA: 0x2967EA8 Offset: 0x2967EA8 VA: 0x2967EA8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x296B404 Offset: 0x296B404 VA: 0x296B404 Slot: 13
	public virtual bool Invoke();

	// RVA: 0x296B418 Offset: 0x296B418 VA: 0x296B418 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x296B470 Offset: 0x296B470 VA: 0x296B470 Slot: 15
	public virtual bool EndInvoke(IAsyncResult result);
}
