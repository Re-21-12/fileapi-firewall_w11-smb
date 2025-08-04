using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace FileApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController : ControllerBase
    {
        private readonly string _filePath = @"\\192.168.137.1\Data\texto.txt"; // o nombre del host en vez de IP


        public FileController()
        {
            var dir = Path.GetDirectoryName(_filePath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }

        [HttpPost("write")]
        public IActionResult WriteText([FromBody] string content)
        {
            try
            {
                System.IO.File.WriteAllText(_filePath, content);
                return Ok(new { message = "Texto guardado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        [HttpGet("read")]
        public IActionResult ReadText()
        {
            try
            {
                if (!System.IO.File.Exists(_filePath))
                    return NotFound("Archivo no encontrado.");

                string content = System.IO.File.ReadAllText(_filePath);
                return Ok(content);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        [HttpGet("download")]
        public IActionResult DownloadFile()
        {
            try
            {
                if (!System.IO.File.Exists(_filePath))
                    return NotFound("Archivo no encontrado.");

                var stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read);
                return File(stream, "text/plain", "texto.txt");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }
}
