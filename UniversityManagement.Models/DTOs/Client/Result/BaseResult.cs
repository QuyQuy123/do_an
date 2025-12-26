using System.Collections.Generic;
public class BaseResult<T>
    {
        public List<T> Result { get; set; }
        public int Total { get; set; }
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
    }

