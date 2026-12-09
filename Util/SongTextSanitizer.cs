using System.Text;

namespace BetterSongSearch.Util {
	/// <summary>
	/// 清理歌曲元数据里的控制字符。
	/// BeatSaver / SongDetailsCache 的部分歌曲作者名、歌名里会带 \r（甚至 \r\n），
	/// TextMeshPro 会把 \r 当成回车符导致文字在同一行被覆盖重绘（列表里表现为两首歌名重叠）。
	/// 这里统一去掉 \r 和其它控制字符，并把换行替换为空格。
	/// </summary>
	internal static class SongTextSanitizer {
		internal static string Clean(string value) {
			if(string.IsNullOrEmpty(value))
				return value;

			var sb = new StringBuilder(value.Length);
			foreach(char c in value) {
				// 换行/制表符显示为空格
				if(c == '\r')
					continue;
				if(c == '\n' || c == '\t') {
					sb.Append(' ');
					continue;
				}

				// 去掉控制字符、格式字符（零宽空格/方向标记/BOM 等）、
				// 行分隔符 U+2028 / 段分隔符 U+2029、代理项、非字符
				var category = char.GetUnicodeCategory(c);
				if(char.IsControl(c) || char.IsSurrogate(c) || c == '\uFFFE' || c == '\uFFFF')
					continue;
				if(category == System.Globalization.UnicodeCategory.Format ||
				   category == System.Globalization.UnicodeCategory.LineSeparator ||
				   category == System.Globalization.UnicodeCategory.ParagraphSeparator)
					continue;

				sb.Append(c);
			}

			var cleaned = sb.ToString();
			// 合并连续空格并去掉首尾空白
			while(cleaned.Contains("  "))
				cleaned = cleaned.Replace("  ", " ");
			return cleaned.Trim();
		}
	}
}
