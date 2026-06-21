using Microsoft.AspNetCore.Mvc;
using SupportHelpdesk.Web.Services;

namespace SupportHelpdesk.Web.Controllers;

public class KnowledgeController : Controller
{
    private readonly JsonDataService _data;

    public KnowledgeController(JsonDataService data)
    {
        _data = data;
    }

    public IActionResult Index()
    {
        var articles = _data.GetArticles()
            .OrderBy(a => a.Category)
            .ThenBy(a => a.Title)
            .ToList();

        return View(articles);
    }

    public IActionResult Details(int id)
    {
        var article = _data.GetArticle(id);
        if (article is null)
        {
            return NotFound();
        }

        return View(article);
    }
}
