using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x0200004A RID: 74
	public class ReferenceMBEvent<T1> : ReferenceIMBEvent<T1>, IMbEventBase
	{
		// Token: 0x060008A7 RID: 2215 RVA: 0x00027650 File Offset: 0x00025850
		public void AddNonSerializedListener(object owner, ReferenceAction<T1> action)
		{
			ReferenceMBEvent<T1>.EventHandlerRec<T1> eventHandlerRec = new ReferenceMBEvent<T1>.EventHandlerRec<T1>(owner, action);
			ReferenceMBEvent<T1>.EventHandlerRec<T1> nonSerializedListenerList = this._nonSerializedListenerList;
			this._nonSerializedListenerList = eventHandlerRec;
			eventHandlerRec.Next = nonSerializedListenerList;
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0002767A File Offset: 0x0002587A
		public void Invoke(ref T1 t1)
		{
			this.InvokeList(this._nonSerializedListenerList, ref t1);
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00027689 File Offset: 0x00025889
		private void InvokeList(ReferenceMBEvent<T1>.EventHandlerRec<T1> list, ref T1 t1)
		{
			while (list != null)
			{
				list.Action(ref t1);
				list = list.Next;
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x000276A4 File Offset: 0x000258A4
		public void ClearListeners(object o)
		{
			this.ClearListenerOfList(ref this._nonSerializedListenerList, o);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x000276B4 File Offset: 0x000258B4
		private void ClearListenerOfList(ref ReferenceMBEvent<T1>.EventHandlerRec<T1> list, object o)
		{
			ReferenceMBEvent<T1>.EventHandlerRec<T1> eventHandlerRec = list;
			while (eventHandlerRec != null && eventHandlerRec.Owner != o)
			{
				eventHandlerRec = eventHandlerRec.Next;
			}
			if (eventHandlerRec == null)
			{
				return;
			}
			ReferenceMBEvent<T1>.EventHandlerRec<T1> eventHandlerRec2 = list;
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

		// Token: 0x040002C0 RID: 704
		private ReferenceMBEvent<T1>.EventHandlerRec<T1> _nonSerializedListenerList;

		// Token: 0x02000534 RID: 1332
		internal class EventHandlerRec<TS>
		{
			// Token: 0x17000F35 RID: 3893
			// (get) Token: 0x06004F05 RID: 20229 RVA: 0x0018C2D2 File Offset: 0x0018A4D2
			// (set) Token: 0x06004F06 RID: 20230 RVA: 0x0018C2DA File Offset: 0x0018A4DA
			internal ReferenceAction<TS> Action { get; private set; }

			// Token: 0x17000F36 RID: 3894
			// (get) Token: 0x06004F07 RID: 20231 RVA: 0x0018C2E3 File Offset: 0x0018A4E3
			// (set) Token: 0x06004F08 RID: 20232 RVA: 0x0018C2EB File Offset: 0x0018A4EB
			internal object Owner { get; private set; }

			// Token: 0x06004F09 RID: 20233 RVA: 0x0018C2F4 File Offset: 0x0018A4F4
			public EventHandlerRec(object owner, ReferenceAction<TS> action)
			{
				this.Action = action;
				this.Owner = owner;
			}

			// Token: 0x040016DA RID: 5850
			public ReferenceMBEvent<T1>.EventHandlerRec<TS> Next;
		}
	}
}
