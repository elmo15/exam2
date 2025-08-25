using System;
using System.Collections.Generic;
public class Answer
{
    public int AnswerId { get; set; }
    public string AnswerText { get; set; }

    public Answer(int id, string text)
    {
        AnswerId = id;
        AnswerText = text;
    }

    public override string ToString()
    {
        return $"{AnswerId}. {AnswerText}";
    }
}

//Base Question Class 
public abstract class Question : ICloneable, IComparable<Question>
{
    public string Header { get; set; }
    public string Body { get; set; }
    public int Mark { get; set; }
    public Answer[] AnswerList { get; set; }
    public Answer RightAnswer { get; set; }

    public Question(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
    {
        Header = header;
        Body = body;
        Mark = mark;
        AnswerList = answers;
        RightAnswer = rightAnswer;
    }

    public abstract void ShowQuestion();

    public object Clone()
    {
        return this.MemberwiseClone();
    }

    public int CompareTo(Question other)
    {
        return this.Mark.CompareTo(other.Mark);
    }

    public override string ToString()
    {
        return $"{Header}\n{Body} (Mark: {Mark})";
    }
}

//True/False Question
public class TrueFalseQuestion : Question
{
    public TrueFalseQuestion(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
        : base(header, body, mark, answers, rightAnswer) { }

    public override void ShowQuestion()
    {
        Console.WriteLine(this);
        foreach (Answer ans in AnswerList)
        {
            Console.WriteLine(ans);
        }
    }
}

//MCQ Question
public class MCQQuestion : Question
{
    public MCQQuestion(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
        : base(header, body, mark, answers, rightAnswer) { }

    public override void ShowQuestion()
    {
        Console.WriteLine(this);
        foreach (Answer ans in AnswerList)
        {
            Console.WriteLine(ans);
        }
    }
}

//Base Exam Class
public abstract class Exam
{
    public int Time { get; set; }
    public int NumberOfQuestions { get; set; }
    public List<Question> Questions { get; set; }

    public Exam(int time, int numberOfQuestions)
    {
        Time = time;
        NumberOfQuestions = numberOfQuestions;
        Questions = new List<Question>();
    }

    public void AddQuestion(Question q)
    {
        if (Questions.Count < NumberOfQuestions)
            Questions.Add(q);
    }

    public abstract void ShowExam();
}

//Practical Exam
public class PracticalExam : Exam
{
    public PracticalExam(int time, int numberOfQuestions)
        : base(time, numberOfQuestions) { }

    public override void ShowExam()
    {
        Console.WriteLine("---- Practical Exam ----");
        foreach (Question q in Questions)
        {
            q.ShowQuestion();
            Console.Write("Your Answer: ");
            int userChoice = int.Parse(Console.ReadLine());

            if (q.AnswerList[userChoice - 1].AnswerId == q.RightAnswer.AnswerId)
                Console.WriteLine("Correct!");
            else
                Console.WriteLine($"Wrong! Correct Answer: {q.RightAnswer.AnswerText}");
        }
    }
}

//Final Exam
public class FinalExam : Exam
{
    public FinalExam(int time, int numberOfQuestions)
        : base(time, numberOfQuestions) { }

    public override void ShowExam()
    {
        Console.WriteLine("---- Final Exam ----");
        int totalGrade = 0;

        foreach (Question q in Questions)
        {
            q.ShowQuestion();
            Console.Write("Your Answer: ");
            int userChoice = int.Parse(Console.ReadLine());

            if (q.AnswerList[userChoice - 1].AnswerId == q.RightAnswer.AnswerId)
                totalGrade += q.Mark;
        }

        Console.WriteLine($"Your Grade: {totalGrade}/{TotalMarks()}");
    }

    private int TotalMarks()
    {
        int sum = 0;
        foreach (Question q in Questions)
            sum += q.Mark;
        return sum;
    }
}

//Subject Class
public class Subject
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public Exam Exam { get; set; }

    public Subject(int id, string name, Exam exam)
    {
        SubjectId = id;
        SubjectName = name;
        Exam = exam;
    }

    public void CreateExam()
    {
        Exam.ShowExam();
    }

    public override string ToString()
    {
        return $"Subject: {SubjectId} - {SubjectName}";
    }
}

public class Program
{
    public static void Main()
    { 
        Answer[] tfAnswers = {
            new Answer(1, "True"),
            new Answer(2, "False")
        };

        Answer[] mcqAnswers = {
            new Answer(1, "C#"),
            new Answer(2, "Java"),
            new Answer(3, "Python")
        };

        TrueFalseQuestion q1 = new TrueFalseQuestion("Q1", "C# is an Object-Oriented Language?", 1, tfAnswers, tfAnswers[0]);
        MCQQuestion q2 = new MCQQuestion("Q2", "Which language is developed by Microsoft?", 1, mcqAnswers, mcqAnswers[0]);

        Exam exam = new FinalExam(30, 2);
        exam.AddQuestion(q1);
        exam.AddQuestion(q2);

        Subject subject = new Subject(101, "Programming", exam);

        Console.WriteLine(subject);
        subject.CreateExam();
    }
}


