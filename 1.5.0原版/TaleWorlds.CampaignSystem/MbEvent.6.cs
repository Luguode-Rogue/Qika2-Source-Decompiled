using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000056 RID: 86
	public class MbEvent<T1, T2, T3, T4, T5> : IMbEvent<T1, T2, T3, T4, T5>, IMbEventBase
	{
		// Token: 0x060008D1 RID: 2257 RVA: 0x00027B18 File Offset: 0x00025D18
		public void AddNonSerializedListener(object owner, Action<T1, T2, T3, T4, T5> action)
		{
			MbEvent<T1, T2, T3, T4, T5>.EventHandlerRec<T1, T2, T3, T4, T5> eventHandlerRec = new MbEvent<T1, T2, T3, T4, T5>.EventHandlerRec<T1, T2, T3, T4, T5>(owner, action);
			MbEvent<T1, T2, T3, T4, T5>.EventHandlerRec<T1, T2, T3, T4, T5> nonSerializedListenerList = this._nonSerializedListenerList;
			this._nonSerializedListenerList = eventHandlerRec;
			eventHandlerRec.Next = nonSerializedListenerList;
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x00027B42 File Offset: 0x00025D42
		public void Invoke(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5)
		{
			this.InvokeList(this._nonSerializedListenerList, t1, t2, t3, t4, t5);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00027B57 File Offset: 0x00025D57
		private void InvokeList(MbEvent<T1, T2, T3, T4, T5>.EventHandlerRec<T1, T2, T3, T4, T5> list, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5)
		{
			while (list != null)
			{
				list.Action(t1, t2, t3, t4, t5);
				list = list.Next;
			}
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x00027B79 File Offset: 0x00025D79
		public void ClearListeners(object o)
		{
			this.ClearListenerOfList(ref this._nonSerializedListenerList, o);
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x00027B88 File Offset: 0x00025D88
		private void ClearListenerOfList(ref MbEvent<T1, T2, T3, T4, T5>.EventHandlerRec<T1, T2, T3, T4, T5> list, object o)
		{
			MbEvent<T1, T2, T3, T4, T5>.EventHandlerRec<T1, T2, T3, T4, T5> eventHandlerRec = list;
			while (eventHandlerRec != null && eventHandlerRec.Owner != o)
			{
				eventHandlerRec = eventHandlerRec.Next;
			}
			if (eventHandlerRec == null)
			{
				return;
			}
			MbEvent<T1, T2, T3, T4, T5>.EventHandlerRec<T1, T2, T3, T4, T5> eventHandlerRec2 = list;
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

		// Token: 0x040002C6 RID: 710
		private MbEvent<T1, T2, T3, T4, T5>.EventHandlerRec<T1, T2, T3, T4, T5> _nonSerializedListenerList;

		// Token: 0x0200053A RID: 1338
		internal class EventHandlerRec<TA, TB, TC, TD, TE>
		{
			// Token: 0x17000F41 RID: 3905
			// (get) Token: 0x06004F23 RID: 20259 RVA: 0x0018C422 File Offset: 0x0018A622
			// (set) Token: 0x06004F24 RID: 20260 RVA: 0x0018C42A File Offset: 0x0018A62A
			internal Action<TA, TB, TC, TD, TE> Action { get; private set; }

			// Token: 0x17000F42 RID: 3906
			// (get) Token: 0x06004F25 RID: 20261 RVA: 0x0018C433 File Offset: 0x0018A633
			// (set) Token: 0x06004F26 RID: 20262 RVA: 0x0018C43B File Offset: 0x0018A63B
			internal object Owner { get; private set; }

			// Token: 0x06004F27 RID: 20263 RVA: 0x0018C444 File Offset: 0x0018A644
			public EventHandlerRec(object owner, Action<TA, TB, TC, TD, TE> action)
			{
				this.Action = action;
				this.Owner = owner;
			}

			// Token: 0x040016EC RID: 5868
			public MbEvent<T1, T2, T3, T4, T5>.EventHandlerRec<TA, TB, TC, TD, TE> Next;
		}
	}
}
