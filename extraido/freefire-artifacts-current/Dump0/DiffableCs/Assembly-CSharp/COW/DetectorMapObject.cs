// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DetectorMapObject // TypeDefIndex: 24466
{

	// Fields
	private DetectorMapObjectModel m_Model; // 0x10
	private Transform m_MapContainer; // 0x18
	private Transform m_Detector; // 0x20
	private UISprite m_Point; // 0x28
	private UISprite m_Circle; // 0x30
	private MiniMapVehicleHorse m_CarPoint; // 0x38
	private TweenScale m_CircleTween; // 0x40
	private List<DetectorMapObject.Point> m_Points; // 0x48
	private List<DetectorMapObject.Point> m_CarPoints; // 0x50
	private float m_RangeOnMap; // 0x58
	private float m_Scale; // 0x5C
	private Vector3 m_MapIconScale; // 0x60
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x70
	private int m_LastDetectFrame; // 0x78
	public float m_FadeStartTime; // 0x7C
	public float m_FadeEndTime; // 0x80
	private float m_InitialPointRotAngle; // 0x84
	private bool m_FadeLine; // 0x88

	// Properties
	public bool Stopped { get; }

	// Methods

	// RVA: 0x43CCCC8 Offset: 0x43CCCC8 VA: 0x43CCCC8
	public bool get_Stopped() { }

	// RVA: 0x43CCD48 Offset: 0x43CCD48 VA: 0x43CCD48
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43CCDB0 Offset: 0x43CCDB0 VA: 0x43CCDB0
	internal void OnUIInit(Transform container, DetectorMapObjectModel dectModel, Transform detector, UISprite circle, UISprite point, MiniMapVehicleHorse car, TweenScale tweenScale, float scale, bool fadeLine) { }

	// RVA: 0x43CD2A4 Offset: 0x43CD2A4 VA: 0x43CD2A4
	public void OnUIDestory() { }

	// RVA: 0x43CD694 Offset: 0x43CD694 VA: 0x43CD694
	public void Update(float rotAngles) { }

	// RVA: 0x43CEA14 Offset: 0x43CEA14 VA: 0x43CEA14
	public void UpdateDetectorPointScale(Vector3 mapIconScale) { }

	// RVA: 0x43CE4E0 Offset: 0x43CE4E0 VA: 0x43CE4E0
	private void UpdateFading() { }

	// RVA: 0x43CE3CC Offset: 0x43CE3CC VA: 0x43CE3CC
	private void ShowCircleTween() { }

	// RVA: 0x43CE444 Offset: 0x43CE444 VA: 0x43CE444
	private void HideCircleTween() { }

	// RVA: 0x43CDE6C Offset: 0x43CDE6C VA: 0x43CDE6C
	private void ShowCarPoints(List<Vector3> ps, float angle, MiniMapVehicleHorse sprite, List<DetectorMapObject.Point> points, List<uint> subTypes) { }

	// RVA: 0x43CD980 Offset: 0x43CD980 VA: 0x43CD980
	private void ShowPoints(List<Vector3> ps, float angle, UISprite sprite, List<DetectorMapObject.Point> points) { }

	// RVA: 0x43CF020 Offset: 0x43CF020 VA: 0x43CF020
	private void SetPointShow(DetectorMapObject.Point point, float angle, Vector3 p) { }

	// RVA: 0x43CF368 Offset: 0x43CF368 VA: 0x43CF368
	private void ShowPointInRange(int initialPointsCount, int pointsCount, List<DetectorMapObject.Point> points) { }

	// RVA: 0x43CD34C Offset: 0x43CD34C VA: 0x43CD34C
	private void DestroyPoints() { }

	// RVA: 0x43CECD8 Offset: 0x43CECD8 VA: 0x43CECD8
	private void HidePoints() { }

	// RVA: 0x43CF490 Offset: 0x43CF490 VA: 0x43CF490
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Point // TypeDefIndex: 24465
{

	// Fields
	public UISprite Sprite; // 0x10
	public TweenAlpha TweenAlpha; // 0x18
	public Transform SpriteTrans; // 0x20
	public MiniMapVehicleHorse MiniMapHorse; // 0x28

	// Methods

	// RVA: 0x43CF018 Offset: 0x43CF018 VA: 0x43CF018
	public void .ctor() { }
}
