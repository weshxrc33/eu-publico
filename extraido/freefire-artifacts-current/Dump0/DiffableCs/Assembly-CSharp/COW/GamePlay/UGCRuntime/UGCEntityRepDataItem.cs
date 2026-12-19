// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCEntityRepDataItem : IUGCObjectPoolItem // TypeDefIndex: 38219
{

	// Fields
	public UGCEntityRepData owner; // 0x10
	private UGCRuntime ugcRuntime; // 0x18
	public bool onlyServer; // 0x20
	public long propID; // 0x28
	private long typeID; // 0x30
	private UGCSimpleValue value; // 0x38
	private UGCSimpleValue tempValueContainer; // 0x40
	public bool isDirty; // 0x48
	public int flag; // 0x4C
	public bool isDefaultValue; // 0x50

	// Methods

	// RVA: 0x6ED6850 Offset: 0x6ED6850 VA: 0x6ED6850
	public UGCEntityRepDataItem Create(UGCRuntime runtime, UGCEntityRepData parent, long propID, long typeID, bool onlyServer, UGCVarValueDataV2 value) { }

	// RVA: 0x6ED6F9C Offset: 0x6ED6F9C VA: 0x6ED6F9C
	public void LoadFromVarValueData(UGCRuntime runtime, long typeID, UGCVarValueDataV2 varData) { }

	// RVA: 0x6ED70C0 Offset: 0x6ED70C0 VA: 0x6ED70C0 Slot: 4
	public void Reset() { }

	// RVA: 0x6ED72C4 Offset: 0x6ED72C4 VA: 0x6ED72C4 Slot: 3
	public override string ToString() { }

	// RVA: 0x6ED742C Offset: 0x6ED742C VA: 0x6ED742C
	private bool CheckIsDifferent(object oldObj, object newObj) { }

	// RVA: 0x6ED7584 Offset: 0x6ED7584 VA: 0x6ED7584
	private void RefreshDirty(bool isChanged) { }

	[IDTag(0)]
	// RVA: 0x6ED7740 Offset: 0x6ED7740 VA: 0x6ED7740
	public bool Set(UGCSimpleValue targetValue) { }

	[IDTag(1)]
	// RVA: 0x6ED77A8 Offset: 0x6ED77A8 VA: 0x6ED77A8
	public bool Set(UGCSimpleValue targetValue, bool skipLegalityCheck) { }

	// RVA: 0x6ED867C Offset: 0x6ED867C VA: 0x6ED867C
	private bool SetObj(object targetValue) { }

	// RVA: 0x6ED7BCC Offset: 0x6ED7BCC VA: 0x6ED7BCC
	private bool SetBool(bool targetValue) { }

	// RVA: 0x6ED7D2C Offset: 0x6ED7D2C VA: 0x6ED7D2C
	private bool SetInt(int targetValue) { }

	// RVA: 0x6ED7E90 Offset: 0x6ED7E90 VA: 0x6ED7E90
	private bool SetInt64(long targetValue) { }

	// RVA: 0x6ED7FF4 Offset: 0x6ED7FF4 VA: 0x6ED7FF4
	private bool SetFloat(float targetValue) { }

	// RVA: 0x6ED8184 Offset: 0x6ED8184 VA: 0x6ED8184
	private bool SetVector2(Vector2 targetValue) { }

	// RVA: 0x6ED8344 Offset: 0x6ED8344 VA: 0x6ED8344
	public bool SetVector3(Vector3 targetValue) { }

	// RVA: 0x6ED852C Offset: 0x6ED852C VA: 0x6ED852C
	public bool SetQuaternion(Quaternion targetValue) { }

	// RVA: 0x6ED9F5C Offset: 0x6ED9F5C VA: 0x6ED9F5C
	public bool SetLogicEntity(UGCLogicEntity targetValue) { }

	// RVA: 0x6EDA624 Offset: 0x6EDA624 VA: 0x6EDA624
	public UGCLogicEntity GetLogicEntity() { }

	// RVA: 0x6EDA760 Offset: 0x6EDA760 VA: 0x6EDA760
	public void SetFlag(UGCEntityRepDataItem.DataItemFlag df, bool value) { }

	// RVA: 0x6ED76D8 Offset: 0x6ED76D8 VA: 0x6ED76D8
	public bool GetFlag(UGCEntityRepDataItem.DataItemFlag df) { }

	// RVA: 0x6ED73D0 Offset: 0x6ED73D0 VA: 0x6ED73D0
	public object Get() { }

	// RVA: 0x6EDA800 Offset: 0x6EDA800 VA: 0x6EDA800
	public UGCSimpleValue GetRawValue() { }

	// RVA: 0x6EDA858 Offset: 0x6EDA858 VA: 0x6EDA858
	public UGCSimpleValue GetTempValueContainer() { }

	// RVA: 0x6EDA950 Offset: 0x6EDA950 VA: 0x6EDA950
	public void ResetDirty() { }

	// RVA: 0x6EDA9A8 Offset: 0x6EDA9A8 VA: 0x6EDA9A8
	public bool IsDirty() { }

	// RVA: 0x6EDAA08 Offset: 0x6EDAA08 VA: 0x6EDAA08
	public bool IsOnlyServer() { }

	// RVA: 0x6EDAA68 Offset: 0x6EDAA68 VA: 0x6EDAA68
	public long TypeID() { }

	// RVA: 0x6EDAAC0 Offset: 0x6EDAAC0 VA: 0x6EDAAC0
	public long PropID() { }

	[IDTag(1)]
	// RVA: 0x6ED8B28 Offset: 0x6ED8B28 VA: 0x6ED8B28
	public void AssignValue(object targetValue) { }

	[IDTag(2)]
	// RVA: 0x6EDAC6C Offset: 0x6EDAC6C VA: 0x6EDAC6C
	internal void AssignValue(MHDKAEGNGCO propValue) { }

	[IDTag(0)]
	// RVA: 0x6ED6C24 Offset: 0x6ED6C24 VA: 0x6ED6C24
	public void AssignValue(UGCVarValueDataV2 propValue, bool fromRuntime = true) { }

	// RVA: 0x6EDAB18 Offset: 0x6EDAB18 VA: 0x6EDAB18
	private void SetListDirtyNotifyBinding(object newValue) { }

	// RVA: 0x6EDB114 Offset: 0x6EDB114 VA: 0x6EDB114
	public void .ctor() { }

	// RVA: 0x6EDB11C Offset: 0x6EDB11C VA: 0x6EDB11C
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DataItemFlag // TypeDefIndex: 38218
{

	// Fields
	public int value__; // 0x0
	public const UGCEntityRepDataItem.DataItemFlag SKIP_SYNC = 0;
	public const UGCEntityRepDataItem.DataItemFlag SMOOTH = 1;
}
