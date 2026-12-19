// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudObserverStickerItem : MonoBehaviour // TypeDefIndex: 29762
{

	// Fields
	public UIButton m_Button; // 0x20
	public UISprite m_StickerSprite; // 0x28
	public GameObject line; // 0x30
	private Action<string, uint> m_OnEmojiSend; // 0x38
	private string m_ResName; // 0x40
	private uint m_SendType; // 0x48
	private HMGPJFPFGNN m_TargetPlayerID; // 0x50
	private Animation showAnimation; // 0x68
	private AnimatedAlpha m_AnimatedAlpha; // 0x70
	private TweenAlpha m_TweenAlpha; // 0x78
	private bool m_IsPlayingSendAnim; // 0x80

	// Methods

	// RVA: 0x51F2AE0 Offset: 0x51F2AE0 VA: 0x51F2AE0
	public string GetResName() { }

	// RVA: 0x51F2B40 Offset: 0x51F2B40 VA: 0x51F2B40
	private void Awake() { }

	// RVA: 0x51F2DCC Offset: 0x51F2DCC VA: 0x51F2DCC
	private void OnDisable() { }

	// RVA: 0x51F2FB8 Offset: 0x51F2FB8 VA: 0x51F2FB8
	public void SetStickerSprite(string resourceName, uint sendType, Action<string, uint> OnEmojiSend) { }

	// RVA: 0x51F31BC Offset: 0x51F31BC VA: 0x51F31BC
	private void SendEmoji() { }

	// RVA: 0x51F3388 Offset: 0x51F3388 VA: 0x51F3388
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x51F3508 Offset: 0x51F3508 VA: 0x51F3508
	public void SetTarget(HMGPJFPFGNN pID) { }

	// RVA: 0x51F2F38 Offset: 0x51F2F38 VA: 0x51F2F38
	public void Hide() { }

	// RVA: 0x51F3594 Offset: 0x51F3594 VA: 0x51F3594
	public void Show() { }

	// RVA: 0x51F2E4C Offset: 0x51F2E4C VA: 0x51F2E4C
	private void ResetUI() { }

	// RVA: 0x51F36C4 Offset: 0x51F36C4 VA: 0x51F36C4
	private void OnDestroy() { }

	// RVA: 0x51F3804 Offset: 0x51F3804 VA: 0x51F3804
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x51F380C Offset: 0x51F380C VA: 0x51F380C
	private void <Awake>b__12_0() { }
}
