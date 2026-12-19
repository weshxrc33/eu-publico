// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMysteryShopLuckyTaskItemController : UIEasyListItemController // TypeDefIndex: 18084
{

	// Fields
	private UIMysteryShopLuckyTaskItemView m_View; // 0xC8
	private UIMysteryShopLuckyTaskItemController.ViewData m_ViewData; // 0xD0
	private Transform[] m_VisualRootChildren; // 0xD8
	private Vector3[] m_VisualRootChildLocalPositions; // 0xE0
	private float m_ScrollOffsetY; // 0xE8

	// Methods

	// RVA: 0x2622FEC Offset: 0x2622FEC VA: 0x2622FEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x26230A0 Offset: 0x26230A0 VA: 0x26230A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x262365C Offset: 0x262365C VA: 0x262365C
	protected void ResetButtonState() { }

	// RVA: 0x26237BC Offset: 0x26237BC VA: 0x26237BC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x26243A4 Offset: 0x26243A4 VA: 0x26243A4
	public uint GetTaskId() { }

	// RVA: 0x2620E2C Offset: 0x2620E2C VA: 0x2620E2C
	public void PlayCompletionSaoguang() { }

	// RVA: 0x26211E4 Offset: 0x26211E4 VA: 0x26211E4
	public Vector3 GetCompletionSaoguangRightPosition() { }

	// RVA: 0x2621538 Offset: 0x2621538 VA: 0x2621538
	public void RefreshCompletionAnimationResult(bool showLimitForIncomplete) { }

	// RVA: 0x26216A4 Offset: 0x26216A4 VA: 0x26216A4
	public void SetInteractionEnabled(bool enabled) { }

	// RVA: 0x2623470 Offset: 0x2623470 VA: 0x2623470
	private void CacheVisualRootChildren() { }

	// RVA: 0x26217D4 Offset: 0x26217D4 VA: 0x26217D4
	public void RefreshTilt(float scrollOffsetY) { }

	// RVA: 0x2624424 Offset: 0x2624424 VA: 0x2624424
	private void ApplyTilt(float tiltAngle, float tiltOffsetScale, float tiltBaseOffsetX, float visibleLocalY) { }

	// RVA: 0x262429C Offset: 0x262429C VA: 0x262429C
	private UIModelMysteryShop.EMysteryShopTaskType GetTaskType(MysteryShopTask taskData) { }

	// RVA: 0x2624318 Offset: 0x2624318 VA: 0x2624318
	private uint GetFirstParam(uint[] paramList) { }

	// RVA: 0x262454C Offset: 0x262454C VA: 0x262454C
	private void OnBtnGoClick() { }

	// RVA: 0x26245E4 Offset: 0x26245E4 VA: 0x26245E4
	private void OnBtnShareClick() { }

	// RVA: 0x2624768 Offset: 0x2624768 VA: 0x2624768
	private void OnBtnHelpClick() { }

	// RVA: 0x262498C Offset: 0x262498C VA: 0x262498C
	private string BuildRecentDiscountActivityHelpText(MysteryShopTask taskData) { }

	// RVA: 0x2624BAC Offset: 0x2624BAC VA: 0x2624BAC
	private void AppendActivityHelpLines(StringBuilder builder, uint[] activityIds, List<TaskExtraParam> extraParams, string activityLocKey) { }

	// RVA: 0x2624DD4 Offset: 0x2624DD4 VA: 0x2624DD4
	private TaskExtraParam FindTaskExtraParam(List<TaskExtraParam> extraParams, uint activityId) { }

	// RVA: 0x2624EFC Offset: 0x2624EFC VA: 0x2624EFC
	private string FormatTaskExtraParamDate(uint timeStamp) { }

	// RVA: 0x2625010 Offset: 0x2625010 VA: 0x2625010
	public void .ctor() { }

	// RVA: 0x2625018 Offset: 0x2625018 VA: 0x2625018
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ViewData // TypeDefIndex: 18083
{

	// Fields
	public MysteryShopTask TaskData; // 0x10
	public bool ReachedLimit; // 0x18
	public bool EnableInteraction; // 0x19
	public float TiltAngle; // 0x1C
	public float TiltOffsetScale; // 0x20
	public float TiltBaseOffsetX; // 0x24
	public Action<MysteryShopTask> OnGo; // 0x28
	public Action<MysteryShopTask> OnShare; // 0x30

	// Methods

	// RVA: 0x2625020 Offset: 0x2625020 VA: 0x2625020
	public void .ctor() { }
}
