// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMedkitItem : MonoBehaviour // TypeDefIndex: 24451
{

	// Fields
	public UISprite ItemNormalBG; // 0x20
	public UISprite ItemSelectBG; // 0x28
	public UISprite ItemTxtBG; // 0x30
	public UILabel ItemTxt; // 0x38
	public UISprite ItemDisable; // 0x40
	public float StartAngle1; // 0x48
	public float EndAngle1; // 0x4C
	public float StartAngle2; // 0x50
	public float EndAngle2; // 0x54
	private Color m_SelectedColor; // 0x58
	private Color m_EmptyColor; // 0x68
	private CureGearSettingData m_ConfigData; // 0x78
	private MedkitRouletteEnum m_CurState; // 0x80
	private bool m_IsSelect; // 0x84
	private int m_CurCount; // 0x88

	// Methods

	// RVA: 0x43BEEF0 Offset: 0x43BEEF0 VA: 0x43BEEF0
	private void Awake() { }

	// RVA: 0x43BF1F0 Offset: 0x43BF1F0 VA: 0x43BF1F0
	private void SetGameObjectActive(GameObject go, bool flag) { }

	// RVA: 0x43BF294 Offset: 0x43BF294 VA: 0x43BF294
	public void SetConfigData(CureGearSettingData configData) { }

	// RVA: 0x43BF414 Offset: 0x43BF414 VA: 0x43BF414
	public void RefreshItemState() { }

	// RVA: 0x43BEFB0 Offset: 0x43BEFB0 VA: 0x43BEFB0
	public void SetState(MedkitRouletteEnum state) { }

	// RVA: 0x43BF5A8 Offset: 0x43BF5A8 VA: 0x43BF5A8
	public void SetSelectState(bool isSelect) { }

	// RVA: 0x43BF6A8 Offset: 0x43BF6A8 VA: 0x43BF6A8
	public void SendMedkitRequest() { }

	// RVA: 0x43BFA04 Offset: 0x43BFA04 VA: 0x43BFA04
	public bool isHasItem() { }

	// RVA: 0x43BFB30 Offset: 0x43BFB30 VA: 0x43BFB30
	public void Update() { }

	// RVA: 0x43BFD08 Offset: 0x43BFD08 VA: 0x43BFD08
	public void .ctor() { }
}
