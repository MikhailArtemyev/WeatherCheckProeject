
using System.Data.SqlClient;
using Newtonsoft.Json;
using TelegramUiInteraction;

static DataBlock[] WListCreation() // building an array of blocks by a path to DB
{
    var text = File.ReadAllText("config.json");
    ConfigItems ci = JsonConvert.DeserializeObject<ConfigItems>(text);
    string fPath = $"{ci.PathToReader}/DBemitation.txt";
    DataBlock[] res = new DataBlock[7];
    try
    {
        SqlConnectionStringBuilder builder1 = new SqlConnectionStringBuilder();
        builder1.DataSource = ci.DataSource;
        builder1.UserID = ci.UserID;
        builder1.Password = ci.Password;
        builder1.InitialCatalog = ci.InitialCatalog;

        using (SqlConnection connection = new SqlConnection(builder1.ConnectionString))
        {
            connection.Open();
            string sql = "USE weather; SELECT Date, Mint, Maxt FROM weatherInBournemouth;";
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    var i = 0;
                    while (reader.Read())
                    {
                        //reader.GetString(1) + reader.GetString(2));
                        DateTime dt = DateTime.Parse(reader.GetString(0));
                        int mnT = reader.GetInt32(1);
                        int mxT = reader.GetInt32(2);
                        DataBlock b = new DataBlock(dt, mnT, mxT);
                        res[i] = b;
                        i += 1;
                    }

                }
            }
        }
        return res;
    }
    catch (SqlException e)
    {
        File.WriteAllText(fPath, e.ToString());
        return res;
    }
}

DataBlock[] BC = WListCreation(); // building a blocks collection 

var builder = WebApplication.CreateBuilder();
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/{date}", (string date) =>
{
    DateTime date1;
    DateTime.TryParse(date, out date1);
    
        DataBlock? b = BC.FirstOrDefault(u => u.Date == date1);
        // if not found than return an error 
        if (b == null)
        {   
            return Results.NotFound(new { message = $"No weather information for {date}. Check if the date submited is correct (day.month.year)" });
        }
        else
        {
            return Results.Json(b);
        }
});

app.Run();
