namespace University_project.Models;

/// <summary>მოსწავლის მიერ გაგზავნილი პასუხი დავალებაზე.</summary>
internal class Submission
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public string AnswerText { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.Now;
    public bool IsGraded { get; set; } = false;
    /// <summary>ლექტორის კომენტარი გაგზავნილ დავალებაზე (მაგ. რა შეცდომები ჰქონდა).</summary>
    public string? TeacherComment { get; set; }

    public Submission(Guid studentId, string answerText)
    {
        if (string.IsNullOrWhiteSpace(answerText))
        {
            throw new ArgumentException("Answer cannot be empty.");
        }

        StudentId = studentId;
        AnswerText = answerText.Trim();
    }
}