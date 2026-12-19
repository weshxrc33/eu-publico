// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMapObjectRadarView : MonoBehaviour // TypeDefIndex: 31964
{

	// Fields
	public uint RadarID; // 0x20
	public List<UISprite> Points; // 0x28
	public UISprite Circle; // 0x30
	public TweenScale CircleTween; // 0x38
	private UISprite m_Point; // 0x40
	private Transform m_ParentTrans; // 0x48
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x50

	// Methods

	// RVA: 0x5495238 Offset: 0x5495238 VA: 0x5495238
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x54952A8 Offset: 0x54952A8 VA: 0x54952A8
	public void Init(UISprite point, Transform parentTrans) { }

	// RVA: 0x549533C Offset: 0x549533C VA: 0x549533C
	public void UpdatePointsPosition(List<Vector3> PlayerPositions, int scanSize, float scale) { }

	// RVA: 0x54956D0 Offset: 0x54956D0 VA: 0x54956D0
	private void HidePoints() { }

	// RVA: 0x54957B8 Offset: 0x54957B8 VA: 0x54957B8
	public void Hide() { }

	// RVA: 0x5495840 Offset: 0x5495840 VA: 0x5495840
	public void .ctor() { }
}
