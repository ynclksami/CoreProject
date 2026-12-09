using EntityLayer.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.ValidationRules
{
    public class NotificationValidator : AbstractValidator<Notification>
    {
        public NotificationValidator()
        {
            RuleFor(x => x.Type).NotEmpty().WithMessage("Notification name cannot be empty.");
            RuleFor(x => x.Type).MaximumLength(50).WithMessage("Notification name must be a maximum of 50 characters.");
            RuleFor(x => x.Detail).MinimumLength(15).WithMessage("Notification name must be at least 15 characters.");
        }
    }
}
