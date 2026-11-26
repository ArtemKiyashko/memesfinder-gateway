using System;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;

namespace MemesFinderGateway.Extensions
{
	public static class ObjectExtensions
	{
		private static readonly JsonSerializerOptions TelegramJsonOptions = new()
		{
			Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
			PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault
		};

		public static string ToJson(this object update) => update is null ? default : JsonSerializer.Serialize(update, TelegramJsonOptions);
	}
}

