using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookingHub.Contracts.Catalog;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Components
{
    public partial class SpecialistForm : ApiComponentBase
    {
        private readonly LocalizedTextModel _fullName = new LocalizedTextModel();
        private readonly LocalizedTextModel _bio = new LocalizedTextModel();
        private Guid? _specializationId;

        [Parameter, EditorRequired]
        public Guid OrganizationId { get; set; }

        [Parameter, EditorRequired]
        public IReadOnlyList<SpecializationResponse> Specializations { get; set; } = null!;

        [Parameter]
        public EventCallback<Guid> OnCreated { get; set; }

        private async Task CreateAsync()
        {
            var request = new CreateSpecialistRequest
            {
                SpecializationId = _specializationId.GetValueOrDefault(),
                FullName = _fullName.ToDto(),
                Bio = _bio.ToOptionalDto()
            };
            CreatedResponse? created = null;

            if (await RunAsync(async () => created = await Api.CreateSpecialistAsync(OrganizationId, request)))
            {
                await OnCreated.InvokeAsync(created!.Id);
            }
        }
    }
}
