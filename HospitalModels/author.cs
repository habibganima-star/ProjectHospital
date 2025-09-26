using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalModels
{
    public class author
    {
      string authorId;
      string authorFirstName;
      string authorLastName;
      int authorYear;
      int countryId;
      string authorPicture;

        public string AuthorId
        {
            get { return this.authorId; }
            set { this.authorId = value; }
        }

        public string AuthorFirstName
        {
            get { return this.authorFirstName; }
            set { this.authorFirstName = value; }
        }
        public string AuthorLastName
        {
            get { return this.authorLastName; }
            set { this.authorLastName = value; }
        }
        public string AuthorYear
        {
            get { return this.authorYear;  }
            set { this.authorYear = value; }
        }
        public string CountryId
        {
            get { return this.countryId; }
            set { this.countryId = value; }
        }
        public string AuthorPicture
        {
            get { return this.authorPicture; }
            set { this.authorPicture = value; }
        }
    }
}
