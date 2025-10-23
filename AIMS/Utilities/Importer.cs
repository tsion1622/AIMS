using ExcelDataReader;
using hu_utils;
using AIMS.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;

namespace AIMS.Models
{

    public class Importer
    {
        private readonly AIMSContext _context;
        private readonly CurrentUser _currentUser;
        private readonly IHttpContextAccessor _httpContext;
        private readonly Configurations _config;
        private readonly DataLevelAuthorization _dal;
        private readonly ExcelImporter _excelImporter;
        public Importer(AIMSContext context, CurrentUser currentUser, IHttpContextAccessor httpContext, Configurations config, DataLevelAuthorization dal, ExcelImporter excelImporter)
        {
            _context = context;
            _currentUser = currentUser;
            _httpContext = httpContext;
            _config = config;
            _dal = dal;
            _excelImporter = excelImporter;
        }

    }
}