using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000050 RID: 80
	public class MbEvent<T1, T2> : IMbEvent<T1, T2>, IMbEventBase
	{
		// Token: 0x060008BC RID: 2236 RVA: 0x000278B0 File Offset: 0x00025AB0
		public void AddNonSerializedListener(object owner, Action<T1, T2> action)
		{
			MbEvent<T1, T2>.EventHandlerRec<T1, T2> eventHandlerRec = new MbEvent<T1, T2>.EventHandlerRec<T1, T2>(owner, action);
			MbEvent<T1, T2>.EventHandlerRec<T1, T2> nonSerializedListenerList = this._nonSerializedListenerList;
			this._nonSerializedListenerList = eventHandlerRec;
			eventHandlerRec.Next = nonSerializedListenerList;
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x000278DA File Offset: 0x00025ADA
		public void Invoke(T1 t1, T2 t2)
		{
			this.InvokeList(this._nonSerializedListenerList, t1, t2);
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x000278EA File Offset: 0x00025AEA
		private void InvokeList(MbEvent<T1, T2>.EventHandlerRec<T1, T2> list, T1 t1, T2 t2)
		{
			while (list != null)
			{
				list.Action(t1, t2);
				list = list.Next;
			}
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00027906 File Offset: 0x00025B06
		public void ClearListeners(object o)
		{
			this.ClearListenerOfList(ref this._nonSerializedListenerList, o);
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00027918 File Offset: 0x00025B18
		private void ClearListenerOfList(ref MbEvent<T1, T2>.EventHandlerRec<T1, T2> list, object o)
		{
			MbEvent<T1, T2>.EventHandlerRec<T1, T2> eventHandlerRec = list;
			while (eventHandlerRec != null && eventHandlerRec.Owner != o)
			{
				eventHandlerRec = eventHandlerRec.Next;
			}
			if (eventHandlerRec == null)
			{
				return;
			}
			MbEvent<T1, T2>.EventHandlerRec<T1, T2> eventHandlerRec2 = list;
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

		// Token: 0x040002C3 RID: 707
		private MbEvent<T1, T2>.EventHandlerRec<T1, T2> _nonSerializedListenerList;

		// Token: 0x02000537 RID: 1335
		internal class EventHandlerRec<TS, TQ>
		{
			// Token: 0x17000F3B RID: 3899
			// (get) Token: 0x06004F14 RID: 20244 RVA: 0x0018C37A File Offset: 0x0018A57A
			// (set) Token: 0x06004F15 RID: 20245 RVA: 0x0018C382 File Offset: 0x0018A582
			internal Action<TS, TQ> Action { get; private set; }

			// Token: 0x17000F3C RID: 3900
			// (get) Token: 0x06004F16 RID: 20246 RVA: 0x0018C38B File Offset: 0x0018A58B
			// (set) Token: 0x06004F17 RID: 20247 RVA: 0x0018C393 File Offset: 0x0018A593
			internal object Owner { get; private set; }

			// Token: 0x06004F18 RID: 20248 RVA: 0x0018C39C File Offset: 0x0018A59C
			public EventHandlerRec(object owner, Action<TS, TQ> action)
			{
				this.Action = action;
				this.Owner = owner;
			}

			// Token: 0x040016E3 RID: 5859
			public MbEvent<T1, T2>.EventHandlerRec<TS, TQ> Next;
		}
	}
}
