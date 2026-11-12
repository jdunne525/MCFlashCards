namespace MCFlashCards
{
    /// <summary>
    /// Keeps the score for one set of cards, and the rules for what may be counted.
    ///
    /// The score used to sit in the form itself, which made it easy to nudge the
    /// numbers by accident on the screen: a click could be counted twice while the
    /// result box was still showing, a refreshed display handed back a free try, and
    /// a finished set carried on counting into the next one.  The rules are kept
    /// here, with no window and no pictures, so they can be read, and checked by
    /// ScoreTests.cs from the command line:
    ///
    ///     MCFlashCards.exe --test
    ///
    /// What the rules refuse to count is what a person cannot cheat with, and what
    /// the score on the screen cannot be made to look better than.
    /// </summary>
    public class Scoreboard
    {
        // What the player did, one question at a time.
        public int TotalCompleted;
        public int TotalFirstTryCorrect;
        public int TotalIncorrect;
        public int Streak;
        public int BestStreak;

        // How many questions the set asks for, which lets the screen show 20/20
        // rather than a number on its own.  Zero means it is not known.
        public int ExpectedQuestions;

        // Whether this set has been finished and recorded already.
        public bool RoundFinished;

        // Which question the clicks below belong to.  The game hands out a new
        // number for every question, so the same question can never be counted
        // twice, and a new question can never be answered with the points of an
        // older one.
        private int CurrentQuestion;

        // Whether the question above has been counted as completed already, and
        // how many clicks have been made at it.
        private bool CurrentCounted;
        private int CurrentClicks;

        public Scoreboard()
        {
            NewRound(0);
        }

        /// <summary>
        /// Starts the numbers again for one set.  The score always belongs to the
        /// set being played, never to two sets added together.
        ///
        /// ExpectedQuestions is what a whole set asks for, which the game knows;
        /// zero is passed when it does not.
        /// </summary>
        public void NewRound(int ExpectedQuestionsCount)
        {
            TotalCompleted = 0;
            TotalFirstTryCorrect = 0;
            TotalIncorrect = 0;
            Streak = 0;
            BestStreak = 0;
            ExpectedQuestions = ExpectedQuestionsCount;
            RoundFinished = false;
            CurrentQuestion = 0;
            CurrentCounted = false;
            CurrentClicks = 0;
        }

        /// <summary>
        /// Notes one click on one of the four cards.
        ///
        /// Question is the question the click was made at: the game gives a new
        /// number for every question, and the same number for every click made
        /// before the cards change.  A second right click at a question which was
        /// answered already, which is what a double click does while the result
        /// box is still showing, is refused: one question gives one score.
        ///
        /// A click at a question which was failed before is never called a first
        /// try correct, no matter what was done to the display in between.
        /// </summary>
        public void RecordClick(int Question, bool Correct)
        {
            if (Question != CurrentQuestion)
            {
                // A new question starts here, with nothing counted at it.
                CurrentQuestion = Question;
                CurrentClicks = 0;
                CurrentCounted = false;
            }
            CurrentClicks = CurrentClicks + 1;

            if (Correct)
            {
                if (CurrentCounted)
                {
                    // The question is done and counted: a further click at it,
                    // or a click after the cards were refreshed, wins nothing.
                    return;
                }
                CurrentCounted = true;
                TotalCompleted = TotalCompleted + 1;
                if (CurrentClicks == 1)
                {
                    // Only the very first click at a question can be a first try.
                    TotalFirstTryCorrect = TotalFirstTryCorrect + 1;
                }
                Streak = Streak + 1;
                if (Streak > BestStreak)
                {
                    BestStreak = Streak;
                }
            }
            else
            {
                // Every wrong click is counted as it is: they are counted where
                // they were made, and a person cannot undo them.
                Streak = 0;
                TotalIncorrect = TotalIncorrect + 1;
            }
        }

        /// <summary>
        /// Says whether the wrong click which was just made was the first click at
        /// that question, which is what decides whether the question is written to
        /// the _incorrect file: a question is noted once, not once per wrong click.
        /// </summary>
        public bool WrongClickIsFirstAtQuestion()
        {
            return CurrentClicks == 1;
        }

        /// <summary>
        /// Marks the end of a set, and says whether this is the first time the set
        /// has finished.  A set is written to the results file and announced through
        /// ntfy once; a second call says no, so the same set cannot be recorded
        /// twice and cannot be made to look like two sets.
        /// </summary>
        public bool FinishRound()
        {
            if (RoundFinished)
            {
                return false;
            }
            RoundFinished = true;
            return true;
        }

        /// <summary>
        /// The share of the completed questions which were right at the first try,
        /// as a whole number.  Nothing played yet is not a bad score, so it reads
        /// one hundred; the number is kept between none and all, so it can never
        /// claim more than the questions which were played.
        /// </summary>
        public int FirstTryPercent()
        {
            if (TotalCompleted <= 0)
            {
                return 100;
            }
            double Share = (double)TotalFirstTryCorrect * 100.0 / (double)TotalCompleted;
            int Percent = (int)(Share + 0.5);
            if (Percent < 0)
            {
                Percent = 0;
            }
            if (Percent > 100)
            {
                Percent = 100;
            }
            return Percent;
        }

        /// <summary>
        /// The completed questions as they are shown: how many were played over
        /// what the set asks for, so 20/20 reads a whole set and 9/20 reads a set
        /// which was jumped over.  When the set is not known, only the count is
        /// given, as it was before.
        /// </summary>
        public String CompletedDisplay()
        {
            if (ExpectedQuestions > 0)
            {
                return TotalCompleted + "/" + ExpectedQuestions;
            }
            return TotalCompleted + "";
        }

        /// <summary>
        /// How many more questions were played than the set asks for, which the
        /// back and forward buttons can do.  Zero means the set was played as it
        /// asks.  The extra questions are not hidden: they are shown and said.
        /// </summary>
        public int CompletedBeyondSet()
        {
            if (ExpectedQuestions > 0 && TotalCompleted > ExpectedQuestions)
            {
                return TotalCompleted - ExpectedQuestions;
            }
            return 0;
        }

        /// <summary>
        /// The words which go with the notification and with the box shown when a
        /// set is finished, from the same numbers the screen shows, so the words
        /// and the screen cannot disagree.
        /// </summary>
        public String Summary()
        {
            return "first try correct " + FirstTryPercent() + "%, best streak " + BestStreak +
                   ", completed " + CompletedDisplay() + ", incorrect " + TotalIncorrect;
        }

        /// <summary>
        /// The columns of the results file, in one place so the words and the
        /// numbers written below them cannot be apart.  The column last in line
        /// tells what the notification did, which is what a missing notification
        /// needs: a set which was completed and not sent can be read here.
        /// </summary>
        public String ResultsHeader()
        {
            return "FileName,Time,FirstTryCorrect,BestStreak,Streak,TotalCompleted,TotalIncorrect,Notification";
        }

        /// <summary>
        /// One line of the results file: the file played, the time, and the numbers
        /// of this set as they are kept here.  Note is what the notification did,
        /// sent, failed with the reason, or no channel set.
        /// </summary>
        public String ResultsLine(String FileName, String Time, String Note)
        {
            return Csv(FileName) + "," + Csv(Time) + "," + FirstTryPercent() + "," + BestStreak +
                   "," + Streak + "," + TotalCompleted + "," + TotalIncorrect + "," + Csv(Note);
        }

        private String Csv(String Text)
        {
            // A word with a comma in it is put in quotes, which is how the reader
            // reads the file back.
            if (Text.Contains(",") || Text.Contains("\""))
            {
                return "\"" + Text.Replace("\"", "\"\"") + "\"";
            }
            return Text;
        }

        /// <summary>
        /// Reads the numbers and says whether they could not come from a real set,
        /// which is how a score which looks too good is found rather than guessed
        /// at: a first try correct for every completed question cannot sit next a
        /// wrong click, and a streak cannot be longer than the questions played.
        /// Returns nothing when the numbers can be true.
        /// </summary>
        public String Impossibility()
        {
            String Notes = "";
            if (TotalFirstTryCorrect > TotalCompleted)
            {
                Notes = Notes + "more first try correct than there are completed questions";
            }
            if (TotalCompleted - TotalFirstTryCorrect > TotalIncorrect)
            {
                // A question which was completed after a wrong try needs a wrong
                // click at that question, and a wrong click at a question which
                // was jumped over belongs to that other question, not to this one.
                // More retaken questions than wrong clicks cannot come from a real
                // set, and says the numbers were made up rather than played.
                if (Notes != "")
                {
                    Notes = Notes + "; ";
                }
                Notes = Notes + "more questions retaken than there were wrong clicks to retake them";
            }
            if (Streak > TotalCompleted)
            {
                if (Notes != "")
                {
                    Notes = Notes + "; ";
                }
                Notes = Notes + "a streak longer than the completed questions";
            }
            if (BestStreak > TotalCompleted)
            {
                if (Notes != "")
                {
                    Notes = Notes + "; ";
                }
                Notes = Notes + "a best streak longer than the completed questions";
            }
            if (TotalCompleted < 0 || TotalFirstTryCorrect < 0 || TotalIncorrect < 0)
            {
                if (Notes != "")
                {
                    Notes = Notes + "; ";
                }
                Notes = Notes + "a count below none";
            }
            return Notes;
        }
    }
}
