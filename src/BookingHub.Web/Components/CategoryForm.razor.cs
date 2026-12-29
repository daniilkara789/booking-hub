using System.Threading.Tasks;
using BookingHub.Contracts.Catalog;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Components
{
    public partial class CategoryForm : ApiComponentBase
    {
        private readonly LocalizedTextModel _name = new LocalizedTextModel();
        private string _code = string.Empty;
        private int _slotStepMinutes = 30;
        private int _minLeadTimeMinutes = 60;
        private int _changeDeadlineMinutes = 120;
        private int _maxAdvanceDays = 30;

        [Parameter]
        public EventCallback OnCreated { get; set; }

        private async Task CreateAsync()
        {
            var request = new CreateCategoryRequest
            {
                Code = _code,
                Name = _name.ToDto(),
                SlotStepMinutes = _slotStepMinutes,
                MinLeadTimeMinutes = _minLeadTimeMinutes,
                ChangeDeadlineMinutes = _changeDeadlineMinutes,
                MaxAdvanceDays = _maxAdvanceDays
            };

            if (await RunAsync(() => Api.CreateCategoryAsync(request)))
            {
                await OnCreated.InvokeAsync();
            }
        }
    }
}
