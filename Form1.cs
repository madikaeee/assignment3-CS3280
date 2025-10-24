namespace assignment3
{
    public partial class Form1 : Form
    {
        #region attributes
        /// <summary>
        /// number of students for array
        /// </summary>
        int numStudents;

        /// <summary>
        /// number of assignments for array
        /// </summary>
        int numAssignments;

        /// <summary>
        /// assignments selected
        /// </summary>
        int numAssignmentsAccessed;

        /// <summary>
        /// score on assignment
        /// </summary>
        int scoreAssign;


        /// <summary>
        /// location in the array
        /// </summary>
        int array_location;


        /// <summary>
        /// array of students
        /// </summary>
        private string[] StudentNames;

        /// <summary>
        /// array of scores
        /// </summary>
        private int[,] StudentScores;
        #endregion

        public Form1()
        {
            InitializeComponent();
        }



        //didnt mean to click on this
        //i still cant figure out how to get rid of it without making the form crash
        /// <summary>
        /// not used
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void navigateBox_Enter(object sender, EventArgs e)
        {

        }
        #region buttons

        /// <summary>
        /// when display button clicked, list students
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void displayBtn_Click(object sender, EventArgs e)
        {
            statsBox.Text="STUDENT";
                for (int k = 0; k<numAssignments; k++)
                {
                    statsBox.Text+= "\t#"+(k+1);
                }
                statsBox.Text += "\tAVG\tGRADE\n";

            //loop for name
            for (int i = 0; i<numStudents; i++)
            {
                statsBox.Text += StudentNames[i];
                statsBox.Text += "\t\t";


                //loop for score
                int totalScore = 0;

                for (int j = 0; j < numAssignments; j++)
                {
                    statsBox.Text += StudentScores[i, j].ToString()+"\t";
                    totalScore += StudentScores[i, j];
                }

                // Calculate the average score
                double average = (double)totalScore / numAssignments;
                char letterGrade;

                if (average > 93)
                {
                    letterGrade = 'A';
                }
                else if (average > 83)
                {
                    letterGrade = 'B';
                }
                else if (average > 73)
                {
                    letterGrade = 'C';
                }
                else if (average > 63)
                {
                    letterGrade = 'D';
                }
                else
                {
                    letterGrade = 'F';
                }

                // Display the average score and letter grade
                statsBox.Text += average.ToString() + "\t";
                statsBox.Text += letterGrade.ToString() + "\n";
            }    
    }

        /// <summary>
        /// when button clicked everything is reset 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void resetBtn_Click(object sender, EventArgs e)
        {
            //reset all input
            StudentNames = new string[] { };
            StudentScores = new int[,] { };
            numAssignmentLbl.Text="Enter Assignment Number:";
            nameLbl.Text="Student #1 name";
            //invalid_input5.Text = "";

            //set everything back to 0
            numStudents=0;
            numAssignments=0;
            numAssignmentsAccessed=0;
            scoreAssign=0;
            array_location=0;

            statsBox.Text="";
            nameTxt.Text="";
            studentNumTxt.Text="0";
            numAssignTxt.Text="0";
            assignmentNumTxt.Text="0";
            scoreTxt.Text="0";

            invalid_input1.Text = "";
            invalid_input2.Text = "";
            invalid_input3.Text = "";
            invalid_input4.Text = "";
            firstStudentBtn.Enabled = false;
            previousBtn.Enabled = false;
            nextBtn.Enabled = false;
            lastBtn.Enabled = false;
            saveNameBtn.Enabled = false;
            saveScoreBtn.Enabled = false;
            displayBtn.Enabled = false;
        }

        /// <summary>
        /// when button clicked, buttons enabled, creates array to store name and scores
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void submitCountsBtn_Click(object sender, EventArgs e)
        {
            //holds names in array
            StudentNames=new string[numStudents];
            StudentScores=new int[numStudents, numAssignments];


            for (int i = 0; i<numStudents; i++)
            {
                StudentNames[i]="Student #"+(i+1);
            }

            //array to hold student assignments

            for (int i = 0; i<numStudents; i++)
            {
                for (int j = 0; j<numAssignments; j++)
                {
                    StudentScores[i, j] = 0;
                }
            }
            //enable rest of buttons if data is valid
            numAssignmentLbl.Text = "Enter Assignment Number (1-"+numAssignments+ "):";
            array_location = 0;
            firstStudentBtn.Enabled = true;
            previousBtn.Enabled = true;
            nextBtn.Enabled = true;
            lastBtn.Enabled = true;
            saveNameBtn.Enabled = true;
            saveScoreBtn.Enabled=true;

        }


        /// <summary>
        /// when clicked allows user to go all the way back to the first student
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void firstStudentBtn_Click(object sender, EventArgs e)
        {

            //set array to 0
            array_location=0;
            //display name
            nameLbl.Text=StudentNames[array_location];
        }


        /// <summary>
        /// allows user to go back by 1 student
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void previousBtn_Click(object sender, EventArgs e)
        {
            //move student index down by 1, cant pass 0
            //display student name

            if (array_location>0)
            {
                array_location--;
                nameLbl.Text=StudentNames[array_location];
            }
            else{
                nextBtn.Enabled = false;
            }

        }


        /// <summary>
        /// moves to next student to fill in info
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void nextBtn_Click(object sender, EventArgs e)
        {
            //move student index up by 1, cant pass # of students
            
            if (array_location<numStudents-1)
            {
                array_location++;
                nameLbl.Text=StudentNames[array_location];
            }

            else
            {
                nextBtn.Enabled=false;
            }
        }

        /// <summary>
        /// goes to last student when cliked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void lastBtn_Click(object sender, EventArgs e)
        {
            //display the final students names
            array_location=numStudents-1;
            nameLbl.Text=StudentNames[array_location];

        }

        /// <summary>
        /// saves name user enters
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void saveNameBtn_Click(object sender, EventArgs e)
        {
            //save name based on index
            StudentNames[array_location]=nameTxt.Text;
        }

        /// <summary>
        /// saves score entered for each name and assignment number
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void saveScoreBtn_Click(object sender, EventArgs e)
        {
            //validate data
            //display error labels if invalid
            if (numAssignmentsAccessed > 0 && numAssignmentsAccessed <= numAssignments)
            {
                StudentScores[array_location, numAssignmentsAccessed-1]=scoreAssign;
                displayBtn.Enabled = true;
            }

        }

        /// <summary>
        /// makes sure input is valid when number of students is entered
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void studentNumTxt_TextChanged(object sender, EventArgs e)
        {
            //sets array to 0
            int student_int = 0;

            if (!Int32.TryParse(studentNumTxt.Text, out student_int))
            {
                invalid_input1.Text = "Entry is Invalid";
            }
            else
            {
                invalid_input1.Text = "";
            }

            ////makes sure # of students is less than 10
            if (student_int<1||student_int>10)
            {
                invalid_input1.Text="entry is invalid";
            }

            else
            {
                invalid_input1.Text="";
            }
            if (invalid_input1.Text=="" && invalid_input2.Text=="")
            {
                submitCountsBtn.Enabled = true;
            }

            numStudents=student_int;

        }
        #endregion

        /// <summary>
        /// when the assignment number is changed, it will make sure input is valid
        /// if not valid it will give an error
        /// if valid the submit button will turn on
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void numAssignTxt_TextChanged(object sender, EventArgs e)
        {
            int numAssignment_int = 0;

            if (!Int32.TryParse(numAssignTxt.Text, out numAssignment_int))
            {
                invalid_input2.Text="entry is invalid";
            }
            else
            {
                invalid_input2.Text = "";
            }

            ////makes sure assignment # is less than 100, and more than 1
            if (numAssignment_int<1 || numAssignment_int>100)
            {
                invalid_input2.Text="entry is invalid";
            }
            else
            {
                invalid_input2.Text="";
            }

            if (invalid_input1.Text=="" && invalid_input2.Text=="")
            {
                submitCountsBtn.Enabled=true;
            }
            //sets number
            numAssignments=numAssignment_int;

        }


        #region studentInfo
        /// <summary>
        /// when assignment number is entered check if entry is valid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void assignmentNumTxt_TextChanged(object sender, EventArgs e)
        {
            int assign_num_int = 0;

            //make sure # is an int
            if (!Int32.TryParse(assignmentNumTxt.Text, out assign_num_int))
            {
                invalid_input3.Text = "Entry is Invalid";
            }
            else
            {
                invalid_input3.Text = "";
            }

            //make sure # is less than our number of assignments
            if (assign_num_int < 1 || assign_num_int > numAssignments)
            {
                invalid_input3.Text = "Entry is Invalid";
            }
            else
            {
                invalid_input3.Text = "";
            }

            //set # up top
            numAssignmentsAccessed = assign_num_int;
        }


        /// <summary>
        /// when assignment score is entered check if input is valid
        /// if both score and assignment are valid, enable save score button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void scoreTxt_TextChanged(object sender, EventArgs e)
        {
            int score_int = 0;
            if (!Int32.TryParse(scoreTxt.Text, out int scoreInt))
            {
                invalid_input4.Text="entry is invalid";
            }
            else
            {
                invalid_input4.Text="";
                //scoreInt=Int32.Parse(scoreTxt.Text);
            }

            if (scoreInt<0 || scoreInt>100)
            {
                invalid_input4.Text="entry is invalid";
            }
            else
            {
                invalid_input4.Text="";
                scoreAssign=scoreInt;
                saveScoreBtn.Enabled=true;
               
            }
            //if (invalid_input3.Text=="" && invalid_input4.Text=="")
            //{
            //    scoreAssign=score_int;
            //    saveScoreBtn.Enabled = true;
            //}



            #endregion


        }

    }
}
