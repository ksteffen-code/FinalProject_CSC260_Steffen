using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_CSC260_Steffen.Classes
{
    public interface IStatistics
    {
        //Total number of books
        int GetTotalCount();

        //Average rating of finished books
        double GetAverageRating();

        //Number of TBR books
        int GetCountByStatus(ReadingStatus status);
    }
}
