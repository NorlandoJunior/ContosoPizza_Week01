using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class SalesReportController : ControllerBase
{
    private readonly SalesReportService _service;

    public SalesReportController()
    {
        _service = new SalesReportService();
    }

    [HttpGet("generate")]
    public IActionResult GenerateReport()
    {
        string path = Path.Combine(Directory.GetCurrentDirectory(), "SalesFiles");
        string report = _service.GenerateSalesSummary(path);

        return Ok(report);
    }
}

