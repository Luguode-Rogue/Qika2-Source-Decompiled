using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000054 RID: 84
	public class MbEvent<T1, T2, T3, T4> : IMbEvent<T1, T2, T3, T4>, IMbEventBase
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x00027A48 File Offset: 0x00025C48
		public void AddNonSerializedListener(object owner, Action<T1, T2, T3, T4> action)
		{
			MbEvent<T1, T2, T3, T4>.EventHandlerRec<T1, T2, T3, T4> eventHandlerRec = new MbEvent<T1, T2, T3, T4>.EventHandlerRec<T1, T2, T3, T4>(owner, action);
			MbEvent<T1, T2, T3, T4>.EventHandlerRec<T1, T2, T3, T4> nonSerializedListenerList = this._nonSerializedListenerList;
			this._nonSerializedListenerList = eventHandlerRec;
			eventHandlerRec.Next = nonSerializedListenerList;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00027A72 File Offset: 0x00025C72
		public void Invoke(T1 t1, T2 t2, T3 t3, T4 t4)
		{
			this.InvokeList(this._nonSerializedListenerList, t1, t2, t3, t4);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00027A85 File Offset: 0x00025C85
		private void InvokeList(MbEvent<T1, T2, T3, T4>.EventHandlerRec<T1, T2, T3, T4> list, T1 t1, T2 t2, T3 t3, T4 t4)
		{
			while (list != null)
			{
				list.Action(t1, t2, t3, t4);
				list = list.Next;
			}
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00027AA5 File Offset: 0x00025CA5
		public void ClearListeners(object o)
		{
			this.ClearListenerOfList(ref this._nonSerializedListenerList, o);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00027AB4 File Offset: 0x00025CB4
		private void ClearListenerOfList(ref MbEvent<T1, T2, T3, T4>.EventHandlerRec<T1, T2, T3, T4> list, object o)
		{
			MbEvent<T1, T2, T3, T4>.EventHandlerRec<T1, T2, T3, T4> eventHandlerRec = list;
			while (eventHandlerRec != null && eventHandlerRec.Owner != o)
			{
				eventHandlerRec = eventHandlerRec.Next;
			}
			if (eventHandlerRec == null)
			{
				return;
			}
			MbEvent<T1, T2, T3, T4>.EventHandlerRec<T1, T2, T3, T4> eventHandlerRec2 = list;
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

		// Token: 0x040002C5 RID: 709
		private MbEvent<T1, T2, T3, T4>.EventHandlerRec<T1, T2, T3, T4> _nonSerializedListenerList;

		// Token: 0x02000539 RID: 1337
		internal class EventHandlerRec<TA, TB, TC, TD>
		{
			// Token: 0x17000F3F RID: 3903
			// (get) Token: 0x06004F1E RID: 20254 RVA: 0x0018C3EA File Offset: 0x0018A5EA
			// (set) Token: 0x06004F1F RID: 20255 RVA: 0x0018C3F2 File Offset: 0x0018A5F2
			internal Action<TA, TB, TC, TD> Action { get; private set; }

			// Token: 0x17000F40 RID: 3904
			// (get) Token: 0x06004F20 RID: 20256 RVA: 0x0018C3FB File Offset: 0x0018A5FB
			// (set) Token: 0x06004F21 RID: 20257 RVA: 0x0018C403 File Offset: 0x0018A603
			internal object Owner { get; private set; }

			// Token: 0x06004F22 RID: 20258 RVA: 0x0018C40C File Offset: 0x0018A60C
			public EventHandlerRec(object owner, Action<TA, TB, TC, TD> action)
			{
				this.Action = action;
				this.Owner = owner;
			}

			// Token: 0x040016E9 RID: 5865
			public MbEvent<T1, T2, T3, T4>.EventHandlerRec<TA, TB, TC, TD> Next;
		}
	}
}
