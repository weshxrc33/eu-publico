// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudGameplayModifierCarouselItemViewData // TypeDefIndex: 16779
{

	// Fields
	public UIHudGameplayModifierCarouselItemViewData.Source ViewDataSource; // 0x10
	public ResourceID ModifierIconResID; // 0x14
	public string ModifierTitleLocKey; // 0x18

	// Methods

	// RVA: 0x1F2DAD0 Offset: 0x1F2DAD0 VA: 0x1F2DAD0
	public void .ctor(CGEGEIMEKKH globalMissionData) { }

	// RVA: 0x1F2DB1C Offset: 0x1F2DB1C VA: 0x1F2DB1C
	public void .ctor(GameplayAffixConfigData affixConfigData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Source // TypeDefIndex: 16778
{

	// Fields
	public int value__; // 0x0
	public const UIHudGameplayModifierCarouselItemViewData.Source None = 0;
	public const UIHudGameplayModifierCarouselItemViewData.Source GlobalMission = 1;
	public const UIHudGameplayModifierCarouselItemViewData.Source GameplayAffix = 2;
}
