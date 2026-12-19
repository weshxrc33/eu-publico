// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public abstract class UGCTutorialGuideBase // TypeDefIndex: 33186
{

	// Fields
	protected UGCTutorialGuideData m_Data; // 0x10
	protected bool m_IsShowing; // 0x18

	// Properties
	public string GuideId { get; }
	public string GuideType { get; }
	public bool IsShowing { get; }
	public virtual bool IsBlocking { get; }

	// Methods

	// RVA: 0x58B5184 Offset: 0x58B5184 VA: 0x58B5184
	public string get_GuideId() { }

	// RVA: 0x58B5224 Offset: 0x58B5224 VA: 0x58B5224
	public string get_GuideType() { }

	// RVA: 0x58B52C4 Offset: 0x58B52C4 VA: 0x58B52C4
	public bool get_IsShowing() { }

	// RVA: 0x58B5324 Offset: 0x58B5324 VA: 0x58B5324 Slot: 4
	public virtual bool get_IsBlocking() { }

	// RVA: 0x58B5380 Offset: 0x58B5380 VA: 0x58B5380
	public void Init(UGCTutorialGuideData data) { }

	// RVA: 0x58B540C Offset: 0x58B540C VA: 0x58B540C
	public void Show(Action onComplete) { }

	// RVA: 0x58B562C Offset: 0x58B562C VA: 0x58B562C
	public void Hide() { }

	// RVA: 0x58B56B8 Offset: 0x58B56B8 VA: 0x58B56B8
	public void Dispose() { }

	// RVA: 0x58B57A4 Offset: 0x58B57A4 VA: 0x58B57A4 Slot: 5
	protected virtual void OnInit() { }

	//  Slot: 6
	protected abstract void OnShow(Action onComplete);

	//  Slot: 7
	protected abstract void OnHide();

	// RVA: 0x58B5800 Offset: 0x58B5800 VA: 0x58B5800 Slot: 8
	protected virtual void OnDispose() { }

	// RVA: 0x58B585C Offset: 0x58B585C VA: 0x58B585C
	protected void .ctor() { }
}
