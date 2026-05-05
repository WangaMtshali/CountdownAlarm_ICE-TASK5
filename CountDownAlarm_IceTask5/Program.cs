using System;
using System.Threading;

// ============================================================
// DELEGATE DECLARATION (used by all versions)
// ============================================================
public delegate void AlarmHandler(string message);

// ============================================================
// COUNTDOWN CLOCK CLASS (reused by all versions)
// ============================================================
public class CountdownClock
{
    public event AlarmHandler AlarmEvent;

    public void StartCountdown(string message, int seconds)
    {
        Console.WriteLine($"\n⏰ Countdown started for {seconds} seconds...");
        Thread.Sleep(seconds * 1000);
        OnAlarmTriggered(message);
    }

    protected virtual void OnAlarmTriggered(string message)
    {
        AlarmEvent?.Invoke(message);
    }
}

// ============================================================
// OBSERVER CLASSES (for Delegate & Multicast versions)
// ============================================================
public class SingleObserver
{
    public void ReceiveMessage(string message)
    {
        Console.WriteLine($"📧 [DELEGATE OBSERVER] Received: {message}");
    }
}

public class EmailObserver
{
    public void SendEmailAlert(string message)
    {
        Console.WriteLine($"📧 [EMAIL OBSERVER] Sending email: {message}");
    }
}

public class SMSObserver
{
    public void SendSMSAlert(string message)
    {
        Console.WriteLine($"📱 [SMS OBSERVER] Sending text: {message}");
    }
}

public class LogObserver
{
    public void LogToFile(string message)
    {
        Console.WriteLine($"📝 [LOG OBSERVER] Writing to log: {message}");
    }
}

// ============================================================
// MAIN PROGRAM WITH MENU TO CHOOSE VERSION
// ============================================================
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("╔════════════════════════════════════════╗");
        Console.WriteLine("║     COUNTDOWN ALARM - ALL VERSIONS     ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.WriteLine("\nChoose which version to run:");
        Console.WriteLine("1️⃣  Delegate Version");
        Console.WriteLine("2️⃣  Multicast Version");
        Console.WriteLine("3️⃣  Anonymous Method Version");
        Console.WriteLine("4️⃣  Lambda Expression Version");
        Console.Write("\nEnter your choice (1-4): ");

        string choice = Console.ReadLine();

        // Get common inputs (message and seconds)
        Console.Write("\nEnter your alarm message: ");
        string userMessage = Console.ReadLine();

        Console.Write("Enter seconds to wait: ");
        int userSeconds = int.Parse(Console.ReadLine());

        Console.Clear();

        switch (choice)
        {
            case "1":
                RunDelegateVersion(userMessage, userSeconds);
                break;
            case "2":
                RunMulticastVersion(userMessage, userSeconds);
                break;
            case "3":
                RunAnonymousVersion(userMessage, userSeconds);
                break;
            case "4":
                RunLambdaVersion(userMessage, userSeconds);
                break;
            default:
                Console.WriteLine("Invalid choice! Running Lambda version as default.");
                RunLambdaVersion(userMessage, userSeconds);
                break;
        }

        Console.WriteLine("\n\n✨ Program finished! Press any key to exit...");
        Console.ReadKey();
    }

    // ============================================================
    // VERSION 1: TRADITIONAL DELEGATE
    // ============================================================
    static void RunDelegateVersion(string message, int seconds)
    {
        Console.WriteLine("🏁 RUNNING: DELEGATE VERSION");
        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

        CountdownClock clock = new CountdownClock();
        SingleObserver observer = new SingleObserver();

        // Traditional delegate syntax
        clock.AlarmEvent += new AlarmHandler(observer.ReceiveMessage);

        clock.StartCountdown(message, seconds);

        Console.WriteLine("\n✅ Delegate version completed!");
    }

    // ============================================================
    // VERSION 2: MULTICAST DELEGATE (multiple observers)
    // ============================================================
    static void RunMulticastVersion(string message, int seconds)
    {
        Console.WriteLine("🏁 RUNNING: MULTICAST DELEGATE VERSION");
        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

        CountdownClock clock = new CountdownClock();
        EmailObserver emailObs = new EmailObserver();
        SMSObserver smsObs = new SMSObserver();
        LogObserver logObs = new LogObserver();

        // Adding MULTIPLE observers (this is multicast!)
        clock.AlarmEvent += emailObs.SendEmailAlert;
        clock.AlarmEvent += smsObs.SendSMSAlert;
        clock.AlarmEvent += logObs.LogToFile;

        Console.WriteLine("📢 Registered 3 observers: Email, SMS, and Log\n");

        clock.StartCountdown(message, seconds);

        Console.WriteLine("\n✅ Multicast version completed! All 3 observers were notified.");
    }

    // ============================================================
    // VERSION 3: ANONYMOUS METHOD (no separate observer class)
    // ============================================================
    static void RunAnonymousVersion(string message, int seconds)
    {
        Console.WriteLine("🏁 RUNNING: ANONYMOUS METHOD VERSION");
        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

        CountdownClock clock = new CountdownClock();

        // ANONYMOUS METHOD - using 'delegate' keyword without a named method
        clock.AlarmEvent += delegate (string msg)
        {
            Console.WriteLine($"🔔 [ANONYMOUS OBSERVER] Message: {msg}");
            Console.WriteLine($"⏰ Triggered at: {DateTime.Now:T}");
        };

        clock.StartCountdown(message, seconds);

        Console.WriteLine("\n✅ Anonymous method version completed! No separate class needed.");
    }

    // ============================================================
    // VERSION 4: LAMBDA EXPRESSION (shortest syntax)
    // ============================================================
    static void RunLambdaVersion(string message, int seconds)
    {
        Console.WriteLine("🏁 RUNNING: LAMBDA EXPRESSION VERSION");
        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

        CountdownClock clock = new CountdownClock();

        // LAMBDA EXPRESSION - the => operator (goes to)
        clock.AlarmEvent += (msg) =>
        {
            Console.WriteLine($"✨ [LAMBDA OBSERVER 1] Received: {msg}");
            Console.WriteLine($"⏰ Time: {DateTime.Now:T}");
        };

        // Can add multiple lambda expressions easily
        clock.AlarmEvent += (msg) => Console.WriteLine($"✨ [LAMBDA OBSERVER 2] Uppercase: {msg.ToUpper()}");

        // Even shorter lambda for simple operations
        clock.AlarmEvent += (msg) => Console.WriteLine($"✨ [LAMBDA OBSERVER 3] Message length: {msg.Length} characters");

        Console.WriteLine("📢 Registered 3 lambda observers (all in one line each!)\n");

        clock.StartCountdown(message, seconds);

        Console.WriteLine("\n✅ Lambda version completed! Shortest, cleanest syntax.");
    }
}