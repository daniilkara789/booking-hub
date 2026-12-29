using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookingHub.Contracts.Catalog;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Components
{
    public partial class ServiceForm : ApiComponentBase
    {
        private readonly LocalizedTextModel _name = new LocalizedTextModel();
        private readonly LocalizedTextModel _description = new LocalizedTextModel();
        private Guid? _specializationId;
        private int _durationMinutes = 60;
        private decimal _price;

        [Parameter, EditorRequired]
        public Guid OrganizationId { get; set; }

        [Parameter, EditorRequired]
        public string CurrencyCode { get; set; } = string.Empty;

        [Parameter, EditorRequired]
        public IReadOnlyList<SpecializationResponse> Specializations { get; set; } = null!;

        [Parameter]
        public EventCallback OnCreated { get; set; }

        private async Task CreateAsync()
        {
            var request = new CreateServiceRequest
            {
                SpecializationId = _specializationId.GetValueOrDefault(),
                Name = _name.ToDto(),
                Description = _description.ToOptionalDto(),
                DurationMinutes = _durationMinutes,
                Price = _price
            };

            if (await RunAsync(() => Api.CreateServiceAsync(OrganizationId, request)))
            {
                await OnCreated.InvokeAsync();
            }
        }
    }
}
