// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimePiggyBankSavingsController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23047
{

	// Fields
	private UIPrimePiggyBankSavingsView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private const int PIGGYBANK_EXPIRE_SOON_DAYS = 3;
	private static readonly Vector2 WAGGOR_TIPS_POS_LOCKED; // 0x0
	private static readonly Vector2 WAGGOR_TIPS_POS_UNLOCKED; // 0x8
	private readonly List<WaggorTip> m_Tips; // 0xC0
	private int m_TipIndex; // 0xC8
	private float m_TipTimer; // 0xCC

	// Methods

	// RVA: 0x3D94644 Offset: 0x3D94644 VA: 0x3D94644
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D946F8 Offset: 0x3D946F8 VA: 0x3D946F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D94EEC Offset: 0x3D94EEC VA: 0x3D94EEC Slot: 39
	public override void Show() { }

	// RVA: 0x3D94F88 Offset: 0x3D94F88 VA: 0x3D94F88
	private void Update() { }

	// RVA: 0x3D952E4 Offset: 0x3D952E4 VA: 0x3D952E4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D953C4 Offset: 0x3D953C4 VA: 0x3D953C4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D94B40 Offset: 0x3D94B40 VA: 0x3D94B40
	private void RefreshAll() { }

	// RVA: 0x3D95450 Offset: 0x3D95450 VA: 0x3D95450
	private void RefreshDiamonds(PrimePiggyBankInfo info) { }

	// RVA: 0x3D955A4 Offset: 0x3D955A4 VA: 0x3D955A4
	private void RefreshWaggorTip(bool received) { }

	// RVA: 0x3D950C0 Offset: 0x3D950C0 VA: 0x3D950C0
	private void ApplyTip(int index) { }

	// RVA: 0x3D95D70 Offset: 0x3D95D70 VA: 0x3D95D70
	private void OnClickGotoReceiveBtn() { }

	// RVA: 0x3D95EB0 Offset: 0x3D95EB0 VA: 0x3D95EB0
	private void OnClickGotoReceive() { }

	// RVA: 0x3D962A4 Offset: 0x3D962A4 VA: 0x3D962A4
	private void GotoPayment() { }

	// RVA: 0x3D96410 Offset: 0x3D96410 VA: 0x3D96410
	private void OnClickGotoBooyahPass() { }

	// RVA: 0x3D964D0 Offset: 0x3D964D0 VA: 0x3D964D0
	private void OnClickGotoGacha() { }

	// RVA: 0x3D965B0 Offset: 0x3D965B0 VA: 0x3D965B0
	public void .ctor() { }

	// RVA: 0x3D96668 Offset: 0x3D96668 VA: 0x3D96668
	private static void .cctor() { }

	// RVA: 0x3D966D0 Offset: 0x3D966D0 VA: 0x3D966D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D966D8 Offset: 0x3D966D8 VA: 0x3D966D8
	public void <>iFixBaseProxy_Show() { }
}
