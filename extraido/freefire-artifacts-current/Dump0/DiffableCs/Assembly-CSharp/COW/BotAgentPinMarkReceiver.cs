// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class BotAgentPinMarkReceiver : MonoBehaviour // TypeDefIndex: 16045
{

	// Fields
	private Func<string> m_GetBotAgentRuntimeData; // 0x20
	private string m_ActionName; // 0x28
	private DHJOIFHDDBJ m_Condition; // 0x30
	private BoxCollider m_highlightObj; // 0x38
	private bool m_isCircleHighlight; // 0x40
	private string m_hintTxt; // 0x48
	private bool m_ColliderOnlyOnWhenStartReceive; // 0x50
	private UIHudIngameHighLightTipController m_highLight; // 0x58

	// Properties
	private UIHudIngameHighLightTipController fetchHighlight { get; }

	// Methods

	// RVA: 0x1BEE7FC Offset: 0x1BEE7FC VA: 0x1BEE7FC
	public static void Register(GameObject obj, string actionName, Func<string> runtimeData, bool isCircleHighlight, string hintTxt, bool colliderOnlyOnWhenStartReceive = false) { }

	// RVA: 0x1BEEE50 Offset: 0x1BEEE50 VA: 0x1BEEE50
	public static void UnRegister(GameObject obj) { }

	// RVA: 0x1BEEFAC Offset: 0x1BEEFAC VA: 0x1BEEFAC
	private UIHudIngameHighLightTipController get_fetchHighlight() { }

	// RVA: 0x1BEEBC4 Offset: 0x1BEEBC4 VA: 0x1BEEBC4
	public void Bind(string actionName, Func<string> getBotAgentRuntimeData, bool isCircleHighlight, string hintTxt, bool colliderOnlyOnWhenStartReceive = false) { }

	// RVA: 0x1BEE9C4 Offset: 0x1BEE9C4 VA: 0x1BEE9C4
	public void UnBind() { }

	// RVA: 0x1BEF1FC Offset: 0x1BEF1FC VA: 0x1BEF1FC
	private void OnChangePinMarkState(bool show) { }

	// RVA: 0x1BEF708 Offset: 0x1BEF708 VA: 0x1BEF708
	public bool IsConditionValid() { }

	// RVA: 0x1BEF5D0 Offset: 0x1BEF5D0 VA: 0x1BEF5D0
	private bool IsRunTimeDataValid() { }

	// RVA: 0x1BEF778 Offset: 0x1BEF778 VA: 0x1BEF778
	private string GetRuntimeData() { }

	// RVA: 0x1BEF448 Offset: 0x1BEF448 VA: 0x1BEF448
	private DHJOIFHDDBJ GetCondition() { }

	// RVA: 0x1BEF820 Offset: 0x1BEF820 VA: 0x1BEF820
	public void OnPinMark() { }

	// RVA: 0x1BEFB64 Offset: 0x1BEFB64 VA: 0x1BEFB64
	public void OnPinHoverIn() { }

	// RVA: 0x1BEFB00 Offset: 0x1BEFB00 VA: 0x1BEFB00
	public void OnPinHoverOut() { }

	// RVA: 0x1BEFBD8 Offset: 0x1BEFBD8 VA: 0x1BEFBD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class GetBotAgentRuntimeData : MulticastDelegate // TypeDefIndex: 16044
{

	// Methods

	// RVA: 0x1BEFC40 Offset: 0x1BEFC40 VA: 0x1BEFC40
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1BEFCE0 Offset: 0x1BEFCE0 VA: 0x1BEFCE0 Slot: 13
	public virtual object Invoke();

	// RVA: 0x1BEFCF4 Offset: 0x1BEFCF4 VA: 0x1BEFCF4 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1BEFD4C Offset: 0x1BEFD4C VA: 0x1BEFD4C Slot: 15
	public virtual object EndInvoke(IAsyncResult result);
}
