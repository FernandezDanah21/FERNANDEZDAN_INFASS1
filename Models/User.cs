namespace FERNANDEZDAN_INFASS1.Models
{
    public class User
    {
        public string getquery(string[] question, object[] answer, string tb)
        {
            string questionList = "";
            string answerList = "";

            for (int i = 0; i < question.Length; i++)
            {
                questionList += question[i];
                if (i < question.Length - 1)
                {
                    questionList += ",";
                }
            }

            for (int i = 0; i < answer.Length; i++)
            {
                if (answer[i] is string)
                {
                    answerList += $"'{answer[i]}'";
                }
                else
                {
                    answerList += answer[i];
                }

                if (i < answer.Length - 1)
                {
                    answerList += ",";
                }
            }
            string query = "INSERT INTO " + tb +
               " (" + questionList + ")" +
               " VALUES (" + answerList + ");";

            return query;


        }
    }
}
