namespace Services.CDNApi.Helper
{
	public static class CdnHelper
	{
		public static string AppendToURL(params string[] segments)
		{
			{
				return string.Join("/", segments.Where(x => !string.IsNullOrEmpty(x)).Select(s => s.Trim('/')));
			}
		}
	}
}
