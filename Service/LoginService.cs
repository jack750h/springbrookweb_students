using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class LoginService
    {
        private readonly LoginRepo repo;

        public LoginService()
        {
            repo = new LoginRepo();
        }

        public Login ValidateUser(string username, string password)
        {
            return repo.ValidateUser(username, password);
        }

        public bool UpdateLoginTime(int userID)
        {
            return repo.UpdateLoginTime(userID);
        }

        public List<Login> GetAccounts()
        {
            return repo.GetAccounts();
        }

        public Login GetAccount(int userID)
        {
            return repo.GetAccount(userID);
        }

        public List<AccessLevel> GetAccessLevels()
        {
            return repo.GetAccessLevels();
        }

        public bool DoesUsernameExist(string username)
        {
            return repo.DoesUsernameExist(username);
        }

        public Login CreateAccount(Login info)
        {
                return repo.CreateAccount(info);
        }
        public Login EditAccount(Login info)
        {
            if(ValidateEditLogin(info))
                return repo.EditAccount(info);

            return info;
        }

        #region Validations
        public List<ValidationResult> ValidateLogin(Login login)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(login);
            Validator.TryValidateObject(login, context, results, true);

            if (!string.IsNullOrWhiteSpace(login.Username) && login.UserID == 0)
            {
                if (DoesUsernameExist(login.Username))
                {
                    results.Add(new ValidationResult("This username is already taken. Please choose a different one.", new[] { nameof(login.Username) }));
                }
            }

            return results;
        }

        public bool ValidateEditLogin(Login login)
        {
            // Validate Entity
            List<ValidationResult> results = new List<ValidationResult>();
            Validator.TryValidateObject(login, new ValidationContext(login), results, true);

            foreach (ValidationResult e in results)
            {
                if (e.MemberNames.Contains(nameof(Login.Password)))
                    continue;

                login.AddError(new ValidationError(e.ErrorMessage, ErrorType.Model));
            }

            return login.Errors.Count == 0;
        }
        #endregion
    }
}
