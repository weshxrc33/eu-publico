// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IBigEventMissionData : IComparable<IBigEventMissionData> // TypeDefIndex: 14755
{

	// Properties
	public abstract IBigEventMissionData.EMissionType type { get; }
	public abstract uint activity_id { get; }
	public abstract EActivity.State state { get; }
	public abstract uint TodayTokenGetNum { get; }
	public abstract uint TodayTokenLimitNum { get; }

	// Methods

	//  Slot: 0
	public abstract IBigEventMissionData.EMissionType get_type();

	//  Slot: 1
	public abstract uint get_activity_id();

	//  Slot: 2
	public abstract EActivity.State get_state();

	//  Slot: 3
	public abstract void Refersh();

	//  Slot: 4
	public abstract uint get_TodayTokenGetNum();

	//  Slot: 5
	public abstract uint get_TodayTokenLimitNum();

	//  Slot: 6
	public abstract uint GetPercent();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMissionType // TypeDefIndex: 14754
{

	// Fields
	public int value__; // 0x0
	public const IBigEventMissionData.EMissionType BR = 0;
	public const IBigEventMissionData.EMissionType CS = 1;
	public const IBigEventMissionData.EMissionType LW = 2;
	public const IBigEventMissionData.EMissionType Daily = 3;
}
