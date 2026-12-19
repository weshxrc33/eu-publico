// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[DisallowMultipleComponent]
public class ThunderFlashController : MonoBehaviour // TypeDefIndex: 38729
{

	// Fields
	public List<float> IntervalOptions; // 0x20
	public bool TriggerOnEnable; // 0x28
	public float NodeActiveDuration; // 0x2C
	public float FlashDuration; // 0x30
	public AnimationCurve FlashCurve; // 0x38
	[ColorUsage(true, true)]
	public Color WindowFlashColor; // 0x40
	public string SoundRes; // 0x50
	public bool IsMulti; // 0x58
	private const string c_ProfilerSample = "ThunderFlashController.Update";
	private const uint c_FallbackRandomSeed = 279088342;
	private const uint c_SeedHashFactor = 280066359;
	private const float c_FallbackInterval = 10;
	private const float c_MinInterval = 0.01;
	private uint m_RandomState; // 0x5C
	private bool m_IsFlashing; // 0x60
	private float m_FlashStartTime; // 0x64
	private float m_NextTriggerTime; // 0x68
	private bool m_WindowDriving; // 0x6C
	private ResourceID m_SoundResID; // 0x70
	private bool m_SoundResResolved; // 0x74

	// Methods

	// RVA: 0x7131F38 Offset: 0x7131F38 VA: 0x7131F38
	private void Awake() { }

	// RVA: 0x7132230 Offset: 0x7132230 VA: 0x7132230
	private void OnEnable() { }

	// RVA: 0x71324D8 Offset: 0x71324D8 VA: 0x71324D8
	private void OnDisable() { }

	// RVA: 0x7132528 Offset: 0x7132528 VA: 0x7132528
	private void Update() { }

	// RVA: 0x71326F8 Offset: 0x71326F8 VA: 0x71326F8
	private void BeginFlash(float now) { }

	// RVA: 0x7132BD8 Offset: 0x7132BD8 VA: 0x7132BD8
	private void PlayThunderSound() { }

	// RVA: 0x7132644 Offset: 0x7132644 VA: 0x7132644
	private void UpdateFlashing(float now) { }

	// RVA: 0x7132500 Offset: 0x7132500 VA: 0x7132500
	private void StopFlashImmediately() { }

	// RVA: 0x7132404 Offset: 0x7132404 VA: 0x7132404
	private void ScheduleNextTrigger() { }

	// RVA: 0x7133100 Offset: 0x7133100 VA: 0x7133100
	private float PickInterval() { }

	// RVA: 0x7132734 Offset: 0x7132734 VA: 0x7132734
	private void BeginLightningNodes() { }

	// RVA: 0x7132280 Offset: 0x7132280 VA: 0x7132280
	private void EndLightningNodes() { }

	// RVA: 0x7132A54 Offset: 0x7132A54 VA: 0x7132A54
	private void PlayAnimations() { }

	// RVA: 0x71328B8 Offset: 0x71328B8 VA: 0x71328B8
	private bool BeginWindows() { }

	// RVA: 0x7132F60 Offset: 0x7132F60 VA: 0x7132F60
	private void ApplyWindows(float weight) { }

	// RVA: 0x7132DD4 Offset: 0x7132DD4 VA: 0x7132DD4
	private void RestoreWindows() { }

	// RVA: 0x7131FB4 Offset: 0x7131FB4 VA: 0x7131FB4
	private void InitRandomState() { }

	// RVA: 0x71331B8 Offset: 0x71331B8 VA: 0x71331B8
	private float NextRandom01() { }

	// RVA: 0x7132000 Offset: 0x7132000 VA: 0x7132000
	private static AnimationCurve CreateDefaultFlashCurve() { }

	// RVA: 0x7133490 Offset: 0x7133490 VA: 0x7133490
	public void TriggerImmediately() { }

	// RVA: 0x7133564 Offset: 0x7133564 VA: 0x7133564
	public void .ctor() { }
}
