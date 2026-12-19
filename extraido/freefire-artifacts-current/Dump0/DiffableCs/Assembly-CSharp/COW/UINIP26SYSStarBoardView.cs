// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public sealed class UINIP26SYSStarBoardView : MonoBehaviour // TypeDefIndex: 15230
{

	// Fields
	public Transform StarsRoot; // 0x20
	public Transform MeteorRoot; // 0x28
	public GameObject DragCatcher; // 0x30
	public UIWidget BoardWidget; // 0x38
	public Transform FloatRoot; // 0x40
	public UINIP26SYSMeteorItemView MeteorItemTemplate; // 0x48
	public UINIP26SYSScoreFloatView WhiteFloatTemplate; // 0x50
	public UINIP26SYSScoreFloatView GoldFloatTemplate; // 0x58
	public UINIP26SYSScoreFloatView RedFloatTemplate; // 0x60
	public UINIP26SYSScoreFloatView MultiplierFloatTemplate; // 0x68
	public UINIP26SYSScoreFloatView LighthouseFloatTemplate; // 0x70
	public UINIP26SYSScoreRankFloatView ScoreRankTemplate; // 0x78
	public float ScoreRankClearance; // 0x80
	private const int StarPrefabCount = 3;
	private const int ScoreFloatKindCount = 5;
	private readonly GameObject[] m_StarPrefabs; // 0x88
	private readonly List<UINIP26SYSStarItemView>[] m_StarPools; // 0x90
	private readonly int[] m_UsedStarCounts; // 0x98
	private readonly UINIP26SYSScoreFloatView[] m_FloatTemplates; // 0xA0
	private readonly List<UINIP26SYSScoreFloatView>[] m_FloatPools; // 0xA8
	private readonly List<UINIP26SYSScoreRankFloatView> m_ScoreRankPool; // 0xB0
	private Transform m_ScoreRankAnchor; // 0xB8
	private UINIP26SYSStarBoardController m_Owner; // 0xC0
	private Transform m_ShotPoint; // 0xC8
	private int m_BoardWidth; // 0xD0
	private int m_BoardHeight; // 0xD4
	private readonly List<UINIP26SYSStarItemView> m_StarViews; // 0xD8
	private readonly List<UINIP26SYSMeteorItemView> m_MeteorItems; // 0xE0

	// Properties
	public IList<UINIP26SYSStarItemView> StarViews { get; }

	// Methods

	// RVA: 0x18E364C Offset: 0x18E364C VA: 0x18E364C
	public bool HasPrefabReferences() { }

	// RVA: 0x18E3910 Offset: 0x18E3910 VA: 0x18E3910
	public bool Initialize() { }

	// RVA: 0x18E4BE8 Offset: 0x18E4BE8 VA: 0x18E4BE8
	internal void SetStarPrefab(UINIP26SYSStarBoardSim.EStarKind kind, GameObject prefab) { }

	// RVA: 0x18E4C7C Offset: 0x18E4C7C VA: 0x18E4C7C
	public IList<UINIP26SYSStarItemView> get_StarViews() { }

	// RVA: 0x18E4CD4 Offset: 0x18E4CD4 VA: 0x18E4CD4
	public void SetOwner(UINIP26SYSStarBoardController owner) { }

	// RVA: 0x18E4D3C Offset: 0x18E4D3C VA: 0x18E4D3C
	public void SetShotPoint(Transform shotPoint) { }

	// RVA: 0x18E4DA4 Offset: 0x18E4DA4 VA: 0x18E4DA4
	public bool TryGetShotPoint(out float x, out float y) { }

	// RVA: 0x18E3FA0 Offset: 0x18E3FA0 VA: 0x18E3FA0
	public void BindNamedChildren() { }

	// RVA: 0x18E5270 Offset: 0x18E5270 VA: 0x18E5270
	public void PrepareForMainStage() { }

	// RVA: 0x18E5384 Offset: 0x18E5384 VA: 0x18E5384
	public void SetCatcherEnabled(bool enabled) { }

	// RVA: 0x18E550C Offset: 0x18E550C VA: 0x18E550C
	public void ApplyBoardSize(int width, int height) { }

	// RVA: 0x18E5618 Offset: 0x18E5618 VA: 0x18E5618
	public float GetMaxStarCollisionRadius() { }

	// RVA: 0x18E59D8 Offset: 0x18E59D8 VA: 0x18E59D8
	public float GetStarCollisionRadius(UINIP26SYSStarBoardSim.EStarKind kind) { }

	// RVA: 0x18E5DD8 Offset: 0x18E5DD8 VA: 0x18E5DD8
	public float GetMeteorCollisionRadius() { }

	// RVA: 0x18E5EA8 Offset: 0x18E5EA8 VA: 0x18E5EA8
	public float GetRedMeteorCollisionRadius() { }

	// RVA: 0x18E5C28 Offset: 0x18E5C28 VA: 0x18E5C28
	public static float ResolveCollisionRadius(UIWidget widget, float fallbackRadius) { }

	// RVA: 0x18E5FF4 Offset: 0x18E5FF4 VA: 0x18E5FF4
	public void RebuildStars() { }

	// RVA: 0x18E6050 Offset: 0x18E6050 VA: 0x18E6050
	public void RebuildStarsFromSim(UINIP26SYSStarBoardSim sim) { }

	// RVA: 0x18E6CC4 Offset: 0x18E6CC4 VA: 0x18E6CC4
	public void HideMeteors() { }

	// RVA: 0x18E6E0C Offset: 0x18E6E0C VA: 0x18E6E0C
	public void SyncMeteors(IList<UINIP26SYSStarBoardSim.MeteorFlight> flights) { }

	// RVA: 0x18E7610 Offset: 0x18E7610 VA: 0x18E7610
	public void HideFlightTrails() { }

	// RVA: 0x18E7668 Offset: 0x18E7668 VA: 0x18E7668
	public void ShowScoreFloat(UINIP26SYSScoreFloatKind kind, string text, float x, float y) { }

	// RVA: 0x18E7ABC Offset: 0x18E7ABC VA: 0x18E7ABC
	public void SetScoreRankAnchor(Transform anchor) { }

	// RVA: 0x18E7B24 Offset: 0x18E7B24 VA: 0x18E7B24
	public void ShowScoreRankFloat(int rank, int score) { }

	// RVA: 0x18E8478 Offset: 0x18E8478 VA: 0x18E8478
	public Vector2 ScreenToBoardLocal(Vector3 screenPos) { }

	// RVA: 0x18E8714 Offset: 0x18E8714 VA: 0x18E8714
	public bool IsPointerOnDragCatcher(Vector3 screenPos) { }

	// RVA: 0x18E890C Offset: 0x18E890C VA: 0x18E890C
	public bool IsInsideDragCatcher(Vector2 boardLocal) { }

	// RVA: 0x18E8B5C Offset: 0x18E8B5C VA: 0x18E8B5C
	public int BoardWidth() { }

	// RVA: 0x18E8C30 Offset: 0x18E8C30 VA: 0x18E8C30
	public int BoardHeight() { }

	// RVA: 0x18E8D04 Offset: 0x18E8D04 VA: 0x18E8D04
	private void Update() { }

	// RVA: 0x18E6538 Offset: 0x18E6538 VA: 0x18E6538
	private void CreateStarItem(GameObject prefab, UINIP26SYSStarBoardSim.EStarKind kind, float x, float y) { }

	// RVA: 0x18E633C Offset: 0x18E633C VA: 0x18E633C
	private void ClearStars() { }

	// RVA: 0x18E454C Offset: 0x18E454C VA: 0x18E454C
	private void ClearStarPrefabs() { }

	// RVA: 0x18E5B9C Offset: 0x18E5B9C VA: 0x18E5B9C
	private GameObject GetStarPrefab(UINIP26SYSStarBoardSim.EStarKind kind) { }

	// RVA: 0x18E493C Offset: 0x18E493C VA: 0x18E493C
	private void EnsureMeteorItemTemplate() { }

	// RVA: 0x18E8D7C Offset: 0x18E8D7C VA: 0x18E8D7C
	private void BindMeteorItemNodes(UINIP26SYSMeteorItemView view) { }

	// RVA: 0x18E7270 Offset: 0x18E7270 VA: 0x18E7270
	private UINIP26SYSMeteorItemView BindMeteorItem(int flightId) { }

	// RVA: 0x18E47E8 Offset: 0x18E47E8 VA: 0x18E47E8
	private void EnsureFloatRoot() { }

	// RVA: 0x18E45E8 Offset: 0x18E45E8 VA: 0x18E45E8
	private void CacheFloatTemplates() { }

	// RVA: 0x18E507C Offset: 0x18E507C VA: 0x18E507C
	private void BindScoreRankTemplate() { }

	// RVA: 0x18E8290 Offset: 0x18E8290 VA: 0x18E8290
	private Vector3 ResolveScoreRankLocalPos() { }

	// RVA: 0x18E7CF4 Offset: 0x18E7CF4 VA: 0x18E7CF4
	private void EnsureScoreRankTemplate() { }

	// RVA: 0x18E7E30 Offset: 0x18E7E30 VA: 0x18E7E30
	private UINIP26SYSScoreRankFloatView RentScoreRank() { }

	// RVA: 0x18E4ED0 Offset: 0x18E4ED0 VA: 0x18E4ED0
	private void BindFloatTemplate(ref UINIP26SYSScoreFloatView template, string childName) { }

	// RVA: 0x18E9178 Offset: 0x18E9178 VA: 0x18E9178
	private void BindFloatTemplateKind(UINIP26SYSScoreFloatKind kind, UINIP26SYSScoreFloatView template) { }

	// RVA: 0x18E7798 Offset: 0x18E7798 VA: 0x18E7798
	private UINIP26SYSScoreFloatView RentFloat(UINIP26SYSScoreFloatKind kind) { }

	// RVA: 0x18E95EC Offset: 0x18E95EC VA: 0x18E95EC
	private UINIP26SYSScoreFloatView CreateFloat(UINIP26SYSScoreFloatKind kind, int index) { }

	// RVA: 0x18E90DC Offset: 0x18E90DC VA: 0x18E90DC
	private void ClearFloatTemplates() { }

	// RVA: 0x18E9360 Offset: 0x18E9360 VA: 0x18E9360
	private void SetFloatTemplate(UINIP26SYSScoreFloatKind kind, UINIP26SYSScoreFloatView template) { }

	// RVA: 0x18E9560 Offset: 0x18E9560 VA: 0x18E9560
	private UINIP26SYSScoreFloatView GetFloatTemplate(UINIP26SYSScoreFloatKind kind) { }

	// RVA: 0x18E9404 Offset: 0x18E9404 VA: 0x18E9404
	private List<UINIP26SYSScoreFloatView> GetOrCreateFloatPool(UINIP26SYSScoreFloatKind kind) { }

	// RVA: 0x18E9A04 Offset: 0x18E9A04 VA: 0x18E9A04
	public void .ctor() { }
}
