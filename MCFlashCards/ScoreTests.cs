namespace MCFlashCards
{
    /// <summary>
    /// Checks the score on the screen: it must not be possible to make it look
    /// higher than the set which was actually played.  A click can be made twice
    /// while the result box is still on the screen, the display can be refreshed
    /// over a question which was already failed, and a finished set used to carry
    /// its numbers into the next one, so the checks below say which of those the
    /// score refuses to count.
    ///
    /// They are run from the command line, with no window opened, together with the
    /// checks of the settings:
    ///
    ///     MCFlashCards.exe --test
    ///
    /// Every check prints one line, and the program ends with the number of checks
    /// which failed, so zero means all of them passed.
    /// </summary>
    public class ScoreTests
    {
        private int Checks;
        private int Failed;

        public ScoreTests()
        {
            Checks = 0;
            Failed = 0;
        }

        private void Check(bool Passed, String What)
        {
            Checks = Checks + 1;
            if (Passed)
            {
                Console.WriteLine("  ok      " + What);
            }
            else
            {
                Failed = Failed + 1;
                Console.WriteLine("  FAILED  " + What);
            }
        }

        private void Note(String Text)
        {
            Console.WriteLine("          " + Text);
        }

        private void Test_AQuestionGivesItsScoreOnlyOnce()
        {
            Note("the result box is shown for half a second, so one right click is easy to make twice");
            Scoreboard S = new Scoreboard();
            S.NewRound(20);
            S.RecordClick(1, true);
            Check(S.TotalCompleted == 1, "one right click completes one question");
            Check(S.TotalFirstTryCorrect == 1, "a first right click is a first try correct");
            Check(S.Streak == 1, "the streak moves by one");
            S.RecordClick(1, true);
            S.RecordClick(1, true);
            Check(S.TotalCompleted == 1, "clicking the same right card again adds nothing to the completed questions");
            Check(S.TotalFirstTryCorrect == 1, "one question cannot be a first try correct twice");
            Check(S.BestStreak == 1, "the best streak cannot be stretched by clicking the same card again");
        }

        private void Test_ARetriedQuestionIsNotAFirstTry()
        {
            Note("a question failed once, then right, and the display refreshed in between");
            Scoreboard S = new Scoreboard();
            S.NewRound(20);
            S.RecordClick(4, false);
            Check(S.TotalIncorrect == 1, "a wrong click is counted where it was made");
            Check(S.TotalCompleted == 0, "a wrong click completes nothing");
            Check(S.WrongClickIsFirstAtQuestion(), "the first wrong click is the one which writes the question to the _incorrect file");
            S.RecordClick(4, true);
            Check(S.TotalCompleted == 1, "the same question, answered right after the mistake, is completed");
            Check(S.TotalFirstTryCorrect == 0, "a question which was failed is not a first try correct");
            //The pin yin button and the back and forward buttons refresh the cards
            //over the same question: that used to hand back a free try.
            S.RecordClick(4, false);
            Check(S.TotalIncorrect == 2, "both wrong clicks are still seen where they were made");
            Check(S.WrongClickIsFirstAtQuestion() == false, "a further wrong click at the same question does not write it away again");
            S.RecordClick(4, true);
            Check(S.TotalFirstTryCorrect == 0, "nothing which is done to the display can make a retried question look like a first try");
            Check(S.Impossibility() == "", "one completed question with two wrong clicks at it is a set which can really have been played");
        }

        private void Test_AWholeSetReportsWhatTheSetAsks()
        {
            Note("five sets, which ask twenty questions, with three mistakes over two of them");
            Scoreboard S = new Scoreboard();
            S.NewRound(20);
            for (int Q = 1; Q <= 5; Q = Q + 1)
            {
                S.RecordClick(Q, true);
            }
            S.RecordClick(6, false);
            S.RecordClick(6, false);
            S.RecordClick(6, true);
            for (int Q = 7; Q <= 9; Q = Q + 1)
            {
                S.RecordClick(Q, true);
            }
            S.RecordClick(10, false);
            S.RecordClick(10, true);
            for (int Q = 11; Q <= 20; Q = Q + 1)
            {
                S.RecordClick(Q, true);
            }
            Check(S.TotalCompleted == 20, "a whole set counts twenty completed questions");
            Check(S.TotalFirstTryCorrect == 18, "eighteen of them, and only eighteen, were right at the first try");
            Check(S.TotalIncorrect == 3, "the three wrong clicks are counted as they were made");
            Check(S.FirstTryPercent() == 90, "the share shown is the share of the questions played");
            Check(S.CompletedDisplay() == "20/20", "the screen shows twenty completed of the twenty the set asks");
            Check(S.Summary().Contains("20/20"), "the words sent with the set carry the same numbers as the screen");
            Check(S.Impossibility() == "", "nothing in these numbers is impossible");
        }

        private void Test_ASetWhichWasJumpedOverIsSeen()
        {
            Note("the forward button can leave sets unplayed, so the score cannot be all of a set");
            Scoreboard S = new Scoreboard();
            S.NewRound(20);
            for (int Q = 1; Q <= 8; Q = Q + 1)
            {
                S.RecordClick(Q, true);
            }
            Check(S.TotalCompleted == 8, "the sets which were jumped over count as questions which were not played");
            Check(S.CompletedDisplay() == "8/20", "the screen shows how little of the set was played");
            Check(S.Impossibility() == "", "a short set is not a false score, it is seen as a short set");
        }

        private void Test_ExtraQuestionsCannotBePassedOffAsOneSet()
        {
            Note("the back button can play a set again, which asks more questions than one set should");
            Scoreboard S = new Scoreboard();
            S.NewRound(20);
            for (int Q = 1; Q <= 24; Q = Q + 1)
            {
                S.RecordClick(Q, true);
            }
            Check(S.TotalCompleted == 24, "every question played is counted, none of them hidden");
            Check(S.CompletedDisplay() == "24/20", "the screen shows more questions than one set asks");
            Check(S.CompletedBeyondSet() == 4, "the questions past the end of the set are counted, and said");
        }

        private void Test_SetAreRecordedOnceAndCanBeReadBack()
        {
            Note("a finished set is written to the results file and announced through ntfy once");
            Scoreboard S = new Scoreboard();
            S.NewRound(8);
            //The first seven questions are right at the first click, the last one
            //is tried twice before it is right.
            for (int Q = 1; Q <= 7; Q = Q + 1)
            {
                S.RecordClick(Q, true);
            }
            S.RecordClick(8, false);
            S.RecordClick(8, false);
            S.RecordClick(8, true);
            Check(S.FinishRound(), "a finished set is recorded once");
            Check(S.FinishRound() == false, "the same finished set is not recorded a second time");
            Check(S.TotalCompleted == 8, "a set of eight questions counts eight completed, no more");
            Check(S.TotalFirstTryCorrect == 7, "the question answered right after a mistake is not a first try");
            Check(S.TotalIncorrect == 2, "the two mistakes are counted where they were made");
            Check(S.FirstTryPercent() == 88, "the share is the share of the eight questions, rounded");
            Check(S.CompletedDisplay() == "8/8", "a whole set reads all of what it asks for");
            Check(S.Summary().Contains("8/8"), "the words for ntfy and for the box carry the questions of one set");
            Check(S.Impossibility() == "", "these numbers can come from a set played");
        }

        private void Test_ANewSetStartsTheNumbersAgain()
        {
            Note("a finished set, or a restart, starts the numbers at none");
            Scoreboard S = new Scoreboard();
            S.NewRound(20);
            S.RecordClick(1, true);
            S.RecordClick(2, false);
            Check(S.TotalCompleted == 1 && S.TotalIncorrect == 1, "the first set has its own numbers");
            S.NewRound(20);
            Check(S.TotalCompleted == 0, "a new set does not carry the completed questions of the set before it");
            Check(S.TotalFirstTryCorrect == 0, "nor the first try points");
            Check(S.Streak == 0 && S.BestStreak == 0, "nor the streaks");
            Check(S.TotalIncorrect == 0, "nor the mistakes");
            Check(S.FirstTryPercent() == 100, "nothing played yet is not read as a bad score");
            Check(S.CompletedDisplay() == "0/20", "and nothing played is shown as none of the set");
        }

        private void Test_TheScoreNeverClaimsMoreThanTheQuestionsPlayed()
        {
            Note("no way of clicking can make the share more than all of the questions");
            Scoreboard S = new Scoreboard();
            S.NewRound(20);
            //The clicks are played the worst way they can be for the score: right
            //cards clicked again and again, and questions failed then answered.
            for (int Q = 1; Q <= 20; Q = Q + 1)
            {
                S.RecordClick(Q, false);
                S.RecordClick(Q, true);
                S.RecordClick(Q, true);
                S.RecordClick(Q, true);
            }
            Check(S.TotalCompleted == 20, "twenty questions are completed once each, whatever the clicking");
            Check(S.TotalFirstTryCorrect == 0, "none of them was right at the first click");
            Check(S.FirstTryPercent() == 0, "and the share says none of them, not more");
            Check(S.BestStreak == 1, "a streak of one, because a repeated click at one question is not a longer streak");
            for (int Q = 21; Q <= 26; Q = Q + 1)
            {
                S.RecordClick(Q, true);
            }
            Check(S.FirstTryPercent() <= 100, "the share is kept between none and all of the questions played");
            Check(S.Impossibility() == "", "and the numbers of such a set are numbers which can be shown");
        }

        private void Test_NumbersWhichCannotComeFromASetAreCalledOut()
        {
            Note("the score should never be able to make these, and if it does they are said, not left on the screen");
            Scoreboard S = new Scoreboard();
            S.NewRound(20);
            S.TotalCompleted = 12;
            S.TotalFirstTryCorrect = 12;
            S.TotalIncorrect = 1;
            S.Streak = 12;
            S.BestStreak = 12;
            Check(S.Impossibility() != "", "a set with a wrong click and no retried question is called out");
            Scoreboard T = new Scoreboard();
            T.NewRound(20);
            T.TotalCompleted = 3;
            T.TotalFirstTryCorrect = 1;
            T.TotalIncorrect = 0;
            T.Streak = 5;
            T.BestStreak = 5;
            Check(T.Impossibility() != "", "a streak longer than the completed questions is called out");
            Scoreboard U = new Scoreboard();
            U.NewRound(20);
            U.TotalCompleted = 3;
            U.TotalFirstTryCorrect = 2;
            U.TotalIncorrect = 1;
            U.Streak = 1;
            U.BestStreak = 2;
            Check(U.Impossibility() == "", "the same questions with a streak which fits are not called out");
        }

        /// <summary>
        /// Runs all the checks of the score and says how many failed, which the
        /// command line adds to the number of checks which failed in the settings,
        /// and hands back as the program's exit status.
        /// </summary>
        public int RunAllTests()
        {
            Console.WriteLine("MCFlashCards score tests");
            Console.WriteLine("------------------------");
            Test_AQuestionGivesItsScoreOnlyOnce();
            Test_ARetriedQuestionIsNotAFirstTry();
            Test_AWholeSetReportsWhatTheSetAsks();
            Test_ASetWhichWasJumpedOverIsSeen();
            Test_ExtraQuestionsCannotBePassedOffAsOneSet();
            Test_SetAreRecordedOnceAndCanBeReadBack();
            Test_ANewSetStartsTheNumbersAgain();
            Test_TheScoreNeverClaimsMoreThanTheQuestionsPlayed();
            Test_NumbersWhichCannotComeFromASetAreCalledOut();
            return Failed;
        }
    }
}
