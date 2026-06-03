using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcAwsZapatillasExamen.Data;
using MvcAwsZapatillasExamen.Models;
using MvcCoreAWSS3.Services;

namespace MvcAwsZapatillasExamen.Controllers
{
    public class ZapatillasController : Controller
    {
        private readonly ServiceStorageS3 _s3Service;
        private readonly ZapatillasContext _context;
        private readonly string _bucketName;

        // Inyectamos tu servicio de S3, el DbContext de MySQL y la configuración
        public ZapatillasController(ServiceStorageS3 s3Service, ZapatillasContext context, IConfiguration configuration)
        {
            _s3Service = s3Service;
            _context = context;
            _bucketName = configuration.GetValue<string>("AWS:BucketName")!;
        }

        // ----------------------------------------
        // MÉTODO 1: MOSTRAR TODAS LAS ZAPATILLAS
        // ----------------------------------------
        public async Task<IActionResult> Index()
        {
            // Traemos la lista de zapatillas desde la base de datos RDS MySQL
            var zapatillas = await _context.Zapatillas.ToListAsync();
            return View(zapatillas);
        }

        // GET: Zapatillas/Create
        public IActionResult Create()
        {
            return View();
        }

        // ----------------------------------------
        // MÉTODO 2: INSERTAR NUEVA ZAPATILLA (POST)
        // ----------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Zapatilla zapatilla, IFormFile imagenFile)
        {
            if (imagenFile != null && imagenFile.Length > 0)
            {
                string extension = Path.GetExtension(imagenFile.FileName);
                string uniqueFileName = Guid.NewGuid().ToString() + extension;

                using (Stream stream = imagenFile.OpenReadStream())
                {
                    await _s3Service.UploadFileAsync(uniqueFileName, stream);
                }

                // CORRECCIÓN: Asegúrate de incluir la carpeta 'zapas/' en la URL
                //zapatilla.Imagen = $"https://{_bucketName}.s3.us-east-2.amazonaws.com/zapas/{uniqueFileName}";
                zapatilla.Imagen = uniqueFileName;
            }

            int maxId = 0;
            if (await _context.Zapatillas.AnyAsync())
            {
                maxId = await _context.Zapatillas.MaxAsync(z => z.Id_Producto);
            }

            // Asignamos el siguiente ID
            zapatilla.Id_Producto = maxId + 1;

            // 3. Guardamos en BD
            _context.Zapatillas.Add(zapatilla);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }
    }
}
