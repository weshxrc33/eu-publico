// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMatchResultHeroicMarkState : UIHudMatchResultStateBase // TypeDefIndex: 17781
{

	// Fields
	private EHeroicMarkType m_HeroicType; // 0x24
	private uint m_HeroicBefore; // 0x28
	private uint m_HeroicAfter; // 0x2C
	private uint m_RankBefore; // 0x30
	private uint m_RankAfter; // 0x34
	private bool isFirstMaster; // 0x38
	private HeroicMarkAwardSnapshot m_MatchAward; // 0x40
	private EHeroicMarkRankType m_MarkRank; // 0x48

	// Methods

	// RVA: 0x2441840 Offset: 0x2441840 VA: 0x2441840
	public void .ctor(UIHudMatchResultStateMachine machine) { }

	// RVA: 0x244188C Offset: 0x244188C VA: 0x244188C Slot: 5
	protected override bool OnCheck() { }

	// RVA: 0x2442104 Offset: 0x2442104 VA: 0x2442104 Slot: 6
	protected override bool OnEnter() { }

	// RVA: 0x2442374 Offset: 0x2442374 VA: 0x2442374 Slot: 7
	protected override void OnFinish() { }

	// RVA: 0x2442750 Offset: 0x2442750 VA: 0x2442750
	public bool <>iFixBaseProxy_OnCheck() { }

	// RVA: 0x24427AC Offset: 0x24427AC VA: 0x24427AC
	public bool <>iFixBaseProxy_OnEnter() { }

	// RVA: 0x2442808 Offset: 0x2442808 VA: 0x2442808
	public void <>iFixBaseProxy_OnFinish() { }
}
