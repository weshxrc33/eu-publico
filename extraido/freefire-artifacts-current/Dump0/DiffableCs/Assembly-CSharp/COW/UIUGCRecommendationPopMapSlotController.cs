// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCRecommendationPopMapSlotController : UIUGCUnifiedMapSlot1Controller // TypeDefIndex: 18931
{

	// Fields
	public Action<SceneEditSlotInfo> OnClickMap; // 0x130

	// Methods

	// RVA: 0x295AF64 Offset: 0x295AF64 VA: 0x295AF64
	public static ResourceID GetResourceID() { }

	[IDTag(0)]
	// RVA: 0x295B018 Offset: 0x295B018 VA: 0x295B018
	public void SetViewData(UISceneEditRecommendationItemInfo info, ERecommendationType type, uint series_id = 0) { }

	[IDTag(1)]
	// RVA: 0x295B210 Offset: 0x295B210 VA: 0x295B210
	public void SetViewData(WorkshopEditorChoiceInfo info, bool isMain, string fromInfo = "") { }

	// RVA: 0x295B0EC Offset: 0x295B0EC VA: 0x295B0EC
	private void SetFromInfoForRecommendation(ERecommendationType type, uint series_id) { }

	// RVA: 0x295B310 Offset: 0x295B310 VA: 0x295B310
	public void .ctor() { }
}
