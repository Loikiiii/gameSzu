using SugarDefense.Data;

namespace SugarDefense.Core
{
    public sealed class QuizProgress
    {
        public QuizProgress(int totalQuestions)
        {
            TotalQuestions = totalQuestions;
            SelectedReward = RewardKind.None;
        }

        public int TotalQuestions { get; }
        public int AnsweredQuestions { get; private set; }
        public int CorrectAnswers { get; private set; }
        public RewardKind SelectedReward { get; private set; }

        public float Accuracy
        {
            get
            {
                if (TotalQuestions <= 0)
                {
                    return 0f;
                }

                return (float)CorrectAnswers / TotalQuestions;
            }
        }

        public void RecordAnswer(bool isCorrect)
        {
            AnsweredQuestions++;
            if (isCorrect)
            {
                CorrectAnswers++;
            }
        }

        public void ChooseReward(RewardKind reward)
        {
            SelectedReward = reward;
        }
    }
}
