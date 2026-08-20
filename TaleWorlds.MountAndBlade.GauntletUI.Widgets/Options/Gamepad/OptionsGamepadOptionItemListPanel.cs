using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Options.Gamepad
{
	// Token: 0x0200007C RID: 124
	public class OptionsGamepadOptionItemListPanel : ListPanel
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060006D4 RID: 1748 RVA: 0x00013EDC File Offset: 0x000120DC
		// (remove) Token: 0x060006D5 RID: 1749 RVA: 0x00013F14 File Offset: 0x00012114
		public event OptionsGamepadOptionItemListPanel.OnActionTextChangeEvent OnActionTextChanged;

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x00013F49 File Offset: 0x00012149
		// (set) Token: 0x060006D7 RID: 1751 RVA: 0x00013F51 File Offset: 0x00012151
		public OptionsGamepadKeyLocationWidget TargetKey { get; private set; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00013F5A File Offset: 0x0001215A
		// (set) Token: 0x060006D9 RID: 1753 RVA: 0x00013F62 File Offset: 0x00012162
		public string ActionText
		{
			get
			{
				return this._actionText;
			}
			set
			{
				if (this._actionText != value)
				{
					this._actionText = value;
					OptionsGamepadOptionItemListPanel.OnActionTextChangeEvent onActionTextChanged = this.OnActionTextChanged;
					if (onActionTextChanged == null)
					{
						return;
					}
					onActionTextChanged();
				}
			}
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00013F89 File Offset: 0x00012189
		public OptionsGamepadOptionItemListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00013F92 File Offset: 0x00012192
		public void SetKeyProperties(OptionsGamepadKeyLocationWidget currentTarget, Widget parentAreaWidget)
		{
			this.TargetKey = currentTarget;
			this.TargetKey.SetKeyProperties(this.ActionText, parentAreaWidget);
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00013FAD File Offset: 0x000121AD
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x00013FB5 File Offset: 0x000121B5
		public int KeyId
		{
			get
			{
				return this._keyId;
			}
			set
			{
				if (value != this._keyId)
				{
					this._keyId = value;
				}
			}
		}

		// Token: 0x040002F1 RID: 753
		private string _actionText;

		// Token: 0x040002F2 RID: 754
		private int _keyId;

		// Token: 0x020001B1 RID: 433
		// (Invoke) Token: 0x0600152E RID: 5422
		public delegate void OnActionTextChangeEvent();
	}
}
