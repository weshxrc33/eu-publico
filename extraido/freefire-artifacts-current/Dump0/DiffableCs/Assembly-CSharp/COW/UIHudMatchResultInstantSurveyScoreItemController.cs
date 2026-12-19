// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchResultInstantSurveyScoreItemController : UIBaseController // TypeDefIndex: 17878
{

	// Fields
	private UIHudMatchResultInstantSurveySocreItemView m_View; // 0xB0
	private int m_Score; // 0xB8
	private Action<int> m_OnClickCallback; // 0xC0

	// Properties
	public int Score { get; }

	// Methods

	// RVA: 0x24A79C8 Offset: 0x24A79C8 VA: 0x24A79C8
	public int get_Score() { }

	// RVA: 0x24A8FDC Offset: 0x24A8FDC VA: 0x24A8FDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x24A9090 Offset: 0x24A9090 VA: 0x24A9090 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24A92C4 Offset: 0x24A92C4 VA: 0x24A92C4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x24A70C0 Offset: 0x24A70C0 VA: 0x24A70C0
	public void SetData(int score, Action<int> onClickCallback) { }

	// RVA: 0x24A73F8 Offset: 0x24A73F8 VA: 0x24A73F8
	public void SetSelected(bool selected) { }

	// RVA: 0x24A7F4C Offset: 0x24A7F4C VA: 0x24A7F4C
	public void PlaySelectVFX() { }

	// RVA: 0x24A7A28 Offset: 0x24A7A28 VA: 0x24A7A28
	public void StopSelectVFX() { }

	// RVA: 0x24A961C Offset: 0x24A961C VA: 0x24A961C
	private void OnClickScore() { }

	// RVA: 0x24A9338 Offset: 0x24A9338 VA: 0x24A9338
	private static void PlayVFX(VFXCreateHelper helper) { }

	// RVA: 0x24A9444 Offset: 0x24A9444 VA: 0x24A9444
	private static void StopVFX(VFXCreateHelper helper) { }

	// RVA: 0x24A969C Offset: 0x24A969C VA: 0x24A969C
	public void .ctor() { }

	// RVA: 0x24A9724 Offset: 0x24A9724 VA: 0x24A9724
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24A972C Offset: 0x24A972C VA: 0x24A972C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
