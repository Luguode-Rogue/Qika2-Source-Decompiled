using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace NavalDLC.GauntletUI.Widgets.Widgets
{
	// Token: 0x02000006 RID: 6
	public class PortPieceTooltipPropertiesListPanel : ListPanel
	{
		// Token: 0x0600001E RID: 30 RVA: 0x000025E7 File Offset: 0x000007E7
		public PortPieceTooltipPropertiesListPanel(UIContext context) : base(context)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000025F8 File Offset: 0x000007F8
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (base.ChildCount == 0 || !this._isDirty)
			{
				return;
			}
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < base.ChildCount; i++)
			{
				TextWidget textWidget = base.Children[i].Children[0] as TextWidget;
				TextWidget textWidget2 = base.Children[i].Children[1] as TextWidget;
				float num3 = this.GetWordWidth(textWidget.Text, textWidget.Brush) * base._scaleToUse + textWidget.ScaledMarginLeft + textWidget.ScaledMarginRight;
				float num4 = this.GetWordWidth(textWidget2.Text, textWidget2.Brush) * base._scaleToUse + textWidget2.ScaledMarginLeft + textWidget2.ScaledMarginRight;
				if (num < num3)
				{
					num = num3;
				}
				if (num2 < num4)
				{
					num2 = num4;
				}
			}
			float num5 = 0.5f;
			if (num2 > 0f || num > 0f)
			{
				num5 = num2 / (num2 + num);
			}
			for (int j = 0; j < base.ChildCount; j++)
			{
				TextWidget textWidget3 = base.Children[j].Children[0] as TextWidget;
				TextWidget textWidget4 = base.Children[j].Children[1] as TextWidget;
				textWidget3.WidthSizePolicy = SizePolicy.StretchToParent;
				textWidget4.WidthSizePolicy = SizePolicy.Fixed;
				textWidget4.ScaledSuggestedWidth = base.Size.X * num5;
				textWidget4.MinWidth = base.Size.X * 1f / 6f * base._inverseScaleToUse;
				textWidget4.MaxWidth = base.Size.X * 2f / 3f * base._inverseScaleToUse;
				if (textWidget4.IsHidden)
				{
					textWidget3.Brush.TextHorizontalAlignment = TextHorizontalAlignment.Center;
					textWidget3.Brush.TextColorFactor = 0.85f;
					textWidget3.MarginRight = 0f;
				}
			}
			this._isDirty = false;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000027FB File Offset: 0x000009FB
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			this._isDirty = true;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000280B File Offset: 0x00000A0B
		protected override void OnAfterChildRemoved(Widget child, int previousIndexOfChild)
		{
			base.OnAfterChildRemoved(child, previousIndexOfChild);
			this._isDirty = true;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000281C File Offset: 0x00000A1C
		private float GetWordWidth(string word, Brush brush)
		{
			float num = 0f;
			for (int i = 0; i < word.Length; i++)
			{
				num += this.GetCharacterWidth(word[i], brush);
			}
			return num;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002854 File Offset: 0x00000A54
		private float GetCharacterWidth(char character, Brush brush)
		{
			FontFactory fontFactory = base.Context.FontFactory;
			string englishFontName;
			if (brush == null)
			{
				englishFontName = null;
			}
			else
			{
				Font font = brush.Font;
				englishFontName = ((font != null) ? font.Name : null);
			}
			Font mappedFontForLocalization = fontFactory.GetMappedFontForLocalization(englishFontName);
			float result;
			if (!mappedFontForLocalization.Characters.ContainsKey((int)character))
			{
				Font font2 = base.Context.FontFactory.GetUsableFontForCharacter((int)character) ?? mappedFontForLocalization;
				float num = (float)brush.FontSize / (float)font2.Size;
				result = font2.GetCharacterWidth(character, 0.5f) * num;
			}
			else
			{
				float num = (float)brush.FontSize / (float)mappedFontForLocalization.Size;
				result = mappedFontForLocalization.GetCharacterWidth(character, 0.5f) * num;
			}
			return result;
		}

		// Token: 0x0400000D RID: 13
		private bool _isDirty = true;
	}
}
