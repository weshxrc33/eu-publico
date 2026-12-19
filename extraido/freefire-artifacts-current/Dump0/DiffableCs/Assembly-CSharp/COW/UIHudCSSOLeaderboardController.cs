// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSSOLeaderboardController : UIBaseController // TypeDefIndex: 16327
{

	// Fields
	private UIHudCSSOLeaderboardView m_View; // 0xB0
	private OKENANNNPGD m_Game; // 0xB8
	private uint m_DelayCallID; // 0xC0
	private UIModelMatch m_ModelMatch; // 0xC8
	private const string DELAYTIMEKEY = "({0}s)";
	private int m_CurrRound; // 0xD0

	// Methods

	// RVA: 0x1D3AFF0 Offset: 0x1D3AFF0 VA: 0x1D3AFF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D3B094 Offset: 0x1D3B094 VA: 0x1D3B094 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D3B4B0 Offset: 0x1D3B4B0 VA: 0x1D3B4B0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D3B5C8 Offset: 0x1D3B5C8 VA: 0x1D3B5C8
	public void NewRoundStart() { }

	// RVA: 0x1D3BC48 Offset: 0x1D3BC48 VA: 0x1D3BC48
	public void ShowLeaderBoard() { }

	// RVA: 0x1D3B69C Offset: 0x1D3B69C VA: 0x1D3B69C
	private void CreateItemCtrl(bool newRoundStart) { }

	// RVA: 0x1D3BBD8 Offset: 0x1D3BBD8 VA: 0x1D3BBD8
	public void RefreshRoundInfo(bool newRoundStart) { }

	// RVA: 0x1D3C04C Offset: 0x1D3C04C VA: 0x1D3C04C
	private void ShowNewRoundStart() { }

	// RVA: 0x1D3C3E8 Offset: 0x1D3C3E8 VA: 0x1D3C3E8
	private void ShowCurrRoundInfo() { }

	// RVA: 0x1D3B514 Offset: 0x1D3B514 VA: 0x1D3B514
	private void CancelDelayCall() { }

	// RVA: 0x1D3C534 Offset: 0x1D3C534 VA: 0x1D3C534
	public void .ctor() { }

	// RVA: 0x1D3C5BC Offset: 0x1D3C5BC VA: 0x1D3C5BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D3C5C4 Offset: 0x1D3C5C4 VA: 0x1D3C5C4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 16326
{

	// Fields
	public int delayTime; // 0x10
	public UIHudCSSOLeaderboardController <>4__this; // 0x18
	public int phaseEndTime; // 0x20

	// Methods

	// RVA: 0x1D3C52C Offset: 0x1D3C52C VA: 0x1D3C52C
	public void .ctor() { }

	// RVA: 0x1D3C5CC Offset: 0x1D3C5CC VA: 0x1D3C5CC
	internal void <ShowNewRoundStart>b__0() { }
}
