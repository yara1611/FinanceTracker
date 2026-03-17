using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class AccountsController : ControllerBase
{
    private static List<Account> _accounts = new List<Account>
{
    new Account{
        Name="TestAccount1",
        Balance=100.0m,
        CreatedAt=DateTime.Now.Date
    },new Account{
        Name="TestAccount2",
        Balance=100.0m,
        CreatedAt=DateTime.Now.Date
    }
};
[HttpGet]
public IActionResult GetAccounts()
{
    return Ok(_accounts);
}
[HttpGet("/{id}")]
public IActionResult GetAccount(int id)
{
    if(id < 0 || id >= _accounts.Count)
    {
        return BadRequest("Invalid ID range.");
    }
    return Ok(_accounts[id]);
}

[HttpPost]
public IActionResult PostAccount (Account account)
{
    account.CreatedAt = DateTime.Now.Date;
    account.UpdatedAt = DateTime.Now.Date;
    _accounts.Add(account);
    return Ok("Account Successfully Added");
}

[HttpDelete("{id}/delete")]
public IActionResult DeleteAccount(int id)
{
    if (id < 0 || id >= _accounts.Count)
    {
        return NotFound("Account Not Found");
    }
    _accounts.RemoveAt(id);
    return Ok("Deleted");
}
[HttpPatch("{id}")]
public IActionResult UpdateBalance(int id, [FromBody] decimal balance)
{
    if (id < 0 || id >= _accounts.Count)
    {
        return NotFound("Account Not Found");
    }
    _accounts[id].Balance=balance;
    _accounts[id].UpdatedAt=DateTime.Now.Date;
    return Ok("Updated");
}

}