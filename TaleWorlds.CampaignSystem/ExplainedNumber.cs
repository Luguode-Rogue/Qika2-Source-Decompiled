using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x0200008B RID: 139
	public struct ExplainedNumber
	{
		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x00055174 File Offset: 0x00053374
		public float ResultNumber
		{
			get
			{
				return MathF.Clamp(this._unclampedResultNumber, this.LimitMinValue, this.LimitMaxValue);
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x0005518D File Offset: 0x0005338D
		public int RoundedResultNumber
		{
			get
			{
				return MathF.Round(this.ResultNumber);
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x0005519A File Offset: 0x0005339A
		// (set) Token: 0x0600118E RID: 4494 RVA: 0x000551A2 File Offset: 0x000533A2
		public float BaseNumber { get; private set; }

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x000551AB File Offset: 0x000533AB
		public bool IncludeDescriptions
		{
			get
			{
				return this._explainer != null;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x000551B6 File Offset: 0x000533B6
		public float LimitMinValue
		{
			get
			{
				if (this._limitMinValue == null)
				{
					return float.MinValue;
				}
				return this._limitMinValue.Value;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x000551D7 File Offset: 0x000533D7
		public float LimitMaxValue
		{
			get
			{
				if (this._limitMaxValue == null)
				{
					return float.MaxValue;
				}
				return this._limitMaxValue.Value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001192 RID: 4498 RVA: 0x000551F8 File Offset: 0x000533F8
		// (set) Token: 0x06001193 RID: 4499 RVA: 0x00055200 File Offset: 0x00053400
		public float SumOfFactors { get; private set; }

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x00055209 File Offset: 0x00053409
		private float _unclampedResultNumber
		{
			get
			{
				return this.BaseNumber + this.BaseNumber * this.SumOfFactors;
			}
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x00055220 File Offset: 0x00053420
		public ExplainedNumber(float baseNumber = 0f, bool includeDescriptions = false, TextObject baseText = null)
		{
			this.BaseNumber = baseNumber;
			this._explainer = (includeDescriptions ? new ExplainedNumber.StatExplainer() : null);
			this.SumOfFactors = 0f;
			this._limitMinValue = new float?(float.MinValue);
			this._limitMaxValue = new float?(float.MaxValue);
			if (this._explainer != null && !this.BaseNumber.ApproximatelyEqualsTo(0f, 1E-05f))
			{
				this._explainer.AddLine((baseText ?? ExplainedNumber.BaseText).ToString(), this.BaseNumber, ExplainedNumber.StatExplainer.OperationType.Base);
			}
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x000552B0 File Offset: 0x000534B0
		public string GetExplanations()
		{
			if (this._explainer == null)
			{
				return "";
			}
			MBStringBuilder mbstringBuilder = default(MBStringBuilder);
			mbstringBuilder.Initialize(16, "GetExplanations");
			foreach (ValueTuple<string, float> valueTuple in this._explainer.GetLines(this.BaseNumber, this._unclampedResultNumber, null, null, null))
			{
				string value = string.Format("{0} : {1}{2:0.##}\n", valueTuple.Item1, (valueTuple.Item2 > 0.001f) ? "+" : "", valueTuple.Item2);
				mbstringBuilder.Append<string>(value);
			}
			return mbstringBuilder.ToStringAndRelease();
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x0005537C File Offset: 0x0005357C
		[return: TupleElementNames(new string[]
		{
			"name",
			"number"
		})]
		public List<ValueTuple<string, float>> GetLines()
		{
			if (this._explainer == null)
			{
				return new List<ValueTuple<string, float>>();
			}
			return this._explainer.GetLines(this.BaseNumber, this._unclampedResultNumber, null, null, null);
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x000553A8 File Offset: 0x000535A8
		public void AddFromExplainedNumber(ExplainedNumber explainedNumber, TextObject baseText)
		{
			if (explainedNumber._explainer != null && this._explainer != null)
			{
				TextObject textObject = new TextObject("{=HKoLNyIm}{BASE} Maximum", null);
				TextObject textObject2 = new TextObject("{=0Fliz2vk}{BASE} Minimum", null);
				textObject.SetTextVariable("BASE", baseText);
				textObject2.SetTextVariable("BASE", baseText);
				foreach (ValueTuple<string, float> valueTuple in explainedNumber._explainer.GetLines(explainedNumber.BaseNumber, explainedNumber._unclampedResultNumber, baseText, textObject, textObject2))
				{
					this._explainer.AddLine(valueTuple.Item1, valueTuple.Item2, ExplainedNumber.StatExplainer.OperationType.Add);
				}
			}
			this.BaseNumber += explainedNumber.ResultNumber;
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x00055480 File Offset: 0x00053680
		public void SubtractFromExplainedNumber(ExplainedNumber explainedNumber, TextObject baseText)
		{
			if (explainedNumber._explainer != null && this._explainer != null)
			{
				TextObject textObject = new TextObject("{=HKoLNyIm}{BASE} Maximum", null);
				TextObject textObject2 = new TextObject("{=0Fliz2vk}{BASE} Minimum", null);
				textObject.SetTextVariable("BASE", baseText);
				textObject2.SetTextVariable("BASE", baseText);
				foreach (ValueTuple<string, float> valueTuple in explainedNumber._explainer.GetLines(explainedNumber.BaseNumber, explainedNumber._unclampedResultNumber, baseText, textObject, textObject2))
				{
					this._explainer.AddLine(valueTuple.Item1, -valueTuple.Item2, ExplainedNumber.StatExplainer.OperationType.Add);
				}
			}
			this.BaseNumber -= explainedNumber.ResultNumber;
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x00055558 File Offset: 0x00053758
		public void Add(float value, TextObject description = null, TextObject variable = null)
		{
			if (value.ApproximatelyEqualsTo(0f, 1E-05f))
			{
				return;
			}
			this.BaseNumber += value;
			if (this._explainer != null && description != null && !value.ApproximatelyEqualsTo(0f, 1E-05f))
			{
				if (variable != null)
				{
					description.SetTextVariable("A0", variable);
				}
				this._explainer.AddLine(description.ToString(), value, ExplainedNumber.StatExplainer.OperationType.Add);
			}
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x000555D4 File Offset: 0x000537D4
		public void AddFactor(float value, TextObject description = null)
		{
			if (value.ApproximatelyEqualsTo(0f, 1E-05f))
			{
				return;
			}
			this.SumOfFactors += value;
			if (description != null && this._explainer != null && !value.ApproximatelyEqualsTo(0f, 1E-05f))
			{
				this._explainer.AddLine(description.ToString(), MathF.Round(value, 3) * 100f, ExplainedNumber.StatExplainer.OperationType.Multiply);
			}
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x00055644 File Offset: 0x00053844
		public void LimitMin(float minValue)
		{
			this._limitMinValue = new float?(minValue);
			if (this._explainer != null)
			{
				this._explainer.AddLine(ExplainedNumber.LimitMinText.ToString(), minValue, ExplainedNumber.StatExplainer.OperationType.LimitMin);
			}
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x00055671 File Offset: 0x00053871
		public void LimitMax(float maxValue, TextObject description = null)
		{
			this._limitMaxValue = new float?(maxValue);
			if (this._explainer != null)
			{
				this._explainer.AddLine((description ?? ExplainedNumber.LimitMaxText).ToString(), maxValue, ExplainedNumber.StatExplainer.OperationType.LimitMax);
			}
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x000556A3 File Offset: 0x000538A3
		public void Clamp(float minValue, float maxValue)
		{
			this.LimitMin(minValue);
			this.LimitMax(maxValue, null);
		}

		// Token: 0x0400056C RID: 1388
		private static readonly TextObject LimitMinText = new TextObject("{=GNalaRaN}Minimum", null);

		// Token: 0x0400056D RID: 1389
		private static readonly TextObject LimitMaxText = new TextObject("{=cfjTtxWv}Maximum", null);

		// Token: 0x0400056E RID: 1390
		private static readonly TextObject BaseText = new TextObject("{=basevalue}Base", null);

		// Token: 0x04000570 RID: 1392
		private float? _limitMinValue;

		// Token: 0x04000571 RID: 1393
		private float? _limitMaxValue;

		// Token: 0x04000572 RID: 1394
		private ExplainedNumber.StatExplainer _explainer;

		// Token: 0x0200056D RID: 1389
		private class StatExplainer
		{
			// Token: 0x17000F5A RID: 3930
			// (get) Token: 0x06005003 RID: 20483 RVA: 0x0018DF22 File Offset: 0x0018C122
			// (set) Token: 0x06005004 RID: 20484 RVA: 0x0018DF2A File Offset: 0x0018C12A
			public List<ExplainedNumber.StatExplainer.ExplanationLine> Lines { get; private set; } = new List<ExplainedNumber.StatExplainer.ExplanationLine>();

			// Token: 0x17000F5B RID: 3931
			// (get) Token: 0x06005005 RID: 20485 RVA: 0x0018DF33 File Offset: 0x0018C133
			// (set) Token: 0x06005006 RID: 20486 RVA: 0x0018DF3B File Offset: 0x0018C13B
			public ExplainedNumber.StatExplainer.ExplanationLine? BaseLine { get; private set; }

			// Token: 0x17000F5C RID: 3932
			// (get) Token: 0x06005007 RID: 20487 RVA: 0x0018DF44 File Offset: 0x0018C144
			// (set) Token: 0x06005008 RID: 20488 RVA: 0x0018DF4C File Offset: 0x0018C14C
			public ExplainedNumber.StatExplainer.ExplanationLine? LimitMinLine { get; private set; }

			// Token: 0x17000F5D RID: 3933
			// (get) Token: 0x06005009 RID: 20489 RVA: 0x0018DF55 File Offset: 0x0018C155
			// (set) Token: 0x0600500A RID: 20490 RVA: 0x0018DF5D File Offset: 0x0018C15D
			public ExplainedNumber.StatExplainer.ExplanationLine? LimitMaxLine { get; private set; }

			// Token: 0x0600500B RID: 20491 RVA: 0x0018DF68 File Offset: 0x0018C168
			[return: TupleElementNames(new string[]
			{
				"name",
				"number"
			})]
			public List<ValueTuple<string, float>> GetLines(float baseNumber, float unclampedResultNumber, TextObject overrideBaseLineText = null, TextObject overrideMaximumLineText = null, TextObject overrideMinimumLineText = null)
			{
				List<ValueTuple<string, float>> list = new List<ValueTuple<string, float>>();
				if (this.BaseLine != null)
				{
					list.Add(new ValueTuple<string, float>((overrideBaseLineText != null) ? overrideBaseLineText.ToString() : this.BaseLine.Value.Name, this.BaseLine.Value.Number));
				}
				foreach (ExplainedNumber.StatExplainer.ExplanationLine explanationLine in this.Lines)
				{
					float num = explanationLine.Number;
					if (explanationLine.OperationType == ExplainedNumber.StatExplainer.OperationType.Multiply)
					{
						num = baseNumber * num * 0.01f;
					}
					list.Add(new ValueTuple<string, float>(explanationLine.Name, num));
				}
				if (this.LimitMinLine != null && this.LimitMinLine.Value.Number > unclampedResultNumber)
				{
					list.Add(new ValueTuple<string, float>((overrideMinimumLineText != null) ? overrideMinimumLineText.ToString() : this.LimitMinLine.Value.Name, this.LimitMinLine.Value.Number - unclampedResultNumber));
				}
				if (this.LimitMaxLine != null && this.LimitMaxLine.Value.Number < unclampedResultNumber)
				{
					list.Add(new ValueTuple<string, float>((overrideMaximumLineText != null) ? overrideMaximumLineText.ToString() : this.LimitMaxLine.Value.Name, this.LimitMaxLine.Value.Number - unclampedResultNumber));
				}
				return list;
			}

			// Token: 0x0600500C RID: 20492 RVA: 0x0018E118 File Offset: 0x0018C318
			public void AddLine(string name, float number, ExplainedNumber.StatExplainer.OperationType opType)
			{
				ExplainedNumber.StatExplainer.ExplanationLine explanationLine = new ExplainedNumber.StatExplainer.ExplanationLine(name, number, opType);
				if (opType == ExplainedNumber.StatExplainer.OperationType.Add || opType == ExplainedNumber.StatExplainer.OperationType.Multiply)
				{
					int num = -1;
					for (int i = 0; i < this.Lines.Count; i++)
					{
						if (this.Lines[i].Name.Equals(name) && this.Lines[i].OperationType == opType)
						{
							num = i;
							break;
						}
					}
					if (num < 0)
					{
						this.Lines.Add(explanationLine);
						return;
					}
					explanationLine = new ExplainedNumber.StatExplainer.ExplanationLine(name, number + this.Lines[num].Number, opType);
					this.Lines[num] = explanationLine;
					return;
				}
				else
				{
					if (opType == ExplainedNumber.StatExplainer.OperationType.Base)
					{
						this.BaseLine = new ExplainedNumber.StatExplainer.ExplanationLine?(explanationLine);
						return;
					}
					if (opType == ExplainedNumber.StatExplainer.OperationType.LimitMin)
					{
						this.LimitMinLine = new ExplainedNumber.StatExplainer.ExplanationLine?(explanationLine);
						return;
					}
					if (opType == ExplainedNumber.StatExplainer.OperationType.LimitMax)
					{
						this.LimitMaxLine = new ExplainedNumber.StatExplainer.ExplanationLine?(explanationLine);
					}
					return;
				}
			}

			// Token: 0x020008FD RID: 2301
			public enum OperationType
			{
				// Token: 0x040026CA RID: 9930
				Base,
				// Token: 0x040026CB RID: 9931
				Add,
				// Token: 0x040026CC RID: 9932
				Multiply,
				// Token: 0x040026CD RID: 9933
				LimitMin,
				// Token: 0x040026CE RID: 9934
				LimitMax
			}

			// Token: 0x020008FE RID: 2302
			public readonly struct ExplanationLine
			{
				// Token: 0x06006CAC RID: 27820 RVA: 0x001DC0B6 File Offset: 0x001DA2B6
				public ExplanationLine(string name, float number, ExplainedNumber.StatExplainer.OperationType operationType)
				{
					this.Name = name;
					this.Number = number;
					this.OperationType = operationType;
				}

				// Token: 0x040026CF RID: 9935
				public readonly float Number;

				// Token: 0x040026D0 RID: 9936
				public readonly string Name;

				// Token: 0x040026D1 RID: 9937
				public readonly ExplainedNumber.StatExplainer.OperationType OperationType;
			}
		}
	}
}
