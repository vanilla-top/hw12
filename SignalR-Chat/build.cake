var solution = "SignalR-Chat.sln";

Task("Clean")
    .Does(() =>
    {
        CleanDirectory("artifacts");
    });

Task("Restore")
    .Does(() =>
    {
        DotNetRestore(solution);
    });

Task("Build")
    .IsDependentOn("Clean")
    .IsDependentOn("Restore")
    .Does(() =>
    {
        DotNetBuild(solution, new DotNetBuildSettings
        {
            Configuration = "Release"
        });
    });

Task("Web-Clients")
    .Does(() =>
    {
        Information("Сборка web-клиента через npm/vite");
        var nodeHome = Environment.GetEnvironmentVariable("NODE_HOME")
                       ?? "C:\\Program Files\\nodejs";
        var npmCli = System.IO.Path.Combine(nodeHome, "node_modules", "npm", "bin", "npm-cli.js");
        var args = new ProcessArgumentBuilder()
            .AppendQuoted(npmCli)
            .Append("run")
            .Append("build");
        var settings = new ProcessSettings
        {
            WorkingDirectory = "src/Chat.Client.Web",
            Arguments = args
        };
        var exit = StartProcess("node", settings);
        if (exit != 0) throw new Exception($"npm завершился с кодом {exit}");
    });

Task("Default")
    .IsDependentOn("Build")
    .IsDependentOn("Web-Clients");

RunTarget(Argument("target", "Default"));