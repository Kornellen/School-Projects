using _09_mobilne.Models;
using System.ComponentModel;

namespace _09_mobilne.ViewModel
{
    public class Quiz : INotifyPropertyChanged
    {
        private readonly static Question[] questions = {
            new Question { Content = "Do czego służy znacznik <a> w HTML?", Answers= new string[]{ "Do wstawiania obrazów na stronie", "Do tworzenia hiperłączy", "Do tworzenia tabel", "Do zmiany koloru tekstu" }, CorrectAnswerIdx = 1 },
            new Question { Content = "Jaką funkcję pełni router?", Answers= new string[]{ "Przechowuje pliki użytkowników", "Łączy urządzenia w jedną sieć bezprzewodową", "Przekazuje dane pomiędzy różnymi sieciami", "Zwiększa pojemność pamięci komputera" }, CorrectAnswerIdx = 2 },
            new Question { Content = "Które polecenie SQL służy do pobierania danych z tabeli?", Answers= new string[]{ "INSERT", "DELETE", "UPDATE", "SELECT" }, CorrectAnswerIdx = 3 },
            new Question { Content = "Czym jest algorytm?", Answers= new string[]{ "Językiem programowania", "Zbiorem uporządkowanych kroków prowadzących do rozwiązania problemu", "Programem służącym do przechowywania danych", "Rodzajem systemu operacyjnego" }, CorrectAnswerIdx = 1 },
            new Question { Content = "Które z poniższych zdań najlepiej opisuje rolę systemu operacyjnego?", Answers= new string[]{ "Odpowiada za zarządzanie zasobami komputera i umożliwia uruchamianie programów", "Służy wyłącznie do przeglądania internetu", "Odpowiada za fizyczne działanie procesora", "Jest językiem służącym do tworzenia stron internetowych" }, CorrectAnswerIdx = 0 }
        };

        public Quiz()
        {
            GetQuestion();
        }

        public int SelectedAnswer{ get; set { field = value; OnPropertyChanged(nameof(SelectedAnswer)); } }

        private int _points = 0;
        public int Points { get => _points; }

        public Question SelectedQuestion 
        { 
            get; 
            
            private set { field = value; }
        }



        public string PointsToText
        {
            get 
            { 
                switch (Points+1)
                {
                    case 5:
                        return "Doskonale!";
                    case 4:
                    case 3:
                        return "Dobrze";
                    default:
                        return "Spróbuj jeszcze raz...";
                } 
            }
        }

        private int _currentQuestion = 1;
        public string CurrentQuestion
        {
            get => $"Pytanie {_currentQuestion} z 5";
        }

        public Question GetQuestion()
        {
            SelectedQuestion = questions[_currentQuestion-1];

            OnPropertyChanged(nameof(SelectedQuestion));
            return SelectedQuestion;
        }

        public bool CheckIsAnswerCorrect(int answerNumber)
        {
            bool isCorrect = SelectedQuestion.CorrectAnswerIdx == answerNumber;

            return isCorrect;
        }

        public void NextQuestion()
        {
            
            if (CheckIsAnswerCorrect(SelectedAnswer)) _points++;
            OnPropertyChanged(nameof(Points));

            if (IsEnd()) { return; }
            
            _currentQuestion++;
            OnPropertyChanged(nameof(_currentQuestion));

            GetQuestion();
            
            OnPropertyChanged(nameof(CurrentQuestion));
        }

        public string ButtonMessage { get { return _currentQuestion >4 ? "ZAKOŃCZ" : "DALEJ"; } set; }

        public void ClearQuizData()
        {
            _points = 0;
            _currentQuestion = 1;
            
            GetQuestion();
            OnPropertyChanged(nameof(Points));
            OnPropertyChanged(nameof(CurrentQuestion));
        }

        public bool IsEnd()
        {
            if (_currentQuestion == 5) return true;

            OnPropertyChanged(nameof(ButtonMessage));
            return false;
        }

        private void OnPropertyChanged(string nameOf) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameOf));
        public event PropertyChangedEventHandler? PropertyChanged;
    }

}
