using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Web.Pages
{
    public class IndexModel : PageModel
    {
        private HttpClient _httpClient;
        private Options _options;

        public IndexModel(HttpClient httpClient, Options options)
        {
            _httpClient = httpClient;
            _options = options;
        }

        [BindProperty]
        public List<string> ImageList { get; private set; } = new List<string>();

        [BindProperty]
        public IFormFile Upload { get; set; }

        public async Task OnGetAsync()
        {
            var imagesUrl = _options.ApiUrl;

            string imagesJson = await _httpClient.GetStringAsync(imagesUrl);

            IEnumerable<string> imagesList = JsonConvert.DeserializeObject<IEnumerable<string>>(imagesJson);

            this.ImageList = imagesList.ToList<string>();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            const long MaxBytes = 10 * 1024 * 1024; // 10 MB

            if (Upload == null || Upload.Length == 0)
            {
                ModelState.AddModelError("Upload", "กรุณาเลือกไฟล์");
                return Page();
            }

            if (Upload.Length > MaxBytes)
            {
                ModelState.AddModelError("Upload", "ไม่ได้นะ ต้อง Upload file ขนาดน้อยกว่า 10mb");
                return Page();
            }

            // ตรวจสอบ Content-Type และนามสกุลก่อน
            var permittedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/bmp", "image/webp", "image/svg+xml", "image/tiff" };
            if (!permittedTypes.Contains((Upload.ContentType ?? "").ToLowerInvariant()))
            {
                ModelState.AddModelError("Upload", "ไฟล์ต้องเป็นรูปภาพเท่านั้น");
                return Page();
            }

            var permittedExt = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg", ".tiff", ".tif" };

            // ตรวจสอบนามสกุลไฟล์
            var ext = System.IO.Path.GetExtension(Upload.FileName ?? "").ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !permittedExt.Contains(ext))
            {
                ModelState.AddModelError("Upload", "ไฟล์ต้องเป็นรูปภาพเท่านั้น");
                return Page();
            }

            // ตรวจสอบ signature (magic bytes) ของไฟล์เพื่อยืนยันว่าเป็นรูปภาพจริง
            using (var stream = Upload.OpenReadStream())
            {
                var header = new byte[12];
                int read = await stream.ReadAsync(header, 0, header.Length);
                stream.Position = 0;

                bool IsImageHeader()
                {
                    if (read >= 2 && header[0] == 0xFF && header[1] == 0xD8) return true; // JPG
                    if (read >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47) return true; // PNG
                    if (read >= 4 && header[0] == (byte)'G' && header[1] == (byte)'I' && header[2] == (byte)'F') return true; // GIF
                    if (read >= 2 && header[0] == (byte)'B' && header[1] == (byte)'M') return true; // BMP
                    if (read >= 4 && ((header[0] == 0x49 && header[1] == 0x49 && header[2] == 0x2A) || (header[0] == 0x4D && header[1] == 0x4D && header[2] == 0x00 && header[3] == 0x2A))) return true; // TIFF
                    if (read >= 12 && header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F' && header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P') return true; // WEBP
                    var txt = System.Text.Encoding.UTF8.GetString(header, 0, read).ToLowerInvariant();
                    if (read > 0 && txt.TrimStart().StartsWith("<") && txt.Contains("svg")) return true; // SVG
                    return false;
                }

                if (!IsImageHeader())
                {
                    ModelState.AddModelError("Upload", "ไฟล์ต้องเป็นรูปภาพเท่านั้น");
                    return Page();
                }

                // ส่งไฟล์ขึ้น API
                var imagesUrl = _options.ApiUrl;
                using (var imageContent = new StreamContent(stream))
                {
                    imageContent.Headers.ContentType = new MediaTypeHeaderValue(Upload.ContentType ?? "application/octet-stream");
                    await _httpClient.PostAsync(imagesUrl, imageContent);
                }
            }

            return RedirectToPage("/Index");
        }

    }
}