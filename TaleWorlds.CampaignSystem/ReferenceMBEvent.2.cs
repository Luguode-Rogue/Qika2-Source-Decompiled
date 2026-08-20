using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x0200004C RID: 76
	public class ReferenceMBEvent<T1, T2> : ReferenceIMBEvent<T1, T2>, IMbEventBase
	{
		// Token: 0x060008AE RID: 2222 RVA: 0x00027718 File Offset: 0x00025918
		public void AddNonSerializedListener(object owner, ReferenceAction<T1, T2> action)
		{
			ReferenceMBEvent<T1, T2>.EventHandlerRec<T1, T2> eventHandlerRec = new ReferenceMBEvent<T1, T2>.EventHandlerRec<T1, T2>(owner, action);
			ReferenceMBEvent<T1, T2>.EventHandlerRec<T1, T2> nonSerializedListenerList = this._nonSerializedListenerList;
			this._nonSerializedListenerList = eventHandlerRec;
			eventHandlerRec.Next = nonSerializedListenerList;
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00027742 File Offset: 0x00025942
		public void Invoke(T1 t1, ref T2 t2)
		{
			this.InvokeList(this._nonSerializedListenerList, t1, ref t2);
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00027752 File Offset: 0x00025952
		private void InvokeList(ReferenceMBEvent<T1, T2>.EventHandlerRec<T1, T2> list, T1 t1, ref T2 t2)
		{
			while (list != null)
			{
				list.Action(t1, ref t2);
				list = list.Next;
			}
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0002776E File Offset: 0x0002596E
		public void ClearListeners(object o)
		{
			this.ClearListenerOfList(ref this._nonSerializedListenerList, o);
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00027780 File Offset: 0x00025980
		private void ClearListenerOfList(ref ReferenceMBEvent<T1, T2>.EventHandlerRec<T1, T2> list, object o)
		{
			ReferenceMBEvent<T1, T2>.EventHandlerRec<T1, T2> eventHandlerRec = list;
			while (eventHandlerRec != null && eventHandlerRec.Owner != o)
			{
				eventHandlerRec = eventHandlerRec.Next;
			}
			if (eventHandlerRec == null)
			{
				return;
			}
			ReferenceMBEvent<T1, T2>.EventHandlerRec<T1, T2> eventHandlerRec2 = list;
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

		// Token: 0x040002C1 RID: 705
		private ReferenceMBEvent<T1, T2>.EventHandlerRec<T1, T2> _nonSerializedListenerList;

		// Token: 0x02000535 RID: 1333
		internal class EventHandlerRec<TS, TQ>
		{
			// Token: 0x17000F37 RID: 3895
			// (get) Token: 0x06004F0A RID: 20234 RVA: 0x0018C30A File Offset: 0x0018A50A
			// (set) Token: 0x06004F0B RID: 20235 RVA: 0x0018C312 File Offset: 0x0018A512
			internal ReferenceAction<TS, TQ> Action { get; private set; }

			// Token: 0x17000F38 RID: 3896
			// (get) Token: 0x06004F0C RID: 20236 RVA: 0x0018C31B File Offset: 0x0018A51B
			// (set) Token: 0x06004F0D RID: 20237 RVA: 0x0018C323 File Offset: 0x0018A523
			internal object Owner { get; private set; }

			// Token: 0x06004F0E RID: 20238 RVA: 0x0018C32C File Offset: 0x0018A52C
			public EventHandlerRec(object owner, ReferenceAction<TS, TQ> action)
			{
				this.Action = action;
				this.Owner = owner;
			}

			// Token: 0x040016DD RID: 5853
			public ReferenceMBEvent<T1, T2>.EventHandlerRec<TS, TQ> Next;
		}
	}
}
