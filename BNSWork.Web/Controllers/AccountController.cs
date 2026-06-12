using AutoMapper;
using BNSWork.ViewModels;
using BNSWork.Models;
using BNSWork.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BNSWork.Web.Controllers
{

    public class AccountController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AccountController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        [Authorize(Roles = "Teller,Administrator")]

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var accounts = await _unitOfWork.GenericRepository<Account>().GetAllAsync();
            var viewModelList = _mapper.Map<IList<AccountViewModel>>(accounts);

            foreach (var account in viewModelList)
            {
                var user = _unitOfWork.GenericRepository<ApplicationUser>().GetAllAsync(au =>
                    au.Id == account.UserId.ToString().ToLower()).Result.FirstOrDefault();
                account.User = _mapper.Map<UserViewModel>(user);

                var currency = await _unitOfWork.GenericRepository<Currency>().GetByIdAsync((int)account.CurrencyId);
                account.Currency = _mapper.Map<CurrencyViewModel>(currency);
            }
            return View(viewModelList);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Currencies = new SelectList(await _unitOfWork.GenericRepository<Currency>().GetAllAsync(), "Id", "ShortName");
            ViewBag.Users = new SelectList(await _unitOfWork.GenericRepository<ApplicationUser>().GetAllAsync(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AccountViewModel model)
        {

            if (!ModelState.IsValid)
            {
                // Return the view with validation errors
                return View(model);
            }
            var account = _mapper.Map<Account>(model);
            await _unitOfWork.GenericRepository<Account>().InsertAsync(account);
            await _unitOfWork.Save();

            TempData["SuccessMessage"] = "Account created successfully!";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var account = _unitOfWork.GenericRepository<Account>().GetByIdAsync(id).Result;
            var viewModel = _mapper.Map<AccountViewModel>(account);

            ViewBag.Users = new SelectList(await _unitOfWork.GenericRepository<ApplicationUser>().GetAllAsync(), "Id", "Name");
            ViewBag.Currencies = new SelectList(await _unitOfWork.GenericRepository<Currency>().GetAllAsync(), "Id", "ShortName");

            return View(viewModel);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, AccountViewModel model)
        {
            var account = _mapper.Map<Account>(model);
            await _unitOfWork.GenericRepository<Account>().UpdateAsync(account);
            await _unitOfWork.Save();

            TempData["SuccessMessage"] = "Account updated successfully!";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var account = await _unitOfWork.GenericRepository<Account>().GetAllAsync(q => q.Id == id);
            var viewModel = _mapper.Map<AccountViewModel>(account);

            return View(account);

        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, AccountViewModel model)
        {
            await _unitOfWork.GenericRepository<Account>().DeleteAsync(id);
            await _unitOfWork.Save();

            TempData["SuccessMessage"] = "Account deletion successfully!";

            return RedirectToAction("Index");

        }
        [Authorize(Roles = "Teller,Administrator")]
        [HttpGet]
        public async Task<IActionResult> ViewTransactions()
        {
            var transactions = await _unitOfWork.GenericRepository<Transaction>().GetAllAsync();
            var transactionsViewModelList = _mapper.Map<IList<TransactionViewModel>>(transactions);

            foreach (TransactionViewModel transaction in transactionsViewModelList)
            {
                var account = _unitOfWork.GenericRepository<Account>().GetAllAsync(a => a.AccountNumber == transaction.AccountNumber).Result.FirstOrDefault();
                transaction.UserId = account.UserId.ToString();
                transaction.CardNumber = account.CardNumber;

                var user = _unitOfWork.GenericRepository<ApplicationUser>().GetAllAsync(u => u.Id == transaction.UserId).Result.FirstOrDefault();
                transaction.User = _mapper.Map<UserViewModel>(user);
            }
            return View(transactionsViewModelList);
        }

        [Authorize(Roles = "Teller,Administrator")]

        [HttpGet]
        public async Task<IActionResult> CreateTransaction()
        {
            ViewBag.Users = new SelectList(await _unitOfWork.GenericRepository<ApplicationUser>().GetAllAsync(), "Id", "Name");
            //ViewBag.Currencies = new SelectList(await _unitOfWork.GenericRepository<Currency>().GetAll(), "Id", "ShortName");
            return View();
        }
        [Authorize(Roles = "Teller,Administrator")]

        [HttpPost]
        public async Task<IActionResult> CreateTransaction(TransactionViewModel transactionViewModel)
        {
            bool isFound = false;
            TransactionType transactionType = TransactionType.Withdrawal;

            var account = _unitOfWork.GenericRepository<Account>().GetAllAsync(a => a.CardNumber == transactionViewModel.CardNumber &&
                a.CardSecurityCode == transactionViewModel.CardSecurityCode && a.CardExpirationDate == transactionViewModel.CardExpirationDate).Result.FirstOrDefault();

            if (account == null)
            {
                TempData["ErrorMessage"] = "Card details invalid!";
                return View(transactionViewModel);
            }
            else
            {
                isFound = true;
                if (transactionViewModel.TransactionType == TransactionType.Withdrawal)
                {
                    if (account.Balance < transactionViewModel.Amount)
                    {
                        TempData["ErrorMessage"] = "Insuccifient funds!";
                        return View(transactionViewModel);
                    }
                    account.Balance -= transactionViewModel.Amount;
                }
                else
                {
                    account.Balance += transactionViewModel.Amount;
                    transactionType = TransactionType.Deposit;
                }
                await _unitOfWork.GenericRepository<Account>().UpdateAsync(account);
                await _unitOfWork.Save();

                Transaction transaction = new Transaction
                {
                    AccountNumber = account.AccountNumber,
                    Amount = transactionViewModel.Amount,
                    TransactionDate = DateTime.UtcNow,
                    Source = "BNS.WebApp",
                    TransactionType = transactionType,
                    UserId = transactionViewModel.UserId
                };
                await _unitOfWork.GenericRepository<Transaction>().InsertAsync(transaction);
                await _unitOfWork.Save();

                TempData["SuccessMessage"] = "Transaction completed successfully!";
            }
            return RedirectToAction("ViewTransactions");
        }

       [Authorize(Roles = "Customer")]
        [HttpGet]
        public async Task<IActionResult> MyAccount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var account = (await _unitOfWork.GenericRepository<Account>()
                .GetAllAsync(a => a.UserId.ToString() == userId)).FirstOrDefault();

            if (account == null)
                return NotFound();

            var viewModel = _mapper.Map<AccountViewModel>(account);
            viewModel.Currency = _mapper.Map<CurrencyViewModel>(await _unitOfWork.GenericRepository<Currency>()
                .GetByIdAsync((int)account.CurrencyId));

            var user = (await _unitOfWork.GenericRepository<ApplicationUser>()
                .GetAllAsync(u => u.Id == userId))
                .FirstOrDefault();

            viewModel.User = _mapper.Map<UserViewModel>(user);

            return View(viewModel);
        }


        [Authorize(Roles = "Customer")]
        [HttpGet]
        public async Task<IActionResult> MyTransactions()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            //Get cx Based on Id
            var userAccounts = await _unitOfWork.GenericRepository<Account>()
                .GetAllAsync(a => a.UserId.ToString() == userId);

            // Store transactions in a list 
            List<Transaction> transactions = new List<Transaction>();

            // loop through amount and fetch them
            foreach (var account in userAccounts)
            {
                // Get the  transactions based on the user AccountNumber 
                var accountTransactions = await _unitOfWork.GenericRepository<Transaction>()
                    .GetAllAsync(t => t.AccountNumber == account.AccountNumber);

                transactions.AddRange(accountTransactions); // Add the user transactions to the list
            }

            // Map the transactions to the TransactionViewModel so the information can show 
            var viewModelList = _mapper.Map<List<TransactionViewModel>>(transactions);

            // Go through each transaction 
            foreach (var transaction in viewModelList)
            {
                // Get the user associated with the transaction
                var user = (await _unitOfWork.GenericRepository<ApplicationUser>()
            .GetAllAsync(u => u.Id == transaction.UserId)).FirstOrDefault();

                if (user != null)
                {
                    transaction.UserId = user.UserName; // Assign the the user to the transactionViewModel
                }
            }

            return View(viewModelList);
        }

    }

}

