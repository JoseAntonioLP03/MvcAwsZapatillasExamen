using Amazon;
using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using MvcAwsZapatillasExamen.Data;
using MvcAwsZapatillasExamen.Helpers;
using MvcAwsZapatillasExamen.Models;
using MvcCoreAWSS3.Services;
using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);

// =================================================================
// 1. REGISTRO DE SERVICIOS
// =================================================================

builder.Services.AddControllersWithViews();

string miSecret = await HelperSecretManager.GetSecretAsync();
KeysModel model = JsonConvert.DeserializeObject<KeysModel>(miSecret);

// Configuración de MySQL
//string connectionString = builder.Configuration.GetConnectionString("AwsMySql")
//    ?? throw new InvalidOperationException("La cadena de conexión 'AwsMySql' no se encuentra.");

builder.Services.AddDbContext<ZapatillasContext>(options =>
    options.UseMySQL(model.UrlMySql));

// --- CONFIGURACIÓN AWS: Uso de sistema (aws configure) ---
// Aquí NO ponemos credenciales, el SDK las buscará automáticamente en:
// C:\Users\TU_USUARIO\.aws\credentials
var awsOptions = builder.Configuration.GetAWSOptions();
awsOptions.Region = RegionEndpoint.USEast2; // Forzamos la región a Ohio

builder.Services.AddDefaultAWSOptions(awsOptions);
builder.Services.AddAWSService<IAmazonS3>();
// ---------------------------------------------------------

// Registro del servicio de almacenamiento
builder.Services.AddTransient<ServiceStorageS3>();

var app = builder.Build();

// =================================================================
// 2. CONFIGURACIÓN DEL PIPELINE
// =================================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Zapatillas}/{action=Index}/{id?}");

app.Run();