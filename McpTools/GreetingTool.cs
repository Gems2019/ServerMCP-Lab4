using System;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace ServerMCP.McpTools;

[McpServerToolType]

public sealed class GreetingTool
{
    public GreetingTool() { }
    [McpServerTool, Description("Says hello to a user")]
    public static string Echo(string username)
    {
        return "Hello, " + username + "!";
    }
}
