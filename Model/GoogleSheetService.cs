using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using System.IO;
using System.Threading.Tasks;

public class GoogleSheetService
{
    private readonly string[] Scopes = { SheetsService.Scope.SpreadsheetsReadonly };
    private readonly string ApplicationName = "YourAppName";
    private readonly string SpreadsheetId = "your_google_sheet_id";
    private readonly string SheetRange = "Form Responses 1!A2:C"; // adjust columns

    public async Task<IList<IList<object>>> GetFormScoresAsync()
    {
        GoogleCredential credential;
        using (var stream = new FileStream("service-account.json", FileMode.Open, FileAccess.Read))
        {
            credential = GoogleCredential.FromStream(stream).CreateScoped(Scopes);
        }

        var service = new SheetsService(new BaseClientService.Initializer()
        {
            HttpClientInitializer = credential,
            ApplicationName = ApplicationName,
        });

        var request = service.Spreadsheets.Values.Get(SpreadsheetId, SheetRange);
        var response = await request.ExecuteAsync();
        return response.Values;
    }
}