using System;
using System.Collections.Generic;
using System.Linq;

namespace POE
{
    public class securityBot
    {
        private Random random = new Random();
        private UserProfile userProfile;
        private ActivityLogger logger;
        private DatabaseHelper dbHelper;

        // Dictionary for keyword responses
        private Dictionary<string, List<string>> keywordResponses = new Dictionary<string, List<string>>()
        {
            ["password"] = new List<string>
            {
                "🔐 Use strong, unique passwords for each account.",
                "🔐 Create passwords with 12+ characters, mix of letters, numbers, and symbols.",
                "🔐 Never share your passwords. Use a password manager.",
                "🔐 Enable two-factor authentication for extra security!"
            },
            ["phish"] = new List<string>
            {
                "🎣 Never click suspicious links in emails.",
                "🎣 Always check the sender's email address carefully.",
                "🎣 If an email creates urgency, it's likely phishing.",
                "🎣 Report phishing emails to help protect others."
            },
            ["scam"] = new List<string>
            {
                "⚠️ If it sounds too good to be true, it probably is!",
                "⚠️ Never send money to someone you've only met online.",
                "⚠️ Verify unexpected calls by contacting the organization directly.",
                "⚠️ Report scams to the South African Fraud Prevention Service at 0800 222 777."
            },
            ["privacy"] = new List<string>
            {
                "🛡️ Review your privacy settings on social media regularly.",
                "🛡️ Only share necessary personal information online.",
                "🛡️ Regularly review which apps have access to your accounts.",
                "🛡️ Use the principle of least privilege."
            }
        };

        private List<string> greetingResponses = new List<string>
        {
            "Hello! I'm your Cybersecurity Assistant. How can I help you today?",
            "Welcome back! Ready to learn about staying secure online?",
            "Hi there! What would you like to learn about cybersecurity today?",
            "Greetings! How can I assist you with online safety?"
        };

        private Dictionary<string, List<string>> sentimentResponses = new Dictionary<string, List<string>>()
        {
            ["worried"] = new List<string>
            {
                "It's understandable to feel that way. Let me help you with some tips.",
                "Don't worry - we'll get through this together with small steps.",
                "I hear your concern. Many people feel this way about online threats."
            },
            ["curious"] = new List<string>
            {
                "That's great to hear! Curiosity is the first step to becoming cybersecurity-savvy.",
                "Excellent question! Let me share some interesting information.",
                "I love your enthusiasm for learning!"
            },
            ["frustrated"] = new List<string>
            {
                "I understand this can be frustrating. Let me break it down into simple steps.",
                "I hear you. What specific part is challenging you?",
                "Let's take a step back and look at this differently."
            },
            ["confused"] = new List<string>
            {
                "No problem - let me explain that in a simpler way.",
                "I can see where that might be confusing. Let me rephrase.",
                "Thanks for letting me know. Let's start from the basics."
            }
        };

        public securityBot(UserProfile profile, ActivityLogger activityLogger)
        {
            userProfile = profile;
            logger = activityLogger;
            dbHelper = new DatabaseHelper();
        }

        public string GetResponse(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
            {
                return "Please type something so I can help you!";
            }

            string lowerInput = userInput.Trim().ToLower();
            logger.AddLog($"User asked: {userInput}");

            // ========== TASK MANAGEMENT ==========

            // Add Task - Multiple formats
            if (lowerInput.Contains("add task") || lowerInput.Contains("add:") ||
                lowerInput.Contains("new task") || lowerInput.Contains("task:"))
            {
                return HandleAddTask(userInput);
            }

            // Show Tasks
            if (lowerInput.Contains("show tasks") || lowerInput.Contains("view tasks") ||
                lowerInput.Contains("list tasks") || lowerInput.Contains("my tasks") ||
                lowerInput.Contains("tasks"))
            {
                return HandleShowTasks();
            }

            // Complete Task
            if (lowerInput.Contains("complete") || lowerInput.Contains("done"))
            {
                return HandleCompleteTask(userInput);
            }

            // Delete Task
            if (lowerInput.Contains("delete") || lowerInput.Contains("remove"))
            {
                return HandleDeleteTask(userInput);
            }

            // ========== ACTIVITY LOG ==========
            if (lowerInput.Contains("show activity") || lowerInput.Contains("activity log") ||
                lowerInput.Contains("what have you done"))
            {
                return HandleShowActivityLog();
            }

            // ========== EXISTING FUNCTIONALITY ==========

            // Greeting
            if (IsGreeting(lowerInput))
            {
                return GetGreetingResponse();
            }

            // Name
            if (lowerInput.Contains("my name is") || lowerInput.Contains("i am") ||
                lowerInput.Contains("call me") || lowerInput.StartsWith("i'm"))
            {
                string newName = ExtractName(userInput);
                if (!string.IsNullOrEmpty(newName))
                {
                    userProfile.UserName = newName;
                    dbHelper.SaveUser(newName);
                    logger.AddLog($"User name set to: {newName}");
                    return $"Nice to meet you, {newName}! I'll remember that. How can I help you with cybersecurity today?";
                }
            }

            // Memory - What do you remember?
            if (lowerInput.Contains("what do you remember") || lowerInput.Contains("what do you know about me"))
            {
                return GetMemorySummary();
            }

            // Follow-up
            if (IsFollowUpRequest(lowerInput))
            {
                if (!string.IsNullOrEmpty(userProfile.LastTipGiven))
                {
                    return GetResponseForTopic(userProfile.CurrentTopic, isFollowUp: true);
                }
                else
                {
                    return "I haven't shared any tips yet. What cybersecurity topic would you like to learn about?";
                }
            }

            // Help
            if (lowerInput.Contains("help") || lowerInput.Contains("what can you do"))
            {
                return GetHelpMessage();
            }

            // Sentiment Detection
            string detectedSentiment = DetectSentiment(lowerInput);
            if (detectedSentiment != null)
            {
                logger.AddLog($"Sentiment detected: {detectedSentiment}");
                string sentimentResponseText = GetSentimentResponse(detectedSentiment);
                return sentimentResponseText + "\n\n" + GetRandomGeneralTip();
            }

            // Keyword Detection
            foreach (var keyword in keywordResponses.Keys)
            {
                if (lowerInput.Contains(keyword))
                {
                    userProfile.FavoriteTopic = keyword;
                    userProfile.CurrentTopic = keyword;
                    break;
                }
            }

            string responseText = GetResponseForTopic(lowerInput);
            if (!responseText.Contains("didn't quite understand"))
            {
                userProfile.LastTipGiven = responseText;
            }

            return responseText;
        }

        // ========== SIMPLIFIED TASK METHODS ==========

        private string HandleAddTask(string userInput)
        {
            string taskTitle = ExtractTaskTitle(userInput);

            if (string.IsNullOrEmpty(taskTitle))
            {
                return "Please tell me what task you want to add.\n" +
                       "Example: 'add task: Review my privacy settings'";
            }

            try
            {
                bool success = dbHelper.AddTask(taskTitle, "", null, userProfile.UserName);

                if (success)
                {
                    logger.AddLog($"Task added: {taskTitle}");
                    dbHelper.LogActivity($"Task added: {taskTitle}", userProfile.UserName);

                    return $"✅ Task added: '{taskTitle}'\n" +
                           "Type 'show tasks' to see all your tasks.";
                }
                else
                {
                    return "❌ Could not add task. Please make sure the database is set up.\n" +
                           "Click the 'DB SETUP' button first.";
                }
            }
            catch (Exception ex)
            {
                return $"❌ Error adding task: {ex.Message}\n" +
                       "Please make sure the database is set up.";
            }
        }

        private string HandleShowTasks()
        {
            try
            {
                var tasks = dbHelper.GetTasks(userProfile.UserName);

                if (tasks.Count == 0)
                {
                    return "📋 You have no tasks.\n" +
                           "Type 'add task: [description]' to add one!";
                }

                string response = "📋 YOUR TASKS:\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
                int index = 1;
                int pending = 0;
                int completed = 0;

                foreach (var task in tasks)
                {
                    if (task.IsCompleted)
                        completed++;
                    else
                        pending++;

                    response += $"{index}. {task.DisplayStatus} - {task.Title}\n";
                    if (!string.IsNullOrEmpty(task.Description))
                    {
                        response += $"   📝 {task.Description}\n";
                    }
                    if (task.ReminderDate.HasValue)
                    {
                        response += $"   ⏰ Reminder: {task.ReminderDate.Value:yyyy-MM-dd}\n";
                    }
                    response += "\n";
                    index++;
                }

                response += $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
                response += $"📊 {pending} pending, {completed} completed\n\n";
                response += "💡 Commands:\n";
                response += "   'complete 1' - Mark task 1 as done\n";
                response += "   'delete 2' - Delete task 2\n";
                response += "   'add task: [description]' - Add new task";

                return response;
            }
            catch (Exception ex)
            {
                return $"❌ Error loading tasks: {ex.Message}";
            }
        }

        private string HandleCompleteTask(string userInput)
        {
            int taskNumber = ExtractNumber(userInput);

            if (taskNumber <= 0)
            {
                return "Please specify which task to complete.\n" +
                       "Example: 'complete 2' or 'done 1'";
            }

            try
            {
                var tasks = dbHelper.GetTasks(userProfile.UserName);

                if (taskNumber > tasks.Count)
                {
                    return $"❌ Task {taskNumber} not found. You have {tasks.Count} tasks.";
                }

                var task = tasks[taskNumber - 1];

                if (task.IsCompleted)
                {
                    return $"✅ Task '{task.Title}' is already completed!";
                }

                bool success = dbHelper.MarkTaskComplete(task.Id);
                if (success)
                {
                    logger.AddLog($"Task completed: {task.Title}");
                    dbHelper.LogActivity($"Task completed: {task.Title}", userProfile.UserName);
                    return $"✅ Task '{task.Title}' marked as complete! Well done! 🎉";
                }

                return "❌ Could not complete task. Please try again.";
            }
            catch (Exception ex)
            {
                return $"❌ Error completing task: {ex.Message}";
            }
        }

        private string HandleDeleteTask(string userInput)
        {
            int taskNumber = ExtractNumber(userInput);

            if (taskNumber <= 0)
            {
                return "Please specify which task to delete.\n" +
                       "Example: 'delete 2' or 'remove 1'";
            }

            try
            {
                var tasks = dbHelper.GetTasks(userProfile.UserName);

                if (taskNumber > tasks.Count)
                {
                    return $"❌ Task {taskNumber} not found. You have {tasks.Count} tasks.";
                }

                var task = tasks[taskNumber - 1];
                bool success = dbHelper.DeleteTask(task.Id);

                if (success)
                {
                    logger.AddLog($"Task deleted: {task.Title}");
                    dbHelper.LogActivity($"Task deleted: {task.Title}", userProfile.UserName);
                    return $"🗑️ Task '{task.Title}' has been deleted.";
                }

                return "❌ Could not delete task. Please try again.";
            }
            catch (Exception ex)
            {
                return $"❌ Error deleting task: {ex.Message}";
            }
        }

        private string HandleShowActivityLog()
        {
            try
            {
                var logs = dbHelper.GetActivityLogs(userProfile.UserName, 10);

                if (logs.Count == 0)
                {
                    return "📋 No activity logged yet.";
                }

                string response = "📋 RECENT ACTIVITY:\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
                foreach (var log in logs)
                {
                    response += $"• {log}\n";
                }
                return response;
            }
            catch (Exception ex)
            {
                return $"❌ Error loading activity log: {ex.Message}";
            }
        }

        // ========== HELPER METHODS ==========

        private string ExtractTaskTitle(string input)
        {
            string title = input.Trim();

            // Remove prefixes
            string[] prefixes = { "add task", "add:", "new task", "task:", "add a task", "create task" };
            foreach (string prefix in prefixes)
            {
                if (title.ToLower().StartsWith(prefix))
                {
                    title = title.Substring(prefix.Length).Trim();
                    break;
                }
            }

            // Remove common filler words
            string[] fillers = { "to", "for", "about", "please" };
            foreach (string word in fillers)
            {
                if (title.ToLower().StartsWith(word + " "))
                {
                    title = title.Substring(word.Length + 1);
                }
            }

            return string.IsNullOrEmpty(title) ? input.Trim() : title;
        }

        private int ExtractNumber(string input)
        {
            string[] words = input.Split(' ');
            foreach (string word in words)
            {
                if (int.TryParse(word, out int number))
                {
                    return number;
                }
            }
            return 0;
        }

        // ========== MEMORY METHODS ==========

        private string GetMemorySummary()
        {
            string summary = "🧠 Here's what I remember about you:\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";

            if (!string.IsNullOrEmpty(userProfile.UserName) && userProfile.UserName != "User")
            {
                summary += $"• Your name is {userProfile.UserName}\n";
            }
            else
            {
                summary += "• I don't know your name yet. Tell me 'My name is [your name]'\n";
            }

            if (!string.IsNullOrEmpty(userProfile.FavoriteTopic))
            {
                summary += $"• You're interested in learning about {userProfile.FavoriteTopic}\n";
            }
            else
            {
                summary += "• You haven't told me your favorite cybersecurity topic yet\n";
            }

            // Check tasks
            var tasks = dbHelper.GetTasks(userProfile.UserName);
            if (tasks.Count > 0)
            {
                int completed = tasks.Count(t => t.IsCompleted);
                int pending = tasks.Count - completed;
                summary += $"• You have {pending} pending and {completed} completed tasks\n";
            }

            return summary + "\nWhat would you like to learn about today?";
        }

        // ========== EXISTING METHODS ==========

        private string DetectSentiment(string input)
        {
            if (input.Contains("worried") || input.Contains("nervous") || input.Contains("unsure"))
                return "worried";
            if (input.Contains("curious") || input.Contains("interesting") || input.Contains("tell me"))
                return "curious";
            if (input.Contains("frustrated") || input.Contains("annoyed") || input.Contains("confusing"))
                return "frustrated";
            if (input.Contains("confused") || input.Contains("don't understand"))
                return "confused";
            return null;
        }

        private string GetSentimentResponse(string sentiment)
        {
            if (sentimentResponses.ContainsKey(sentiment))
            {
                var responses = sentimentResponses[sentiment];
                return responses[random.Next(responses.Count)];
            }
            return "I appreciate you sharing that with me.";
        }

        private bool IsGreeting(string input)
        {
            string[] greetings = { "hello", "hi", "hey", "good morning", "good afternoon", "good evening", "howdy" };
            foreach (string g in greetings)
            {
                if (input.Contains(g)) return true;
            }
            return false;
        }

        private string GetGreetingResponse()
        {
            string greeting = greetingResponses[random.Next(greetingResponses.Count)];
            if (!string.IsNullOrEmpty(userProfile.UserName) && userProfile.UserName != "User")
            {
                greeting = $"Hi again, {userProfile.UserName}! " + greeting;
            }
            return greeting;
        }

        private bool IsFollowUpRequest(string input)
        {
            string[] phrases = { "tell me more", "more", "another tip", "explain more", "elaborate", "continue", "what else" };
            foreach (string p in phrases)
            {
                if (input.Contains(p)) return true;
            }
            return false;
        }

        private string ExtractName(string input)
        {
            string lowerInput = input.ToLower();

            if (lowerInput.Contains("my name is"))
            {
                int nameStart = lowerInput.IndexOf("my name is") + 10;
                if (nameStart < input.Length)
                    return input.Substring(nameStart).Trim().Split(' ')[0];
            }
            else if (lowerInput.Contains("i am") && !lowerInput.Contains("i am interested"))
            {
                int nameStart = lowerInput.IndexOf("i am") + 4;
                if (nameStart < input.Length)
                    return input.Substring(nameStart).Trim().Split(' ')[0];
            }
            else if (lowerInput.Contains("call me"))
            {
                int nameStart = lowerInput.IndexOf("call me") + 7;
                if (nameStart < input.Length)
                    return input.Substring(nameStart).Trim().Split(' ')[0];
            }
            else if (lowerInput.StartsWith("i'm") || lowerInput.StartsWith("im "))
            {
                int start = lowerInput.StartsWith("i'm") ? 3 : 2;
                if (start < input.Length)
                    return input.Substring(start).Trim().Split(' ')[0];
            }
            return null;
        }

        private string GetHelpMessage()
        {
            return "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                   "🤖 CYBERSECURITY BOT - HELP\n" +
                   "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                   "📚 TOPICS:\n" +
                   "   • Password safety\n" +
                   "   • Phishing detection\n" +
                   "   • Scam recognition\n" +
                   "   • Privacy protection\n\n" +
                   "📋 TASKS:\n" +
                   "   • 'add task: Review privacy' - Add a task\n" +
                   "   • 'show tasks' - View all tasks\n" +
                   "   • 'complete 1' - Mark task 1 as done\n" +
                   "   • 'delete 2' - Delete task 2\n\n" +
                   "🎮 FEATURES:\n" +
                   "   • 'show activity' - View recent activity\n" +
                   "   • 'My name is John' - Save your name\n" +
                   "   • 'what do you remember' - Memory check\n\n" +
                   "💡 Try asking: 'Tell me about passwords' or 'What is phishing?'";
        }

        private string GetResponseForTopic(string input, bool isFollowUp = false)
        {
            string lowerInput = input.ToLower();

            foreach (var kvp in keywordResponses)
            {
                if (lowerInput.Contains(kvp.Key))
                {
                    userProfile.CurrentTopic = kvp.Key;
                    var responses = kvp.Value;
                    string selectedResponse = responses[random.Next(responses.Count)];

                    if (isFollowUp)
                    {
                        selectedResponse = "Here's another important tip: " + selectedResponse;
                    }

                    if (!string.IsNullOrEmpty(userProfile.UserName) && userProfile.UserName != "User")
                    {
                        if (random.Next(3) == 0)
                        {
                            selectedResponse = $"{userProfile.UserName}, {selectedResponse.ToLower()}";
                        }
                    }
                    return selectedResponse;
                }
            }

            if (lowerInput.Contains("cybersecurity") || lowerInput.Contains("online safety"))
            {
                return GetRandomGeneralTip();
            }

            return "I didn't quite understand that. Try asking about passwords, phishing, scams, or privacy.\nType 'help' to see what I can do!";
        }

        private string GetRandomGeneralTip()
        {
            List<string> generalTips = new List<string>
            {
                "💡 81% of data breaches are caused by weak or stolen passwords.",
                "💡 Always verify the sender before clicking links in emails.",
                "💡 Back up your important files regularly.",
                "💡 Use a different password for every account.",
                "💡 Lock your computer screen when you step away.",
                "💡 Be careful what you post on social media.",
                "💡 South Africa has seen a 300% increase in cybercrime since 2020.",
                "💡 Never use public computers for online banking."
            };
            return generalTips[random.Next(generalTips.Count)];
        }
    }
}