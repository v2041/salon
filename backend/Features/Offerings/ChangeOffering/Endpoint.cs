using Domain.ValueObjects;
using Features.Extensions;
using FluentValidation;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Features.Offerings.ChangeOffering;

public static class Endpoint
{
    public static async Task<IResult> ChangeOfferingAsync(
        [AsParameters] ChangeOfferingRequest request,
        IValidator<ChangeOfferingRequest> validator,
        SalonDbContext db,
        CancellationToken token
    )
    {
        var validationResult = await validator.ValidateAsync(request, token);
        if (!validationResult.IsValid)
            return Results.ValidationProblem(validationResult.ToDictionary());

        var offering = await db.Offerings.FirstOrDefaultAsync(o => o.Id == request.Id, token);
        if (offering == null) return Results.NotFound();            

        if (request.Title is not null)
        {
            var result = offering.ChangeTitle(request.Title);
            if (result.IsFailure) return result.ToProblemDetails();
        }

        if (request.Description is not null)
        {
            var result = offering.ChangeDescription(request.Description);
            if (result.IsFailure) return result.ToProblemDetails();
        }

        if (request.Duration is not null)
        {
            var result = offering.ChangeDuration(request.Duration.Value);
            if (result.IsFailure) return result.ToProblemDetails();
        }

        if (request.Category is not null)
            offering.ChangeCategory(request.Category.Value);
        if (request.Price is not null)
            offering.ChangePrice(Money.FromDecimal(request.Price.Value));
        await db.SaveChangesAsync(token);

        var response = new ChangeOfferingResponse(
            offering.Id,
            offering.Title,
            offering.Description,
            offering.Price,
            offering.Duration,
            offering.Category
        );
        return Results.Ok(response);
    }
}