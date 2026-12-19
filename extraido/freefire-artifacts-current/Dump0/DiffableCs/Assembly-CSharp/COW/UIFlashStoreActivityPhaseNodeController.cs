// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFlashStoreActivityPhaseNodeController : UIBaseController // TypeDefIndex: 16699
{

	// Fields
	private const int OVERDUE_GROUP_ID = 0;
	private const int PROCEEDING_GROUP_ID = 1;
	private const int LOCKED_GROUP_ID = 2;
	private const float SELECTED_OFFSET_X = 15;
	private const float NOT_SELECTED_OFFSET_X = 0;
	private const int SELECTED_FONT_SIZE = 30;
	private const int NOT_SELECTED_FONT_SIZE = 20;
	private const string DATETIME_DISPLAY_FORMAT = "MM.dd";
	private const string OVERDUE_TIPS_KEY = "T_35_LC_FLASHSTORE_TIMEEXPIRED";
	private const string LOCKED_TIPS_KEY = "T_35_LC_FLASHSTORE_TIMELIMITED";
	private const string FLASH_GEM_SPRITE_NAME = "FF_UI_FlashStore_PurpleDiamond";
	private uint m_FlashStoreActivityID; // 0xAC
	private uint m_ActivityGroupID; // 0xB0
	private UIFlashStoreActivityPhaseNodeController.OnPhaseNodeSelect m_OnPhaseNodeSelect; // 0xB8
	private UIFlashStoreActivityPhaseNodeView m_View; // 0xC0

	// Methods

	// RVA: 0x1EF4298 Offset: 0x1EF4298 VA: 0x1EF4298
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EF4344 Offset: 0x1EF4344 VA: 0x1EF4344 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EF44DC Offset: 0x1EF44DC VA: 0x1EF44DC
	private void AddEventDelegate() { }

	// RVA: 0x1EF46E4 Offset: 0x1EF46E4 VA: 0x1EF46E4
	private void OnActionBtnClick() { }

	// RVA: 0x1EF45E0 Offset: 0x1EF45E0 VA: 0x1EF45E0
	private void SetupDefaultState() { }

	// RVA: 0x1EF4D6C Offset: 0x1EF4D6C VA: 0x1EF4D6C
	private void SetActiveGroup(int group) { }

	// RVA: 0x1EF4E74 Offset: 0x1EF4E74 VA: 0x1EF4E74
	private void RefreshDynamicContent() { }

	// RVA: 0x1EF13C8 Offset: 0x1EF13C8 VA: 0x1EF13C8
	public void SetViewData(uint flashStoreActivityID, uint activityGroupID, UIFlashStoreActivityPhaseNodeController.OnPhaseNodeSelect onPhaseNodeSelect) { }

	// RVA: 0x1EF0654 Offset: 0x1EF0654 VA: 0x1EF0654
	public uint GetActivityGroupID() { }

	// RVA: 0x1EF0720 Offset: 0x1EF0720 VA: 0x1EF0720
	public void SelectPhaseNode(bool select) { }

	// RVA: 0x1EF2B58 Offset: 0x1EF2B58 VA: 0x1EF2B58
	public UIWidget GetWidgetForGuide() { }

	// RVA: 0x1EF51F4 Offset: 0x1EF51F4 VA: 0x1EF51F4
	public void .ctor() { }

	// RVA: 0x1EF527C Offset: 0x1EF527C VA: 0x1EF527C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnPhaseNodeSelect : MulticastDelegate // TypeDefIndex: 16698
{

	// Methods

	// RVA: 0x1EF52F4 Offset: 0x1EF52F4 VA: 0x1EF52F4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1EF5398 Offset: 0x1EF5398 VA: 0x1EF5398 Slot: 13
	public virtual void Invoke(uint activityGroupID);

	// RVA: 0x1EF53AC Offset: 0x1EF53AC VA: 0x1EF53AC Slot: 14
	public virtual IAsyncResult BeginInvoke(uint activityGroupID, AsyncCallback callback, object object);

	// RVA: 0x1EF5468 Offset: 0x1EF5468 VA: 0x1EF5468 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
