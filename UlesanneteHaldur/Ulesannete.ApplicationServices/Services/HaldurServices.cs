using System;
using System.Collections.Generic;
using System.Text;
using Ulesannete.Data;

namespace Ulesannete.ApplicationServices.Services
{
    public class HaldurServices
    {
        private readonly HaldurContext _context;

        public HaldurServices
            (
                HaldurContext context
            )
        {
            _context = context;
        }
    }
}
