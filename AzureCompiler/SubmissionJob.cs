using DAL;
using Model;
using RestrictedProcess;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace AzureCompiler
{
    public class SubmissionJob : IJob
    {

        private readonly SynchronizedHashtable processingSubmissionIds;

        private bool stopping;
        private ITritronUnitOfWork unitOfWork;
        public SubmissionJob(string name, SynchronizedHashtable processingSubmissionIds)
        {
            Name = name;
            stopping = false;

            unitOfWork = new TritronUnitOfWork(new AppContext());
            this.processingSubmissionIds = processingSubmissionIds;
        }


        public string Name { get; set; }

        public void Start()
        {

            while (!stopping)
            {
                Submission submission = new Submission();
                submission = unitOfWork.SubmissionRepository.GetSubmissionForProcessing();

                if (submission == null)
                {
                    // No submission available. Wait 1 second and try again.
                    Thread.Sleep(1000);
                    continue;
                }

                if (!processingSubmissionIds.Add(submission.Id))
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
                catch (Exception)
                {

                    processingSubmissionIds.Remove(submission.Id);
                    throw;
                }

                submission.ProcessingComment = null;
                try
                {
                    ProcessSubmission(submission);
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
                processingSubmissionIds.Remove(submission.Id);
            }


        }

        public void Stop()
        {
            stopping = true;
        }

        private void ProcessSubmission(Submission submission)
        {
            // TODO: Check for N+1 queries problem
            Console.WriteLine("SubmissionJob Started with {0}", submission.Id);
            CompilerResult result = new CompilerResult();
            Compiler compiler = new Compiler(submission.Language, submission.Id, submission);
            IAsyncResult resul;
            Action action = () =>
            {
                result = compiler.Compile();
                submission.IsCompiledSuccessfully = result.IsCompiledSuccessfully;
                submission.CompilerComment = result.CompilerComment;
            };

            resul = action.BeginInvoke(null, null);

            if (resul.AsyncWaitHandle.WaitOne(10000))
            {
                Console.WriteLine("Code Compiled Successfully");
            }
            else
            {
                Console.WriteLine("Compiler Timed Out");
                submission.CompilerComment = "Compiler timed out";
                return;
            }

            if (!result.IsCompiledSuccessfully)
            {
                return;
            }
            string path = Directory.GetCurrentDirectory().ToString();
            path += @"\" + submission.Id + ".exe";
            IExecutor executor = new RestrictedProcessExecutor();
            //string path = "2 20";
            string input, output;
            Problem problem = unitOfWork.ProblemRepository.GetById(submission.Problem.Id);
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
            {
                memorylimit = 500000000;
            }

            List<string> arg = new List<string>();
            //arg.Add(path);
            path = path;
            ProcessExecutionResult executionresult = executor.Execute(path, input, timelimit,
                memorylimit, arg);
            ProcessExecutionResult temp = executionresult;
            Console.WriteLine("Code runned Successfully");
            if (executionresult.Type == ProcessExecutionResultType.MemoryLimit)
            {
                submission.CompilerComment = "Memory Limit";
            }
            else if (executionresult.Type == ProcessExecutionResultType.TimeLimit)
            {
                submission.CompilerComment = "Time Limit";
            }
            else if (executionresult.Type == ProcessExecutionResultType.RunTimeError)
            {
                submission.CompilerComment = "Runtime Error";
            }
            else if (executionresult.Type == ProcessExecutionResultType.Success)
            {
                IEnumerable<Submission> accepted = unitOfWork.SubmissionRepository.Get(c => c.Participant.Id == submission.Participant.Id && c.Problem.Id == submission.Problem.Id && c.CompilerComment == "Accepted");
                int cnt = 0;
                if (Checknull.IsNullOrEmpty(accepted))
                {
                    cnt = 0;
                }
                else
                {
                    cnt = 1;
                }

                if (executionresult.ReceivedOutput == output && cnt == 0)
                {
                    submission.CompilerComment = "Accepted";
                    if (submission.Contest != null && submission.IsContestTime == true)
                    {
                        IEnumerable<Submission> failedsubmissions = unitOfWork.
                            SubmissionRepository.
                            Get(c => c.Participant.Id == submission.Participant.Id &&
                                     c.Problem.Id == submission.Problem.Id &&
                                     c.IsContestTime
                                     ).Where(c => c.CompilerComment != "Accepted" &&
                                                  c.CompilerComment != "Duplicate" &&
                                                  c.CompilerComment != null);


                        //IEnumerable<Submission> failedsubmission =
                        //    unitOfWork.SubmissionRepository.GetFailedSubmissionForParticipant(submission.Participant.Id,
                        //        submission.Problem.Id);
                        double time = (submission.SubmissionTime - submission.Contest.StarTime).TotalMilliseconds;
                        Standing standing = unitOfWork.StandingRepository.GetStandingForProcessing(submission.Participant.Id,
                                                    submission.Contest.Id);
                        if (Checknull.IsNullOrEmpty(failedsubmissions))
                        {
                            cnt = 0;
                        }
                        else
                        {
                            cnt = failedsubmissions.Count();
                        }

                        if (cnt == 0)
                        {

                            standing.score += time;
                            unitOfWork.StandingRepository.Update(standing);
                            unitOfWork.Save();
                        }
                        else
                        {
                            int cnto = failedsubmissions.Count();
                            standing.score += time + TimeSpan.FromMinutes(cnto * 20).TotalMilliseconds;
                            unitOfWork.StandingRepository.Update(standing);
                            unitOfWork.Save();
                        }
                    }

                }
                else if (executionresult.ReceivedOutput == output)
                {
                    submission.CompilerComment = "Duplicate";
                }
                else if (executionresult.ExitCode != 0)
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

            unitOfWork.SubmissionRepository.Update(submission);
            unitOfWork.Save();
            Console.WriteLine("Judged Successfully");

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
