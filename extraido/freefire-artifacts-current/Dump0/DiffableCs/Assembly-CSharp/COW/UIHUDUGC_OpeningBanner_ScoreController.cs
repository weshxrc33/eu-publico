// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_OpeningBanner_ScoreController : UIHUDUGC_InternalHudController // TypeDefIndex: 19642
{

	// Fields
	private UIHUDUGC_OpeningBanner_ScoreView m_View; // 0xC8
	private UIHUDUGC_OpeningBanner_ScoreController.OpeningBanner_Score m_ViewData; // 0xD0
	private uint m_DelayCallID; // 0xD8

	// Methods

	// RVA: 0x2C93C94 Offset: 0x2C93C94 VA: 0x2C93C94
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C93D40 Offset: 0x2C93D40 VA: 0x2C93D40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C93F08 Offset: 0x2C93F08 VA: 0x2C93F08 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C93FC0 Offset: 0x2C93FC0 VA: 0x2C93FC0
	public void SetStateByParams(bool isShow, List<IEMOOOMKOBL> args) { }

	// RVA: 0x2C9418C Offset: 0x2C9418C VA: 0x2C9418C
	private void UpdateView() { }

	// RVA: 0x2C942CC Offset: 0x2C942CC VA: 0x2C942CC Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C94368 Offset: 0x2C94368 VA: 0x2C94368 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C943F8 Offset: 0x2C943F8 VA: 0x2C943F8
	public void .ctor() { }

	// RVA: 0x2C94400 Offset: 0x2C94400 VA: 0x2C94400
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C94408 Offset: 0x2C94408 VA: 0x2C94408
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2C94410 Offset: 0x2C94410 VA: 0x2C94410
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C94418 Offset: 0x2C94418 VA: 0x2C94418
	public void <>iFixBaseProxy_DestroyEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OpeningBanner_Score // TypeDefIndex: 19641
{

	// Fields
	public int ShowTimeMs; // 0x10

	// Methods

	// RVA: 0x2C93F00 Offset: 0x2C93F00 VA: 0x2C93F00
	public void .ctor() { }
}
