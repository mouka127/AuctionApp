using System.Data;
using AuctionApp.Core;
using AuctionApp.Core.Interfaces;
using AuctionApp.Models.Auctions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuctionApp.Controllers
{
    [Authorize]
    public class AuctionsController : Controller
    {
        private IAuctionService _auctionService;

        public AuctionsController(IAuctionService auctionService)
        {
            _auctionService = auctionService;
        }
        // GET: AuctionsController
        public ActionResult Index()
        {
            var auctions = _auctionService.GetAllOngoingAuctions();
            var auctionVms = new List<AuctionVM>();

            foreach (var auction in auctions)
            {
                auctionVms.Add(new AuctionVM
                {
                    Id = auction.Id,
                    AuctionName = auction.AuctionName,
                    StartPrice = auction.StartPrice,
                    EndTime = auction.EndTime,
                    HighestBid = auction.GetHighestBid()
                });
            }

            return View(auctionVms);
        }

        // GET: AuctionsController/Details/5
        public ActionResult Details(int id)
        {
            var auction = _auctionService.GetAuction(id);
            if (auction == null)
            {
                return NotFound();
            }

            AuctionDetailsVM model = new AuctionDetailsVM
            {
                AuctionName = auction.AuctionName,
                AuctionDescription = auction.AuctionDescription,
                OwnerId = auction.OwnerId,
                StartPrice = auction.StartPrice,
                EndTime = auction.EndTime,
                Bids = auction.Bids.Select(b => new BidVM
                {
                    BidderId = b.BidderId,
                    BidSize =  b.BidSize,
                    BidTime = b.BidTime,
                }).ToList()
            };

            ViewBag.AuctionId = id;
            return View(model);
        }

        // GET: AuctionsController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AuctionsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateAuctionVM createAuctionVm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string auctionName = createAuctionVm.AuctionName;
                    string auctionDescription = createAuctionVm.AuctionDescription;
                    string userName = User.Identity.Name;
                    int startPrice = createAuctionVm.StartPrice;
                    DateTime endTime = createAuctionVm.EndTime;
                    _auctionService.CreateAuction(auctionName, auctionDescription, userName, startPrice, endTime);
                    return RedirectToAction("Index");
                }
                return View(createAuctionVm);
            }
            catch (ArgumentException ex)
            {
                return View(createAuctionVm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PlaceBid(int auctionId, int amount)
        {
            string? bidderId = User.Identity?.Name;

            if (bidderId == null)
            {
                return Unauthorized();
            }

            try
            {
                _auctionService.PlaceBid(auctionId, bidderId, amount);
            }
            catch (ArgumentException e)
            {
                TempData["Error"] = e.Message;
            }
            return RedirectToAction("Details", new { id = auctionId });
        }

        // GET: AuctionsController/Edit/5
        public ActionResult Edit(int id)
        {
            Auction? auction = _auctionService.GetAuction(id);
            if (auction == null)
            {
                return NotFound();
            }

            if (!auction.IsOwnedBy(User.Identity!.Name!))
            {
                return Forbid();
            }

            EditAuctionVM vm = new EditAuctionVM
            {
                Id = auction.Id,
                AuctionName = auction.AuctionName,
                AuctionDescription = auction.AuctionDescription
            };
            return View(vm);
        }

        // POST: AuctionsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EditAuctionVM editAuctionVm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _auctionService.UpdateDescription(editAuctionVm.AuctionDescription, editAuctionVm.Id, User.Identity.Name);
                    return RedirectToAction(nameof(Index));
                }
                return View(editAuctionVm);
            }
            catch
            {
                return BadRequest();
            }
        }

        public ActionResult MyActiveAuctions()
        {
            string? userId = User.Identity?.Name;
            if (userId == null)
                return Unauthorized();

            List<Auction> auctions = _auctionService.GetActiveAuctionsByBidder(userId);
            List<AuctionVM> model = new List<AuctionVM>();
            foreach (var auction in auctions)
            {
                model.Add(new AuctionVM
                {
                    Id = auction.Id,
                    AuctionName = auction.AuctionName,
                    StartPrice = auction.StartPrice,
                    EndTime = auction.EndTime
                });
            }
            return View(model);
        }

        public ActionResult MyWonAuctions()
        {
            string? userId = User.Identity?.Name;
            if (userId == null)
                return Unauthorized();
            
            List<Auction> auctions = _auctionService.GetWonAuctions(userId);
            List<AuctionVM> model = new List<AuctionVM>();

            foreach (Auction auction in auctions)
            {
                model.Add(new AuctionVM
                {
                    Id = auction.Id,
                    AuctionName = auction.AuctionName,
                    StartPrice = auction.StartPrice,
                    HighestBid = auction.GetHighestBid(),
                    EndTime = auction.EndTime
                });
            }
            return View(model);
        }

        // GET: AuctionsController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AuctionsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
