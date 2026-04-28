using LMS.Core;
using LMS.Core.Models;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MAUI.LMS.Services;

// Calls the API.LMS backend for student and course management
// The API needs to be running at localhost:5050 for these to work — ISSUE-51/52
public static class LmsApiService
{
    private static readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("http://localhost:5050"),
        Timeout = TimeSpan.FromSeconds(5)
    };

    private static readonly JsonSerializerOptions _json = new()
    {
        PropertyNameCaseInsensitive = true,
        ReferenceHandler = ReferenceHandler.IgnoreCycles
    };

    // ---- Students ----------------------------------------------------------

    // Get all students, optionally filtered by a search term — ISSUE-51/53
    public static async Task<List<Student>?> GetStudentsAsync(string? q = null)
    {
        try
        {
            var url = string.IsNullOrWhiteSpace(q) ? "/api/students" : $"/api/students?q={Uri.EscapeDataString(q)}";
            return await _http.GetFromJsonAsync<List<Student>>(url, _json);
        }
        catch
        {
            return null;  // API might not be running, caller falls back to AppData
        }
    }

    public static async Task<Student?> CreateStudentAsync(string name, string code, string classification)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/api/students", new { Name = name, Code = code, Classification = classification });
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<Student>(_json);
        }
        catch { return null; }
    }

    public static async Task<bool> UpdateStudentAsync(int id, string name, string code, string classification)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"/api/students/{id}", new { Name = name, Code = code, Classification = classification });
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public static async Task<bool> DeleteStudentAsync(int id)
    {
        try
        {
            var response = await _http.DeleteAsync($"/api/students/{id}");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    // ---- Semesters ---------------------------------------------------------

    // Get all semesters — ISSUE-54
    public static async Task<List<Semester>?> GetSemestersAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<Semester>>("/api/semesters", _json);
        }
        catch { return null; }
    }

    public static async Task<Semester?> CreateSemesterAsync(string name, DateTime startDate, DateTime endDate)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/api/semesters", new { Name = name, StartDate = startDate, EndDate = endDate });
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<Semester>(_json);
        }
        catch { return null; }
    }

    public static async Task<bool> UpdateSemesterAsync(int id, string name, DateTime startDate, DateTime endDate)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"/api/semesters/{id}", new { Name = name, StartDate = startDate, EndDate = endDate });
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public static async Task<bool> DeleteSemesterAsync(int id)
    {
        try
        {
            var response = await _http.DeleteAsync($"/api/semesters/{id}");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    // Check if the API is actually reachable
    public static async Task<bool> IsAvailableAsync()
    {
        try
        {
            var response = await _http.GetAsync("/api/students");
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    // Sync AppData.Students from the API so other MAUI pages still work
    public static async Task SyncStudentsToAppDataAsync()
    {
        var students = await GetStudentsAsync();
        if (students == null) return;

        AppData.Students.Clear();
        AppData.Students.AddRange(students);
    }

    // Sync AppData.Semesters from the API
    public static async Task SyncSemestersToAppDataAsync()
    {
        var semesters = await GetSemestersAsync();
        if (semesters == null) return;

        AppData.Semesters.Clear();
        AppData.Semesters.AddRange(semesters);
    }
}
