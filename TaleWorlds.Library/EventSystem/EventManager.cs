using System;
using System.Collections.Generic;

namespace TaleWorlds.Library.EventSystem
{
	// Token: 0x020000B8 RID: 184
	public class EventManager
	{
		// Token: 0x060006E2 RID: 1762 RVA: 0x0001757D File Offset: 0x0001577D
		public EventManager()
		{
			this._eventsByType = new DictionaryByType();
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00017590 File Offset: 0x00015790
		public void RegisterEvent<T>(Action<T> eventObjType)
		{
			if (typeof(T).IsSubclassOf(typeof(EventBase)))
			{
				this._eventsByType.Add<T>(eventObjType);
				return;
			}
			Debug.FailedAssert("Events have to derived from EventSystemBase", "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\Base\\TaleWorlds.Library\\EventSystem\\EventManager.cs", "RegisterEvent", 31);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x000175D0 File Offset: 0x000157D0
		public void UnregisterEvent<T>(Action<T> eventObjType)
		{
			if (typeof(T).IsSubclassOf(typeof(EventBase)))
			{
				this._eventsByType.Remove<T>(eventObjType);
				return;
			}
			Debug.FailedAssert("Events have to derived from EventSystemBase", "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\Base\\TaleWorlds.Library\\EventSystem\\EventManager.cs", "UnregisterEvent", 48);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00017610 File Offset: 0x00015810
		public void TriggerEvent<T>(T eventObj)
		{
			this._eventsByType.InvokeActions<T>(eventObj);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0001761E File Offset: 0x0001581E
		public void Clear()
		{
			this._eventsByType.Clear();
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001762B File Offset: 0x0001582B
		public IDictionary<Type, object> GetCloneOfEventDictionary()
		{
			return this._eventsByType.GetClone();
		}

		// Token: 0x0400021F RID: 543
		private readonly DictionaryByType _eventsByType;
	}
}
