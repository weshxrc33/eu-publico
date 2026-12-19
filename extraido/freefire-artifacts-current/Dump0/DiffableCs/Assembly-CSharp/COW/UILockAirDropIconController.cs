// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILockAirDropIconController : MonoBehaviour // TypeDefIndex: 22624
{

	// Fields
	public UISprite StateBg; // 0x20
	public UISprite Progress; // 0x28
	public GameObject StateIcon; // 0x30
	public GameObject StateIcon02; // 0x38
	public GameObject StateIcon03; // 0x40
	public GameObject TimeIcon; // 0x48
	public GameObject ProgressPanel; // 0x50
	public GameObject FightGB; // 0x58
	public GameObject Arrow; // 0x60
	public Vector2 WorldPos; // 0x68
	private LockAirDropIcon m_Icon; // 0x70
	private uint m_InteractTime; // 0x78
	private GKECLCBKHEJ m_Type; // 0x7C
	private string m_iconSpriteName; // 0x80
	private uint m_ObjectID; // 0x88
	private VisualInstanceHolder m_LotusLampOpenVfx; // 0x90
	private VisualInstanceHolder m_DiffusionVfx; // 0x98
	private bool m_IsSignalFlare; // 0xA0
	private UIWidget[] m_EdgeWidgets; // 0xA8
	private bool m_EdgeDepthRaised; // 0xB0

	// Methods

	// RVA: 0x3BCEDBC Offset: 0x3BCEDBC VA: 0x3BCEDBC
	private void Awake() { }

	// RVA: 0x3BCEED0 Offset: 0x3BCEED0 VA: 0x3BCEED0
	private void OnDestroy() { }

	// RVA: 0x3BCF0B4 Offset: 0x3BCF0B4 VA: 0x3BCF0B4
	public void Init(GKECLCBKHEJ type, uint interact, Vector3 worldPos, uint levelObjectID, uint specialAirDropID = 0, bool isSignalFlare = false) { }

	// RVA: 0x3BCF87C Offset: 0x3BCF87C VA: 0x3BCF87C
	private bool CheckIconCreate() { }

	// RVA: 0x3BCFEB0 Offset: 0x3BCFEB0 VA: 0x3BCFEB0
	public void Recyle() { }

	// RVA: 0x3BD0808 Offset: 0x3BD0808 VA: 0x3BD0808
	public void PlayDiffusionVfx() { }

	// RVA: 0x3BCF038 Offset: 0x3BCF038 VA: 0x3BCF038
	private void ReleaseDiffusionVfx() { }

	// RVA: 0x3BD0A58 Offset: 0x3BD0A58 VA: 0x3BD0A58
	public void SetState(InteractiveState state) { }

	// RVA: 0x3BD127C Offset: 0x3BD127C VA: 0x3BD127C
	public void SetStep(int step) { }

	// RVA: 0x3BD18D4 Offset: 0x3BD18D4 VA: 0x3BD18D4
	public void SetTime(int time) { }

	// RVA: 0x3BD1B38 Offset: 0x3BD1B38 VA: 0x3BD1B38
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x3BD1C34 Offset: 0x3BD1C34 VA: 0x3BD1C34
	public uint GetObjectID() { }

	// RVA: 0x3BD09E0 Offset: 0x3BD09E0 VA: 0x3BD09E0
	public bool IsPreLandingLockAirDrop() { }

	// RVA: 0x3BCF56C Offset: 0x3BCF56C VA: 0x3BCF56C
	public void SetArrowRotation(bool show, Quaternion rotation) { }

	// RVA: 0x3BD1C8C Offset: 0x3BD1C8C VA: 0x3BD1C8C
	public void SetEdgeDepth(bool onEdge) { }

	// RVA: 0x3BD1E2C Offset: 0x3BD1E2C VA: 0x3BD1E2C
	private void InTriggerAllIsEnemyChanged(uint objectId, uint boolValue) { }

	// RVA: 0x3BD1FA4 Offset: 0x3BD1FA4 VA: 0x3BD1FA4
	public void ShowDiwaliLotusLampOpenEffect(bool b) { }

	// RVA: 0x3BD2130 Offset: 0x3BD2130 VA: 0x3BD2130
	public GKECLCBKHEJ GetAirDropType() { }

	// RVA: 0x3BD2188 Offset: 0x3BD2188 VA: 0x3BD2188
	public void .ctor() { }
}
