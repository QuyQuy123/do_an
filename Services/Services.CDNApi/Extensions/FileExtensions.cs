using MimeDetective;
using MimeDetective.Storage;
using System.Collections.Immutable;

namespace Services.CDNApi.Extensions
{
	public static class FileExtensions
	{
		public enum SizeUnits
		{
			Byte, KB, MB, GB, TB, PB, EB, ZB, YB
		}

		public static double ToSize(this Int64 value, SizeUnits unit)
		{
			return (value / (double)Math.Pow(1024, (Int64)unit));
		}
		public static bool CheckFileExtentionMagicHeader(List<string> listFileAllow, Stream stream)
		{
			stream.Position = 0;
			var Extensions = listFileAllow.Select(c => c.Replace(".", ""))
				.ToImmutableHashSet(StringComparer.InvariantCultureIgnoreCase);
			var AllDefintions = new MimeDetective.Definitions.ExhaustiveBuilder()
			{
				UsageType = MimeDetective.Definitions.Licensing.UsageType.PersonalNonCommercial
			}.Build();
			var ScopedDefinitions = AllDefintions
	.ScopeExtensions(Extensions) //Limit results to only the extensions provided
	.TrimMeta() //If you don't care about the meta information (definition author, creation date, etc)
	.TrimDescription() //If you don't care about the description
	.ToImmutableArray();

			var Inspector = new ContentInspectorBuilder()
			{
				Definitions = ScopedDefinitions
			}.Build();
			var results = Inspector.Inspect(stream);
			stream.Position = 0;

			// vì đã giới hạn kiểu file truyền vào nên cứ có kq là ok
			return results.Any();
		}
	}
}
