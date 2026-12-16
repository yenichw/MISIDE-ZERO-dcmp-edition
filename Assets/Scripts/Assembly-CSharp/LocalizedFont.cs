using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

internal static class LocalizedFont
{
	private static Font chineseFont;

	private static TMP_FontAsset chineseTmpFont;

	internal static Font ForLanguage(string languageCode, Font original)
	{
		if (!IsSimplifiedChinese(languageCode))
		{
			return original;
		}
		if (chineseFont == null)
		{
			chineseFont = Resources.Load<Font>("Fonts/SourceHanSansSC-Bold");
		}
		if (!(chineseFont != null))
		{
			return original;
		}
		return chineseFont;
	}

	internal static TMP_FontAsset ForLanguage(string languageCode, TMP_FontAsset original)
	{
		Font font = ForLanguage(languageCode, (Font)null);
		if (font == null)
		{
			return original;
		}
		if (chineseTmpFont == null)
		{
			chineseTmpFont = TMP_FontAsset.CreateFontAsset(font, 48, 5, GlyphRenderMode.SDFAA, 1024, 1024);
		}
		if (!(chineseTmpFont != null))
		{
			return original;
		}
		return chineseTmpFont;
	}

	private static bool IsSimplifiedChinese(string languageCode)
	{
		string text = DialogueTestLanguage.NormalizeLanguageCode(languageCode);
		if (!(text == "zh-cn"))
		{
			return text == "zh";
		}
		return true;
	}
}
