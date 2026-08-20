using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000048 RID: 72
	public class MbEvent<T> : IMbEvent<T>, IMbEventBase
	{
		// Token: 0x060008A0 RID: 2208 RVA: 0x00027588 File Offset: 0x00025788
		public void AddNonSerializedListener(object owner, Action<T> action)
		{
			MbEvent<T>.EventHandlerRec<T> eventHandlerRec = new MbEvent<T>.EventHandlerRec<T>(owner, action);
			MbEvent<T>.EventHandlerRec<T> nonSerializedListenerList = this._nonSerializedListenerList;
			this._nonSerializedListenerList = eventHandlerRec;
			eventHandlerRec.Next = nonSerializedListenerList;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x000275B2 File Offset: 0x000257B2
		public void Invoke(T t)
		{
			this.InvokeList(this._nonSerializedListenerList, t);
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x000275C1 File Offset: 0x000257C1
		private void InvokeList(MbEvent<T>.EventHandlerRec<T> list, T t)
		{
			while (list != null)
			{
				list.Action(t);
				list = list.Next;
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x000275DC File Offset: 0x000257DC
		public void ClearListeners(object o)
		{
			this.ClearListenerOfList(ref this._nonSerializedListenerList, o);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x000275EC File Offset: 0x000257EC
		private void ClearListenerOfList(ref MbEvent<T>.EventHandlerRec<T> list, object o)
		{
			MbEvent<T>.EventHandlerRec<T> eventHandlerRec = list;
			while (eventHandlerRec != null && eventHandlerRec.Owner != o)
			{
				eventHandlerRec = eventHandlerRec.Next;
			}
			if (eventHandlerRec == null)
			{
				return;
			}
			MbEvent<T>.EventHandlerRec<T> eventHandlerRec2 = list;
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

		// Token: 0x040002BF RID: 703
		private MbEvent<T>.EventHandlerRec<T> _nonSerializedListenerList;

		// Token: 0x02000533 RID: 1331
		internal class EventHandlerRec<TS>
		{
			// Token: 0x17000F33 RID: 3891
			// (get) Token: 0x06004F00 RID: 20224 RVA: 0x0018C29A File Offset: 0x0018A49A
			// (set) Token: 0x06004F01 RID: 20225 RVA: 0x0018C2A2 File Offset: 0x0018A4A2
			internal Action<TS> Action { get; private set; }

			// Token: 0x17000F34 RID: 3892
			// (get) Token: 0x06004F02 RID: 20226 RVA: 0x0018C2AB File Offset: 0x0018A4AB
			// (set) Token: 0x06004F03 RID: 20227 RVA: 0x0018C2B3 File Offset: 0x0018A4B3
			internal object Owner { get; private set; }

			// Token: 0x06004F04 RID: 20228 RVA: 0x0018C2BC File Offset: 0x0018A4BC
			public EventHandlerRec(object owner, Action<TS> action)
			{
				this.Action = action;
				this.Owner = owner;
			}

			// Token: 0x040016D7 RID: 5847
			public MbEvent<T>.EventHandlerRec<TS> Next;
		}
	}
}
