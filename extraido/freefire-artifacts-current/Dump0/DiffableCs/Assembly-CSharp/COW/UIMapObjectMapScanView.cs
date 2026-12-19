// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMapObjectMapScanView : MonoBehaviour // TypeDefIndex: 31963
{

	// Fields
	public uint RadarID; // 0x20
	public List<UISprite> Points; // 0x28
	public float BaseSize; // 0x30
	public GameObject MainRoot; // 0x38
	public TweenScale tweenScale; // 0x40
	public TweenAlpha tweenAlpha; // 0x48
	public UIWidget[] widgets; // 0x50
	public ParticleSystem[] particleSystems; // 0x58
	public GameObject LoopRoot; // 0x60
	public GameObject OnceRoot; // 0x68
	public GameObject GroupRoot; // 0x70
	public Color firendColor; // 0x78
	public Color enemyColor; // 0x88
	private UISprite m_Point; // 0x98
	private Transform m_ParentTrans; // 0xA0
	public bool IsShow; // 0xA8
	private HMGPJFPFGNN OwnerId; // 0xB0
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0xC8

	// Methods

	// RVA: 0x5494254 Offset: 0x5494254 VA: 0x5494254
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x54942C4 Offset: 0x54942C4 VA: 0x54942C4
	public void Init(UISprite point, Transform parentTrans) { }

	// RVA: 0x549442C Offset: 0x549442C VA: 0x549442C
	public void UpdatePointsPosition(List<Vector3> PlayerPositions) { }

	// RVA: 0x5494718 Offset: 0x5494718 VA: 0x5494718
	private void HidePoints() { }

	// RVA: 0x54947F8 Offset: 0x54947F8 VA: 0x54947F8
	public void Hide() { }

	// RVA: 0x5494884 Offset: 0x5494884 VA: 0x5494884
	public void RefreshByPlayerID(HMGPJFPFGNN pid, out bool isSameTeam) { }

	// RVA: 0x5494B48 Offset: 0x5494B48 VA: 0x5494B48
	private void SetColor(Color changeColor) { }

	// RVA: 0x5494D0C Offset: 0x5494D0C VA: 0x5494D0C
	public void PlayEffect(float scanSize, float scale, HMGPJFPFGNN pid) { }

	// RVA: 0x549506C Offset: 0x549506C VA: 0x549506C
	public void SwitchObserver(HMGPJFPFGNN pid) { }

	// RVA: 0x549510C Offset: 0x549510C VA: 0x549510C
	private void OnTweenFinish() { }

	// RVA: 0x549518C Offset: 0x549518C VA: 0x549518C
	public void .ctor() { }
}
