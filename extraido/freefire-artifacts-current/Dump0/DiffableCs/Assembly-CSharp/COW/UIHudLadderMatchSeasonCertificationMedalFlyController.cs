// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLadderMatchSeasonCertificationMedalFlyController : UIBaseController // TypeDefIndex: 21594
{

	// Fields
	private const string GOLD_SPRITE = "FF_UI_Rank_new01_GoldMedal";
	private const string SILVER_SPRITE = "FF_UI_Rank_new01_SilverMedal";
	private const string GOLD_STAR_SPRITE = "FF_UI_Rank_new01_GoldenStar";
	private const string SILVER_STAR_SPRITE = "FF_UI_Rank_new01_SilverStar";
	private UIHudLadderMatchSeasonCertificationMedalFlyView m_View; // 0xB0

	// Methods

	// RVA: 0x36A5354 Offset: 0x36A5354 VA: 0x36A5354
	public static ResourceID GetResourceID() { }

	// RVA: 0x36A5408 Offset: 0x36A5408 VA: 0x36A5408 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36A55A4 Offset: 0x36A55A4 VA: 0x36A55A4
	public void SetMedal(ERatingLevel level) { }

	[IteratorStateMachine]
	// RVA: 0x36A5770 Offset: 0x36A5770 VA: 0x36A5770
	public IEnumerator Play() { }

	// RVA: 0x36A584C Offset: 0x36A584C VA: 0x36A584C
	public void .ctor() { }

	// RVA: 0x36A58D4 Offset: 0x36A58D4 VA: 0x36A58D4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Play>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21593
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLadderMatchSeasonCertificationMedalFlyController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x36A5820 Offset: 0x36A5820 VA: 0x36A5820
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x36A58DC Offset: 0x36A58DC VA: 0x36A58DC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x36A58E0 Offset: 0x36A58E0 VA: 0x36A58E0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x36A5AFC Offset: 0x36A5AFC VA: 0x36A5AFC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x36A5B04 Offset: 0x36A5B04 VA: 0x36A5B04 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x36A5B44 Offset: 0x36A5B44 VA: 0x36A5B44 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
