using AutoClicker.Models;
using AutoClicker.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoClicker.Controllers;

[ApiController]
[Route("/api/autoclicker")]
public class AutoClickerController : ControllerBase {
    
    private readonly AutoClickerService? _autoClicker;

    public AutoClickerController(AutoClickerService autoClicker) {
        _autoClicker = autoClicker;
    }

    [HttpPost("start")]
    public IActionResult Start(StartRequest request) {
        if (request.IntervalMs < 1) return BadRequest("O intervalo mínimo é de 1ms");
        
        if (request.IntervalMs > 60000) return BadRequest("O intervalo máximo é 60000ms");

        _autoClicker?.Start(request.IntervalMs);
        return Ok(new { running = true });
    }

    [HttpPost("stop")]
    public IActionResult Stop() {
        _autoClicker?.Stop();
        return Ok(new { running = false });
    }

    [HttpGet("status")]
    public IActionResult Status() { 
        return Ok(new { running = _autoClicker?.IsRunning });
    }
}