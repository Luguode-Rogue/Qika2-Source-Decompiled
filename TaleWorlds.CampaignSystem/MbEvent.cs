using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x0200003D RID: 61
	public class MbEvent : IMbEvent
	{
		// Token: 0x060003F7 RID: 1015 RVA: 0x0001F66C File Offset: 0x0001D86C
		public void AddNonSerializedListener(object owner, Action action)
		{
			MbEvent.EventHandlerRec eventHandlerRec = new MbEvent.EventHandlerRec(owner, action);
			MbEvent.EventHandlerRec nonSerializedListenerList = this._nonSerializedListenerList;
			this._nonSerializedListenerList = eventHandlerRec;
			eventHandlerRec.Next = nonSerializedListenerList;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0001F696 File Offset: 0x0001D896
		public void Invoke()
		{
			this.InvokeList(this._nonSerializedListenerList);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0001F6A4 File Offset: 0x0001D8A4
		private void InvokeList(MbEvent.EventHandlerRec list)
		{
			while (list != null)
			{
				list.Action();
				list = list.Next;
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0001F6BE File Offset: 0x0001D8BE
		public void ClearListeners(object o)
		{
			this.ClearListenerOfList(ref this._nonSerializedListenerList, o);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0001F6D0 File Offset: 0x0001D8D0
		private void ClearListenerOfList(ref MbEvent.EventHandlerRec list, object o)
		{
			MbEvent.EventHandlerRec eventHandlerRec = list;
			while (eventHandlerRec != null && eventHandlerRec.Owner != o)
			{
				eventHandlerRec = eventHandlerRec.Next;
			}
			if (eventHandlerRec == null)
			{
				return;
			}
			MbEvent.EventHandlerRec eventHandlerRec2 = list;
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

		// Token: 0x04000187 RID: 391
		private MbEvent.EventHandlerRec _nonSerializedListenerList;

		// Token: 0x0200052F RID: 1327
		internal class EventHandlerRec
		{
			// Token: 0x17000F2F RID: 3887
			// (get) Token: 0x06004ED7 RID: 20183 RVA: 0x0018BF12 File Offset: 0x0018A112
			// (set) Token: 0x06004ED8 RID: 20184 RVA: 0x0018BF1A File Offset: 0x0018A11A
			internal Action Action { get; private set; }

			// Token: 0x17000F30 RID: 3888
			// (get) Token: 0x06004ED9 RID: 20185 RVA: 0x0018BF23 File Offset: 0x0018A123
			// (set) Token: 0x06004EDA RID: 20186 RVA: 0x0018BF2B File Offset: 0x0018A12B
			internal object Owner { get; private set; }

			// Token: 0x06004EDB RID: 20187 RVA: 0x0018BF34 File Offset: 0x0018A134
			public EventHandlerRec(object owner, Action action)
			{
				this.Action = action;
				this.Owner = owner;
			}

			// Token: 0x040016B9 RID: 5817
			public MbEvent.EventHandlerRec Next;
		}
	}
}
