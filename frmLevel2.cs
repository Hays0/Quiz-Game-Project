using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace whatgramming
{
    public partial class frmLevel2 : Form
    {
        //Timer Countdown for each question.
        private int timeLeft = 30;
        // Question class to store question data
        public class Question
        {
            public string QuestionText { get; set; }
            public string[] Answers { get; set; }
            public int CorrectAnswerIndex { get; set; }
            public string Topic { get; set; }
            public string ImageName { get; set; }  // NEW: Image filename
        }

        // List to hold all questions
        private List<Question> allQuestions;
        private List<Question> selectedQuestions;
        private int currentQuestionIndex;
        private int score = 0;

        public frmLevel2()
        {
            InitializeComponent();
            InitializeQuestions();
        }

        private void InitializeQuestions()
        {
            allQuestions = new List<Question>
            {
                // CHEMISTRY
                new Question
                {
                    QuestionText = "How many electrons are in Gold?",
                    Answers = new string[] { "54", "79", "12", "76" },
                    CorrectAnswerIndex = 1,
                    Topic = "Chemistry",
                    ImageName = "gold.png"
                },
                new Question
                {
                    QuestionText = "Whos Albert Einstein?",
                    Answers = new string[] { "theoretical physicist", "proffesional mathematician", "calculator", "Drink the Water" },
                    CorrectAnswerIndex = 0,
                    Topic = "Chemistry",
                    ImageName = "alberte.jpg"
                },
                new Question
                {
                    QuestionText = "Whats number 50 in the periodic table?",
                    Answers = new string[] {"Bugs", "Gold", "Silver", "Tin"},
                    CorrectAnswerIndex = 3,
                    Topic = "Chemistry",
                    ImageName = "tin.png",
                },

                // ALPHABET
                new Question
                {
                    QuestionText = "What letter is the 3 letter in the alphabet?",
                    Answers = new string[] { "A", "G", "C", "2" },
                    CorrectAnswerIndex = 2,
                    Topic = "Alphabets",
                    ImageName = "tin.png"
                },
                new Question
                {
                    QuestionText = "What letter is the third last letter in the alphabet?",
                    Answers = new string[] { "A", "K", "L", "Z" },
                    CorrectAnswerIndex = 3,
                    Topic = "Alphabets",
                    ImageName = "tin.png"
                },

                //  MINERALS
                new Question
                {
                    QuestionText = "How old are the oldest emeralds on earth?",
                    Answers = new string[] { "Couple Million Years", "Hundreds of Millions of Years", "4 Hours ago", "Couple Billion  years" },
                    CorrectAnswerIndex = 3,
                    Topic = "Rocks and Minerals",
                    ImageName = "emeralds.jpg"
                },
                new Question
                {
                    QuestionText = "How long can a graphite pencil draw for?",
                    Answers = new string[] { "5 Miles", "15 Miles", "35 Miles", "40 Miles" },
                    CorrectAnswerIndex = 2,
                    Topic = "Rocks and Minerals",
                    ImageName = "pencil.jpg"
                },

                // CATS
                new Question
                {
                    QuestionText = "How many whiskers does a cat have?",
                    Answers = new string[] { "10", "2", "12", "550" },
                    CorrectAnswerIndex = 1,
                    Topic = "Cat",
                    ImageName = "cat0.jpg"
                },
                new Question
                {
                    QuestionText = "When does a cat purr?",
                    Answers = new string[] { "When it feels content", "When it cares for its kittens", "When it needs comfort", "All of the Above" },
                    CorrectAnswerIndex = 3,
                    Topic = "Cat",
                    ImageName = "cat1.jpg"
                },

                // COOL
                new Question
                {
                    QuestionText = "How many pounds of bugs do we eat accidently each year?",
                    Answers = new string[] { "1", "3", "5", "10" },
                    CorrectAnswerIndex = 2,
                    Topic = "Cool",
                    ImageName = "bug.png"
                },
                new Question
                {
                    QuestionText = "Who was the first President of the United States?",
                    Answers = new string[] { "Thomas Jefferson", "George Washington", "Abraham Lincoln", "John Adams" },
                    CorrectAnswerIndex = 1,
                    Topic = "History",
                    ImageName = "george.jpg"
                },

                // MATHS
                new Question
                {
                    QuestionText = "What is 7 × 8?",
                    Answers = new string[] { "54", "56", "63", "64" },
                    CorrectAnswerIndex = 1,
                    Topic = "Maths",
                    ImageName = "8X7.png"
                },
                new Question
                {
                    QuestionText = "What is the value of Pi (π) to two decimal places?",
                    Answers = new string[] { "3.12", "3.14", "3.16", "3.18" },
                    CorrectAnswerIndex = 1,
                    Topic = "Maths",
                    ImageName = "pi.png"
                },

                // MUSIC
                new Question
                {
                    QuestionText = "How many keys does a standard piano have?",
                    Answers = new string[] { "76", "82", "88", "92" },
                    CorrectAnswerIndex = 2,
                    Topic = "Music",
                    ImageName = "piano.jpg"
                },
                new Question
                {
                    QuestionText = "Who is known as the 'King of Pop'?",
                    Answers = new string[] { "Elvis Presley", "Michael Jackson", "Prince", "Freddie Mercury" },
                    CorrectAnswerIndex = 1,
                    Topic = "Music",
                    ImageName = "micheal.jpg"
                },

                // RELIGION
                new Question
                {
                    QuestionText = "What is the holy book of Christians?",
                    Answers = new string[] { "Bible", "Torah", "Quran", "Vedas" },
                    CorrectAnswerIndex = 0,
                    Topic = "Religion",
                    ImageName = "bible.jpg"
                },
                new Question
                {
                    QuestionText = "In Christianity, how many apostles did Jesus have?",
                    Answers = new string[] { "10", "11", "12", "13" },
                    CorrectAnswerIndex = 2,
                    Topic = "Religion",
                    ImageName = "apostles.jpg"
                },

                // SCIENCE
                new Question
                {
                    QuestionText = "What is the chemical symbol for gold?",
                    Answers = new string[] { "Go", "Gd", "Au", "Ag" },
                    CorrectAnswerIndex = 2,
                    Topic = "Science",
                    ImageName = "gold.jpg"
                },
                new Question
                {
                    QuestionText = "What planet is known as the Red Planet?",
                    Answers = new string[] { "Venus", "Mars", "Jupiter", "Saturn" },
                    CorrectAnswerIndex = 1,
                    Topic = "Science",
                    ImageName = "redplanet.jpg"
                },
                new Question
                {
                    QuestionText = "What is H2O commonly known as?",
                    Answers = new string[] { "Oxygen", "Hydrogen", "Water", "Carbon Dioxide" },
                    CorrectAnswerIndex = 2,
                    Topic = "Science",
                    ImageName = "h20.jpg"
                },
                new Question
                {
                    QuestionText = "What force keeps us on the ground?",
                    Answers = new string[] { "Magnetism", "Gravity", "Friction", "Inertia" },
                    CorrectAnswerIndex = 1,
                    Topic = "Science",
                    ImageName = "gravity.jpg"
                }
            };
        }

        private void frmLevel2_Load(object sender, EventArgs e)
        {
            Random random = new Random();
            selectedQuestions = allQuestions.OrderBy(q => random.Next()).Take(10).ToList();

            LoadQuestion();
        }

        private void LoadQuestion()
        {
            if (currentQuestionIndex < selectedQuestions.Count)
            {
                Question currentQuestion = selectedQuestions[currentQuestionIndex];

                // Update the question text
                lblQuestion2.Text = currentQuestion.QuestionText;

                // Optional: Display topic
                lblTitle2.Text = $"Question {currentQuestionIndex + 1}/10 - {currentQuestion.Topic}";

                // Update button texts
                btnAnswer1_2.Text = currentQuestion.Answers[0];
                btnAnswer2_2.Text = currentQuestion.Answers[1];
                btnAnswer3_2.Text = currentQuestion.Answers[2];
                btnAnswer4_2.Text = currentQuestion.Answers[3];

                // NEW: Load and display the image
                LoadQuestionImage(currentQuestion.ImageName);


                //TIMER START
                tmrLevel2.Start();
                timeLeft = 15;
                lblTimer.Text = "Time Left: " + timeLeft;
            }
            else
            {
                MessageBox.Show($"Quiz Complete!\n\nYour final score is: {score}/10\nPercentage: {(score * 10)}%",
                    "Quiz Finished", MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmMainMenu MainMenu = new frmMainMenu();
                MainMenu.Show();
                this.Hide();
            }
        }

        private void LoadQuestionImage(string imageName)
        {
            try
            {
                string folderPath = @"H:\AHHHHH Kinetic Energy\Programming\burgergramming\whatgramming\Resources\Level2";

                string imagePath = Path.Combine(folderPath, imageName);

                if (File.Exists(imagePath))
                {
                    picQuestion2.Image = Image.FromFile(imagePath);
                    picQuestion2.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    picQuestion2.Image = null;
                    MessageBox.Show("Image not found: " + imagePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}");
                picQuestion2.Image = null;
            }
        }

        private void CheckAnswer(int selectedAnswerIndex)
        {
            tmrLevel2.Stop(); // 🔥 stop timer when answered

            Question currentQuestion = selectedQuestions[currentQuestionIndex];

            if (selectedAnswerIndex == currentQuestion.CorrectAnswerIndex)
            {
                MessageBox.Show("Correct! +1 point", "Well Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                score++;
            }
            else
            {
                MessageBox.Show($"Incorrect!\nThe correct answer was: {currentQuestion.Answers[currentQuestion.CorrectAnswerIndex]}",
                    "Wrong Answer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            currentQuestionIndex++;
            LoadQuestion();
        }

        // Button click events

        private void btnQuestion1_2_Click(object sender, EventArgs e)
        {
            CheckAnswer(0);
        }

        private void btnQuestion2_2_Click(object sender, EventArgs e)
        {
            CheckAnswer(1);
        }

        private void btnQuestion3_2_Click(object sender, EventArgs e)
        {
            CheckAnswer(2);
        }

        private void btnQuestion4_2_Click(object sender, EventArgs e)
        {
            CheckAnswer(3);
        }

        private void btnLvl2Exit(object sender, EventArgs e)
        {
            frmMainMenu mainMenu = new frmMainMenu();
            mainMenu.Show();
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            lblTimer.Text = "Time Left: " + timeLeft;

            if (timeLeft <= 0)
            {
                tmrLevel2.Stop();

                MessageBox.Show("Times Up!", "Out of Time",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                currentQuestionIndex++;
                LoadQuestion();
            }
        }
    }
}