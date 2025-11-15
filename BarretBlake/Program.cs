using Spectre.Console;


if (args.Length > 0)
{
    if (args[0] == "--help" || args[0] == "-h")
    {
        AnsiConsole.MarkupLine("[bold][purple]Barret Blake CLI:[/][/]");
        AnsiConsole.MarkupLine("");
        AnsiConsole.MarkupLine("Options:");
        AnsiConsole.MarkupLine("  [yellow]--help[/]        Show this help message");
        AnsiConsole.MarkupLine("  [yellow]--version[/]     Display version information");
        AnsiConsole.MarkupLine("  [yellow]card[/]          Show my info card");
        AnsiConsole.MarkupLine("  [yellow]blog[/]          Open my developer blog");
        AnsiConsole.MarkupLine("  [yellow]youtube[/]       Open my YouTube channel");
        AnsiConsole.MarkupLine("  [yellow]creative[/]      Open my creative website");
        AnsiConsole.MarkupLine("  [yellow]github[/]        Open my Github repos");
        AnsiConsole.MarkupLine("  [yellow]nimble[/]        Check out my employer, NimblePros");
        AnsiConsole.MarkupLine("  [yellow]mvp[/]           Take a look at my Microsoft MVP profile");
        AnsiConsole.MarkupLine("  [yellow]linkedin[/]      Open my LinkedIn profile");
        AnsiConsole.MarkupLine("  [yellow]bluesky[/]       Open my BlueSky feed");
        AnsiConsole.MarkupLine("  [yellow]mastadon[/]      Open my Mastadon feed");
        AnsiConsole.MarkupLine("  [yellow]speaker[/]       Check out my Sessionize profile");
        return;
    }
    else if (args[0] == "--version" || args[0] == "-v")
    {
        var version = typeof(Program).Assembly.GetName().Version?.ToString() ?? "1.0.0";

        AnsiConsole.MarkupLine($"[bold]Version:[/] {version}");
        return;
    }

    else
    {
        switch (args[0].ToLower())
        {
            case "card":
                BarretBlake.Runners.Card.Run();
                return;
            case "youtube":
                BarretBlake.Runners.YouTube.Run();
                return;
            case "blog":
                BarretBlake.Runners.Blog.Run();
                return;
            case "creative":
                BarretBlake.Runners.Creative.Run();
                return;
            case "github":
                BarretBlake.Runners.GitHub.Run();
                return;
            case "nimble":
                BarretBlake.Runners.Nimble.Run();
                return;
            case "mvp":
                BarretBlake.Runners.MVP.Run();
                return;
            case "linkedin":
                BarretBlake.Runners.LinkedIn.Run();
                return;
            case "bluesky":
                BarretBlake.Runners.BlueSky.Run();
                return;
            case "mastodon":
                BarretBlake.Runners.Mastodon.Run();
                return;
            case "speaker":
                BarretBlake.Runners.Speaker.Run();
                return;
            default:
                AnsiConsole.MarkupLine("[red]Unknown option:[/] " + Markup.Escape(args[0]));
                AnsiConsole.MarkupLine("Use [yellow]--help[/] to see available options.");
                return;
        }
    }
}
else
{
    AnsiConsole.MarkupLine("[red]No option selected[/] ");
    AnsiConsole.MarkupLine("Use [yellow]--help[/] to see available options.");
    return;

    //AnsiConsole.MarkupLine("[bold green]No commands selected. Pass iHello, World![/]");
    //var name = AnsiConsole.Ask<string>("What's your [yellow]name[/]?");
    //AnsiConsole.MarkupLine($"Nice to meet you, [bold cyan]{Markup.Escape(name)}[/]!");
}





