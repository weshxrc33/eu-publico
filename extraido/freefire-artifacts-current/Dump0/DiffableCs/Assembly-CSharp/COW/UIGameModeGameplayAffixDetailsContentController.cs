// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGameModeGameplayAffixDetailsContentController : UIBaseController, IDynamicLayoutDetailTipsContent // TypeDefIndex: 16766
{

	// Fields
	private static ResourceID m_ResourceID; // 0x0
	private const int m_DisplayedDropdownItemCountLimit = 4;
	private const int m_DropdownItemPaddingY = 5;
	private const int m_DragRegionPaddingY = 2;
	private UIGameModeGameplayAffixDetailsContentView m_View; // 0xB0
	private readonly List<UIGameModeGameplayAffixDetailsDropdownItemController> m_DropdownItems; // 0xB8

	// Methods

	// RVA: 0x1F27A40 Offset: 0x1F27A40 VA: 0x1F27A40
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F27AC8 Offset: 0x1F27AC8 VA: 0x1F27AC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F27CFC Offset: 0x1F27CFC VA: 0x1F27CFC Slot: 56
	public void PopulateContent(object viewData) { }

	// RVA: 0x1F28598 Offset: 0x1F28598 VA: 0x1F28598 Slot: 57
	public void RebuildLayout() { }

	// RVA: 0x1F27C58 Offset: 0x1F27C58 VA: 0x1F27C58
	private void SetupDefaultContent() { }

	// RVA: 0x1F27FC4 Offset: 0x1F27FC4 VA: 0x1F27FC4
	private void SetTimeRangeLabel(GameplayAffixEventData gameplayAffixEventData) { }

	// RVA: 0x1F2810C Offset: 0x1F2810C VA: 0x1F2810C
	private void PopulateDetailsTable(GameplayAffixEventData gameplayAffixEventData) { }

	// RVA: 0x1F28B70 Offset: 0x1F28B70 VA: 0x1F28B70
	public void .ctor() { }

	// RVA: 0x1F28C28 Offset: 0x1F28C28 VA: 0x1F28C28
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InstantiationContext : IDisposable // TypeDefIndex: 16765
{

	// Methods

	// RVA: 0x1F28C30 Offset: 0x1F28C30 VA: 0x1F28C30
	public void .ctor(ResourceID resID) { }

	// RVA: 0x1F28C9C Offset: 0x1F28C9C VA: 0x1F28C9C Slot: 4
	public void Dispose() { }
}
