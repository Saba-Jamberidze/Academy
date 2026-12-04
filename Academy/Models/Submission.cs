namespace Academy.Models;

/// <summary>An answer to an assignment submitted by a student.</summary>
internal class Submission
{
    /// <summary>Unique identifier of the submission.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();
    /// <summary>Id of the student who submitted the answer.</summary>
    public Guid StudentId { get; set; }
    /// <summary>Text of the answer.</summary>
    public string AnswerText { get; set; }
    /// <summary>Date and time of submission.</summary>
    public DateTime SubmittedAt { get; set; } = DateTime.Now;
    /// <summary>True once the teacher has graded the answer.</summary>
    public bool IsGraded { get; set; } = false;
    /// <summary>The teacher's comment on the submitted work (e.g. what mistakes it had).</summary>
    public string? TeacherComment { get; set; }

    /// <summary>Creates a submission. Throws <see cref="ArgumentException"/> for an empty answer.</summary>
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