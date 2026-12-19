// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCBigMapAreaItemController : UIBaseController // TypeDefIndex: 23650
{

	// Fields
	private UIUGCParadiseRegionItemView m_View; // 0xB0
	public Action OnAreaAppyClick; // 0xB8
	private uint m_areaID; // 0xC0
	public static float SIZE_MAP_PIXEL_X; // 0x0
	private static Vector4 CurrentMapOffset; // 0x4

	// Properties
	public uint AreaID { get; }
	public UIToggleButton Toggle { get; }
	public static float MIN_OFFSET_X { get; }
	public static float MAX_OFFSET_X { get; }
	public static float MIN_OFFSET_Z { get; }
	public static float MAX_OFFSET_Z { get; }
	public static float SIZE_MAP_X { get; }
	public static float OFFSET_SCALE_RATIO_X { get; }

	// Methods

	// RVA: 0x407266C Offset: 0x407266C VA: 0x407266C
	public uint get_AreaID() { }

	// RVA: 0x4072260 Offset: 0x4072260 VA: 0x4072260
	public UIToggleButton get_Toggle() { }

	// RVA: 0x4072990 Offset: 0x4072990 VA: 0x4072990
	public static ResourceID GetResourceID() { }

	// RVA: 0x4072A3C Offset: 0x4072A3C VA: 0x4072A3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4071F90 Offset: 0x4071F90 VA: 0x4071F90
	public void SetViewData(WorkShopEditAreaConfigData data) { }

	// RVA: 0x40722C8 Offset: 0x40722C8 VA: 0x40722C8
	public void AddButtonSelectAnim() { }

	// RVA: 0x4072E8C Offset: 0x4072E8C VA: 0x4072E8C
	private void OnAreaSelect(UIToggleButton button) { }

	// RVA: 0x4072F68 Offset: 0x4072F68 VA: 0x4072F68
	public static float get_MIN_OFFSET_X() { }

	// RVA: 0x4073014 Offset: 0x4073014 VA: 0x4073014
	public static float get_MAX_OFFSET_X() { }

	// RVA: 0x40730C0 Offset: 0x40730C0 VA: 0x40730C0
	public static float get_MIN_OFFSET_Z() { }

	// RVA: 0x407316C Offset: 0x407316C VA: 0x407316C
	public static float get_MAX_OFFSET_Z() { }

	// RVA: 0x4073218 Offset: 0x4073218 VA: 0x4073218
	public static float get_SIZE_MAP_X() { }

	// RVA: 0x4072DE0 Offset: 0x4072DE0 VA: 0x4072DE0
	public static float get_OFFSET_SCALE_RATIO_X() { }

	// RVA: 0x4072C10 Offset: 0x4072C10 VA: 0x4072C10
	private Vector2 GetRegionMappingPos(Vector3 regionCenter) { }

	// RVA: 0x40732C0 Offset: 0x40732C0 VA: 0x40732C0
	private Vector3 GetMapCenter() { }

	// RVA: 0x40733A8 Offset: 0x40733A8 VA: 0x40733A8
	public void .ctor() { }

	// RVA: 0x4073430 Offset: 0x4073430 VA: 0x4073430
	private static void .cctor() { }

	// RVA: 0x4073480 Offset: 0x4073480 VA: 0x4073480
	public void <>iFixBaseProxy_OnUIInit() { }
}
