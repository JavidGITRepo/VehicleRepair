using MediatR;
using RL.Backend.Exceptions;
using RL.Backend.Models;
using RL.Data;
using RL.Data.DataModels;

namespace RL.Backend.Commands.Handlers.Plans
{
    public class AddUserToPlanProcedureCommandHandler : IRequestHandler<AddUserToPlanProcedureCommand, ApiResponse<Unit>>
    {
        private readonly RLContext _context;

        public AddUserToPlanProcedureCommandHandler(RLContext context)
        {
            _context = context;
        }


        public async Task<ApiResponse<Unit>> Handle(AddUserToPlanProcedureCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.PlanId < 1)
                    return ApiResponse<Unit>.Fail(new BadRequestException("Invalid PlanId"));
                if (request.ProcedureId < 1)
                    return ApiResponse<Unit>.Fail(new BadRequestException("Invalid ProcedureId"));

                var lstUserPlanProcedure = _context.UserPlanProcedure.Where(p => p.PlanId == request.PlanId && p.ProcedureId == request.ProcedureId);
                _context.UserPlanProcedure.RemoveRange(lstUserPlanProcedure);
                foreach (var item in request.UserId)
                {
                    
                    _context.UserPlanProcedure.Add(new UserPlanProcedure { UserId = item, PlanId = request.PlanId, ProcedureId = request.ProcedureId });
                }

                await _context.SaveChangesAsync();

                return ApiResponse<Unit>.Succeed(new Unit());
            }
            catch (Exception e)
            {
                return ApiResponse<Unit>.Fail(e);
            }
        }
    }
}
