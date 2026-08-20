using System;
using System.Collections.Generic;
using TaleWorlds.Localization.TextProcessor;

namespace TaleWorlds.Localization.Expressions
{
	// Token: 0x0200001D RID: 29
	internal class SelectionExpression : TextExpression
	{
		// Token: 0x060000CC RID: 204 RVA: 0x00004C64 File Offset: 0x00002E64
		public SelectionExpression(TextExpression selection, List<TextExpression> selectionExpressions)
		{
			this._selection = selection;
			this._selectionExpressions = selectionExpressions;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004C7C File Offset: 0x00002E7C
		internal override string EvaluateString(TextProcessingContext context, TextObject parent)
		{
			int num = base.EvaluateAsNumber(this._selection, context, parent);
			if (num >= 0 && num < this._selectionExpressions.Count)
			{
				return this._selectionExpressions[num].EvaluateString(context, parent);
			}
			return "";
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00004CC3 File Offset: 0x00002EC3
		internal override TokenType TokenType
		{
			get
			{
				return TokenType.SelectionExpression;
			}
		}

		// Token: 0x0400004B RID: 75
		private TextExpression _selection;

		// Token: 0x0400004C RID: 76
		private List<TextExpression> _selectionExpressions;
	}
}
