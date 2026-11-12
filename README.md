MCFlashCards
===========

Multiple Choice Flashcards.  This program is useful for memorizing lots of things.  You can set the program
to ask questions and provide multiple choice answers or provide answers and choose the correct question.

The questions are ordered such that after learning the first 4 items, only 2 new items are added at a time.
This way, the most recently learned questions are repeated very shortly after learning them to reinforce
the learned item.  Try it out and see how it works.

If only question and answer are given in 2 columns in the csv, then the other choices provided will be 
taken from the answers of surrounding questions.
Alternately, incorrect answers can be specified within the csv file in 3 columns to the right of the question and 
answer columns.  

The data is easily entered using a CSV format which can be created using Excel, Google Sheets, 
or an AI like ChatGPT.  See the example items in the Release folder.

For any question answered incorrectly, the question is added to a file with a suffix "_incorrect" added,
which can be used to further study the questions that were answered wrongly on the first try. A question is
written down once, on the first wrong click at it, not once per wrong click. Items will not automatically be
removed from the _incorrect file.

The score
---------

The score is kept per question, and the rules for what may be counted are in one place (Scoreboard.cs), where
the tests can read them.  What the rules refuse to count is what a player cannot cheat with:

* One question gives one score.  The result box stays on the screen for half a second, so one right click is
  easy to make twice; a second click at a question which was answered already wins no second point, moves no
  streak, and stretches no best streak.
* A first try correct comes only from the very first click at that question.  A question which was failed first
  is never called right at the first try, whatever was done to the display in between: moving back or forward,
  or a refreshed card.
* Wrong clicks are counted where they were made, and cannot be taken back.
* Completed questions are shown as "played / what the set asks", so a set of five data sets and one random
  set reads 20/20 when it is played to the end and 9/20 when the forward button jumped over most of it.  A
  short set is not read as a full set, and questions played past the end of a set (the back button can do that)
  are shown as more than the set asks rather than hidden.
* A finished set is recorded, announced and closed once.  A second call says no, so the same set cannot be
  written to the results file twice and cannot look like two sets.
* A new round starts the numbers again, keeping only the best streak as before, so the numbers on the screen
  are the numbers of one set.
* Numbers which could not come from a set played, for example more first try correct than there are completed
  questions, or a streak longer than the questions played, are called out rather than left on the screen.

Each completed set is appended to results.csv beside the .exe, one line per set, with the columns given in the
header line which is written above them: the file played, the time, first try correct percent, best streak,
current streak, questions completed, wrong clicks, and what the notification did (sent, failed with the reason,
or no channel set).  A missing notification can be read there.

ChatGPT or other AI can generate the data in a useable format easily from a study guide for example.  
Usually this set of two requests gets the best results.  If the input source is a file, upload the file along with the
first request.  If the input source is text, just paste the data below the first request.
1. Translate this into a question and answer quiz in csv format where the first column is the question and the second is the answer
2. Now take the csv data and add 3 more columns to the right with incorrect answers like in a multiple choice test.

Settings
--------

The settings are kept in a file named MCFlashCards.ini which sits in the same folder as the .exe, so they stay
with the program and are read back the next time it is run.

One setting is offered at the moment, the "ntfy channel", shown on the main form.  Put the name of a channel
(see https://ntfy.sh) in the text box and, when a set of cards has been completed, MCFlashCards sends a message
to that channel through ntfy, so the result can be read on a phone or another computer.  Leave the text box
blank, which is the default, and nothing at all is sent.  A whole address may be used instead of a channel name
to send to a private ntfy server.  The notification is tried before the line of the set is written to the results
file, and what it did, sent, failed with the reason, or no channel set, is written with that set and shown in the
box which closes the set.  A notification which cannot be sent never upsets a study session, and a set which
finished without a notification says why rather than leaving it to be guessed at.

Testing
--------

The settings, the notification sent when a set is completed, and the rules for what the score may count are
checked by a unit test which needs no window and no study session: from the command line,

    MCFlashCards.exe --test

prints one line per check and ends with the number of checks which failed as its exit status, so zero means
all of them passed.  The tests keep their own settings file, MCFlashCards-unit-test.ini, next to the .exe, and
never read or write MCFlashCards.ini, so they cannot change the channel you are subscribed to; the
notifications they send go to topics of their own which nothing else reads.  The few checks which really
reach ntfy need a connection, and say so when there isn't one.

![ScreenShot](https://github.com/jdunne525/MCFlashCards/blob/master/screenshot.PNG?raw=true)