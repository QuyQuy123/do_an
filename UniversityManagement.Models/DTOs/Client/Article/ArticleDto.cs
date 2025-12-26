using System;
using System.Collections.Generic;

public class ArticleDto
{
	public int Id { get; set; }
	public string Title { get; set; }
	public string ImageArticleUrl { get; set; }
	public string ImageAvatarUrl { get; set; }
	public DateTime PostDate { get; set; }
	public string ShortDescription { get; set; }
	public string FileName { get; set; }
}

public class ArticleDetailDto
{
	public int Id { get; set; }
	public string Title { get; set; }
	public string ImageArticleUrl { get; set; }
	public DateTime PostDate { get; set; }
	public string ShortDescription { get; set; }
	public string Content { get; set; }
	public string FileName { get; set; }
	public List<ArticleDto> RelatedArticle { get; set; }
	public string CreatedBy { get; set; }
}
