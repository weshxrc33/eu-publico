// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITimeLabelHelper // TypeDefIndex: 27849
{

	// Fields
	public UILabel Label; // 0x10
	public float RedLabelSeconds; // 0x18
	public int CountDownSoundSecond; // 0x1C
	public Color TextNormalColor; // 0x20
	private bool Inited; // 0x30
	private MutableString m_TextBuilder; // 0x38
	private int m_LastSeconds; // 0x40
	private EUITimeUpdateType m_TimeUpdateMethod; // 0x44
	private float m_TimeBase; // 0x48
	private float m_TimeTarget; // 0x4C
	private string m_ExtraString; // 0x50
	private string m_Suffix; // 0x58
	private string m_LocKey; // 0x60
	private string m_ExtraLocKeyNeedParam; // 0x68
	public EUITimeUpdateStyle showSytle; // 0x70
	public bool UseRealWorldTime; // 0x74
	public Action m_FinishCallBackFn; // 0x78

	// Properties
	public int LastSeconds { get; }
	public EUITimeUpdateType TimeUpdateMethod { get; }
	public string ExtraLocKeyNeedParam { set; }

	// Methods

	// RVA: 0x4FB1874 Offset: 0x4FB1874 VA: 0x4FB1874
	public int get_LastSeconds() { }

	// RVA: 0x4FB18D4 Offset: 0x4FB18D4 VA: 0x4FB18D4
	public EUITimeUpdateType get_TimeUpdateMethod() { }

	// RVA: 0x4FB1934 Offset: 0x4FB1934 VA: 0x4FB1934
	public void set_ExtraLocKeyNeedParam(string value) { }

	// RVA: 0x4FB19A4 Offset: 0x4FB19A4 VA: 0x4FB19A4
	public void Init(object[] data) { }

	// RVA: 0x4FB1D4C Offset: 0x4FB1D4C VA: 0x4FB1D4C
	public void Clear() { }

	// RVA: 0x4FB1DA4 Offset: 0x4FB1DA4 VA: 0x4FB1DA4
	public void Reset() { }

	// RVA: 0x4FB1E04 Offset: 0x4FB1E04 VA: 0x4FB1E04
	public void Update() { }

	// RVA: 0x4FB1E94 Offset: 0x4FB1E94 VA: 0x4FB1E94
	public float GetSeconds() { }

	// RVA: 0x4FB1FE0 Offset: 0x4FB1FE0 VA: 0x4FB1FE0
	private void UpdateTimeSeconds(int seconds) { }

	// RVA: 0x4FB2638 Offset: 0x4FB2638 VA: 0x4FB2638
	public bool IsTimeout() { }

	// RVA: 0x4FB2588 Offset: 0x4FB2588 VA: 0x4FB2588
	public void CheckFinish(int seconds) { }

	// RVA: 0x4FB270C Offset: 0x4FB270C VA: 0x4FB270C
	public void StopTicking() { }

	// RVA: 0x4FB2784 Offset: 0x4FB2784 VA: 0x4FB2784
	public void ChangeTargetTime(float newTargetTime) { }

	// RVA: 0x4FB27F8 Offset: 0x4FB27F8 VA: 0x4FB27F8
	public void SetLocKey(string key) { }

	// RVA: 0x4FB2860 Offset: 0x4FB2860 VA: 0x4FB2860
	public void .ctor() { }
}
