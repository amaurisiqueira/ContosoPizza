
using System.Text;
using System.IO;


static void SalesSummary(string salesFolderPath, string outputFilePath)
{
    // creo el StringBuilder para juntar todo el texto
    var sb = new StringBuilder();

    // total de ventas, empieza en 0
    decimal totalSales = 0m;

    // lista para guardar detalles de cada archivo
    var details = new List<string>();

    try
    {
        // leo todos los archivos en la carpeta
        var files = Directory.GetFiles(salesFolderPath);

        foreach (string file in files)
        {
            decimal salesFile = 0m;  // ventas de este archivo

            // leo las lineas del archivo
            string[] lines = File.ReadAllLines(file);

            foreach (string line in lines)
            {
                // trato de convertir a numero
                if (decimal.TryParse(line.Trim(), out decimal value))
                {
                    salesFile += value;  // sumo al archivo
                }
            }

            // sumo al total general
            totalSales += salesFile;

            // guardo nombre archivo y su total
            string fileName = Path.GetFileName(file);
            details.Add(fileName + ": " + salesFile.ToString("C"));
        }

        // armo el reporte
        sb.AppendLine("Sales Summary");
        sb.AppendLine("----------------------------");
        sb.AppendLine("Total Sales: " + totalSales.ToString("C"));
        sb.AppendLine("");
        sb.AppendLine("Details:");
        sb.AppendLine("");

        // agrego cada detalle
        foreach (string detail in details)
        {
            sb.AppendLine("  " + detail);
        }

        // guardo el archivo final
        File.WriteAllText(outputFilePath, sb.ToString());

        Console.WriteLine("Reporte creado: " + outputFilePath);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
}



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

SalesSummary("./mysales", "./SalesSummary.txt");

app.Run();
