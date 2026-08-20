using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using TaleWorlds.Library;
using TaleWorlds.Localization.Expressions;

namespace TaleWorlds.Localization.TextProcessor
{
	// Token: 0x0200002C RID: 44
	public class TextProcessingContext
	{
		// Token: 0x0600012F RID: 303 RVA: 0x000065D3 File Offset: 0x000047D3
		internal void SetTextVariable(string variableName, TextObject data)
		{
			this._variables[variableName] = data;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000065E4 File Offset: 0x000047E4
		internal TextObject GetRawTextVariable(string variableName, TextObject parent)
		{
			TextObject result = null;
			if (parent != null && parent.GetVariableValue(variableName, out result))
			{
				return result;
			}
			if (!this._variables.ContainsKey(variableName))
			{
				return TextObject.GetEmpty();
			}
			return this._variables[variableName];
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000662C File Offset: 0x0000482C
		internal MultiStatement GetVariableValue(string variableName, TextObject parent)
		{
			TextObject textObject = null;
			MBTextModel mbtextModel = null;
			if (!(parent != null) || !parent.GetVariableValue(variableName, out textObject))
			{
				this._variables.TryGetValue(variableName, out textObject);
			}
			if (textObject != null)
			{
				mbtextModel = MBTextParser.Parse(MBTextManager.Tokenizer.Tokenize(textObject.ToStringWithoutClear()));
			}
			if (mbtextModel == null)
			{
				return null;
			}
			if (mbtextModel.RootExpressions.Count == 1 && mbtextModel.RootExpressions[0] is MultiStatement)
			{
				return new MultiStatement((mbtextModel.RootExpressions[0] as MultiStatement).SubStatements);
			}
			return new MultiStatement(mbtextModel.RootExpressions);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000066CC File Offset: 0x000048CC
		internal ValueTuple<TextObject, bool> GetVariableValueAsTextObject(string variableName, TextObject parent)
		{
			TextObject textObject = null;
			if (!TextObject.IsNullOrEmpty(parent))
			{
				if (parent.GetVariableValue(variableName, out textObject))
				{
					return new ValueTuple<TextObject, bool>(textObject, true);
				}
				textObject = TextProcessingContext.FindNestedFieldValue(MBTextManager.GetLocalizedText(parent.Value), variableName, parent);
				if (textObject != null && textObject.Length > 0)
				{
					return new ValueTuple<TextObject, bool>(textObject, true);
				}
			}
			if (!(textObject == null) && textObject.Length != 0)
			{
				return new ValueTuple<TextObject, bool>(textObject, true);
			}
			return new ValueTuple<TextObject, bool>(new TextObject("{=!}ERROR: " + variableName + " variable has not been set before.", null), false);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00006754 File Offset: 0x00004954
		internal MultiStatement GetArrayAccess(string variableName, int index)
		{
			string key = variableName + ":" + index;
			TextObject textObject;
			if (this._variables.TryGetValue(key, out textObject))
			{
				return new MultiStatement(MBTextParser.Parse(MBTextManager.Tokenizer.Tokenize(textObject.ToStringWithoutClear())).RootExpressions);
			}
			return null;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000067A4 File Offset: 0x000049A4
		private int CountMarkerOccurancesInString(string searchedIdentifier, TextObject parent)
		{
			Regex regex = new Regex("{." + searchedIdentifier + "}");
			TextObject to = parent;
			if (parent.IsLink)
			{
				string key = parent.Attributes.First((KeyValuePair<string, object> x) => !x.Key.Equals("LINK")).Key;
				parent.GetVariableValue(key, out to);
			}
			string input = MBTextManager.ProcessWithoutLanguageProcessor(to);
			if (regex.IsMatch(input))
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00006820 File Offset: 0x00004A20
		internal string GetParameterWithMarkerOccurance(string token, TextObject parent)
		{
			int num = token.IndexOf('!');
			if (num == -1)
			{
				return "";
			}
			string rawValue = token.Substring(0, num);
			string searchedIdentifier = token.Substring(num + 2, token.Length - num - 2);
			TextObject functionParamWithoutEvaluate = this.GetFunctionParamWithoutEvaluate(rawValue);
			TextObject textObject;
			if (((((parent != null) ? parent.Attributes : null) != null && parent.TryGetAttributesValue(functionParamWithoutEvaluate.ToStringWithoutClear(), out textObject)) || this._variables.TryGetValue(functionParamWithoutEvaluate.ToStringWithoutClear(), out textObject)) && textObject.Length > 0)
			{
				return this.CountMarkerOccurancesInString(searchedIdentifier, textObject).ToString();
			}
			return "";
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000068BC File Offset: 0x00004ABC
		internal string GetParameterWithMarkerOccurances(string token, TextObject parent)
		{
			int num = token.IndexOf('!');
			if (num == -1)
			{
				return "";
			}
			string rawValue = token.Substring(0, num);
			int num2 = token.IndexOf('[') + 1;
			int num3 = token.IndexOf(']');
			string[] array = token.Substring(num2, num3 - num2).Split(new char[]
			{
				','
			});
			TextObject functionParamWithoutEvaluate = this.GetFunctionParamWithoutEvaluate(rawValue);
			TextObject textObject;
			if (((((parent != null) ? parent.Attributes : null) != null && parent.TryGetAttributesValue(functionParamWithoutEvaluate.ToStringWithoutClear(), out textObject)) || this._variables.TryGetValue(functionParamWithoutEvaluate.ToStringWithoutClear(), out textObject)) && textObject.Length > 0)
			{
				foreach (string searchedIdentifier in array)
				{
					int num4 = this.CountMarkerOccurancesInString(searchedIdentifier, textObject);
					if (num4 > 0)
					{
						return num4.ToString();
					}
				}
				return "0";
			}
			return "";
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000699F File Offset: 0x00004B9F
		internal static bool IsDeclaration(string token)
		{
			return token.Length > 1 && token[0] == '@';
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000069B7 File Offset: 0x00004BB7
		internal static bool IsLinkToken(string token)
		{
			return token == ".link" || token == "LINK";
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000069D3 File Offset: 0x00004BD3
		internal static bool IsDeclarationFinalizer(string token)
		{
			return token.Length == 2 && (token[0] == '\\' || token[0] == '/') && token[1] == '@';
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00006A04 File Offset: 0x00004C04
		private static TextObject FindNestedFieldValue(string text, string identifier, TextObject parent)
		{
			string[] fieldNames = identifier.Split(new char[]
			{
				'.'
			}, StringSplitOptions.RemoveEmptyEntries);
			return new TextObject(TextProcessingContext.GetFieldValue(text, fieldNames, parent), null);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00006A34 File Offset: 0x00004C34
		[return: TupleElementNames(new string[]
		{
			"value",
			"doesValueExist"
		})]
		internal ValueTuple<TextObject, bool> GetQualifiedVariableValue(string token, TextObject parent)
		{
			int num = token.IndexOf('.');
			if (num == -1)
			{
				return this.GetVariableValueAsTextObject(token, parent);
			}
			string text = token.Substring(0, num);
			string text2 = token.Substring(num + 1, token.Length - (num + 1));
			TextObject parent2;
			if (((parent != null) ? parent.Attributes : null) != null && parent.TryGetAttributesValue(text, out parent2))
			{
				ValueTuple<TextObject, bool> qualifiedVariableValue = this.GetQualifiedVariableValue(text2, parent2);
				TextObject item = qualifiedVariableValue.Item1;
				bool item2 = qualifiedVariableValue.Item2;
				if (!item.IsEmpty())
				{
					return new ValueTuple<TextObject, bool>(item, item2);
				}
			}
			else
			{
				TextObject textObject;
				if (this._variables.TryGetValue(text, out textObject) && textObject.Length > 0)
				{
					return new ValueTuple<TextObject, bool>(TextProcessingContext.FindNestedFieldValue(MBTextManager.GetLocalizedText(textObject.Value), text2, textObject), true);
				}
				foreach (KeyValuePair<string, TextObject> keyValuePair in this._variables)
				{
					if (keyValuePair.Key == text && keyValuePair.Value.Attributes != null)
					{
						foreach (KeyValuePair<string, object> keyValuePair2 in keyValuePair.Value.Attributes)
						{
							if (keyValuePair2.Key == text2)
							{
								return new ValueTuple<TextObject, bool>(TextObject.TryGetOrCreateFromObject(keyValuePair2.Value), true);
							}
						}
					}
				}
			}
			return new ValueTuple<TextObject, bool>(TextObject.GetEmpty(), false);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00006BCC File Offset: 0x00004DCC
		private static string GetFieldValue(string text, string[] fieldNames, TextObject parent)
		{
			int i = 0;
			int num = 0;
			int num2 = 0;
			MBStringBuilder mbstringBuilder = default(MBStringBuilder);
			mbstringBuilder.Initialize(16, "GetFieldValue");
			bool flag = false;
			while (i < text.Length)
			{
				if (text[i] != '{')
				{
					if (num == fieldNames.Length && num2 == num)
					{
						mbstringBuilder.Append(text[i]);
					}
				}
				else
				{
					string text2 = TextProcessingContext.ReadFirstToken(text, ref i);
					if (TextProcessingContext.IsLinkToken(text2))
					{
						flag = true;
					}
					else if (TextProcessingContext.IsDeclarationFinalizer(text2))
					{
						num--;
						if (num2 > num)
						{
							num2 = num;
						}
					}
					else if (TextProcessingContext.IsDeclaration(text2))
					{
						string strB = text2.Substring(1);
						bool flag2 = num2 == num && num < fieldNames.Length && string.Compare(fieldNames[num], strB, StringComparison.InvariantCultureIgnoreCase) == 0;
						num++;
						if (flag2)
						{
							num2 = num;
						}
					}
					else if (flag)
					{
						TextObject value;
						if (parent.Attributes != null && parent.TryGetAttributesValue(text2, out value))
						{
							return TextProcessingContext.GetFieldValuesFromLinks(fieldNames, value, ref mbstringBuilder);
						}
					}
					else if (num == fieldNames.Length && num2 == num)
					{
						mbstringBuilder.Append<string>("{" + text2 + "}");
					}
				}
				i++;
			}
			return mbstringBuilder.ToStringAndRelease();
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00006CF4 File Offset: 0x00004EF4
		private static string GetFieldValuesFromLinks(string[] fieldNames, TextObject value, ref MBStringBuilder targetString)
		{
			TextObject value2;
			if (fieldNames.Length == 1 && value.TryGetAttributesValue(fieldNames[0], out value2))
			{
				targetString.Append<TextObject>(value2);
				return targetString.ToStringAndRelease();
			}
			targetString.Append<string>(TextProcessingContext.GetFieldValue(MBTextManager.GetLocalizedText(value.Value), fieldNames, null));
			return targetString.ToStringAndRelease();
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00006D44 File Offset: 0x00004F44
		internal static string ReadFirstToken(string text, ref int i)
		{
			int num = i;
			while (i < text.Length && text[i] != '}')
			{
				i++;
			}
			int num2 = i - num;
			return text.Substring(num + 1, num2 - 1);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00006D84 File Offset: 0x00004F84
		internal TextObject CallFunction(string functionName, List<TextExpression> functionParams, TextObject parent)
		{
			TextObject[] array = new TextObject[functionParams.Count];
			TextObject[] array2 = new TextObject[functionParams.Count];
			for (int i = 0; i < functionParams.Count; i++)
			{
				array[i] = new TextObject(functionParams[i].EvaluateString(this, parent), null);
				array2[i] = new TextObject(functionParams[i].RawValue, null);
			}
			this._curParams.Push(array);
			this._curParamsWithoutEvaluate.Push(array2);
			MBStringBuilder mbstringBuilder = default(MBStringBuilder);
			MBTextModel functionBody = this.GetFunctionBody(functionName);
			mbstringBuilder.Initialize(16, "CallFunction");
			if (functionBody != null)
			{
				using (List<TextExpression>.Enumerator enumerator = functionBody.RootExpressions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TextExpression textExpression = enumerator.Current;
						mbstringBuilder.Append<string>(textExpression.EvaluateString(this, parent));
					}
					goto IL_E7;
				}
			}
			if (array.Length != 0)
			{
				mbstringBuilder.Append<TextObject>(array[0]);
			}
			IL_E7:
			string value = mbstringBuilder.ToStringAndRelease();
			this._curParams.Pop();
			this._curParamsWithoutEvaluate.Pop();
			return new TextObject(value, null);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00006EB0 File Offset: 0x000050B0
		public void SetFunction(string functionName, MBTextModel functionBody)
		{
			this._functions[functionName] = functionBody;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00006EBF File Offset: 0x000050BF
		public void ResetFunctions()
		{
			this._functions.Clear();
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00006ECC File Offset: 0x000050CC
		public MBTextModel GetFunctionBody(string functionName)
		{
			MBTextModel result;
			this._functions.TryGetValue(functionName, out result);
			return result;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00006EEC File Offset: 0x000050EC
		public TextObject GetFunctionParam(string rawValue)
		{
			int num;
			if (!int.TryParse(rawValue.Substring(1), out num))
			{
				return TextObject.GetEmpty();
			}
			if (this._curParams.Count > 0 && this._curParams.Peek().Length > num)
			{
				return this._curParams.Peek()[num];
			}
			return new TextObject("Can't find parameter:" + rawValue, null);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00006F4C File Offset: 0x0000514C
		public TextObject GetFunctionParamWithoutEvaluate(string rawValue)
		{
			int num;
			if (!int.TryParse(rawValue.Substring(1), out num))
			{
				return TextObject.GetEmpty();
			}
			if (this._curParamsWithoutEvaluate.Count > 0 && this._curParamsWithoutEvaluate.Peek().Length > num)
			{
				return this._curParamsWithoutEvaluate.Peek()[num];
			}
			return new TextObject("Can't find parameter:" + rawValue, null);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00006FAC File Offset: 0x000051AC
		internal void ClearAll()
		{
			this._variables.Clear();
		}

		// Token: 0x04000066 RID: 102
		private readonly Dictionary<string, TextObject> _variables = new Dictionary<string, TextObject>(new CaseInsensitiveComparer());

		// Token: 0x04000067 RID: 103
		private readonly Dictionary<string, MBTextModel> _functions = new Dictionary<string, MBTextModel>();

		// Token: 0x04000068 RID: 104
		private readonly Stack<TextObject[]> _curParams = new Stack<TextObject[]>();

		// Token: 0x04000069 RID: 105
		private readonly Stack<TextObject[]> _curParamsWithoutEvaluate = new Stack<TextObject[]>();
	}
}
