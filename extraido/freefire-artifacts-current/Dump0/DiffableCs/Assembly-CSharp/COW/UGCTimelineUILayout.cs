// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCTimelineUILayout : MonoBehaviour // TypeDefIndex: 18620
{

	// Fields
	private int defaultBackHeight; // 0x20
	public int expandBackHeight; // 0x24
	private Vector4 defaultScrollViewSize; // 0x28
	public Vector4 expandScrollViewSize; // 0x38
	private Vector4 defaultPlayHeadViewSide; // 0x48
	public Vector4 expandPlayHeadViewSide; // 0x58
	private int defaultPlayHeadTickLineHeight; // 0x68
	public int expandPlayHeadTickLineHeight; // 0x6C
	private Vector3 defaultScrollViewTrackPos; // 0x70
	public Vector3 expandScrollViewTracPos; // 0x7C
	private Vector3 defaultScrollViewTrackTitlePos; // 0x88
	public Vector3 expandScrollViewTrackTitlePos; // 0x94
	private Vector3 defaultPlayHeadViewTitlePos; // 0xA0
	public Vector3 expandPlayHeadViewTitlePos; // 0xAC
	public Vector3 SidePlayHeadTitlePos; // 0xB8
	private int defaultDragWidgetHeight; // 0xC4
	public int expandDragWidgetHeight; // 0xC8
	private Vector3 defaultNodePos; // 0xCC
	public Vector3 expandNodePos; // 0xD8
	private float scrollViewExpandHalfSize; // 0xE4
	private float scrollPlayHeadViewHalfSize; // 0xE8
	public float TableOffsetY; // 0xEC
	public UIAnchor Node; // 0xF0
	public UISprite Back; // 0xF8
	public UIPanel TrackScrollView; // 0x100
	public UIPanel TitleScrollView; // 0x108
	public UITable TrackTable; // 0x110
	public UITable TitleTable; // 0x118
	public UISprite PlayHeadTickLine; // 0x120
	public UIWidget DragWidget; // 0x128
	public UIPanel PlayHeadView; // 0x130
	public Transform LeftPlayHead; // 0x138
	public Transform RightPlayHead; // 0x140
	private bool m_Expand; // 0x148

	// Properties
	public bool Expand { get; }

	// Methods

	// RVA: 0x2832D50 Offset: 0x2832D50 VA: 0x2832D50
	public bool get_Expand() { }

	// RVA: 0x2832DB0 Offset: 0x2832DB0 VA: 0x2832DB0
	private void Awake() { }

	// RVA: 0x2832F08 Offset: 0x2832F08 VA: 0x2832F08
	private void LateUpdate() { }

	// RVA: 0x2832FE4 Offset: 0x2832FE4 VA: 0x2832FE4
	public void SetExpandTrack(bool expand) { }

	// RVA: 0x28335B4 Offset: 0x28335B4 VA: 0x28335B4
	public void .ctor() { }
}
