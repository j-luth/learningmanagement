using LMS.Core.Models;
using System.Net;
using System.Net.Mail;

namespace MAUI.LMS.Services;

// Sends email notifications to students when a new assignment is posted — ISSUE-58
// TODO: fill in SmtpHost, FromAddress, and FromPassword to actually send emails
public static class EmailService
{
    public static string SmtpHost { get; set; } = "smtp.gmail.com";
    public static int SmtpPort { get; set; } = 587;
    public static string FromAddress { get; set; } = "lms@university.edu";
    // set this to your app password (gmail: Settings > Security > App Passwords)
    public static string FromPassword { get; set; } = "";

    // returns true if SMTP credentials have been configured
    public static bool IsConfigured => !string.IsNullOrWhiteSpace(FromPassword);

    // sends a new assignment notification to every enrolled student that has an email address
    // returns the number of emails actually sent
    public static async Task<int> SendNewAssignmentNotificationAsync(Assignment assignment, Course course)
    {
        if (!IsConfigured) return 0;

        int sent = 0;
        foreach (var student in course.Roster.Where(s => !string.IsNullOrWhiteSpace(s.Email)))
        {
            try
            {
                using var client = new SmtpClient(SmtpHost, SmtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(FromAddress, FromPassword)
                };

                string assignmentType = assignment is Quiz ? "Quiz" : "Assignment";
                var msg = new MailMessage(FromAddress, student.Email)
                {
                    Subject = $"New {assignmentType} Posted: {assignment.Name} — {course.Code}",
                    Body = $"Hi {student.Name},\n\n" +
                           $"A new {assignmentType.ToLower()} has been posted in {course.Code}: {course.Name}.\n\n" +
                           $"Title: {assignment.Name}\n" +
                           $"Description: {assignment.Description}\n" +
                           $"Due: {assignment.DueDate:MM/dd/yyyy}\n" +
                           $"Points: {assignment.AvailablePoints}\n\n" +
                           $"Log in to the LMS to view and submit.\n\n" +
                           $"— {course.Instructor.Name}"
                };

                await client.SendMailAsync(msg);
                sent++;
            }
            catch
            {
                // skip this student if the email fails — don't crash the whole operation
            }
        }
        return sent;
    }
}
