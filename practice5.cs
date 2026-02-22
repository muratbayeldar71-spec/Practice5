using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Collections.Generic;
using System.Linq;

#region SINGLETON 

public enum LogLevel
{
    INFO = 1,
    WARNING = 2,
    ERROR = 3
}

public class LoggerConfig
{
    public string LogFilePath { get; set; }
    public LogLevel LogLevel { get; set; }
}

public sealed class Logger
{
    private static readonly Lazy<Logger> _instance =
        new Lazy<Logger>(() => new Logger());

    private static readonly object _lock = new object();

    private string _filePath = "log.txt";
    private LogLevel _currentLevel = LogLevel.INFO;

    private Logger()
    {
        LoadConfig();
    }

    public static Logger Instance => _instance.Value;

    public void SetLogLevel(LogLevel level)
    {
        _currentLevel = level;
    }

    public void Log(string message, LogLevel level)
    {
        if (level < _currentLevel)
            return;

        string logMessage = $"{DateTime.Now} [{level}] {message}";

        lock (_lock)
        {
            File.AppendAllText(_filePath, logMessage + Environment.NewLine);
        }
    }

    private void LoadConfig()
    {
        if (!File.Exists("config.json")) return;

        string json = File.ReadAllText("config.json");
        LoggerConfig config = JsonSerializer.Deserialize<LoggerConfig>(json);

        _filePath = config.LogFilePath;
        _currentLevel = config.LogLevel;
    }
}

public class LogReader
{
    private string _filePath;

    public LogReader(string filePath)
    {
        _filePath = filePath;
    }

    public void Read(LogLevel level)
    {
        if (!File.Exists(_filePath)) return;

        var lines = File.ReadAllLines(_filePath)
            .Where(l => l.Contains(level.ToString()));

        foreach (var line in lines)
            Console.WriteLine(line);
    }
}

#endregion

#region  BUILDER 

public class ReportStyle
{
    public string BackgroundColor { get; set; }
    public string FontColor { get; set; }
    public int FontSize { get; set; }
}

public class Report
{
    public string Header { get; set; }
    public string Content { get; set; }
    public string Footer { get; set; }
    public List<string> Sections { get; set; } = new List<string>();

    public string Export()
    {
        string result = Header + "\n" + Content + "\n";
        foreach (var s in Sections)
            result += s + "\n";
        result += Footer;
        return result;
    }
}

public interface IReportBuilder
{
    void SetHeader(string header);
    void SetContent(string content);
    void SetFooter(string footer);
    void AddSection(string name, string content);
    void SetStyle(ReportStyle style);
    Report GetReport();
}

public class TextReportBuilder : IReportBuilder
{
    private Report _report = new Report();

    public void SetHeader(string header) => _report.Header = header;
    public void SetContent(string content) => _report.Content = content;
    public void SetFooter(string footer) => _report.Footer = footer;

    public void AddSection(string name, string content)
    {
        _report.Sections.Add($"Section: {name}\n{content}");
    }

    public void SetStyle(ReportStyle style) { }

    public Report GetReport() => _report;
}

public class ReportDirector
{
    public void Construct(IReportBuilder builder)
    {
        builder.SetHeader("=== REPORT HEADER ===");
        builder.SetContent("Main report content...");
        builder.AddSection("Statistics", "Some dynamic data...");
        builder.SetFooter("=== END OF REPORT ===");
    }
}

#endregion

#region  PROTOTYPE 

public class Weapon : ICloneable
{
    public string Name { get; set; }
    public int Damage { get; set; }

    public object Clone()
    {
        return new Weapon { Name = Name, Damage = Damage };
    }
}

public class Armor : ICloneable
{
    public string Name { get; set; }
    public int Defense { get; set; }

    public object Clone()
    {
        return new Armor { Name = Name, Defense = Defense };
    }
}

public class Skill : ICloneable
{
    public string Name { get; set; }

    public object Clone()
    {
        return new Skill { Name = Name };
    }
}

public class Character : ICloneable
{
    public int Health { get; set; }
    public int Strength { get; set; }
    public Weapon Weapon { get; set; }
    public Armor Armor { get; set; }
    public List<Skill> Skills { get; set; } = new List<Skill>();

    public object Clone()
    {
        Character clone = (Character)this.MemberwiseClone();

        clone.Weapon = (Weapon)Weapon.Clone();
        clone.Armor = (Armor)Armor.Clone();

        clone.Skills = new List<Skill>();
        foreach (var skill in Skills)
            clone.Skills.Add((Skill)skill.Clone());

        return clone;
    }
}

#endregion

class Program
{
    static void Main()
    {
        Console.WriteLine("===== SINGLETON TEST =====");

        var logger = Logger.Instance;

        Thread t1 = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
                logger.Log("Thread1 info", LogLevel.INFO);
        });

        Thread t2 = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
                logger.Log("Thread2 error", LogLevel.ERROR);
        });

        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();

        Console.WriteLine("Logging done.\n");

        Console.WriteLine("===== BUILDER TEST =====");

        IReportBuilder builder = new TextReportBuilder();
        ReportDirector director = new ReportDirector();
        director.Construct(builder);

        Report report = builder.GetReport();
        Console.WriteLine(report.Export());

        Console.WriteLine("\n===== PROTOTYPE TEST =====");

        Character hero = new Character
        {
            Health = 100,
            Strength = 50,
            Weapon = new Weapon { Name = "Sword", Damage = 25 },
            Armor = new Armor { Name = "Shield", Defense = 15 }
        };

        hero.Skills.Add(new Skill { Name = "Fireball" });

        Character cloneHero = (Character)hero.Clone();
        cloneHero.Health = 200;

        Console.WriteLine($"Original Health: {hero.Health}");
        Console.WriteLine($"Clone Health: {cloneHero.Health}");
    }
}