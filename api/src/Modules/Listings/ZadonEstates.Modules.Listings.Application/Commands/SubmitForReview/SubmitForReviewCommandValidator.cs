using FluentValidation;

namespace ZadonEstates.Modules.Listings.Application.Commands.SubmitForReview;

public sealed class SubmitForReviewCommandValidator : AbstractValidator<SubmitForReviewCommand>
{
    public SubmitForReviewCommandValidator()
    {
        RuleFor(x => x.ListingId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
    }
}
