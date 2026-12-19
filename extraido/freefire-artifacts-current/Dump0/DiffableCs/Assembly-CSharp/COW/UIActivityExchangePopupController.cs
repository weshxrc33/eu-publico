// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityExchangePopupController : UIPopupWindowController // TypeDefIndex: 19723
{

	// Fields
	private const int MinCount = 1;
	private const int MaxCount = 99;
	private const int UnlimitedCount = 999;
	private int m_Afford; // 0xF0
	private int m_Limit; // 0xF4
	private int m_Count; // 0xF8
	private UIModelActivity m_Activity; // 0x100
	private ClientActivityDesc m_Desc; // 0x108
	private List<GameObject> m_Token; // 0x110
	private List<UISprite> m_TokenSprite; // 0x118
	private List<UILabel> m_TokenLabel; // 0x120
	private List<UIStandardItemMidController> m_AwardList; // 0x128
	private List<UILabel> m_AwardName; // 0x130
	private UIActivityExchangePopupView m_View; // 0x138

	// Properties
	private int Count { get; set; }

	// Methods

	// RVA: 0x2D08500 Offset: 0x2D08500 VA: 0x2D08500
	private int get_Count() { }

	// RVA: 0x2D08560 Offset: 0x2D08560 VA: 0x2D08560
	private void set_Count(int value) { }

	// RVA: 0x2D08AC0 Offset: 0x2D08AC0 VA: 0x2D08AC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D08B6C Offset: 0x2D08B6C VA: 0x2D08B6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D09A3C Offset: 0x2D09A3C VA: 0x2D09A3C
	private void OnMinusBtnClick() { }

	// RVA: 0x2D09AEC Offset: 0x2D09AEC VA: 0x2D09AEC
	private void OnPlusBtnClick() { }

	// RVA: 0x2D09B9C Offset: 0x2D09B9C VA: 0x2D09B9C
	private void OnMaxBtnClick() { }

	// RVA: 0x2D09C00 Offset: 0x2D09C00 VA: 0x2D09C00
	private void OnCountInputSubmit() { }

	// RVA: 0x2D09CA0 Offset: 0x2D09CA0 VA: 0x2D09CA0
	private void OnRedeemClick() { }

	// RVA: 0x2D09E4C Offset: 0x2D09E4C VA: 0x2D09E4C
	public void SetData(ClientActivityDesc desc) { }

	// RVA: 0x2D09F38 Offset: 0x2D09F38 VA: 0x2D09F38
	private void CalculateAffordAndLimit() { }

	// RVA: 0x2D0A374 Offset: 0x2D0A374 VA: 0x2D0A374
	private void SetAwards() { }

	// RVA: 0x2D0A7B0 Offset: 0x2D0A7B0 VA: 0x2D0A7B0
	private void SetTokens() { }

	// RVA: 0x2D0A988 Offset: 0x2D0A988 VA: 0x2D0A988
	private void SetTokenIcon(uint tokenID, UISprite sprite) { }

	// RVA: 0x2D0897C Offset: 0x2D0897C VA: 0x2D0897C
	private void SetTokenLabel(Item token, UILabel label) { }

	// RVA: 0x2D0AABC Offset: 0x2D0AABC VA: 0x2D0AABC
	public void .ctor() { }

	// RVA: 0x2D0AC78 Offset: 0x2D0AC78 VA: 0x2D0AC78
	public void <>iFixBaseProxy_OnUIInit() { }
}
