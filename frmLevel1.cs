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
    public partial class frmLevel1 : Form
    {
        public class Question
        {
            public string QuestionText { get; set; }
            public string[] Answers { get; set; }
            public int CorrectAnswerIndex { get; set; }
            public string Topic { get; set; }
            public string ImageName { get; set; }
        }

        private List<Question> allQuestions;
        private List<Question> selectedQuestions;
        private int currentQuestionIndex = 0;
        private int score = 0;

        public frmLevel1()
        {
            InitializeComponent();
            InitializeQuestions();
        }

        private void InitializeQuestions()
        {
            allQuestions = new List<Question>
            {
                // NATURE
                new Question
                {
                    QuestionText = "Which of the following terms would not be used to refer to a young lion??",
                    Answers = new string[] { "Whelp", "Cub", "Calf", "Lionet" },
                    CorrectAnswerIndex = 0,
                    Topic = "Nature",
                    ImageName = "lion.jpg"
                },
                new Question
                {
                    QuestionText = "What do plants do to get food for themselves?",
                    Answers = new string[] { "Eat the Ground", "Photosynthesis", "Eat Joe", "Drink the Water" },
                    CorrectAnswerIndex = 1,
                    Topic = "Nature",
                    ImageName = "photosythesis.jpg"
                },
                new Question
                {
                    QuestionText = "What insect creates this type of web?",
                    Answers = new string[] {"Bugs", "Worms", "Spiders", "slugs"},
                    CorrectAnswerIndex = 2,
                    Topic = "Nature",
                    ImageName = "spiderweb.jpg",
                },

                // US STATES
                new Question
                {
                    QuestionText = "What state is Orlando located in?",
                    Answers = new string[] { "Florida", "California", "Alabama", "Texas" },
                    CorrectAnswerIndex = 0,
                    Topic = "US States",
                    ImageName = "orlando.jpg"
                },
                new Question
                {
                    QuestionText = "Which State is the most known for its freezing atmosphere",
                    Answers = new string[] { "Texas", "Ohio", "Alaska", "Tennessee" },
                    CorrectAnswerIndex = 2,
                    Topic = "US States",
                    ImageName = "Alaska.jpg"
                },

                // ENGLISH
                new Question
                {
                    QuestionText = "Who wrote `Harry Potter?`",
                    Answers = new string[] { "Charles Dickens", "William Shakespeare", "Jane Austen", "JK Rowling" },
                    CorrectAnswerIndex = 3,
                    Topic = "English",
                    ImageName = "harrypotter.jpg"
                },
                new Question
                {
                    QuestionText = "Which one ISNT onomatopoeia?",
                    Answers = new string[] { "bzz", "hi", "boom", "bazz" },
                    CorrectAnswerIndex = 1,
                    Topic = "English",
                    ImageName = "onomatopoeia.jpg"
                },

                // GEOGRAPHY
                new Question
                {
                    QuestionText = "What is the longest river in the world?",
                    Answers = new string[] { "Amazon", "Nile", "Mississippi", "Yangtze" },
                    CorrectAnswerIndex = 1,
                    Topic = "Geography",
                    ImageName = "nile.jpg"
                },
                new Question
                {
                    QuestionText = "Which continent is the Sahara Desert located on?",
                    Answers = new string[] { "Asia", "Australia", "Africa", "South America" },
                    CorrectAnswerIndex = 2,
                    Topic = "Geography",
                    ImageName = "sahara.png"
                },

                // HISTORY
                new Question
                {
                    QuestionText = "What year was the longest year in history?",
                    Answers = new string[] { "1943", "54BC", "46BC", "1946" },
                    CorrectAnswerIndex = 2,
                    Topic = "History",
                    ImageName = "longestyear.jpg"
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

        private void frmLevel1_Load(object sender, EventArgs e)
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
                lblQuestion.Text = currentQuestion.QuestionText;

                // Optional: Display topic
                lblTitle.Text = $"Question {currentQuestionIndex + 1}/10 - {currentQuestion.Topic}";

                // Update button texts
                btnAnswer1.Text = currentQuestion.Answers[0];
                btnAnswer2.Text = currentQuestion.Answers[1];
                btnAnswer3.Text = currentQuestion.Answers[2];
                btnAnswer4.Text = currentQuestion.Answers[3];

                // NEW: Load and display the image
                LoadQuestionImage(currentQuestion.ImageName);
            }
            else
            {
                // All questions answered
                MessageBox.Show($"Quiz Complete!\n\nYour final score is: {score}/10\nPercentage: {(score * 10)}%",
                    "Quiz Finished", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmMainMenu MainMenu = new frmMainMenu();
                MainMenu.Show();
                this.Hide();// Or go back to main menu
            }
        }

        private void LoadQuestionImage(string imageName)
        {
            try
            {
                string folderPath = @"H:\AHHHHH Kinetic Energy\Programming\burgergramming\whatgramming\Resources\Level1";

                string imagePath = Path.Combine(folderPath, imageName);

                if (File.Exists(imagePath))
                {
                    picQuestion.Image = Image.FromFile(imagePath);
                    picQuestion.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    picQuestion.Image = null;
                    MessageBox.Show("Image not found: " + imagePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}");
                picQuestion.Image = null;
            }
        }

        private void CheckAnswer(int selectedAnswerIndex)
        {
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

            // Move to next question
            currentQuestionIndex++;
            LoadQuestion();
        }

        // Button click events
        private void btnAnswer1_Click(object sender, EventArgs e)
        {
            CheckAnswer(0);
        }

        private void btnAnswer2_Click(object sender, EventArgs e)
        {
            CheckAnswer(1);
        }

        private void btnAnswer3_Click(object sender, EventArgs e)
        {
            CheckAnswer(2);
        }

        private void btnAnswer4_Click(object sender, EventArgs e)
        {
            CheckAnswer(3);
        }

        private void btnLvl2Exit(object sender, EventArgs e)
        {
            frmMainMenu mainMenu = new frmMainMenu();
            mainMenu.Show();
            this.Close();
        }
    }
}