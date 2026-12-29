using System;
using System.Threading.Tasks;
using BookingHub.Contracts.Catalog;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Components
{
    public partial class SpecializationForm : ApiComponentBase
    {
        private readonly LocalizedTextModel _name = new LocalizedTextModel();
        private string _code = string.Empty;

        [Parameter, EditorRequired]
        public Guid CategoryId { get; set; }

        [Parameter]
        public EventCallback OnCreated { get; set; }

        private async Task CreateAsync()
        {
            var request = new CreateSpecializationRequest { Code = _code, Name = _name.ToDto() };

            if (await RunAsync(() => Api.CreateSpecializationAsync(CategoryId, request)))
            {
                await OnCreated.InvokeAsync();
            }
        }
    }
}
