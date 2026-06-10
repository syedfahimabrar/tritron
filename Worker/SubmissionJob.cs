using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DAL;
using Model;
using RestrictedProcess;

namespace Worker
{
    public class SubmissionJob : IJob
    {

        private readonly SynchronizedHashtable processingSubmissionIds;

        private bool stopping;
        private ITritronUnitOfWork unitOfWork;
        public SubmissionJob(string name, SynchronizedHashtable processingSubmissionIds)
        {
            this.Name = name;
            this.stopping = false;

            this.unitOfWork = new TritronUnitOfWork(new AppContext());
            this.processingSubmissionIds = processingSubmissionIds;
        }
        

        public string Name { get; set; }

        public void Start()
        {

            while (!this.stopping)
            {
                var submission = new Submission();
                submission = unitOfWork.SubmissionRepository.GetSubmissionForProcessing();

                if (submission == null)
                {
                    // No submission available. Wait 1 second and try again.
                    Thread.Sleep(1000);
                    continue;
                }

                if (!this.processingSubmissionIds.Add(submission.Id))
                {
                    // Other thread is processing the same submission. Wait the other thread to set Processing to true and then try again.
                    Thread.Sleep(100);
                    continue;
                }

                try
                {
                    submission.IsProcessing = true;
                    unitOfWork.SubmissionRepository.Update(submission);
                    unitOfWork.Save();
                }
                catch (Exception exception)
                {

                    this.processingSubmissionIds.Remove(submission.Id);
                    throw;
                }

                submission.ProcessingComment = null;
                try
                {
                    this.ProcessSubmission(submission);
                }
                catch (Exception exception)
                {
                    EventLog.WriteEntry("Application", exception.ToString(), EventLogEntryType.Error);
                    submission.ProcessingComment = string.Format("Exception in ProcessSubmission: {0}", exception.Message);
                }

                submission.IsProcessed = true;
                submission.IsProcessing = false;

                unitOfWork.SubmissionRepository.Update(submission);

                try
                {
                    unitOfWork.Save();
                }
                catch (Exception exception)
                {
                    Console.WriteLine(exception);
                }

                // Next line removes the submission from the list. Fixes problem with retesting submissions.
                this.processingSubmissionIds.Remove(submission.Id);
            }


        }

        public void Stop()
        {
            this.stopping = true;
        }

        private void ProcessSubmission(Submission submission)
        {
            // TODO: Check for N+1 queries problem

            CompilerResult result = new CompilerResult();
            Compiler compiler = new Compiler(submission.Language, submission.Id, submission);
            result = compiler.Compile();
            submission.IsCompiledSuccessfully = result.IsCompiledSuccessfully;
            submission.CompilerComment = result.CompilerComment;

            if (!result.IsCompiledSuccessfully)
            {
                return;
            }
            string path = Directory.GetCurrentDirectory().ToString();
            path += @"\" + submission.Id + ".exe";
            IExecutor executor = new RestrictedProcessExecutor();
            //string path = "2 20";
            string input, output;
            Problem problem = this.unitOfWork.ProblemRepository.GetById(submission.Problem.Id);
            byte[] inputbyte = problem.InputData;
            byte[] outputbyte = problem.OutputData;
            if (inputbyte == null)
            {
                input = "";
            }
            else
            {
                input = System.Text.Encoding.UTF8.GetString(inputbyte);
            }
            if (outputbyte == null)
            {
                output = "";
            }
            else
            {
                output = System.Text.Encoding.UTF8.GetString(outputbyte);
            }
            int timelimit = submission.Problem.TimeLimit;
            int memorylimit = submission.Problem.MemoryLimit;
            if (memorylimit == 0)
                memorylimit = (int)500000000;
            List<string> arg = new List<string>();
            //arg.Add(path);
            path = path;
            ProcessExecutionResult executionresult = executor.Execute(path, input, timelimit,
                memorylimit, arg);
            ProcessExecutionResult temp = executionresult;
            if (executionresult.Type == ProcessExecutionResultType.MemoryLimit)
                submission.CompilerComment = "Memory Limit";
            else if (executionresult.Type == ProcessExecutionResultType.TimeLimit)
                submission.CompilerComment = "Time Limit";
            else if (executionresult.Type == ProcessExecutionResultType.RunTimeError)
                submission.CompilerComment = "Runtime Error";
            else if (executionresult.Type == ProcessExecutionResultType.Success)
            {
                IEnumerable<Submission> accepted = this.unitOfWork.SubmissionRepository.Get(c => c.Participant.Id == submission.Participant.Id && c.Problem.Id == submission.Problem.Id && c.CompilerComment == "Accepted");
                int cnt = 0;
                if (Checknull.IsNullOrEmpty(accepted))
                    cnt = 0;
                else cnt = 1;

                if (executionresult.ReceivedOutput == output && cnt == 0)
                {
                    submission.CompilerComment = "Accepted";
                    if (submission.Contest != null && submission.IsContestTime ==  true)
                    {
                        IEnumerable<Submission> failedsubmissions = this.unitOfWork.SubmissionRepository.Get(c => c.Participant.Id == submission.Participant.Id && c.Problem.Id == submission.Problem.Id && c.CompilerComment == "Wrong Answer" || c.CompilerComment == "Time Limit" || c.CompilerComment == "Runtime Error" || c.CompilerComment == "Memory Limit");
                        var time = (double)(submission.Contest.EndTime - DateTime.Now).TotalMilliseconds;
                        Standing standing = this.unitOfWork.StandingRepository.GetStandingForProcessing(submission.Participant.Id,
                            submission.Contest.Id);
                        if (Checknull.IsNullOrEmpty(failedsubmissions))
                            cnt = 0;
                        else cnt = failedsubmissions.Count();
                        if (cnt==0)
                        {

                            standing.score += time;
                            this.unitOfWork.StandingRepository.Update(standing);
                            this.unitOfWork.Save();
                        }
                        else
                        {
                            int cnto = failedsubmissions.Count();
                            standing.score += time - (10 * 60 * 100 * cnto);
                            this.unitOfWork.StandingRepository.Update(standing);
                            this.unitOfWork.Save();
                        }
                    }

                }
                else if (executionresult.ReceivedOutput == output)
                {
                    submission.CompilerComment = "Duplicate";
                }
                else if(executionresult.ExitCode!=0)
                {
                    submission.CompilerComment = "Runtime Error";
                }
                else
                {
                    submission.CompilerComment = "Wrong Answer";
                }
            }
            else
            {
                submission.CompilerComment = executionresult.ErrorOutput;
            }
            path = path;

            this.unitOfWork.SubmissionRepository.Update(submission);
            unitOfWork.Save();

        }

        private void CalculatePointsForSubmission(Submission submission)
        {
            //// Internal joke: submission.Points = new Random().Next(0, submission.Problem.MaximumPoints + 1) + Weather.Instance.Today("Sofia").IsCloudy ? 10 : 0;
            //if (submission.Problem.Tests.Count == 0 || submission.TestsWithoutTrialTestsCount == 0)
            //{
            //    submission.Points = 0;
            //}
            //else
            //{
            //    submission.Points = (submission.CorrectTestRunsWithoutTrialTestsCount * submission.Problem.MaximumPoints) / submission.TestsWithoutTrialTestsCount;
            //}
        }
    }
}
