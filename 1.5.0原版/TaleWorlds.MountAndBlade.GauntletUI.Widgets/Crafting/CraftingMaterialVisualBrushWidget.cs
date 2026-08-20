using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Crafting
{
	// Token: 0x02000166 RID: 358
	public class CraftingMaterialVisualBrushWidget : BrushWidget
	{
		// Token: 0x060012F2 RID: 4850 RVA: 0x0003402B File Offset: 0x0003222B
		public CraftingMaterialVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x0003403B File Offset: 0x0003223B
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._visualDirty)
			{
				this.UpdateVisual();
				this._visualDirty = false;
			}
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x0003405C File Offset: 0x0003225C
		private void UpdateVisual()
		{
			this.RegisterBrushStatesOfWidget();
			string text = this.MaterialType;
			if (this.IsBig)
			{
				text += "Big";
			}
			this.SetState(text);
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x00034091 File Offset: 0x00032291
		// (set) Token: 0x060012F6 RID: 4854 RVA: 0x00034099 File Offset: 0x00032299
		public string MaterialType
		{
			get
			{
				return this._materialType;
			}
			set
			{
				if (this._materialType != value)
				{
					this._materialType = value;
					this._visualDirty = true;
				}
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x000340B7 File Offset: 0x000322B7
		// (set) Token: 0x060012F8 RID: 4856 RVA: 0x000340BF File Offset: 0x000322BF
		public bool IsBig
		{
			get
			{
				return this._isBig;
			}
			set
			{
				if (this._isBig != value)
				{
					this._isBig = value;
					this._visualDirty = true;
				}
			}
		}

		// Token: 0x04000899 RID: 2201
		private bool _visualDirty = true;

		// Token: 0x0400089A RID: 2202
		private string _materialType;

		// Token: 0x0400089B RID: 2203
		private bool _isBig;
	}
}
