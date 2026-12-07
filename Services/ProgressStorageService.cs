using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Hosting;

namespace LinqMastery.Services;

public class UserProgress
{
    public List<string> CompletedTopicIds { get; set; } = new();
    public string? LastVisitedTopicId { get; set; }
    public Dictionary<string, string> Solutions { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public class ProgressStorageService
{
    private readonly string _filePath;
    private readonly object _lock = new();

    public ProgressStorageService(IHostEnvironment env)
    {
        _filePath = Path.Combine(env.ContentRootPath, "user_progress.json");
    }

    public string FilePath => _filePath;

    public UserProgress GetProgress()
    {
        lock (_lock)
        {
            if (!File.Exists(_filePath))
            {
                return new UserProgress();
            }

            try
            {
                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<UserProgress>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new UserProgress();
            }
            catch
            {
                return new UserProgress();
            }
        }
    }

    public void SaveProgress(UserProgress progress)
    {
        lock (_lock)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(progress, options);
            File.WriteAllText(_filePath, json);
        }
    }

    public void SaveTopicCode(string topicId, string code)
    {
        lock (_lock)
        {
            var progress = GetProgress();
            progress.Solutions[topicId] = code;
            progress.LastVisitedTopicId = topicId;
            SaveProgress(progress);
        }
    }

    public void MarkCompleted(string topicId, string? code = null)
    {
        lock (_lock)
        {
            var progress = GetProgress();
            if (!progress.CompletedTopicIds.Contains(topicId, StringComparer.OrdinalIgnoreCase))
            {
                progress.CompletedTopicIds.Add(topicId);
            }
            if (!string.IsNullOrWhiteSpace(code))
            {
                progress.Solutions[topicId] = code;
            }
            progress.LastVisitedTopicId = topicId;
            SaveProgress(progress);
        }
    }

    public void SetCompleted(string topicId, bool completed)
    {
        lock (_lock)
        {
            var progress = GetProgress();
            if (completed)
            {
                if (!progress.CompletedTopicIds.Contains(topicId, StringComparer.OrdinalIgnoreCase))
                    progress.CompletedTopicIds.Add(topicId);
            }
            else
            {
                progress.CompletedTopicIds.RemoveAll(id => string.Equals(id, topicId, StringComparison.OrdinalIgnoreCase));
            }
            progress.LastVisitedTopicId = topicId;
            SaveProgress(progress);
        }
    }
}
