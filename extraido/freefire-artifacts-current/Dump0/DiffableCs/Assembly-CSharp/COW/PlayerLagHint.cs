// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PlayerLagHint : MonoBehaviour // TypeDefIndex: 18231
{

	// Fields
	public GameObject HintObj; // 0x20
	public MultiBillboard MultiBillboard; // 0x28
	public float MaxScale; // 0x30
	public float KeepScaleDistance; // 0x34
	public float MaxScaleDistance; // 0x38
	public float MaxShowDistance; // 0x3C
	public float Radius; // 0x40
	private Player m_BindPlayer; // 0x48
	private bool m_ShowEffect; // 0x50
	private float m_ShowEffectTime; // 0x54
	private Vector3 m_HintCacheScale; // 0x58
	private GameObject m_Target; // 0x68
	private bool m_KeepEffectWaitLagStateChange; // 0x70
	private BitArrayBoolean m_HintObjIsVisible; // 0x78
	private const uint ISVISIBLE_BINDPLAYERVISIBLE = 1;
	private const uint ISVISIBLE_BINDPLAYERISLAG = 2;

	// Methods

	// RVA: 0x26C0DA4 Offset: 0x26C0DA4 VA: 0x26C0DA4
	private void Start() { }

	// RVA: 0x26C0E90 Offset: 0x26C0E90 VA: 0x26C0E90
	public void BindPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x26C11A0 Offset: 0x26C11A0 VA: 0x26C11A0
	public void BindPlayerVisibleChange(bool visible) { }

	// RVA: 0x26C1218 Offset: 0x26C1218 VA: 0x26C1218
	public void PlayerLagStateChange(bool isLag) { }

	// RVA: 0x26C13F4 Offset: 0x26C13F4 VA: 0x26C13F4
	private void Update() { }

	// RVA: 0x26C12BC Offset: 0x26C12BC VA: 0x26C12BC
	private void DestroyHint() { }

	// RVA: 0x26C1B48 Offset: 0x26C1B48 VA: 0x26C1B48
	private void OnDestroy() { }

	// RVA: 0x26C111C Offset: 0x26C111C VA: 0x26C111C
	private void RefreshHintObjVisible() { }

	// RVA: 0x26C1560 Offset: 0x26C1560 VA: 0x26C1560
	private void BetweenTwoTarget() { }

	// RVA: 0x26C181C Offset: 0x26C181C VA: 0x26C181C
	private void KeepScale() { }

	// RVA: 0x26C1C24 Offset: 0x26C1C24 VA: 0x26C1C24
	public void .ctor() { }
}
