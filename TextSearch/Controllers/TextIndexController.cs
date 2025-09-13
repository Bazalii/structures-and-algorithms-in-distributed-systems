using Microsoft.AspNetCore.Mvc;
using TextSearch.Integration.Models;
using TextSearch.Services;

namespace TextSearch.Controllers;

[ApiController]
[Route("index")]
public class TextIndexController(
    ILuceneIndex index)
    : ControllerBase
{
    [HttpPost("write")]
    public ActionResult Write(AddDocumentToIndexRequest request)
    {
        index.Write(request.Document);

        return Ok();
    }

    [HttpPost("find")]
    public ActionResult<IReadOnlyDictionary<string, string>[]> Read(FindDocumentsRequest request)
    {
        var documents = index.Read(
            request.Terms, request.OccurenceOperator, request.Limit);

        return Ok(documents);
    }
}