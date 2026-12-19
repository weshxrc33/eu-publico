// Dll : Assembly-CSharp.dll
// Namespace: 
public class UGCPrettySprite3DSize : MonoBehaviour // TypeDefIndex: 371
{

	// Fields
	protected Transform m_trans; // 0x20
	public float LockDistance; // 0x28
	public float LogicScale; // 0x2C
	public float AdjustMinDistance; // 0x30
	public float AdjustMaxDistance; // 0x34
	public Transform TrackObject; // 0x38
	public string TrackEntityID; // 0x40
	public Vector3 OffsetPosition; // 0x48
	private float Pixel2Scale; // 0x54
	public float DistanceScalePerMeter; // 0x58
	public UISprite m_sprite; // 0x60
	protected UILabel m_label; // 0x68
	public float m_9SpritePixelSize; // 0x70
	public float m_max9SpriteSize; // 0x74
	public float m_lockSpriteSize; // 0x78
	public bool m_isAlwaysInScreen; // 0x7C
	public bool isUpdateSize; // 0x7D
	private Vector3 m_finalScale; // 0x80
	private float m_distanceToCamera; // 0x8C
	private Vector3 m_curScreenPos; // 0x90
	private float m_finalPixelWidth; // 0x9C
	private float m_finalPixelHeight; // 0xA0
	private Vector3 m_finalScreenPos; // 0xA4
	private Vector3 m_debugViewportPos; // 0xB0
	public float m_alwaysInScreenPadding; // 0xBC

	// Properties
	public bool Is9Sprite { get; }

	// Methods

	// RVA: 0x2AB5F04 Offset: 0x2AB5F04 VA: 0x2AB5F04
	private void Start() { }

	// RVA: 0x2AB5FF4 Offset: 0x2AB5FF4 VA: 0x2AB5FF4
	private void Update() { }

	// RVA: 0x2AB6890 Offset: 0x2AB6890 VA: 0x2AB6890
	public void SetLabel(UILabel label) { }

	// RVA: 0x2AB6898 Offset: 0x2AB6898 VA: 0x2AB6898
	public bool get_Is9Sprite() { }

	// RVA: 0x2AB638C Offset: 0x2AB638C VA: 0x2AB638C
	private void UpdateSize() { }

	// RVA: 0x2AB6970 Offset: 0x2AB6970 VA: 0x2AB6970 Slot: 4
	protected virtual void UpdatePosition() { }

	// RVA: 0x2AB6058 Offset: 0x2AB6058 VA: 0x2AB6058
	private void UpdatePositionIfAlwaysInScreen() { }

	// RVA: 0x2AB6C18 Offset: 0x2AB6C18 VA: 0x2AB6C18
	public void .ctor() { }
}
