// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMapAirLineCurveController : UIBaseController // TypeDefIndex: 18031
{

	// Fields
	private const int MAX_STEP_NUM = 40;
	private const float MAX_TEXTURE_SCALE = 8;
	private UIMapAirLineCurveView m_View; // 0xB0
	private Vector2 m_TexScale; // 0xB8

	// Methods

	// RVA: 0x260498C Offset: 0x260498C VA: 0x260498C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2604B2C Offset: 0x2604B2C VA: 0x2604B2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2604CC4 Offset: 0x2604CC4 VA: 0x2604CC4
	public void InitAirLineParam(UIMapUtil.EMapType mapType, AirtransportParams airline, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x2605238 Offset: 0x2605238 VA: 0x2605238
	public void ShowAircraftAndResidueAirLine() { }

	// RVA: 0x2605338 Offset: 0x2605338 VA: 0x2605338
	public void CloseAircraftAndResidueAirLine() { }

	// RVA: 0x2605438 Offset: 0x2605438 VA: 0x2605438
	public void UpdateResidueAirLine(AirtransportParams airline, float ratio) { }

	// RVA: 0x2605588 Offset: 0x2605588 VA: 0x2605588
	public void RefreshAirLineAlpha(bool isOnBoard) { }

	// RVA: 0x26050F4 Offset: 0x26050F4 VA: 0x26050F4
	public Vector2 GetCurveAirlineMapPositionByRatio(float yParam, float ratio, float length) { }

	// RVA: 0x2605198 Offset: 0x2605198 VA: 0x2605198
	private Vector2 GetCustomAirlineMapPositionByRatio(AirtransportParams airline, float ratio, float scale) { }

	// RVA: 0x26056C8 Offset: 0x26056C8 VA: 0x26056C8
	public void .ctor() { }

	// RVA: 0x260577C Offset: 0x260577C VA: 0x260577C
	public void <>iFixBaseProxy_OnUIInit() { }
}
