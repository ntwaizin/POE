using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POE
{
    public class QuizManager
    {
        private DatabaseHelper dbHelper;
        private List<QuizQuestion> questions;
        private int currentQuestionIndex = 0;
        private int score = 0;
        private bool quizStarted = false;
        private bool quizCompleted = false;

        public QuizManager(DatabaseHelper databaseHelper)
        {
            dbHelper = databaseHelper;
            LoadQuestions();
        }

        /// <summary>
        /// Loads questions from the database
        /// </summary>
        private void LoadQuestions()
        {
            questions = dbHelper.GetQuizQuestions();
            if (questions.Count == 0)
            {
                LoadFallbackQuestions();
            }
            ShuffleQuestions();
        }

        /// <summary>
        /// Fallback questions if database isn't available
        /// </summary>
        private void LoadFallbackQuestions()
        {
            questions = new List<QuizQuestion>
            {
                new QuizQuestion { Question = "What should you do if you receive an email asking for your password?", OptionA = "Reply with your password", OptionB = "Delete the email", OptionC = "Report as phishing and delete", OptionD = "Forward to friends", CorrectAnswer = "C", Explanation = "Never share passwords via email. Report phishing attempts to help prevent scams." },
                new QuizQuestion { Question = "Which of the following is a strong password?", OptionA = "123456", OptionB = "Password123", OptionC = "MyBday$1990", OptionD = "G7#kLp$2qW!", CorrectAnswer = "D", Explanation = "Strong passwords contain uppercase, lowercase, numbers, and special characters." },
                new QuizQuestion { Question = "What does HTTPS indicate in a URL?", OptionA = "The site is fast", OptionB = "The site is secure", OptionC = "The site is free", OptionD = "The site is new", CorrectAnswer = "B", Explanation = "HTTPS means the connection is encrypted and secure." },
                new QuizQuestion { Question = "True or False: Public Wi-Fi is safe for online banking.", OptionA = "True", OptionB = "False", CorrectAnswer = "B", Explanation = "Public Wi-Fi is not secure for sensitive transactions." },
                new QuizQuestion { Question = "What is phishing?", OptionA = "A type of virus", OptionB = "A scam to steal personal information", OptionC = "A password manager", OptionD = "A security software", CorrectAnswer = "B", Explanation = "Phishing is a scam where attackers trick you into revealing personal information." }
            };
        }

        /// <summary>
        /// Shuffles questions randomly
        /// </summary>
        private void ShuffleQuestions()
        {
            Random random = new Random();
            questions = questions.OrderBy(q => random.Next()).ToList();
        }

        /// <summary>
        /// Starts a new quiz session
        /// </summary>
        public void StartQuiz()
        {
            currentQuestionIndex = 0;
            score = 0;
            quizStarted = true;
            quizCompleted = false;
            ShuffleQuestions();
        }

        /// <summary>
        /// Gets the current question
        /// </summary>
        public QuizQuestion GetCurrentQuestion()
        {
            if (currentQuestionIndex < questions.Count)
                return questions[currentQuestionIndex];
            return null;
        }

        /// <summary>
        /// Gets the current question number (1-based)
        /// </summary>
        public int GetCurrentQuestionNumber()
        {
            return currentQuestionIndex + 1;
        }

        /// <summary>
        /// Gets total number of questions
        /// </summary>
        public int GetTotalQuestions()
        {
            return questions.Count;
        }

        /// <summary>
        /// Submits an answer and returns feedback
        /// FIXED: Compares the answer letter (A, B, C, D) correctly
        /// </summary>
        public string SubmitAnswer(string answer)
        {
            if (currentQuestionIndex >= questions.Count)
                return "Quiz completed!";

            var question = questions[currentQuestionIndex];

            // FIXED: Compare the answer letter directly
            bool isCorrect = string.Equals(answer, question.CorrectAnswer, StringComparison.OrdinalIgnoreCase);

            string feedback = "";

            if (isCorrect)
            {
                score++;
                feedback = "✓ Correct! " + question.Explanation;
            }
            else
            {
                // Get the correct answer text to display
                string correctAnswerText = GetOptionText(question, question.CorrectAnswer);
                feedback = "✗ Incorrect. The correct answer is: " + correctAnswerText + "\n" + question.Explanation;
            }

            // Move to next question
            currentQuestionIndex++;

            if (currentQuestionIndex >= questions.Count)
            {
                quizCompleted = true;
                feedback += $"\n\n--- QUIZ COMPLETE ---\nYour score: {score}/{questions.Count}";
                feedback += GetScoreMessage();
            }

            return feedback;
        }

        /// <summary>
        /// Gets the text of an option based on its letter
        /// </summary>
        private string GetOptionText(QuizQuestion question, string optionLetter)
        {
            switch (optionLetter.ToUpper())
            {
                case "A": return question.OptionA;
                case "B": return question.OptionB;
                case "C": return question.OptionC;
                case "D": return question.OptionD;
                default: return optionLetter;
            }
        }

        /// <summary>
        /// Gets a motivational message based on score
        /// </summary>
        private string GetScoreMessage()
        {
            double percentage = (double)score / questions.Count * 100;
            if (percentage >= 80)
                return "\n\n⭐ Excellent! You're a cybersecurity expert!";
            else if (percentage >= 60)
                return "\n\n👍 Good job! Keep learning to stay safe online!";
            else
                return "\n\n📚 Keep learning! Cybersecurity is important for everyone!";
        }

        /// <summary>
        /// Checks if quiz is complete
        /// </summary>
        public bool IsQuizComplete()
        {
            return quizCompleted;
        }

        /// <summary>
        /// Checks if quiz has started
        /// </summary>
        public bool IsQuizStarted()
        {
            return quizStarted;
        }

        /// <summary>
        /// Gets the current score
        /// </summary>
        public int GetScore()
        {
            return score;
        }

        /// <summary>
        /// Gets progress percentage
        /// </summary>
        public int GetProgress()
        {
            if (questions.Count == 0) return 0;
            return (currentQuestionIndex * 100) / questions.Count;
        }
    }
}
