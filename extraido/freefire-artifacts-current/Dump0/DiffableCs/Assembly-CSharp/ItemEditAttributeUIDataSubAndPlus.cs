// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemEditAttributeUIDataSubAndPlus : ItemEditAttributeUIData // TypeDefIndex: 387
{

	// Fields
	protected float m_MinValue; // 0x18
	protected float m_MaxValue; // 0x1C
	protected float m_StepValue; // 0x20
	protected float m_CurUIValue; // 0x24
	protected float m_ExtraData; // 0x28
	public string m_ExtraDataKey; // 0x30

	// Properties
	public float MinValue { get; }
	public float MaxValue { get; }
	public float StepValue { get; }
	public float CurUIValue { get; set; }
	public float ExtraData { get; }

	// Methods

	// RVA: 0x2ABA2F8 Offset: 0x2ABA2F8 VA: 0x2ABA2F8 Slot: 4
	public override SceneEditItemAttributeUIType GetUIType() { }

	// RVA: 0x2ABA300 Offset: 0x2ABA300 VA: 0x2ABA300
	public float get_MinValue() { }

	// RVA: 0x2ABA308 Offset: 0x2ABA308 VA: 0x2ABA308
	public float get_MaxValue() { }

	// RVA: 0x2ABA310 Offset: 0x2ABA310 VA: 0x2ABA310
	public float get_StepValue() { }

	// RVA: 0x2ABA318 Offset: 0x2ABA318 VA: 0x2ABA318
	public float get_CurUIValue() { }

	// RVA: 0x2ABA320 Offset: 0x2ABA320 VA: 0x2ABA320
	private void set_CurUIValue(float value) { }

	// RVA: 0x2ABA3BC Offset: 0x2ABA3BC VA: 0x2ABA3BC
	public float get_ExtraData() { }

	// RVA: 0x2ABA3C4 Offset: 0x2ABA3C4 VA: 0x2ABA3C4 Slot: 5
	public override void UIChangeCallBack(object param, int valueOrder = 1) { }

	// RVA: 0x2ABA510 Offset: 0x2ABA510 VA: 0x2ABA510 Slot: 6
	public override ItemEditAttributeCacheValueBase GetItemEditAttributeCacheValue() { }

	// RVA: 0x2AB7A84 Offset: 0x2AB7A84 VA: 0x2AB7A84
	public void ScriptObjectDataToUIData(string attributeTitleNameKey, float minValue, float maxValue, float defaultValue, float stepValue, float extraData = -1, string extraDataKey = "") { }

	// RVA: 0x2AB7A7C Offset: 0x2AB7A7C VA: 0x2AB7A7C
	public void .ctor() { }
}
