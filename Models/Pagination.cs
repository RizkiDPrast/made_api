using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace made_api.Models
{
    public class Pagination
    {
        public string SortBy { get; set; }
        public Boolean Descending { get; set; }
        public int Page { get; set; }
        public int RowsPerPage { get; set; }
        public int RowsNumber { get; set; }

        public string Filter { get; set; }

        private string[] sortColumns;

        public List<Object> Rows { get; set; }


        public decimal CustomValue { get; set; } // not related to pagination
        public int Skip
        {
            get
            {
                return (Page - 1) * RowsPerPage;
            }
        }

        public int Take
        {
            get
            {
                return RowsPerPage;
            }
        }

        public string Sort
        {
            get
            {
                return Descending ? "desc" : "asc";
            }
        }

        public string[] SortColumns
        {
            get
            {
                return sortColumns ?? new string[] { };
            }
        }

        public bool ShowAllRows
        {
            get
            {
                return RowsPerPage < 1;
            }
        }

        public bool SortByValidate(params string[] columns)
        {
            var t = new string[columns.Length];
            for (int i = 0; i < columns.Length; i++)
            {
                t[i] = columns[i].ToLower();
            }
            sortColumns = t;

            if (SortBy == null)
            {
                return true;
            }

            var valid = false;
            foreach (var item in sortColumns)
            {
                if (SortBy.Equals(item))
                {
                    valid = true;
                    break;
                }
            }
            return valid;
        }
        public void Normalize()
        {
            if (Page < 1)
            {
                Page = 1;
            }
            if (RowsPerPage < 0)
            {
                RowsPerPage = 0; // infinite
            }

            if (String.IsNullOrWhiteSpace(Filter))
            {
                Filter = null;
            }

            if (String.IsNullOrWhiteSpace(SortBy))
            {
                SortBy = null;
            }
            else
            {
                SortBy = SortBy.ToLower();
            }
        }
    }
}