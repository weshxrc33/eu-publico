// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class ItemEditAttributeUIData_V2 // TypeDefIndex: 14176
{

	// Fields
	public int m_DataIndex; // 0x10
	public string m_LogicEntityID; // 0x18
	public bool enable; // 0x20
	protected string m_AttributeTitleNameKey; // 0x28
	protected string m_ValueName; // 0x30
	protected string m_ValueUGCType; // 0x38
	protected string m_EntityType; // 0x40
	protected long m_propID; // 0x48
	protected LFNJAJDMGEN m_condition; // 0x50
	public bool isSecondLevelAttr; // 0x58
	public ItemEditAttributeUIData_V2 mRelatedUIData; // 0x60
	public Dictionary<string, ItemEditAttributeUIDataValueDesc> mRelatedDescription; // 0x68
	public ItemEditAttributeUIDataValueDesc mDescription; // 0x70
	private MutableValue m_CurUIValue; // 0x78
	private string m_TipTxtKey; // 0x80
	private bool m_ShowButton; // 0x88
	private string m_ButtonIcon; // 0x90
	private Action<int> m_ButtonCallBack; // 0x98
	public bool IsDataCustomized; // 0xA0
	public ItemEditAttributeUIData_V2.DataChangeDelegate OnDataChange; // 0xA8

	// Properties
	public string AttributeTitleNameKey { get; set; }
	public string ValueName { get; set; }
	public string ValueUGCType { get; set; }
	public string EntityType { get; set; }
	public long PropID { get; }
	public LFNJAJDMGEN Condition { get; set; }
	protected MutableValue CurUIValue { get; set; }
	protected MutableValue CurValue { get; set; }
	public MutableValue DefaultValue { get; set; }
	public string TipTxtKey { get; set; }
	public bool ShowButton { get; set; }
	public string ButtonIcon { get; set; }
	public Action<int> ButtonCallBack { get; set; }
	public virtual EUGCMutableValueType MutableValueType { get; }

	// Methods

	// RVA: 0x77B8638 Offset: 0x77B8638 VA: 0x77B8638
	public string get_AttributeTitleNameKey() { }

	// RVA: 0x77B8690 Offset: 0x77B8690 VA: 0x77B8690
	public void set_AttributeTitleNameKey(string value) { }

	// RVA: 0x77B86F8 Offset: 0x77B86F8 VA: 0x77B86F8
	public string get_ValueName() { }

	// RVA: 0x77B8750 Offset: 0x77B8750 VA: 0x77B8750
	public void set_ValueName(string value) { }

	// RVA: 0x77B87B8 Offset: 0x77B87B8 VA: 0x77B87B8
	public string get_ValueUGCType() { }

	// RVA: 0x77B8810 Offset: 0x77B8810 VA: 0x77B8810
	public void set_ValueUGCType(string value) { }

	// RVA: 0x77B8878 Offset: 0x77B8878 VA: 0x77B8878
	public string get_EntityType() { }

	// RVA: 0x77B88D0 Offset: 0x77B88D0 VA: 0x77B88D0
	public void set_EntityType(string value) { }

	// RVA: 0x77B8938 Offset: 0x77B8938 VA: 0x77B8938
	public long get_PropID() { }

	// RVA: 0x77B8990 Offset: 0x77B8990 VA: 0x77B8990
	public LFNJAJDMGEN get_Condition() { }

	// RVA: 0x77B89E8 Offset: 0x77B89E8 VA: 0x77B89E8
	public void set_Condition(LFNJAJDMGEN value) { }

	// RVA: 0x77B8A50 Offset: 0x77B8A50 VA: 0x77B8A50
	public ItemEditAttributeUIDataValueDesc GetEffectDescription() { }

	// RVA: 0x77B8BFC Offset: 0x77B8BFC VA: 0x77B8BFC
	protected MutableValue get_CurUIValue() { }

	// RVA: 0x77B8C54 Offset: 0x77B8C54 VA: 0x77B8C54
	protected void set_CurUIValue(MutableValue value) { }

	// RVA: 0x77B8B64 Offset: 0x77B8B64 VA: 0x77B8B64
	protected MutableValue get_CurValue() { }

	// RVA: 0x77B9058 Offset: 0x77B9058 VA: 0x77B9058
	protected void set_CurValue(MutableValue value) { }

	// RVA: 0x77B9168 Offset: 0x77B9168 VA: 0x77B9168
	public MutableValue get_DefaultValue() { }

	// RVA: 0x77B924C Offset: 0x77B924C VA: 0x77B924C
	public void set_DefaultValue(MutableValue value) { }

	// RVA: 0x77B92F4 Offset: 0x77B92F4 VA: 0x77B92F4
	public string get_TipTxtKey() { }

	// RVA: 0x77B934C Offset: 0x77B934C VA: 0x77B934C
	public void set_TipTxtKey(string value) { }

	// RVA: 0x77B93B4 Offset: 0x77B93B4 VA: 0x77B93B4
	public bool get_ShowButton() { }

	// RVA: 0x77B940C Offset: 0x77B940C VA: 0x77B940C
	public void set_ShowButton(bool value) { }

	// RVA: 0x77B946C Offset: 0x77B946C VA: 0x77B946C
	public string get_ButtonIcon() { }

	// RVA: 0x77B94C4 Offset: 0x77B94C4 VA: 0x77B94C4
	public void set_ButtonIcon(string value) { }

	// RVA: 0x77B952C Offset: 0x77B952C VA: 0x77B952C
	public Action<int> get_ButtonCallBack() { }

	// RVA: 0x77B9584 Offset: 0x77B9584 VA: 0x77B9584
	public void set_ButtonCallBack(Action<int> value) { }

	// RVA: 0x77B95EC Offset: 0x77B95EC VA: 0x77B95EC Slot: 4
	public virtual SceneEditItemAttributeUIType GetUIType() { }

	[IDTag(8)]
	// RVA: 0x77B9640 Offset: 0x77B9640 VA: 0x77B9640 Slot: 5
	public virtual void SetCurValue(MutableValue newValue) { }

	// RVA: 0x77BA958 Offset: 0x77BA958 VA: 0x77BA958 Slot: 6
	public virtual ItemEditAttributeCacheValue_V2 GetItemEditAttributeCacheValue() { }

	// RVA: 0x77BAB1C Offset: 0x77BAB1C VA: 0x77BAB1C Slot: 7
	public virtual void InitDefaultValue() { }

	// RVA: 0x77BAEE0 Offset: 0x77BAEE0 VA: 0x77BAEE0 Slot: 8
	public virtual EUGCMutableValueType get_MutableValueType() { }

	// RVA: 0x77BAF8C Offset: 0x77BAF8C VA: 0x77BAF8C Slot: 9
	public virtual MutableValue GetMutableValue(bool clone) { }

	// RVA: 0x77BB014 Offset: 0x77BB014 VA: 0x77BB014 Slot: 10
	public virtual bool GetBool() { }

	// RVA: 0x77BB074 Offset: 0x77BB074 VA: 0x77BB074 Slot: 11
	public virtual int GetInt() { }

	// RVA: 0x77BB0D4 Offset: 0x77BB0D4 VA: 0x77BB0D4 Slot: 12
	public virtual long GetInt64() { }

	// RVA: 0x77BB134 Offset: 0x77BB134 VA: 0x77BB134 Slot: 13
	public virtual float GetFloat() { }

	// RVA: 0x77BB194 Offset: 0x77BB194 VA: 0x77BB194 Slot: 14
	public virtual string GetString() { }

	// RVA: 0x77BB1F4 Offset: 0x77BB1F4 VA: 0x77BB1F4 Slot: 15
	public virtual Vector2 GetVector2() { }

	// RVA: 0x77BB254 Offset: 0x77BB254 VA: 0x77BB254 Slot: 16
	public virtual Vector3 GetVector3() { }

	// RVA: 0x77BB2B4 Offset: 0x77BB2B4 VA: 0x77BB2B4 Slot: 17
	public virtual Quaternion GetQuaternion() { }

	[IDTag(0)]
	// RVA: 0x77BB314 Offset: 0x77BB314 VA: 0x77BB314 Slot: 18
	public virtual void SetCurValue(bool value) { }

	[IDTag(1)]
	// RVA: 0x77BB528 Offset: 0x77BB528 VA: 0x77BB528 Slot: 19
	public virtual void SetCurValue(int value) { }

	[IDTag(3)]
	// RVA: 0x77BB73C Offset: 0x77BB73C VA: 0x77BB73C Slot: 20
	public virtual void SetCurValue(float value) { }

	[IDTag(2)]
	// RVA: 0x77BB950 Offset: 0x77BB950 VA: 0x77BB950 Slot: 21
	public virtual void SetCurValue(long value) { }

	[IDTag(4)]
	// RVA: 0x77BBB64 Offset: 0x77BBB64 VA: 0x77BBB64 Slot: 22
	public virtual void SetCurValue(string value) { }

	[IDTag(5)]
	// RVA: 0x77BBD84 Offset: 0x77BBD84 VA: 0x77BBD84 Slot: 23
	public virtual void SetCurValue(Vector2 value) { }

	[IDTag(6)]
	// RVA: 0x77BBFE4 Offset: 0x77BBFE4 VA: 0x77BBFE4 Slot: 24
	public virtual void SetCurValue(Vector3 value) { }

	[IDTag(7)]
	// RVA: 0x77BC288 Offset: 0x77BC288 VA: 0x77BC288 Slot: 25
	public virtual void SetCurValue(Quaternion value) { }

	[IDTag(8)]
	// RVA: 0x77BC554 Offset: 0x77BC554 VA: 0x77BC554 Slot: 26
	public virtual void SetCurValueWithoutOnChange(UGCSimpleValue newValue) { }

	[IDTag(9)]
	// RVA: 0x77BC954 Offset: 0x77BC954 VA: 0x77BC954 Slot: 27
	public virtual void SetCurValueWithoutOnChange(ODCPFJOCICM entityRepValue) { }

	[IDTag(10)]
	// RVA: 0x77BCE34 Offset: 0x77BCE34 VA: 0x77BCE34 Slot: 28
	public virtual void SetCurValueWithoutOnChange(UGCVarValueDataV2 value) { }

	[IDTag(11)]
	// RVA: 0x77BD2BC Offset: 0x77BD2BC VA: 0x77BD2BC Slot: 29
	public virtual void SetCurValueWithoutOnChange(MutableValue value) { }

	[IDTag(12)]
	// RVA: 0x77BD664 Offset: 0x77BD664 VA: 0x77BD664 Slot: 30
	public virtual void SetCurValueWithoutOnChange(string valueType, string value) { }

	[IDTag(0)]
	// RVA: 0x77BDA94 Offset: 0x77BDA94 VA: 0x77BDA94 Slot: 31
	public virtual void SetCurValueWithoutOnChange(bool newValue) { }

	[IDTag(1)]
	// RVA: 0x77BDB94 Offset: 0x77BDB94 VA: 0x77BDB94 Slot: 32
	public virtual void SetCurValueWithoutOnChange(int newValue) { }

	[IDTag(3)]
	// RVA: 0x77BDC94 Offset: 0x77BDC94 VA: 0x77BDC94 Slot: 33
	public virtual void SetCurValueWithoutOnChange(long newValue) { }

	[IDTag(2)]
	// RVA: 0x77BDD94 Offset: 0x77BDD94 VA: 0x77BDD94 Slot: 34
	public virtual void SetCurValueWithoutOnChange(float newValue) { }

	[IDTag(4)]
	// RVA: 0x77BDE94 Offset: 0x77BDE94 VA: 0x77BDE94 Slot: 35
	public virtual void SetCurValueWithoutOnChange(string newValue) { }

	[IDTag(5)]
	// RVA: 0x77BDF94 Offset: 0x77BDF94 VA: 0x77BDF94 Slot: 36
	public virtual void SetCurValueWithoutOnChange(Vector2 newValue) { }

	[IDTag(6)]
	// RVA: 0x77BE0A4 Offset: 0x77BE0A4 VA: 0x77BE0A4 Slot: 37
	public virtual void SetCurValueWithoutOnChange(Vector3 newValue) { }

	[IDTag(7)]
	// RVA: 0x77BE1D0 Offset: 0x77BE1D0 VA: 0x77BE1D0 Slot: 38
	public virtual void SetCurValueWithoutOnChange(Quaternion newValue) { }

	// RVA: 0x77BE30C Offset: 0x77BE30C VA: 0x77BE30C Slot: 39
	public virtual void SetPropID(long propID) { }

	// RVA: 0x77BE36C Offset: 0x77BE36C VA: 0x77BE36C
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class DataChangeDelegate : MulticastDelegate // TypeDefIndex: 14175
{

	// Methods

	// RVA: 0x77BE588 Offset: 0x77BE588 VA: 0x77BE588
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x77BE62C Offset: 0x77BE62C VA: 0x77BE62C Slot: 13
	public virtual void Invoke(long propID, MutableValue newValue, string logicEntityID);

	// RVA: 0x77BE640 Offset: 0x77BE640 VA: 0x77BE640 Slot: 14
	public virtual IAsyncResult BeginInvoke(long propID, MutableValue newValue, string logicEntityID, AsyncCallback callback, object object);

	// RVA: 0x77BE710 Offset: 0x77BE710 VA: 0x77BE710 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
