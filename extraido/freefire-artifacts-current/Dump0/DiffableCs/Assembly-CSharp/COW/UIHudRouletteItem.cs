// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudRouletteItem : MonoBehaviour // TypeDefIndex: 24452
{

	// Fields
	public UISprite ItemNormalBG; // 0x20
	public UISprite ItemSelectBG; // 0x28
	public UISprite ItemTxtBG; // 0x30
	public UILabel ItemTxt; // 0x38
	public float StartAngle1; // 0x40
	public float EndAngle1; // 0x44
	public float StartAngle2; // 0x48
	public float EndAngle2; // 0x4C
	private Color m_SelectedColor; // 0x50
	private uint m_Id; // 0x60
	private bool m_IsSelect; // 0x64

	// Methods

	// RVA: 0x43BFD18 Offset: 0x43BFD18 VA: 0x43BFD18
	private void Awake() { }

	// RVA: 0x43BFDA8 Offset: 0x43BFDA8 VA: 0x43BFDA8
	public void SetUIData(CSVBaseData data) { }

	// RVA: 0x43BFFE0 Offset: 0x43BFFE0 VA: 0x43BFFE0
	public void SetState(bool isSelect) { }

	// RVA: 0x43C01BC Offset: 0x43C01BC VA: 0x43C01BC
	public void SendChatRequest() { }

	// RVA: 0x43C0318 Offset: 0x43C0318 VA: 0x43C0318
	public void .ctor() { }
}
