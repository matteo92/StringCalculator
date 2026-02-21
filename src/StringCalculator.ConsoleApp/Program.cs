using Spectre.Console;
using StringCalculator.Application;
using StringCalculator.Domain;

namespace StringCalculator.ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var mode = "input"; // default
            if (args.Length > 0)
            {
                foreach (var arg in args)
                {
                    if (arg.StartsWith("--mode="))
                    {
                        mode = arg.Substring("--mode=".Length);
                    }
                }
            }

            if (mode == "server")
            {
                await RunServer();
            }
            else
            {
                await RunClient();
            }
        }

        static async Task RunServer()
        {
            try
            {
                var builder = WebApplication.CreateBuilder();
                
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddFilter("Microsoft", LogLevel.Error);
                builder.Logging.AddFilter("Microsoft.AspNetCore.Server.Kestrel", LogLevel.Error);
                builder.Logging.SetMinimumLevel(LogLevel.Error);
                
                builder.WebHost.ConfigureKestrel(serverOptions =>
                {
                    serverOptions.ListenAnyIP(8080);
                });

                builder.Services.AddSingleton<IReasoningLogger, ReasoningLogger>();
                builder.Services.AddTransient<IInputParser, InputParser>();
                builder.Services.AddTransient<IStringCalculator, Domain.StringCalculator>();
                builder.Services.AddTransient<ICalculatorService, CalculatorService>();

                var app = builder.Build();

                if (!Console.IsOutputRedirected)
                {
                    AnsiConsole.Clear();
                }

                AnsiConsole.Write(
                    new FigletText("LOGIC CORE")
                        .Centered()
                        .Color(Color.Green1));
                
                AnsiConsole.MarkupLine("[blink green]>>> SYSTEM READY. LISTENING ON PORT 8080...[/]");
                AnsiConsole.MarkupLine("[grey]------------------------------------------------[/]");

                app.MapPost("/calculate", (InputRequest req, ICalculatorService service) =>
                {
                    var safeInput = Markup.Escape(req.Input?.Replace("\n", "\\n") ?? "");
                    AnsiConsole.MarkupLine($"[yellow]INCOMING DATA:[/] [white]\"{safeInput}\"[/]");
                    
                    var result = service.Calculate(req.Input ?? "");

                    var rule = new Rule("[red]CPU TRACE[/]");
                    rule.Style = Style.Parse("cyan");
                    rule.Justification = Justify.Left;
                    AnsiConsole.Write(rule);

                    foreach (var log in result.ReasoningLogs)
                    {
                        var safeStep = Markup.Escape(log.Step);
                        var safeDetails = Markup.Escape(log.Details);
                        AnsiConsole.MarkupLine($"[blue]STP>[/] [cyan]{safeStep,-10}[/] [white]{safeDetails}[/]");
                    }

                    if (result.Success)
                    {
                        AnsiConsole.MarkupLine($"[bold green]FINAL_VALUE > {result.Result}[/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"[bold red]CRITICAL_FAILURE > {result.ErrorMessage}[/]");
                    }
                    
                    AnsiConsole.WriteLine();

                    return Results.Ok(result);
                });

                await app.RunAsync();
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[bold red]FATAL KERNEL ERROR:[/] {ex.Message}");
            }
        }

        static async Task RunClient()
        {
            var client = new HttpClient();
            string serverUrl = Environment.GetEnvironmentVariable("SERVER_URL") ?? "http://localhost:8080";

            if (!Console.IsOutputRedirected)
            {
                AnsiConsole.Clear();
            }

            AnsiConsole.Write(
                new FigletText("ARCADE INPUT")
                    .Centered()
                    .Color(Color.DeepPink1));
            
            AnsiConsole.MarkupLine("[magenta]ENTER NUMBERS TO SUM (OR 'EXIT' TO QUIT)[/]");
            AnsiConsole.MarkupLine("[grey]TYPE \\n FOR NEWLINES[/]");

            while (true)
            {
                var input = AnsiConsole.Ask<string>("[green]USER@CALC:[/] ");
                
                if (string.IsNullOrWhiteSpace(input) || input.Trim().ToLower() == "exit") break;

                var processedInput = input.Replace("\\n", "\n");

                try
                {
                    var response = await client.PostAsJsonAsync($"{serverUrl}/calculate", new InputRequest { Input = processedInput });
                    
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadFromJsonAsync<CalculationResponse>();
                        if (result != null)
                        {
                            if (result.Success)
                            {
                                AnsiConsole.MarkupLine($"[bold green]RESULT:[/] {result.Result}");
                            }
                            else
                            {
                                AnsiConsole.MarkupLine($"[bold red]ERROR:[/] {result.ErrorMessage}");
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    AnsiConsole.MarkupLine("[bold red]CONNECTION LOST. REBOOT SERVER.[/]");
                }
            }
        }
    }

    public class InputRequest
    {
        public string? Input { get; set; }
    }
}
