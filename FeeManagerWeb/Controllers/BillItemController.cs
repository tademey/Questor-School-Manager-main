using FeeManagerApplication.Finance.Commands.CreateBillItem;
using FeeManagerApplication.Finance.Commands.DeleteBillItem;
using FeeManagerApplication.Finance.Commands.UpdateBillItem;
using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.Queries.GetAllBillItems;
using FeeManagerApplication.Finance.Queries.GetBillItemById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FeeManagerWeb.Controllers
{
    public class BillItemController : Controller
    {
        private readonly IMediator _mediator;

        public BillItemController(IMediator mediator)
            => _mediator = mediator;

        // GET: BillItem
        public async Task<IActionResult> Index()
        {
            try
            {
                var billItems = await _mediator.Send(new GetAllBillItemsQuery());

                if (TempData["SuccessMessage"] != null)
                    ViewBag.SuccessMessage = TempData["SuccessMessage"];
                if (TempData["ErrorMessage"] != null)
                    ViewBag.ErrorMessage = TempData["ErrorMessage"];

                return View(billItems);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error loading bill items: {ex.Message}";
                return View(new List<BillItemDTO>());
            }
        }

        // GET: BillItem/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var billItem = await _mediator.Send(new GetBillItemByIdQuery(id));
                if (billItem == null)
                {
                    TempData["ErrorMessage"] = "Bill item not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(billItem);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading bill item: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: BillItem/Create
        public IActionResult Create()
        {
            return View(new CreateBillItemDTO());
        }

        // POST: BillItem/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBillItemDTO createDto)
        {
            if (!ModelState.IsValid)
                return View(createDto);

            try
            {
                await _mediator.Send(new CreateBillItemCommand(createDto.BillCode, createDto.BillName, createDto.BillDescription, createDto.AllocationPriority));
                TempData["SuccessMessage"] = "Bill item created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(createDto);
            }
        }

        // GET: BillItem/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                var billItem = await _mediator.Send(new GetBillItemByIdQuery(id));
                if (billItem == null)
                {
                    TempData["ErrorMessage"] = "Bill item not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(new UpdateBillItemDTO
                {
                    Id = billItem.Id,
                    BillCode = billItem.BillCode,
                    BillName = billItem.BillName,
                    BillDescription = billItem.BillDescription,
                    AllocationPriority = billItem.AllocationPriority
                });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading bill item: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: BillItem/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, UpdateBillItemDTO updateDto)
        {
            if (id != updateDto.Id)
            {
                TempData["ErrorMessage"] = "Invalid bill item ID.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
                return View(updateDto);

            try
            {
                await _mediator.Send(new UpdateBillItemCommand(id, updateDto.BillCode, updateDto.BillName, updateDto.BillDescription, updateDto.AllocationPriority));
                TempData["SuccessMessage"] = "Bill item updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(updateDto);
            }
        }

        // GET: BillItem/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var billItem = await _mediator.Send(new GetBillItemByIdQuery(id));
                if (billItem == null)
                {
                    TempData["ErrorMessage"] = "Bill item not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(billItem);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading bill item: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: BillItem/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                await _mediator.Send(new DeleteBillItemCommand(id));
                TempData["SuccessMessage"] = "Bill item deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting bill item: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
