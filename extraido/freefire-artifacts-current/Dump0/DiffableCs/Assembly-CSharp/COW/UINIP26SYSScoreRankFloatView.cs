// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UINIP26SYSScoreRankFloatView : MonoBehaviour // TypeDefIndex: 15229
{

	// Fields
	public GameObject ScoreRank1; // 0x20
	public GameObject ScoreRank2; // 0x28
	public GameObject ScoreRank3; // 0x30
	public UILabel ScoreLabel; // 0x38
	public float Duration; // 0x40
	public float RiseDistance; // 0x44
	private float m_Elapsed; // 0x48
	private bool m_Playing; // 0x4C
	private Vector3 m_Origin; // 0x50
	private readonly List<UIWidget> m_RankWidgets; // 0x60

	// Properties
	public bool IsPlaying { get; }

	// Methods

	// RVA: 0x18E21F4 Offset: 0x18E21F4 VA: 0x18E21F4
	public bool get_IsPlaying() { }

	// RVA: 0x18E224C Offset: 0x18E224C VA: 0x18E224C
	public void Play(Vector3 localPos, int rank, int score, int minDepth) { }

	// RVA: 0x18E27E8 Offset: 0x18E27E8 VA: 0x18E27E8
	public void Stop() { }

	// RVA: 0x18E2A18 Offset: 0x18E2A18 VA: 0x18E2A18
	private void Update() { }

	// RVA: 0x18E2408 Offset: 0x18E2408 VA: 0x18E2408
	private void BindRanks() { }

	// RVA: 0x18E2B60 Offset: 0x18E2B60 VA: 0x18E2B60
	private GameObject FindRank(string rankName) { }

	// RVA: 0x18E2718 Offset: 0x18E2718 VA: 0x18E2718
	private void ApplyRank(int rank, int score, int minDepth) { }

	// RVA: 0x18E2FC4 Offset: 0x18E2FC4 VA: 0x18E2FC4
	private void CacheRankWidgets() { }

	// RVA: 0x18E2E00 Offset: 0x18E2E00 VA: 0x18E2E00
	private void ApplyScore(int score) { }

	// RVA: 0x18E338C Offset: 0x18E338C VA: 0x18E338C
	private void CollectRankWidgets(GameObject rank) { }

	// RVA: 0x18E3194 Offset: 0x18E3194 VA: 0x18E3194
	private void LiftRankDepth(int minDepth) { }

	// RVA: 0x18E2CF8 Offset: 0x18E2CF8 VA: 0x18E2CF8
	private static void SetRankActive(GameObject rank, bool active) { }

	// RVA: 0x18E28B8 Offset: 0x18E28B8 VA: 0x18E28B8
	private void ApplyRankAlpha(float alpha) { }

	// RVA: 0x18E35B4 Offset: 0x18E35B4 VA: 0x18E35B4
	public void .ctor() { }
}
