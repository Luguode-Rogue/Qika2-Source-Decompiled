using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000052 RID: 82
	public class MbEvent<T1, T2, T3> : IMbEvent<T1, T2, T3>, IMbEventBase
	{
		// Token: 0x060008C3 RID: 2243 RVA: 0x0002797C File Offset: 0x00025B7C
		public void AddNonSerializedListener(object owner, Action<T1, T2, T3> action)
		{
			MbEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> eventHandlerRec = new MbEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3>(owner, action);
			MbEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> nonSerializedListenerList = this._nonSerializedListenerList;
			this._nonSerializedListenerList = eventHandlerRec;
			eventHandlerRec.Next = nonSerializedListenerList;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x000279A6 File Offset: 0x00025BA6
		public void Invoke(T1 t1, T2 t2, T3 t3)
		{
			this.InvokeList(this._nonSerializedListenerList, t1, t2, t3);
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x000279B7 File Offset: 0x00025BB7
		private void InvokeList(MbEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> list, T1 t1, T2 t2, T3 t3)
		{
			while (list != null)
			{
				list.Action(t1, t2, t3);
				list = list.Next;
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x000279D5 File Offset: 0x00025BD5
		public void ClearListeners(object o)
		{
			this.ClearListenerOfList(ref this._nonSerializedListenerList, o);
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x000279E4 File Offset: 0x00025BE4
		private void ClearListenerOfList(ref MbEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> list, object o)
		{
			MbEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> eventHandlerRec = list;
			while (eventHandlerRec != null && eventHandlerRec.Owner != o)
			{
				eventHandlerRec = eventHandlerRec.Next;
			}
			if (eventHandlerRec == null)
			{
				return;
			}
			MbEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> eventHandlerRec2 = list;
			if (eventHandlerRec2 == eventHandlerRec)
			{
				list = eventHandlerRec2.Next;
				return;
			}
			while (eventHandlerRec2 != null)
			{
				if (eventHandlerRec2.Next == eventHandlerRec)
				{
					eventHandlerRec2.Next = eventHandlerRec.Next;
				}
				else
				{
					eventHandlerRec2 = eventHandlerRec2.Next;
				}
			}
		}

		// Token: 0x040002C4 RID: 708
		private MbEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> _nonSerializedListenerList;

		// Token: 0x02000538 RID: 1336
		internal class EventHandlerRec<TS, TQ, TR>
		{
			// Token: 0x17000F3D RID: 3901
			// (get) Token: 0x06004F19 RID: 20249 RVA: 0x0018C3B2 File Offset: 0x0018A5B2
			// (set) Token: 0x06004F1A RID: 20250 RVA: 0x0018C3BA File Offset: 0x0018A5BA
			internal Action<TS, TQ, TR> Action { get; private set; }

			// Token: 0x17000F3E RID: 3902
			// (get) Token: 0x06004F1B RID: 20251 RVA: 0x0018C3C3 File Offset: 0x0018A5C3
			// (set) Token: 0x06004F1C RID: 20252 RVA: 0x0018C3CB File Offset: 0x0018A5CB
			internal object Owner { get; private set; }

			// Token: 0x06004F1D RID: 20253 RVA: 0x0018C3D4 File Offset: 0x0018A5D4
			public EventHandlerRec(object owner, Action<TS, TQ, TR> action)
			{
				this.Action = action;
				this.Owner = owner;
			}

			// Token: 0x040016E6 RID: 5862
			public MbEvent<T1, T2, T3>.EventHandlerRec<TS, TQ, TR> Next;
		}
	}
}
