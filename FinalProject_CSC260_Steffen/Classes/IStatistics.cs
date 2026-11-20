using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_CSC260_Steffen.Classes
{
    public interface IStatistics
    {
        int GetTotalCount();

        double GetAverageRating();

        int GetCountByStatus(ReadingStatus status);
    }
}
