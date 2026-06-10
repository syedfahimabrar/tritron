using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using Model;
using TritronJudge.DTOS;

namespace TritronJudge.App_Start
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            Mapper.CreateMap<Contest, ContestDto>();
            Mapper.CreateMap<ContestDto, Contest>();
            Mapper.CreateMap<Problem, ProblemDto>();
            Mapper.CreateMap<ProblemDto, Problem>();
            Mapper.CreateMap<Submission, SubmissionDto>();
            Mapper.CreateMap<SubmissionDto, Submission>();
        }
    }
}