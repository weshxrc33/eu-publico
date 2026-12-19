// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITeamUpRecommendReasonItemController : UIBaseController // TypeDefIndex: 23578
{

	// Fields
	private UITeamUpRecommendReasonItemView m_View; // 0xB0

	// Methods

	// RVA: 0x4038554 Offset: 0x4038554 VA: 0x4038554
	public static ResourceID GetResourceID() { }

	// RVA: 0x4038600 Offset: 0x4038600 VA: 0x4038600 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x403879C Offset: 0x403879C VA: 0x403879C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4038800 Offset: 0x4038800 VA: 0x4038800
	public void SetViewData(UITeamUpRecommendReasonItemController.TeamUpRecommendReason reason, float value) { }

	// RVA: 0x4038C3C Offset: 0x4038C3C VA: 0x4038C3C
	public void .ctor() { }

	// RVA: 0x4038CC4 Offset: 0x4038CC4 VA: 0x4038CC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4038CCC Offset: 0x4038CCC VA: 0x4038CCC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TeamUpRecommendReason // TypeDefIndex: 23577
{

	// Fields
	public int value__; // 0x0
	public const UITeamUpRecommendReasonItemController.TeamUpRecommendReason None = 0;
	public const UITeamUpRecommendReasonItemController.TeamUpRecommendReason KD = 1;
	public const UITeamUpRecommendReasonItemController.TeamUpRecommendReason HeadShotRate = 2;
	public const UITeamUpRecommendReasonItemController.TeamUpRecommendReason WinRate = 3;
}
