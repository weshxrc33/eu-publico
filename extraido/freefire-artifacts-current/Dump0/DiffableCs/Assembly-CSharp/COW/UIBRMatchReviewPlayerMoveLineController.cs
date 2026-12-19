// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewPlayerMoveLineController : UIBaseController // TypeDefIndex: 19911
{

	// Fields
	private UIBRMatchReviewPlayerMoveLineView m_View; // 0xB0
	private List<UIBRMatchReviewPlayerMoveLineController.Waypoint> m_Waypoints; // 0xB8
	private List<UIBRMatchReviewPlayerMoveLineController.Waypoint> m_RenderWaypoints; // 0xC0
	private Color m_Color; // 0xC8
	private bool m_IsTeleport; // 0xD8
	private bool m_IsLocalPlayer; // 0xD9
	private float m_AlphaScale; // 0xDC
	private const float TELEPORT_ALPHA = 0.35;
	private const float COLLINEAR_TOLERANCE = 0.1;
	private const bool ENABLE_SMOOTH_SHORT_CORNER = true;
	private const float SMOOTH_LONG_SEGMENT_MIN_LENGTH = 8;
	private const float SMOOTH_SHORT_SEGMENT_MAX_LENGTH = 2.5;
	private const float SMOOTH_SHARP_ANGLE_DEGREES = 120;
	private const float SMOOTH_REVERSE_SEGMENT_MAX_LENGTH = 9;
	private const float SMOOTH_REVERSE_ANGLE_DEGREES = 170;
	private const float SMOOTH_CURVE_BACK_DISTANCE = 1.5;
	private const int SMOOTH_CURVE_SAMPLE_COUNT = 5;
	private const float FRAME_TINY_SEGMENT_MAX_LENGTH = 0.5;
	private const bool ENABLE_RENDER_WAYPOINT_INTERPOLATION = true;
	private const float RENDER_WAYPOINT_MAX_SEGMENT_LENGTH = 2;
	private const long RENDER_WAYPOINT_MIN_SAMPLE_INTERVAL_MS = 100;
	private const int RENDER_WAYPOINT_MAX_INSERT_COUNT_PER_SEGMENT = 16;
	private const int TEAMMATE_PATH_WIDGET_DEPTH = 1;
	private const int LOCAL_PLAYER_PATH_WIDGET_DEPTH = 2;

	// Properties
	private LineRenderer ActiveLine { get; }
	private UIEffectWidget ActiveEffectWidget { get; }

	// Methods

	// RVA: 0x2E33514 Offset: 0x2E33514 VA: 0x2E33514
	private LineRenderer get_ActiveLine() { }

	// RVA: 0x2E3359C Offset: 0x2E3359C VA: 0x2E3359C
	private UIEffectWidget get_ActiveEffectWidget() { }

	// RVA: 0x2E33710 Offset: 0x2E33710 VA: 0x2E33710
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E337C4 Offset: 0x2E337C4 VA: 0x2E337C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E33A84 Offset: 0x2E33A84 VA: 0x2E33A84 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2E33AE8 Offset: 0x2E33AE8 VA: 0x2E33AE8
	public void BeginBuild(long startMs, Vector2 startPos, Color color, bool isTeleport, bool isLocalPlayer = false) { }

	// RVA: 0x2E33E30 Offset: 0x2E33E30 VA: 0x2E33E30
	private void ApplyPathWidgetDepth() { }

	// RVA: 0x2E33F28 Offset: 0x2E33F28 VA: 0x2E33F28
	public void AddWaypoint(long ms, Vector2 pos) { }

	// RVA: 0x2E341F0 Offset: 0x2E341F0 VA: 0x2E341F0
	private static bool IsCollinear(Vector2 ab, Vector2 bc) { }

	// RVA: 0x2E34424 Offset: 0x2E34424 VA: 0x2E34424
	public void FinishBuild() { }

	// RVA: 0x2E34564 Offset: 0x2E34564 VA: 0x2E34564
	public void SetAlpha(float alphaScale) { }

	// RVA: 0x2E345E8 Offset: 0x2E345E8 VA: 0x2E345E8
	public void SetCurrentMs(long currentMs) { }

	// RVA: 0x2E34D78 Offset: 0x2E34D78 VA: 0x2E34D78
	public bool TryGetCurrentTip(long currentMs, out Vector2 pos, out Vector2 dir) { }

	// RVA: 0x2E349FC Offset: 0x2E349FC VA: 0x2E349FC
	private void ApplyLine(int upToIdx, bool hasExtraTip, Vector2 extraTip) { }

	// RVA: 0x2E34970 Offset: 0x2E34970 VA: 0x2E34970
	private List<UIBRMatchReviewPlayerMoveLineController.Waypoint> GetActiveWaypoints() { }

	// RVA: 0x2E34490 Offset: 0x2E34490 VA: 0x2E34490
	private List<UIBRMatchReviewPlayerMoveLineController.Waypoint> BuildRenderWaypoints(List<UIBRMatchReviewPlayerMoveLineController.Waypoint> source) { }

	// RVA: 0x2E35328 Offset: 0x2E35328 VA: 0x2E35328
	private static List<UIBRMatchReviewPlayerMoveLineController.Waypoint> BuildSmoothShortCornerWaypoints(List<UIBRMatchReviewPlayerMoveLineController.Waypoint> source) { }

	// RVA: 0x2E3558C Offset: 0x2E3558C VA: 0x2E3558C
	private static List<UIBRMatchReviewPlayerMoveLineController.Waypoint> BuildInterpolatedRenderWaypoints(List<UIBRMatchReviewPlayerMoveLineController.Waypoint> source) { }

	// RVA: 0x2E35B2C Offset: 0x2E35B2C VA: 0x2E35B2C
	private static bool TryAppendSmoothShortCorner(List<UIBRMatchReviewPlayerMoveLineController.Waypoint> source, int cornerIdx, List<UIBRMatchReviewPlayerMoveLineController.Waypoint> result, out int consumedEndIdx) { }

	// RVA: 0x2E361C0 Offset: 0x2E361C0 VA: 0x2E361C0
	private static float GetAngleDegrees(Vector2 a, Vector2 b) { }

	// RVA: 0x2E351FC Offset: 0x2E351FC VA: 0x2E351FC
	private static bool ShouldAppendExtraTip(List<UIBRMatchReviewPlayerMoveLineController.Waypoint> waypoints, int upToIdx, bool hasExtraTip, Vector2 extraTip) { }

	// RVA: 0x2E360A0 Offset: 0x2E360A0 VA: 0x2E360A0
	private static long LerpMs(long startMs, long endMs, float t) { }

	// RVA: 0x2E3635C Offset: 0x2E3635C VA: 0x2E3635C
	private static Vector2 CubicBezier(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t) { }

	// RVA: 0x2E36480 Offset: 0x2E36480 VA: 0x2E36480
	public void .ctor() { }

	// RVA: 0x2E36518 Offset: 0x2E36518 VA: 0x2E36518
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E36520 Offset: 0x2E36520 VA: 0x2E36520
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Waypoint // TypeDefIndex: 19910
{

	// Fields
	public long ms; // 0x10
	public Vector2 pos; // 0x18

	// Methods

	// RVA: 0x2E33E28 Offset: 0x2E33E28 VA: 0x2E33E28
	public void .ctor() { }
}
