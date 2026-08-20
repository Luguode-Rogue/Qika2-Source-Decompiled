using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Encyclopedia
{
	// Token: 0x02000159 RID: 345
	public class EncyclopediaHeroTraitVisualWidget : Widget
	{
		// Token: 0x06001258 RID: 4696 RVA: 0x00032AE3 File Offset: 0x00030CE3
		public EncyclopediaHeroTraitVisualWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x00032AEC File Offset: 0x00030CEC
		private void SetVisual(string traitCode, int value)
		{
			if (!string.IsNullOrEmpty(traitCode))
			{
				string name = string.Concat(new object[]
				{
					"SPGeneral\\SPTraits\\",
					traitCode.ToLower(),
					"_",
					value
				});
				base.Sprite = base.Context.SpriteData.GetSprite(name);
				base.Sprite = base.Context.SpriteData.GetSprite(name);
				if (value < 0)
				{
					base.Color = new Color(0.738f, 0.113f, 0.113f, 1f);
					return;
				}
				base.Color = new Color(0.992f, 0.75f, 0.33f, 1f);
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x0600125A RID: 4698 RVA: 0x00032BA3 File Offset: 0x00030DA3
		// (set) Token: 0x0600125B RID: 4699 RVA: 0x00032BAB File Offset: 0x00030DAB
		[Editor(false)]
		public string TraitId
		{
			get
			{
				return this._traitId;
			}
			set
			{
				if (this._traitId != value)
				{
					this._traitId = value;
					base.OnPropertyChanged<string>(value, "TraitId");
					this.SetVisual(value, this.TraitValue);
				}
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x00032BDB File Offset: 0x00030DDB
		// (set) Token: 0x0600125D RID: 4701 RVA: 0x00032BE3 File Offset: 0x00030DE3
		[Editor(false)]
		public int TraitValue
		{
			get
			{
				return this._traitValue;
			}
			set
			{
				if (this._traitValue != value)
				{
					this._traitValue = value;
					base.OnPropertyChanged(value, "TraitValue");
					this.SetVisual(this.TraitId, value);
				}
			}
		}

		// Token: 0x04000855 RID: 2133
		private string _traitId;

		// Token: 0x04000856 RID: 2134
		private int _traitValue;
	}
}
