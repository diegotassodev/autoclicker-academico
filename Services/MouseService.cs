using System.Diagnostics;
namespace AutoClicker.Services;

public class MouseService : IMouseService {
    
    public void LeftClick() {
        var process = new Process {
            StartInfo = new ProcessStartInfo {
                FileName = "ydotool",
                Arguments = "click 0xc0",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        process.Start();
        process.WaitForExit();

        if (process.ExitCode != 0) {
            var error = process.StandardError.ReadToEnd();
            throw new InvalidOperationException($"Erro ao executar o ydotool: {error}");
        }
    }

}