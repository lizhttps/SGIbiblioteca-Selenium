using System.Collections.Concurrent;
using System.Net;
using System.Text;

namespace SGI.SeleniumTests.Utils
{
    public class TestResultEntry
    {
        public string Story { get; set; } = string.Empty;
        public string JiraId { get; set; } = string.Empty;
        public string TestCode { get; set; } = string.Empty;
        public string TestType { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double DurationSeconds { get; set; }
        public string? ErrorMessage { get; set; }
        public string? ScreenshotRelativePath { get; set; }
        public DateTime ExecutedAt { get; set; }
    }

    public static class HtmlReportGenerator
    {
        private static readonly ConcurrentBag<TestResultEntry> _entries = new();

        public static void AddResult(TestResultEntry entry) => _entries.Add(entry);

        public static string GenerateReport(string baseUrl, string browser)
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var reportsDir = Path.Combine(baseDir, "reports");
            Directory.CreateDirectory(reportsDir);
            var reportPath = Path.Combine(reportsDir, "TestReport.html");

            var list = _entries.OrderBy(e => e.TestCode).ThenBy(e => e.ExecutedAt).ToList();
            int total = list.Count;
            int passed = list.Count(e => e.Status == "Passed");
            int failed = list.Count(e => e.Status != "Passed");
            double passRate = total > 0 ? Math.Round((double)passed / total * 100, 1) : 0;
            double totalDuration = Math.Round(list.Sum(e => e.DurationSeconds), 2);

            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang=\"es\">");
            sb.AppendLine("<head>");
            sb.AppendLine("  <meta charset=\"utf-8\" />");
            sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\" />");
            sb.AppendLine("  <title>Reporte de Pruebas Selenium - SGIbiblioteca</title>");
            sb.AppendLine("  <style>");
            sb.AppendLine("    body { font-family: 'Segoe UI', Tahoma, sans-serif; background: #f4f6f9; color: #1f2937; margin: 0; padding: 24px; }");
            sb.AppendLine("    .container { max-width: 1200px; margin: 0 auto; }");
            sb.AppendLine("    .header { background: #1e3a8a; color: #fff; padding: 20px 24px; border-radius: 12px; margin-bottom: 20px; }");
            sb.AppendLine("    .header h1 { margin: 0 0 6px 0; font-size: 22px; }");
            sb.AppendLine("    .header p { margin: 0; font-size: 13px; opacity: 0.9; }");
            sb.AppendLine("    .summary { display: grid; grid-template-columns: repeat(auto-fit, minmax(160px, 1fr)); gap: 12px; margin-bottom: 24px; }");
            sb.AppendLine("    .card { background: #fff; padding: 16px; border-radius: 10px; box-shadow: 0 1px 4px rgba(0,0,0,0.08); text-align: center; }");
            sb.AppendLine("    .card .val { font-size: 26px; font-weight: 700; }");
            sb.AppendLine("    .card .lbl { font-size: 12px; color: #6b7280; margin-top: 4px; }");
            sb.AppendLine("    .pass { color: #059669; } .fail { color: #dc2626; } .info { color: #2563eb; }");
            sb.AppendLine("    table { width: 100%; border-collapse: collapse; background: #fff; border-radius: 10px; overflow: hidden; box-shadow: 0 1px 4px rgba(0,0,0,0.08); }");
            sb.AppendLine("    th, td { padding: 12px 14px; text-align: left; border-bottom: 1px solid #e5e7eb; vertical-align: top; font-size: 13px; }");
            sb.AppendLine("    th { background: #f9fafb; font-weight: 600; color: #374151; }");
            sb.AppendLine("    .badge { display: inline-block; padding: 3px 9px; border-radius: 999px; font-size: 11px; font-weight: 600; }");
            sb.AppendLine("    .badge-pass { background: #d1fae5; color: #065f46; }");
            sb.AppendLine("    .badge-fail { background: #fee2e2; color: #991b1b; }");
            sb.AppendLine("    .badge-type { background: #e0e7ff; color: #1e40af; }");
            sb.AppendLine("    .thumb { max-width: 220px; border-radius: 6px; border: 1px solid #d1d5db; display: block; margin-top: 4px; }");
            sb.AppendLine("    .err { color: #b91c1c; font-family: Consolas, monospace; font-size: 11px; white-space: pre-wrap; margin-top: 4px; }");
            sb.AppendLine("  </style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("  <div class=\"container\">");
            sb.AppendLine("    <div class=\"header\">");
            sb.AppendLine("      <h1>Reporte de Ejecución — Pruebas Automatizadas Selenium (SGIbiblioteca)</h1>");
            sb.AppendLine($"      <p>Fecha: {DateTime.Now:yyyy-MM-dd HH:mm:ss} | Navegador: {WebUtility.HtmlEncode(browser)} | URL Base: {WebUtility.HtmlEncode(baseUrl)}</p>");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <div class=\"summary\">");
            sb.AppendLine($"      <div class=\"card\"><div class=\"val info\">{total}</div><div class=\"lbl\">Total Casos</div></div>");
            sb.AppendLine($"      <div class=\"card\"><div class=\"val pass\">{passed}</div><div class=\"lbl\">Exitosos</div></div>");
            sb.AppendLine($"      <div class=\"card\"><div class=\"val fail\">{failed}</div><div class=\"lbl\">Fallidos</div></div>");
            sb.AppendLine($"      <div class=\"card\"><div class=\"val info\">{passRate}%</div><div class=\"lbl\">Tasa de Éxito</div></div>");
            sb.AppendLine($"      <div class=\"card\"><div class=\"val\">{totalDuration}s</div><div class=\"lbl\">Duración Total</div></div>");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <table>");
            sb.AppendLine("      <thead><tr><th>Historia / Jira</th><th>Caso</th><th>Tipo</th><th>Estado</th><th>Duración</th><th>Captura</th></tr></thead>");
            sb.AppendLine("      <tbody>");

            foreach (var e in list)
            {
                var badgeClass = e.Status == "Passed" ? "badge-pass" : "badge-fail";
                var errHtml = string.IsNullOrWhiteSpace(e.ErrorMessage)
                    ? string.Empty
                    : $"<div class=\"err\">{WebUtility.HtmlEncode(e.ErrorMessage)}</div>";
                var imgHtml = string.IsNullOrWhiteSpace(e.ScreenshotRelativePath)
                    ? "Sin captura"
                    : $"<a href=\"{WebUtility.HtmlEncode(e.ScreenshotRelativePath)}\" target=\"_blank\"><img class=\"thumb\" src=\"{WebUtility.HtmlEncode(e.ScreenshotRelativePath)}\" alt=\"Captura {WebUtility.HtmlEncode(e.TestCode)}\" /></a>";

                sb.AppendLine("        <tr>");
                sb.AppendLine($"          <td><strong>{WebUtility.HtmlEncode(e.Story)}</strong><br/><small>{WebUtility.HtmlEncode(e.JiraId)}</small></td>");
                sb.AppendLine($"          <td><strong>{WebUtility.HtmlEncode(e.TestCode)}</strong><br/>{WebUtility.HtmlEncode(e.TestName)}{errHtml}</td>");
                sb.AppendLine($"          <td><span class=\"badge badge-type\">{WebUtility.HtmlEncode(e.TestType)}</span></td>");
                sb.AppendLine($"          <td><span class=\"badge {badgeClass}\">{WebUtility.HtmlEncode(e.Status)}</span></td>");
                sb.AppendLine($"          <td>{e.DurationSeconds:F2}s</td>");
                sb.AppendLine($"          <td>{imgHtml}</td>");
                sb.AppendLine("        </tr>");
            }

            sb.AppendLine("      </tbody>");
            sb.AppendLine("    </table>");
            sb.AppendLine("  </div>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            var htmlContent = sb.ToString();
            File.WriteAllText(reportPath, htmlContent, Encoding.UTF8);
            MirrorToRepository(baseDir, htmlContent, list);
            return reportPath;
        }

        /// <summary>
        /// Copia el reporte HTML y sus capturas hacia las carpetas versionadas reports/ y screenshots/ en la raíz del repositorio.
        /// </summary>
        private static void MirrorToRepository(string baseDir, string htmlContent, List<TestResultEntry> entries)
        {
            var repoRoot = FindRepositoryRoot(baseDir);
            if (repoRoot == null) return;

            var repoReportsDir = Path.Combine(repoRoot, "reports");
            var repoScreenshotsDir = Path.Combine(repoRoot, "screenshots");
            Directory.CreateDirectory(repoReportsDir);
            Directory.CreateDirectory(repoScreenshotsDir);

            File.WriteAllText(Path.Combine(repoReportsDir, "TestReport.html"), htmlContent, Encoding.UTF8);

            foreach (var entry in entries)
            {
                if (string.IsNullOrWhiteSpace(entry.ScreenshotRelativePath)) continue;
                var fileName = Path.GetFileName(entry.ScreenshotRelativePath);
                var srcPath = Path.Combine(baseDir, "screenshots", fileName);
                if (File.Exists(srcPath))
                {
                    File.Copy(srcPath, Path.Combine(repoScreenshotsDir, fileName), overwrite: true);
                }
            }
        }

        private static string? FindRepositoryRoot(string startDir)
        {
            var dir = new DirectoryInfo(startDir);
            for (int i = 0; i < 6 && dir != null; i++, dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, "SGIbiblioteca.sln")))
                    return dir.FullName;
            }
            return null;
        }
    }
}
