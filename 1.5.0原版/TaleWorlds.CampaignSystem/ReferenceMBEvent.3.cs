using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x0200004E RID: 78
	public class ReferenceMBEvent<T1, T2, T3> : ReferenceIMBEvent<T1, T2, T3>, IMbEventBase
	{
		// Token: 0x060008B5 RID: 2229 RVA: 0x000277E4 File Offset: 0x000259E4
		public void AddNonSerializedListener(object owner, ReferenceAction<T1, T2, T3> action)
		{
			ReferenceMBEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> eventHandlerRec = new ReferenceMBEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3>(owner, action);
			ReferenceMBEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> nonSerializedListenerList = this._nonSerializedListenerList;
			this._nonSerializedListenerList = eventHandlerRec;
			eventHandlerRec.Next = nonSerializedListenerList;
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0002780E File Offset: 0x00025A0E
		public void Invoke(T1 t1, T2 t2, ref T3 t3)
		{
			this.InvokeList(this._nonSerializedListenerList, t1, t2, ref t3);
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0002781F File Offset: 0x00025A1F
		private void InvokeList(ReferenceMBEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> list, T1 t1, T2 t2, ref T3 t3)
		{
			while (list != null)
			{
				list.Action(t1, t2, ref t3);
				list = list.Next;
			}
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0002783D File Offset: 0x00025A3D
		public void ClearListeners(object o)
		{
			this.ClearListenerOfList(ref this._nonSerializedListenerList, o);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0002784C File Offset: 0x00025A4C
		private void ClearListenerOfList(ref ReferenceMBEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> list, object o)
		{
			ReferenceMBEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> eventHandlerRec = list;
			while (eventHandlerRec != null && eventHandlerRec.Owner != o)
			{
				eventHandlerRec = eventHandlerRec.Next;
			}
			if (eventHandlerRec == null)
			{
				return;
			}
			ReferenceMBEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> eventHandlerRec2 = list;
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

		// Token: 0x040002C2 RID: 706
		private ReferenceMBEvent<T1, T2, T3>.EventHandlerRec<T1, T2, T3> _nonSerializedListenerList;

		// Token: 0x02000536 RID: 1334
		internal class EventHandlerRec<TS, TQ, TR>
		{
			// Token: 0x17000F39 RID: 3897
			// (get) Token: 0x06004F0F RID: 20239 RVA: 0x0018C342 File Offset: 0x0018A542
			// (set) Token: 0x06004F10 RID: 20240 RVA: 0x0018C34A File Offset: 0x0018A54A
			internal ReferenceAction<TS, TQ, TR> Action { get; private set; }

			// Token: 0x17000F3A RID: 3898
			// (get) Token: 0x06004F11 RID: 20241 RVA: 0x0018C353 File Offset: 0x0018A553
			// (set) Token: 0x06004F12 RID: 20242 RVA: 0x0018C35B File Offset: 0x0018A55B
			internal object Owner { get; private set; }

			// Token: 0x06004F13 RID: 20243 RVA: 0x0018C364 File Offset: 0x0018A564
			public EventHandlerRec(object owner, ReferenceAction<TS, TQ, TR> action)
			{
				this.Action = action;
				this.Owner = owner;
			}

			// Token: 0x040016E0 RID: 5856
			public ReferenceMBEvent<T1, T2, T3>.EventHandlerRec<TS, TQ, TR> Next;
		}
	}
}
