// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TailorLockBar : MonoBehaviour // TypeDefIndex: 19261
{

	// Fields
	public UISprite Icon; // 0x20
	public UILabel Title; // 0x28
	public UIButton Button; // 0x30
	public UIButton DisplayBtn; // 0x38
	public GameObject DisplayArrow; // 0x40
	public UIWidget Widget; // 0x48
	public UILabel Process; // 0x50
	private bool m_DisllayAll; // 0x58
	private ETailorLockBarType m_Type; // 0x5C
	private const string PROGRESSFORMAT = "([FABF00]{0}[-]/{1})";
	private const string PROGRESSFINISHFORMAT = "([FFFFFF]{0}/{1})";
	private uint m_TailorID; // 0x60

	// Methods

	// RVA: 0x2B0E8AC Offset: 0x2B0E8AC VA: 0x2B0E8AC
	public void SetData(string title, bool enableBtn, ETailorLockBarType tailorLockBarType, uint tailorID, bool showDisplay = false) { }

	// RVA: 0x2B0EFE8 Offset: 0x2B0EFE8 VA: 0x2B0EFE8
	public void Refresh() { }

	// RVA: 0x2B0EBC4 Offset: 0x2B0EBC4 VA: 0x2B0EBC4
	private void RefreshProgress() { }

	// RVA: 0x2B0F048 Offset: 0x2B0F048 VA: 0x2B0F048
	private void OnBtnClick() { }

	// RVA: 0x2B0F110 Offset: 0x2B0F110 VA: 0x2B0F110
	private void OnDisplayBtnClick() { }

	// RVA: 0x2B0F264 Offset: 0x2B0F264 VA: 0x2B0F264
	public void RefreshDisplayState(bool displayAll) { }

	// RVA: 0x2B0F388 Offset: 0x2B0F388 VA: 0x2B0F388
	public Vector2 GetSize() { }

	// RVA: 0x2B0F4A8 Offset: 0x2B0F4A8 VA: 0x2B0F4A8
	public void .ctor() { }
}
