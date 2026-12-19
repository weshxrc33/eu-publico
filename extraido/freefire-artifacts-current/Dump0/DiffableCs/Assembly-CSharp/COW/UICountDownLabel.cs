// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICountDownLabel : MonoBehaviour // TypeDefIndex: 32147
{

	// Fields
	public UILabel m_Label; // 0x20
	private ulong endTime; // 0x28
	private string m_Prefix; // 0x30
	private string m_Suffix; // 0x38
	private bool m_Formated; // 0x40
	private bool m_ShortDisplay; // 0x41
	private bool m_FuzzyDisplay; // 0x42
	private bool m_MsOnlyDisplay; // 0x43
	private bool m_ShowHour; // 0x44
	private bool m_SecondOnlyDisplay; // 0x45
	private bool m_SquadTreasureDisplay; // 0x46
	private bool m_ShortDisplayHM; // 0x47
	public OnStarted m_OnStarted; // 0x48
	public OnFinished m_OnFinished; // 0x50
	public OnUpdate m_OnUpdate; // 0x58
	private uint m_DelayCall; // 0x60
	private string m_fmtStringIDStyle; // 0x68
	private string m_fmtPureStringStyle; // 0x70

	// Methods

	[Obsolete("This method is deprecated, please use SetCountDownEndTimeNew instead.")]
	[IDTag(2)]
	// RVA: 0x552CC8C Offset: 0x552CC8C VA: 0x552CC8C
	public void SetCountDownEndTime(ulong end, bool shortDisplay, OnStarted onStarted, OnFinished onFinished) { }

	[IDTag(1)]
	// RVA: 0x552CFD4 Offset: 0x552CFD4 VA: 0x552CFD4
	public void SetCountDownEndTimeNew(ulong end, bool shortDisplay, OnStarted onStarted, OnFinished onFinished, bool formated = true) { }

	[Obsolete("This method is deprecated, please use SetCountDownEndTimeNew instead.")]
	[IDTag(0)]
	// RVA: 0x552CD7C Offset: 0x552CD7C VA: 0x552CD7C
	public void SetCountDownEndTime(ulong end, string prefix = "", string suffix = "", bool formated = true, OnStarted onStarted, OnFinished onFinished, bool shortDisplay = true, bool isStarted = true, bool fuzzyDisplay = false, bool msOnlyDisplay = false) { }

	[IDTag(0)]
	// RVA: 0x552D0D8 Offset: 0x552D0D8 VA: 0x552D0D8
	public void SetCountDownEndTimeNew(ulong end, string prefix = "", string suffix = "", bool formated = true, OnStarted onStarted, OnFinished onFinished, bool shortDisplay = true, bool isStarted = true, bool fuzzyDisplay = false, bool msOnlyDisplay = false, bool secondOnly = false, bool squadTreasureDisplay = false, bool shortDisplayHM = false) { }

	[IDTag(1)]
	[Obsolete("This method is deprecated, please use SetCountDownEndTimeNew instead.")]
	// RVA: 0x552D8A4 Offset: 0x552D8A4 VA: 0x552D8A4
	public void SetCountDownEndTime(CountDownConfig config) { }

	[IDTag(2)]
	// RVA: 0x552D938 Offset: 0x552D938 VA: 0x552D938
	public void SetCountDownEndTimeNew(CountDownConfig config) { }

	// RVA: 0x552D9CC Offset: 0x552D9CC VA: 0x552D9CC
	public void SetUpdateDelegate(OnUpdate callback) { }

	// RVA: 0x552DA34 Offset: 0x552DA34 VA: 0x552DA34
	private void OnEnable() { }

	// RVA: 0x552DB40 Offset: 0x552DB40 VA: 0x552DB40
	private void OnDestroy() { }

	// RVA: 0x552D444 Offset: 0x552D444 VA: 0x552D444
	private void CountDown() { }

	// RVA: 0x552DBA0 Offset: 0x552DBA0 VA: 0x552DBA0
	public bool IsDuringCountDown() { }

	// RVA: 0x552D368 Offset: 0x552D368 VA: 0x552D368
	public void Cancel() { }

	// RVA: 0x552DC00 Offset: 0x552DC00 VA: 0x552DC00
	public void SetFormatStyle(string fmtStringID) { }

	// RVA: 0x552DC68 Offset: 0x552DC68 VA: 0x552DC68
	public void SetPureFormatStyle(string fmtString) { }

	// RVA: 0x552DCD0 Offset: 0x552DCD0 VA: 0x552DCD0
	public void .ctor() { }
}
