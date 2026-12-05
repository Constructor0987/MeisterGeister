using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace MeisterGeister.Logic.General
{
    /// <summary>
    /// Klasse zum Erzeugen von Logging Informationen für Debug-Zwecke.
    /// </summary>
    public class Logger
    {
        /// <summary>
        /// Schreibt einen Text in eine Debug-Datei.
        /// Für jedes Datum wird eine eigene Datei erzeugt: "Log_yyyy_MM_dd.log".
        /// </summary>
        /// <param name="message"></param>
        public static void LogMsgToFile(String message)
        {
            try
            {
                DateTime datet = DateTime.Now;
                String fileName = "Log" + datet.ToString("yyyy_MM_dd") + ".log";
                String filePath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + "\\" + fileName;
                String line = datet.ToString("yyyy/MM/dd HH:mm:ss") + "> " + message + Environment.NewLine;
                // Mehrere Threads können gleichzeitig protokollieren
                lock (_fileLock)
                {
                    try
                    {
                        File.AppendAllText(filePath, line);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Programmverzeichnis nicht beschreibbar (z. B. unter "Program Files"): in das Benutzerverzeichnis ausweichen
                        String fallbackFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MeisterGeister");
                        Directory.CreateDirectory(fallbackFolder);
                        File.AppendAllText(Path.Combine(fallbackFolder, fileName), line);
                    }
                }
            }
            catch (Exception e)
            {
                // Das Protokollieren darf selbst keinen Fehler auslösen
                Console.WriteLine(e.Message);
            }
        }

        private static readonly object _fileLock = new object();

        /// <summary>
        /// Protokolliert eine Ausnahme mit Aufrufkette und inneren Ausnahmen.
        /// </summary>
        /// <param name="source">Wo die Ausnahme aufgefangen wurde.</param>
        /// <param name="exception">Die Ausnahme (nicht zwingend vom Typ <see cref="Exception"/>).</param>
        public static void LogException(string source, object exception)
        {
            LogMsgToFile(source + " (Version " + Assembly.GetEntryAssembly()?.GetName().Version + ", Thread "
                + Environment.CurrentManagedThreadId + ")" + Environment.NewLine + exception);
        }

        /// <summary>
        /// Protokolliert auch Ausnahmen, die außerhalb des Oberflächen-Threads unbehandelt bleiben.
        /// </summary>
        public static void LogUnhandledExceptions()
        {
            // Nur einmal abonnieren, sonst stünde jede Ausnahme mehrfach im Protokoll
            if (Interlocked.Exchange(ref _exceptionsSubscribed, 1) == 1)
                return;
            // Ein Stack Overflow beendet den Prozess, bevor dieser Handler läuft: Er steht nie im Protokoll.
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
                LogException("Unbehandelte Ausnahme, das Programm wird beendet (IsTerminating=" + e.IsTerminating + ")", e.ExceptionObject);
            // Feuert erst, wenn die Garbage Collection den Task aufräumt, und beendet das Programm nicht:
            // Der Eintrag kann lange nach dem Auslöser stehen und ist nicht zwingend die Absturzursache.
            TaskScheduler.UnobservedTaskException += (sender, e) =>
                LogException("Unbeobachtete Ausnahme in einem Task (verspätet gemeldet, beendet das Programm nicht)", e.Exception);
        }

        private static int _exceptionsSubscribed;

        public static string PerformanceLog { get; set; }

        public static void SetPerformanceLog(string logMsg)
        {
            PerformanceLog = String.Join(Environment.NewLine, PerformanceLog, logMsg);
        }

        
        /// <summary>
        /// Startet eine Zeit-Performance Messung.
        /// </summary>
        /// <param name="msg">Angabe was gemessen wird.</param>
        public static LogInfo PerformanceLogStart(string msg)
        {
            return new LogInfo(msg);
        }

        public static LogInfo PerformanceLogEnd(LogInfo log)
        {
            log.EndTimeStamp = DateTime.Now;
            SetPerformanceLog(log.ToString());
            return log;
        }
    }

    public class LogInfo
    {
        public DateTime StartTimeStamp { get; set; }
        public DateTime EndTimeStamp { get; set; }
        public string Message { get; set; }

        public TimeSpan TimeSpan
        {
            get { return EndTimeStamp - StartTimeStamp; }
        }

        public LogInfo()
        {
            StartTimeStamp = DateTime.Now;
            EndTimeStamp = DateTime.Now;
        }

        public LogInfo(string msg) : this()
        {
            Message = msg;
        }

        public override string ToString()
        {
            return string.Format("{0}: {1}", TimeSpan, Message);
        }
    }
}