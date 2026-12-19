// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAnniversary10CollectionEntranceHelper // TypeDefIndex: 15877
{

	// Fields
	private const string CARD_ENTRANCE_ANIMATION = "UIFX_UIAnniversary10CollectionCards_ruchang";
	private readonly List<UIAnniversary10CollectionEntranceHelper.CardAnimation> m_CardAnimations; // 0x10
	private readonly Dictionary<int, float> m_CardDelays; // 0x18
	private float m_StartTime; // 0x20
	private float m_Interval; // 0x24

	// Methods

	// RVA: 0x1B28660 Offset: 0x1B28660 VA: 0x1B28660
	public float Play(List<UIAnniversary10CollectionCardsController> cards, UITurntable turntable, float startDelay, float interval) { }

	// RVA: 0x1B28B28 Offset: 0x1B28B28 VA: 0x1B28B28
	private int GetFirstVisibleCardIndex(List<UIAnniversary10CollectionCardsController> cards, UITurntable turntable) { }

	// RVA: 0x1B28DC8 Offset: 0x1B28DC8 VA: 0x1B28DC8
	private bool IsCardVisible(UITurntable turntable, int index) { }

	// RVA: 0x1B29854 Offset: 0x1B29854 VA: 0x1B29854
	public bool Update() { }

	// RVA: 0x1B28A0C Offset: 0x1B28A0C VA: 0x1B28A0C
	public void Stop() { }

	// RVA: 0x1B29C3C Offset: 0x1B29C3C VA: 0x1B29C3C
	public bool HasCardEntranceStarted(int index) { }

	// RVA: 0x1B29D14 Offset: 0x1B29D14 VA: 0x1B29D14
	public float GetCardRevealProgress(int index) { }

	// RVA: 0x1B29E1C Offset: 0x1B29E1C VA: 0x1B29E1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CardAnimation // TypeDefIndex: 15876
{

	// Fields
	private Animation m_Animation; // 0x10
	private AnimationClip m_Clip; // 0x18
	private readonly List<UIAnniversary10CollectionEntranceHelper.CardAnimation.ScaleState> m_ScaleStates; // 0x20
	private readonly List<UIAnniversary10CollectionEntranceHelper.CardAnimation.AlphaState> m_AlphaStates; // 0x28
	[CompilerGenerated]
	private float <Delay>k__BackingField; // 0x30

	// Properties
	public float Delay { get; set; }
	public float Duration { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1B29EFC Offset: 0x1B29EFC VA: 0x1B29EFC
	public float get_Delay() { }

	[CompilerGenerated]
	// RVA: 0x1B29F04 Offset: 0x1B29F04 VA: 0x1B29F04
	private void set_Delay(float value) { }

	// RVA: 0x1B297F4 Offset: 0x1B297F4 VA: 0x1B297F4
	public float get_Duration() { }

	// RVA: 0x1B28FDC Offset: 0x1B28FDC VA: 0x1B28FDC
	public bool Init(UIAnniversary10CollectionCardsView view, float delay) { }

	// RVA: 0x1B29F0C Offset: 0x1B29F0C VA: 0x1B29F0C
	private void CacheScale(Transform target) { }

	// RVA: 0x1B2A068 Offset: 0x1B2A068 VA: 0x1B2A068
	private void CacheAlpha(UIWidget widget) { }

	// RVA: 0x1B29320 Offset: 0x1B29320 VA: 0x1B29320
	public void Sample(float time) { }

	// RVA: 0x1B299B8 Offset: 0x1B299B8 VA: 0x1B299B8
	public void Restore() { }

	// RVA: 0x1B28EFC Offset: 0x1B28EFC VA: 0x1B28EFC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ScaleState // TypeDefIndex: 15874
{

	// Fields
	public Transform Target; // 0x10
	public Vector3 Scale; // 0x18

	// Methods

	// RVA: 0x1B2A370 Offset: 0x1B2A370 VA: 0x1B2A370
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class AlphaState // TypeDefIndex: 15875
{

	// Fields
	public UIWidget Widget; // 0x10
	public AnimatedAlpha Animation; // 0x18
	public float WidgetAlpha; // 0x20
	public float AnimationAlpha; // 0x24
	public bool Enabled; // 0x28

	// Methods

	// RVA: 0x1B2A378 Offset: 0x1B2A378 VA: 0x1B2A378
	public void .ctor() { }
}
