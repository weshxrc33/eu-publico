// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMapBossZoneView : MonoBehaviour // TypeDefIndex: 31962
{

	// Fields
	public UICountDownLabel CountDownLabel; // 0x20
	public UISprite StateSprite; // 0x28
	public GameObject TimeCenter; // 0x30
	public Transform VfxNode; // 0x38
	[HideInInspector]
	public GLCAJGACGNL Stage; // 0x40
	private VisualInstanceHolder m_AttackVfxHolder; // 0x48
	private bool m_AttackVfxRequested; // 0x50
	private bool m_IsCountingDown; // 0x51
	private float m_SpawnEndServerTime; // 0x54
	private int m_LastShownSeconds; // 0x58
	private float m_LastDamagedTime; // 0x5C

	// Methods

	// RVA: 0x549310C Offset: 0x549310C VA: 0x549310C
	public void SetIconScale(Vector3 mapIconScale) { }

	// RVA: 0x54932C4 Offset: 0x54932C4 VA: 0x54932C4
	public void StartPrepareCountDown(float spawnEndServerTime) { }

	// RVA: 0x5493458 Offset: 0x5493458 VA: 0x5493458
	public void StopPrepareCountDown() { }

	// RVA: 0x5493848 Offset: 0x5493848 VA: 0x5493848
	private void Update() { }

	// RVA: 0x54935AC Offset: 0x54935AC VA: 0x54935AC
	private void RefreshPrepareCountDown() { }

	// RVA: 0x5493A20 Offset: 0x5493A20 VA: 0x5493A20
	public void SetStateSprite(string spriteName, Color color) { }

	// RVA: 0x5493CBC Offset: 0x5493CBC VA: 0x5493CBC
	public bool CheckPositionInArea(Vector3 worldPosition) { }

	// RVA: 0x5493E58 Offset: 0x5493E58 VA: 0x5493E58
	public void UpdateAttackState(bool inBattle, float hpRatio, bool damagedByNonTeammate, ResourceID vfxResID) { }

	// RVA: 0x5494024 Offset: 0x5494024 VA: 0x5494024
	public void ShowAttackVfx(ResourceID vfxResID) { }

	// RVA: 0x549399C Offset: 0x549399C VA: 0x549399C
	public void HideAttackVfx() { }

	// RVA: 0x54941B8 Offset: 0x54941B8 VA: 0x54941B8
	private void OnDestroy() { }

	// RVA: 0x5494244 Offset: 0x5494244 VA: 0x5494244
	public void .ctor() { }
}
