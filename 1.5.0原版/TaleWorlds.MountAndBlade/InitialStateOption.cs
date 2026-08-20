using System;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000243 RID: 579
	public class InitialStateOption
	{
		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06002198 RID: 8600 RVA: 0x00076B9E File Offset: 0x00074D9E
		// (set) Token: 0x06002199 RID: 8601 RVA: 0x00076BA6 File Offset: 0x00074DA6
		public int OrderIndex { get; private set; }

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x0600219A RID: 8602 RVA: 0x00076BAF File Offset: 0x00074DAF
		// (set) Token: 0x0600219B RID: 8603 RVA: 0x00076BB7 File Offset: 0x00074DB7
		public TextObject Name { get; private set; }

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x0600219C RID: 8604 RVA: 0x00076BC0 File Offset: 0x00074DC0
		// (set) Token: 0x0600219D RID: 8605 RVA: 0x00076BC8 File Offset: 0x00074DC8
		public string Id { get; private set; }

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x0600219E RID: 8606 RVA: 0x00076BD1 File Offset: 0x00074DD1
		// (set) Token: 0x0600219F RID: 8607 RVA: 0x00076BD9 File Offset: 0x00074DD9
		public Func<bool> IsHidden { get; private set; }

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060021A0 RID: 8608 RVA: 0x00076BE2 File Offset: 0x00074DE2
		// (set) Token: 0x060021A1 RID: 8609 RVA: 0x00076BEA File Offset: 0x00074DEA
		public Func<ValueTuple<bool, TextObject>> IsDisabledAndReason { get; private set; }

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060021A2 RID: 8610 RVA: 0x00076BF3 File Offset: 0x00074DF3
		// (set) Token: 0x060021A3 RID: 8611 RVA: 0x00076BFB File Offset: 0x00074DFB
		public TextObject EnabledHint { get; private set; }

		// Token: 0x060021A4 RID: 8612 RVA: 0x00076C04 File Offset: 0x00074E04
		public InitialStateOption(string id, TextObject name, int orderIndex, Action action, Func<ValueTuple<bool, TextObject>> isDisabledAndReason, TextObject enabledHint = null, Func<bool> isHidden = null)
		{
			this.Name = name;
			this.Id = id;
			this.OrderIndex = orderIndex;
			this._action = action;
			this.IsHidden = isHidden;
			this.IsDisabledAndReason = isDisabledAndReason;
			this.EnabledHint = enabledHint;
			TextObject item = this.IsDisabledAndReason().Item2;
			string.IsNullOrEmpty((item != null) ? item.ToString() : null);
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x00076C6E File Offset: 0x00074E6E
		public void DoAction()
		{
			Action action = this._action;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x04000CE9 RID: 3305
		private Action _action;
	}
}
