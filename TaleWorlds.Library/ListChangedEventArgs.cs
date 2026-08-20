using System;

namespace TaleWorlds.Library
{
	// Token: 0x0200005B RID: 91
	public class ListChangedEventArgs : EventArgs
	{
		// Token: 0x0600029E RID: 670 RVA: 0x00007D50 File Offset: 0x00005F50
		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex)
		{
			this.ListChangedType = listChangedType;
			this.NewIndex = newIndex;
			this.OldIndex = -1;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00007D6D File Offset: 0x00005F6D
		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, int oldIndex)
		{
			this.ListChangedType = listChangedType;
			this.NewIndex = newIndex;
			this.OldIndex = oldIndex;
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00007D8A File Offset: 0x00005F8A
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x00007D92 File Offset: 0x00005F92
		public ListChangedType ListChangedType { get; private set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00007D9B File Offset: 0x00005F9B
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x00007DA3 File Offset: 0x00005FA3
		public int NewIndex { get; private set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x00007DAC File Offset: 0x00005FAC
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x00007DB4 File Offset: 0x00005FB4
		public int OldIndex { get; private set; }
	}
}
