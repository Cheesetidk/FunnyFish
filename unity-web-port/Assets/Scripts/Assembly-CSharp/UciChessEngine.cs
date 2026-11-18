using System;
#if !UNITY_WEBGL
using System.Diagnostics;
#endif
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public class UciChessEngine
{
#if !UNITY_WEBGL
	private Process engineProcess;
#endif

	private static string EngineDirectory => Path.Combine(Application.streamingAssetsPath, "ChessEngine");

	public UciChessEngine()
	{
#if !UNITY_WEBGL
		string fileName = FindExecutableInDirectory(EngineDirectory);
		engineProcess = new Process
		{
			StartInfo = new ProcessStartInfo
			{
				FileName = fileName,
				UseShellExecute = false,
				RedirectStandardInput = true,
				RedirectStandardOutput = true,
				CreateNoWindow = true
			}
		};
#endif
	}

#if !UNITY_WEBGL
	private string FindExecutableInDirectory(string directoryPath)
	{
		try
		{
			string[] files = Directory.GetFiles(directoryPath, "*.exe");
			if (files.Length != 0)
			{
				return files[0];
			}
			return null;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Error finding executable: " + ex.Message);
			return null;
		}
	}
#endif

	public async Task InitializeUciModeAsync(bool whiteIsBot, int elo)
	{
#if !UNITY_WEBGL
		engineProcess.Start();
		await Task.Delay(1);
		await SendCommandAsync("uci");
		while (!(await ReadResponseAsync()).StartsWith("uciok"))
		{
		}
		await SendCommandAsync("isready");
		while (await ReadResponseAsync() != "readyok")
		{
		}
		if (elo >= 1500)
		{
			await SetEloRatingAsync(elo);
		}
		else
		{
			await SetEloRatingAsync(500);
		}
		await SendCommandAsync("ucinewgame");
		await SendCommandAsync("position startpos");
		if (whiteIsBot)
		{
			MonoSingleton<ChessManager>.Instance.BotStartGame();
		}
#else
		await Task.CompletedTask;
#endif
	}

	public async Task SendPlayerMoveAndGetEngineResponseAsync(string moves, Action<string> callback, int moveTimeInMilliseconds = 2000)
	{
#if !UNITY_WEBGL
		await SendCommandAsync("position startpos moves " + moves);
		await SendCommandAsync("go movetime " + moveTimeInMilliseconds);
		string text;
		do
		{
			text = await ReadResponseAsync();
		}
		while (!text.StartsWith("bestmove"));
		callback(text);
#else
		callback?.Invoke(string.Empty);
		await Task.CompletedTask;
#endif
	}

	public async Task SetEloRatingAsync(int eloRating)
	{
#if !UNITY_WEBGL
		if (eloRating < 0 || eloRating > 3200)
		{
			UnityEngine.Debug.LogError("Elo rating must be between 0 and 3200.");
		}
		await SendCommandAsync("setoption name UCI_LimitStrength value true");
		await SendCommandAsync($"setoption name UCI_Elo value {eloRating}");
#else
		await Task.CompletedTask;
#endif
	}

	public async Task SendCommandAsync(string command)
	{
#if !UNITY_WEBGL
		await engineProcess.StandardInput.WriteLineAsync(command);
#else
		await Task.CompletedTask;
#endif
	}

	public async Task<string> ReadResponseAsync()
	{
#if !UNITY_WEBGL
		return await engineProcess.StandardOutput.ReadLineAsync();
#else
		return await Task.FromResult(string.Empty);
#endif
	}

	public async Task StopEngine()
	{
#if !UNITY_WEBGL
		await SendCommandAsync("quit");
		if (!engineProcess.HasExited)
		{
			engineProcess.Close();
		}
#else
		await Task.CompletedTask;
#endif
	}
}
