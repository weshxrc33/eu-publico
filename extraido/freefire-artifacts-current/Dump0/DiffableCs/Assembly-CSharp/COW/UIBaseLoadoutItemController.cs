// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBaseLoadoutItemController : UIBaseController // TypeDefIndex: 19840
{

	// Fields
	public UIModelLoadout m_ModelLoadout; // 0xB0
	public UIModelInventory m_ModelInventory; // 0xB8
	public uint LoadoutId; // 0xC0
	public Item PlayCardData; // 0xC8
	public BaseItemInfo LoadOutData; // 0xD0
	public UISprite ItemSprite; // 0xD8
	public UISprite EmptyMaskIcon; // 0xE0
	public GameObject EmptyMaskGameObject; // 0xE8
	public UILabel QuantityLabel; // 0xF0
	public UICountDownLabel PlayCardTime; // 0xF8
	public GameObject PlayCardContainer; // 0x100
	public bool IsV2; // 0x108
	public uint LoadoutV2Id; // 0x10C
	public UISprite LoadoutV2Sprite; // 0x110
	public Transform EquipEffectContainer; // 0x118
	public UISprite LoadoutV2LeftBg; // 0x120
	public UISprite LoadoutV2RightBg; // 0x128
	public UICountDownLabel V2ConutDown; // 0x130
	private GameObject EquipEffect; // 0x138
	private GameObject BgEffect; // 0x140
	protected bool m_NeedEquipEffect; // 0x148

	// Methods

	// RVA: 0x2DCA738 Offset: 0x2DCA738 VA: 0x2DCA738 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DCA8A8 Offset: 0x2DCA8A8 VA: 0x2DCA8A8
	private void ShowEquipEffect() { }

	// RVA: 0x2DCAAF4 Offset: 0x2DCAAF4 VA: 0x2DCAAF4 Slot: 56
	protected virtual void InitView() { }

	// RVA: 0x2DCAB50 Offset: 0x2DCAB50 VA: 0x2DCAB50 Slot: 57
	public virtual void SetData(uint id, bool isV2 = false, uint id2 = 0) { }

	// RVA: 0x2DCABEC Offset: 0x2DCABEC VA: 0x2DCABEC Slot: 58
	public virtual void RefreshUI() { }

	// RVA: 0x2DCB5E0 Offset: 0x2DCB5E0 VA: 0x2DCB5E0 Slot: 59
	protected virtual void OnFinishPlayCard() { }

	// RVA: 0x2DCB6B8 Offset: 0x2DCB6B8 VA: 0x2DCB6B8 Slot: 60
	protected virtual void RefreshStateWithoutPlayCard() { }

	// RVA: 0x2DCB9A0 Offset: 0x2DCB9A0 VA: 0x2DCB9A0 Slot: 61
	protected virtual void SetEmptyState() { }

	// RVA: 0x2DCBBC4 Offset: 0x2DCBBC4 VA: 0x2DCBBC4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2DCBC4C Offset: 0x2DCBC4C VA: 0x2DCBC4C
	private bool <RefreshUI>b__25_0(Item x) { }

	// RVA: 0x2DCBC70 Offset: 0x2DCBC70 VA: 0x2DCBC70
	public void <>iFixBaseProxy_OnUIInit() { }
}
