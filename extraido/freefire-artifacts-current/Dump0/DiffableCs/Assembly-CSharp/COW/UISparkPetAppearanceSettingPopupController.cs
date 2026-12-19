// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISparkPetAppearanceSettingPopupController : UIPopupWindowController // TypeDefIndex: 19162
{

	// Fields
	private UISparkPetAppearanceSettingPopupView m_View; // 0xF0
	private ESparkPetTemper m_SparkPetTemper; // 0xF8
	private ESparkPetStage m_SparkPetStage; // 0xFC
	private UIModelSparkPet m_ModelSparkPet; // 0x100
	private UIButton[] temperButtonArray; // 0x108
	private GameObject[] temperSelectArray; // 0x110
	private ESparkPetTemper[] sparkPetTempers; // 0x118
	private UIButton[] stageButtonArray; // 0x120
	private GameObject[] stageSelectArray; // 0x128
	private UISprite[] stageSpriteArray; // 0x130
	private ESparkPetStage[] sparkPetStages; // 0x138
	private UISparkPetAvatar[] m_SelfSparkPetAvatars; // 0x140
	private List<SparkColorWheelDesc> m_SparkColorWheelDescs; // 0x148
	private UISparkPetDyeColorBtnController[] dyeColorBtnControllers; // 0x150
	private uint m_SelectedColorID; // 0x158
	private uint m_AsyncCreateSparkPetTicket; // 0x15C
	private bool m_IsCoveredByPopupWnd; // 0x160
	private const int DyeColorButtonCount = 12;
	private const float DyeColorButtonAngleDegree = 30;
	private const float DyeColorButtonAngleStartOffset = 60;
	private const float s_OutsideScale = 1.1;

	// Methods

	// RVA: 0x2A65038 Offset: 0x2A65038 VA: 0x2A65038
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A650EC Offset: 0x2A650EC VA: 0x2A650EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A66768 Offset: 0x2A66768 VA: 0x2A66768 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2A66BAC Offset: 0x2A66BAC VA: 0x2A66BAC
	private void OnSparkPetCreated(uint ticket, UISparkPetAvatar sparkPetAvatar, uint sparkAvatarType) { }

	// RVA: 0x2A668A8 Offset: 0x2A668A8 VA: 0x2A668A8
	private void CleanupSparkPetAvatar() { }

	// RVA: 0x2A65E3C Offset: 0x2A65E3C VA: 0x2A65E3C
	private void InitToggleGroup() { }

	// RVA: 0x2A6703C Offset: 0x2A6703C VA: 0x2A6703C
	private void OnAppearanceToggleSelected(UIToggleButton selectedButton) { }

	// RVA: 0x2A66050 Offset: 0x2A66050 VA: 0x2A66050
	private void InitDyeColorButtons() { }

	// RVA: 0x2A67248 Offset: 0x2A67248 VA: 0x2A67248
	private void CreateDyeColorButton(int controllerIndex, int colorDescIndex, Transform parent, bool isOutside) { }

	// RVA: 0x2A6754C Offset: 0x2A6754C VA: 0x2A6754C
	private void LayoutDyeColorButtons(int insideCount, int outsideCount) { }

	// RVA: 0x2A679C4 Offset: 0x2A679C4 VA: 0x2A679C4
	private void LayoutDyeColorButtonRing(Transform ringTransform, int startIndex, int count) { }

	// RVA: 0x2A67E14 Offset: 0x2A67E14 VA: 0x2A67E14
	private void OnDyeColorClick(uint colorID) { }

	// RVA: 0x2A67618 Offset: 0x2A67618 VA: 0x2A67618
	private void RefreshDyeColorButtons() { }

	// RVA: 0x2A68010 Offset: 0x2A68010 VA: 0x2A68010
	private void RefreshDyeIconColor(string colorStr) { }

	// RVA: 0x2A67ED8 Offset: 0x2A67ED8 VA: 0x2A67ED8
	private void ApplyDyeColorToPreviewAvatars() { }

	// RVA: 0x2A6814C Offset: 0x2A6814C VA: 0x2A6814C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2A68280 Offset: 0x2A68280 VA: 0x2A68280 Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x2A682EC Offset: 0x2A682EC VA: 0x2A682EC
	private void RefreshSparkPetAvatarVisibilityByPopup() { }

	// RVA: 0x2A68388 Offset: 0x2A68388 VA: 0x2A68388
	private void HideAllSparkPetAvatars() { }

	// RVA: 0x2A6626C Offset: 0x2A6626C VA: 0x2A6626C
	public void InitUI() { }

	// RVA: 0x2A68948 Offset: 0x2A68948 VA: 0x2A68948
	private void OnBackButtonClick() { }

	// RVA: 0x2A689AC Offset: 0x2A689AC VA: 0x2A689AC
	private void OnTemper2Click() { }

	// RVA: 0x2A68A9C Offset: 0x2A68A9C VA: 0x2A68A9C
	private void OnTemper1Click() { }

	// RVA: 0x2A68B8C Offset: 0x2A68B8C VA: 0x2A68B8C
	private void OnTemper3Click() { }

	// RVA: 0x2A68C7C Offset: 0x2A68C7C VA: 0x2A68C7C
	private void OnTemperInfoClick() { }

	// RVA: 0x2A68DEC Offset: 0x2A68DEC VA: 0x2A68DEC
	private void ShowAvatarByStage(ESparkPetStage stage) { }

	// RVA: 0x2A6903C Offset: 0x2A6903C VA: 0x2A6903C
	private void HideAvatarByStage(ESparkPetStage stage) { }

	// RVA: 0x2A691A8 Offset: 0x2A691A8 VA: 0x2A691A8
	private void OnStage1Click() { }

	// RVA: 0x2A693A8 Offset: 0x2A693A8 VA: 0x2A693A8
	private void OnStage2Click() { }

	// RVA: 0x2A694BC Offset: 0x2A694BC VA: 0x2A694BC
	private void OnStage3Click() { }

	// RVA: 0x2A6920C Offset: 0x2A6920C VA: 0x2A6920C
	private void ApplyAppearanceStage(ESparkPetStage stage) { }

	// RVA: 0x2A684FC Offset: 0x2A684FC VA: 0x2A684FC
	private void RefreshInfo() { }

	// RVA: 0x2A696FC Offset: 0x2A696FC VA: 0x2A696FC
	public void .ctor() { }

	// RVA: 0x2A69880 Offset: 0x2A69880 VA: 0x2A69880
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A69888 Offset: 0x2A69888 VA: 0x2A69888
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2A69890 Offset: 0x2A69890 VA: 0x2A69890
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2A69898 Offset: 0x2A69898 VA: 0x2A69898
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}
