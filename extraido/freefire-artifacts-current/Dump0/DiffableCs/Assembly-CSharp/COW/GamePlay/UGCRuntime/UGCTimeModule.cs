// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTimeModule : IUGCModule // TypeDefIndex: 38553
{

	// Fields
	private UGCRuntime ugcRuntime; // 0x10
	private bool m_IsPaused; // 0x18

	// Methods

	// RVA: 0x707A1AC Offset: 0x707A1AC VA: 0x707A1AC Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x707A210 Offset: 0x707A210 VA: 0x707A210 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x707A274 Offset: 0x707A274 VA: 0x707A274 Slot: 6
	public void Destroy() { }

	// RVA: 0x707A2D0 Offset: 0x707A2D0 VA: 0x707A2D0
	public UGCTimeModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x707A348 Offset: 0x707A348 VA: 0x707A348
	public void PauseGame() { }

	// RVA: 0x707A3D4 Offset: 0x707A3D4 VA: 0x707A3D4
	public void ResumeGame() { }

	// RVA: 0x707A460 Offset: 0x707A460 VA: 0x707A460
	public bool IsPaused() { }

	// RVA: 0x707A4C0 Offset: 0x707A4C0 VA: 0x707A4C0
	public void .ctor() { }
}
